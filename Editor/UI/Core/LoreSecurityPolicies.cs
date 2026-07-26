using System;
using System.Collections.Generic;
using System.Net;
using System.Text.RegularExpressions;

namespace LoreVcs.Unity.Editor.UI
{
    internal static class LoreEndpointPolicy
    {
        public static bool TryValidateServerEndpoint(
            string endpoint,
            out Uri uri,
            out string error)
        {
            uri = null;
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(endpoint) ||
                !Uri.TryCreate(endpoint.Trim(), UriKind.Absolute, out uri) ||
                string.IsNullOrWhiteSpace(uri.Host))
            {
                error = "Enter an absolute Lore server URL.";
                return false;
            }

            if (!string.IsNullOrEmpty(uri.UserInfo))
            {
                error = "Server URLs must not contain embedded credentials.";
                return false;
            }

            if (string.Equals(uri.Scheme, "lore", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
                IsLoopback(uri))
            {
                return true;
            }

            error = "Use lore:// or HTTPS. Plain HTTP is allowed only for an explicit loopback development server.";
            return false;
        }

        private static bool IsLoopback(Uri uri)
        {
            if (uri.IsLoopback ||
                string.Equals(uri.Host, "localhost", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return IPAddress.TryParse(uri.Host, out var address) &&
                IPAddress.IsLoopback(address);
        }
    }

    internal enum LoreBrowserLoginDecision
    {
        Reject,
        Open,
        ConfirmHost
    }

    internal sealed class LoreBrowserLoginValidation
    {
        public LoreBrowserLoginDecision Decision { get; set; }
        public string Host { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    internal static class LoreBrowserLoginPolicy
    {
        public static LoreBrowserLoginValidation Validate(
            string loginUrl,
            string trustedHost,
            string brokerAuthUrl)
        {
            if (string.IsNullOrWhiteSpace(loginUrl) ||
                !Uri.TryCreate(loginUrl, UriKind.Absolute, out var uri) ||
                string.IsNullOrWhiteSpace(uri.Host))
            {
                return Reject("Lore returned an invalid browser sign-in URL.");
            }

            if (!string.IsNullOrEmpty(uri.UserInfo))
                return Reject("The browser sign-in URL contains embedded credentials.");

            var secure = string.Equals(
                uri.Scheme,
                Uri.UriSchemeHttps,
                StringComparison.OrdinalIgnoreCase);
            var loopbackDevelopment =
                string.Equals(
                    uri.Scheme,
                    Uri.UriSchemeHttp,
                    StringComparison.OrdinalIgnoreCase) &&
                uri.IsLoopback;
            if (!secure && !loopbackDevelopment)
            {
                return Reject(
                    "Lore browser sign-in requires HTTPS. HTTP is allowed only for loopback development.");
            }

            var expectedHost = NormalizeHost(trustedHost);
            if (string.IsNullOrWhiteSpace(expectedHost) &&
                Uri.TryCreate(brokerAuthUrl, UriKind.Absolute, out var broker))
            {
                expectedHost = NormalizeHost(broker.Authority);
            }

            var host = NormalizeHost(uri.Authority);
            if (string.IsNullOrWhiteSpace(expectedHost))
            {
                return new LoreBrowserLoginValidation
                {
                    Decision = LoreBrowserLoginDecision.ConfirmHost,
                    Host = host,
                    Message = "Lore wants to open the authentication host '" + host + "'."
                };
            }

            if (!string.Equals(host, expectedHost, StringComparison.OrdinalIgnoreCase))
            {
                return new LoreBrowserLoginValidation
                {
                    Decision = LoreBrowserLoginDecision.ConfirmHost,
                    Host = host,
                    Message = "The authentication host changed from '" +
                        expectedHost + "' to '" + host + "'."
                };
            }

            return new LoreBrowserLoginValidation
            {
                Decision = LoreBrowserLoginDecision.Open,
                Host = host
            };
        }

        private static LoreBrowserLoginValidation Reject(string message)
        {
            return new LoreBrowserLoginValidation
            {
                Decision = LoreBrowserLoginDecision.Reject,
                Message = message
            };
        }

        private static string NormalizeHost(string host)
        {
            return (host ?? string.Empty).Trim().TrimEnd('/');
        }
    }

    internal static class LoreSecretRedactor
    {
        private static readonly Regex BearerPattern = new Regex(
            @"(?i)\bBearer\s+[A-Za-z0-9._~+/=-]+",
            RegexOptions.Compiled);
        private static readonly Regex SensitiveParameterPattern = new Regex(
            @"(?i)([?&](?:access_token|id_token|refresh_token|token|code|session_code|client_state)=)[^&#\s]+",
            RegexOptions.Compiled);
        private static readonly Regex SensitiveValuePattern = new Regex(
            @"(?i)(\b(?:access_token|id_token|refresh_token|token|authorization)\b\s*[:=]\s*[""']?)[^""'\s,;&]+",
            RegexOptions.Compiled);
        private static readonly Regex JwtPattern = new Regex(
            @"\beyJ[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+\b",
            RegexOptions.Compiled);

        public static string Redact(
            string value,
            IReadOnlyList<string> exactSecrets = null)
        {
            if (string.IsNullOrEmpty(value))
                return value ?? string.Empty;

            var redacted = value;
            if (exactSecrets != null)
            {
                for (var i = 0; i < exactSecrets.Count; i++)
                {
                    var secret = exactSecrets[i];
                    if (!string.IsNullOrEmpty(secret))
                    {
                        redacted = redacted.Replace(secret, "[REDACTED]");
                    }
                }
            }

            redacted = BearerPattern.Replace(redacted, "Bearer [REDACTED]");
            redacted = SensitiveParameterPattern.Replace(
                redacted,
                "$1[REDACTED]");
            redacted = SensitiveValuePattern.Replace(
                redacted,
                "$1[REDACTED]");
            return JwtPattern.Replace(redacted, "[REDACTED JWT]");
        }
    }
}
