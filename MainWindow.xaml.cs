using System.Text;
using System.Windows;
using System.Windows.Controls;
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
        private DateTime _popupClosedTime = DateTime.MinValue;

        public MainWindow()
        {
            InitializeComponent();
            MenuPopup.Closed += (s, e) => _popupClosedTime = DateTime.Now;
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            if ((DateTime.Now - _popupClosedTime).TotalMilliseconds < 200)
                return;

            MenuPopup.IsOpen = true;
        }

        private void MenuOption_Click(object sender, RoutedEventArgs e)
        {
            MenuPopup.IsOpen = false;

            if (sender == LoadDataButton)
            {
                // Load Data logic
            }
            else if (sender == SaveDataButton)
            {
                // Save Data logic
            }
            else if (sender == NextButton)
            {
                // Next logic
            }
            else if (sender == PreviousButton)
            {
                // Previous logic
            }
        }

    }
}