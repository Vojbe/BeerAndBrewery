namespace Frontend.Services;

public class TokenService
{
    public string? AccessToken { get; private set; }

    public bool IsAuthenticated => !string.IsNullOrEmpty(AccessToken);

    public event Action OnChange = null!;

    public Task SetTokenAsync(string token)
    {
        AccessToken = token;
        NotifyStateChanged();
        return Task.CompletedTask;
    }

    public void Logout()
    {
        AccessToken = null;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange.Invoke();
}