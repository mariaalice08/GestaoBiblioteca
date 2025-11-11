using GestaoBiblioteca.Data;
using GestaoBiblioteca.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestaoBiblioteca.Controllers
{
    public class AlunoController : Controller
    {
        private readonly AppDbContext _context;
        public AlunoController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {

            var Aluno = _context.Aluno.ToList();
            return View(Aluno);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Aluno aluno)
        {
            if (ModelState.IsValid)
            {
                _context.Aluno.Add(aluno);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            {
                return View(aluno);
            }
        }

        public IActionResult Edit(int id)
        {
            var Aluno = _context.Alunos.Find(id);
            return View(Aluno);
        }
        [HttpPost]
        public IActionResult Edit(Aluno aluno)
        {
            if (ModelState.IsValid)

                _context.Aluno.Update(aluno);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var aluno = _context.Alunos.Find(id);
            _context.Alunos.Remove(aluno);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}

using GestaoBiblioteca.Data;
using GestaoBiblioteca.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestaoBiblioteca.Controllers
{
    public class AlunoController : Controller
    {
        private readonly AppDbContext _context;
        public AlunoController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {

            var Aluno = _context.Aluno.ToList();
            return View(Aluno);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Aluno aluno)
        {
            if (ModelState.IsValid)
            {
                _context.Aluno.Add(aluno);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            {
                return View(aluno);
            }
        }

        public IActionResult Edit(int id)
        {
            var Aluno = _context.Alunos.Find(id);
            return View(Aluno);
        }
        [HttpPost]
        public IActionResult Edit(Aluno aluno)
        {
            if (ModelState.IsValid)

                _context.Aluno.Update(aluno);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var aluno = _context.Alunos.Find(id);
            _context.Alunos.Remove(aluno);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}



