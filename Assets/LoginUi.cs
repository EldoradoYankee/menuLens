using UnityEngine;
using UnityEngine.UI;

public class LoginUI : MonoBehaviour
{
    public FileUserDatabase db;
    public InputField emailInput;
    public InputField usernameInput;
    public InputField passwordInput;
    public Text feedbackText;

    public void OnRegister()
    {
        bool ok = db.RegisterUser(usernameInput.text, passwordInput.text);
        feedbackText.text = ok ? "Registered successfully!" : "Username already exists.";
    }

    public void OnLogin()
    {
        bool ok = db.Login(usernameInput.text, passwordInput.text);
        feedbackText.text = ok ? "Login successful!" : "Invalid username or password.";
    }
}