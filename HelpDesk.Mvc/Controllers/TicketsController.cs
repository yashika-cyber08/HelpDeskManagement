using HelpDesk.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace HelpDesk.Mvc.Controllers
{
    public class TicketsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public TicketsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // GET: Tickets
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("HelpDeskApi");
            var response = await client.GetAsync("tickets");

            if (!response.IsSuccessStatusCode)
                return View(new List<TicketViewModel>());

            var json = await response.Content.ReadAsStringAsync();
            var tickets = JsonSerializer.Deserialize<List<TicketViewModel>>(json, _jsonOptions);
            return View(tickets ?? new List<TicketViewModel>());
        }

        // GET: Tickets/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var client = _httpClientFactory.CreateClient("HelpDeskApi");
            var response = await client.GetAsync($"tickets/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var ticket = JsonSerializer.Deserialize<TicketViewModel>(json, _jsonOptions);
            return View(ticket);
        }

        // GET: Tickets/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Tickets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TicketViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("HelpDeskApi");
            var content = new StringContent(
                JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");

            var response = await client.PostAsync("tickets", content);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Failed to create ticket.");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Tickets/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("HelpDeskApi");
            var response = await client.GetAsync($"tickets/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var ticket = JsonSerializer.Deserialize<TicketViewModel>(json, _jsonOptions);
            return View(ticket);
        }

        // POST: Tickets/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TicketViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("HelpDeskApi");
            var content = new StringContent(
                JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");

            var response = await client.PutAsync($"tickets/{id}", content);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Failed to update ticket.");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Tickets/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient("HelpDeskApi");
            var response = await client.GetAsync($"tickets/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var ticket = JsonSerializer.Deserialize<TicketViewModel>(json, _jsonOptions);
            return View(ticket);
        }

        // POST: Tickets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = _httpClientFactory.CreateClient("HelpDeskApi");
            await client.DeleteAsync($"tickets/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}