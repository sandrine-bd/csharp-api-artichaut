namespace ApiArtichaut.Client.Services;

/// <summary>
/// Keeps track of how long the current login is valid.
/// </summary>
public class Session
{
    public DateTime? ExpiresAt { get; private set; }

    public void Start(DateTime expiresAt)
    {
        ExpiresAt = expiresAt;
    }

    public bool IsActive => ExpiresAt > DateTime.UtcNow;
}