using System;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using petfinder.Models;
using petfinder.Services;

namespace petfinder.Controllers
{
    public class PasswordsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IEmailSender _emailSender;

        public PasswordsController(AppDbContext context, IEmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }

        // GET: /Passwords/Forgot
        public IActionResult Forgot()
        {
            return View();
        }

        // POST: /Passwords/Forgot
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Forgot(string email)
        {
            string emailFix = email?.Trim() ?? "";

            // Sempre retornar a mesma resposta por segurança (não vazar existência de email)
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == emailFix);
            if (usuario != null)
            {
                // gerar token seguro
                var tokenBytes = RandomNumberGenerator.GetBytes(32);
                var token = Convert.ToBase64String(tokenBytes)
                    .Replace('+','-').Replace('/','_').TrimEnd('=');

                var expires = DateTime.UtcNow.AddHours(2);

                var prt = new PasswordResetToken
                {
                    UsuarioId = usuario.Id,
                    Token = token,
                    ExpiresAt = expires,
                    Used = false
                };

                _context.PasswordResetTokens.Add(prt);
                await _context.SaveChangesAsync();

                var resetUrl = Url.Action("Reset", "Passwords", new { token = token }, Request.Scheme);
                var body = $"Olá,<br/><br/>Recebemos uma solicitação para redefinir sua senha. " +
                           $"Clique no link abaixo para criar uma nova senha (válido até {expires:yyyy-MM-dd HH:mm} UTC):<br/><br/>" +
                           $"<a href=\"{resetUrl}\">Redefinir senha</a><br/><br/>Se você não solicitou, ignore este email.";

                await _emailSender.SendEmailAsync(usuario.Email ?? "", "Redefinição de senha - PetFinder", body);
            }

            ViewBag.Message = "Se o email existir em nosso sistema, um link de redefinição foi enviado.";
            return View("ForgotConfirmation");
        }

        // GET: /Passwords/Reset?token=...
        public async Task<IActionResult> Reset(string token)
        {
            if (string.IsNullOrEmpty(token)) return NotFound();

            var prt = await _context.PasswordResetTokens
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.Token == token);

            if (prt == null || prt.Used || prt.ExpiresAt < DateTime.UtcNow)
                return View("InvalidOrExpired");

            var vm = new ResetViewModel { Token = token };
            return View(vm);
        }

        // POST: /Passwords/Reset
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reset(ResetViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var prt = await _context.PasswordResetTokens
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.Token == model.Token);

            if (prt == null || prt.Used || prt.ExpiresAt < DateTime.UtcNow)
                return View("InvalidOrExpired");

            if (prt.Usuario == null) return View("InvalidOrExpired");

            // Atualizar senha (hash com BCrypt usado no projeto)
            prt.Usuario.Senha = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            prt.Used = true;

            _context.Update(prt.Usuario);
            _context.Update(prt);
            await _context.SaveChangesAsync();

            return View("ResetSuccess");
        }
    }

    public class ResetViewModel
    {
        public string Token { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Display(Name = "Nova Senha")]
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "A nova senha é obrigatória.")]
        [System.ComponentModel.DataAnnotations.MinLength(6, ErrorMessage = "A senha deve ter ao menos 6 caracteres.")]
        [System.ComponentModel.DataAnnotations.DataType(System.ComponentModel.DataAnnotations.DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Display(Name = "Confirmar Senha")]
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "A confirmação de senha é obrigatória.")]
        [System.ComponentModel.DataAnnotations.DataType(System.ComponentModel.DataAnnotations.DataType.Password)]
        [System.ComponentModel.DataAnnotations.Compare(nameof(NewPassword), ErrorMessage = "As senhas não coincidem.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}