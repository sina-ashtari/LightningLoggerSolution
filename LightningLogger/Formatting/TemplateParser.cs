namespace LightningLogger.Formatting
{
    public static class TemplateParser
    {
        public static int Format(Span<char> destination, string template, object[] args)
        {
            int destIndex = 0;
            int argIndex = 0;

            for (int i = 0; i < template.Length; i++)
            {
                if (template[i] == '{' && i + 1 < template.Length && template[i + 1] != '{')
                {
                    var value = args[argIndex++]?.ToString() ?? string.Empty;
                    value.AsSpan().CopyTo(destination.Slice(destIndex));
                    destIndex += value.Length;

                    while (i < template.Length && template[i] != '}') i++;
                }
                else
                {
                    destination[destIndex++] = template[i];
                }
            }

            return destIndex;
        }
    }
}
