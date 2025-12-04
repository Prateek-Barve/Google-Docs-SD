using System;
using System.IO;
namespace Google_Docs_SD
{
    class SaveToDB : Persistance
    {
        public void Save(string data)
        {
            Console.WriteLine($"Document saved to database with identifier: {data}");
        }
    }
}
