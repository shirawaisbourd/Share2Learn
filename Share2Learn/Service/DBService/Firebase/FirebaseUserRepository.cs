using Firebase.Database;
using Firebase.Database.Query;
using Share2Learn.Models;

namespace Share2Learn.Service.DBService.Firebase
{
    public class FirebaseUsersRepository : FirebaseRealtimeService, IAppUserRepository
    {
        private const string USERS_NODE = "users";

        private readonly IAuthService _authService;
        private readonly IAppLogger _logger;

        public FirebaseUsersRepository(IAuthService authService, IAppLogger logger)
            : base(authService)
        {
            _authService = authService;
            _logger = logger;
        }

        public async Task<string> CreateAsync(AppUser appUser)
        {
            // Step 1: Auth
            string userId = await _authService.CreateAuth(appUser.UserEmail!, appUser.UserPassword!);
            appUser.Id = userId;

            // Step 2: Save to DB — now throws so we can see the real error
            await SaveUserToDb(appUser);

            return userId;
        }

        public async Task<AppUser> SignInAsync(string userEmail, string userPassword)
        {
            string userId = await _authService.SignIn(userEmail, userPassword);

            AppUser? user = null;
            try
            {
                user = await GetUserByIdAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"GetUserByIdAsync failed: {ex.Message}");
            }

            if (user == null)
            {
                user = new AppUser
                {
                    Id = userId,
                    UserEmail = userEmail
                };
            }

            return user;
        }

        public async Task<AppUser> GetUserByIdAsync(string userId)
        {
            var user = await _firebaseClient
                .Child(USERS_NODE)
                .Child(userId)
                .OnceSingleAsync<AppUser>();

            return user;
        }

        public async Task UpdateAsync(AppUser appUser)
        {
            await _firebaseClient
                .Child(USERS_NODE)
                .Child(appUser.Id)
                .PutAsync(appUser);
        }

        public Task DeleteAsync(AppUser appUser) => throw new NotImplementedException();
        public List<AppUser> GetAllAsync() => throw new NotImplementedException();

        public async Task SetToAdmin(string userId)
        {
            await _firebaseClient
                .Child(USERS_NODE)
                .Child(userId)
                .Child("IsAdmin")
                .PutAsync(true);
        }

        private async Task SaveUserToDb(AppUser appUser)
        {
            await _firebaseClient
                .Child(USERS_NODE)
                .Child(appUser.Id)
                .PutAsync(new AppUser
                {
                    Id = appUser.Id,
                    FirstName = appUser.FirstName,
                    LastName = appUser.LastName,
                    Username = appUser.Username,
                    UserEmail = appUser.UserEmail,
                    UserPassword = appUser.UserPassword,
                    Role = appUser.Role,
                    Grade = appUser.Grade,
                    Subjects = appUser.Subjects,
                    TeachableGrades = appUser.TeachableGrades,
                    UserMobile = appUser.UserMobile,
                    RegDate = appUser.RegDate,
                    UBDate = appUser.UBDate,
                    IsAdmin = appUser.IsAdmin
                });
        }
    }
}