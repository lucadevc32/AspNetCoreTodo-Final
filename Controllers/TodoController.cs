using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AspNetCoreTodo.Services;
using AspNetCoreTodo.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace AspNetCoreTodo.Controllers
{
    [Authorize]
    public class TodoController : Controller
    {
        private readonly ITodoItemService _todoItemService;
        private readonly UserManager<ApplicationUser> _userManager;

        public TodoController(UserManager<ApplicationUser> userManager, ITodoItemService todoItemService)
        {
           _todoItemService = todoItemService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            var items = await _todoItemService.GetIncompleteItemsAsync(currentUser);
            var model = new TodoViewModel { Items = items };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddItem(TodoItem newItem)
        {
            if (!ModelState.IsValid) return RedirectToAction("Index");

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            await _todoItemService.AddItemAsync(newItem, currentUser);
            return RedirectToAction("Index");
        }

        [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> CompleteItem(Guid id) // El nombre aquí debe ser "CompleteItem"
{
    if (id == Guid.Empty) return RedirectToAction("Index");

    var currentUser = await _userManager.GetUserAsync(User);
    if (currentUser == null) return Challenge();

    var successful = await _todoItemService.MarkDoneAsync(id, currentUser);
    if (!successful) return BadRequest("Could not mark item as done.");

    return RedirectToAction("Index");
}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteItem(Guid id)
        {
            if (id == Guid.Empty) return RedirectToAction("Index");

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            await _todoItemService.DeleteItemAsync(id, currentUser);
            return RedirectToAction("Index");
        }
    }
}