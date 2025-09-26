using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_mvc.Models;

public class Company
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string? Email { get; set; }

    public string? Website { get; set; }

    public ICollection<Employee>? Employees { get; set; }

    public string? ImagePath { get; set; }

}
