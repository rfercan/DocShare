using DocShare.Services;

public class DummyAuthService : IAdAuthService
{
    public bool ValidateCredentials(string username, string password)
    {
        // Örnek geçici kullanıcılar
        var users = new Dictionary<string, string>
        {
            { "admin", "12345" },
            { "user1", "password1" }
        };

        return users.TryGetValue(username, out var pw) && pw == password;
    }
}
