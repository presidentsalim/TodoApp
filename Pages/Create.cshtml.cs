using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Pages
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public TodoItem NewItem { get; set; } = new TodoItem();

        public IActionResult OnGet()
        {
            // ViewData for page heading
            ViewData["Title"] = "Add New Task";

            // Default priority
            NewItem.Priority = "Medium";
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Add New Task";
                return Page();
            }

            NewItem.CreatedAt   = DateTime.UtcNow;
            NewItem.IsCompleted = false;

            _context.TodoItems.Add(NewItem);
            await _context.SaveChangesAsync();

            // TempData message shown as toast on Index
            TempData["SuccessMessage"] = $"🎉 Task \"{NewItem.Title}\" was added successfully!";

            return RedirectToPage("/Index");
        }
    }
}
