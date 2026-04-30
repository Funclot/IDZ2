using Microsoft.AspNetCore.Mvc;
using IDZ2.Models;
using IDZ2.Repositories;

namespace IDZ2.Controllers
{
    public class EventsController : Controller
    {
        private readonly IEventRepository _repository;

        public EventsController(IEventRepository repository)
        {
            _repository = repository;
        }

        // GET: /Events
        public IActionResult Index()
        {
            var events = _repository.GetAll();
            return View(events);
        }

        // GET: /Events/Details/5
        public IActionResult Details(int id)
        {
            var eventItem = _repository.GetById(id);
            if (eventItem == null)
                return NotFound();
            return View(eventItem);
        }

        // GET: /Events/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Events/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Event eventItem)
        {
            if (ModelState.IsValid)
            {
                _repository.Add(eventItem);
                TempData["SuccessMessage"] = "Мероприятие успешно добавлено!";
                return RedirectToAction(nameof(Index));
            }
            return View(eventItem);
        }

        // GET: /Events/Edit/5
        public IActionResult Edit(int id)
        {
            var eventItem = _repository.GetById(id);
            if (eventItem == null)
                return NotFound();
            return View(eventItem);
        }

        // POST: /Events/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Event eventItem)
        {
            if (id != eventItem.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                _repository.Update(eventItem);
                TempData["SuccessMessage"] = "Мероприятие успешно обновлено!";
                return RedirectToAction(nameof(Index));
            }
            return View(eventItem);
        }

        // GET: /Events/Delete/5
        public IActionResult Delete(int id)
        {
            var eventItem = _repository.GetById(id);
            if (eventItem == null)
                return NotFound();
            return View(eventItem);
        }

        // POST: /Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _repository.Delete(id);
            TempData["SuccessMessage"] = "Мероприятие удалено!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Events/Category/Конференция
        public IActionResult Category(string category)
        {
            var events = _repository.GetByCategory(category);
            ViewBag.Category = category;
            return View("Index", events);
        }

        // GET: /Events/Upcoming
        public IActionResult Upcoming()
        {
            var events = _repository.GetUpcomingEvents();
            return View("Index", events);
        }

        // GET: /Events/Free
        public IActionResult Free()
        {
            var events = _repository.GetFreeEvents();
            return View("Index", events);
        }
    }
}