using Firebase;
using Firebase.Auth;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

public class AuthManager : MonoBehaviour
{
    public static UnityAction LoginSuccessful;
    public static UnityAction FirebaseAuthEvent;
    [Header("Game Stuff")]
    public GameConfig gameConfig;

    [Header("Firebase Stuff")]
    public DependencyStatus dependencyStatus;
    public FirebaseAuth auth;
    public FirebaseUser user;

    private void OnEnable()
    {
        SignInWindow.LoginRequest += TryLogin;
        SignInWindow.RegisterRequest += TryRegister;
    }

    private void OnDisable()
    {
        SignInWindow.LoginRequest -= TryLogin;
        SignInWindow.RegisterRequest -= TryRegister;
    }

    private void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                InitializeFirebase();
            }
            else
            {
                Debug.Log("Maamlaat nahi chalengy");
            }
        }, TaskScheduler.FromCurrentSynchronizationContext());
    }

    void InitializeFirebase()
    {
        auth = FirebaseAuth.DefaultInstance;
        FirebaseAuthEvent?.Invoke();
    }

    void TryLogin(string email, string password)
    {
        StartCoroutine(Login(email, password));
    }

    void TryRegister(string email, string password)
    {
        StartCoroutine(Register(email, password));
    }

    IEnumerator Login(string email, string password)
    {
        var LoginTask = auth.SignInWithEmailAndPasswordAsync(email, password);
        yield return new WaitUntil(predicate: () => LoginTask.IsCompleted);
        bool err = true;
        if (LoginTask.Exception != null)
        {
            Debug.Log("Login nahi hona");
            FirebaseException exception = LoginTask.Exception.GetBaseException() as FirebaseException;
            AuthError error = (AuthError)exception.ErrorCode;

            string message = "Login Failed";
            switch (error)
            {
                case AuthError.MissingEmail:
                    message = "Missing Email";
                    break;
                case AuthError.MissingPassword:
                    message = "Missing Password";
                    break;
                case AuthError.WrongPassword:
                    message = "Wrong Password";
                    break;
                case AuthError.InvalidEmail:
                    message = "Invalid Email";
                    break;
                case AuthError.UserNotFound:
                    message = "User Not Found";
                    break;
            }
            SignInWindow.ShowMessage?.Invoke(err, message);
        }
        else
        {
            err = false;
            user = LoginTask.Result.User;
            Debug.Log("Login with user" + user.DisplayName);
            SignInWindow.ShowMessage?.Invoke(false, "Logged In");
            LoginSuccessful?.Invoke();
        }
    }

    IEnumerator Register(string email, string password)
    {
        string message = "";
        bool err = true;
        if (email == "")
        {
            message = "Missing Username";
        }
        else if (password == "")
        {
            message = "Missing Password";
        }
        else
        {
            var RegisterTask = auth.CreateUserWithEmailAndPasswordAsync(email, password);
            yield return new WaitUntil(() => RegisterTask.IsCompleted);
            if (RegisterTask.Exception != null)
            {
                Debug.Log("Login nahi hona");
                FirebaseException exception = RegisterTask.Exception.GetBaseException() as FirebaseException;
                AuthError error = (AuthError)exception.ErrorCode;

                message = "Register Failed";
                switch (error)
                {
                    case AuthError.MissingEmail:
                        message = "Missing Email";
                        break;
                    case AuthError.MissingPassword:
                        message = "Missing Password";
                        break;
                    case AuthError.WeakPassword:
                        message = "Weak Password";
                        break;
                    case AuthError.EmailAlreadyInUse:
                        message = "Email Already In Use";
                        break;
                }
                SignInWindow.ShowMessage?.Invoke(err, message);
            }
            else
            {
                err = false;
                user = RegisterTask.Result.User;
                message = "Registered User";
                Debug.Log("Registered with user" + user.Email);
                if (user != null)
                {
                    string randomName = gameConfig.GetRandomUsername();
                    UserProfile profile = new UserProfile { DisplayName = randomName };
                    var ProfileTask = user.UpdateUserProfileAsync(profile);
                    yield return new WaitUntil(() => ProfileTask.IsCompleted);
                    if (ProfileTask.Exception != null)
                    {
                        message = "Updating profile failed.";
                        Debug.Log("Error while updating profile");
                    }
                    else
                    {
                        message = "Registered ,Trying to Login.";
                        TryLogin(user.Email, password);
                    }
                }
            }
        }
        SignInWindow.ShowMessage?.Invoke(err, message);
    }
}
