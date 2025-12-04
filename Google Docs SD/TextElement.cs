
namespace Google_Docs_SD
{
    internal class TextElement(string text) : DocumentElement
    {
        public string Text { get; } = text;

        public string Render()
        {
            return $"Rendering Text Element: TEXT {Text}";
        }
    }
}
