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
using System.Windows.Shapes;
using WpfApp4.ViewModel;

namespace WpfApp4.View
{
    /// <summary>
    /// Логика взаимодействия для WindowRole.xaml
    /// </summary>
    public partial class WindowRole : Window
    {
        private RoleViewModel vmRole;


        public WindowRole(RoleViewModel viewModel)
        {

            InitializeComponent();
            vmRole = viewModel;
            DataContext = vmRole;


            lvRole.ItemsSource = vmRole.ListRole;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {

            vmRole.AddRole.Execute(null);
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {

            vmRole.EditRole.Execute(null);
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {

            vmRole.DeleteRole.Execute(null);
        }
    }
}
