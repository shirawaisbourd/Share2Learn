namespace Share2Learn.Models
{
    public class Session
    {
        public string? Id { get; set; }
        public string? UserId { get; set; }
        public string? Subject { get; set; }
        public string? ParticipantName { get; set; }
        public string? ParticipantId { get; set; }
        public string? Date { get; set; }   // "yyyy-MM-dd"
        public string? Time { get; set; }    // "HH:mm" start
        public string? EndTime { get; set; } // "HH:mm" end
        public string? Status { get; set; }  // "Confirmed" | "Pending"
        public string? SlotId { get; set; } // ID of the AvailabilitySlot this was booked from
    }
}
