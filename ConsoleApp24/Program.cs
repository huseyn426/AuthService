using ConsoleApp24;

Dictionary<string, string> users = new Dictionary<string, string>
        {
            { "admin", "1234" },
            { "user", "qwerty" },
            { "test", "test123" }
        };


AuthService authService= new AuthService(users);

bool isLogged = authService.Login(3);

if (isLogged)
{
    Console.WriteLine("Welcome!");
}