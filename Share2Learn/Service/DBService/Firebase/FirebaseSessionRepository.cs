using Firebase.Database.Query;
using Share2Learn.Models;

namespace Share2Learn.Service.DBService.Firebase
{
    public class FirebaseSessionRepository : FirebaseRealtimeService, ISessionRepository
    {
        private const string SESSIONS_NODE = "sessions";
        private const string SLOTS_NODE = "availableSlots";
        private const string MENTOR_SLOTS_NODE = "mentorSlots";

        public FirebaseSessionRepository(IAuthService authService) : base(authService) { }

        public async Task<List<Session>> GetUpcomingSessionsAsync(string userId)
        {
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            var all = await _firebaseClient
                .Child(SESSIONS_NODE)
                .Child(userId)
                .OnceAsync<Session>();

            return all
                .Select(s => { var obj = s.Object; obj.Id = s.Key; return obj; })
                .Where(s => string.Compare(s.Date, today, StringComparison.Ordinal) >= 0)
                .OrderBy(s => s.Date)
                .ThenBy(s => s.Time)
                .ToList();
        }

        public async Task<List<AvailabilitySlot>> GetAvailableSlotsForDateAsync(string date)
        {
            try
            {
                var all = await _firebaseClient
                    .Child(SLOTS_NODE)
                    .Child(date)
                    .OnceAsync<AvailabilitySlot>();

                var slots = all
                    .Select(s => { var obj = s.Object; obj.Id = s.Key; return obj; })
                    .ToList();

                var verified = new List<AvailabilitySlot>();
                foreach (var slot in slots)
                {
                    if (string.IsNullOrEmpty(slot.Id) || string.IsNullOrEmpty(slot.MentorId))
                        continue;

                    try
                    {
                        var mentorCopy = await _firebaseClient
                            .Child(MENTOR_SLOTS_NODE)
                            .Child(slot.MentorId)
                            .Child(slot.Id)
                            .OnceSingleAsync<AvailabilitySlot>();

                        if (mentorCopy != null)
                        {
                            verified.Add(slot);
                        }
                        else
                        {
                            // Orphaned slot — clean it up silently
                            await _firebaseClient
                                .Child(SLOTS_NODE)
                                .Child(date)
                                .Child(slot.Id)
                                .DeleteAsync();
                        }
                    }
                    catch
                    {
                        verified.Add(slot);
                    }
                }

                return verified;
            }
            catch
            {
                return new List<AvailabilitySlot>();
            }
        }

        public async Task CreateSlotAsync(AvailabilitySlot slot)
        {
            var result = await _firebaseClient
                .Child(SLOTS_NODE)
                .Child(slot.Date!)
                .PostAsync(slot);
            slot.Id = result.Key;

            try
            {
                await _firebaseClient
                    .Child(MENTOR_SLOTS_NODE)
                    .Child(slot.MentorId!)
                    .Child(result.Key)
                    .PutAsync(slot);
            }
            catch
            {
                // Roll back the public slot so the data stays consistent
                await _firebaseClient
                    .Child(SLOTS_NODE)
                    .Child(slot.Date!)
                    .Child(result.Key)
                    .DeleteAsync();
                throw;
            }
        }

        public async Task<List<AvailabilitySlot>> GetUpcomingSlotsForMentorAsync(string mentorId)
        {
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            try
            {
                var all = await _firebaseClient
                    .Child(MENTOR_SLOTS_NODE)
                    .Child(mentorId)
                    .OnceAsync<AvailabilitySlot>();

                return all
                    .Select(s => { var obj = s.Object; obj.Id = s.Key; return obj; })
                    .Where(s => string.Compare(s.Date, today, StringComparison.Ordinal) >= 0)
                    .OrderBy(s => s.Date)
                    .ThenBy(s => s.StartTime)
                    .ToList();
            }
            catch
            {
                return new List<AvailabilitySlot>();
            }
        }

        public async Task CreateBookingRequestAsync(
            string studentId, string studentName,
            string mentorId, string mentorName,
            AvailabilitySlot slot)
        {
            var studentSession = new Session
            {
                UserId = studentId,
                Subject = slot.Subject,
                ParticipantName = mentorName,
                ParticipantId = mentorId,
                Date = slot.Date,
                Time = slot.StartTime,
                EndTime = slot.EndTime,
                Status = "Pending",
                SlotId = slot.Id
            };

            // Post under student → get the generated key
            var result = await _firebaseClient
                .Child(SESSIONS_NODE)
                .Child(studentId)
                .PostAsync(studentSession);
            var key = result.Key;

            // Put under mentor using the same key so both share the same session ID
            var mentorSession = new Session
            {
                Id = key,
                UserId = mentorId,
                Subject = slot.Subject,
                ParticipantName = studentName,
                ParticipantId = studentId,
                Date = slot.Date,
                Time = slot.StartTime,
                EndTime = slot.EndTime,
                Status = "Pending",
                SlotId = slot.Id
            };

            await _firebaseClient
                .Child(SESSIONS_NODE)
                .Child(mentorId)
                .Child(key)
                .PutAsync(mentorSession);

            // Remove from public available slots immediately so no other student can book the same slot
            if (!string.IsNullOrEmpty(slot.Id) && !string.IsNullOrEmpty(slot.Date))
            {
                await _firebaseClient
                    .Child(SLOTS_NODE)
                    .Child(slot.Date)
                    .Child(slot.Id)
                    .DeleteAsync();
            }
        }

        public async Task<List<Session>> GetPendingRequestsAsync(string mentorId)
        {
            var all = await _firebaseClient
                .Child(SESSIONS_NODE)
                .Child(mentorId)
                .OnceAsync<Session>();

            return all
                .Select(s => { var obj = s.Object; obj.Id = s.Key; return obj; })
                .Where(s => s.Status == "Pending")
                .OrderBy(s => s.Date)
                .ThenBy(s => s.Time)
                .ToList();
        }

        public async Task ApproveRequestAsync(string mentorId, string sessionId, string studentId, string? slotId, string? slotDate)
        {
            // PatchAsync sends a PATCH with {"Status":"Confirmed"} — correct JSON,
            // unlike PutAsync("Confirmed") which sends an unquoted bare string.
            var patch = new { Status = "Confirmed" };

            await _firebaseClient
                .Child(SESSIONS_NODE)
                .Child(mentorId)
                .Child(sessionId)
                .PatchAsync(patch);

            await _firebaseClient
                .Child(SESSIONS_NODE)
                .Child(studentId)
                .Child(sessionId)
                .PatchAsync(patch);

            if (!string.IsNullOrEmpty(slotId) && !string.IsNullOrEmpty(slotDate))
            {
                await _firebaseClient
                    .Child(SLOTS_NODE)
                    .Child(slotDate)
                    .Child(slotId)
                    .DeleteAsync();

                await _firebaseClient
                    .Child(MENTOR_SLOTS_NODE)
                    .Child(mentorId)
                    .Child(slotId)
                    .DeleteAsync();
            }
        }

        public async Task DeclineRequestAsync(string mentorId, string sessionId, string studentId, string? slotId, string? slotDate)
        {
            await _firebaseClient
                .Child(SESSIONS_NODE)
                .Child(mentorId)
                .Child(sessionId)
                .DeleteAsync();

            await _firebaseClient
                .Child(SESSIONS_NODE)
                .Child(studentId)
                .Child(sessionId)
                .DeleteAsync();

            // Restore the slot to public available slots so all students can book it again
            if (!string.IsNullOrEmpty(slotId) && !string.IsNullOrEmpty(slotDate))
            {
                try
                {
                    var slot = await _firebaseClient
                        .Child(MENTOR_SLOTS_NODE)
                        .Child(mentorId)
                        .Child(slotId)
                        .OnceSingleAsync<AvailabilitySlot>();

                    if (slot != null)
                    {
                        slot.Id = slotId;
                        await _firebaseClient
                            .Child(SLOTS_NODE)
                            .Child(slotDate)
                            .Child(slotId)
                            .PutAsync(slot);
                    }
                }
                catch { }
            }
        }

        public async Task DeleteSlotAsync(string mentorId, string slotId, string slotDate)
        {
            await _firebaseClient
                .Child(SLOTS_NODE)
                .Child(slotDate)
                .Child(slotId)
                .DeleteAsync();

            var stillExists = await _firebaseClient
                .Child(SLOTS_NODE)
                .Child(slotDate)
                .Child(slotId)
                .OnceSingleAsync<AvailabilitySlot>();

            if (stillExists != null)
                throw new Exception($"Firebase rules blocked deletion from availableSlots/{slotDate}/{slotId}. Fix the security rules in Firebase console.");

            await _firebaseClient
                .Child(MENTOR_SLOTS_NODE)
                .Child(mentorId)
                .Child(slotId)
                .DeleteAsync();
        }

        public async Task DeleteExpiredSlotsAsync(string mentorId)
        {
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            try
            {
                var all = await _firebaseClient
                    .Child(MENTOR_SLOTS_NODE)
                    .Child(mentorId)
                    .OnceAsync<AvailabilitySlot>();

                var expired = all
                    .Select(s => { var obj = s.Object; obj.Id = s.Key; return obj; })
                    .Where(s => !string.IsNullOrEmpty(s.Date) &&
                                string.Compare(s.Date, today, StringComparison.Ordinal) < 0)
                    .ToList();

                foreach (var slot in expired)
                {
                    if (slot.Id == null || slot.Date == null) continue;

                    await _firebaseClient
                        .Child(SLOTS_NODE)
                        .Child(slot.Date)
                        .Child(slot.Id)
                        .DeleteAsync();

                    await _firebaseClient
                        .Child(MENTOR_SLOTS_NODE)
                        .Child(mentorId)
                        .Child(slot.Id)
                        .DeleteAsync();
                }
            }
            catch { }
        }

        public async Task DeleteSessionAsync(string mentorId, string sessionId, string studentId, string? slotId, string? slotDate)
        {
            await _firebaseClient
                .Child(SESSIONS_NODE)
                .Child(mentorId)
                .Child(sessionId)
                .DeleteAsync();

            await _firebaseClient
                .Child(SESSIONS_NODE)
                .Child(studentId)
                .Child(sessionId)
                .DeleteAsync();

            // For pending sessions the slot lives in /mentorSlots/ — restore it so students can book again.
            // For confirmed sessions /mentorSlots/ is already empty so OnceSingleAsync returns null and we skip.
            if (!string.IsNullOrEmpty(slotId) && !string.IsNullOrEmpty(slotDate))
            {
                try
                {
                    var slot = await _firebaseClient
                        .Child(MENTOR_SLOTS_NODE)
                        .Child(mentorId)
                        .Child(slotId)
                        .OnceSingleAsync<AvailabilitySlot>();

                    if (slot != null)
                    {
                        slot.Id = slotId;
                        await _firebaseClient
                            .Child(SLOTS_NODE)
                            .Child(slotDate)
                            .Child(slotId)
                            .PutAsync(slot);
                    }
                }
                catch { }
            }
        }
    }
}
