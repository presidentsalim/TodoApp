using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<TodoItem> TodoItems { get; set; } = new List<TodoItem>();
        public string CurrentFilter { get; set; } = "all";

        public async Task OnGetAsync(string filter = "all")
        {
            CurrentFilter = filter?.ToLower() ?? "all";

            // Load all items for stats
            var all = await _context.TodoItems.OrderByDescending(t => t.CreatedAt).ToListAsync();

            int total     = all.Count;
            int completed = all.Count(t => t.IsCompleted);
            int pending   = total - completed;
            int progress  = total > 0 ? (int)Math.Round((double)completed / total * 100) : 0;

            // ViewData for stats (demonstrates ViewData usage)
            ViewData["TotalCount"]     = total;
            ViewData["CompletedCount"] = completed;
            ViewData["PendingCount"]   = pending;
            ViewData["ProgressPercent"] = progress;
            ViewData["Title"]          = "My Tasks";

            // Apply filter
            TodoItems = CurrentFilter switch
            {
                "active"    => all.Where(t => !t.IsCompleted).ToList(),
                "completed" => all.Where(t => t.IsCompleted).ToList(),
                _           => all
            };
        }

        // POST: Mark task as complete
        public async Task<IActionResult> OnPostCompleteAsync(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item != null)
            {
                item.IsCompleted  = true;
                item.CompletedAt  = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                // TempData used for cross-redirect flash message
                TempData["SuccessMessage"] = $"✅ \"{item.Title}\" marked as complete!";
            }
            return RedirectToPage(new { filter = Request.Form["filter"].ToString() });
        }

        // POST: Undo completion
        public async Task<IActionResult> OnPostUndoAsync(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item != null)
            {
                item.IsCompleted = false;
                item.CompletedAt = null;
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"↩️ \"{item.Title}\" moved back to active.";
            }
            return RedirectToPage(new { filter = Request.Form["filter"].ToString() });
        }
    }
}
