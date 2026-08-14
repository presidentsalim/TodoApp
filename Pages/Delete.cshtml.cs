using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Pages
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        public TodoItem? ItemToDelete { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            ItemToDelete = await _context.TodoItems.FindAsync(id);

            if (ItemToDelete == null)
            {
                TempData["ErrorMessage"] = "Task not found.";
                return RedirectToPage("/Index");
            }

            // ViewData: page context info
            ViewData["Title"]     = "Delete Task";
            ViewData["TaskTitle"] = ItemToDelete.Title;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);

            if (item != null)
            {
                string title = item.Title;
                _context.TodoItems.Remove(item);
                await _context.SaveChangesAsync();

                // TempData flash message after redirect
                TempData["SuccessMessage"] = $"🗑️ Task \"{title}\" has been deleted.";
            }
            else
            {
                TempData["ErrorMessage"] = "Task could not be found.";
            }

            return RedirectToPage("/Index");
        }
    }
}
