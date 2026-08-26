using ConsoleApp39;
using System;
using System.Collections.Generic;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Account account = new Account("Lorem123", "123456*");

account.Login();

namespace ConsoleApp39
{
    class Account
    {
        public string Username { get; set; }
        public string Password { get; set; }

        public Account(string username, string password)
        {
            Username = username;
            Password = password;
        }
        public void Login ()
        {
            if (Username == "Lorem123" && Password == "123456*")
            {
                Console.WriteLine("Giriş uğurludur");
            }
            else
            {
                Console.WriteLine("Email və ya password səhvdir");
            }
        }
        
    }
}