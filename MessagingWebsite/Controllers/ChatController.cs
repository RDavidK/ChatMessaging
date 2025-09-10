using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;
using System.Text;
using MessagingWebsite.Models;
namespace MessagingWebsite.Controllers
{
    public class ChatController : Controller
    {
        private readonly HttpClient _httpClient;

        public ChatController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetStringAsync("https://<your-function-app>.azurewebsites.net/api/View");
            var messages = JsonSerializer.Deserialize<List<Chat>>(response);
            return View(messages);
        }

        [HttpPost]
        public async Task<IActionResult> Send(string name, string message)
        {
            var url = $"https://<your-function-app>.azurewebsites.net/api/Input?name={name}&message={message}";
            await _httpClient.PostAsync(url, null);
            return RedirectToAction("Index");
        }
    }
}