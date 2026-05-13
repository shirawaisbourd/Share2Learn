using Firebase.Auth;
using Firebase.Auth.Providers;
using Share2Learn.Service.DBService;

namespace Share2Learn.Service.DBService.Firebase
{
    public class FirebaseAuthService : IAuthService
    {
        private readonly FirebaseAuthClient _authClient;
        private readonly IAppLogger _logger;
        private const string ApiKey = "AIzaSyAvKbxjJvf0jlwVAr04bUlogSQfAW8fJ-8";

        public FirebaseAuthService(IAppLogger logger)
        {
            _logger = logger;

            var config = new FirebaseAuthConfig()
            {
                // ── Paste your values from google-services.json ──────────────
                ApiKey = ApiKey,   // current_api_key  (google-services.json → client → api_key → current_key)
                AuthDomain = "share2learndb.firebaseapp.com",   // project_id + ".firebaseapp.com"
                // ────────────────────────────────────────────────────────────
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                }
                // Uncomment below to persist login across restarts:
                // UserRepository = new FileUserRepository("Share2LearnCurrentUser")
            };

            _authClient = new FirebaseAuthClient(config);
        }

        // ── Sign In ──────────────────────────────────────────────────────────
        public async Task<string> SignIn(string userEmail, string userPassword)
        {
            try
            {
                await _authClient.SignInWithEmailAndPasswordAsync(userEmail, userPassword);
                return _authClient.User.Info.Uid;
            }
            catch (FirebaseAuthException ex)
            {
                string msg = ex.Message.Contains("INVALID_LOGIN_CREDENTIALS")
                    ? "Incorrect email or password!"
                    : "Sign in failed: Unknown error!";
                _logger.LogDebug($"SignIn failed [{userEmail}]: {msg}");
                throw new Exception(msg);
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"SignIn failed [{userEmail}]: {ex.Message}");
                throw new Exception("Sign in failed!");
            }
        }

        // ── Create Auth ──────────────────────────────────────────────────────
        public async Task<string> CreateAuth(string userEmail, string userPassword)
        {
            try
            {
                await _authClient.CreateUserWithEmailAndPasswordAsync(userEmail, userPassword);
                _logger.LogDebug($"Auth created for: {userEmail}");
                return _authClient.User.Uid;
            }
            catch (FirebaseAuthException ex)
            {
                string msg = ex.Message switch
                {
                    var m when m.Contains("INVALID_EMAIL") => "Invalid email address!",
                    var m when m.Contains("EMAIL_EXISTS") => "This email is already registered!",
                    var m when m.Contains("WEAK_PASSWORD") => "Password is too weak (min 6 chars)!",
                    _ => "Registration failed!"
                };
                _logger.LogDebug($"CreateAuth failed [{userEmail}]: {ex.Message}");
                throw new Exception(msg);
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"CreateAuth failed [{userEmail}]: {ex.Message}");
                throw new Exception("Registration failed!");
            }
        }

        // ── Remove Auth ──────────────────────────────────────────────────────
        public async Task RemoveAuth(string userEmail, string userPassword)
        {
            // Uncomment when needed:
            // await _authClient.SignInWithEmailAndPasswordAsync(userEmail, userPassword);
            // await _authClient.User.DeleteAsync();
            await Task.CompletedTask;
        }

        // ── Sign Out ─────────────────────────────────────────────────────────
        public async Task SignOut()
        {
            // Firebase.Auth client is stateless by default when no UserRepository is set.
            // If you add FileUserRepository, call _authClient.SignOut() here.
            await Task.CompletedTask;
        }

        // ── Get ID Token ─────────────────────────────────────────────────────
        public async Task<string?> GetIdTokenAsync()
        {
            if (_authClient.User == null) return null;
            return await _authClient.User.GetIdTokenAsync();
        }

        // ── Update Email ─────────────────────────────────────────────────────
        public async Task UpdateEmailAsync(string newEmail)
        {
            if (_authClient.User == null)
                throw new Exception("No active session. Please sign out and sign in again before changing your email.");

            var idToken = await _authClient.User.GetIdTokenAsync();

            using var http = new System.Net.Http.HttpClient();
            var payload = System.Text.Json.JsonSerializer.Serialize(new
            {
                idToken,
                email = newEmail,
                returnSecureToken = true
            });
            var response = await http.PostAsync(
                $"https://identitytoolkit.googleapis.com/v1/accounts:update?key={ApiKey}",
                new System.Net.Http.StringContent(payload, System.Text.Encoding.UTF8, "application/json"));

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to update email: {error}");
            }
        }
    }
}
