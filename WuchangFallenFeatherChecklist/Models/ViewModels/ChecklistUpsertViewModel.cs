using System.ComponentModel.DataAnnotations;

namespace WuchangFallenFeatherChecklist.Models.ViewModels
{
    public class ChecklistUpsertViewModel
    {
        public int Id { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public int ChapterId { get; set; }
        [Required]
        public int CategoryId { get; set; }
    }
}
