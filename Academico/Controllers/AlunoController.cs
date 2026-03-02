using Academico.Models;
using Microsoft.AspNetCore.Mvc;

namespace Academico.Controllers
{
    public class AlunoController : Controller
    {
        public static List<Aluno> alunos = new List<Aluno>();
        
        public IActionResult Create()
        {
            return View();
        }
        public IActionResult Index()
        {
            return View(alunos);
        }
    }
}
