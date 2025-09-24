using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using dotnet_mvc.Models;
using Microsoft.EntityFrameworkCore;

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

    // Companies
    public IActionResult Companies()
    {
        var allCompanies = _context.Companies.ToList();
        return View(allCompanies);
    }

    public IActionResult CreateEditCompany(int? id)
    {
        if (id != null)
        {
            var companyInDb = _context.Companies.Where(company => company.Id == id).FirstOrDefault();
            return View(companyInDb);
        }


        return View();
    }

    public IActionResult CreateEditCompanyPost(Company model)
    {
        if (model.Id == 0)
        {
            _context.Companies.Add(model);
        }
        else
        {
            _context.Companies.Update(model);
        }
        
        _context.SaveChanges();

        return RedirectToAction("Companies");
    }

    public IActionResult DeleteCompany(int id)
    {
        var companyInDb = _context.Companies.Where(company => company.Id == id).FirstOrDefault();
        _context.Companies.Remove(companyInDb);
        _context.SaveChanges();
        return RedirectToAction("Companies");
    }

    public IActionResult ShowCompany(int id)
    {
        var companyInDb = _context.Companies.Where(company => company.Id == id).Include("Employees").FirstOrDefault();
        return View(companyInDb);
    }

    // Employees
    public IActionResult Employees()
    {
        var allEmployees = _context.Employees.ToList();
        return View(allEmployees);
    }

    public IActionResult CreateEditEmployee(int? id)
    {
        if (id != null)
        {
            var employeeInDb = _context.Employees.Where(employee => employee.Id == id).FirstOrDefault();
            return View(employeeInDb);
        }


        return View();
    }

    public IActionResult CreateEditEmployeePost(Employee model)
    {
        
        if (model.Id == 0)
        {

            _context.Employees.Add(model);
        }
        else
        {
            _context.Employees.Update(model);
        }
        
        _context.SaveChanges();

        return RedirectToAction("Employees");
    }

    public IActionResult DeleteEmployee(int id)
    {
        var employeeInDb = _context.Employees.Where(employee => employee.Id == id).FirstOrDefault();
        _context.Employees.Remove(employeeInDb);
        _context.SaveChanges();
        return RedirectToAction("Employees");
    }

    public IActionResult ShowEmployee(int id)
    {
        var employeeInDb = _context.Employees.Where(employee => employee.Id == id).Include("Company").FirstOrDefault();
        Console.WriteLine(employeeInDb);
        return View(employeeInDb);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
