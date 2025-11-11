using GestaoBiblioteca.Data;
using GestaoBiblioteca.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestaoBiblioteca.Controllers
{
    public class LivrosController : Controller
    {
        private readonly AppDbContext _context;
        public LivrosController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var livros = _context.Livros.ToList();
            return View(livros);
        }
        public IActionResult Create()
        {
            ViewBag.Categorias = new SelectList(_context.Categorias, "Id", "Nome");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Livro Livro)
        {
            if (ModelState.IsValid)
            {
                _context.Livros.Add(Livro);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Categorias = new SelectList(_context.Categorias, "Id", "Nome");
            return View(Livro);

        }

        public IActionResult Edit(int id)
        {
            var Produto = _context.Livros.Find(id);
            return View(Produto);
        }


        [HttpPost]
        public IActionResult Edit(Livro livro)
        {
            _context.Livros.Update(livro);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var Livro = _context.Livros.Find(id);
            _context.Livros.Remove(Livro);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        
    }
}

