using System.Linq;
using SmartVehicleRental.Data;
using SmartVehicleRental.Models;
using SmartVehicleRental.Utilities;

namespace SmartVehicleRental.Services
{
    public class AuthService
    {
        private readonly DataStore _db = DataStore.Instance;
        public Employee CurrentUser { get; private set; }
        public bool IsLoggedIn => CurrentUser != null;

        public bool Login(string username, string password)
        {
            var user = _db.Users.FirstOrDefault(u => u.Username == username);
            if (user == null) return false;
            if (!user.VerifyPassword(password)) return false;
            CurrentUser = user;
            return true;
        }

        public void Logout() => CurrentUser = null;

        public bool IsAdmin() => CurrentUser?.Role == UserRole.Admin;

        public void RequireAdmin()
        {
            if (!IsAdmin())
                throw new System.UnauthorizedAccessException("Admin access required.");
        }
    }
}
