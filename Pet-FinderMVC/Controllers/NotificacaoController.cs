using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using petfinder.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace petfinder.Controllers
{
    public class NotificacaoController : Controller
    {
        private readonly AppDbContext _context;

        public NotificacaoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Notificacao
        public async Task<IActionResult> Index()
        {
            var notificacoes = await _context.Notificacoes
                .Include(n => n.Usuario)
                .OrderByDescending(n => n.DataHora)
                .ToListAsync();

            return View(notificacoes);
        }

        // GET: Notificacao/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();

            var notificacao = await _context.Notificacoes
                .Include(n => n.Usuario)
                .FirstOrDefaultAsync(n => n.Id == id);

            return notificacao is null ? NotFound() : View(notificacao);
        }

        // GET: Notificacao/Create
        public IActionResult Create()
        {
            CarregarUsuarios();
            return View();
        }

        // POST: Notificacao/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Notificacao notificacao)
        {
            if (!ModelState.IsValid)
            {
                CarregarUsuarios(notificacao.UsuarioId);
                return View(notificacao);
            }

            _context.Add(notificacao);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Notificacao/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return NotFound();

            var notificacao = await _context.Notificacoes.FindAsync(id);
            if (notificacao is null) return NotFound();

            CarregarUsuarios(notificacao.UsuarioId);
            return View(notificacao);
        }

        // POST: Notificacao/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Notificacao notificacao)
        {
            if (id != notificacao.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                CarregarUsuarios(notificacao.UsuarioId);
                return View(notificacao);
            }

            try
            {
                _context.Update(notificacao);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NotificacaoExists(notificacao.Id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Notificacao/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();

            var notificacao = await _context.Notificacoes
                .Include(n => n.Usuario)
                .FirstOrDefaultAsync(n => n.Id == id);

            return notificacao is null ? NotFound() : View(notificacao);
        }

        // POST: Notificacao/DeleteConfirmed/5
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var notificacao = await _context.Notificacoes.FindAsync(id);

            if (notificacao is null)
            {
                TempData["ErrorMessage"] = "A notificação selecionada não foi encontrada.";
                return RedirectToAction(nameof(Index));
            }

            _context.Notificacoes.Remove(notificacao);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Notificação excluída com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        private void CarregarUsuarios(int? usuarioSelecionado = null)
        {
            ViewData["UsuarioId"] =
                new SelectList(_context.Usuarios, "Id", "Email", usuarioSelecionado);
        }

        private bool NotificacaoExists(int id)
        {
            return _context.Notificacoes.Any(n => n.Id == id);
        }
    }
}