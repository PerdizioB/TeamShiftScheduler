using System.Windows;
using TeamShiftScheduler.ViewModels;

namespace TeamShiftScheduler.Views
{
    public partial class ShiftTypeWindow : Window
    {
        public ShiftTypeWindow()
        {
            InitializeComponent();
            DataContext = new ShiftTypeViewModel();
        }

    }
}
