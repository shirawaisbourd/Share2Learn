using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share2Learn.Helper;
using Share2Learn.Models;
using Share2Learn.Service.DBService;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Share2Learn.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly IAppUserRepository _dbService;

        // ── Backing fields (manual INPC so CanExecute re-evaluates) ──────────
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _username = string.Empty;
        private string _userEmail = string.Empty;
        private string _userPassword = string.Empty;
        private string _confirmPassword = string.Empty;
        private string _selectedGrade = string.Empty;

        // ── Navigation ───────────────────────────────────────────────────────
        public INavigation Navigation { get; set; } = null!;

        // ── Manual properties — each one calls ChangeCanExecute ──────────────
        public string FirstName
        {
            get => _firstName;
            set { if (_firstName != value) { _firstName = value; OnPropertyChanged(); (SignUpCommand as Command)?.ChangeCanExecute(); } }
        }
        public string LastName
        {
            get => _lastName;
            set { if (_lastName != value) { _lastName = value; OnPropertyChanged(); (SignUpCommand as Command)?.ChangeCanExecute(); } }
        }
        public string Username
        {
            get => _username;
            set { if (_username != value) { _username = value; OnPropertyChanged(); (SignUpCommand as Command)?.ChangeCanExecute(); } }
        }
        public string UserEmail
        {
            get => _userEmail;
            set { if (_userEmail != value) { _userEmail = value; OnPropertyChanged(); (SignUpCommand as Command)?.ChangeCanExecute(); } }
        }
        public string UserPassword
        {
            get => _userPassword;
            set { if (_userPassword != value) { _userPassword = value; OnPropertyChanged(); (SignUpCommand as Command)?.ChangeCanExecute(); } }
        }
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set { if (_confirmPassword != value) { _confirmPassword = value; OnPropertyChanged(); (SignUpCommand as Command)?.ChangeCanExecute(); } }
        }
        public string SelectedGrade
        {
            get => _selectedGrade;
            set { if (_selectedGrade != value) { _selectedGrade = value; OnPropertyChanged(); (SignUpCommand as Command)?.ChangeCanExecute(); } }
        }

        // ── ObservableProperty ───────────────────────────────────────────────
        [ObservableProperty] private bool _isBusy;
        [ObservableProperty] private bool _signUpMessageVisible;
        [ObservableProperty] private string _errorMessage = string.Empty;
        [ObservableProperty] private bool _isMentor = false;
        [ObservableProperty] private bool _isStudent = true;
        [ObservableProperty] private bool _entryAsPassword = true;
        [ObservableProperty] private string _passwordIconCode = FontHelper.CLOSED_EYE_ICON;

        // ── Dropdown state ───────────────────────────────────────────────────
        [ObservableProperty] private bool _isGradesExpanded;
        [ObservableProperty] private string _gradesDisplay = "None";
        [ObservableProperty] private string _gradesChevron = "^";
        [ObservableProperty] private bool _isSubjectsExpanded;
        [ObservableProperty] private string _subjectsDisplay = "None";
        [ObservableProperty] private string _subjectsChevron = "^";

        // ── Grade/subject collections ────────────────────────────────────────
        private static readonly string[] AllGrades = ["7th Grade", "8th Grade", "9th Grade", "10th Grade"];
        private static readonly string[] AllSubjects =
            ["Math", "Hebrew", "English", "Physics", "Bible", "Biology", "Chemistry", "Computer Science", "Citizenship", "Applications"];

        public IReadOnlyList<string> GradeOptionsList { get; } = AllGrades;
        public ObservableCollection<GradeItem> TeachableGradeItems { get; } = new();
        public ObservableCollection<SubjectItem> SubjectItems { get; } = new();

        // ── Command ──────────────────────────────────────────────────────────
        public ICommand SignUpCommand { get; }

        public RegisterViewModel(IAppUserRepository dbService)
        {
            _dbService = dbService;
            SignUpCommand = new Command(SignUp, Validate);

            foreach (var g in AllGrades)
            {
                var item = new GradeItem { Name = g };
                item.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName == nameof(GradeItem.IsSelected))
                        UpdateGradesDisplay();
                };
                TeachableGradeItems.Add(item);
            }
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
        }

        // ── Role radio helpers ────────────────────────────────────────────────
        partial void OnIsMentorChanged(bool value)
        {
            if (value) IsStudent = false;
            (SignUpCommand as Command)?.ChangeCanExecute();
        }
        partial void OnIsStudentChanged(bool value)
        {
            if (value) IsMentor = false;
            (SignUpCommand as Command)?.ChangeCanExecute();
        }

        private string SelectedRole => IsMentor ? "Mentor" : "Student";

        // ── Dropdown toggles ─────────────────────────────────────────────────
        [RelayCommand]
        private void ToggleGrades()
        {
            IsGradesExpanded = !IsGradesExpanded;
            GradesChevron = IsGradesExpanded ? "˅" : "^";
        }

        [RelayCommand]
        private void ToggleSubjects()
        {
            IsSubjectsExpanded = !IsSubjectsExpanded;
            SubjectsChevron = IsSubjectsExpanded ? "˅" : "^";
        }

        private void UpdateGradesDisplay()
        {
            var selected = TeachableGradeItems.Where(g => g.IsSelected).Select(g => g.Name).ToList();
            GradesDisplay = selected.Count > 0 ? string.Join(", ", selected) : "None";
        }

        private void UpdateSubjectsDisplay()
        {
            var selected = SubjectItems.Where(s => s.IsSelected).Select(s => s.Name).ToList();
            SubjectsDisplay = selected.Count > 0 ? string.Join(", ", selected) : "None";
        }

        // ── Toggle password visibility ────────────────────────────────────────
        [RelayCommand]
        private void TogglePassword()
        {
            EntryAsPassword = !EntryAsPassword;
            PasswordIconCode = EntryAsPassword
                ? FontHelper.CLOSED_EYE_ICON
                : FontHelper.OPEN_EYE_ICON;
        }

        // ── Sign Up ──────────────────────────────────────────────────────────
        private async void SignUp()
        {
            if (UserPassword != ConfirmPassword)
            { ShowError("Passwords do not match!"); return; }

            if (IsStudent && string.IsNullOrWhiteSpace(SelectedGrade))
            { ShowError("Please select your grade level."); return; }

            if (IsMentor && !TeachableGradeItems.Any(g => g.IsSelected))
            { ShowError("Please select at least one grade level you can teach."); return; }

            if (IsMentor && !SubjectItems.Any(s => s.IsSelected))
            { ShowError("Please select at least one subject you teach."); return; }

            IsBusy = true;
            SignUpMessageVisible = false;

            var newUser = new AppUser
            {
                FirstName = FirstName.Trim(),
                LastName = LastName.Trim(),
                Username = Username.Trim(),
                UserEmail = UserEmail.Trim(),
                UserPassword = UserPassword,
                Role = SelectedRole,
                RegDate = DateTime.Now.ToShortDateString(),
                UBDate = DateTime.Now.ToShortDateString()
            };

            if (IsStudent)
                newUser.Grade = SelectedGrade;
            else
            {
                newUser.TeachableGrades = TeachableGradeItems.Where(g => g.IsSelected).Select(g => g.Name).ToList();
                newUser.Subjects = SubjectItems.Where(s => s.IsSelected).Select(s => s.Name).ToList();
            }

            try
            {
                newUser.Id = await _dbService.CreateAsync(newUser);
                IsBusy = false;
                (App.Current as App)!.CurrentUser = newUser;
                var mainPage = IPlatformApplication.Current!.Services.GetRequiredService<Views.MainPage>();
                Application.Current!.Windows[0].Page = new NavigationPage(mainPage);
            }
            catch (Exception ex)
            {
                IsBusy = false;
                ShowError(ex.Message);
            }
        }

        // ── Validation (CanExecute) ───────────────────────────────────────────
        private bool Validate()
        {
            return !string.IsNullOrWhiteSpace(FirstName)
                && !string.IsNullOrWhiteSpace(LastName)
                && !string.IsNullOrWhiteSpace(Username)
                && !string.IsNullOrWhiteSpace(UserEmail) && UserEmail.Contains('@')
                && !string.IsNullOrWhiteSpace(UserPassword) && UserPassword.Length >= 6
                && !string.IsNullOrWhiteSpace(ConfirmPassword);
        }

        // ── Navigation ───────────────────────────────────────────────────────
        [RelayCommand]
        private async Task NavigateToSignIn()
        {
            var loginPage = IPlatformApplication.Current!.Services.GetRequiredService<Views.LoginPage>();
            Navigation.InsertPageBefore(loginPage, Navigation.NavigationStack.Last());
            await Navigation.PopAsync();
        }

        // ── Helpers ──────────────────────────────────────────────────────────
        private void ShowError(string message)
        {
            ErrorMessage = message;
            SignUpMessageVisible = true;
        }
    }
}
