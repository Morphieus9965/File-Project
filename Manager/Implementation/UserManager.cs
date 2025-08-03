using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using FILE.Manager.Interfaces;
using FILE.Models.BaseEntity;


namespace FILE.Models.Implementation
{

public class UserManager 
{
        private static readonly List<User1> _users = new List<User1>
        {
            new User
        {
                Id = 1, Name = "kay", email = "Kaymorphieus@gmail.com",Balance = "0",Gender = Gender.male
        }
        };
    public User1 Get(int id)
    {
        foreach (var User in _users)
        {
            if (User1.Id == id)
            {
                return User;
            }

        }
        return null;
    }
    public User1 Get(string Email)
    {
        foreach (var User in _users)
        {
            if (User.Email == Email)
            {
                return User;
            }

        }
        return null;
    }
    public List<User1> GetAll()
    {
        return _users.ToList();
    }

    public void SignUp(string username, string password)
    {
        foreach (var user in _users)
        {
                if (user.User == username)
                    throw new Exception("Username already exists");
        }
            string users = Console.ReadLine();
            int user1 = int.Parse(users);
                    _users.Add(new User1(username, password, "0", "0", _user1.Count + 1));
        }
    public User1 Login(string email, string password)
    {
        foreach (var User in _users)
        {
            if (User.Email == email && User.Password == password)
            {
                return User;
            }

        }
        return null;
    }

        public void Deposit(decimal amount)
        {
            if (_users == null)
                throw new Exception("No user logged in.");
            if (amount <= 0)
                throw new Exception("Amount must be greater than 0.");
            decimal balance = 0;
            decimal.TryParse(_users.Balance, out balance);
            balance += amount;
            _users.Balance = balance.ToString();
        }

    string Path = @"C:\Users\DELL\OneDrive\Desktop\File";

    public void User()
    {
        ReadUserFromFile();
    }

    public void ReadUserFromFile()
    {
        if (File.Exists(Path))
        {
            var User = File.ReadAllLines(Path);
            foreach (var UserK in _users)
            {
                _users.Add(User.To_users(_users));
            }
        }
        else
        {
            string Path = @"C:\Users\DELL\OneDrive\Desktop\File";
            Director.CreateDitector(Path);
            string fileName = "User.txt";
            string fullPath = Path.Combine(Path, fileName);
            File.Create(fullpath);

        }
    }

        public void AddUserToFile(User1 user)
        {
            using (StreamWriter str = new StreamWriter(path,true))
            {
                str.WriteLine(user.ToString());
            }
        }
        public void RefreshFile()
        {
            using (StreamWriter str = new StreamWriter(path,true))
            {
                foreach (var user in _users)
                {
                    str.WriteLine(user.ToString());
                }
            }

        }
    }

    
}



