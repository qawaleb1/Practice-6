using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_5
{
    public class DataBaseService
    {
        private readonly FileFinder fileFinder;
        private readonly FileReader fileReader;
        private readonly SelectColumns columnService;
        public DataBaseService()
        {
            fileFinder = new FileFinder();
            fileReader = new FileReader();
            columnService = new SelectColumns();
        }
        public void ExecuteQuery(QueryParams parameters)
        {
            Console.WriteLine(" Запуск запроса к базе данных");
            Console.WriteLine(new string('=', 40));

            Console.WriteLine($"Поиск файла: {parameters.FileName}");
            string filePath = fileFinder.FileFind(parameters.Folder, parameters.FileName);
            Console.WriteLine($" Найден: {Path.GetFileName(filePath)}");

            char delimiter = fileFinder.GetDelimiter(filePath);
            string delimiterDisplay = (delimiter == '\t') ? "TAB (табуляция)" : delimiter.ToString();
            Console.WriteLine($" Разделитель: {delimiterDisplay}");

            Console.WriteLine($"\n Чтение структуры таблицы...");
            string[] headers = fileReader.ReadHeaders(filePath, delimiter);
            Console.WriteLine($"Прочитано столбцов: {headers.Length}");

            columnService.AvailableColumns(headers);

            Console.WriteLine($"\n Чтение данных (пропустить: {parameters.SkipLines}, взять: {parameters.TakeLines})...");

            List<string[]> allData = fileReader.ReadWithPagination(
                filePath,
                delimiter,
                parameters.SkipLines,
                parameters.TakeLines
            );

            List<string[]> resultData;

            if (parameters.ShowAllColumns)
            {
                resultData = allData;
                Console.WriteLine(" Вывод ВСЕХ столбцов");
            }
            else
            {
                Console.WriteLine($" Фильтрация столбцов: {string.Join(", ", parameters.Columns)}");

                resultData = columnService.FilterColumns(
                    allData,
                    parameters.Columns,
                    headers
                );
            }

            DisplayResults(resultData, parameters);

            ShowStatistics(parameters, resultData.Count);
        }

        private void DisplayResults(List<string[]> data, QueryParams parameters)
        {
            Console.WriteLine("\nРезультаты запроса:");
            Console.WriteLine(new string('-', 60));

            if (data.Count == 0)
            {
                Console.WriteLine(" Нет данных для отображения");
                return;
            }

            foreach (string[] row in data)
            {

                Console.WriteLine(string.Join(" | ", row));
            }

            Console.WriteLine(new string('-', 60));
        }

        private void ShowStatistics(QueryParams parameters, int rowsDisplayed)
        {
            Console.WriteLine("\n Статистика:");
            Console.WriteLine($" Папка с данными: {parameters.Folder}");
            Console.WriteLine($" Таблица: {parameters.FileName}");
            Console.WriteLine($" Пропущено строк: {parameters.SkipLines}");
            Console.WriteLine($" Максимум для взятия: {parameters.TakeLines}");
            Console.WriteLine($" Фактически выведено: {rowsDisplayed} строк");

            if (parameters.ShowAllColumns)
            {
                Console.WriteLine($" Выбранные столбцы: ВСЕ (*)");
            }
            else
            {
                Console.WriteLine($" Выбранные столбцы: {string.Join(", ", parameters.Columns)}");
            }
        }
    }
}
