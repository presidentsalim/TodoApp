using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Pages
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public TodoItem EditItem { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);

            if (item == null)
            {
                TempData["ErrorMessage"] = "Task not found.";
                return RedirectToPage("/Index");
            }

            EditItem = item;

            // ViewData for page context
            ViewData["Title"]     = "Edit Task";
            ViewData["EditingId"] = id;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Edit Task";
                return Page();
            }

            var existing = await _context.TodoItems.FindAsync(EditItem.Id);
            if (existing == null)
            {
                TempData["ErrorMessage"] = "Task not found.";
                return RedirectToPage("/Index");
            }

            // Update fields
            existing.Title       = EditItem.Title;
            existing.Description = EditItem.Description;
            existing.Priority    = EditItem.Priority;

            // Handle completion toggle
            if (EditItem.IsCompleted && !existing.IsCompleted)
            {
                existing.IsCompleted = true;
                existing.CompletedAt = DateTime.UtcNow;
            }
            else if (!EditItem.IsCompleted && existing.IsCompleted)
            {
                existing.IsCompleted = false;
                existing.CompletedAt = null;
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"✏️ Task \"{existing.Title}\" updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["ErrorMessage"] = "Could not save changes. Please try again.";
            }

            return RedirectToPage("/Index");
        }
    }
}
