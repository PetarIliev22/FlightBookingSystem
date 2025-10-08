using System;
using System.ComponentModel.DataAnnotations;

namespace FlightBookingSystem.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        // Задължително поле с валидация за името на пасажера
        [Required(ErrorMessage = "Passenger name is required.")]
        public string? PassengerName { get; set; }

        // Задължително поле за избора на полет
        [Required(ErrorMessage = "Flight is required.")]
        public int FlightId { get; set; }

        // Навигационен обект (полет)
        public virtual Flight? Flight { get; set; }

        // Задължително поле за дата на резервацията
        [Required(ErrorMessage = "Reservation date is required.")]
        public DateTime ReservationDate { get; set; }

        // Задължително поле за имейл с валидация
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string? Email { get; set; }

        // Задължително поле за телефон с валидация
        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        public string? PhoneNumber { get; set; }
        public string? TicketCode { get; set; }
    }
}
