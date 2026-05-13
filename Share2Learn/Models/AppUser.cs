namespace Share2Learn.Models
{
    /// <summary>
    /// Matches the "users" node in Firebase Realtime Database.
    /// All fields must remain nullable so Firebase deserialization
    /// does not throw when a field is missing.
    /// </summary>
    public class AppUser
    {
        public string? Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Username { get; set; }
        public string? UserEmail { get; set; }
        public string? UserPassword { get; set; }  // stored for re-auth; hash in production
        public string? UserMobile { get; set; }
        public string? Grade { get; set; }              // Students: "7th Grade" | "8th Grade" | "9th Grade" | "10th Grade"
        public string? Role { get; set; }              // "Student" | "Mentor"
        public List<string>? Subjects { get; set; }    // Mentors only
        public List<string>? TeachableGrades { get; set; } // Mentors only
        public string? RegDate { get; set; }
        public string? UBDate { get; set; }
        public bool IsAdmin { get; set; } = false;
    }
}
