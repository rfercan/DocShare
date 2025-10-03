namespace DocShare.Services
{
    public interface IAdAuthService
    {
        bool ValidateCredentials(string username, string password);
    }
}
