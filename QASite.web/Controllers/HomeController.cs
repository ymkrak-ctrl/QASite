using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QASite.Data;
using QASite.web.Models;
using System.Diagnostics;
using System.Security.Claims;

namespace QASite.web.Controllers
{
    public class HomeController : Controller
    {
        private readonly string _connectionString;

        public HomeController(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("ConStr");
        }

        [HttpGet]
        public IActionResult Index()
        {
            var repo = new QuestionsRepository(_connectionString);
            var questions = repo.GetAll();
            return View(questions);
        }

      
        [Authorize]
        [HttpGet]
        public IActionResult Ask()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        public IActionResult Ask(Question question, List<string> tags)
        {
            var qrepo = new QuestionsRepository(_connectionString);
            var urepo = new UserRepository(_connectionString);
            var person = urepo.GetByEmail(User.Identity.Name);
            question.DatePosted = DateTime.Now;
            question.PersonId = person.Id;
            qrepo.AddQuestion(question, tags);
            return Redirect("/Home/Index");
        }

        
        [HttpGet]
        public IActionResult ViewQuestion(int id)
        {
            var repo = new QuestionsRepository(_connectionString);
            var question = repo.GetQuestionWithAnswerById(id);

            if (question == null) return NotFound();

            return View(question);
        }

        
        [Authorize]
        [HttpPost]
        public IActionResult AddAnswer(Answer answer)
        {
            var qrepo = new QuestionsRepository(_connectionString);
            var urepo = new UserRepository(_connectionString);
            var person = urepo.GetByEmail(User.Identity.Name);
            answer.PersonId = person.Id;
            answer.Date = DateTime.Now;
            qrepo.AddAnswer(answer);
            return Redirect($"/Home/ViewQuestion/{answer.QuestionId}");
        }

    }
}
