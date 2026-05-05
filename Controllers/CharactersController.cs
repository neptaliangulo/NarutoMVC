using NarutoMVC.Models;
using NarutoMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace NarutoMVC.Controllers
{
    public class CharactersController : Controller
    {
        private readonly NarutoService _service;

        public CharactersController(NarutoService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var response = await _service.GetCharactersAsync(page, 20);
            ViewBag.CurrentPage = response.CurrentPage;
            ViewBag.TotalPages = response.TotalPages;
            return View(response.Items);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var character = await _service.GetCharacterByIdAsync(id);
            if (character == null) return NotFound();
            return View(character);
        }
    }
}