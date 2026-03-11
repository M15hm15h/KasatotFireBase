using Firebase.Auth;
using Firebase.Auth.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KasatotFireBase.Service.FireBase
{
    public class FirebaseAuthService : IAuthService
    {
        private FirebaseAuthClient? _authClient;
        private IAppLogger _logger;

        public FirebaseAuthService(IAppLogger logger)
        {
            //Initialize Firebase Authentication Client
            var config = new FirebaseAuthConfig()
            {
                ApiKey = "AIzaSyBux1AB9whD6ZwOAetQX57b8bQZPZAd9jc", //google-services.json => current_key
                AuthDomain = "banknotopiadb.firebasestorage.app", //google-services.json => storage_bucket
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                },
                //UserRepository = new FileUserRepository("AppCurrentUser")
            };
            _authClient = new FirebaseAuthClient(config);
            _logger = logger;
        }
        public async Task<string> SignIn(string userEmail, string userPassword)
        {
            string errorMessage = string.Empty;
            try
            {
                await _authClient!.SignInWithEmailAndPasswordAsync(userEmail, userPassword);
                return _authClient.User.Info.Uid;
            }
            catch (FirebaseAuthException ex)
            {
                if (ex.Message.Contains("INVALID_LOGIN_CREDENTIALS"))
                {
                    errorMessage = "Incorrect email or password."; //אימייל או סיסמה אינם נכונים
                    _logger.LogDebug($" SignInAuth failed: {userEmail} {userPassword} {errorMessage}");
                }
                else
                {
                    errorMessage = "SignInAuth failed: Unknown exception!";
                    _logger.LogDebug($" SignInAuth failed: {userEmail} {userPassword}, Unknown exception!");
                }
                throw new Exception(errorMessage);
            }
            catch (Exception ex)
            {
                _logger.LogDebug($" SignInAuth failed: {userEmail} {userPassword}, {ex.Message}");
                throw new Exception($"SignIn failed!");
            }
        }






        public Task<string> CreateAuth(string userEmail, string userPassword)
        {
            throw new NotImplementedException();
        }
        public Task RemoveAuth(string userEmail, string userPassword)
        {
            throw new NotImplementedException();
        }
        public Task SignOut()
        {
            throw new NotImplementedException();
        }
    }
}
