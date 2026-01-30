using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp24
{
    internal class AuthService
    {
        private Dictionary<string, string> _users;

        public AuthService(Dictionary<string, string> users)
        {
            _users = users;
        }

        public bool Login(int maxAttempts)
        {
            int attempts = maxAttempts;

            while (attempts > 0)
            {
                Console.Write("Username: ");
                string username = Console.ReadLine();

                Console.Write("Password: ");
                string password = Console.ReadLine();

                if (_users.ContainsKey(username) && _users[username] == password)
                {
                    Console.WriteLine(" Access granted.");
                    return true;
                }

                attempts--;
                Console.WriteLine($"Invalid credentials. Attempts left: {attempts}");
            }

            Console.WriteLine("Access denied.");
            return false;
        }


    }
}
