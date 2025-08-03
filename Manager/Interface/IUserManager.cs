using FILE.Manager.Interfaces;

namespace FILE.Manager.Interfaces{

    public interface IUserManager
    {
        void SignUp(string username, string password);
        bool Login(string username, string password);
        void Logout();
        void Deposit(decimal amount);
        void Get(int Id);
        void Get(string email);

}
}