using System;
using System.IO;
using System.Text;
using LoreVcs.Types;
using LoreVcs.Types.Enums;

namespace LoreVcs.Unity.Editor.UI
{
    internal static class LoreEditorUtilities
    {
        public static string FindRepositoryRoot(string startPath)
        {
            if (string.IsNullOrWhiteSpace(startPath))
                return string.Empty;

            var path = File.Exists(startPath)
                ? Path.GetDirectoryName(startPath)
                : startPath;

            if (string.IsNullOrWhiteSpace(path))
                return string.Empty;

            var directory = new DirectoryInfo(Path.GetFullPath(path));
            while (directory != null)
            {
                if (File.Exists(Path.Combine(directory.FullName, ".lore", "config.toml")))
                    return directory.FullName;
                directory = directory.Parent;
            }

            return string.Empty;
        }

        public static bool IsRepository(string path)
        {
            return !string.IsNullOrWhiteSpace(path) &&
                File.Exists(Path.Combine(path, ".lore", "config.toml"));
        }

        public static string HashToString(byte[] hash)
        {
            if (hash == null || hash.Length == 0)
                return string.Empty;

            var builder = new StringBuilder(hash.Length * 2);
            for (var i = 0; i < hash.Length; i++)
                builder.Append(hash[i].ToString("x2"));
            return builder.ToString();
        }

        public static DateTime UnixMillisecondsToUtc(ulong value)
        {
            if (value == 0 || value > long.MaxValue)
                return DateTime.MinValue;

            try
            {
                return DateTimeOffset.FromUnixTimeMilliseconds((long)value).UtcDateTime;
            }
            catch (ArgumentOutOfRangeException)
            {
                return DateTime.MinValue;
            }
        }

        public static string MetadataToString(LoreMetadata metadata)
        {
            switch (metadata.Tag)
            {
                case LoreMetadataTag.STRING:
                    return metadata.String;
                case LoreMetadataTag.NUMERIC:
                    return metadata.Numeric.ToString();
                case LoreMetadataTag.BOOLEAN:
                    return metadata.Boolean ? "true" : "false";
                case LoreMetadataTag.HASH:
                    return HashToString(metadata.Hash.Data);
                case LoreMetadataTag.BINARY:
                    return Convert.ToBase64String(metadata.Binary);
                default:
                    return metadata.Tag.ToString();
            }
        }

        public static string FriendlyError(Exception exception)
        {
            if (exception is DllNotFoundException)
                return "Lore native library could not be loaded for this Editor platform.";

            if (exception is LoreError loreError)
            {
                var message = loreError.Message ?? string.Empty;
                if (message.IndexOf("auth", StringComparison.OrdinalIgnoreCase) >= 0)
                    return "Lore authentication is required or has expired.";
                if (message.IndexOf("protect", StringComparison.OrdinalIgnoreCase) >= 0)
                    return "The selected branch is protected from this operation.";
                if (message.IndexOf("conflict", StringComparison.OrdinalIgnoreCase) >= 0)
                    return "Lore reported unresolved merge conflicts.";
                if (message.IndexOf("connect", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    message.IndexOf("remote", StringComparison.OrdinalIgnoreCase) >= 0)
                    return "The Lore server could not be reached.";
                return message;
            }

            return exception.Message;
        }
    }
}
