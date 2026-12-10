using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SensorManager
{
    class DataProcessing
    {
        // Shared processing instance used by the window.
        private static DataProcessing? _instance;

        private DataProcessing() { }

        public static DataProcessing Instance
        {
            get
            {
                _instance ??= new DataProcessing();
                return _instance;
            }
        }

        public int BinarySearch(string[,] array, string column, int value)
        {
            int rowCount = array.GetLength(0);
            int columnIndex = -1;
            for (int c = 0; c < array.GetLength(1); c++)
            {
                if (array[0, c] == column)
                {
                    columnIndex = c;
                    break;
                }
            }

            if (columnIndex < 0)
            {
                return -1;
            }

            // Row zero contains column names, so only data rows are searched.
            int left = 1;
            int right = rowCount - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                if (int.TryParse(array[mid, columnIndex], out int currentVal))
                {
                    if (currentVal == value)
                        return mid - 1; // Convert the array row to the displayed grid row (header excluded).

                    if (currentVal < value)
                        left = mid + 1;
                    else
                        right = mid - 1;
                }
                else
                {
                    right = mid - 1;
                }
            }

            return -1;
        }

        public bool IsSorted(string[,] array, string column)
        {
            int columnIndex = -1;
            for (int c = 0; c < array.GetLength(1); c++)
            {
                if (array[0, c] == column)
                {
                    columnIndex = c;
                    break;
                }
            }

            if (columnIndex < 0)
            {
                return false;
            }

            // Binary search requires ascending numeric values; nonnumeric rows must trail them.
            bool foundNonNumeric = false;
            int previousValue = 0;
            for (int r = 1; r < array.GetLength(0); r++)
            {
                if (int.TryParse(array[r, columnIndex], out int currentValue))
                {
                    if (foundNonNumeric || currentValue < previousValue)
                    {
                        return false;
                    }
                    previousValue = currentValue;
                }
                else
                {
                    foundNonNumeric = true;
                }
            }

            return true;
        }

        public String[,] SortData(String[,] array, string column)
        {
            int rowCount = array.GetLength(0);
            int colCount = array.GetLength(1);
            int columnIndex = -1;
            for (int c = 0; c < colCount; c++)
            {
                if (array[0, c] == column)
                {
                    columnIndex = c;
                    break;
                }
            }

            if (columnIndex < 0)
            {
                return array;
            }

            // Keep the header fixed and swap whole rows so each sensor record stays together.
            for (int r = 1; r < rowCount - 1; r++)
            {
                for (int k = 1; k < rowCount - r; k++)
                {
                    bool currentIsNumeric = int.TryParse(array[k, columnIndex], out int currentVal);
                    bool nextIsNumeric = int.TryParse(array[k + 1, columnIndex], out int nextVal);
                    if (nextIsNumeric && (!currentIsNumeric || currentVal > nextVal))
                    {
                        for (int c = 0; c < colCount; c++)
                        {
                            string temp = array[k, c];
                            array[k, c] = array[k + 1, c];
                            array[k + 1, c] = temp;
                        }
                    }
                }
            }
            return array;
        }


        public String[] CalcAvarge(String[,] array)
        {
            int rowCount = array.GetLength(0);
            int colCount = array.GetLength(1);
            String[] averages = new String[colCount];
            for (int c = 0; c < colCount; c++)
            {
                double sum = 0;
                int count = 0;
                // Skip the column-name row and average only cells that contain numbers.
                for (int r = 1; r < rowCount; r++)
                {
                    if (double.TryParse(array[r, c], out double value))
                    {
                        sum += value;
                        count++;
                    }
                }
                averages[c] = count > 0 ? (sum / count).ToString() : "N/A"; // Handle division by zero
            }
            return averages;
        }

        public DataTable ConvertToDataTable(string[,] data)
        {
            DataTable table = new DataTable();

            int rows = data.GetLength(0);
            int cols = data.GetLength(1);

            // 1. Add column headers
            for (int c = 0; c < cols; c++)
            {
                // Use the provided header, or fall back to a default name
                string header = (data[0, c] != null && c < data[0, c].Length)
                    ? data[0, c]
                    : $"Column {c + 1}";

                table.Columns.Add(header);
            }

            // 2. Populate rows from the 2D array
            for (int r = 1; r < rows; r++)
            {
                DataRow row = table.NewRow();
                for (int c = 0; c < cols; c++)
                {
                    row[c] = data[r, c];
                }
                table.Rows.Add(row);
            }

            return table;
        }

        public DataTable ConvertToAverageDataTable(string[] data)
        {
            DataTable table = new DataTable();

            if (data == null || data.Length == 0)
            {
                return table;
            }

            // DataTable requires internal columns to store row cells
            for (int c = 0; c < data.Length; c++)
            {
                table.Columns.Add();
            }

            table.Rows.Add(data);

            return table;
        }

    }
}
