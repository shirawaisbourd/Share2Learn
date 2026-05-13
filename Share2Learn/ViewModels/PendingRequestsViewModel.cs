using CommunityToolkit.Mvvm.ComponentModel;
using Share2Learn.Service.DBService;
using System.Collections.ObjectModel;

namespace Share2Learn.ViewModels
{
    public partial class PendingRequestsViewModel : ObservableObject
    {
        private readonly ISessionRepository _sessionRepo;

        [ObservableProperty] private bool _isBusy;
        [ObservableProperty] private bool _hasRequests;
        [ObservableProperty] private bool _hasNoRequests = true;

        public ObservableCollection<PendingRequestItem> Requests { get; } = new();

        public INavigation Navigation { get; set; } = null!;

        public PendingRequestsViewModel(ISessionRepository sessionRepo)
        {
            _sessionRepo = sessionRepo;
        }

        public async Task LoadAsync()
        {
            var user = (Application.Current as App)?.CurrentUser;
            if (user?.Id == null) return;

            IsBusy = true;
            try
            {
                var sessions = await _sessionRepo.GetPendingRequestsAsync(user.Id);
                Requests.Clear();
                foreach (var s in sessions)
                    Requests.Add(new PendingRequestItem(s));
                RefreshState();
            }
            finally { IsBusy = false; }
        }

        public async Task Approve(PendingRequestItem item)
        {
            var user = (Application.Current as App)?.CurrentUser;
            if (user?.Id == null) return;

            try
            {
                await _sessionRepo.ApproveRequestAsync(user.Id, item.Session.Id!, item.Session.ParticipantId!, item.Session.SlotId, item.Session.Date);
                await Navigation.PopToRootAsync();
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        public async Task Decline(PendingRequestItem item)
        {
            var user = (Application.Current as App)?.CurrentUser;
            if (user?.Id == null) return;

            try
            {
                await _sessionRepo.DeclineRequestAsync(user.Id, item.Session.Id!, item.Session.ParticipantId!, item.Session.SlotId, item.Session.Date);
                Requests.Remove(item);
                RefreshState();
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private void RefreshState()
        {
            HasRequests = Requests.Count > 0;
            HasNoRequests = !HasRequests;
        }
    }
}
