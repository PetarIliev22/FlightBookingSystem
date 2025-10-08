using FlightBookingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlightBookingSystem.Controllers
{
    public class FlightsController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Въвеждаме ApplicationDbContext чрез dependency injection
        public FlightsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Flights
        public async Task<IActionResult> Index()
        {
            // Извличаме всички полети
            var flights = await _context.Flights.ToListAsync();

            // Изтриваме полетите, които са пълни
            var fullFlights = flights.Where(f => f.CurrentReservations >= f.MaxReservations).ToList();

            foreach (var flight in fullFlights)
            {
                // Деактивираме полетите, които са пълни
                flight.IsActive = false;
            }

            // Записваме промените в базата данни
            await _context.SaveChangesAsync();

            // След това връщаме обновения списък с полети
            return View(flights);
        }


        // GET: Flights/Create
        public IActionResult Create()
        {
            ViewBag.Flights = _context.Flights.ToList(); // Зареждаме полетите
            return View();
        }

        // POST: Flights/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Flight flight)
        {
            if (ModelState.IsValid)
            {
                _context.Flights.Add(flight);  // Добавяме нов полет
                _context.SaveChanges();  // Записваме промените в базата данни
                return RedirectToAction("Index");  // Пренасочваме към главната страница
            }

            // Ако има грешки в модела, върни отново формата с грешките
            return View(flight);  // Ако има грешки, показваме формата отново
        }

        // GET: Flights/Delete/5
        public IActionResult Delete(int id)
        {
            var flight = _context.Flights.Find(id);  // Търсим полета по id
            if (flight == null)
            {
                return NotFound();  // Ако не намерим полета, показваме грешка
            }

            return View(flight);  // Показваме потвърждаваща страница за изтриване
        }


        // POST: Flights/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var flight = _context.Flights.Find(id);
            if (flight == null)
            {
                return NotFound();  // Ако не можем да намерим полета, показваме грешка
            }

            _context.Flights.Remove(flight);  // Премахваме полета от базата
            _context.SaveChanges();  // Записваме промените
            return RedirectToAction(nameof(Index));  // Пренасочваме към главната страница
        }
    }
}
