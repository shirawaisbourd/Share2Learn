using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share2Learn.Models;
using Share2Learn.Service.DBService;
using System.Collections.ObjectModel;
using System.Globalization;

namespace Share2Learn.ViewModels
{
    public partial class CalendarViewModel : ObservableObject
    {
        private readonly ISessionRepository _sessionRepo;
        private List<Session> _ownSessions = new();
        private List<AvailabilitySlot> _daySlots = new();
        private DateTime _currentMonth;
        private string _selectedDateStr = DateTime.Today.ToString("yyyy-MM-dd");

        [ObservableProperty] private string _monthYearLabel = "";
        [ObservableProperty] private string _selectedDayLabel = "";
        [ObservableProperty] private bool _hasSelectedDay;
        [ObservableProperty] private bool _hasOwnSessions;
        [ObservableProperty] private bool _hasAvailableSlots;
        [ObservableProperty] private bool _hasNoContent;
        [ObservableProperty] private bool _isBusy;
        [ObservableProperty] private bool _isLoadingSlots;
        [ObservableProperty] private string _subjectFilter = "All subjects";

        public ObservableCollection<string> SubjectOptions { get; } = new();
        public ObservableCollection<CalendarDay> CalendarDays { get; } = new();
        public ObservableCollection<SessionDisplayItem> OwnSessions { get; } = new();
        public ObservableCollection<AvailabilitySlotDisplayItem> AvailableSlots { get; } = new();

        public CalendarViewModel(ISessionRepository sessionRepository)
        {
            _sessionRepo = sessionRepository;
            _currentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        }

        public async Task LoadAsync()
        {
            var user = (Application.Current as App)?.CurrentUser;
            IsBusy = true;
            try
            {
                if (user?.Id != null)
                    _ownSessions = await _sessionRepo.GetUpcomingSessionsAsync(user.Id);
                BuildCalendar();
                var toSelect = CalendarDays.FirstOrDefault(d => d.IsCurrentMonth &&
                                   d.Date?.ToString("yyyy-MM-dd") == _selectedDateStr)
                               ?? CalendarDays.FirstOrDefault(d => d.IsToday);
                if (toSelect != null) await SelectDayAsync(toSelect);
            }
            finally { IsBusy = false; }
        }

        private void BuildCalendar()
        {
            CalendarDays.Clear();
            MonthYearLabel = _currentMonth.ToString("MMMM yyyy", CultureInfo.InvariantCulture);
            int startOffset = (int)_currentMonth.DayOfWeek;
            int daysInMonth = DateTime.DaysInMonth(_currentMonth.Year, _currentMonth.Month);
            var today = DateTime.Today;

            for (int i = 0; i < 42; i++)
            {
                int dayIndex = i - startOffset + 1;
                if (dayIndex < 1 || dayIndex > daysInMonth)
                {
                    CalendarDays.Add(new CalendarDay { DayNumber = 0, IsCurrentMonth = false });
                }
                else
                {
                    var date = new DateTime(_currentMonth.Year, _currentMonth.Month, dayIndex);
                    var dateStr = date.ToString("yyyy-MM-dd");
                    CalendarDays.Add(new CalendarDay
                    {
                        Date = date,
                        DayNumber = dayIndex,
                        IsCurrentMonth = true,
                        IsToday = date.Date == today,
                        HasSession = _ownSessions.Any(s => s.Date == dateStr)
                    });
                }
            }
        }

        [RelayCommand]
        private async Task SelectDay(CalendarDay day)
        {
            if (day.IsEmpty || !day.IsCurrentMonth) return;
            await SelectDayAsync(day);
        }

        private async Task SelectDayAsync(CalendarDay day)
        {
            if (day.Date == null) return;

            foreach (var d in CalendarDays) d.IsSelected = false;
            day.IsSelected = true;

            var dateStr = day.Date.Value.ToString("yyyy-MM-dd");
            _selectedDateStr = dateStr;
            SelectedDayLabel = day.Date.Value.ToString("dddd, MMMM d", CultureInfo.InvariantCulture);
            HasSelectedDay = true;

            // Student's own sessions for this day (confirmed = green, pending = yellow)
            OwnSessions.Clear();
            foreach (var s in _ownSessions.Where(s => s.Date == dateStr).OrderBy(s => s.Time))
                OwnSessions.Add(new SessionDisplayItem(s));
            HasOwnSessions = OwnSessions.Count > 0;

            // Load available mentor slots from Firebase (past dates have no bookable slots)
            IsLoadingSlots = true;
            HasAvailableSlots = false;
            HasNoContent = false;
            try
            {
                if (day.Date.Value.Date >= DateTime.Today)
                {
                    _daySlots = await _sessionRepo.GetAvailableSlotsForDateAsync(dateStr);
                }
                else
                {
                    _daySlots = new List<AvailabilitySlot>();
                }
                BuildSubjectOptions();
                ApplyFilter();
            }
            finally { IsLoadingSlots = false; }
        }

        private void BuildSubjectOptions()
        {
            SubjectOptions.Clear();
            SubjectOptions.Add("All subjects");
            foreach (var subject in _daySlots.Select(s => s.Subject).Distinct().OrderBy(s => s))
                if (!string.IsNullOrEmpty(subject))
                    SubjectOptions.Add(subject);
            SubjectFilter = "All subjects";
        }

        public void ApplyFilter()
        {
            var user = (Application.Current as App)?.CurrentUser;
            var studentGrade = user?.Grade;

            var pendingSlotIds = _ownSessions
                .Where(s => s.Status == "Pending" && s.SlotId != null)
                .Select(s => s.SlotId!)
                .ToHashSet();

            var filtered = _daySlots
                .Where(s => studentGrade == null || s.Grades == null || s.Grades.Contains(studentGrade))
                .Where(s => SubjectFilter == "All subjects" || s.Subject == SubjectFilter)
                .Where(s => s.Id == null || !pendingSlotIds.Contains(s.Id))
                .ToList();

            AvailableSlots.Clear();
            foreach (var slot in filtered)
                AvailableSlots.Add(new AvailabilitySlotDisplayItem(slot));

            HasAvailableSlots = AvailableSlots.Count > 0;
            HasNoContent = !HasOwnSessions && !HasAvailableSlots;
        }

        partial void OnSubjectFilterChanged(string value)
        {
            ApplyFilter();
        }

        public async Task RequestSlot(AvailabilitySlotDisplayItem item)
        {
            var user = (Application.Current as App)?.CurrentUser;
            if (user == null) return;

            var studentName = $"{user.FirstName} {user.LastName}".Trim();
            if (string.IsNullOrEmpty(studentName)) studentName = user.Username ?? "";

            await _sessionRepo.CreateBookingRequestAsync(
                user.Id!, studentName,
                item.Slot.MentorId!, item.Slot.MentorName!,
                item.Slot);
        }

        [RelayCommand]
        private void PreviousMonth()
        {
            _currentMonth = _currentMonth.AddMonths(-1);
            BuildCalendar();
            ClearSelection();
        }

        [RelayCommand]
        private void NextMonth()
        {
            _currentMonth = _currentMonth.AddMonths(1);
            BuildCalendar();
            ClearSelection();
        }

        private void ClearSelection()
        {
            OwnSessions.Clear();
            AvailableSlots.Clear();
            SubjectOptions.Clear();
            HasSelectedDay = false;
            HasOwnSessions = false;
            HasAvailableSlots = false;
            HasNoContent = false;
            SelectedDayLabel = "";
            _daySlots.Clear();
        }
    }
}
