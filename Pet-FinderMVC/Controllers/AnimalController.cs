using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using petfinder.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace petfinder.Controllers
{
    public class AnimalController : Controller
    {
        private readonly AppDbContext _context;

        public AnimalController(AppDbContext context)
        {
            _context = context;
        }

        private string? UsuarioLogadoId =>
       HttpContext.Session.GetString("UsuarioId");

        // ================= LISTAGEM =================
        public async Task<IActionResult> Index()
        {
            var animais = await _context.Animais
                .Include(a => a.Usuario)
                .ToListAsync();

            return View(animais);
        }

        public async Task<IActionResult> Perdidos() =>
            View(await _context.Animais.Where(a => a.EstaPerdido).ToListAsync());

        public async Task<IActionResult> Encontrados() =>
            View(await _context.Animais.Where(a => !a.EstaPerdido).ToListAsync());

        // ================= DETALHES =================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var animal = await _context.Animais
                .Include(a => a.Usuario)
                .Include(a => a.Localizacao)
                .FirstOrDefaultAsync(a => a.Id == id);

            return animal == null ? NotFound() : View(animal);
        }

        // ================= CREATE =================
        public IActionResult Create()
        {
            CarregarSelects();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Animal animal, string UsuarioEmail)
        {
            if (!ModelState.IsValid)
            {
                CarregarSelects(animal);
                return View(animal);
            }

            // Buscar ou criar usuário
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == UsuarioEmail);
            if (usuario == null)
            {
                usuario = new Usuario { Email = UsuarioEmail, Nome = "Desconhecido" };
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();
            }

            animal.UsuarioId = usuario.Id;

            // Processar imagem
            await ProcessarUploadImagem(animal);

            _context.Animais.Add(animal);
            await _context.SaveChangesAsync();

            await RegistrarNotificacaoCadastro(animal);

            return RedirectToAction(nameof(Details), new { id = animal.Id });
        }

        // ================= EDIT =================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var animal = await _context.Animais
                .Include(a => a.Localizacao)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (animal == null) return NotFound();

            CarregarSelects(animal);
            return View(animal);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Animal animal, string UsuarioEmail)
        {
            if (id != animal.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                CarregarSelects(animal);
                return View(animal);
            }

            // Buscar registro original
            var animalDb = await _context.Animais
                .Include(a => a.Localizacao)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (animalDb == null)
                return NotFound();

            // Atualizar campos
            animalDb.Nome = animal.Nome;
            animalDb.Tipo = animal.Tipo;
            animalDb.Porte = animal.Porte;
            animalDb.Idade = animal.Idade;
            animalDb.Raca = animal.Raca;
            animalDb.Cor = animal.Cor;
            animalDb.Descricao = animal.Descricao;

            // CORREÇÃO PRINCIPAL — atualiza corretamente o estado Perdido/Encontrado
            bool antes = animalDb.EstaPerdido;
            animalDb.EstaPerdido = animal.EstaPerdido;

            // Notificar caso o status mude para encontrado
            if (antes == true && animalDb.EstaPerdido == false)
                await RegistrarNotificacaoEncontrado(animalDb);

            // Atualiza usuário
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == UsuarioEmail);
            if (usuario == null)
            {
                usuario = new Usuario { Email = UsuarioEmail, Nome = "Desconhecido" };
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();
            }
            animalDb.UsuarioId = usuario.Id;

            // Atualiza localização
            if (animal.Latitude != 0 && animal.Longitude != 0)
            {
                if (animalDb.Localizacao != null)
                {
                    animalDb.Localizacao.Latitude = animal.Latitude;
                    animalDb.Localizacao.Longitude = animal.Longitude;
                }
                else
                {
                    animalDb.Localizacao = new Localizacao
                    {
                        Latitude = animal.Latitude,
                        Longitude = animal.Longitude
                    };
                }
            }

            // Atualiza imagem
            if (animal.ImagemUpload != null)
            {
                await ProcessarUploadImagem(animal);
                animalDb.Foto = animal.Foto;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = animal.Id });
        }

        // ================= DELETE =================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var animal = await _context.Animais
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (animal == null)  
               return NotFound() ;

            if (UsuarioLogadoId == null)
                return RedirectToAction("Login", "Usuarios");

            if (animal.UsuarioId.ToString() != UsuarioLogadoId)
                return Forbid();


            return View(animal);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var animal = await _context.Animais.FindAsync(id);
            if (animal == null)
                return NotFound();

            if (UsuarioLogadoId == null)
                return RedirectToAction("Login", "Usuarios");

            // ❗ Correção: comparar int com string convertida
            if (animal.UsuarioId.ToString() != UsuarioLogadoId)
                return RedirectToAction("AcessoNegado", "Home");

            _context.Animais.Remove(animal);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ================= API JSON =================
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

        // ================= MÉTODOS AUXILIARES =================
        private void CarregarSelects(Animal? animal = null)
        {
            ViewBag.Usuarios = new SelectList(_context.Usuarios, "Id", "Email", animal?.UsuarioId);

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
