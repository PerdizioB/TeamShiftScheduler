using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TeamShiftScheduler.Data;
using TeamShiftScheduler.Models;

namespace TeamShiftScheduler.ViewModels
{
    public class EmployeeViewModel : INotifyPropertyChanged
    {
        private string name;
        private string role;
        private string position;
        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ObservableCollection<Employee> Employees { get; set; } = new();
        public ObservableCollection<ShiftType> ShiftTypes { get; set; }
        private Employee selectedEmployee;
        private ShiftType selectedShiftType;


        public ShiftType SelectedShiftType
        {
            get => selectedShiftType;
            set
            {
                selectedShiftType = value;
                if (SelectedEmployee != null && value != null)
                {
                    SelectedEmployee.ShiftTypeId = value.Id;
                    SelectedEmployee.ShiftType = value;
                }
                OnPropertyChanged(nameof(SelectedShiftType));
            }
        }

        public string Name
        {
            get => name;
            set
            {
                name = value;
                OnPropertyChangedAndRaiseCanExecute();
            }
        }

        public string Role
        {
            get => role;
            set
            {
                role = value;
                OnPropertyChangedAndRaiseCanExecute();
            }
        }
        public string Position
        {
            get => position;
            set
            {
                position = value;
                OnPropertyChangedAndRaiseCanExecute();
            }
        }

        public Employee SelectedEmployee
        {
            get => selectedEmployee;
            set
            {
               
                    selectedEmployee = value;
                    OnPropertyChanged(nameof(SelectedEmployee));
                }
            }
       

        public EmployeeViewModel()
        {

            AddCommand = new RelayCommand(AddEmployee, CanAdd);
            UpdateCommand = new RelayCommand(UpdateEmployee, CanUpdate);
            DeleteCommand = new RelayCommand(DeleteEmployee, CanDelete);
            LoadEmployees();
            LoadShiftTypes();
            using (var context = new AppDbContext())
            {
                ShiftTypes = new ObservableCollection<ShiftType>(context.ShiftTypes.ToList());
            } ;


        }

        private void LoadEmployees()
        {
            Employees.Clear();
            using var context = new AppDbContext();
            foreach (var emp in context.Employees)
                Employees.Add(emp);
        }
        private void LoadShiftTypes()
        {
            using var context = new AppDbContext();
            ShiftTypes = new ObservableCollection<ShiftType>(context.ShiftTypes.ToList());
        }

        private bool CanAdd() =>
            !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Role);

        private void AddEmployee()
        {
            using var context = new AppDbContext();

            var employee = new Employee {

                Name = Name,
                Position = Position,
                Role = Role,
                ShiftTypeId= SelectedShiftType?.Id

            };
            context.Employees.Add(employee);
            context.SaveChanges();

            Employees.Add(employee);
            ClearFields();
        }

        private bool CanUpdate() => SelectedEmployee != null && CanAdd();

        private void UpdateEmployee()
        {
            using var context = new AppDbContext();
            var employee = context.Employees.Find(SelectedEmployee.Id);
            if (employee != null)
            {
                employee.Name = Name;
                employee.Position = Role;
                context.SaveChanges();

                var index = Employees.IndexOf(SelectedEmployee);
                Employees[index] = employee;
                SelectedEmployee = null;
                ClearFields();
            }
        }

        private bool CanDelete() => SelectedEmployee != null;

        private void DeleteEmployee()
        {
            using var context = new AppDbContext();
            var employee = context.Employees.Find(SelectedEmployee.Id);
            if (employee != null)
            {
                context.Employees.Remove(employee);
                context.SaveChanges();

                Employees.Remove(SelectedEmployee);
                ClearFields();
            }
        }

        private void ClearFields()
        {
            Name = string.Empty;
            Role = string.Empty;
            SelectedEmployee = null;
        }

        private void OnPropertyChangedAndRaiseCanExecute([CallerMemberName] string propertyName = null)
        {
            OnPropertyChanged(propertyName);
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}
