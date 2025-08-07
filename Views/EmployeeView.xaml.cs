using System.Windows;
using TeamShiftScheduler.ViewModels;

namespace TeamShiftScheduler.Views
{
    public partial class EmployeeView : Window
    {
        public EmployeeView()
        {
            InitializeComponent();
            DataContext = new EmployeeViewModel(); // conecta a ViewModel
        }
    }
}
