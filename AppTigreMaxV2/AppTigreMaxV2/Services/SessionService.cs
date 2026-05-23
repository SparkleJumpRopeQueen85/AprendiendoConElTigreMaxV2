namespace AppTigreMaxV2.Services
{
    public class SessionService
    {
        private const string UserIdKey = "LoggedUserId";
        private const string UserModeKey = "UserMode";

        public int GetCurrentUserId() => Preferences.Get(UserIdKey, -1);
        public bool IsLoggedIn() => GetCurrentUserId() > 0;
        public bool IsTutorMode() => Preferences.Get(UserModeKey, "student") == "tutor";

        public void SetSession(int userId, bool isTutor)
        {
            Preferences.Set(UserIdKey, userId);
            Preferences.Set(UserModeKey, isTutor ? "tutor" : "student");
        }

        public void ClearSession()
        {
            Preferences.Remove(UserIdKey);
            Preferences.Remove(UserModeKey);
        }
    }
}