# Sensor Manager module guide

This guide describes the reusable data-processing and file-storage APIs in the `SensorManager` namespace. The generated XML API reference is written to `bin\<Configuration>\net10.0-windows\SensorManager.xml` when the project is built.

## Dataset shape

All processing APIs use a `string[,]` rectangular array. Row `0` contains the column names; rows `1` onward contain sensor records. Keep all records in a dataset the same width. For example:

```text
SensorID | TemperatureC | HumidityPercent
1001     | 18           | 42
1002     | 19           | 45
```

## Loading and saving

`FileStorage` loads `.bin`, `.dat`, and `.csv` files. `.bin` is the format written by `SaveData`; `.dat` and `.csv` are read as delimiter-separated text. The text readers currently split rows on commas and do not support quoted CSV fields containing commas.

```csharp
using SensorManager;

var storage = new FileStorage("data.bin");
var datasets = new List<string[,]>();

// Adds the dataset to this same list only after the file has been read successfully.
storage.LoadData(@"C:\Data\sensors.bin", datasets);

string[,] currentDataset = datasets[0];
storage.SaveData(@"C:\Data\sensors-copy.bin", currentDataset);
```

The binary layout is: a 32-bit row count, a 32-bit column count, then each cell in row-major order written as a .NET `BinaryWriter` string. Files must be produced in that layout to be read by this module. Saving requires the destination extension to be `.bin`.

The loader throws exceptions for unsupported extensions, missing files, malformed dimensions, inconsistent delimited-text row widths, or I/O failures. Callers should catch and report expected file and format errors at the UI or application boundary. When using the collection overload, the dataset is appended only after loading completes.

## Processing data

`DataProcessing` is a singleton, accessed through `DataProcessing.Instance`:

```csharp
DataProcessing processing = DataProcessing.Instance;

string[,] dataset = datasets[0];
string column = "TemperatureC";
dataset = processing.SortData(dataset, column);

if (processing.IsSorted(dataset, column))
{
	int gridRowIndex = processing.BinarySearch(dataset, column, 19);
	// -1 means no match; otherwise this is the zero-based row index shown in the grid.
}

string[] averages = processing.CalcAvarge(dataset);
```

Sorting and binary search operate on integer values in the chosen column. Binary search expects ascending order; use `IsSorted` to check this precondition. `SortData` modifies the supplied array in place and leaves the header row at index zero. Nonnumeric cells are not searchable as numbers. Averages are calculated independently for each column using cells parseable as numbers; columns without numeric values return `"N/A"`.

`ConvertToDataTable` converts a header-first dataset to a `DataTable` (without including the header as a data row). `ConvertToAverageDataTable` converts an array of average strings to a one-row `DataTable`, suitable for binding to a WPF grid.

## API reference

Build the project to generate `SensorManager.xml` alongside the assembly. It contains XML summaries and parameter/return descriptions for the public `DataProcessing` and `FileStorage` APIs and can be consumed by IDEs or documentation generators.
