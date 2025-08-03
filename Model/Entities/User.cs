namespace FILE.Models.BaseEntity
{
    


public class User1
{
    public string  Name;
    public string  Email;
    public string PhoneNumber;
    public string Password;
    public string User;

        public User1(string name, string email, string phoneNumber, string password, string user)
        {
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
            Password = password;
            User = user; 

        }
}
}