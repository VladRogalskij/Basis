namespace Basis.Models
{
    public class UserStats
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int Level { get; set; } = 1;
        public int Coins { get; set; } = 0;

        public int CurrentHearts { get; set; } = 5;
        public int MaxHearts { get; set; } = 5;

        public int TotalCorrectAnswers { get; set; } = 0;
        public int TotalWrongAnswers { get; set; } = 0;
    }
}