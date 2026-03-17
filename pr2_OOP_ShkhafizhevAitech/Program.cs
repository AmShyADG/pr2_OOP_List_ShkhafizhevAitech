using System;
using System.Collections.Generic;
using System.Linq;

namespace SimpleChat
{
    // Класс сообщения чата
    public class ChatMessage
    {
        public string User { get; set; }
        public string Text { get; set; }
        public DateTime Time { get; set; }

        public ChatMessage(string user, string text)
        {
            User = user;

            // Ограничение длины сообщения
            if (text.Length > 50)
                Text = text.Substring(0, 47) + "...";
            else
                Text = text;

            Time = DateTime.Now;
        }

        public void Print()
        {
            Console.WriteLine($"[{Time:HH:mm:ss}] {User}: {Text}");
        }
    }

    class Program
    {
        static List<ChatMessage> messages = new List<ChatMessage>();
        static string currentUser = "";

        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("        ПРОСТОЙ ЧАТ");
            Console.WriteLine("========================================");

            // Вход в чат
            Console.Write("\nВведите ваше имя: ");
            currentUser = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(currentUser))
                currentUser = "Гость";

            Console.WriteLine($"\nДобро пожаловать в чат, {currentUser}!");
            Console.WriteLine("Максимальная длина сообщения: 50 символов");

            // Добавляем несколько тестовых сообщений
            AddTestMessages();

            bool exit = false;
            while (!exit)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        SendMessage();
                        break;
                    case "2":
                        ShowAllMessages();
                        break;
                    case "3":
                        FilterByUser();
                        break;
                    case "4":
                        ShowLastMessages();
                        break;
                    case "5":
                        ShowChatStats();
                        break;
                    case "6":
                        ChangeUser();
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Выход из чата. До свидания!");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nНажмите любую клавишу...");
                    Console.ReadKey();
                }
            }
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine($"========================================");
            Console.WriteLine($"        ЧАТ | Пользователь: {currentUser}");
            Console.WriteLine($"========================================");
            Console.WriteLine("1. Отправить сообщение");
            Console.WriteLine("2. Показать все сообщения");
            Console.WriteLine("3. Фильтр по пользователю");
            Console.WriteLine("4. Последние 5 сообщений");
            Console.WriteLine("5. Статистика чата");
            Console.WriteLine("6. Сменить пользователя");
            Console.WriteLine("0. Выход");
            Console.WriteLine("========================================");
            Console.Write("Выберите действие: ");
        }

        static void SendMessage()
        {
            Console.WriteLine("\n=== ОТПРАВКА СООБЩЕНИЯ ===");
            Console.Write("Введите сообщение (макс. 50 символов): ");
            string text = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Сообщение не может быть пустым!");
                return;
            }

            ChatMessage msg = new ChatMessage(currentUser, text);
            messages.Add(msg);

            Console.WriteLine($"✓ Сообщение отправлено в {msg.Time:HH:mm:ss}");

            // Показываем как обрезалось сообщение если было длинное
            if (text.Length > 50)
            {
                Console.WriteLine($"Исходная длина: {text.Length} символов");
                Console.WriteLine($"Обрезано до: 50 символов");
            }
        }

        static void ShowAllMessages()
        {
            Console.WriteLine("\n=== ВСЕ СООБЩЕНИЯ ===");

            if (messages.Count == 0)
            {
                Console.WriteLine("Сообщений пока нет");
                return;
            }

            foreach (var msg in messages)
            {
                msg.Print();
            }

            Console.WriteLine($"\nВсего сообщений: {messages.Count}");
        }

        static void FilterByUser()
        {
            Console.WriteLine("\n=== ФИЛЬТР ПО ПОЛЬЗОВАТЕЛЮ ===");

            // Показываем список уникальных пользователей
            var users = messages.Select(m => m.User).Distinct().ToList();

            if (users.Count == 0)
            {
                Console.WriteLine("Нет пользователей в чате");
                return;
            }

            Console.WriteLine("Активные пользователи:");
            for (int i = 0; i < users.Count; i++)
            {
                int count = messages.Count(m => m.User == users[i]);
                Console.WriteLine($"{i + 1}. {users[i]} ({count} сообщений)");
            }

            Console.Write("\nВведите имя пользователя: ");
            string filterUser = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(filterUser))
            {
                Console.WriteLine("Имя не может быть пустым");
                return;
            }

            var filtered = messages.Where(m =>
                m.User.Equals(filterUser, StringComparison.OrdinalIgnoreCase)).ToList();

            if (filtered.Count == 0)
            {
                Console.WriteLine($"У пользователя {filterUser} нет сообщений");
                return;
            }

            Console.WriteLine($"\nСообщения от {filterUser}:");
            foreach (var msg in filtered)
            {
                msg.Print();
            }
        }

        static void ShowLastMessages()
        {
            Console.WriteLine("\n=== ПОСЛЕДНИЕ 5 СООБЩЕНИЙ ===");

            if (messages.Count == 0)
            {
                Console.WriteLine("Сообщений пока нет");
                return;
            }

            // Берем последние 5 сообщений (или меньше если их меньше 5)
            int takeCount = Math.Min(5, messages.Count);
            var lastMessages = messages.Skip(messages.Count - takeCount).Take(takeCount);

            foreach (var msg in lastMessages)
            {
                msg.Print();
            }
        }

        static void ShowChatStats()
        {
            Console.WriteLine("\n=== СТАТИСТИКА ЧАТА ===");

            if (messages.Count == 0)
            {
                Console.WriteLine("Сообщений пока нет");
                return;
            }

            var users = messages.Select(m => m.User).Distinct();

            Console.WriteLine($"Всего сообщений: {messages.Count}");
            Console.WriteLine($"Участников: {users.Count()}");
            Console.WriteLine($"Первый чат: {messages.First().Time:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"Последний чат: {messages.Last().Time:HH:mm:ss}");

            Console.WriteLine("\nСтатистика по пользователям:");
            foreach (var user in users)
            {
                int count = messages.Count(m => m.User == user);
                double percent = (double)count / messages.Count * 100;
                Console.WriteLine($"  {user}: {count} сообщ. ({percent:F1}%)");
            }

            // Средняя длина сообщения
            double avgLength = messages.Average(m => m.Text.Length);
            Console.WriteLine($"\nСредняя длина сообщения: {avgLength:F1} символов");
        }

        static void ChangeUser()
        {
            Console.WriteLine("\n=== СМЕНА ПОЛЬЗОВАТЕЛЯ ===");
            Console.Write("Введите новое имя: ");
            string newName = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(newName))
            {
                currentUser = newName;
                Console.WriteLine($"✓ Теперь вы {currentUser}");
            }
            else
            {
                Console.WriteLine("Имя не может быть пустым");
            }
        }

        static void AddTestMessages()
        {
            messages.Add(new ChatMessage("Анна", "Привет всем!"));
            messages.Add(new ChatMessage("Петр", "Как дела?"));
            messages.Add(new ChatMessage("Мария", "Что делаете?"));
            messages.Add(new ChatMessage("Анна", "Я программирую"));
            messages.Add(new ChatMessage("Петр", "Я тоже учу C#"));
            messages.Add(new ChatMessage("Иван", "Всем привет! Я новенький"));
            messages.Add(new ChatMessage("Мария", "Добро пожаловать, Иван!"));
            messages.Add(new ChatMessage("Анна", "Сегодня отличная погода"));

            // Добавляем длинное сообщение для демонстрации обрезки
            messages.Add(new ChatMessage("Тест",
                "Это очень длинное сообщение которое должно обрезаться потому что в чате ограничение на 50 символов!"));
        }
    }
}