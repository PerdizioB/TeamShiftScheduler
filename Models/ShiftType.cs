using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace TeamShiftScheduler.Models
{
    public class ShiftType : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private string name;
        private TimeSpan startTime;
        private TimeSpan endTime;

        public int Id { get; set; }

        public string Name
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public TimeSpan StartTime
        {
            get => startTime;
            set
            {
                if (startTime != value)
                {
                    startTime = value;
                    OnPropertyChanged(nameof(StartTime));
                    OnPropertyChanged(nameof(DurationHours));
                    OnPropertyChanged(nameof(DaysOffAfterShift)); // notifica dependente
                }
            }
        }

        public TimeSpan EndTime
        {
            get => endTime;
            set
            {
                if (endTime != value)
                {
                    endTime = value;
                    OnPropertyChanged(nameof(EndTime));
                    OnPropertyChanged(nameof(DurationHours));
                    OnPropertyChanged(nameof(DaysOffAfterShift)); // notifica dependente
                }
            }
        }

        public double DurationHours
        {
            get
            {
                var duration = EndTime - StartTime;
                if (duration.TotalHours < 0) // passou da meia-noite
                    duration += TimeSpan.FromHours(24);
                return Math.Round(duration.TotalHours, 2);
            }
        }

        // calculado dinamicamente a partir da duração
        public int DaysOffAfterShift => DurationHours <= 8.5 ? 2 : 3;

        public ICollection<WorkSchedule> WorkSchedules { get; set; }

        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
