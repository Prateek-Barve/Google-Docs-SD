using Google_Docs_SD;

// Initialize persistance with a concrete implementation.
// Example: If you have a class 'FilePersistance' that implements 'Persistance':
Persistance persistance1 = new SaveToFile();
Persistance persistance2 = new SaveToDB();

Document document = new Document();
DocumentEditor editor = new DocumentEditor(document, persistance1);
DocumentEditor editor2 = new DocumentEditor(document, persistance2);

editor.addText("Hello World!");
editor.addNewLine();
editor.addText("This is LLD for Google Docs or any document editor");
editor.addNewLine();
editor.addText("Content Before Tab");
editor.addTab();
editor.addText("Content After Tab");
editor.addNewLine();
editor.addText("Last Text Element like Footers");
editor.addNewLine();
editor.addImage("picture2.jpg");

editor2.addNewLine();
editor.addText("Hello World by 2nd word editor");
editor.addNewLine();
editor.addText("This is LLD for Google Docs or any document editor (By Second Editor)");
editor.addNewLine();
editor.addText("Content Before Tab");
editor.addTab();
editor.addText("Content After Tab");
editor.addNewLine();
editor.addText("Last Text Element like Footers (for second editor)");
editor.addNewLine();
editor.addImage("picture3.jpg");


Console.WriteLine(editor.renderDocument());

editor.saveDocument();