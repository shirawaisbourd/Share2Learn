using Share2Learn.Models;

namespace Share2Learn.ViewModels
{
    public class AvailabilitySlotDisplayItem
    {
        public AvailabilitySlot Slot { get; }

        public AvailabilitySlotDisplayItem(AvailabilitySlot slot) => Slot = slot;

        public string MentorName => Slot.MentorName ?? "";
        public string Subject => Slot.Subject ?? "";
        public string Time => $"{Slot.StartTime} – {Slot.EndTime}";
    }
}
