using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using petfinder.Models;

namespace petfinder.Controllers
{
    public class AnimalController : Controller
    {
        private readonly AppDbContext _context;

        public AnimalController(AppDbContext context)
        {
            _context = context;
        }

        // LISTAGEM
        
        public async Task<IActionResult> Index()
        {
            var animais = await _context.Animais
                .Include(a => a.Usuario)
                .ToListAsync();

            return View(animais);
        }

        // DETALHES
        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var animal = await _context.Animais
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.Id == id);

            return animal == null ? NotFound() : View(animal);
        }

        // CREATE GET
        
        public IActionResult Create()
        {
            CarregarSelects();
            return View();
        }

        // CREATE POST
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Animal animal)
        {
            if (!ModelState.IsValid)
            {
                CarregarSelects(animal);
                return View(animal);
            }

            await ProcessarUploadImagem(animal);

            _context.Add(animal);
            await _context.SaveChangesAsync();

            await RegistrarNotificacaoCadastro(animal);

            return RedirectToAction(nameof(Details), new { id = animal.Id });
        }

        // EDIT GET
        
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var animal = await _context.Animais.FindAsync(id);
            if (animal == null) return NotFound();

            CarregarSelects(animal);
            return View(animal);
        }

        // EDIT POST
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Animal animal)
        {
            if (id != animal.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                CarregarSelects(animal);
                return View(animal);
            }

            try
            {
                var animalOriginal = await _context.Animais.AsNoTracking()
                    .FirstOrDefaultAsync(a => a.Id == id);

                await ProcessarUploadImagem(animal);

                _context.Update(animal);
                await _context.SaveChangesAsync();

                if (animalOriginal?.EstaPerdido == true && animal.EstaPerdido == false)
                    await RegistrarNotificacaoEncontrado(animal);

            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AnimalExists(animal.Id)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // DELETE GET
        
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var animal = await _context.Animais
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.Id == id);

            return animal == null ? NotFound() : View(animal);
        }

        // DELETE POST
        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var animal = await _context.Animais.FindAsync(id);

            if (animal != null)
                _context.Animais.Remove(animal);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // API JSON
       
        public async Task<IActionResult> GetAnimais() =>
            Json(await _context.Animais.ToListAsync());

        [HttpGet]
        public async Task<IActionResult> GetPerdidos()
        {
            var animais = await _context.Animais
                .Where(a => a.EstaPerdido)
                .Select(a => new
                {
                    a.Id,
                    a.Nome,
                    especie = a.Tipo,
                    a.Porte,
                    a.Cor,
                    a.Raca,
                    a.Idade,
                    a.Foto,
                    a.Descricao,
                    a.UltimaLocalizacao,
                    a.DataDesaparecimento,
                    contato = a.Usuario.Email
                }).ToListAsync();

            return Json(animais);
        }

        [HttpGet]
        public async Task<IActionResult> GetEncontrados()
        {
            var animais = await _context.Animais
                .Where(a => !a.EstaPerdido)
                .Select(a => new
                {
                    a.Id,
                    a.Nome,
                    especie = a.Tipo,
                    a.Porte,
                    a.Cor,
                    a.Raca,
                    a.Idade,
                    a.Foto,
                    a.Descricao,
                    localEncontrado = a.UltimaLocalizacao,
                    dataEncontrado = a.DataDesaparecimento,
                    contato = a.Usuario.Email
                }).ToListAsync();

            return Json(animais);
        }

        public async Task<IActionResult> Perdidos() =>
            View(await _context.Animais.Where(a => a.EstaPerdido).ToListAsync());

        public async Task<IActionResult> Encontrados() =>
            View(await _context.Animais.Where(a => !a.EstaPerdido).ToListAsync());

        // MÉTODOS AUXILIARES
       
        private bool AnimalExists(int id) =>
            _context.Animais.Any(e => e.Id == id);

        private void CarregarSelects(Animal? animal = null)
        {
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Email", animal?.UsuarioId);

            ViewBag.Tipos = CriarSelect(new[] { "Cachorro", "Gato", "Outros" }, animal?.Tipo.ToString());
            ViewBag.Portes = CriarSelect(new[] { "Pequeno", "Médio", "Grande" }, animal?.Porte.ToString());
        }

        private List<SelectListItem> CriarSelect(IEnumerable<string> itens, string? selecionado)
        {
            return itens.Select(i => new SelectListItem
            {
                Value = i,
                Text = i,
                Selected = i == selecionado
            }).ToList();
        }

        private static async Task ProcessarUploadImagem(Animal animal)
        {
            if (animal.ImagemUpload == null || animal.ImagemUpload.Length == 0)
                return;

            var pasta = Path.Combine("wwwroot", "imagens", "animais");
            Directory.CreateDirectory(pasta);

            var nomeArquivo = $"{Guid.NewGuid()}{Path.GetExtension(animal.ImagemUpload.FileName)}";
            var caminho = Path.Combine(pasta, nomeArquivo);

            using var stream = new FileStream(caminho, FileMode.Create);
            await animal.ImagemUpload.CopyToAsync(stream);

            animal.Foto = $"imagens/animais/{nomeArquivo}";
        }

        private async Task RegistrarNotificacaoCadastro(Animal animal)
        {
            var usuario = await _context.Usuarios.FindAsync(animal.UsuarioId);

            _context.Notificacoes.Add(new Notificacao
            {
                UsuarioId = animal.UsuarioId,
                Mensagem = $"O usuário {usuario?.Nome ?? "Desconhecido"} cadastrou o animal {animal.Nome} como {(animal.EstaPerdido ? "PERDIDO" : "ENCONTRADO")}.",
                DataHora = DateTime.Now
            });

            await _context.SaveChangesAsync();
        }

        private async Task RegistrarNotificacaoEncontrado(Animal animal)
        {
            var usuario = await _context.Usuarios.FindAsync(animal.UsuarioId);

            _context.Notificacoes.Add(new Notificacao
            {
                UsuarioId = animal.UsuarioId,
                Mensagem = $"O usuário {usuario?.Nome ?? "Desconhecido"} marcou o animal {animal.Nome} como ENCONTRADO!",
                DataHora = DateTime.Now
            });

            await _context.SaveChangesAsync();
        }
    }
}