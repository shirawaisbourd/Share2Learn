namespace Share2Learn.Service
{
    public interface IAppLogger
    {
        void LogDebug(string message);
        void LogError(string message);
    }
}
