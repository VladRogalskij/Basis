using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Basis.Data;

namespace Basis.Controllers
{
    public class QuizController : Controller
    {
        private readonly ApplicationDbContext _context;

        public QuizController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Categories()
        {
            var categories = await _context.Categories.ToListAsync();
            return View(categories);
        }

        public async Task<IActionResult> Start(int categoryId)
        {
            var question = await _context.Questions
                .Where(q => q.CategoryId == categoryId)
                .Include(q => q.Answers)
                .OrderBy(q => EF.Functions.Random()) // For random order of questions
                .FirstOrDefaultAsync();

            return View(question);
        }

        [HttpPost]
        public async Task<IActionResult> CheckAnswer(int questionId, int answerId)
        {
            var answer = await _context.Answers
                .FirstOrDefaultAsync(a => a.Id == answerId);

            bool isCorrect = answer != null && answer.IsCorrect;

            // Временно используем пользователя с Id = 1
            var user = await _context.Users
                .Include(u => u.Stats)
                .FirstOrDefaultAsync(u => u.Id == 1);

            if (user != null)
            {
                if (isCorrect)
                {
                    user.Stats.Coins += 10;
                    user.Stats.TotalCorrectAnswers++;
                    user.Stats.Level = 1 + (user.Stats.TotalCorrectAnswers / 5);

                }
                else
                {
                    user.Stats.CurrentHearts--;
                    user.Stats.TotalWrongAnswers++;
                }

                _context.UserResults.Add(new Models.UserResult
                {
                    UserId = user.Id,
                    QuestionId = questionId,
                    IsCorrect = isCorrect
                });

                await _context.SaveChangesAsync();
            }

            ViewBag.Result = isCorrect ? "Правильно!" : "Неправильно!";
            return View("Result");
        }

    }
}
