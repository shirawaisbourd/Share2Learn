namespace Share2Learn.Service
{
    public class LogService : IAppLogger
    {
        private const string TAG = "SHARE2LEARN";

        public void LogDebug(string message)
        {
#if ANDROID
            Android.Util.Log.Debug(TAG, message);
#else
            System.Diagnostics.Debug.WriteLine($"[{TAG}] DEBUG: {message}");
#endif
        }

        public void LogError(string message)
        {
#if ANDROID
            Android.Util.Log.Error(TAG, message);
#else
            System.Diagnostics.Debug.WriteLine($"[{TAG}] ERROR: {message}");
#endif
        }
    }
}
