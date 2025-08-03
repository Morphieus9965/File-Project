using System;
using System.Collections.Generic;
using FILE.Manager.Interfaces;
using FILE.Models.BaseEntity;
using FILE.Models.Implementation;


namespace FILE.Menu
{
public class MainMenu
{
    private readonly IUserManager _userManager;
    private readonly IFoodManager _foodManager;
    private readonly IOrderManager _orderManager;


        public MainMenu(IUserManager userManager,IFoodManager foodManager,IOrderManager orderManager)
        {
            _userManager = userManager;
            _foodManager = foodManager;
            _orderManager = orderManager;
        }
    public void Show()
    {
    while (true)
    {
        ShowMainMenu();
        var item = Console.ReadLine();
        {
            switch (item)
            {
                case "1" : Signup(); break;
                case "2" : Login(); break;
                case "3" : ShowMainMenu(); break;
                case "4" : PlaceOrder(); break;
                case "5" : DepositFunds(); break;
                case "6" : ViewBalance(); break;
                default:
                Console.WriteLine("Invalid Input");
                Console.WriteLine("Press Enter to continue...");
                break;
                
            }
        }
    }
    }

    public void ShowMainMenu()
    {
        Console.Clear();
        Console.WriteLine("---- Wellcome To Stellum -----");
        Console.WriteLine("Note: Please Deposit before Ordering");
        Console.WriteLine("1 . Signup");
        Console.WriteLine("2. Login ");
        Console.WriteLine("3 . Menu");
        Console.WriteLine("4. PlaceOrder");
        Console.WriteLine("5. Deposit");
        Console.WriteLine("6. View Balance");

            
    }
    public void Signup()
    {
        Console.Clear();
        Console.WriteLine("Enter Username");
        var Name = Console.ReadLine();
        Console.WriteLine("Enter Password");
        var Password = Console.ReadLine();

        try
        {
            _userManager.SignUp(Name, Password);
            Console.WriteLine("Signup Successful");
        }
        catch (Exception ex)
        {
            
            Console.WriteLine($"Error :{ex.Message}");
            throw;
        }
    }
    public void Login()
    {
        Console.Clear();
        Console.WriteLine("Enter Username");
        var name = Console.ReadLine();
        Console.WriteLine("Enter Password");
        var password = Console.ReadLine();
        if (_userManager.Login(name, password))
        {
            Console.WriteLine("Login Successful ");
        }
        else
        {
            Console.WriteLine("Inavlid Login Details");
        }
    }
        private void DepositFunds()
        {

            Console.Write("Enter amount to deposit: ₦");
            var input = Console.ReadLine();
            if (decimal.TryParse(input, out decimal amount) && amount > 0m)
            {
                if (decimal.TryParse(_userManager.Balance, out decimal currentBalance))
                {
                    decimal newBalance = currentBalance + amount;
                    UserManager.Balance = newBalance.ToString();
                    Console.WriteLine($"Deposit successful! New balance: ₦{newBalance}");
                }
                else
                {
                    Console.WriteLine("Stored balance is invalid.");
                }
            }
            else
            {
                Console.WriteLine("Invalid amount.");
            }
        }

        private void ShowFoodMenu()
        {
            Console.WriteLine("--- Food Menu ---");
            foreach (var food in _foodManager.Menu)
            {
                Console.WriteLine($"ID: {food.Id} | {food.Name} - {food.Description} - ₦{food.Price}");
            }
        }

        private void PlaceOrder()
        {
            if (UserManager._users == null)
            {
                Console.WriteLine("You must be logged in to place an order.");
                return;
            }

            decimal balance = 0;
            decimal.TryParse(UserManager._users.Balance, out balance);
            if (balance <= 0)
            {
                Console.WriteLine("You have no funds. Please deposit before placing an order.");
                return;
            }

            ShowFoodMenu();
            Console.Write("Enter food IDs to order (comma separated): ");
            var input = Console.ReadLine();
            var ids = input.Split(',');
            var items = new List<Food1>();
            decimal total = 0;

            foreach (var idStr in ids)
            {
                if (int.TryParse(idStr.Trim(), out int id))
                {
                    var food = _foodManager.GetFoodById(id);
                    if (food != null)
                    {
                        items.Add(food);
                        total += food.Price;
                    }
                }
            }

            if (items.Count == 0)
            {
                Console.WriteLine("No valid food items selected.");
                return;
            }

            if (balance < total)
            {
                Console.WriteLine($"Insufficient balance. Your balance is ₦{balance}, but the order total is ₦{total}.");
                return;
            }

            balance -= total;
            UserManager._users.Balance = balance.ToString();

            _orderManager.PlaceOrder(UserManager._users.Id, items, total);
            Console.WriteLine($"Order placed! Total: ₦{total}. Remaining balance: ₦{balance}");
        }

        private void ViewMyOrders()
        {
            if (UserManager._users == null)
            {
                Console.WriteLine("You must be logged in to view your orders.");
                return;
            }

            var orders = _orderManager.GetOrdersByCustomer(UserManager._users.Id);
            if (orders.Count == 0)
            {
                Console.WriteLine("No orders found.");
                return;
            }

            foreach (var order in orders)
            {
                Console.WriteLine($"Order #{order.Id} on {order.OrderDate}: ₦{order.TotalAmount}");
                foreach (var food in order.Items)
                {
                    Console.WriteLine($"  - {food.Name} ({food.Price})");
                }
            }
        }

        private void ViewBalance()
        {
            if (UserManager._users == null)
            {
                Console.WriteLine("You must be logged in to view your balance.");
                return;
            }
            decimal balance = 0;
            decimal.TryParse(UserManager._users.Balance, out balance);
            Console.WriteLine($"Your current balance is: ₦{balance}");
        }
    }

}