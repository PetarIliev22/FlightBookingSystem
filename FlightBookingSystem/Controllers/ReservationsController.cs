using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FlightBookingSystem.Models;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.IO;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace FlightBookingSystem.Controllers
{
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICompositeViewEngine _viewEngine;

        public ReservationsController(ApplicationDbContext context, ICompositeViewEngine viewEngine)
        {
            _context = context;
            _viewEngine = viewEngine;
        }

        // GET: Reservations
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Reservations.Include(r => r.Flight);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Reservations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations
                .Include(r => r.Flight)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        // Генериране на PDF за дадена резервация
        public IActionResult GenerateTicket(int id)
        {
            var reservation = _context.Reservations
                .Include(r => r.Flight)
                .FirstOrDefault(r => r.Id == id);

            if (reservation == null)
            {
                return NotFound();
            }

            // Генерираме изгледа "Ticket"
            return View("~/Views/Reservations/Ticket.cshtml", reservation);

        }


        // Помощен метод за генериране на PDF от HTML
        private byte[] GeneratePdfFromHtml(string htmlContent)
        {
            var converter = new BasicConverter(new PdfTools());
            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = { PaperSize = PaperKind.A4 },
                Objects = { new ObjectSettings { HtmlContent = htmlContent, WebSettings = { DefaultEncoding = "utf-8" } } }
            };

            return converter.Convert(doc);
        }

        // Помощен метод за рендериране на View в низ (string)
        private async Task<string> RenderViewToStringAsync(string viewName, object model)
        {
            var controllerContext = new ControllerContext()
            {
                HttpContext = this.HttpContext,
                RouteData = this.RouteData,
                ActionDescriptor = this.ControllerContext.ActionDescriptor
            };

            using (var sw = new StringWriter())
            {
                var viewEngineResult = _viewEngine.GetView("", viewName, false);

                if (!viewEngineResult.Success)
                {
                    throw new ArgumentNullException($"The view '{viewName}' was not found.");
                }

                var view = viewEngineResult.View;

                var viewDataDictionary = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                {
                    Model = model
                };

                var htmlHelperOptions = new HtmlHelperOptions(); // Създаваш HtmlHelperOptions

                var viewContext = new ViewContext(
                    controllerContext,
                    view,
                    viewDataDictionary,
                    TempData,
                    sw,
                    htmlHelperOptions // Добавяш HtmlHelperOptions
                );

                await view.RenderAsync(viewContext);
                return sw.GetStringBuilder().ToString();
            }
        }


        // GET: Reservations/Create
        public IActionResult Create()
        {
            var flights = _context.Flights.Select(f => new
            {
                FlightId = f.Id,
                FlightNumber = f.FlightNumber,
                FlightRoute = f.FlightNumber + " " + f.FromLocation + " - " + f.ToLocation
            }).ToList();

            // Подготовка на FlightId за падащото меню в изгледа
            ViewBag.FlightId = new SelectList(flights, "FlightId", "FlightRoute");

            return View();
        }

        // POST: Reservations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PassengerName, FlightId, Email, PhoneNumber")] Reservation reservation)
        {
            if (ModelState.IsValid)
            {
                var flight = await _context.Flights.FirstOrDefaultAsync(f => f.Id == reservation.FlightId);

                // Проверяваме дали полетът съществува и дали има свободни места
                if (flight == null)
                {
                    return NotFound();
                }

                if (flight.CurrentReservations >= flight.MaxReservations)
                {
                    // Ако няма свободни места, не разрешаваме създаването на нова резервация
                    TempData["ErrorMessage"] = "This flight is fully booked.";
                    return RedirectToAction(nameof(Index)); // Пренасочваме към списъка с резервации
                }

                // Ако има свободни места, създаваме новата резервация
                _context.Add(reservation);
                flight.CurrentReservations++;  // Увеличаваме броя на резервациите за полета
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            // Ако има грешки при попълването на формата, връщаме потребителя към същата страница
            var flights = _context.Flights.Select(f => new
            {
                FlightId = f.Id,
                FlightNumber = f.FlightNumber,
                FlightRoute = f.FlightNumber + " " + f.FromLocation + " - " + f.ToLocation
            }).ToList();
            ViewBag.FlightId = new SelectList(flights, "FlightId", "FlightRoute");

            return View(reservation);
        }



        // GET: Reservations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null)
            {
                return NotFound();
            }
            ViewData["FlightId"] = new SelectList(_context.Flights, "Id", "Id", reservation.FlightId);
            return View(reservation);
        }

        // POST: Reservations/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PassengerName,FlightId,ReservationDate,Email,PhoneNumber")] Reservation reservation)
        {
            if (id != reservation.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reservation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservationExists(reservation.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["FlightId"] = new SelectList(_context.Flights, "Id", "Id", reservation.FlightId);
            return View(reservation);
        }

        // GET: Reservations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservations
                .Include(r => r.Flight)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        // POST: Reservations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReservationExists(int id)
        {
            return _context.Reservations.Any(e => e.Id == id);
        }
    }
}
