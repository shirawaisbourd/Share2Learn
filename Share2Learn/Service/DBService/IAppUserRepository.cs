using Share2Learn.Models;

namespace Share2Learn.Service.DBService
{
    public interface IAppUserRepository
    {
        /// <summary>
        /// Creates Firebase Auth + writes the user document to Realtime DB.
        /// Returns the new Firebase UID.
        /// </summary>
        Task<string> CreateAsync(AppUser appUser);

        Task UpdateAsync(AppUser appUser);
        Task DeleteAsync(AppUser appUser);

        /// <summary>Signs in via Firebase Auth then fetches the user node from Realtime DB.</summary>
        Task<AppUser> SignInAsync(string userEmail, string userPassword);

        Task<AppUser> GetUserByIdAsync(string userId);
        List<AppUser> GetAllAsync();
        Task SetToAdmin(string userId);
    }
}
