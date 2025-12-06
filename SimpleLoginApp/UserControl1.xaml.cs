using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SimpleLoginApp
{
    /// <summary>
    /// Interaction logic for UserControl1.xaml
    /// </summary>
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }
        private void LoginButtonClicked(object sender, RoutedEventArgs e)
        {
            var passwordEntered = Pass.Password;
            string name = Enter.Text;
            if(name == "student" && passwordEntered == "pass123")
            {
                MessageBox.Show("Добро пожаловать, student!");
                Pass.Clear();
                Enter.Clear();
            }
            else
            {
                MessageBox.Show("Неверные данные!");
            }
        }
    }
}
