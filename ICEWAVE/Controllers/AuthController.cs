using ICEWAVE.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ICEWAVE.Controllers;

public class AuthController : Controller
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;

    public AuthController(
        UserManager<User> userManager,
        SignInManager<User> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

[HttpPost]
public async Task<IActionResult> Register(
    string nome,
    string email,
    string senha)
{
    try
    {
        User user = new User
        {
            Nome = nome,
            UserName = email,
            Email = email
        };

        var result = await _userManager.CreateAsync(user, senha);

        if(result.Succeeded)
        {
            return Content("USUARIO CRIADO");
        }

        string erros = "";

        foreach(var erro in result.Errors)
        {
            erros += erro.Description + "\n";
        }

        return Content(erros);
    }
    catch(Exception ex)
    {
        return Content(ex.Message);
    }
}



    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(
        string email,
        string senha)
    {
        var result = await _signInManager.PasswordSignInAsync(
            email,
            senha,
            false,
            false);

        if(result.Succeeded)
        {
            return RedirectToAction(
                "Usuarios",
                "Admin");
        }

        return Content("Login inválido");
    }
}

