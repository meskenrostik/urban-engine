using System;
using System.Collections.Generic;
using System.Linq;

namespace kursovay
{
    public class User
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public DateTime BirthDate { get; set; }
        public bool IsAdmin { get; set; }

        // Простая база данных пользователей (в реальном проекте используйте настоящую БД)
        public static List<User> Users = new List<User>();

        static User()
        {
            // Добавляем тестового пользователя
            Users.Add(new User
            {
                Email = "test@test.com",
                Password = "123",
                Name = "Тестовый пользователь",
                Phone = "+7 (999) 123-45-67",
                BirthDate = new DateTime(1990, 1, 1),
                IsAdmin = true
            });
        }

        public static bool Register(string email, string password, string name, string phone, DateTime birthDate)
        {
            // Проверяем, не занят ли email
            if (Users.Any(u => u.Email == email))
                return false;

            Users.Add(new User
            {
                Email = email,
                Password = password,
                Name = name,
                Phone = phone,
                BirthDate = birthDate,
                IsAdmin = false
            });

            return true;
        }

        public static User Login(string email, string password)
        {
            return Users.FirstOrDefault(u => u.Email == email && u.Password == password);
        }
    }
}
