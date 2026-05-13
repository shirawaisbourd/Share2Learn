namespace Share2Learn.Models
{
    public class AvailabilitySlot
    {
        public string? Id { get; set; }
        public string? MentorId { get; set; }
        public string? MentorName { get; set; }
        public string? Subject { get; set; }
        public List<string>? Grades { get; set; }   // grade levels this slot is open to
        public string? Date { get; set; }            // "yyyy-MM-dd"
        public string? StartTime { get; set; }       // "HH:mm"
        public string? EndTime { get; set; }         // "HH:mm"
    }
}
