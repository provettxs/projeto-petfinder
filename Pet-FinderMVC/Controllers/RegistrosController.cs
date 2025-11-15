using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using petfinder.Models;

namespace petfinder.Controllers
{
    public class RegistrosController : Controller
    {
        private readonly AppDbContext _context;

        public RegistrosController(AppDbContext context)
        {
            _context = context;
        }

        // Helper: Carrega dropdowns usados no Create e Edit
        private void CarregarSelectLists(Registro? registro = null)
        {
            ViewData["TipoUsuario"] = new SelectList(
                Enum.GetValues(typeof(TipoUsuario)));

            ViewData["AnimalId"] = new SelectList(
                _context.Animais.OrderBy(a => a.Nome),
                "Id",
                "Nome",
                registro?.AnimalId);

            ViewData["LocalizacaoId"] = new SelectList(
                _context.Localizacoes.OrderBy(l => l.Endereco),
                "Id",
                "Endereco",
                registro?.LocalizacaoId);
        }

        // GET: Registros
        public async Task<IActionResult> Index()
        {
            var registros = await _context.Registros
                .Include(r => r.Animal)
                .Include(r => r.Localizacao)
                .OrderByDescending(r => r.DataHora)
                .ToListAsync();

            return View(registros);
        }

        // GET: Registros/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var registro = await _context.Registros
                .Include(r => r.Animal)
                .Include(r => r.Localizacao)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (registro == null) return NotFound();

            return View(registro);
        }

        // GET: Registros/Create
        public IActionResult Create()
        {
            CarregarSelectLists();
            return View();
        }

        // POST: Registros/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Registro registro)
        {
            if (!ModelState.IsValid)
            {
                CarregarSelectLists(registro);
                return View(registro);
            }

            _context.Add(registro);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Registros/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var registro = await _context.Registros.FindAsync(id);
            if (registro == null) return NotFound();

            CarregarSelectLists(registro);
            return View(registro);
        }

        // POST: Registros/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Registro registro)
        {
            if (id != registro.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                CarregarSelectLists(registro);
                return View(registro);
            }

            try
            {
                _context.Update(registro);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RegistroExists(registro.Id))
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Registros/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var registro = await _context.Registros
                .Include(r => r.Animal)
                .Include(r => r.Localizacao)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (registro == null) return NotFound();

            return View(registro);
        }

        // POST: Registros/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var registro = await _context.Registros.FindAsync(id);

            if (registro != null)
                _context.Registros.Remove(registro);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RegistroExists(int id)
        {
            return _context.Registros.Any(e => e.Id == id);
        }
    }
}