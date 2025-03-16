using Entities.Model.Entities.Model;

using Entities.Model.Entities.Model;

namespace MemberPresentationLayer
{
    public class SessionManager
    {
        /// <summary>
        /// Singleton instance of the SessionManager.
        /// Lazy Initialization with Lazy<T>
        /// </summary>
        private static readonly Lazy<SessionManager> _instance = new Lazy<SessionManager>(() => new SessionManager());
        private User? _currentUser;

        // Private constructor to enforce Singleton
        private SessionManager()
        {
            _currentUser = null;
        }

        public static SessionManager Instance => _instance.Value;

        public User? CurrentUser
        {
            get => _currentUser;
            set => _currentUser = value;
        }

        public bool IsLoggedIn => _currentUser != null;
    }
}
