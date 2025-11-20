using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class User
{
    public string username;
    public string password;
}

[Serializable]
public class UserList
{
    public List<User> users = new List<User>();
}

public class FileUserDatabase : MonoBehaviour
{
    private string filePath;
    private UserList userList = new UserList();

    void Awake()
    {
        filePath = Path.Combine(Application.persistentDataPath, "users.json");
        LoadUsers();
    }

    // --- Public API ---

    public bool RegisterUser(string username, string password)
    {
        if (userList.users.Exists(u => u.username == username))
        {
            Debug.LogWarning("Username already exists");
            return false;
        }

        userList.users.Add(new User { username = username, password = password });
        SaveUsers();
        Debug.Log($"Registered user: {username}");
        return true;
    }

    public bool Login(string username, string password)
    {
        var user = userList.users.Find(u => u.username == username && u.password == password);
        bool success = user != null;
        Debug.Log(success ? "Login successful" : "Invalid credentials");
        return success;
    }

    // --- File IO ---
    private void SaveUsers()
    {
        string json = JsonUtility.ToJson(userList, true);
        File.WriteAllText(filePath, json);
        Debug.Log("User database saved to: " + filePath);
    }

    private void LoadUsers()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            userList = JsonUtility.FromJson<UserList>(json);
        }
        else
        {
            userList = new UserList();
            SaveUsers();
        }
    }
}