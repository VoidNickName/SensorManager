using Microsoft.Win32;
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SensorManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Datasets loaded during this session; currentArray selects the one being displayed.
        private List<string[,]> data = new List<string[,]>();
        private DataProcessing dataProcessing = DataProcessing.Instance;
        private FileStorage fileStorage = new("data.bin"); // Example path, adjust as needed
        private int currentArray = 0;

        private DateTime _popupClosedTime = DateTime.MinValue;

        public MainWindow()
        {
            InitializeComponent();
            MenuPopup.Closed += (s, e) => _popupClosedTime = DateTime.Now;
        }

        public void Display()
        {
            String[,] array = data[currentArray];

            // Rebuild both grids and the search-column list whenever the active dataset changes.
            DataTable dt = dataProcessing.ConvertToDataTable(array);
            SensorDataGrid.ItemsSource = dt.DefaultView;
            SensorDataGrid.Loaded -= ApplySensorColors;
            SensorDataGrid.Loaded += ApplySensorColors;
            SensorDataGrid.ItemContainerGenerator.StatusChanged -= SensorGridStatusChanged;
            SensorDataGrid.ItemContainerGenerator.StatusChanged += SensorGridStatusChanged;

            String[] averages = dataProcessing.CalcAvarge(array);
            dt = dataProcessing.ConvertToAverageDataTable(averages);
            AverageDataGrid.ItemsSource = dt.DefaultView;

            int cols = array.GetLength(1);
            List<String> comboBoxOptions = new List<string>();
            for (int c = 0; c < cols; c++) {
                comboBoxOptions.Add(array[0, c]);
            }
            SearchComboBox.ItemsSource = comboBoxOptions;
            SearchComboBox.SelectedIndex = 0;
        }

        public void Previous()
        {
            if (data.Count == 0)
            {
                Feedback("Please load data first.");
                return;
            }

            if (currentArray > 0)
            {
                currentArray--;
                Display();
                FeedbackLabel.Content = "Moved to the previous data set.";
            }
            else
            {
                Feedback("This is the first data set.");
            }
        }

        private void DeleteCurrentDataSet()
        {
            if (data.Count == 0)
            {
                Feedback("Please load data before deleting.");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                this,
                "Delete the current data set from this session?",
                "Delete Data Set",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            data.RemoveAt(currentArray);
            if (data.Count == 0)
            {
                currentArray = 0;
                SensorDataGrid.ItemsSource = null;
                AverageDataGrid.ItemsSource = null;
                SearchComboBox.ItemsSource = null;
                SearchComboBox.SelectedIndex = -1;
            }
            else
            {
                currentArray = Math.Min(currentArray, data.Count - 1);
                Display();
            }

            FeedbackLabel.Content = "Current data set deleted.";
        }

        public void Next()
        {
            if (data.Count == 0)
            {
                Feedback("Please load data first.");
                return;
            }

            if (data.Count - 1 > currentArray)
            {
                currentArray++;
                Display();
                FeedbackLabel.Content = "Moved to the next data set.";
            }
            else
            {
                Feedback("This is the last data set.");
            }
        }

        public void Load()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Select a Data or CSV File",
                Filter = "Binary files (*.bin)|*.bin|Data files (*.dat)|*.dat|CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    string selectedFilePath = openFileDialog.FileName;
                    fileStorage.LoadData(selectedFilePath, data);
                    // The loader appends only after a successful read, so this is the new dataset.
                    currentArray = data.Count - 1;
                    Display();
                    FeedbackLabel.Content = "Data loaded successfully.";
                }
                catch (Exception ex)
                {
                    Feedback($"Unable to load data: {ex.Message}");
                }
            }
        }

        public void Save()
        {
            if (data.Count == 0)
            {
                Feedback("Please load data before saving.");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Title = "Save current data as Binary File",
                Filter = "Binary files (*.bin)|*.bin",
                DefaultExt = ".bin",
                AddExtension = true,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    string selectedFilePath = saveFileDialog.FileName;
                    fileStorage.SaveData(selectedFilePath, data[currentArray]);
                    FeedbackLabel.Content = "Data saved successfully.";
                }
                catch (Exception ex)
                {
                    Feedback($"Unable to save data: {ex.Message}");
                }
            }
        }

        private void Feedback(string message)
        {
            FeedbackLabel.Content = message;
            MessageBox.Show(message);
        }

        public void Search()
        {
            if (data.Count == 0)
            {
                Feedback("Please load data first.");
                return;
            }

            if (SearchComboBox.SelectedItem == null)
            {
                Feedback("Please select a column to search.");
                return;
            }

            if (!int.TryParse(SearchTextBox.Text, out int searchQuery))
            {
                Feedback("Please enter a valid whole number.");
                return;
            }

            string[,] array = data[currentArray];
            string searchColumn = SearchComboBox.SelectedItem.ToString();
            if (!dataProcessing.IsSorted(array, searchColumn))
            {
                Feedback("Please first sort the table.");
                return;
            }

            int searchResult = dataProcessing.BinarySearch(array, searchColumn, searchQuery);
            if (searchResult >= 0)
            {
                SensorDataGrid.SelectedIndex = searchResult;
                SensorDataGrid.ScrollIntoView(SensorDataGrid.SelectedItem);
                Feedback($"Found {searchQuery} in {searchColumn}.");
            }
            else
            {
                SensorDataGrid.SelectedIndex = -1;
                Feedback($"No result found for {searchQuery} in {searchColumn}.");
            }
        }

        private void Sort()
        {
            if (data.Count == 0)
            {
                Feedback("Please load data before sorting.");
                return;
            }

            if (SearchComboBox.SelectedItem == null)
            {
                Feedback("Please select a column to sort.");
                return;
            }

            string column = SearchComboBox.SelectedItem.ToString();
            data[currentArray] = dataProcessing.SortData(data[currentArray], column);
            Display();
            SearchComboBox.SelectedItem = column;
            FeedbackLabel.Content = $"Sorted data by {column}.";
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            // Ignore the click that can immediately follow the popup closing over the button.
            if ((DateTime.Now - _popupClosedTime).TotalMilliseconds < 200)
                return;

            MenuPopup.IsOpen = true;
        }

        private void MenuOption_Click(object sender, RoutedEventArgs e)
        {
            MenuPopup.IsOpen = false;

            if (sender == LoadDataButton)
            {
                Load();
            }
            else if (sender == SaveDataButton)
            {
                Save();
            }
            else if (sender == SortButton)
            {
                Sort();
            }
            else if (sender == NextButton)
            {
                Next();
            }
            else if (sender == PreviousButton)
            {
                Previous();
            }
            else if (sender == DeleteDataButton)
            {
                DeleteCurrentDataSet();
            }
        }

        private void LeftButton_Click(object sender, RoutedEventArgs e)
        {
            Previous();
        }

        private void RightButton_Click(object sender, RoutedEventArgs e)
        {
            Next();
        }

        private void LimitTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            const string invalidLimitsMessage = "Lower limit cannot be greater than upper limit.";
            if (double.TryParse(LowerLimitTextBox.Text, out double lowerLimit)
                && double.TryParse(UpperLimitTextBox.Text, out double upperLimit)
                && lowerLimit > upperLimit)
            {
                FeedbackLabel.Content = invalidLimitsMessage;
                return;
            }

            if (FeedbackLabel.Content?.ToString() == invalidLimitsMessage)
            {
                FeedbackLabel.Content = string.Empty;
            }

            ApplySensorColors();
        }

        private void ApplySensorColors(object sender, RoutedEventArgs e)
        {
            ApplySensorColors();
        }

        private void SensorGridStatusChanged(object sender, EventArgs e)
        {
            ApplySensorColors();
        }

        private void ApplySensorColors()
        {
            if (!double.TryParse(LowerLimitTextBox.Text, out double lowerLimit)
                || !double.TryParse(UpperLimitTextBox.Text, out double upperLimit)
                || lowerLimit > upperLimit || data.Count == 0)
            {
                return;
            }

            // Grid rows omit the source header row, so add one when reading corresponding values.
            for (int rowIndex = 0; rowIndex < SensorDataGrid.Items.Count; rowIndex++)
            {
                DataGridRow row = (DataGridRow)SensorDataGrid.ItemContainerGenerator.ContainerFromIndex(rowIndex);
                if (row == null)
                {
                    continue;
                }

                for (int columnIndex = 0; columnIndex < SensorDataGrid.Columns.Count; columnIndex++)
                {
                    DataGridCell cell = SensorDataGrid.Columns[columnIndex].GetCellContent(row)?.Parent as DataGridCell;
                    if (cell == null || !double.TryParse(data[currentArray][rowIndex + 1, columnIndex], out double value))
                    {
                        continue;
                    }

                    // Use the configured three-state palette for each numeric sensor value.
                    cell.Background = value < lowerLimit ? (Brush)FindResource("SensorLowBrush")
                        : value > upperLimit ? (Brush)FindResource("SensorHighBrush")
                        : (Brush)FindResource("SensorGoodBrush");
                    cell.Foreground = (Brush)FindResource("PrimaryTextBrush");
                }
            }
        }

        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Search();
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            Search();
        }
    }
}