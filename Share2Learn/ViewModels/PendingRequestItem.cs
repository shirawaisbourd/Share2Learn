using Share2Learn.Models;
using System.Globalization;

namespace Share2Learn.ViewModels
{
    public class PendingRequestItem
    {
        public Session Session { get; }

        public PendingRequestItem(Session session) => Session = session;

        public string StudentName => Session.ParticipantName ?? "";
        public string Subject => Session.Subject ?? "";
        public string Time => Session.Time ?? "";
        public string DateLabel => FormatDate();

        private string FormatDate()
        {
            if (!DateTime.TryParse(Session.Date, out var date)) return Session.Date ?? "";
            var today = DateTime.Today;
            if (date.Date == today) return "Today";
            if (date.Date == today.AddDays(1)) return "Tomorrow";
            return date.ToString("MMM d", CultureInfo.InvariantCulture);
        }
    }
}
