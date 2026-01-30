using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_5
{
    public class FileFinder
    {
        public string FileFind(string folder, string fileName)
        {
            if (!Directory.Exists(folder))
            {
                throw new DirectoryNotFoundException("Путь не найден");
            }
            string[] allFiles = Directory.GetFiles(folder);
            string foundFile = null;
            foreach (string file in allFiles)
            {
                string fileNameOnly = Path.GetFileName(file);
                if (fileNameOnly.Equals(fileName, StringComparison.OrdinalIgnoreCase))
                {
                    foundFile = file;
                    break;
                }
            }
            if (foundFile == null)
            {
                throw new Exception("Файл не найден");
            }
            return foundFile;
        }
        public char GetDelimiter(string fileName)
        {
            string extensionFile = Path.GetExtension(fileName).ToLower();
            return extensionFile switch
            {
                ".csv" => ';',
                ".tsv" => '\t',
                _ => throw new Exception("Неизвестный разделитель")
            };
        }
    }
}
