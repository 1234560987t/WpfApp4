using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using WpfApp4.Helper;
using WpfApp4.Model;
using WpfApp4.ViewModel;

namespace WpfApp4.View
{
    /// <summary>
    /// Логика взаимодействия для WindowEmployee.xaml
    /// </summary>
    public partial class WindowEmployee : Window
    {
        private PersonViewModel vmPerson;


        public WindowEmployee(PersonViewModel viewModel)
        {
            InitializeComponent();
            vmPerson = viewModel;
            DataContext = vmPerson;

            RoleViewModel vmRole = new RoleViewModel();
            lvEmployee.ItemsSource = vmPerson.ListPersonDpo;


            List<Role> roles = vmRole.ListRole.ToList();


            UpdateListPersonDpo(roles);
        }

        private void UpdateListPersonDpo(List<Role> roles)
        {
            vmPerson.ListPersonDpo.Clear();
            foreach (var p in vmPerson.ListPerson)
            {
                var rol = roles.Find(r => r.Id == p.RoleId);
                if (rol != null)
                {
                    vmPerson.ListPersonDpo.Add(new PersonDPO
                    {
                        Id = p.Id,
                        RoleName = rol.NameRole,
                        FirstName = p.FirstName,
                        LastName = p.LastName,
                        Birthday = p.Birthday
                    });
                }
            }
        }

        private void lvEmployee_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
