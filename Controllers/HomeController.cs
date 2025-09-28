using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using dotnet_mvc.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Reflection;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SQLitePCL;
using System.Text.RegularExpressions;

namespace dotnet_mvc.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    private readonly MvcDbContext _context;

    private readonly IWebHostEnvironment _webHost;

    public string emailRegex = """(?:[a-z0-9!#$%&'*+\x2f=?^_`\x7b-\x7d~\x2d]+(?:\.[a-z0-9!#$%&'*+\x2f=?^_`\x7b-\x7d~\x2d]+)*|"(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21\x23-\x5b\x5d-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])*")@(?:(?:[a-z0-9](?:[a-z0-9\x2d]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9\x2d]*[a-z0-9])?|\[(?:(?:(2(5[0-5]|[0-4][0-9])|1[0-9][0-9]|[1-9]?[0-9]))\.){3}(?:(2(5[0-5]|[0-4][0-9])|1[0-9][0-9]|[1-9]?[0-9])|[a-z0-9\x2d]*[a-z0-9]:(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21-\x5a\x53-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])+)\])""";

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
        // Check company params are valid

        if (model.Name == null)
        {
            TempData["Error"] = "Company name is required";
            return RedirectToAction("CreateEditCompany");
        }

        if (!(model.Email == null) && !Regex.IsMatch(model.Email, emailRegex))
        {
            TempData["Error"] = "Invalid email address";
            return RedirectToAction("CreateEditCompany");
        }

        // Image upload handling

            if (Logo != null)
            {
                // Validate image

                await using (var validationStream = Logo.OpenReadStream())
                {
                    try
                    {
                        using var image = await Image.LoadAsync(validationStream);

                        if (image.Width < 100 || image.Height < 100)
                        {
                            TempData["Error"] = "Image dimensions must be at least 100x100";
                            return RedirectToAction("CreateEditCompany");
                        }
                    }
                    catch
                    {
                        TempData["Error"] = "Failed reading image file";
                        return RedirectToAction("CreateEditCompany");
                    }
                }

                // Save file to server

                string uploadsFolder = Path.Combine(_webHost.WebRootPath, "uploads");

                // Make directory if not exists
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Generate file path
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Logo.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                await using var stream = new FileStream(filePath, FileMode.Create);


                await Logo.CopyToAsync(stream);


                model.ImagePath = "/uploads/" + fileName;
            }


        // Save model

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
        var allEmployees = _context.Employees.Include("Company").ToList();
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
        // Validation
        if (model.FirstName == null)
        {
            TempData["Error"] = "First name is required";
            return RedirectToAction("CreateEditEmployee");
        }
        if (model.LastName == null)
        {
            TempData["Error"] = "Last name is required";
            return RedirectToAction("CreateEditEmployee");
        }
        if (!(model.Email == null) && !Regex.IsMatch(model.Email, emailRegex))
        {
            TempData["Error"] = "Invalid email address";
            return RedirectToAction("CreateEditEmployee");
        }
        if (model.CompanyId == 0)
        {
            TempData["Error"] = "You must select a company";
            return RedirectToAction("CreateEditEmployee");
        }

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
