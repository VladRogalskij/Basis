namespace Basis.Models
{
    public class UserResult
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int QuestionId { get; set; }
        public  Question Question { get; set; } = null!;

        public bool IsCorrect { get; set; }

        public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;
    }
}
