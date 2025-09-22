using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using dotnet_mvc.Models;

namespace dotnet_mvc.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    private readonly MvcDbContext _context;

    public HomeController(ILogger<HomeController> logger, MvcDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Companies()
    {
        var allCompanies = _context.Companies.ToList();
        return View(allCompanies);
    }

    public IActionResult CreateEditCompany()
    {
        return View();
    }

    public IActionResult CreateEditCompanyPost(Company model)
    {
        _context.Companies.Add(model);
        _context.SaveChanges();

        return RedirectToAction("Companies");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
