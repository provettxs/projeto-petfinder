using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using petfinder.Models;

namespace petfinder.Controllers
{
    public class AnimalController(AppDbContext context) : Controller
    {
        private readonly AppDbContext _context = context;


        public async Task<IActionResult> Index()
        {
            var animais = _context.Animais.Include(a => a.Usuario);
            return View(await animais.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var animal = await _context.Animais
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (animal == null) return NotFound();

            return View(animal);
        }

        public IActionResult Create()
        {
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Email");
            ViewBag.Tipos = Enum.GetValues(typeof(TipoAnimal));
            ViewBag.Portes = Enum.GetValues(typeof(PorteAnimal));
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Animal animal)
        {
            if (ModelState.IsValid)
            {
                await ProcessarUploadImagem(animal);

                _context.Add(animal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Details), new { id = animal.Id });
            }

            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Email", animal.UsuarioId);
            ViewBag.Tipos = Enum.GetValues(typeof(TipoAnimal));
            ViewBag.Portes = Enum.GetValues(typeof(PorteAnimal));

            return View(animal);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var animal = await _context.Animais.FindAsync(id);
            if (animal == null) return NotFound();

            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Email", animal.UsuarioId);
            ViewBag.Tipos = Enum.GetValues(typeof(TipoAnimal))
                                .Cast<TipoAnimal>()
                                .Select(t => new SelectListItem { Value = t.ToString(), Text = t.ToString() })
                                .ToList();
            ViewBag.Portes = Enum.GetValues(typeof(PorteAnimal))
                                 .Cast<PorteAnimal>()
                                 .Select(p => new SelectListItem { Value = p.ToString(), Text = p.ToString() })
                                 .ToList();

            return View(animal);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Animal animal)
        {
            if (id != animal.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await ProcessarUploadImagem(animal);

                    _context.Update(animal);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AnimalExists(animal.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Email", animal.UsuarioId);
            ViewBag.Tipos = Enum.GetValues(typeof(TipoAnimal))
                                .Cast<TipoAnimal>()
                                .Select(t => new SelectListItem { Value = t.ToString(), Text = t.ToString() })
                                .ToList();
            ViewBag.Portes = Enum.GetValues(typeof(PorteAnimal))
                                 .Cast<PorteAnimal>()
                                 .Select(p => new SelectListItem { Value = p.ToString(), Text = p.ToString() })
                                 .ToList();

            return View(animal);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var animal = await _context.Animais
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (animal == null) return NotFound();

            return View(animal);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var animal = await _context.Animais.FindAsync(id);
            if (animal != null)
            {
                _context.Animais.Remove(animal);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool AnimalExists(int id) => _context.Animais.Any(e => e.Id == id);

        private static async Task ProcessarUploadImagem(Animal animal)
        {
            if (animal.ImagemUpload != null && animal.ImagemUpload.Length > 0)
            {
                var pasta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imagens", "animais");
                if (!Directory.Exists(pasta)) Directory.CreateDirectory(pasta);

                var nomeArquivo = Guid.NewGuid() + Path.GetExtension(animal.ImagemUpload.FileName);
                var caminhoCompleto = Path.Combine(pasta, nomeArquivo);

                using var stream = new FileStream(caminhoCompleto, FileMode.Create);
                await animal.ImagemUpload.CopyToAsync(stream);

                animal.Foto = $"imagens/animais/{nomeArquivo}";
            }
        }

        public async Task<IActionResult> Perdidos()
        {
            var perdidos = await _context.Animais
                .Include(a => a.Usuario)
                .Where(a => a.EstaPerdido == true)
                .ToListAsync();

            ViewData["Title"] = "Animais Perdidos";
            return View("ListaAnimais", perdidos);
        }

        public async Task<IActionResult> Encontrados()
        {
            var encontrados = await _context.Animais
                .Include(a => a.Usuario)
                .Where(a => a.EstaPerdido == false)
                .ToListAsync();

            ViewData["Title"] = "Animais Encontrados";
            return View("ListaAnimais", encontrados);
        }

        // --- API para retornar os dados em JSON ---
        [HttpGet]
        public async Task<IActionResult> GetPerdidos()
        {
            var animais = await _context.Animais
                .Include(a => a.Usuario)
                .Where(a => a.EstaPerdido == true)
                .Select(a => new
                {
                    id = a.Id,
                    nome = a.Nome,
                    especie = a.Tipo.ToString(),
                    raca = a.Raca,
                    porte = a.Porte.ToString(),
                    cor = a.Cor, // pode adicionar campo real se quiser
                    idade = $"{a.Idade} anos",
                    ultimaLocalizacao = a.UltimaLocalizacao,
                    dataDesaparecimento = a.DataDesaparecimento.HasValue ? a.DataDesaparecimento.Value.ToString("dd/MM/yyyy") : "",
                    contato = a.Usuario != null ? a.Usuario.Email : "",
                    descricao = a.Descricao,
                    foto = a.Foto
                })
                .ToListAsync();

            return Json(animais);
        }

        [HttpGet]
        public async Task<IActionResult> GetEncontrados()
        {
            var animais = await _context.Animais
                .Include(a => a.Usuario)
                .Where(a => a.EstaPerdido == false)
                .Select(a => new
                {
                    id = a.Id,
                    nome = a.Nome,
                    especie = a.Tipo.ToString(),
                    raca = a.Raca,
                    porte = a.Porte.ToString(),
                    cor = a.Cor,
                    idade = $"{a.Idade} anos",
                    localEncontrado = a.UltimaLocalizacao,
                    dataEncontrado = a.DataDesaparecimento.HasValue ? a.DataDesaparecimento.Value.ToString("dd/MM/yyyy") : "",
                    contato = a.Usuario != null ? a.Usuario.Email : "",
                    descricao = a.Descricao,
                    foto = a.Foto
                })
                .ToListAsync();

            return Json(animais);
        }

    }
}
