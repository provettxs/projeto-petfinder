using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using petfinder.Filters;
using Microsoft.EntityFrameworkCore;
using petfinder.Models;

namespace petfinder.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Usuarios
        public async Task<IActionResult> Index()
        {
            return View(await _context.Usuarios.ToListAsync());
        }

        // GET: Usuarios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            string email = usuario.Email?.ToString() ?? "";

            if (_context.Usuarios.Any(u => u.Email == email))
                ModelState.AddModelError("Email", "Esse email já está cadastrado.");

            if (ModelState.IsValid)
            {
                usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);
                _context.Add(usuario);
                await _context.SaveChangesAsync();

                // já loga o usuário ao cadastrar
               
                HttpContext.Session.SetString("UsuarioEmail", usuario.Email ?? "");
                HttpContext.Session.SetString("UsuarioNome", usuario.Nome ?? "");

                return RedirectToAction("Index", "Home");
            }

            return View(usuario);
        }

        // GET: Login
        public IActionResult Login()
        {
            return View();
        }

      

        [HttpPost]
        public async Task<IActionResult> Login(string email, string senha)
        {
            string emailFix = email?.Trim() ?? "";
            string senhaFix = senha?.Trim() ?? "";

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == emailFix);

            if (usuario == null || !BCrypt.Net.BCrypt.Verify(senhaFix, usuario.Senha))
            {
                ViewBag.Erro = "Email ou senha inválidos.";
                return View();
            }

            // SALVA NA SESSÃO
            HttpContext.Session.SetString("UsuarioEmail", usuario.Email ??"");
            HttpContext.Session.SetString("UsuarioNome", usuario.Nome ?? "");

            return RedirectToAction("Index", "Home");
        }


        // LOGOUT

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("UsuarioEmail");
            HttpContext.Session.Remove("UsuarioNome");
            return RedirectToAction("Login");
        }

        // -------------------------------------------
        // CRUD padrão (Edit, Details, Delete)
        // -------------------------------------------

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(m => m.Id == id);
            if (usuario == null) return NotFound();

            return View(usuario);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Usuario usuario)
        {
            if (id != usuario.Id) return NotFound();

            var usuarioDb = await _context.Usuarios.AsNoTracking()
                                                   .FirstOrDefaultAsync(u => u.Id == id);

            if (usuarioDb == null) return NotFound();

            // Se a senha mudou, re-hash
            if (usuario.Senha != usuarioDb.Senha)
            {
                usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(usuario);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsuarioExists(usuario.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(m => m.Id == id);
            if (usuario == null) return NotFound();

            return View(usuario);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.Id == id);
        }
    }
}
