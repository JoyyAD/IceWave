using ICEWAVE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ICEWAVE.Controllers;

public class AdminController : Controller
{
    private readonly UserManager<User> _userManager;

    public AdminController(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public IActionResult Usuarios()
    {
        var usuarios = _userManager.Users.ToList();

        return View(usuarios);
    }
}

