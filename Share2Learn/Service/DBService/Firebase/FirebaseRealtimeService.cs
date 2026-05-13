using Firebase.Database;
using Share2Learn.Service.DBService;

namespace Share2Learn.Service.DBService.Firebase
{
    /// <summary>
    /// Base class that owns the FirebaseClient connection.
    /// Repositories inherit from this instead of creating their own client.
    /// </summary>
    public class FirebaseRealtimeService : IDbInstance
    {
        protected readonly FirebaseClient _firebaseClient;

        public FirebaseRealtimeService(IAuthService authService)
        {
            _firebaseClient = new FirebaseClient(
                "https://share2learndb-default-rtdb.europe-west1.firebasedatabase.app/",
                new FirebaseOptions
                {
                    AuthTokenAsyncFactory = () => authService.GetIdTokenAsync()!
                });
        }

        public string Info() => "Type: Google Firebase Realtime Database";
    }
}
