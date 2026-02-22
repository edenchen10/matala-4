using HW1_ShirMuharer_EdenChen_Group39.DAL;
using System.Security.Cryptography;
using System.Text;

namespace HW1_ShirMuharer_EdenChen_Group39.Models
{
    public class User
    {
        int id;
        string name;
        string email;
        string password;
        bool active = true;

        public User(int id, string name, string email, string password, bool active)
        {
            Id = id;
            Name = name;
            Email = email;
            Password = password;
            Active = active;
        }

        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Email { get => email; set => email = value; }
        public string Password { get => password; set => password = value; }
        public bool Active { get => active; set => active = value; }

        public User() { }

        public List<User> Read()
        {
            DBservices dbs = new DBservices();
            return dbs.GetAllUsers();
        }

        public User Register()
        {
            DBservices dbs = new DBservices();
            // Hash password before sending to DB
            this.Password = HashPassword(this.Password);
            return dbs.RegisterUser(this);
        }


        public User Login(string email, string password)
        {
            DBservices dbs = new DBservices();
            // Hash password before comparing
            string hashedPassword = HashPassword(password);
            return dbs.LoginUser(email, hashedPassword);
        }


        public User Update()
        {
            DBservices dbs = new DBservices();
            // Hash password before updating (if password was changed)
            this.Password = HashPassword(this.Password);
            return dbs.UpdateUser(this);
        }

        public List<Meal> GetUserMeals(int userId)
        {
            DBservices dbs = new DBservices();
            return dbs.GetUserMeals(userId);
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hashBytes);
            }
        }

        public void RemoveMealFromUser(int userId, int mealId)
        {
            DBservices dbs = new DBservices();
            dbs.RemoveMealFromUser(userId, mealId);
        }
    }
}
