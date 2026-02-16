using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using WpfApp4.Helper;
using WpfApp4.Model;
using WpfApp4.View;

namespace WpfApp4.ViewModel
{
    public class RoleViewModel : INotifyPropertyChanged
    {
        private Role selectedRole;

        public Role SelectedRole
        {
            get { return selectedRole; }
            set
            {
                selectedRole = value;
                OnPropertyChanged(nameof(SelectedRole));
            }
        }

        public ObservableCollection<Role> ListRole { get; set; } = new ObservableCollection<Role>();

        public RoleViewModel()
        {
            ListRole.Add(new Role { Id = 1, NameRole = "Директор" });
            ListRole.Add(new Role { Id = 2, NameRole = "Бухгалтер" });
            ListRole.Add(new Role { Id = 3, NameRole = "Менеджер" });
        }

        private RelayCommand addRole;
        public RelayCommand AddRole
        {
            get
            {
                return addRole ?? (addRole = new RelayCommand(obj =>
                {
                    WindowNewRole wnRole = new WindowNewRole { Title = "Новая должность" };
                    Role role = new Role { Id = MaxId() + 1 };
                    wnRole.DataContext = role;

                    if (wnRole.ShowDialog() == true)
                    {
                        ListRole.Add(role);
                        SelectedRole = role;
                    }
                }));
            }
        }

        private RelayCommand editRole;
        public RelayCommand EditRole
        {
            get
            {
                return editRole ?? (editRole = new RelayCommand(obj =>
                {
                    if (SelectedRole == null) return;

                    WindowNewRole wnRole = new WindowNewRole { Title = "Редактирование должности" };
                    Role tempRole = SelectedRole.ShallowCopy();
                    wnRole.DataContext = tempRole;

                    if (wnRole.ShowDialog() == true)
                    {
                        SelectedRole.NameRole = tempRole.NameRole;
                    }
                }, obj => SelectedRole != null && ListRole.Count > 0));
            }
        }

        private RelayCommand deleteRole;
        public RelayCommand DeleteRole
        {
            get
            {
                return deleteRole ?? (deleteRole = new RelayCommand(obj =>
                {
                    if (SelectedRole == null) return;

                    MessageBoxResult result = MessageBox.Show(
                        $"Удалить данные по должности: {SelectedRole.NameRole}?",
                        "Предупреждение",
                        MessageBoxButton.OKCancel,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.OK)
                    {
                        ListRole.Remove(SelectedRole);
                    }
                }, obj => SelectedRole != null && ListRole.Count > 0));
            }
        }

        private int MaxId() => ListRole.Any() ? ListRole.Max(r => r.Id) : 0;

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}