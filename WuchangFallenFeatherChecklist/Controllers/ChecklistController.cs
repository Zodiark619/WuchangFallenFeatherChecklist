using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WuchangFallenFeatherChecklist.Data;

namespace WuchangFallenFeatherChecklist.Controllers
{
    public class ChecklistController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public ChecklistController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public IActionResult Index()
        {
            ViewBag.Chapters = new SelectList(dbContext.Chapters, "Id", "Name");
            ViewBag.Categories = new SelectList(dbContext.Categories, "Id", "Name");
            return View();
        }
    }
}
