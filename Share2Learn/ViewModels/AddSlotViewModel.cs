using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share2Learn.Models;
using Share2Learn.Service.DBService;
using System.Collections.ObjectModel;

namespace Share2Learn.ViewModels
{
    public partial class AddSlotViewModel : ObservableObject
    {
        private readonly ISessionRepository _sessionRepo;

        [ObservableProperty] private string _selectedDate = "";
        [ObservableProperty] private TimeSpan _startTime = new TimeSpan(9, 0, 0);
        [ObservableProperty] private TimeSpan _endTime = new TimeSpan(10, 0, 0);
        [ObservableProperty] private bool _isBusy;
        [ObservableProperty] private string _errorMessage = "";
        [ObservableProperty] private bool _isErrorVisible;

        [ObservableProperty] private bool _isSubjectsExpanded;
        [ObservableProperty] private string _subjectsDisplay = "None";
        [ObservableProperty] private string _subjectsChevron = "^";
        [ObservableProperty] private bool _isGradesExpanded;
        [ObservableProperty] private string _gradesDisplay = "None";
        [ObservableProperty] private string _gradesChevron = "^";

        public ObservableCollection<SubjectItem> SubjectItems { get; } = new();
        public ObservableCollection<GradeItem> GradeItems { get; } = new();

        private static readonly string[] AllSubjects =
            ["Math", "Hebrew", "English", "Physics", "Bible", "Biology", "Chemistry", "Computer Science", "Citizenship", "Applications"];

        private static readonly string[] AllGrades = ["7th Grade", "8th Grade", "9th Grade", "10th Grade"];

        public INavigation Navigation { get; set; } = null!;

        public AddSlotViewModel(ISessionRepository sessionRepo)
        {
            _sessionRepo = sessionRepo;
            foreach (var s in AllSubjects)
            {
                var item = new SubjectItem { Name = s };
                item.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName == nameof(SubjectItem.IsSelected))
                        UpdateSubjectsDisplay();
                };
                SubjectItems.Add(item);
            }
            foreach (var g in AllGrades)
            {
                var item = new GradeItem { Name = g };
                item.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName == nameof(GradeItem.IsSelected))
                        UpdateGradesDisplay();
                };
                GradeItems.Add(item);
            }
        }

        [RelayCommand]
        private void ToggleSubjects()
        {
            IsSubjectsExpanded = !IsSubjectsExpanded;
            SubjectsChevron = IsSubjectsExpanded ? "˅" : "^";
        }

        [RelayCommand]
        private void ToggleGrades()
        {
            IsGradesExpanded = !IsGradesExpanded;
            GradesChevron = IsGradesExpanded ? "˅" : "^";
        }

        private void UpdateSubjectsDisplay()
        {
            var selected = SubjectItems.Where(s => s.IsSelected).Select(s => s.Name).ToList();
            SubjectsDisplay = selected.Count > 0 ? string.Join(", ", selected) : "None";
        }

        private void UpdateGradesDisplay()
        {
            var selected = GradeItems.Where(g => g.IsSelected).Select(g => g.Name).ToList();
            GradesDisplay = selected.Count > 0 ? string.Join(", ", selected) : "None";
        }

        [RelayCommand]
        private async Task Save()
        {
            IsErrorVisible = false;

            var selectedSubjects = SubjectItems.Where(s => s.IsSelected).Select(s => s.Name).ToList();
            if (selectedSubjects.Count == 0)
            { ShowError("Please select at least one subject."); return; }

            if (!GradeItems.Any(g => g.IsSelected))
            { ShowError("Please select at least one grade level."); return; }

            if (EndTime <= StartTime)
            { ShowError("End time must be after start time."); return; }

            var user = (Application.Current as App)?.CurrentUser;
            if (user == null) return;

            var mentorName = $"{user.FirstName} {user.LastName}".Trim();
            if (string.IsNullOrEmpty(mentorName)) mentorName = user.Username ?? "";

            var grades = GradeItems.Where(g => g.IsSelected).Select(g => g.Name).ToList();
            var startStr = StartTime.ToString(@"hh\:mm");
            var endStr = EndTime.ToString(@"hh\:mm");

            IsBusy = true;
            try
            {
                // Check for time overlaps with this mentor's existing slots on the same date
                var existingSlots = await _sessionRepo.GetAvailableSlotsForDateAsync(SelectedDate);
                var slotOverlap = existingSlots
                    .Where(s => s.MentorId == user.Id &&
                                s.StartTime != null && s.EndTime != null)
                    .Any(s =>
                        string.Compare(startStr, s.EndTime, StringComparison.Ordinal) < 0 &&
                        string.Compare(s.StartTime, endStr, StringComparison.Ordinal) < 0);

                if (slotOverlap)
                {
                    ShowError("This time overlaps with one of your existing slots.");
                    return;
                }

                // Also check overlap with already-booked sessions (confirmed or pending)
                var allSessions = await _sessionRepo.GetUpcomingSessionsAsync(user.Id!);
                var sessionOverlap = allSessions
                    .Where(s => s.Date == SelectedDate &&
                                s.Time != null && s.EndTime != null)
                    .Any(s =>
                        string.Compare(startStr, s.EndTime, StringComparison.Ordinal) < 0 &&
                        string.Compare(s.Time, endStr, StringComparison.Ordinal) < 0);

                if (sessionOverlap)
                {
                    ShowError("This time overlaps with an existing booked lesson.");
                    return;
                }

                // Create one slot per selected subject
                foreach (var subject in selectedSubjects)
                {
                    var slot = new AvailabilitySlot
                    {
                        MentorId = user.Id,
                        MentorName = mentorName,
                        Subject = subject,
                        Grades = grades,
                        Date = SelectedDate,
                        StartTime = startStr,
                        EndTime = endStr
                    };
                    await _sessionRepo.CreateSlotAsync(slot);
                }
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
            finally { IsBusy = false; }
        }

        [RelayCommand]
        private async Task Cancel()
        {
            await Navigation.PopAsync();
        }

        private void ShowError(string msg)
        {
            ErrorMessage = msg;
            IsErrorVisible = true;
        }
    }
}
