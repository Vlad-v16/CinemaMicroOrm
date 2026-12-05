using System;

namespace CinemaMicroOrm
{
    public class Movie
    {
        public int ID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int Duration_Min { get; set; }
        public string Age_Rating { get; set; } = string.Empty;
    }

    public class SessionScheduleDto
    {
        public int ID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Hall_Name { get; set; } = string.Empty;
        public string Hall_Type { get; set; } = string.Empty;
        public DateTime Session_Date { get; set; }
        public decimal Price { get; set; }
    }

    public class SalesStatisticsDto
    {
        public string Title { get; set; } = string.Empty;
        public int TicketsSold { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AvgTicketPrice { get; set; }
    }
}