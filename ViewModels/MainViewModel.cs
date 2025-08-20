using System.Windows.Input;
using TeamShiftScheduler.Views;

namespace TeamShiftScheduler.ViewModels
{
    public class MainViewModel
    {
        public ICommand OpenEmployeeCommand { get; }
        public ICommand OpenShiftTypeCommand { get; }

        public MainViewModel()
        {
            OpenEmployeeCommand = new RelayCommand(OpenEmployeeView);
            OpenShiftTypeCommand = new RelayCommand(OpenShiftTypeWindow);
        }

        private void OpenEmployeeView()
        {
            var window = new EmployeeView();
            window.Show();
        }

        private void OpenShiftTypeWindow()
        {
            var window = new ShiftTypeWindow();
            window.Show();
        }
    }
}
