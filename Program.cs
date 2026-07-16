using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Pozdravlyator
{
    class Program
    {
        private static BirthdayService _service = new BirthdayService();
        private static bool _isRunning = true;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            
            Console.Title = "Поздравлятор";
            
            while (_isRunning)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔═══════════════════════════════════════════╗");
                Console.WriteLine("║           ПОЗДРАВЛЯТОР v1.0             ║");
                Console.WriteLine("╚═══════════════════════════════════════════╝");
                Console.ResetColor();
                
                ShowUpcomingBirthdays();

                Console.WriteLine("\n=== МЕНЮ ===");
                Console.WriteLine("1. Показать все дни рождения");
                Console.WriteLine("2. Показать сегодняшние и ближайшие");
                Console.WriteLine("3. Добавить запись");
                Console.WriteLine("4. Редактировать запись");
                Console.WriteLine("5. Удалить запись");
                Console.WriteLine("6. Поиск по имени");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыберите действие: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "0":
                        _isRunning = false;
                        break;
                    case "1":
                        ShowAllBirthdays();
                        break;
                    case "2":
                        ShowUpcomingBirthdays();
                        break;
                    case "3":
                        AddBirthday();
                        break;
                    case "4":
                        EditBirthday();
                        break;
                    case "5":
                        DeleteBirthday();
                        break;
                    case "6":
                        SearchBirthdays();
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ShowUpcomingBirthdays()
        {
            var todayBirthdays = _service.GetTodayBirthdays();
            var upcomingBirthdays = _service.GetUpcomingBirthdays(7);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n=== СЕГОДНЯ ДЕНЬ РОЖДЕНИЯ ===");
            Console.ResetColor();
            
            if (todayBirthdays.Any())
            {
                foreach (var b in todayBirthdays)
                {
                    PrintBirthdayCard(b);
                }
            }
            else
            {
                Console.WriteLine("Сегодня дней рождений нет.");
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n=== БЛИЖАЙШИЕ ДНИ РОЖДЕНИЯ (7 дней) ===");
            Console.ResetColor();

            if (upcomingBirthdays.Any())
            {
                foreach (var b in upcomingBirthdays)
                {
                    PrintBirthdayCard(b);
                }
            }
            else
            {
                Console.WriteLine("Нет ближайших дней рождений.");
            }
        }

        static void ShowAllBirthdays()
        {
            Console.Clear();
            var birthdays = _service.GetAllBirthdays();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n=== ВСЕ ДНИ РОЖДЕНИЯ ===");
            Console.ResetColor();

            if (birthdays.Any())
            {
                foreach (var b in birthdays)
                {
                    PrintBirthdayCard(b);
                }
            }
            else
            {
                Console.WriteLine("Список дней рождений пуст.");
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        static void PrintBirthdayCard(Birthday b)
        {
            var isToday = b.DaysUntilNextBirthday == 0;
            var daysUntil = b.DaysUntilNextBirthday;

            Console.WriteLine("┌─────────────────────────────────────────────┐");
            
            if (isToday)
                Console.ForegroundColor = ConsoleColor.Green;
            else if (daysUntil <= 3)
                Console.ForegroundColor = ConsoleColor.Yellow;
            else
                Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine($"│ {b.LastName} {b.FirstName}");
            Console.WriteLine($"│ Дата рождения: {b.BirthDate:dd.MM.yyyy}");
            Console.WriteLine($"│ Возраст: {b.Age} лет");
            
            if (isToday)
                Console.WriteLine($"│ 🎉 СЕГОДНЯ ДЕНЬ РОЖДЕНИЯ! 🎉");
            else
                Console.WriteLine($"│ До ДР: {daysUntil} дней");
            
            Console.WriteLine($"│ Телефон: {b.PhoneNumber ?? "не указан"}");
            Console.WriteLine($"│ Email: {b.Email ?? "не указан"}");
            
            if (!string.IsNullOrEmpty(b.Notes))
                Console.WriteLine($"│ Заметки: {b.Notes}");
            
            Console.ResetColor();
            Console.WriteLine("└─────────────────────────────────────────────┘");
            Console.WriteLine();
        }

        static void AddBirthday()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n=== ДОБАВЛЕНИЕ ЗАПИСИ ===");
            Console.ResetColor();

            var birthday = new Birthday();

            Console.Write("Имя: ");
            birthday.FirstName = Console.ReadLine();

            Console.Write("Фамилия: ");
            birthday.LastName = Console.ReadLine();

            Console.Write("Дата рождения (дд.мм.гггг): ");
            if (DateTime.TryParse(Console.ReadLine(), out DateTime birthDate))
            {
                birthday.BirthDate = birthDate;
            }
            else
            {
                Console.WriteLine("Неверный формат даты. Используйте дд.мм.гггг");
                Console.ReadKey();
                return;
            }

            Console.Write("Телефон: ");
            birthday.PhoneNumber = Console.ReadLine();

            Console.Write("Email: ");
            birthday.Email = Console.ReadLine();

            Console.Write("Заметки: ");
            birthday.Notes = Console.ReadLine();

            _service.AddBirthday(birthday);
            Console.WriteLine("✅ Запись успешно добавлена!");
            Console.ReadKey();
        }

        static void EditBirthday()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n=== РЕДАКТИРОВАНИЕ ЗАПИСИ ===");
            Console.ResetColor();

            ShowAllBirthdays();
            Console.Write("\nВведите ID записи для редактирования: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var existing = _service.GetBirthdayById(id);
                if (existing == null)
                {
                    Console.WriteLine("❌ Запись не найдена!");
                    Console.ReadKey();
                    return;
                }

                var updated = new Birthday();
                updated.Id = id;

                Console.WriteLine($"\nТекущее имя: {existing.FirstName}");
                Console.Write("Новое имя (Enter - оставить без изменений): ");
                var input = Console.ReadLine();
                updated.FirstName = string.IsNullOrEmpty(input) ? existing.FirstName : input;

                Console.WriteLine($"Текущая фамилия: {existing.LastName}");
                Console.Write("Новая фамилия (Enter - оставить без изменений): ");
                input = Console.ReadLine();
                updated.LastName = string.IsNullOrEmpty(input) ? existing.LastName : input;

                Console.WriteLine($"Текущая дата рождения: {existing.BirthDate:dd.MM.yyyy}");
                Console.Write("Новая дата рождения (дд.мм.гггг, Enter - оставить без изменений): ");
                input = Console.ReadLine();
                if (string.IsNullOrEmpty(input))
                    updated.BirthDate = existing.BirthDate;
                else if (DateTime.TryParse(input, out DateTime newDate))
                    updated.BirthDate = newDate;
                else
                {
                    Console.WriteLine("Неверный формат даты!");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine($"Текущий телефон: {existing.PhoneNumber ?? "не указан"}");
                Console.Write("Новый телефон (Enter - оставить без изменений): ");
                input = Console.ReadLine();
                updated.PhoneNumber = string.IsNullOrEmpty(input) ? existing.PhoneNumber : input;

                Console.WriteLine($"Текущий email: {existing.Email ?? "не указан"}");
                Console.Write("Новый email (Enter - оставить без изменений): ");
                input = Console.ReadLine();
                updated.Email = string.IsNullOrEmpty(input) ? existing.Email : input;

                Console.WriteLine($"Текущие заметки: {existing.Notes ?? "нет"}");
                Console.Write("Новые заметки (Enter - оставить без изменений): ");
                input = Console.ReadLine();
                updated.Notes = string.IsNullOrEmpty(input) ? existing.Notes : input;

                if (_service.UpdateBirthday(updated))
                {
                    Console.WriteLine("✅ Запись успешно обновлена!");
                }
                else
                {
                    Console.WriteLine("❌ Ошибка при обновлении записи!");
                }
                Console.ReadKey();
            }
        }

        static void DeleteBirthday()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n=== УДАЛЕНИЕ ЗАПИСИ ===");
            Console.ResetColor();

            ShowAllBirthdays();
            Console.Write("\nВведите ID записи для удаления: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Console.Write("Вы уверены? (y/n): ");
                if (Console.ReadLine()?.ToLower() == "y")
                {
                    if (_service.DeleteBirthday(id))
                    {
                        Console.WriteLine("✅ Запись успешно удалена!");
                    }
                    else
                    {
                        Console.WriteLine("❌ Запись не найдена!");
                    }
                }
                else
                {
                    Console.WriteLine("Удаление отменено.");
                }
                Console.ReadKey();
            }
        }

        static void SearchBirthdays()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n=== ПОИСК ПО ИМЕНИ ===");
            Console.ResetColor();

            Console.Write("Введите имя или фамилию для поиска: ");
            var searchTerm = Console.ReadLine();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                var results = _service.SearchBirthdays(searchTerm);
                if (results.Any())
                {
                    Console.WriteLine($"\nНайдено записей: {results.Count}");
                    foreach (var b in results)
                    {
                        PrintBirthdayCard(b);
                    }
                }
                else
                {
                    Console.WriteLine("Записи не найдены.");
                }
            }
            Console.ReadKey();
        }
    }
}