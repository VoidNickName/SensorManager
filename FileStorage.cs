using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SensorManager
{
    /// <summary>Loads sensor datasets and saves datasets in the supported file formats.</summary>
    public class FileStorage
    {
        /// <summary>Gets the path supplied when this storage instance was created.</summary>
        public string path { get; private set; }

        /// <summary>Creates a storage helper associated with the supplied path.</summary>
        /// <param name="path">The initial path associated with this instance.</param>
        public FileStorage(string path)
        {
            this.path = path;
        }

        /// <summary>Loads a dataset and appends it to the caller-provided collection.</summary>
        /// <param name="path">The source .bin, .dat, or .csv file path.</param>
        /// <param name="datasets">The collection that receives the loaded dataset after a successful read.</param>
        /// <exception cref="ArgumentNullException"><paramref name="datasets"/> is null.</exception>
        /// <exception cref="IOException">The source file cannot be read.</exception>
        /// <exception cref="InvalidDataException">The file format or contents are invalid.</exception>
        public void LoadData(string path, List<string[,]> datasets)
        {
            ArgumentNullException.ThrowIfNull(datasets);
            // Add only after parsing succeeds, so a failed load cannot add partial data.
            string[,] loadedData = LoadData(path);
            datasets.Add(loadedData);
        }

        /// <summary>Loads a single dataset from a supported file.</summary>
        /// <param name="path">The source .bin, .dat, or .csv file path.</param>
        /// <returns>The loaded data as a two-dimensional array with column names in row zero.</returns>
        /// <exception cref="IOException">The source file cannot be read.</exception>
        /// <exception cref="InvalidDataException">The extension or file contents are unsupported or invalid.</exception>
        public string[,] LoadData(string path)
        {
            // Keep legacy text .dat and optional .csv loading separate from binary .bin files.
            string extension = Path.GetExtension(path).ToLower();
            return extension switch
            {
                ".bin" => LoadBinary(path),
                ".dat" => LoadDat(path),
                ".csv" => LoadCSV(path),
                _ => throw new InvalidDataException("Unsupported file format. Only .bin, .dat, and .csv files are supported."),
            };
        }

        private string[,] LoadDat(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"The file at path {path} does not exist.");
            if (Path.GetExtension(path).ToLower() != ".dat")
                throw new InvalidDataException("The file must be a .dat file.");
            var lines = File.ReadAllLines(path);
            if (lines.Length == 0)
                throw new InvalidDataException("The file is empty.");
            int rowCount = lines.Length;
            int colCount = lines[0].Split(',').Length;
            string[,] data = new string[rowCount, colCount];
            for (int i = 0; i < rowCount; i++)
            {
                var columns = lines[i].Split(',');
                if (columns.Length != colCount)
                    throw new InvalidDataException($"Row {i} does not have the expected number of columns.");
                for (int j = 0; j < colCount; j++)
                {
                    data[i, j] = columns[j];
                }
            }
            return data;
        }

        private string[,] LoadBinary(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"The file at path {path} does not exist.");
            if (Path.GetExtension(path).ToLower() != ".bin")
                throw new InvalidDataException("The file must be a .bin file.");

            using var stream = File.OpenRead(path);
            using var reader = new BinaryReader(stream, Encoding.UTF8);
            // The binary format starts with dimensions, followed by each cell as a string.
            int rowCount = reader.ReadInt32();
            int colCount = reader.ReadInt32();
            if (rowCount <= 0 || colCount <= 0)
                throw new InvalidDataException("The binary file contains invalid dimensions.");

            string[,] data = new string[rowCount, colCount];
            for (int row = 0; row < rowCount; row++)
            {
                for (int column = 0; column < colCount; column++)
                {
                    data[row, column] = reader.ReadString();
                }
            }

            return data;
        }

        private string[,] LoadCSV(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"The file at path {path} does not exist.");
            if (Path.GetExtension(path).ToLower() != ".csv")
                throw new InvalidDataException("The file must be a .csv file.");
            var lines = File.ReadAllLines(path);
            if (lines.Length == 0)
                throw new InvalidDataException("The file is empty.");
            int rowCount = lines.Length;
            int colCount = lines[0].Split(',').Length;
            string[,] data = new string[rowCount, colCount];
            for (int i = 0; i < rowCount; i++)
            {
                var columns = lines[i].Split(',');
                if (columns.Length != colCount)
                    throw new InvalidDataException($"Row {i} does not have the expected number of columns.");
                for (int j = 0; j < colCount; j++)
                {
                    data[i, j] = columns[j];
                }
            }
            return data;
        }

        /// <summary>Saves a dataset to the application's binary .bin format.</summary>
        /// <param name="path">The destination path, which must have a .bin extension.</param>
        /// <param name="data">The dataset to write, including its header row.</param>
        /// <exception cref="InvalidDataException">The destination does not use the .bin extension.</exception>
        /// <exception cref="IOException">The destination file cannot be written.</exception>
        public void SaveData(string path, string[,] data)
        {
            if (Path.GetExtension(path).ToLower() != ".bin")
                throw new InvalidDataException("The file must be a .bin file.");

            int rowCount = data.GetLength(0);
            int colCount = data.GetLength(1);
            using var stream = File.Create(path);
            using var writer = new BinaryWriter(stream, Encoding.UTF8);
            // Write dimensions first to match the layout expected by LoadBinary.
            writer.Write(rowCount);
            writer.Write(colCount);

            for (int row = 0; row < rowCount; row++)
            {
                for (int column = 0; column < colCount; column++)
                {
                    writer.Write(data[row, column]);
                }
            }
        }
    }
}
