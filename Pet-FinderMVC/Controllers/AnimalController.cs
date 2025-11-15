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

        // LISTAGEM GERAL
        public async Task<IActionResult> Index()
        {
            var animais = _context.Animais.Include(a => a.Usuario);
            return View(await animais.ToListAsync());
        }

        // DETALHES
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var animal = await _context.Animais
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (animal == null) return NotFound();

            return View(animal);
        }

        // CRIAÇÃO (GET)
        public IActionResult Create()
        {
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Email");

            // Opções fixas (texto correto no dropdown)
            ViewBag.Tipos = new List<SelectListItem>
            {
                new SelectListItem { Value = "Cachorro", Text = "Cachorro" },
                new SelectListItem { Value = "Gato", Text = "Gato" },
                new SelectListItem { Value = "Outros", Text = "Outros" }
            };

            ViewBag.Portes = new List<SelectListItem>
            {
                new SelectListItem { Value = "Pequeno", Text = "Pequeno" },
                new SelectListItem { Value = "Médio", Text = "Médio" },
                new SelectListItem { Value = "Grande", Text = "Grande" }
            };

            return View();
        }

        // CRIAÇÃO (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Animal animal)
        {
            if (ModelState.IsValid)
            {
                await ProcessarUploadImagem(animal);

                _context.Add(animal);
                await _context.SaveChangesAsync();

                // 🔔 Notificação automática
                var usuario = await _context.Usuarios.FindAsync(animal.UsuarioId);
                var notificacao = new Notificacao
                {
                    UsuarioId = animal.UsuarioId,
                    Mensagem = $"O usuário {usuario?.Nome ?? "Desconhecido"} cadastrou um novo animal ({animal.Nome}) como {(animal.EstaPerdido ? "PERDIDO" : "ENCONTRADO")}.",
                    DataHora = DateTime.Now
                };

                _context.Notificacoes.Add(notificacao);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Details), new { id = animal.Id });
            }

            // Em caso de erro no formulário
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Email", animal.UsuarioId);

            ViewBag.Tipos = new List<SelectListItem>
            {
                new SelectListItem { Value = "Cachorro", Text = "Cachorro", Selected = (animal?.Tipo.ToString() == "Cachorro") },
                new SelectListItem { Value = "Gato", Text = "Gato", Selected = (animal?.Tipo.ToString() == "Gato") },
                new SelectListItem { Value = "Outros", Text = "Outros", Selected = (animal?.Tipo.ToString() == "Outros") }
            };

            ViewBag.Portes = new List<SelectListItem>
            {
                new SelectListItem { Value = "Pequeno", Text = "Pequeno", Selected = (animal?.Porte.ToString() == "Pequeno") },
                new SelectListItem { Value = "Médio", Text = "Médio", Selected = (animal?.Porte.ToString() == "Médio") },
                new SelectListItem { Value = "Grande", Text = "Grande", Selected = (animal?.Porte.ToString() == "Grande") }
            };

            return View(animal);
        }

        // EDIÇÃO (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var animal = await _context.Animais.FindAsync(id);
            if (animal == null) return NotFound();

            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Email", animal.UsuarioId);

            ViewBag.Tipos = new List<SelectListItem>
            {
                new SelectListItem { Value = "Cachorro", Text = "Cachorro", Selected = (animal?.Tipo.ToString() == "Cachorro") },
                new SelectListItem { Value = "Gato", Text = "Gato", Selected = (animal?.Tipo.ToString() == "Gato") },
                new SelectListItem { Value = "Outros", Text = "Outros", Selected = (animal?.Tipo.ToString() == "Outros") }
            };

            ViewBag.Portes = new List<SelectListItem>
            {
                new SelectListItem { Value = "Pequeno", Text = "Pequeno", Selected = (animal?.Porte.ToString() == "Pequeno") },
                new SelectListItem { Value = "Médio", Text = "Médio", Selected = (animal?.Porte.ToString() == "Médio") },
                new SelectListItem { Value = "Grande", Text = "Grande", Selected = (animal?.Porte.ToString() == "Grande") }
            };

            return View(animal);
        }

        // EDIÇÃO (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Animal animal)
        {
            if (id != animal.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var animalAntigo = await _context.Animais.AsNoTracking()
                        .FirstOrDefaultAsync(a => a.Id == animal.Id);

                    await ProcessarUploadImagem(animal);
                    _context.Update(animal);
                    await _context.SaveChangesAsync();

                    // 🔔 Notificação de animal encontrado
                    if (animalAntigo != null && animalAntigo.EstaPerdido && !animal.EstaPerdido)
                    {
                        var usuario = await _context.Usuarios.FindAsync(animal.UsuarioId);
                        var notificacao = new Notificacao
                        {
                            UsuarioId = animal.UsuarioId,
                            Mensagem = $"O usuário {usuario?.Nome ?? "Desconhecido"} marcou o animal {animal.Nome} como ENCONTRADO!",
                            DataHora = DateTime.Now
                        };

                        _context.Notificacoes.Add(notificacao);
                        await _context.SaveChangesAsync();
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AnimalExists(animal.Id)) return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            // Recarregar selects em caso de erro
            ViewData["UsuarioId"] = new SelectList(_context.Usuarios, "Id", "Email", animal.UsuarioId);

            ViewBag.Tipos = new List<SelectListItem>
            {
                new SelectListItem { Value = "Cachorro", Text = "Cachorro", Selected = (animal?.Tipo.ToString() == "Cachorro") },
                new SelectListItem { Value = "Gato", Text = "Gato", Selected = (animal?.Tipo.ToString() == "Gato") },
                new SelectListItem { Value = "Outros", Text = "Outros", Selected = (animal?.Tipo.ToString() == "Outros") }
            };

            ViewBag.Portes = new List<SelectListItem>
            {
                new SelectListItem { Value = "Pequeno", Text = "Pequeno", Selected = (animal?.Porte.ToString() == "Pequeno") },
                new SelectListItem { Value = "Médio", Text = "Médio", Selected = (animal?.Porte.ToString() == "Médio") },
                new SelectListItem { Value = "Grande", Text = "Grande", Selected = (animal?.Porte.ToString() == "Grande") }
            };

            return View(animal);
        }

        // EXCLUSÃO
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

        // AUXILIARES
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

        public async Task<IActionResult> GetAnimais()
        {
            var animais = await _context.Animais.ToListAsync();
            return Json(animais);
        }


        [HttpGet]
        public async Task<IActionResult> GetPerdidos()
        {
            var animais = await _context.Animais
                .Where(a => a.EstaPerdido)
                .Select(a => new {
                    id = a.Id,
                    nome = a.Nome,
                    especie = a.Tipo,
                    porte = a.Porte,
                    cor = a.Cor,
                    raca = a.Raca,
                    idade = a.Idade,
                    foto = a.Foto,
                    descricao = a.Descricao,
                    ultimaLocalizacao = a.UltimaLocalizacao,
                    dataDesaparecimento = a.DataDesaparecimento,
                    contato = a.Usuario.Email
                })
                .ToListAsync();

            return Json(animais);
        }



        [HttpGet]
        public async Task<IActionResult> GetEncontrados()
        {
            var animais = await _context.Animais
                .Where(a => !a.EstaPerdido)
                .Select(a => new {
                    id = a.Id,
                    nome = a.Nome,
                    especie = a.Tipo,
                    porte = a.Porte,
                    cor = a.Cor,
                    raca = a.Raca,
                    idade = a.Idade,
                    foto = a.Foto,
                    descricao = a.Descricao,
                    localEncontrado = a.UltimaLocalizacao,
                    dataEncontrado = a.DataDesaparecimento,
                    contato = a.Usuario.Email
                })
                .ToListAsync();

            return Json(animais);
        }




        public async Task<IActionResult> Perdidos()
        {
            var animaisPerdidos = await _context.Animais
                .Where(a => a.EstaPerdido == true)
                .ToListAsync();

            return View(animaisPerdidos);
        }


        public async Task<IActionResult> Encontrados()
        {
            var animaisEncontrados = await _context.Animais
                .Where(a => a.EstaPerdido == false)
                .ToListAsync();

            return View(animaisEncontrados);
        }


    }
}
