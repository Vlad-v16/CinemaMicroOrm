using System;
using System.Linq;
using Microsoft.Data.SqlClient;

namespace CinemaMicroOrm
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n=== CINEMA DB (Dapper / MicroORM) ===");
                Console.WriteLine("1. [READ]   Показати всі фільми");
                Console.WriteLine("2. [CREATE] Додати фільм");
                Console.WriteLine("3. [UPDATE] Оновити фільм за ID");
                Console.WriteLine("4. [DELETE] Видалити фільм за ID");
                Console.WriteLine("5. [JOIN]   Розклад сеансів");
                Console.WriteLine("6. [FILTER] Пошук фільмів за жанром");
                Console.WriteLine("7. [AGGR]   Статистика продажів по фільмах");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть дію: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1": ShowAllMovies(); break;
                        case "2": AddMovie(); break;
                        case "3": EditMovie(); break;
                        case "4": RemoveMovie(); break;
                        case "5": ShowSessions(); break;
                        case "6": FilterByGenre(); break;
                        case "7": ShowSalesStats(); break;
                        case "0": return;
                        default: Console.WriteLine("Невірний вибір."); break;
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"Помилка SQL: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }
            }
        }

        static void ShowAllMovies()
        {
            var movies = CinemaRepository.GetAllMovies();
            Console.WriteLine("--- Список фільмів ---");
            foreach (var m in movies)
            {
                Console.WriteLine(
                    $"ID: {m.ID} | {m.Title} | Жанр: {m.Genre} | " +
                    $"Тривалість: {m.Duration_Min} хв | Рейтинг: {m.Age_Rating}");
            }
        }

        static void AddMovie()
        {
            var movie = new Movie();

            Console.Write("Введіть ID (унікальне число): ");
            movie.ID = int.Parse(Console.ReadLine()!);

            Console.Write("Назва фільму: ");
            movie.Title = Console.ReadLine()!;

            Console.Write("Жанр: ");
            movie.Genre = Console.ReadLine()!;

            Console.Write("Тривалість (хв, > 0): ");
            movie.Duration_Min = int.Parse(Console.ReadLine()!);

            Console.Write("Віковий рейтинг (0+, 12+, 16+, 18+): ");
            movie.Age_Rating = Console.ReadLine()!;

            int rows = CinemaRepository.CreateMovie(movie);
            Console.WriteLine($"Успішно додано записів: {rows}");
        }

        static void EditMovie()
        {
            var movie = new Movie();

            Console.Write("Введіть ID фільму для оновлення: ");
            movie.ID = int.Parse(Console.ReadLine()!);

            Console.Write("Нова назва фільму: ");
            movie.Title = Console.ReadLine()!;

            Console.Write("Новий жанр: ");
            movie.Genre = Console.ReadLine()!;

            Console.Write("Нова тривалість (хв): ");
            movie.Duration_Min = int.Parse(Console.ReadLine()!);

            Console.Write("Новий віковий рейтинг (0+, 12+, 16+, 18+): ");
            movie.Age_Rating = Console.ReadLine()!;

            int rows = CinemaRepository.UpdateMovie(movie);
            Console.WriteLine(rows > 0 ? "Фільм оновлено." : "Фільм з таким ID не знайдено.");
        }

        static void RemoveMovie()
        {
            Console.Write("Введіть ID фільму для видалення: ");
            int id = int.Parse(Console.ReadLine()!);

            int rows = CinemaRepository.DeleteMovie(id);
            Console.WriteLine(rows > 0 ? "Фільм видалено." : "Фільм з таким ID не знайдено.");
        }

        static void ShowSessions()
        {
            var sessions = CinemaRepository.GetSessionsWithJoin();
            Console.WriteLine("--- Розклад сеансів (JOIN) ---");
            foreach (var s in sessions)
            {
                Console.WriteLine(
                    $"Сеанс #{s.ID} | Фільм: {s.Title} | " +
                    $"Зал: {s.Hall_Name} ({s.Hall_Type}) | " +
                    $"Дата: {s.Session_Date:yyyy-MM-dd HH:mm} | Ціна: {s.Price} грн");
            }
        }

        static void FilterByGenre()
        {
            Console.Write("Введіть жанр (наприклад, Sci-Fi або Action): ");
            string genre = Console.ReadLine()!;

            var movies = CinemaRepository.GetMoviesByGenre(genre).ToList();
            Console.WriteLine($"--- Фільми жанру '{genre}' ---");

            if (!movies.Any())
            {
                Console.WriteLine("Фільмів такого жанру не знайдено.");
                return;
            }

            foreach (var m in movies)
            {
                Console.WriteLine($"ID: {m.ID} | {m.Title} | {m.Duration_Min} хв | {m.Age_Rating}");
            }
        }

        static void ShowSalesStats()
        {
            var stats = CinemaRepository.GetSalesStatistics();
            Console.WriteLine("--- Статистика продажів по фільмах ---");
            foreach (var st in stats)
            {
                Console.WriteLine(
                    $"Фільм: {st.Title} | Продано квитків: {st.TicketsSold} | " +
                    $"Виручка: {st.TotalRevenue:F2} грн | Середня ціна: {st.AvgTicketPrice:F2} грн");
            }
        }
    }
}