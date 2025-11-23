using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using petfinder.Models;

namespace petfinder.Controllers
{
    public class LocalizacaoController : Controller
    {
        private readonly AppDbContext _context;

        public LocalizacaoController(AppDbContext context)
        {
            _context = context;
        }

        // LISTAR
        public async Task<IActionResult> Index()
        {
            var localizacoes = await _context.Localizacoes.ToListAsync();
            return View(localizacoes);
        }

        // DETALHES
        public async Task<IActionResult> Details(int id)
        {
            var localizacao = await ObterLocalizacao(id);
            if (localizacao == null) return NotFound();

            return View(localizacao);
        }

        // CRIAR (GET)
        public IActionResult Create() => View();

        // CRIAR (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Localizacao localizacao)
        {
            if (!ModelState.IsValid)
                return View(localizacao);

            _context.Add(localizacao);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // EDITAR (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var localizacao = await ObterLocalizacao(id);
            if (localizacao == null) return NotFound();

            return View(localizacao);
        }

        // EDITAR (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Localizacao localizacao)
        {
            if (id != localizacao.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(localizacao);

            try
            {
                _context.Update(localizacao);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await LocalizacaoExists(id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // DELETAR (GET)
        public async Task<IActionResult> Delete(int id)
        {
            var localizacao = await ObterLocalizacao(id);
            if (localizacao == null) return NotFound();

            return View(localizacao);
        }

        // DELETAR (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var localizacao = await ObterLocalizacao(id);
            if (localizacao != null)
            {
                _context.Localizacoes.Remove(localizacao);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // MÉTODOS AUXILIARES ------------------------------------

        private async Task<Localizacao?> ObterLocalizacao(int id)
        {
            return await _context.Localizacoes.FirstOrDefaultAsync(l => l.Id == id);
        }

        private async Task<bool> LocalizacaoExists(int id)
        {
            return await _context.Localizacoes.AnyAsync(e => e.Id == id);
        }

        public IActionResult Mapa(int id)
        {
            var animal = _context.Animais
                .Include(a => a.Localizacao)
                .FirstOrDefault(a => a.Id == id);

            if (animal == null || animal.Localizacao == null)
                return NotFound();

            return View(animal.Localizacao);
        }


    }
}