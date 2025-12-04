
namespace Google_Docs_SD
{
    class Document
    {
        List<DocumentElement> elements = new List<DocumentElement>();

        public void AddElement(DocumentElement element)
        {
            elements.Add(element);
        }
        public void RemoveElement(DocumentElement element)
        {
            elements.Remove(element);
        }
        public string RenderDocument()
        {
            string renderedContent = "";
            foreach (var element in elements)
            {
                renderedContent += element.Render();
            }

            return renderedContent;
        }
    }
}
