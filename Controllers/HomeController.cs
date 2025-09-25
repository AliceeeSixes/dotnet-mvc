using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using dotnet_mvc.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace dotnet_mvc.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    private readonly MvcDbContext _context;

    private readonly IWebHostEnvironment _webHost;

    public HomeController(ILogger<HomeController> logger, MvcDbContext context, IWebHostEnvironment webHost)
    {
        _logger = logger;
        _context = context;
        _webHost = webHost;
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

    public async Task<IActionResult> CreateEditCompanyPost(Company model, IFormFile Logo)
    {
        Console.WriteLine("test");
        Console.WriteLine(model);
        Console.WriteLine(Logo);

        ModelState.Remove("Id");
        if (!ModelState.IsValid)
        {
            foreach (var entry in ModelState)
            {
                foreach (var error in entry.Value.Errors)
                {
                    Console.WriteLine($"❌ Field: {entry.Key}, Error: {error.ErrorMessage}");
                }
            }
        }

        if (Logo != null)
        {
            string uploadsFolder = Path.Combine(_webHost.WebRootPath, "uploads");
            // Make directory if not exists
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // Generate file path
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Logo.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await Logo.CopyToAsync(stream);
            }

            model.ImagePath = "/uploads/" + fileName;
        }


        if (model.Id == 0)
            {
                _context.Companies.Add(model);
            }
            else
            {
                _context.Companies.Update(model);
            }
        
        await _context.SaveChangesAsync();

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
        var companies = _context.Companies.ToList();
        ViewBag.Companies = companies;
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
