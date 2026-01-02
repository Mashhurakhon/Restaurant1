using System.Net;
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

namespace Restaurant_1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Employee employee = new Employee();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string menuItem = egg.IsChecked == true ? "egg" : "chicken";
            int quantity = int.Parse(tbox.Text);
            object newRequest = employee.NewRequest(menuItem, quantity);
            insRes.Content = employee.Inspect(newRequest);
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                object copiedRequest = employee.CopyRequest();
                insRes.Content = employee.Inspect(copiedRequest);
            }
            catch (Exception ex)
            {
                resArea.Text = ex.Message;
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            try
            {
                object request = employee.newRequestInstance;
                string results = employee.PrepareFood(request);
                resArea.Text = results;
            }
            catch (Exception ex)
            {
                resArea.Text = ex.Message;
            }

        }
    }
}