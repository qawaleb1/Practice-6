
using Practice_5;
using System;              

namespace Practice_5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Практика 6");
            Console.WriteLine("Простая СУБД для csv/tsv файлов\n");

            try
            {
                QueryParams parameters;
                if (args.Length == 4)
                {
                    parameters = QueryParams.ParseCommandLineArgs(args);
                }
                else
                {
                    parameters = QueryParams.AskUserForParameters();
                }

                DataBaseService dbService = new DataBaseService();
                dbService.ExecuteQuery(parameters);
            }
            catch (Exception error)
            {
                Console.WriteLine($"\n Ошибка: {error.Message}");
            }
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

    }
}