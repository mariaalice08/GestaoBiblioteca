using GestaoBiblioteca.Data;
using GestaoBiblioteca.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace GestaoBiblioteca.Controllers
{
    public class EmprestimosController : Controller
    {
        private readonly AppDbContext _context;

        public EmprestimosController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var emprestimos = _context.Emprestimos.ToList();
            return View(emprestimos);
        }

        public IActionResult Create()
        {
            ViewBag.Alunos = new SelectList(_context.Alunos, "Id", "Nome");
            ViewBag.Livros = new SelectList(_context.Livros, "Id", "Titulo");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Emprestimo emprestimo)
        {
            if (ModelState.IsValid)
            {
                var livro = _context.Livros.Find(emprestimo.LivroId);
                if (livro == null || livro.Estoque <= 0)
                {
                    ModelState.AddModelError("", "Livro sem estoque disponível.");
                    ViewBag.Alunos = new SelectList(_context.Alunos, "Id", "Nome");
                    ViewBag.Livros = new SelectList(_context.Livros, "Id", "Titulo");
                    return View(emprestimo);
                }

                livro.Estoque -= 1;
                emprestimo.DataEmprestimo = DateTime.Now;

                _context.Emprestimos.Add(emprestimo);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(emprestimo);
        }

        public IActionResult Edit(int id)
        {
            var emprestimo = _context.Emprestimos.Find(id);
            if (emprestimo == null) return NotFound();

            ViewBag.Alunos = new SelectList(_context.Alunos, "Id", "Nome", emprestimo.AlunoId);
            ViewBag.Livros = new SelectList(_context.Livros, "Id", "Titulo", emprestimo.LivroId);
            return View(emprestimo);
        }

        [HttpPost]
        public IActionResult Edit(Emprestimo emprestimo)
        {
            if (ModelState.IsValid)
            {
                _context.Emprestimos.Update(emprestimo);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(emprestimo);
        }

        public IActionResult Delete(int id)
        {
            var emprestimo = _context.Emprestimos.Find(id);
            if (emprestimo == null) return NotFound();

            _context.Emprestimos.Remove(emprestimo);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Devolver(int id)
        {
            var emprestimo = _context.Emprestimos.Find(id);
            _context.Livros.Find(emprestimo.LivroId).Estoque += 1;
            emprestimo.DataDevolucao = DateTime.Now;
            _context.Emprestimos.Update(emprestimo);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
