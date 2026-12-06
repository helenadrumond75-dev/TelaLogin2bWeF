using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TelaLogin2bWeF.Models;
using TelaLogin2bWeF.Repositories;

namespace TelaLogin2bWeF.Controllers
{
    public class ContaController : Controller
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;

        public ContaController(IUsuarioRepositorio usuarioRepositorio)

        {
            _usuarioRepositorio = usuarioRepositorio;

        }
        [HttpGet]
        public IActionResult CriarConta() => View();

        [HttpPost]
        public async Task<IActionResult> CriarConta(string nome, string email, string senha)
        {

            if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            {
                ViewBag.Erro = "Preencha todos os campos.";

                return View();
            }

            var novoUsuario = new UsuarioModel { Nome = nome, Email = email };

            var sucesso = await _usuarioRepositorio.Cadastrar(novoUsuario, senha);

            if (sucesso)
            {
                TempData["Sucesso"] = "Cadastro realizado com sucesso! Faça login.";
                return RedirectToAction(nameof(ExternalLoginInfo));
            }

            ViewBag.Erro = "Erro ao cadastrar usuario.";

            return View();

        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var usuario = await _usuarioRepositorio.BuscarPorEmail(model.Email);

            if (usuario == null)
            {
                ModelState.AddModelError(string.Empty, "Email ou senha inválidos.");

                return View(model);
            }

            var passwordHasher = new PasswordHasher<UsuarioModel>();

            var resultado = passwordHasher.VerifyHashedPassword(usuario, usuario.SenhaHash, model.Senha);

            if (resultado == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "Email ou senha inválidos.");
                return View(model);
            }

            var claims = new List<Claim>
            {
              new Claim(ClaimTypes.Name, usuario.Nome),
              new Claim(ClaimTypes.Email, usuario.Email),
              new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString())

            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction(nameof(HomeController.Index));
        }

        [Authorize]
        [HttpGet]

        public IActionResult Index()
        {
            return View();

        }
        [HttpPost]

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }
    }
}

