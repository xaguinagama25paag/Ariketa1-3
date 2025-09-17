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

namespace Ariketa1_3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int i = 0;
        int uno;
        int dos;
        int tres;
        int cuatro;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Next(object sender, RoutedEventArgs e)
        {
            switch (i){ 
                case 0:
                    uno = int.Parse(textboxa.Text);
                    textua.Text = "Numero 2";
                    i++;
                    textboxa.Text = "";
                    break;
                case 1:
                    dos = int.Parse(textboxa.Text);
                    textua.Text = "Numero 3";
                    i++;
                    textboxa.Text = "";
                    break;
                case 2:
                    tres = int.Parse(textboxa.Text);
                    textua.Text = "Numero 4";
                    i++;
                    textboxa.Text = "";
                    break;
                case 3:
                    cuatro = int.Parse(textboxa.Text);
                    i = 0;
                    textua.Text = "Numero 1";
                    textboxa.Text = "";
                    Window1 win2 = new Window1((uno + (uno * dos) + (dos * tres) + (tres *
cuatro)) / 4);
                    win2.Show();
                    break;
            }
        }
        public void Sal(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}