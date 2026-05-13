using Share2Learn.Models;
using System.Globalization;

namespace Share2Learn.ViewModels
{
    public class SessionDisplayItem
    {
        public Session Session { get; }

        public SessionDisplayItem(Session session) => Session = session;

        public bool IsMentor => (Application.Current as App)?.CurrentUser?.Role == "Mentor";

        public string Title => $"{Session.Subject} – {Session.ParticipantName}";
        public string Time => Session.Time ?? "";
        public string Badge => ComputeBadge();
        public Color BadgeBackgroundColor => ComputeBadgeBackground();
        public Color BadgeTextColor => ComputeBadgeTextColor();

        // White for confirmed, yellow for pending — used on the main page
        public Color CardBackground => Session.Status == "Pending"
            ? Color.FromArgb("#FFFDE7")
            : Colors.White;

        // Green for confirmed, yellow for pending — used on the calendar page
        public Color CalendarCardBackground => Session.Status == "Pending"
            ? Color.FromArgb("#FFFDE7")
            : Color.FromArgb("#F0FAF0");

        // Label shown inside the card for pending state
        public bool IsPending => Session.Status == "Pending";

        private string ComputeBadge()
        {
            if (!DateTime.TryParse(Session.Date, out var date)) return Session.Date ?? "";
            var today = DateTime.Today;
            if (date.Date == today) return "Today";
            if (date.Date == today.AddDays(1)) return "Tomorrow";
            return date.ToString("MMM d", CultureInfo.InvariantCulture);
        }

        private Color ComputeBadgeBackground() => ComputeBadge() switch
        {
            "Today" => Color.FromArgb("#EEF0FF"),
            "Tomorrow" => Color.FromArgb("#E8F5E9"),
            _ => Color.FromArgb("#FFF8E1")
        };

        private Color ComputeBadgeTextColor() => ComputeBadge() switch
        {
            "Today" => Color.FromArgb("#5C52D5"),
            "Tomorrow" => Color.FromArgb("#2E7D32"),
            _ => Color.FromArgb("#E65100")
        };
    }
}
