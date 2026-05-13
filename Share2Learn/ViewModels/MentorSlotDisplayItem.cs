using Share2Learn.Models;

namespace Share2Learn.ViewModels
{
    public class MentorSlotDisplayItem
    {
        public AvailabilitySlot Slot { get; }

        public MentorSlotDisplayItem(AvailabilitySlot slot) => Slot = slot;

        public string Subject => Slot.Subject ?? "";
        public string GradesLabel => Slot.Grades != null && Slot.Grades.Count > 0
            ? string.Join(", ", Slot.Grades)
            : "";
        public string Time => $"{Slot.StartTime} – {Slot.EndTime}";
    }
}
