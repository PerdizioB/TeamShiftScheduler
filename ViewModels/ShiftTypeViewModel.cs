using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using TeamShiftScheduler.Data;
using TeamShiftScheduler.Models;

namespace TeamShiftScheduler.ViewModels
{
    public class ShiftTypeViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private ObservableCollection<ShiftType> shiftTypes;
        private readonly AppDbContext _context;

        public ObservableCollection<ShiftType> ShiftTypes
        {
            get => shiftTypes;
            set
            {
                shiftTypes = value;
                OnPropertyChanged(nameof(ShiftTypes));
            }
        }

        private ShiftType selectedShiftType;
        public ShiftType SelectedShiftType
        {
            get => selectedShiftType;
            set
            {
                selectedShiftType = value;
                OnPropertyChanged(nameof(SelectedShiftType));
                // Para atualizar os comandos que dependem do SelectedShiftType
                RaiseCanExecuteChanged();
            }
        }

        // Comandos para botões
        public ICommand AddShiftCommand { get; }
        public ICommand UpdateShiftCommand { get; }
        public ICommand DeleteShiftCommand { get; }

        public ShiftTypeViewModel()
        {
            _context = new AppDbContext();

            // Carrega do banco
            ShiftTypes = new ObservableCollection<ShiftType>(_context.ShiftTypes.ToList());

            AddShiftCommand = new RelayCommand(() => AddShift());
            UpdateShiftCommand = new RelayCommand(() => UpdateShift(), () => SelectedShiftType != null);
            DeleteShiftCommand = new RelayCommand(() => DeleteShift(), () => SelectedShiftType != null);
        }
        private void AddShift()
        {
            var newShift = new ShiftType
            {
                Name = "New Shift",
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(17, 0, 0),
                DurationHours = 8,
                DaysOffAfterShift = 2
            };

            _context.ShiftTypes.Add(newShift);
            _context.SaveChanges();

            ShiftTypes.Add(newShift);
            SelectedShiftType = newShift;
        }

        private void UpdateShift()
        {
            if (SelectedShiftType != null)
            {
                _context.ShiftTypes.Update(SelectedShiftType);
                _context.SaveChanges();
                OnPropertyChanged(nameof(ShiftTypes));
            }
        }

        private void DeleteShift()
        {
            if (SelectedShiftType != null)
            {
                _context.ShiftTypes.Remove(SelectedShiftType);
                _context.SaveChanges();

                ShiftTypes.Remove(SelectedShiftType);
                SelectedShiftType = null;
            }
        }

        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        // Para avisar que o CanExecute mudou nos comandos que dependem do SelectedShiftType
        private void RaiseCanExecuteChanged()
        {
            (UpdateShiftCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (DeleteShiftCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }
    }
}
