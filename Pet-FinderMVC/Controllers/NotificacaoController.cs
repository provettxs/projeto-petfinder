using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using petfinder.Models;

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
            if (id == null) return NotFound();

            var notificacao = await _context.Notificacoes
                .Include(n => n.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (notificacao == null) return NotFound();

            return View(notificacao);
        }

        // GET: Notificacao/Create
        public IActionResult Create()
        {
            ViewData["UsuarioId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Usuarios, "Id", "Email");
            return View();
        }

        // POST: Notificacao/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Mensagem,DataHora,UsuarioId")] Notificacao notificacao)
        {
            if (ModelState.IsValid)
            {
                _context.Add(notificacao);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["UsuarioId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Usuarios, "Id", "Email", notificacao.UsuarioId);
            return View(notificacao);
        }

        // GET: Notificacao/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var notificacao = await _context.Notificacoes.FindAsync(id);
            if (notificacao == null) return NotFound();

            ViewData["UsuarioId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Usuarios, "Id", "Email", notificacao.UsuarioId);
            return View(notificacao);
        }

        // POST: Notificacao/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Mensagem,DataHora,UsuarioId")] Notificacao notificacao)
        {
            if (id != notificacao.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(notificacao);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NotificacaoExists(notificacao.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["UsuarioId"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Usuarios, "Id", "Email", notificacao.UsuarioId);
            return View(notificacao);
        }

        // GET: Notificacao/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var notificacao = await _context.Notificacoes
                .Include(n => n.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (notificacao == null) return NotFound();

            return View(notificacao);
        }

        // POST: Notificacao/DeleteConfirmed/5
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var notificacao = await _context.Notificacoes.FindAsync(id);
            if (notificacao == null)
            {
                TempData["ErrorMessage"] = "A notificação selecionada não foi encontrada.";
                return RedirectToAction(nameof(Index));
            }

            _context.Notificacoes.Remove(notificacao);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Notificação excluída com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        private bool NotificacaoExists(int id)
        {
            return _context.Notificacoes.Any(e => e.Id == id);
        }
    }
}
