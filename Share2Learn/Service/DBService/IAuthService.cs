namespace Share2Learn.Service.DBService
{
    public interface IAuthService
    {
        /// <summary>Signs in with email + password. Returns the Firebase UID.</summary>
        Task<string> SignIn(string userEmail, string userPassword);

        /// <summary>Creates a Firebase Auth account. Returns the new Firebase UID.</summary>
        Task<string> CreateAuth(string email, string password);

        /// <summary>Removes the Firebase Auth account for the given credentials.</summary>
        Task RemoveAuth(string email, string password);

        Task SignOut();

        /// <summary>Returns the current signed-in user's Firebase ID token, or null if not signed in.</summary>
        Task<string?> GetIdTokenAsync();

        /// <summary>Updates the email in Firebase Authentication for the currently signed-in user.</summary>
        Task UpdateEmailAsync(string newEmail);
    }
}
