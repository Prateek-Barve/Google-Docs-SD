
namespace Google_Docs_SD
{
    internal class ImageElement : DocumentElement
    {
        public string Path { get; }
        public ImageElement(string path)
        {
            Path = path;
        }


        public string Render()
        {
            return $"Rendering Image Element: IMAGE {Path}";
        }
    }
}
