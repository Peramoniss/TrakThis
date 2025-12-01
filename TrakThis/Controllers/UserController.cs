using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TrakThis.Models;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace TrakThis.Controllers;

public class UserController : Controller
{

    private readonly AppDbContext context;
    private readonly IPasswordHasher<UserModel> hasher;


    public UserController(AppDbContext Context, IPasswordHasher<UserModel> passwordHasher)
    {
        context = Context;
        hasher = passwordHasher;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(UserModel new_user) //método assíncrono usado para criar uma nova thread para processar o hash
    {
        if (ModelState.IsValid)
        {
            var same_username_user = context.SiteUsers.SingleOrDefault(u => u.username == new_user.username);
            
            if (same_username_user != null) //usuário de mesmo nome encontrado
            {
                ModelState.AddModelError("username", "Username is already registered. Login to it or choose a different one.");
                return View(new_user);
            }

            new_user.password = hasher.HashPassword(new_user, new_user.password);
            context.SiteUsers.Add(new_user);
            // context.SaveChanges();
            await context.SaveChangesAsync(); //usado para esperar o processamento assíncrono do hash da senha antes de enviar o formulário
            return RedirectToAction("Success");
        }

        return View(new_user); //or just view?
    }

    public IActionResult Success()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginModel login) 
    {
        var corresponding_user = context.SiteUsers.SingleOrDefault(u => u.username == login.username); //procura pelo usuário com o nome inserido

        if (corresponding_user == null)
        {
            ModelState.AddModelError("username", "Invalid username.");
            return View(login);
        }

        var comparison = hasher.VerifyHashedPassword(corresponding_user, corresponding_user.password, login.password); //compara a senha do usuário encontrado (já armazenada em hash) com a senha inserida (fazendo o hash dela)

        if (comparison == PasswordVerificationResult.Success) //se forem iguais
        {
            var claims = new List<Claim> //inicia sessão, usando Claims (reinvidicações) da conta
            {
                new Claim(ClaimTypes.NameIdentifier, corresponding_user.Id.ToString()),
                new Claim(ClaimTypes.Name, corresponding_user.username),
            };

            var identity = new ClaimsIdentity(claims, "LoggedUser"); //cria uma identidade para o usuário
            var principal = new ClaimsPrincipal(identity); //cria um usuário autenticado a partir da identidade criada anteriormente
            
            await HttpContext.SignInAsync("LoggedUser", principal); //cria um cookie seguro, criptografado e assinado com as claims para manter a sessão
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = User.FindFirst(ClaimTypes.Name)?.Value;

            //Console.WriteLine($"O usuário que autenticou foi: ID={userId}, Nome={username}");
            await HttpContext.SignInAsync("LoggedUser", principal, new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTime.UtcNow.AddDays(30) });
            //logout: await HttpContext.SignOutAsync("LoggedUser");
            
            return RedirectToAction("Index", "Home"); //retorna para a home, logado
        }

        ModelState.AddModelError("password", "Incorrect password for this username."); //senão, informa o erro e recarrega a página
        return View(login); 
    }

    public async Task<IActionResult> Logout(){
        await HttpContext.SignOutAsync("LoggedUser");
        return RedirectToAction("Index", "Home");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

