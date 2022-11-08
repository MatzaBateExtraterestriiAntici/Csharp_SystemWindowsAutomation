using TechTalk.SpecFlow;
using System.Collections.Generic;

namespace PowerShellScriptsAppAutomation.Environment.SpecFlow
{
    public class ObjectConverters
    {
        /// <summary>
        /// Return a List of string from a SpecFlow data table
        /// NOTE: In case the table has more than one column, the list entry (in string form) shall be split by using a comma (,).
        /// EXAMPLE: (table with one column) List<string>() { "abc", "def", "ghi", "123", "456", "789" }
        /// EXAMPLE: (table with two columns) List<string>() { "abc,def,ghi", "123,456,789" }
        /// </summary>
        /// <param name="table"> Table object to be used </param>
        /// <param name="indexOfRowColumns"> Expected index of the table columns to be used </param>
        /// <returns> Returns a List<string> object </returns>
        public static List<string> ConvertToStringFromSpecFlowTable(Table table, int indexOfRowColumns = 0)
        {
            string cellsValue = string.Empty;
            List<string> list = new List<string>();
            foreach (var row in table.Rows)
            {
                while (indexOfRowColumns >= 0)
                {
                    cellsValue += row[indexOfRowColumns].ToString();
                    if (indexOfRowColumns != 0)
                        cellsValue += ",";
                    indexOfRowColumns--;
                }
                list.Add(cellsValue);
                cellsValue = string.Empty;
            }
            return list;
        }
    }
}
