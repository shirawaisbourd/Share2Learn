using Share2Learn.Models;

namespace Share2Learn.ViewModels
{
    public class MentorSessionDisplayItem
    {
        public Session Session { get; }

        public MentorSessionDisplayItem(Session session) => Session = session;

        public string Title => $"{Session.Subject} · {Session.ParticipantName}";
        public string Time => Session.Time ?? "";
        public string Status => Session.Status ?? "Confirmed";

        public Color CardBackground => Status == "Pending"
            ? Color.FromArgb("#FFFBF0")
            : Color.FromArgb("#F0FAF0");

        public Color TimeColor => Status == "Pending"
            ? Color.FromArgb("#E65100")
            : Color.FromArgb("#2E7D32");
    }
}
