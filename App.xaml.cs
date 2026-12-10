using System.Configuration;
using System.Data;
using System.Windows;

namespace SensorManager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            EventManager.RegisterClassHandler(
                typeof(Window),
                FrameworkElement.LoadedEvent,
                new RoutedEventHandler(ApplyWindowTheme));
        }

        private void ApplyWindowTheme(object sender, RoutedEventArgs e)
        {
            if (sender is Window window &&
                window.ReadLocalValue(FrameworkElement.StyleProperty) == DependencyProperty.UnsetValue)
            {
                window.SetResourceReference(FrameworkElement.StyleProperty, typeof(Window));
            }
        }
    }

}
