using CommunityToolkit.Mvvm.ComponentModel;
using Share2Learn.Service.DBService;
using System.Collections.ObjectModel;

namespace Share2Learn.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly ISessionRepository _sessionRepo;

        [ObservableProperty] private string _greeting = "";
        [ObservableProperty] private bool _hasNextSession;
        [ObservableProperty] private string _nextSessionTitle = "";
        [ObservableProperty] private string _nextSessionWhen = "";
        [ObservableProperty] private bool _isBusy;

        public ObservableCollection<SessionDisplayItem> UpcomingSessions { get; } = new();

        public MainViewModel(ISessionRepository sessionRepository)
        {
            _sessionRepo = sessionRepository;
        }

        public async Task DeleteSession(SessionDisplayItem item)
        {
            var user = (Application.Current as App)?.CurrentUser;
            if (user?.Id == null) return;

            var session = item.Session;
            if (session.Id == null || session.ParticipantId == null) return;

            try
            {
                await _sessionRepo.DeleteSessionAsync(user.Id, session.Id, session.ParticipantId, session.SlotId, session.Date);
                await LoadAsync();
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        public async Task LoadAsync()
        {
            var user = (Application.Current as App)?.CurrentUser;
            Greeting = user?.FirstName ?? user?.Username ?? "there";

            if (user?.Id == null) return;

            IsBusy = true;
            try
            {
                var sessions = await _sessionRepo.GetUpcomingSessionsAsync(user.Id);

                // First confirmed session goes to the "Next session" highlight card
                var next = sessions.FirstOrDefault(s => s.Status == "Confirmed");
                HasNextSession = next != null;
                if (next != null)
                {
                    NextSessionTitle = $"{next.Subject} with {next.ParticipantName}";
                    var item = new SessionDisplayItem(next);
                    NextSessionWhen = $"{item.Badge} · {next.Time}";
                }

                // Remaining sessions (all statuses) go to the upcoming list
                UpcomingSessions.Clear();
                foreach (var s in sessions)
                {
                    if (s == next) continue;
                    UpcomingSessions.Add(new SessionDisplayItem(s));
                }
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
