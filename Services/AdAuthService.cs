using DocShare.Services;
using System.DirectoryServices.AccountManagement;



public class AdAuthService : IAdAuthService
{
    private readonly string _domain;
    private readonly string[] _controllers;

    public AdAuthService(IConfiguration config)
    {
        _domain = config["Authentication:Domain"] ?? string.Empty;
        _controllers = config.GetSection("Authentication:DomainControllers").Get<string[]>() ?? Array.Empty<string>();
    }

    public bool ValidateCredentials(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || username.Length > 256) return false;
        if (!IsSafeUsername(username)) return false;

        var endpoints = _controllers.Where(x => !string.IsNullOrEmpty(x)).ToList();
        if (!string.IsNullOrEmpty(_domain)) endpoints.Add(_domain);

        foreach (var endpoint in endpoints)
        {
            try
            {
                using var pc = new PrincipalContext(ContextType.Domain, endpoint);
                if (pc.ValidateCredentials(username, password, ContextOptions.Negotiate))
                    return true;
            }
            catch
            {
                // Log
            }
        }

        return false;
    }

    private bool IsSafeUsername(string u)
    {
        if (u.Contains('*') || u.Contains('(') || u.Contains(')') || u.Contains('\\'))
            return false;
        return true;
    }
}
