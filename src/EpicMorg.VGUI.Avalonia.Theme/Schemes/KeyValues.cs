using System.Text;

namespace EpicMorg.VGUI.Avalonia.Schemes;

/// <summary>
/// Minimal reader for Valve KeyValues (KV1) text, the format of VGUI scheme <c>.res</c> files.
/// Supports quoted and bare tokens, <c>//</c> comments, nested blocks and ignores
/// platform conditionals such as <c>[$WIN32]</c>.
/// </summary>
public sealed class KeyValues
{
    private readonly List<KeyValues> _children = new();

    public KeyValues(string key, string? value = null)
    {
        Key = key;
        Value = value;
    }

    public string Key { get; }

    /// <summary>Leaf value; null for a block.</summary>
    public string? Value { get; }

    public IReadOnlyList<KeyValues> Children => _children;

    /// <summary>First child with the given key (case-insensitive), or null.</summary>
    public KeyValues? this[string key] =>
        _children.FirstOrDefault(c => string.Equals(c.Key, key, StringComparison.OrdinalIgnoreCase));

    public static KeyValues Parse(string text)
    {
        var root = new KeyValues(string.Empty);
        var tokens = Tokenize(text).ToList();
        var pos = 0;
        ParseBlock(root, tokens, ref pos, topLevel: true);
        return root;
    }

    private static void ParseBlock(KeyValues parent, List<Token> tokens, ref int pos, bool topLevel)
    {
        while (pos < tokens.Count)
        {
            var token = tokens[pos++];
            if (token.Kind == TokenKind.Close)
            {
                if (topLevel)
                    continue; // tolerate stray braces
                return;
            }

            if (token.Kind != TokenKind.String)
                continue;

            var key = token.Text;
            SkipConditionals(tokens, ref pos);
            if (pos >= tokens.Count)
                return;

            var next = tokens[pos];
            if (next.Kind == TokenKind.Open)
            {
                pos++;
                var block = new KeyValues(key);
                ParseBlock(block, tokens, ref pos, topLevel: false);
                parent._children.Add(block);
            }
            else if (next.Kind == TokenKind.String)
            {
                pos++;
                parent._children.Add(new KeyValues(key, next.Text));
            }

            SkipConditionals(tokens, ref pos);
        }
    }

    private static void SkipConditionals(List<Token> tokens, ref int pos)
    {
        while (pos < tokens.Count && tokens[pos].Kind == TokenKind.Conditional)
            pos++;
    }

    private enum TokenKind { String, Open, Close, Conditional }

    private readonly record struct Token(TokenKind Kind, string Text);

    private static IEnumerable<Token> Tokenize(string text)
    {
        var i = 0;
        while (i < text.Length)
        {
            var c = text[i];
            if (char.IsWhiteSpace(c))
            {
                i++;
            }
            else if (c == '/' && i + 1 < text.Length && text[i + 1] == '/')
            {
                while (i < text.Length && text[i] != '\n')
                    i++;
            }
            else if (c == '{')
            {
                i++;
                yield return new Token(TokenKind.Open, "{");
            }
            else if (c == '}')
            {
                i++;
                yield return new Token(TokenKind.Close, "}");
            }
            else if (c == '[')
            {
                var end = text.IndexOf(']', i);
                end = end < 0 ? text.Length : end + 1;
                yield return new Token(TokenKind.Conditional, text[i..end]);
                i = end;
            }
            else if (c == '"')
            {
                i++;
                var sb = new StringBuilder();
                while (i < text.Length && text[i] != '"')
                {
                    if (text[i] == '\\' && i + 1 < text.Length)
                    {
                        i++;
                        sb.Append(text[i] switch { 'n' => '\n', 't' => '\t', var other => other });
                    }
                    else
                    {
                        sb.Append(text[i]);
                    }
                    i++;
                }
                i++; // closing quote
                yield return new Token(TokenKind.String, sb.ToString());
            }
            else
            {
                var start = i;
                while (i < text.Length && !char.IsWhiteSpace(text[i]) && text[i] is not ('{' or '}' or '"'))
                    i++;
                yield return new Token(TokenKind.String, text[start..i]);
            }
        }
    }
}
