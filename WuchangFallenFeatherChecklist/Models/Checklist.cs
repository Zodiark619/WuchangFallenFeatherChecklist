namespace WuchangFallenFeatherChecklist.Models
{
    public class Checklist
    {
        public int Id { get; set; }
        public string Description { get; set; }


        public int ChapterId { get; set; }
        public Chapter Chapter { get;set; }
        public int CategoryId { get; set; }
        public Category Category { get;set; }


    }
}
