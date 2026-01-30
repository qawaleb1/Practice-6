using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_5
{
    public class SelectColumns
    {
        public void AvailableColumns(string[] headers)
        {
            Console.WriteLine("Столбцы для выбора");
            for (int i = 0; i < headers.Length; i++)
            {
                Console.WriteLine($"{i + 1}, {headers[i]}");
            }
        }
        public List<string[]> FilterColumns(List<string[]> allRows, string[] selectedColumns, string[] allHeaders)
        {
            var result = new List<string[]>();
            foreach (string[] row in allRows)
            {
                var filteredRow = new List<string>();
                foreach (string columnName in selectedColumns)
                {
                    int columnIndex = FindColumnIndex(columnName, allHeaders);
                    if (columnIndex >= 0 && columnIndex < row.Length)
                    {
                        filteredRow.Add(row[columnIndex]);
                    }
                    else
                    {
                        filteredRow.Add("-");
                    }
                }
                result.Add(filteredRow.ToArray());
            }
            return result;    
        }
        private int FindColumnIndex(string columnName, string[] headers)
        {
            for (int i = 0; i < headers.Length; i++)
            {
                if (headers[i].Equals(columnName, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        } 
    }
}
