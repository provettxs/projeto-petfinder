using Microsoft.AspNetCore.Mvc;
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

        // LISTAGEM
        
        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios.ToListAsync();
            return View(usuarios);
        }

        // CREATE (GET)
      
        public IActionResult Create()
        {
            return View();
        }

        // CREATE (POST)
     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            if (_context.Usuarios.Any(u => u.Email == usuario.Email))
            {
                ModelState.AddModelError("Email", "Esse email já está cadastrado.");
            }

            if (!ModelState.IsValid)
                return View(usuario);

            // Hash da senha
            usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);

            _context.Add(usuario);
            await _context.SaveChangesAsync();

            // Login automático
            HttpContext.Session.SetString("UsuarioEmail", usuario.Email ?? "");
            HttpContext.Session.SetString("UsuarioNome", usuario.Nome ?? "");
            HttpContext.Session.SetString("UsuarioId", usuario.Id.ToString());

            return RedirectToAction("Index", "Home");
        }

        // LOGIN (GET)

        public IActionResult Login()
        {
            return View();
        }

        // LOGIN (POST)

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
            HttpContext.Session.SetString("UsuarioEmail", usuario.Email ?? "");
            HttpContext.Session.SetString("UsuarioNome", usuario.Nome ?? "");
            HttpContext.Session.SetString("UsuarioId", usuario.Id.ToString());


            return RedirectToAction("Index", "Home");
        }

        // LOGOUT

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("UsuarioEmail");
            HttpContext.Session.Remove("UsuarioNome");
            return RedirectToAction("Login");
        }

        // DETAILS
      
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(m => m.Id == id);

            if (usuario == null) return NotFound();

            return View(usuario);
        }

        // EDIT (GET)

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            return View(usuario);
        }

        // EDIT (POST)
      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Usuario usuario)
        {
            if (id != usuario.Id) return NotFound();

            var usuarioDb = await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuarioDb == null) return NotFound();

            // Se a senha foi alterada, gerar hash novamente
            if (usuario.Senha != usuarioDb.Senha)
            {
                usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);
            }

            if (!ModelState.IsValid)
                return View(usuario);

            try
            {
                _context.Update(usuario);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UsuarioExists(usuario.Id))
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // DELETE (GET)
  
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(m => m.Id == id);
            if (usuario == null) return NotFound();

            return View(usuario);
        }

        // DELETE (POST)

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

        // METODO AUXILIAR
        
        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.Id == id);
        }

        public async Task<IActionResult> MeuPerfil()
        {
            int? id = HttpContext.Session.GetInt32("UsuarioId");

            if (id == null)
                return RedirectToAction("Login", "Usuarios");

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
                return NotFound();

            return View("Details", usuario); // reaproveita a view Details
        }

    }

}