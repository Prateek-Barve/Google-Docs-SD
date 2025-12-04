
namespace Google_Docs_SD
{
    class DocumentEditor
    {
        Document doc;
        Persistance persistance;
        string renderedContent = "";
        public DocumentEditor(Document document, Persistance persistance)
        {
            doc = document;
            this.persistance = persistance;
        }

        public void addText(string text)
        {
            doc.AddElement(new TextElement(text));
        }
        public void addImage(string path)
        {
            doc.AddElement(new ImageElement(path));
        }
        public void addNewLine()
        {
            doc.AddElement(new NewLineElement());
        }
        public void addTab()
        {
            doc.AddElement(new TabSpaceElement());
        }

        public string renderDocument()
        {
            if(renderedContent == "")
            {
                renderedContent = doc.RenderDocument();
            }
            
            return renderedContent;
        }

        public void saveDocument()
        {
            persistance.Save(renderDocument());
        }
    }
}
