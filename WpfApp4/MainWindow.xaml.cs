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
using WpfApp4.View;
using WpfApp4.ViewModel;
using WpfApp4.Model;
namespace WpfApp4
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private PersonViewModel personViewModel;
        private RoleViewModel roleViewModel;

        public MainWindow()
        {
            InitializeComponent();
            roleViewModel = new RoleViewModel();
            personViewModel = new PersonViewModel(roleViewModel);
        }

        private void Employee_OnClick(object sender, RoutedEventArgs e)
        {

            WindowEmployee wEmployee = new WindowEmployee(personViewModel);
            wEmployee.Show();
        }

        private void Role_OnClick(object sender, RoutedEventArgs e)
        {

            WindowRole wRole = new WindowRole(roleViewModel);
            wRole.Show();
        }
    }
}
