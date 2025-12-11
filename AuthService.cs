using System;
public class AuthService
{
    private const string CORRECT_PASS = "artej67"; 

    public bool Login(string user, string password)
    {
        if (user == "root" && password == CORRECT_PASS)
        {
            LogD.Log("AuthService", "root user logged in.");
            return true;
        }
        LogD.Log("AuthService", "Login attempt failed.");
        return false;
    }
}