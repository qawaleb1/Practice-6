using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_5
{
    public class FileReader
    {
        public string[] ReadHeaders(string filePath, char delimiter)
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                string headerLine = 
                    reader.ReadLine();
                if (string.IsNullOrEmpty(headerLine))
                {
                    throw new Exception("Файл не корректен, не имеет заголовка");
                }
                return headerLine.Split(delimiter);
            }
        }
        public List<string[]> ReadWithPagination(string filePath, char delimiter, int skipLine, int takeLine)
        {
            var result = new List<string[]>();
            using (StreamReader reader = new StreamReader(filePath))
            {
                reader.ReadLine();
                int currentLine = 0;
                int takenLine = 0;
                while (!reader.EndOfStream && takenLine < takeLine)
                {
                    string line = reader.ReadLine();
                    currentLine++;
                    if (currentLine < skipLine) { continue; }
                    string[] cells = line.Split(delimiter);
                    result.Add(cells);
                    takenLine++;
                }
            }
            return result;
        }
    }
}
