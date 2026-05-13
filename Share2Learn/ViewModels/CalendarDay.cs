using CommunityToolkit.Mvvm.ComponentModel;

namespace Share2Learn.ViewModels
{
    public partial class CalendarDay : ObservableObject
    {
        public DateTime? Date { get; init; }
        public int DayNumber { get; init; }
        public bool IsCurrentMonth { get; init; }
        public bool IsToday { get; init; }
        public bool HasSession { get; init; }

        [ObservableProperty] private bool _isSelected;

        partial void OnIsSelectedChanged(bool value)
        {
            OnPropertyChanged(nameof(CellBackground));
            OnPropertyChanged(nameof(TextColor));
            OnPropertyChanged(nameof(BorderColor));
        }

        public bool IsEmpty => DayNumber == 0;
        public string DayText => IsEmpty ? "" : DayNumber.ToString();

        public Color CellBackground =>
            IsToday ? Color.FromArgb("#5C52D5") :
            IsSelected ? Color.FromArgb("#EEF0FF") :
            Colors.Transparent;

        public Color TextColor =>
            IsEmpty || !IsCurrentMonth ? Color.FromArgb("#BBBBBB") :
            IsToday ? Colors.White :
            Color.FromArgb("#1A1A1A");

        public Color BorderColor =>
            IsSelected && !IsToday ? Color.FromArgb("#5C52D5") : Colors.Transparent;

        public Color DotColor =>
            HasSession && IsCurrentMonth && !IsEmpty ? Color.FromArgb("#5C52D5") : Colors.Transparent;
    }
}
