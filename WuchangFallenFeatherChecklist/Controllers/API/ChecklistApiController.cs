using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using WuchangFallenFeatherChecklist.Data;
using WuchangFallenFeatherChecklist.Models;
using WuchangFallenFeatherChecklist.Models.ViewModels;

namespace WuchangFallenFeatherChecklist.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChecklistApiController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public ChecklistApiController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet("filter")]
        public IActionResult Filter(string filter, string value)
        {
            if (string.IsNullOrEmpty(filter) || string.IsNullOrEmpty(value))
                return Ok(new List<object>()); // nothing to filter

            IQueryable<Checklist> query = dbContext.Checklists
                .Include(c => c.Chapter)
                .Include(c => c.Category);

            // Generic filter using nameof property
            switch (filter.ToLower())
            {
                case "chapter":
                    query = query.Where(c => c.Chapter.Name.ToLower().Contains(value.ToLower()));
                    break;
                case "category":
                    query = query.Where(c => c.Category.Name.ToLower().Contains(value.ToLower()));
                    break;
                default:
                    break; // ignore unknown filter
            }

            var filtered = query.Select(c => new
            {
                c.Id,
                c.Description,
                Chapter = c.Chapter.Name,
                Category = c.Category.Name,
                c.ChapterId,
                c.CategoryId
            }).ToList();

            return Ok(filtered);
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var checklists = dbContext.Checklists
                .Include(c => c.Chapter)
                .Include(c => c.Category)
                .Select(c => new
                {
                    c.Id,
                    c.Description,
                    ChapterId = c.ChapterId,
                    Chapter = c.Chapter.Name,
                    CategoryId = c.CategoryId,
                    Category = c.Category.Name
                })
                .ToList(); // ✅ materialize the query

            return Ok(checklists); // returns JSON
        }
        // POST: api/checklistapi
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]

        public IActionResult Create([FromBody] ChecklistUpsertViewModel checklistViewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var checklist = new Checklist
            {
                Description = checklistViewModel.Description,
                ChapterId = checklistViewModel.ChapterId,
                CategoryId = checklistViewModel.CategoryId
            };
            dbContext.Checklists.Add(checklist);
            dbContext.SaveChanges();
            return Ok();
        }

        // PUT: api/checklistapi/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "SuperAdmin")]

        public IActionResult Update(int id, [FromBody] ChecklistUpsertViewModel checklistViewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var checklist = dbContext.Checklists.Find(id);
            if (checklist == null)
                return NotFound();

            checklist.Description = checklistViewModel.Description;
            checklist.ChapterId = checklistViewModel.ChapterId;
            checklist.CategoryId = checklistViewModel.CategoryId;

            dbContext.SaveChanges();
            return Ok();
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "SuperAdmin")]

        public IActionResult Delete(int id)
        {
            var checklist = dbContext.Checklists.Find(id);
            if (checklist == null)
                return NotFound();

            dbContext.Checklists.Remove(checklist);
            dbContext.SaveChanges();
            return Ok();
        }
    }
}
