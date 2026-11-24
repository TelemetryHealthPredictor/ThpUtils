using CsvHelper;
using MathNet.Numerics.LinearAlgebra;

namespace ThpUtils
{
    public static class CSVWriter
    {
        public static void WriteMatrix(string csvPath, Matrix<double> matrix)
        {
            using CsvWriter csvWriter = CsvWriter.ToFile(csvPath);

            for (int row = 0; row < matrix.RowCount; row++)
            {
                for (int column = 0; column < matrix.ColumnCount; column++)
                {
                    csvWriter.WriteField(matrix[row, column]);
                }

                csvWriter.EndRecord();
            }
        }

        public static void WriteVector(string csvPath, Vector<double> vector)
        {
            using CsvWriter csvWriter = CsvWriter.ToFile(csvPath);

            for (int i = 0; i < vector.Count; i++)
            {
                csvWriter.WriteField(vector[i]);
            }

            csvWriter.EndRecord();
        }

        public static void WriteDoubles(string csvPath, double[] values)
        {
            using CsvWriter csvWriter = CsvWriter.ToFile(csvPath);

            for (int i = 0; i < values.Length; i++)
            {
                csvWriter.WriteField(values[i]);
            }

            csvWriter.EndRecord();
        }

        public static void WriteStrings(string csvPath, string[] values)
        {
            using CsvWriter csvWriter = CsvWriter.ToFile(csvPath);

            for (int i = 0; i < values.Length; i++)
            {
                csvWriter.WriteField(values[i]);
            }

            csvWriter.EndRecord();
        }

        public static void Save<T>(string settingName, string path, T value, Action<string, T> writer)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException($"{settingName}: path is empty.", nameof(path));

            string? directory = Path.GetDirectoryName(Path.GetFullPath(path));

            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            writer(path, value);
        }
    }
}