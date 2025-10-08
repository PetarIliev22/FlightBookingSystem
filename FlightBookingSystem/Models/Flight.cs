using System;
using System.ComponentModel.DataAnnotations;

namespace FlightBookingSystem.Models
{
    public class Flight
    {
        public int Id { get; set; }

        
        public string? FlightNumber { get; set; }

        
        public string? FromLocation { get; set; }

        
        public string? ToLocation { get; set; }

        
        public DateTime DepartureDate { get; set; }

        
        public decimal Price { get; set; }

        
        public DateTime ArrivalDate { get; set; }
        public int MaxReservations { get; set; } = 10;  
        public int CurrentReservations { get; set; } = 0;
        public bool IsActive { get; set; }
    }
}

