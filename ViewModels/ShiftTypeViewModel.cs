using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using TeamShiftScheduler.Data;
using TeamShiftScheduler.Models;

namespace TeamShiftScheduler.ViewModels
{
    public class ShiftTypeViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private readonly AppDbContext _context;
        private ObservableCollection<ShiftType> shiftTypes;
        private ShiftType selectedShiftType;

        public ObservableCollection<ShiftType> ShiftTypes
        {
            get => shiftTypes;
            set
            {
                shiftTypes = value;
                OnPropertyChanged(nameof(ShiftTypes));
            }
        }

        public ShiftType SelectedShiftType
        {
            get => selectedShiftType;
            set
            {
                if (selectedShiftType != null)
                    selectedShiftType.PropertyChanged -= ShiftType_PropertyChanged;

                selectedShiftType = value;

                if (selectedShiftType != null)
                    selectedShiftType.PropertyChanged += ShiftType_PropertyChanged;

                OnPropertyChanged(nameof(SelectedShiftType));
                RaiseCanExecuteChanged();
            }
        }

        // Comandos
        public ICommand AddShiftCommand { get; }
        public ICommand UpdateShiftCommand { get; }
        public ICommand DeleteShiftCommand { get; }
        public ICommand SaveAllShiftsCommand { get; }


        public ShiftTypeViewModel()
        {
            _context = new AppDbContext();
            ShiftTypes = new ObservableCollection<ShiftType>(_context.ShiftTypes.ToList());

            AddShiftCommand = new RelayCommand(AddShift);
            SaveAllShiftsCommand = new RelayCommand(SaveAllShifts);
            UpdateShiftCommand = new RelayCommand(UpdateShift, () => SelectedShiftType != null);
            DeleteShiftCommand = new RelayCommand(DeleteShift, () => SelectedShiftType != null);
        }

        private void AddShift()
        {
            var newShift = new ShiftType
            {
                Name = "New Shift",
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(17, 0, 0)
            };

            // Só adiciona na lista do ObservableCollection
            ShiftTypes.Add(newShift);
            SelectedShiftType = newShift;
        }
        private void SaveAllShifts()
        {
            try
            {
                foreach (var shift in ShiftTypes)
                {
                    if (shift.Id == 0) // Novo shift ainda não salvo no banco
                    {
                        _context.ShiftTypes.Add(shift);
                    }
                    else
                    {
                        _context.ShiftTypes.Update(shift);
                    }
                }

                _context.SaveChanges();

                System.Windows.MessageBox.Show("All shifts were saved successfully!",
                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error while saving shifts: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void UpdateShift()
        {
            if (SelectedShiftType != null)
            {
                // Atualiza DaysOff antes de salvar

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

        private void ShiftType_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ShiftType.StartTime) || e.PropertyName == nameof(ShiftType.EndTime))
            {
                OnPropertyChanged(nameof(SelectedShiftType));
                OnPropertyChanged(nameof(SelectedShiftType.DurationHours));
                OnPropertyChanged(nameof(SelectedShiftType.DaysOffAfterShift));
            }
        }

        private int CalculateDaysOff(TimeSpan start, TimeSpan end)
        {
            var duration = end - start;
            if (duration.TotalHours < 0) // passou da meia-noite
                duration += TimeSpan.FromHours(24);

            return duration.TotalHours <= 8 ? 2 : 3;
        }

        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private void RaiseCanExecuteChanged()
        {
            (UpdateShiftCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (DeleteShiftCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }
    }
}
