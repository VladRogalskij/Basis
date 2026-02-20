namespace Basis.Models
{
    public class Question
    {
        public int Id { get; set; }

        public required string Text { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public ICollection<Answer> Answers { get; set; } = new List<Answer>();
    }
}
