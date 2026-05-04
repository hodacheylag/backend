using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace backend
{
    public class AuthOptions
    {
        public const string ISSUER = "BackendCourseworkServer";
        public const string AUDIENCE = "BackendCourseworkClient";

        private const string KEY = "super_secret_backend_coursework_key_12345";

        public const int LIFETIME = 60;

        public static SymmetricSecurityKey GetSymmetricSecurityKey()
        {
            return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(KEY));
        }
    }
}