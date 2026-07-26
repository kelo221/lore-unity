using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using LoreVcs.Types;
using LoreVcs.Types.Args;
using LoreVcs.Types.Enums;
using LoreVcs.Types.Events;
using UnityEditor;
using UnityEngine;

namespace LoreVcs.Unity.Editor.UI
{
    internal enum LoreRepositoryAuthorizationOutcome
    {
        Available,
        SignInRequired,
        NoAccess,
        ServerUnavailable
    }

    internal enum LoreFailureTarget
    {
        Server,
        Broker,
        Credentials
    }

    internal static class LoreFfiErrorCodes
    {
        // Stable codes declared by lore-base 0.8.5.
        public const int Internal = -1;
        public const int SlowDown = 5;
        public const int Disconnected = 6;
        public const int NotAuthorized = 7;
        public const int NotAuthenticated = 12;
        public const int TokenNotFound = 36;
    }

    internal sealed class LoreAuthIdentityRecord
    {
        public string AuthUrl { get; set; } = string.Empty;
        public string Resource { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string AuthorizedDomains { get; set; } = string.Empty;
        public ulong Expires { get; set; }
    }

    internal static class LoreConnectionClassifier
    {
        public static LoreConnectionResult Classify(
            string endpoint,
            bool serverReachable,
            LoreRepositoryAuthorizationOutcome authorization,
            LoreAuthIdentityRecord identity,
            string userName,
            string correlationId,
            bool hasAuthenticationIdentity = false)
        {
            var brokerUrl = identity?.AuthUrl ?? string.Empty;
            var result = new LoreConnectionResult
            {
                Endpoint = endpoint ?? string.Empty,
                BrokerAuthUrl = brokerUrl,
                BrokerHost = BrokerHost(brokerUrl),
                UserId = identity?.UserId ?? string.Empty,
                UserName = userName ?? string.Empty,
                CorrelationId = correlationId ?? string.Empty
            };

            if (!serverReachable ||
                authorization == LoreRepositoryAuthorizationOutcome.ServerUnavailable)
            {
                result.State = LoreConnectionState.Unreachable;
                result.Message = "Lore server unavailable.";
                return result;
            }

            if (authorization == LoreRepositoryAuthorizationOutcome.SignInRequired)
            {
                result.State = LoreConnectionState.ReachableSignedOut;
                result.Message = "Server reachable — sign-in required." +
                    BrokerSuffix(result.BrokerHost);
                return result;
            }

            if (authorization == LoreRepositoryAuthorizationOutcome.NoAccess)
            {
                result.State = LoreConnectionState.AuthenticatedUnauthorized;
                result.Message = string.IsNullOrWhiteSpace(result.UserName)
                    ? "Signed in — no repository access." +
                      BrokerSuffix(result.BrokerHost)
                    : "Signed in as " + result.UserName +
                      " — no repository access." +
                      BrokerSuffix(result.BrokerHost);
                return result;
            }

            if (identity == null && !hasAuthenticationIdentity)
            {
                result.State =
                    LoreConnectionState.ReachableAuthenticationNotConfigured;
                result.Message =
                    "Server reachable — authentication is not required for repository listing.";
                return result;
            }

            if (identity == null ||
                string.IsNullOrWhiteSpace(identity.UserId))
            {
                result.State = LoreConnectionState.AccountSelectionRequired;
                result.Message =
                    "Lore account selection is required before authenticated operations.";
                return result;
            }

            result.State = LoreConnectionState.Ready;
            result.Message = string.IsNullOrWhiteSpace(result.UserName)
                ? "Ready — authenticated." + BrokerSuffix(result.BrokerHost)
                : "Ready — authenticated as " + result.UserName + "." +
                  BrokerSuffix(result.BrokerHost);
            return result;
        }

        public static string BrokerHost(string authUrl)
        {
            if (string.IsNullOrWhiteSpace(authUrl))
                return string.Empty;

            if (Uri.TryCreate(authUrl, UriKind.Absolute, out var uri))
                return uri.IsDefaultPort ? uri.Host : uri.Authority;

            return authUrl;
        }

        private static string BrokerSuffix(string brokerHost)
        {
            return string.IsNullOrWhiteSpace(brokerHost)
                ? string.Empty
                : " Broker: " + brokerHost + ".";
        }
    }

    internal static class LoreAuthEndpointCache
    {
        private const string KeyPrefix = "LoreVcs.Unity.AuthEndpoint.";

        public static string Get(string endpoint)
        {
            return EditorPrefs.GetString(Key(endpoint), string.Empty);
        }

        public static void Set(string endpoint, string authUrl)
        {
            if (string.IsNullOrWhiteSpace(endpoint) ||
                string.IsNullOrWhiteSpace(authUrl))
            {
                return;
            }

            EditorPrefs.SetString(Key(endpoint), authUrl.Trim());
        }

        public static void Clear(string endpoint)
        {
            EditorPrefs.DeleteKey(Key(endpoint));
        }

        internal static string Key(string endpoint)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(
                Encoding.UTF8.GetBytes((endpoint ?? string.Empty).Trim().ToLowerInvariant()));
            return KeyPrefix + BitConverter.ToString(bytes).Replace("-", string.Empty);
        }
    }

    internal sealed class LoreSdkErrorCapture
    {
        private readonly List<string> details = new List<string>();
        private readonly IReadOnlyList<string> secrets;

        public LoreSdkErrorCapture(IReadOnlyList<string> secrets = null)
        {
            this.secrets = secrets;
        }

        public int ErrorCode { get; private set; }
        public uint ErrorCategory { get; private set; }
        public string Message { get; private set; } = string.Empty;

        public void Record(LoreEventFFI loreEvent)
        {
            if (loreEvent.Tag == LoreEventTag.ERROR)
            {
                using var data = loreEvent.GetData<LoreErrorEventDataFFI>();
                ErrorCategory = data.ErrorType;
                AddDetail(data.ErrorInner);
                return;
            }

            if (loreEvent.Tag != LoreEventTag.COMPLETE)
                return;

            using var complete = loreEvent.GetData<LoreCompleteEventDataFFI>();
            if (complete.Status == 0)
                return;

            var error = complete.Error;
            ErrorCode = error.ErrorCode != 0 ? error.ErrorCode : complete.Status;
            Message = LoreSecretRedactor.Redact(
                error.Message ?? string.Empty,
                secrets);
            AddDetail(Message);
            var trace = error.TraceLocations;
            for (var i = 0; i < trace.Length; i++)
            {
                var location = trace[i];
                var context = location.Context;
                var text = string.IsNullOrWhiteSpace(context)
                    ? location.File + ":" + location.Line
                    : context + " (" + location.File + ":" + location.Line + ")";
                AddDetail(text);
            }
        }

        public LoreOperationException CreateException(
            LoreError inner,
            string correlationId,
            LoreFailureTarget target)
        {
            var code = ErrorCode != 0 ? ErrorCode : inner.ReturnCode;
            var userMessage = UserMessage(code, target);
            Exception safeInner = inner;
            if (secrets != null)
            {
                safeInner = new InvalidOperationException(
                    LoreSecretRedactor.Redact(inner.ToString(), secrets));
            }
            return new LoreOperationException(
                userMessage,
                safeInner,
                code,
                ErrorCategory,
                details.ToArray(),
                correlationId);
        }

        internal static string UserMessage(int errorCode, LoreFailureTarget target)
        {
            switch (errorCode)
            {
                case LoreFfiErrorCodes.Disconnected:
                    return target == LoreFailureTarget.Broker
                        ? "The authentication broker could not be reached."
                        : "The Lore server could not be reached.";
                case LoreFfiErrorCodes.NotAuthorized:
                    return "Signed in, but no repository access was granted.";
                case LoreFfiErrorCodes.NotAuthenticated:
                    return "Lore sign-in is required or the cached credential has expired.";
                case LoreFfiErrorCodes.TokenNotFound:
                    return "No cached Lore credential was found.";
                case LoreFfiErrorCodes.SlowDown:
                    return "The Lore service is busy. Try again shortly.";
                default:
                    return target == LoreFailureTarget.Broker
                        ? "Lore authentication failed."
                        : "The Lore operation failed.";
            }
        }

        private void AddDetail(string detail)
        {
            detail = LoreSecretRedactor.Redact(detail, secrets);
            if (string.IsNullOrWhiteSpace(detail) || details.Contains(detail))
                return;
            details.Add(detail);
        }
    }

    internal sealed partial class LoreEditorClient
    {
        private const int ConnectionTimeoutMilliseconds = 3000;

        public Task<LoreConnectionResult> TestConnectionAsync(string endpoint)
        {
            ValidateEndpoint(endpoint);
            return ConvertErrorsAsync(() =>
                TestConnectionCoreAsync(endpoint, NewCorrelationId()));
        }

        public Task<LoreConnectionResult> LoginAsync(string endpoint)
        {
            ValidateEndpoint(endpoint);
            return ConvertErrorsAsync(async () =>
            {
                var correlationId = NewCorrelationId();
                if (!await IsEndpointReachableAsync(endpoint))
                {
                    return LoreConnectionClassifier.Classify(
                        endpoint,
                        false,
                        LoreRepositoryAuthorizationOutcome.ServerUnavailable,
                        null,
                        string.Empty,
                        correlationId);
                }

                var before = await GetAuthIdentitiesAsync(correlationId);
                var userId = string.Empty;
                var userName = string.Empty;
                var browserPolicyFailure =
                    new TaskCompletionSource<string>(
                        TaskCreationOptions.RunContinuationsAsynchronously);
                var globals = AuthGlobals(correlationId, selectedUserId);
                var args = new LoreAuthLoginInteractiveArgs
                {
                    RemoteUrl = endpoint,
                    NoBrowser = true
                };
                var cleanupHandedOff = false;
                try
                {
                    var authentication = WaitWithStructuredErrors(
                        Lore.AuthLoginInteractive(globals, args),
                        correlationId,
                        LoreFailureTarget.Broker,
                        (loreEvent, _) =>
                        {
                            if (loreEvent.Tag == LoreEventTag.AUTH_URL)
                            {
                                using var data =
                                    loreEvent.GetData<LoreAuthUrlEventDataFFI>();
                                var url = data.Url;
                                var validation = LoreBrowserLoginPolicy.Validate(
                                    url,
                                    trustedLoginHost,
                                    selectedBrokerAuthUrl);
                                if (validation.Decision ==
                                    LoreBrowserLoginDecision.Reject)
                                {
                                    browserPolicyFailure.TrySetResult(
                                        validation.Message);
                                    return;
                                }

                                EditorApplication.delayCall += () =>
                                {
                                    if (validation.Decision ==
                                            LoreBrowserLoginDecision.ConfirmHost &&
                                        !EditorUtility.DisplayDialog(
                                            "Open Lore sign-in page?",
                                            validation.Message +
                                            "\n\nContinue only if you trust this host.",
                                            "Open",
                                            "Cancel"))
                                    {
                                        browserPolicyFailure.TrySetResult(
                                            "Lore browser sign-in was cancelled before opening an untrusted host.");
                                        return;
                                    }

                                    trustedLoginHost = validation.Host;
                                    Application.OpenURL(url);
                                };
                            }
                            else if (loreEvent.Tag == LoreEventTag.AUTH_USER_INFO)
                            {
                                using var data =
                                    loreEvent.GetData<LoreAuthUserInfoEventDataFFI>();
                                userId = data.Id;
                                userName = data.Name;
                            }
                        });

                    var browserError = await AwaitInteractiveLoginDecisionAsync(
                        authentication,
                        browserPolicyFailure.Task);
                    if (!string.IsNullOrWhiteSpace(browserError))
                    {
                        _ = ObserveAndDisposeInteractiveLoginAsync(
                            authentication,
                            globals,
                            args);
                        cleanupHandedOff = true;
                        throw new LoreOperationException(
                            browserError,
                            new InvalidOperationException(browserError),
                            0,
                            0,
                            Array.Empty<string>(),
                            correlationId);
                    }
                }
                finally
                {
                    if (!cleanupHandedOff)
                    {
                        args.Dispose();
                        globals.Dispose();
                    }
                }

                await CacheLoginIdentityAsync(
                    endpoint,
                    before,
                    userId,
                    correlationId);
                var result = await TestConnectionCoreAsync(
                    endpoint,
                    correlationId,
                    userId,
                    userName);
                result.LoginHost = trustedLoginHost;
                return result;
            });
        }

        public Task<LoreConnectionResult> LoginWithExternalTokenAsync(
            string endpoint,
            string token,
            LoreExternalTokenKind tokenKind)
        {
            if (string.IsNullOrWhiteSpace(token))
                throw new ArgumentException("An external token is required.", nameof(token));
            ValidateEndpoint(endpoint);
            var tokenType = TokenTypeFor(tokenKind);

            return ConvertErrorsAsync(async () =>
            {
                var correlationId = NewCorrelationId();
                var before = await GetAuthIdentitiesAsync(correlationId);
                var userId = string.Empty;
                var userName = string.Empty;
                using var globals = AuthGlobals(correlationId, selectedUserId);
                using var args = new LoreAuthLoginWithTokenArgs
                {
                    RemoteUrl = endpoint,
                    Token = token,
                    TokenType = tokenType,
                    AuthUrl = string.Empty
                };
                await WaitWithStructuredErrors(
                    Lore.AuthLoginWithToken(globals, args),
                    correlationId,
                    LoreFailureTarget.Broker,
                    (loreEvent, _) =>
                    {
                        if (loreEvent.Tag != LoreEventTag.AUTH_USER_INFO)
                            return;
                        using var data =
                            loreEvent.GetData<LoreAuthUserInfoEventDataFFI>();
                        userId = data.Id;
                        userName = data.Name;
                    },
                    new[] { token });

                await CacheLoginIdentityAsync(
                    endpoint,
                    before,
                    userId,
                    correlationId);
                return await TestConnectionCoreAsync(
                    endpoint,
                    correlationId,
                    userId,
                    userName);
            }, new[] { token });
        }

        public Task LogoutAsync(string endpoint)
        {
            return ConvertErrorsAsync(() => RunNamedMutationAsync(
                "auth:" + endpoint,
                async () =>
                {
                    var correlationId = NewCorrelationId();
                    if (string.IsNullOrWhiteSpace(selectedUserId))
                    {
                        throw new LoreOperationException(
                            "Select the Lore account to sign out.",
                            new InvalidOperationException(
                                "Account-specific logout requires an explicit user binding."),
                            0,
                            0,
                            Array.Empty<string>(),
                            correlationId);
                    }
                    var identities = await GetAuthIdentitiesAsync(correlationId);
                    var identity = FindIdentity(
                        endpoint,
                        identities,
                        selectedUserId,
                        selectedBrokerAuthUrl);
                    if (identity == null ||
                        string.IsNullOrWhiteSpace(identity.UserId))
                    {
                        throw new LoreOperationException(
                            "Select the Lore account to sign out.",
                            new InvalidOperationException(
                                "No explicit broker account binding was available."),
                            0,
                            0,
                            Array.Empty<string>(),
                            correlationId);
                    }

                    using var globals = AuthGlobals(
                        correlationId,
                        identity.UserId);
                    using var args = new LoreAuthLogoutArgs
                    {
                        AuthUrl = identity.AuthUrl,
                        UserId = identity.UserId,
                        Resource = string.Empty
                    };
                    await WaitWithStructuredErrors(
                        Lore.AuthLogout(globals, args),
                        correlationId,
                        LoreFailureTarget.Credentials);

                    var remaining = await GetAuthIdentitiesAsync(correlationId);
                    for (var i = 0; i < remaining.Count; i++)
                    {
                        if (string.Equals(
                            remaining[i].AuthUrl,
                            identity.AuthUrl,
                            StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(
                                remaining[i].UserId,
                                identity.UserId,
                                StringComparison.Ordinal))
                        {
                            throw new LoreOperationException(
                                "Lore logout did not remove the selected account credential.",
                                new InvalidOperationException(
                                    "Credential verification failed after logout."),
                                0,
                                0,
                                Array.Empty<string>(),
                                correlationId);
                        }
                    }

                }));
        }

        public Task LogoutAllAsync(string endpoint)
        {
            ValidateEndpoint(endpoint);
            return ConvertErrorsAsync(() => RunNamedMutationAsync(
                "auth:" + endpoint,
                async () =>
                {
                    var correlationId = NewCorrelationId();
                    var authUrl = selectedBrokerAuthUrl;
                    if (string.IsNullOrWhiteSpace(authUrl))
                        authUrl = LoreAuthEndpointCache.Get(endpoint);
                    if (string.IsNullOrWhiteSpace(authUrl))
                    {
                        throw new LoreOperationException(
                            "Lore could not determine which broker to sign out.",
                            new InvalidOperationException(
                                "No selected or cached broker endpoint was available."),
                            0,
                            0,
                            Array.Empty<string>(),
                            correlationId);
                    }

                    using var globals = AuthGlobals(correlationId, string.Empty);
                    using var args = new LoreAuthLogoutArgs
                    {
                        AuthUrl = authUrl,
                        UserId = string.Empty,
                        Resource = string.Empty
                    };
                    await WaitWithStructuredErrors(
                        Lore.AuthLogout(globals, args),
                        correlationId,
                        LoreFailureTarget.Credentials);

                    var remaining = await GetAuthIdentitiesAsync(correlationId);
                    for (var i = 0; i < remaining.Count; i++)
                    {
                        if (string.Equals(
                            remaining[i].AuthUrl,
                            authUrl,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            throw new LoreOperationException(
                                "Lore did not remove all credentials for the broker.",
                                new InvalidOperationException(
                                    "Credential verification failed after broker logout."),
                                0,
                                0,
                                Array.Empty<string>(),
                                correlationId);
                        }
                    }

                    LoreAuthEndpointCache.Clear(endpoint);
                }));
        }

        public Task<IReadOnlyList<LoreAccountItem>> GetAccountsAsync(
            string endpoint)
        {
            ValidateEndpoint(endpoint);
            return ConvertErrorsAsync<IReadOnlyList<LoreAccountItem>>(async () =>
            {
                var correlationId = NewCorrelationId();
                var identities = await GetAuthIdentitiesAsync(correlationId);
                var accounts = new List<LoreAccountItem>();
                for (var i = 0; i < identities.Count; i++)
                {
                    var identity = identities[i];
                    if (!IsAccountCandidate(endpoint, identity, selectedBrokerAuthUrl))
                        continue;
                    accounts.Add(new LoreAccountItem
                    {
                        BrokerAuthUrl = identity.AuthUrl,
                        UserId = identity.UserId,
                        DisplayName = await ResolveLocalUserNameAsync(
                            identity,
                            correlationId),
                        AuthorizedDomains = identity.AuthorizedDomains,
                        ExpiresUtc = ConvertExpiryUtc(identity.Expires)
                    });
                }
                return accounts;
            });
        }

        public Task<IReadOnlyList<LoreRemoteRepository>> ListRepositoriesAsync(
            string endpoint)
        {
            ValidateEndpoint(endpoint);
            return ConvertErrorsAsync<IReadOnlyList<LoreRemoteRepository>>(() =>
                ListRepositoriesCoreAsync(endpoint, NewCorrelationId()));
        }

        public Task CloneAsync(string repositoryUrl, string destination)
        {
            ValidateEndpoint(repositoryUrl);
            return ConvertErrorsAsync(() => RunMutationAsync(destination, async () =>
            {
                using var globals = RepositoryGlobals(destination);
                using var args = new LoreRepositoryCloneArgs
                {
                    RepositoryUrl = repositoryUrl
                };
                await WaitWithProgress(Lore.RepositoryClone(globals, args));
            }));
        }

        private async Task<LoreConnectionResult> TestConnectionCoreAsync(
            string endpoint,
            string correlationId,
            string knownUserId = "",
            string knownUserName = "")
        {
            if (!await IsEndpointReachableAsync(endpoint))
            {
                return LoreConnectionClassifier.Classify(
                    endpoint,
                    false,
                    LoreRepositoryAuthorizationOutcome.ServerUnavailable,
                    null,
                    string.Empty,
                    correlationId);
            }

            var identities = await GetAuthIdentitiesAsync(correlationId);
            var effectiveUserId = string.IsNullOrWhiteSpace(knownUserId)
                ? selectedUserId
                : knownUserId;
            var identity = FindIdentity(
                endpoint,
                identities,
                effectiveUserId,
                selectedBrokerAuthUrl);
            var accountCandidateCount = CountAccountCandidates(
                endpoint,
                identities,
                selectedBrokerAuthUrl);
            if (identity == null &&
                (accountCandidateCount > 1 ||
                 (!string.IsNullOrWhiteSpace(effectiveUserId) &&
                  accountCandidateCount > 0)))
            {
                return new LoreConnectionResult
                {
                    Endpoint = endpoint,
                    State = LoreConnectionState.AccountSelectionRequired,
                    BrokerAuthUrl = selectedBrokerAuthUrl,
                    BrokerHost = LoreConnectionClassifier.BrokerHost(
                        selectedBrokerAuthUrl),
                    CorrelationId = correlationId,
                    Message = string.IsNullOrWhiteSpace(effectiveUserId)
                        ? "Multiple Lore accounts are available. Select one before continuing."
                        : "The selected Lore account is no longer available. Select another account."
                };
            }
            var userName = knownUserName;
            if (identity != null && string.IsNullOrWhiteSpace(userName))
            {
                userName = await ResolveLocalUserNameAsync(
                    identity,
                    correlationId);
            }

            var authorization = await GetAuthorizationOutcomeAsync(
                endpoint,
                correlationId);
            return LoreConnectionClassifier.Classify(
                endpoint,
                true,
                authorization,
                identity,
                userName,
                correlationId,
                HasAuthenticationIdentity(identities, effectiveUserId));
        }

        private async Task<LoreRepositoryAuthorizationOutcome>
            GetAuthorizationOutcomeAsync(string endpoint, string correlationId)
        {
            try
            {
                await ListRepositoriesCoreAsync(endpoint, correlationId);
                return LoreRepositoryAuthorizationOutcome.Available;
            }
            catch (LoreOperationException exception)
            {
                switch (exception.ErrorCode)
                {
                    case LoreFfiErrorCodes.NotAuthenticated:
                    case LoreFfiErrorCodes.TokenNotFound:
                        return LoreRepositoryAuthorizationOutcome.SignInRequired;
                    case LoreFfiErrorCodes.NotAuthorized:
                        return LoreRepositoryAuthorizationOutcome.NoAccess;
                    case LoreFfiErrorCodes.Disconnected:
                        return LoreRepositoryAuthorizationOutcome.ServerUnavailable;
                    default:
                        throw;
                }
            }
        }

        private async Task<IReadOnlyList<LoreRemoteRepository>>
            ListRepositoriesCoreAsync(string endpoint, string correlationId)
        {
            var repositories = new List<LoreRemoteRepository>();
            var sync = new object();
            using var globals = AuthGlobals(correlationId, selectedUserId);
            using var args = new LoreRepositoryListArgs { Url = endpoint };
            await WaitWithStructuredErrors(
                Lore.RepositoryList(globals, args),
                correlationId,
                LoreFailureTarget.Server,
                (loreEvent, _) =>
                {
                    if (loreEvent.Tag != LoreEventTag.REPOSITORY_LIST_ENTRY)
                        return;
                    using var data =
                        loreEvent.GetData<LoreRepositoryListEntryEventDataFFI>();
                    var item = new LoreRemoteRepository
                    {
                        Id = LoreEditorUtilities.HashToString(data.Id.Data),
                        Name = data.Name
                    };
                    lock (sync)
                        repositories.Add(item);
                });
            return repositories;
        }

        private async Task<List<LoreAuthIdentityRecord>> GetAuthIdentitiesAsync(
            string correlationId)
        {
            var identities = new List<LoreAuthIdentityRecord>();
            var sync = new object();
            using var globals = AuthGlobals(correlationId, string.Empty);
            using var args = new LoreAuthListArgs { WithToken = false };
            await WaitWithStructuredErrors(
                Lore.AuthList(globals, args),
                correlationId,
                LoreFailureTarget.Credentials,
                (loreEvent, _) =>
                {
                    if (loreEvent.Tag != LoreEventTag.AUTH_IDENTITY)
                        return;
                    using var data =
                        loreEvent.GetData<LoreAuthIdentityEventDataFFI>();
                    var identity = new LoreAuthIdentityRecord
                    {
                        AuthUrl = data.AuthUrl,
                        Resource = data.Resource,
                        UserId = data.UserId,
                        AuthorizedDomains = data.AuthorizedDomains,
                        Expires = data.Expires
                    };
                    lock (sync)
                        identities.Add(identity);
                });
            return identities;
        }

        private async Task<string> ResolveLocalUserNameAsync(
            LoreAuthIdentityRecord identity,
            string correlationId)
        {
            var name = identity.UserId;
            try
            {
                using var globals = AuthGlobals(correlationId, identity.UserId);
                using var args = new LoreAuthLocalUserInfoArgs
                {
                    AuthEndpoint = identity.AuthUrl,
                    UserIds = new[] { identity.UserId },
                    WithToken = false
                };
                await WaitWithStructuredErrors(
                    Lore.AuthLocalUserInfo(globals, args),
                    correlationId,
                    LoreFailureTarget.Credentials,
                    (loreEvent, _) =>
                    {
                        if (loreEvent.Tag != LoreEventTag.AUTH_USER_INFO)
                            return;
                        using var data =
                            loreEvent.GetData<LoreAuthUserInfoEventDataFFI>();
                        name = data.Name;
                    });
            }
            catch (LoreOperationException)
            {
                // The authorization probe below determines whether the cached
                // identity is usable. Keep the stable identity as a UI fallback.
            }
            return name;
        }

        private async Task CacheLoginIdentityAsync(
            string endpoint,
            IReadOnlyList<LoreAuthIdentityRecord> before,
            string userId,
            string correlationId)
        {
            var after = await GetAuthIdentitiesAsync(correlationId);
            var identity = FindNewLoginIdentity(endpoint, before, after, userId);
            if (identity != null)
            {
                LoreAuthEndpointCache.Set(endpoint, identity.AuthUrl);
                selectedBrokerAuthUrl = identity.AuthUrl;
                selectedUserId = identity.UserId;
            }
        }

        private static LoreAuthIdentityRecord FindNewLoginIdentity(
            string endpoint,
            IReadOnlyList<LoreAuthIdentityRecord> before,
            IReadOnlyList<LoreAuthIdentityRecord> after,
            string userId)
        {
            for (var i = 0; i < after.Count; i++)
            {
                var candidate = after[i];
                if (!string.IsNullOrWhiteSpace(userId) &&
                    !string.Equals(
                        candidate.UserId,
                        userId,
                        StringComparison.Ordinal))
                {
                    continue;
                }

                var existed = false;
                for (var j = 0; j < before.Count; j++)
                {
                    if (SameIdentity(before[j], candidate))
                    {
                        existed = true;
                        break;
                    }
                }
                if (!existed)
                    return candidate;
            }

            return FindIdentity(endpoint, after, userId);
        }

        internal static LoreAuthIdentityRecord FindIdentity(
            string endpoint,
            IReadOnlyList<LoreAuthIdentityRecord> identities,
            string userId = "",
            string brokerAuthUrl = "")
        {
            var cached = string.IsNullOrWhiteSpace(brokerAuthUrl)
                ? LoreAuthEndpointCache.Get(endpoint)
                : brokerAuthUrl;
            LoreAuthIdentityRecord onlyCandidate = null;
            LoreAuthIdentityRecord onlyDomainMatch = null;
            var candidateCount = 0;
            var domainMatchCount = 0;
            for (var i = 0; i < identities.Count; i++)
            {
                var identity = identities[i];
                if (!string.IsNullOrWhiteSpace(identity.Resource))
                    continue;
                if (!string.IsNullOrWhiteSpace(userId) &&
                    !string.Equals(identity.UserId, userId, StringComparison.Ordinal))
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(cached) &&
                    !string.Equals(
                        identity.AuthUrl,
                        cached,
                        StringComparison.OrdinalIgnoreCase))
                    continue;

                candidateCount++;
                onlyCandidate = identity;
                if (AuthorizesEndpoint(identity, endpoint))
                {
                    domainMatchCount++;
                    onlyDomainMatch = identity;
                }
            }

            if (!string.IsNullOrWhiteSpace(userId) && candidateCount == 1)
                return onlyCandidate;
            if (domainMatchCount == 1 && candidateCount == 1)
                return onlyDomainMatch;
            return candidateCount == 1 ? onlyCandidate : null;
        }

        private static int CountAccountCandidates(
            string endpoint,
            IReadOnlyList<LoreAuthIdentityRecord> identities,
            string brokerAuthUrl)
        {
            var count = 0;
            for (var i = 0; i < identities.Count; i++)
            {
                if (IsAccountCandidate(endpoint, identities[i], brokerAuthUrl))
                    count++;
            }
            return count;
        }

        private static bool IsAccountCandidate(
            string endpoint,
            LoreAuthIdentityRecord identity,
            string brokerAuthUrl)
        {
            if (identity == null ||
                !string.IsNullOrWhiteSpace(identity.Resource))
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(brokerAuthUrl))
            {
                return string.Equals(
                    identity.AuthUrl,
                    brokerAuthUrl,
                    StringComparison.OrdinalIgnoreCase);
            }

            var cached = LoreAuthEndpointCache.Get(endpoint);
            return string.IsNullOrWhiteSpace(cached)
                ? AuthorizesEndpoint(identity, endpoint)
                : string.Equals(
                    identity.AuthUrl,
                    cached,
                    StringComparison.OrdinalIgnoreCase);
        }

        private static bool HasAuthenticationIdentity(
            IReadOnlyList<LoreAuthIdentityRecord> identities,
            string userId)
        {
            for (var i = 0; i < identities.Count; i++)
            {
                var identity = identities[i];
                if (!string.IsNullOrWhiteSpace(identity.Resource))
                    continue;
                if (string.IsNullOrWhiteSpace(userId) ||
                    string.Equals(
                        identity.UserId,
                        userId,
                        StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        internal static bool AuthorizesEndpoint(
            LoreAuthIdentityRecord identity,
            string endpoint)
        {
            if (identity == null ||
                string.IsNullOrWhiteSpace(identity.AuthorizedDomains) ||
                !TryEndpoint(endpoint, out var uri, out _))
            {
                return false;
            }

            var domains = identity.AuthorizedDomains.Split(',');
            for (var i = 0; i < domains.Length; i++)
            {
                var pattern = domains[i].Trim().TrimEnd('.');
                var wildcard = pattern.StartsWith(
                    "*.",
                    StringComparison.Ordinal);
                var domain = wildcard
                    ? pattern.Substring(2)
                    : pattern.TrimStart('.');
                if (string.IsNullOrWhiteSpace(domain))
                    continue;
                if (wildcard)
                {
                    if (uri.Host.EndsWith(
                        "." + domain,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
                else if (string.Equals(
                             uri.Host,
                             domain,
                             StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool SameIdentity(
            LoreAuthIdentityRecord left,
            LoreAuthIdentityRecord right)
        {
            return string.Equals(left.AuthUrl, right.AuthUrl, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(left.Resource, right.Resource, StringComparison.Ordinal) &&
                string.Equals(left.UserId, right.UserId, StringComparison.Ordinal);
        }

        internal static DateTime ConvertExpiryUtc(ulong value)
        {
            if (value == 0 || value == ulong.MaxValue)
                return DateTime.MinValue;

            const ulong maximumUnixSeconds = 253402300799;
            const ulong maximumUnixMilliseconds = 253402300799999;
            try
            {
                if (value <= maximumUnixSeconds)
                {
                    return DateTimeOffset.FromUnixTimeSeconds(
                        (long)value).UtcDateTime;
                }

                if (value <= maximumUnixMilliseconds)
                {
                    return DateTimeOffset.FromUnixTimeMilliseconds(
                        (long)value).UtcDateTime;
                }

                if (value <= maximumUnixMilliseconds * 1000)
                {
                    return DateTimeOffset.FromUnixTimeMilliseconds(
                        (long)(value / 1000)).UtcDateTime;
                }

                return DateTimeOffset.FromUnixTimeMilliseconds(
                    (long)(value / 1000000)).UtcDateTime;
            }
            catch (ArgumentOutOfRangeException)
            {
                return DateTime.MinValue;
            }
        }

        internal static async Task<string> AwaitInteractiveLoginDecisionAsync(
            Task authentication,
            Task<string> browserPolicyFailure)
        {
            var completed = await Task.WhenAny(
                browserPolicyFailure,
                authentication);
            if (completed == browserPolicyFailure)
                return await browserPolicyFailure;

            await authentication;
            return string.Empty;
        }

        private static async Task ObserveAndDisposeInteractiveLoginAsync(
            Task authentication,
            LoreGlobalArgs globals,
            LoreAuthLoginInteractiveArgs args)
        {
            try
            {
                await authentication;
            }
            catch
            {
                // The user-facing policy error already completed the operation.
            }
            finally
            {
                args.Dispose();
                globals.Dispose();
            }
        }

        private async Task<int> WaitWithStructuredErrors<T>(
            LoreExecutor<T> executor,
            string correlationId,
            LoreFailureTarget target,
            LoreCallback callback = null,
            IReadOnlyList<string> secrets = null)
        {
            var capture = new LoreSdkErrorCapture(secrets);
            try
            {
                return await executor
                    .Callback((loreEvent, context) =>
                    {
                        capture.Record(loreEvent);
                        ReportProgress(loreEvent, context);
                        callback?.Invoke(loreEvent, context);
                    })
                    .WaitAsync();
            }
            catch (LoreError exception)
            {
                throw capture.CreateException(exception, correlationId, target);
            }
        }

        private static LoreGlobalArgs AuthGlobals(
            string correlationId,
            string identity)
        {
            return new LoreGlobalArgs
            {
                CorrelationId = correlationId ?? string.Empty,
                Identity = identity ?? string.Empty
            };
        }

        internal static string TokenTypeFor(LoreExternalTokenKind kind)
        {
            switch (kind)
            {
                case LoreExternalTokenKind.EntraWorkload:
                    return "entra";
                case LoreExternalTokenKind.TestBroker:
                    return "lore-e2e";
                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(kind),
                        kind,
                        "Unsupported external token type.");
            }
        }

        private static void ValidateEndpoint(string endpoint)
        {
            if (!LoreEndpointPolicy.TryValidateServerEndpoint(
                endpoint,
                out _,
                out var error))
            {
                throw new ArgumentException(error, nameof(endpoint));
            }
        }

        private static string NewCorrelationId()
        {
            return Guid.NewGuid().ToString("N");
        }

        private static async Task<bool> IsEndpointReachableAsync(string endpoint)
        {
            if (!TryEndpoint(endpoint, out var uri, out var port))
                return false;

            using var client = new TcpClient();
            try
            {
                var connect = client.ConnectAsync(uri.Host, port);
                using var timeout = new CancellationTokenSource();
                var timeoutTask = Task.Delay(
                    ConnectionTimeoutMilliseconds,
                    timeout.Token);
                var completed = await Task.WhenAny(
                    connect,
                    timeoutTask);
                timeout.Cancel();
                if (completed != connect)
                {
                    client.Close();
                    _ = connect.ContinueWith(
                        task => { _ = task.Exception; },
                        CancellationToken.None,
                        TaskContinuationOptions.OnlyOnFaulted |
                        TaskContinuationOptions.ExecuteSynchronously,
                        TaskScheduler.Default);
                    return false;
                }
                await connect;
                return client.Connected;
            }
            catch (SocketException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        private static bool TryEndpoint(
            string endpoint,
            out Uri uri,
            out int port)
        {
            uri = null;
            port = 0;
            if (string.IsNullOrWhiteSpace(endpoint) ||
                !Uri.TryCreate(endpoint.Trim(), UriKind.Absolute, out uri) ||
                string.IsNullOrWhiteSpace(uri.Host))
            {
                return false;
            }

            if (!uri.IsDefaultPort && uri.Port > 0)
            {
                port = uri.Port;
                return true;
            }

            switch (uri.Scheme.ToLowerInvariant())
            {
                case "lore":
                    port = 41337;
                    return true;
                case "https":
                case "ucs-auth":
                    port = 443;
                    return true;
                case "http":
                    port = 80;
                    return true;
                default:
                    return false;
            }
        }
    }
}
