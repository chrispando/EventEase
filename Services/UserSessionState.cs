namespace EventEase.Services
{
    public class UserSessionState
    {
        public string? UserName { get; private set; }
        public bool IsLoggedIn { get; private set; }

        public event Action? OnChange;

        public void LogIn(string userName)
        {
            UserName = userName;
            IsLoggedIn = true;
            NotifyStateChanged();
        }

        public void LogOut()
        {
            UserName = null;
            IsLoggedIn = false;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
