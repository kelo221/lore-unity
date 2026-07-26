using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace LoreVcs.Unity.Editor.UI
{
    internal enum LoreDiffLineKind
    {
        Metadata,
        FileHeader,
        Hunk,
        Context,
        Added,
        Deleted,
        NoNewline
    }

    internal sealed class LoreUnifiedDiffLine
    {
        public LoreDiffLineKind Kind { get; set; }
        public int? OldLineNumber { get; set; }
        public int? NewLineNumber { get; set; }
        public string Text { get; set; } = string.Empty;
    }

    internal sealed class LoreUnifiedDiffDocument
    {
        public List<LoreUnifiedDiffLine> Lines { get; } =
            new List<LoreUnifiedDiffLine>();
        public bool IsEmpty => Lines.Count == 0;
    }

    internal static class LoreUnifiedDiffParser
    {
        private static readonly Regex HunkHeader = new Regex(
            @"^@@ -(?<old>\d+)(?:,\d+)? \+(?<new>\d+)(?:,\d+)? @@",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public static LoreUnifiedDiffDocument Parse(string patch)
        {
            var document = new LoreUnifiedDiffDocument();
            if (string.IsNullOrWhiteSpace(patch))
                return document;

            var oldLine = 0;
            var newLine = 0;
            var inHunk = false;
            var lines = patch.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            for (var i = 0; i < lines.Length; i++)
            {
                var text = lines[i];
                if (i == lines.Length - 1 && text.Length == 0)
                    continue;

                var match = HunkHeader.Match(text);
                if (match.Success)
                {
                    oldLine = int.Parse(match.Groups["old"].Value);
                    newLine = int.Parse(match.Groups["new"].Value);
                    inHunk = true;
                    document.Lines.Add(Line(LoreDiffLineKind.Hunk, text));
                    continue;
                }

                if (text.StartsWith("diff ", StringComparison.Ordinal) ||
                    text.StartsWith("Index: ", StringComparison.Ordinal))
                {
                    inHunk = false;
                    document.Lines.Add(Line(LoreDiffLineKind.FileHeader, text));
                    continue;
                }

                if (text.StartsWith("--- ", StringComparison.Ordinal) ||
                    text.StartsWith("+++ ", StringComparison.Ordinal))
                {
                    document.Lines.Add(Line(LoreDiffLineKind.FileHeader, text));
                    continue;
                }

                if (text.StartsWith("\\ No newline", StringComparison.Ordinal))
                {
                    document.Lines.Add(Line(LoreDiffLineKind.NoNewline, text));
                    continue;
                }

                if (inHunk && text.StartsWith("+", StringComparison.Ordinal))
                {
                    document.Lines.Add(new LoreUnifiedDiffLine
                    {
                        Kind = LoreDiffLineKind.Added,
                        NewLineNumber = newLine++,
                        Text = text
                    });
                    continue;
                }

                if (inHunk && text.StartsWith("-", StringComparison.Ordinal))
                {
                    document.Lines.Add(new LoreUnifiedDiffLine
                    {
                        Kind = LoreDiffLineKind.Deleted,
                        OldLineNumber = oldLine++,
                        Text = text
                    });
                    continue;
                }

                if (inHunk &&
                    (text.StartsWith(" ", StringComparison.Ordinal) ||
                     text.Length == 0))
                {
                    document.Lines.Add(new LoreUnifiedDiffLine
                    {
                        Kind = LoreDiffLineKind.Context,
                        OldLineNumber = oldLine++,
                        NewLineNumber = newLine++,
                        Text = text
                    });
                    continue;
                }

                document.Lines.Add(Line(LoreDiffLineKind.Metadata, text));
            }

            return document;
        }

        private static LoreUnifiedDiffLine Line(
            LoreDiffLineKind kind,
            string text)
        {
            return new LoreUnifiedDiffLine
            {
                Kind = kind,
                Text = text
            };
        }
    }
}
