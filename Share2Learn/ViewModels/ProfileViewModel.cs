using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share2Learn.Service.DBService;
using System.Collections.ObjectModel;

namespace Share2Learn.ViewModels
{
    public partial class SubjectItem : ObservableObject
    {
        public string Name { get; init; } = "";
        [ObservableProperty] private bool _isSelected;
    }

    public partial class ProfileViewModel : ObservableObject
    {
        private readonly IAppUserRepository _dbService;
        private readonly IAuthService _authService;

        // Header (read-only)
        [ObservableProperty] private string _fullName = "";
        [ObservableProperty] private string _initials = "";
        [ObservableProperty] private string _role = "";
        [ObservableProperty] private bool _isMentor;
        [ObservableProperty] private bool _isStudent;

        // Account fields
        [ObservableProperty] private string _username = "";
        [ObservableProperty] private string _email = "";
        [ObservableProperty] private string _password = "";

        // Student: grade
        [ObservableProperty] private string _selectedGrade = "";

        // Mentor: subjects dropdown
        [ObservableProperty] private ObservableCollection<SubjectItem> _subjectItems = new();
        [ObservableProperty] private bool _isSubjectsExpanded;
        [ObservableProperty] private string _subjectsDisplay = "None";
        [ObservableProperty] private string _subjectsChevron = "^";

        // Mentor: teachable grades dropdown
        [ObservableProperty] private ObservableCollection<GradeItem> _teachableGradeItems = new();
        [ObservableProperty] private bool _isTeachableGradesExpanded;
        [ObservableProperty] private string _teachableGradesDisplay = "None";
        [ObservableProperty] private string _teachableGradesChevron = "^";

        // Status
        [ObservableProperty] private bool _isSuccessVisible;
        [ObservableProperty] private bool _isErrorVisible;
        [ObservableProperty] private string _errorMessage = "";

        private static readonly string[] AllSubjects =
            ["Math", "Hebrew", "English", "Physics", "Bible", "Biology", "Chemistry", "Computer Science", "Citizenship", "Applications"];

        private static readonly string[] AllGrades = ["7th Grade", "8th Grade", "9th Grade", "10th Grade"];

        public IReadOnlyList<string> GradeOptionsList { get; } = AllGrades;

        public ProfileViewModel(IAppUserRepository dbService, IAuthService authService)
        {
            _dbService = dbService;
            _authService = authService;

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
                        UpdateTeachableGradesDisplay();
                };
                TeachableGradeItems.Add(item);
            }
        }

        public void LoadUser()
        {
            var user = (Application.Current as App)?.CurrentUser;
            if (user == null) return;

            var first = user.FirstName ?? "";
            var last = user.LastName ?? "";
            FullName = $"{first} {last}".Trim();
            if (string.IsNullOrEmpty(FullName)) FullName = user.Username ?? "";

            var parts = FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Initials = parts.Length >= 2
                ? $"{parts[0][0]}{parts[^1][0]}".ToUpper()
                : FullName.Length >= 1 ? FullName[0].ToString().ToUpper() : "";

            Role = user.Role ?? "";
            IsMentor = Role == "Mentor";
            IsStudent = !IsMentor;
            Username = user.Username ?? "";
            Email = user.UserEmail ?? "";
            Password = user.UserPassword ?? "";

            if (IsStudent)
                SelectedGrade = user.Grade ?? "";

            if (IsMentor)
            {
                var userSubjects = user.Subjects ?? new List<string>();
                foreach (var item in SubjectItems)
                    item.IsSelected = userSubjects.Contains(item.Name);
                UpdateSubjectsDisplay();

                var userGrades = user.TeachableGrades ?? new List<string>();
                foreach (var item in TeachableGradeItems)
                    item.IsSelected = userGrades.Contains(item.Name);
                UpdateTeachableGradesDisplay();
            }

            IsSuccessVisible = false;
            IsErrorVisible = false;
        }

        private void UpdateSubjectsDisplay()
        {
            var selected = SubjectItems.Where(s => s.IsSelected).Select(s => s.Name).ToList();
            SubjectsDisplay = selected.Count > 0 ? string.Join(", ", selected) : "None";
        }

        private void UpdateTeachableGradesDisplay()
        {
            var selected = TeachableGradeItems.Where(g => g.IsSelected).Select(g => g.Name).ToList();
            TeachableGradesDisplay = selected.Count > 0 ? string.Join(", ", selected) : "None";
        }

        [RelayCommand]
        private void ToggleSubjects()
        {
            IsSubjectsExpanded = !IsSubjectsExpanded;
            SubjectsChevron = IsSubjectsExpanded ? "˅" : "^";
        }

        [RelayCommand]
        private void ToggleTeachableGrades()
        {
            IsTeachableGradesExpanded = !IsTeachableGradesExpanded;
            TeachableGradesChevron = IsTeachableGradesExpanded ? "˅" : "^";
        }

        [RelayCommand]
        private async Task Update()
        {
            IsSuccessVisible = false;
            IsErrorVisible = false;

            if (string.IsNullOrWhiteSpace(Username))
            { ShowError("Username is required."); return; }
            if (string.IsNullOrWhiteSpace(Email) || !Email.Contains('@'))
            { ShowError("Please enter a valid email address."); return; }
            if (string.IsNullOrWhiteSpace(Password) || Password.Length < 6)
            { ShowError("Password must be at least 6 characters."); return; }

            var user = (Application.Current as App)?.CurrentUser;
            if (user == null) return;

            var oldEmail = user.UserEmail ?? "";
            var newEmail = Email.Trim();
            var emailChanged = !string.Equals(oldEmail, newEmail, StringComparison.OrdinalIgnoreCase);

            user.Username = Username.Trim();
            user.UserEmail = newEmail;
            user.UserPassword = Password;
            user.UBDate = DateTime.Now.ToShortDateString();

            if (IsStudent)
                user.Grade = SelectedGrade;

            if (IsMentor)
            {
                user.Subjects = SubjectItems.Where(s => s.IsSelected).Select(s => s.Name).ToList();
                user.TeachableGrades = TeachableGradeItems.Where(g => g.IsSelected).Select(g => g.Name).ToList();
            }

            try
            {
                if (emailChanged)
                    await _authService.UpdateEmailAsync(newEmail);

                await _dbService.UpdateAsync(user);
                IsSuccessVisible = true;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        [RelayCommand]
        private void LogOut()
        {
            if (Application.Current is App app)
                app.CurrentUser = null;

            var landingPage = IPlatformApplication.Current!.Services.GetRequiredService<Views.LandingPage>();
            Application.Current!.Windows[0].Page = new NavigationPage(landingPage);
        }

        private void ShowError(string message)
        {
            ErrorMessage = message;
            IsErrorVisible = true;
        }
    }
}
