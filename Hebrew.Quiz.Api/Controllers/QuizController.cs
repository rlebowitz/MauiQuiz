using Hebrew.Quiz.Data;
using Hebrew.Quiz.Shared.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hebrew.Quiz.Api.Controllers
{
    public class QuizController : Controller
    {
        private QuizDbContext Db { get; set; }
        public QuizController(QuizDbContext context)
        {
            Db = context;
        }
        // GET: QuizController/MultipleChoice
        [HttpGet]
        public async Task<MultipleChoiceQuestionDto[]> MultipleChoice()
        {
            return await Db.MultipleChoiceQuestions
            .AsNoTracking()
            .Where(q => q.IsActive)
            .OrderBy(q => q.SortOrder)
            .Select(q => new MultipleChoiceQuestionDto(
        q.Id,
        q.ExerciseId,
        q.EnPrompt,
        q.HePrompt,
        q.Options.OrderBy(o => o.OptionIndex).Select(o => o.EnText).ToArray(),
        q.Options.OrderBy(o => o.OptionIndex).Select(o => o.HeText).ToArray(),
        q.CorrectIndex
    ))
    .ToArrayAsync();
        }

        // GET: QuizController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: QuizController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: QuizController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: QuizController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: QuizController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: QuizController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
