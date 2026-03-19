using Firebase.Auth;
using Firebase.Auth.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KasatotFireBase.Service.DBService.FireBase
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
                // add new app: google console firebase => Add app => package name (right click on project name properties => debug => Aplication ID => register app 
                //to find: google console firebase => BanknotopiaDB => Kasata = > settings => project settings => general => your apps => google-services.json 
                ApiKey = "AIzaSyBux1AB9whD6ZwOAetQX57b8bQZPZAd9jc", //google-services.json => current_key
                AuthDomain = "banknotopiadb.firebaseapp.com", //google-services.json => project_id + ".firebaseapp.com"
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                },
                //UserRepository = new FileUserRepository("AppCurrentUser") //save login status localy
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
                return _authClient.User.Uid;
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
        public async Task<string> CreateAuth(string userEmail, string userPassword)
        {
            try
            {
                await _authClient!.CreateUserWithEmailAndPasswordAsync(userEmail, userPassword);
                _logger.LogDebug($"AppUser Auth {userEmail} created successfully");
                return _authClient.User.Uid;
            }
            catch (FirebaseAuthException ex)
            {
                string errorMessage = string.Empty;

                if (ex.Message.Contains("INVALID_EMAIL")) //Email failed validation - not real email
                {
                    errorMessage = "Invalid email adress!";
                }
                if (ex.Message.Contains("EMAIL_EXISTS"))
                {
                    errorMessage = "This email already exists!";
                }
                if (ex.Message.Contains("WEAK_PASSWORD"))
                {
                    errorMessage = "Weak password!";
                }

                _logger.LogDebug($"CreateUserAuth failed: {ex.Message}");
                throw new Exception(errorMessage);

                //// Exception reason
                //AuthErrorReason reason = ex.Reason;

                //string errorMessage = reason switch
                //{
                //	AuthErrorReason.InvalidEmailAddress => "Error: Incorrect email adress", // "כתובת האימייל לא תקינה",
                //	AuthErrorReason.WrongPassword => "Error: Incorrect password", // "סיסמה שגויה",					
                //	AuthErrorReason.EmailExists => "Error: This email allready exist", //"האימייל כבר רשום במערכת",
                //	_ => "Error: Unknown exception" // "אירעה שגיאה לא ידועה"
                //};

                //_appLogger.LogDebug($"Firebase Auth creation failed: {errorMessage}");				
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"CreateUserAuth failed: {ex.Message}");
                return "SignUp new user failed!";
            }
        }
        public async Task RemoveAuth(string userEmail, string userPassword)
        {
            //try
            //{
            //	//1 Authenticate the user to be deleted
            //	await _authClient!.SignInWithEmailAndPasswordAsync(userEmail, userPassword);
            //	//2 Delete the authenticated user
            //	await _authClient.User.DeleteAsync();
            //	//3 Re-authenticate the previous logged in user
            //	await _authClient!.SignInWithEmailAndPasswordAsync(
            //		(App.Current as App)!.CurrentUser!.UserEmail,
            //		(App.Current as App)!.CurrentUser!.UserPassword);

            //	_logger.LogDebug($"User {userEmail} removed from Auth successfully");
            //}
            //catch (Exception ex)
            //{
            //	_logger.LogDebug($"Remove user {userEmail} from Auth failed: {ex.Message}");
            //	throw new Exception("Remove user from Auth failed!");
            //}
        }

        //public async Task RessetPassword(string email)
        //{

        //    await _authClient!.ResetEmailPasswordAsync(email);
        //}
        public Task SignOut()
        {
            throw new NotImplementedException();
        }
    }
}
