using Share2Learn.Models;

namespace Share2Learn.Service.DBService
{
    public interface ISessionRepository
    {
        Task<List<Session>> GetUpcomingSessionsAsync(string userId);

        Task<List<AvailabilitySlot>> GetAvailableSlotsForDateAsync(string date);
        Task CreateSlotAsync(AvailabilitySlot slot);
        Task<List<AvailabilitySlot>> GetUpcomingSlotsForMentorAsync(string mentorId);

        Task CreateBookingRequestAsync(string studentId, string studentName, string mentorId, string mentorName, AvailabilitySlot slot);
        Task<List<Session>> GetPendingRequestsAsync(string mentorId);
        Task ApproveRequestAsync(string mentorId, string sessionId, string studentId, string? slotId, string? slotDate);
        Task DeclineRequestAsync(string mentorId, string sessionId, string studentId, string? slotId, string? slotDate);
        Task DeleteSlotAsync(string mentorId, string slotId, string slotDate);
        Task DeleteSessionAsync(string mentorId, string sessionId, string studentId, string? slotId, string? slotDate);
        Task DeleteExpiredSlotsAsync(string mentorId);
    }
}
