using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using WebFenixActiveDirectory2026.Models;
using WebFenixActiveDirectory2026.Services;
using Microsoft.Extensions.Options;



namespace WebFenixActiveDirectory2026.Controllers;


public class HomeController : Controller
{

    private readonly ILdapService _ldapService;
    private readonly IConfiguration _config;

    private readonly ILdapSettingsService _ldapSettingsService;

    public HomeController(ILdapService ldap, IConfiguration config, ILdapSettingsService service)
    {
        _ldapService = ldap;
        _config = config;
        _ldapSettingsService = service;
    }


    public IActionResult LogIn()
    {
        return View();
    }


    [HttpPost]
    public IActionResult LogIn(LoginModel model)
    {
        if (_ldapService.Authenticate(model.Username, model.Password))
        {
            HttpContext.Session.SetString("User", model.Username);
            HttpContext.Session.SetString("Password", model.Password);

            return RedirectToAction("Index");


        }

        ViewBag.Error = "Login failed";
        return View();


    }

    [AdAuthorize]
    [HttpPost]
    public IActionResult Users(string filter)
    {

        var userName = HttpContext.Session.GetString("User");
        var passWord = HttpContext.Session.GetString("Password");

        var users = _ldapService.SearchUsers(filter, userName, passWord);

        users = users
                    .OrderBy(x => x.DisplayName)
                    .ToList();


        return View(users);
    }



    public IActionResult Index()
    {

        return View();
    }


    [AdAuthorize]
    public IActionResult Users()
    {


        return View();
    }


    [AdAuthorize]
    public IActionResult Computers()
    {

        return View();
    }

    [AdAuthorize]
    [HttpPost]
    public IActionResult Computers(string filter)
    {

        var userName = HttpContext.Session.GetString("User");
        var passWord = HttpContext.Session.GetString("Password");

        var computers = _ldapService.SearchComputers(filter, userName, passWord);

        computers = computers
            .OrderBy(x => x.Name)
            .ToList();

        return View(computers);
    }


    [AdAuthorize]
    public IActionResult UsersDisconnected()
    {
        return View();
    }

    [AdAuthorize]
    public IActionResult ComputersDisconnected()
    {
        return View();
    }

    [HttpGet]
    [AdAuthorize]
    public IActionResult Settings()
    {
        var model = _ldapSettingsService.Get();
        return View(model);
    }

    [HttpPost]
    [AdAuthorize]
    public IActionResult Settings(LdapSettings model)
    {

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _ldapSettingsService.Save(model);
        return RedirectToAction("Settings");
    }


    public IActionResult LogOut()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index");
    }


}
