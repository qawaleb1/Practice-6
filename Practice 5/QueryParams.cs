using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_5
{
    public class QueryParams
    {
        public string Folder {  get; set; }
        public string FileName { get; set; }
        public int SkipLines { get; set; }
        public int TakeLines { get; set; }
        public string[] Columns { get; set; }
        public bool ShowAllColumns => Columns.Length == 1 && Columns[0] == "*";

        public static QueryParams ParseCommandLineArgs(string[] args)
        {
            return new QueryParams
            {
                Folder = args[0],
                FileName = args[1],
                SkipLines = int.Parse(args[2].Split(',')[0]),
                TakeLines = int.Parse(args[2].Split(',')[1]),
                Columns = args[3].Split(',')
            };
        }
        public static QueryParams AskUserForParameters()
        {
            Console.WriteLine("Введите параметры запроса:");
            Console.WriteLine(new string('-', 30));

            Console.Write("Папка с таблицами: ");
            string folder = Console.ReadLine();

            Console.Write("Имя файла таблицы: ");
            string fileName = Console.ReadLine();

            Console.Write("Сколько строк пропустить: ");
            int skip = int.Parse(Console.ReadLine());

            Console.Write("Сколько строк взять: ");
            int take = int.Parse(Console.ReadLine());

            Console.Write("Столбцы (через запятую или *): ");
            string columnsInput = Console.ReadLine();

            return new QueryParams
            {
                Folder = folder,
                FileName = fileName,
                SkipLines = skip,
                TakeLines = take,
                Columns = columnsInput.Split(',')
            };
        }
    }
}
