namespace Testbed.Core;

/// <summary>Looks up users by name.</summary>
public sealed class UserDirectory
{
    private readonly List<string> _logins;

    /// <summary>Initializes a new instance of the <see cref="UserDirectory"/> class.</summary>
    /// <param name="logins">Known logins.</param>
    public UserDirectory(IEnumerable<string> logins)
    {
        ArgumentNullException.ThrowIfNull(logins);
        _logins = [.. logins];
    }

    /// <summary>Determines whether a login is known.</summary>
    /// <remarks>Logins are case-insensitive: "Ada" and "ada" are the same user.</remarks>
    /// <param name="login">The login to look for.</param>
    /// <returns><see langword="true"/> when the login is known.</returns>
    public bool Contains(string login)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(login);

        return _logins.Any(l => l.Equals(login, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Finds a login and returns it in its stored spelling.</summary>
    /// <param name="login">The login to look for, in any casing.</param>
    /// <returns>The stored spelling, or <see langword="null"/> when not found.</returns>
    public string? Resolve(string login)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(login);

        return _logins.FirstOrDefault(l => l.Equals(login, StringComparison.OrdinalIgnoreCase));
    }
}
