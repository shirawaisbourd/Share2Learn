using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share2Learn.Models;
using Share2Learn.Service.DBService;
using System.Collections.ObjectModel;
using System.Globalization;

namespace Share2Learn.ViewModels
{
    public class SlotDay
    {
        public DateTime Date { get; init; }
        public int DayNumber { get; init; }
        public string DateStr { get; init; } = "";
    }

    public partial class MentorCalendarViewModel : ObservableObject
    {
        private readonly ISessionRepository _sessionRepo;
        private List<Session> _allSessions = new();
        private List<AvailabilitySlot> _allSlots = new();
        private DateTime _currentMonth;
        private string _selectedDateStr = DateTime.Today.ToString("yyyy-MM-dd");

        [ObservableProperty] private string _initials = "";
        [ObservableProperty] private string _monthYearLabel = "";
        [ObservableProperty] private string _selectedDayLabel = "";
        [ObservableProperty] private bool _hasSelectedDay;
        [ObservableProperty] private bool _hasSelectedDaySessions;
        [ObservableProperty] private bool _hasSelectedDaySlots;
        [ObservableProperty] private bool _hasNoSelectedDayContent = true;
        [ObservableProperty] private bool _isBusy;
        [ObservableProperty] private int _pendingCount;
        [ObservableProperty] private bool _hasPendingRequests;
        [ObservableProperty] private string _pendingCountLabel = "0";
        [ObservableProperty] private bool _hasSlotDays;

        public INavigation Navigation { get; set; } = null!;

        public ObservableCollection<CalendarDay> CalendarDays { get; } = new();
        public ObservableCollection<MentorSessionDisplayItem> SelectedDaySessions { get; } = new();
        public ObservableCollection<MentorSlotDisplayItem> SelectedDaySlots { get; } = new();
        public ObservableCollection<SlotDay> SlotDays { get; } = new();

        public MentorCalendarViewModel(ISessionRepository sessionRepository)
        {
            _sessionRepo = sessionRepository;
            _currentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        }

        public async Task LoadAsync()
        {
            var user = (Application.Current as App)?.CurrentUser;

            var first = user?.FirstName ?? "";
            var last = user?.LastName ?? "";
            var name = $"{first} {last}".Trim();
            if (string.IsNullOrEmpty(name)) name = user?.Username ?? "";
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Initials = parts.Length >= 2
                ? $"{parts[0][0]}{parts[^1][0]}".ToUpper()
                : name.Length >= 1 ? name[0].ToString().ToUpper() : "?";

            IsBusy = true;
            try
            {
                if (user?.Id != null)
                {
                    await _sessionRepo.DeleteExpiredSlotsAsync(user.Id);
                    _allSessions = await _sessionRepo.GetUpcomingSessionsAsync(user.Id);
                    _allSlots = await _sessionRepo.GetUpcomingSlotsForMentorAsync(user.Id);
                }

                PendingCount = _allSessions.Count(s => s.Status == "Pending");
                HasPendingRequests = PendingCount > 0;
                PendingCountLabel = PendingCount.ToString();

                BuildCalendar();

                var today = CalendarDays.FirstOrDefault(d => d.IsToday);
                if (today != null) SelectDay(today);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void BuildCalendar()
        {
            CalendarDays.Clear();
            SlotDays.Clear();
            MonthYearLabel = _currentMonth.ToString("MMMM yyyy", CultureInfo.InvariantCulture);

            int startOffset = (int)_currentMonth.DayOfWeek;
            int daysInMonth = DateTime.DaysInMonth(_currentMonth.Year, _currentMonth.Month);
            var today = DateTime.Today;
            var todayStr = today.ToString("yyyy-MM-dd");

            var sessionDates = _allSessions
                .Where(s => DateTime.TryParse(s.Date, out var d) &&
                            d.Year == _currentMonth.Year && d.Month == _currentMonth.Month)
                .Select(s => s.Date!)
                .ToHashSet();

            var slotDates = _allSlots
                .Where(s => DateTime.TryParse(s.Date, out var d) &&
                            d.Year == _currentMonth.Year && d.Month == _currentMonth.Month)
                .Select(s => s.Date!)
                .ToHashSet();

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
                        HasSession = sessionDates.Contains(dateStr) || slotDates.Contains(dateStr)
                    });
                }
            }

            // Quick-nav strip: all upcoming dates that have sessions or slots
            var allEventDates = sessionDates.Union(slotDates)
                .Where(d => string.Compare(d, todayStr, StringComparison.Ordinal) >= 0)
                .OrderBy(d => d);

            foreach (var dateStr in allEventDates)
            {
                if (DateTime.TryParse(dateStr, out var eventDate))
                    SlotDays.Add(new SlotDay { Date = eventDate, DayNumber = eventDate.Day, DateStr = dateStr });
            }
            HasSlotDays = SlotDays.Count > 0;
        }

        [RelayCommand]
        private void SelectDay(CalendarDay day)
        {
            if (day.IsEmpty || !day.IsCurrentMonth) return;

            foreach (var d in CalendarDays)
                d.IsSelected = false;
            day.IsSelected = true;

            if (day.Date == null) return;

            _selectedDateStr = day.Date.Value.ToString("yyyy-MM-dd");
            SelectedDayLabel = day.Date.Value.ToString("MMM d", CultureInfo.InvariantCulture);
            HasSelectedDay = true;

            SelectedDaySessions.Clear();
            foreach (var s in _allSessions.Where(s => s.Date == _selectedDateStr).OrderBy(s => s.Time))
                SelectedDaySessions.Add(new MentorSessionDisplayItem(s));
            HasSelectedDaySessions = SelectedDaySessions.Count > 0;

            SelectedDaySlots.Clear();
            foreach (var slot in _allSlots.Where(s => s.Date == _selectedDateStr).OrderBy(s => s.StartTime))
                SelectedDaySlots.Add(new MentorSlotDisplayItem(slot));
            HasSelectedDaySlots = SelectedDaySlots.Count > 0;

            HasNoSelectedDayContent = !HasSelectedDaySessions && !HasSelectedDaySlots;
        }

        public void SelectSlotDay(SlotDay slot)
        {
            var calDay = CalendarDays.FirstOrDefault(d => d.Date?.ToString("yyyy-MM-dd") == slot.DateStr);
            if (calDay != null) SelectDay(calDay);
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

        [RelayCommand]
        private async Task AddSlot()
        {
            if (Navigation is null) return;
            try
            {
                var addSlotPage = IPlatformApplication.Current!.Services.GetRequiredService<Views.AddSlotPage>();
                addSlotPage.SetDate(_selectedDateStr);
                await Navigation.PushAsync(addSlotPage);
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private async Task PendingRequests()
        {
            if (Navigation is null) return;
            try
            {
                var pendingPage = IPlatformApplication.Current!.Services.GetRequiredService<Views.PendingRequestsPage>();
                await Navigation.PushAsync(pendingPage);
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        public async Task DeleteSession(MentorSessionDisplayItem item)
        {
            var user = (Application.Current as App)?.CurrentUser;
            if (user?.Id == null) return;

            var session = item.Session;
            if (session.Id == null || session.ParticipantId == null) return;

            try
            {
                await _sessionRepo.DeleteSessionAsync(user.Id, session.Id, session.ParticipantId, session.SlotId, session.Date);
                _allSessions.Remove(session);
                SelectedDaySessions.Remove(item);
                HasSelectedDaySessions = SelectedDaySessions.Count > 0;
                HasNoSelectedDayContent = !HasSelectedDaySessions && !HasSelectedDaySlots;
                BuildCalendar();
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        public async Task DeleteSlot(MentorSlotDisplayItem item)
        {
            var user = (Application.Current as App)?.CurrentUser;
            if (user?.Id == null) return;

            var slot = item.Slot;
            if (slot.Id == null || slot.Date == null) return;

            try
            {
                await _sessionRepo.DeleteSlotAsync(user.Id, slot.Id, slot.Date);
                _allSlots.Remove(slot);
                SelectedDaySlots.Remove(item);
                HasSelectedDaySlots = SelectedDaySlots.Count > 0;
                HasNoSelectedDayContent = !HasSelectedDaySessions && !HasSelectedDaySlots;
                BuildCalendar();
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private void ClearSelection()
        {
            SelectedDaySessions.Clear();
            SelectedDaySlots.Clear();
            HasSelectedDay = false;
            HasSelectedDaySessions = false;
            HasSelectedDaySlots = false;
            HasNoSelectedDayContent = true;
            SelectedDayLabel = "";
        }
    }
}
