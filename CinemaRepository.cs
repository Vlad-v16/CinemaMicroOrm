using System.Collections.Generic;
using Dapper;

namespace CinemaMicroOrm
{
    public static class CinemaRepository
    {
        // 2.1 [READ] Отримати всі фільми
        public static IEnumerable<Movie> GetAllMovies()
        {
            using var conn = Connection.GetConnection();
            const string sql = "SELECT ID, Title, Genre, Duration_Min, Age_Rating FROM Movies ORDER BY ID";
            return conn.Query<Movie>(sql);
        }

        // 2.1 [CREATE] Додати фільм
        public static int CreateMovie(Movie movie)
        {
            using var conn = Connection.GetConnection();
            const string sql = @"
                INSERT INTO Movies (ID, Title, Genre, Duration_Min, Age_Rating)
                VALUES (@ID, @Title, @Genre, @Duration_Min, @Age_Rating)";
            return conn.Execute(sql, movie);
        }

        // 2.1 [UPDATE] Оновити фільм за ID
        public static int UpdateMovie(Movie movie)
        {
            using var conn = Connection.GetConnection();
            const string sql = @"
                UPDATE Movies
                SET Title = @Title,
                    Genre = @Genre,
                    Duration_Min = @Duration_Min,
                    Age_Rating = @Age_Rating
                WHERE ID = @ID";
            return conn.Execute(sql, movie);
        }

        // 2.1 [DELETE] Видалити фільм за ID
        public static int DeleteMovie(int id)
        {
            using var conn = Connection.GetConnection();
            const string sql = "DELETE FROM Movies WHERE ID = @Id";
            return conn.Execute(sql, new { Id = id });
        }

        // 2.2.1 [JOIN] Розклад сеансів (об'єднання 3 таблиць)
        public static IEnumerable<SessionScheduleDto> GetSessionsWithJoin()
        {
            using var conn = Connection.GetConnection();
            const string sql = @"
                SELECT s.ID, m.Title, h.Hall_Name, h.Hall_Type, s.Session_Date, s.Price
                FROM Sessions s
                INNER JOIN Movies m ON s.Movie_ID = m.ID
                INNER JOIN Cinemas_Hall h ON s.Hall_ID = h.ID
                ORDER BY s.Session_Date";
            return conn.Query<SessionScheduleDto>(sql);
        }

        // 2.2.2 [FILTER] Пошук фільмів за жанром (параметризований запит)
        public static IEnumerable<Movie> GetMoviesByGenre(string genre)
        {
            using var conn = Connection.GetConnection();
            const string sql = @"
                SELECT ID, Title, Genre, Duration_Min, Age_Rating
                FROM Movies
                WHERE Genre = @Genre
                ORDER BY Title";
            return conn.Query<Movie>(sql, new { Genre = genre });
        }

        // 2.2.3 [AGGR] Статистика продажів (COUNT, SUM, AVG)
        public static IEnumerable<SalesStatisticsDto> GetSalesStatistics()
        {
            using var conn = Connection.GetConnection();
            const string sql = @"
                SELECT
                    m.Title,
                    COUNT(t.ID) AS TicketsSold,
                    ISNULL(SUM(s.Price), 0) AS TotalRevenue,
                    ISNULL(AVG(s.Price), 0) AS AvgTicketPrice
                FROM Movies m
                LEFT JOIN Sessions s ON m.ID = s.Movie_ID
                LEFT JOIN Tickets t ON s.ID = t.Session_ID
                GROUP BY m.Title";
            return conn.Query<SalesStatisticsDto>(sql);
        }
    }
}