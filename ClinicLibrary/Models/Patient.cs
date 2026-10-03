using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicLibrary.Models;

/// <summary>Пациент. Наследует Person.</summary>
public class Patient : Person
{
    public DateTime DateOfBirth { get; set; }
    public string Notes { get; set; } = string.Empty;

    public override string GetRoleDescription() => "Пациент";

    /// <summary>Перегрузка: возраст на текущую дату.</summary>
    public int GetAge() => DateTime.Today.Year - DateOfBirth.Year;

    /// <summary>Перегрузка: возраст на указанный год.</summary>
    public string GetAge(int atYear) => $"Возраст в {atYear} г.: {atYear - DateOfBirth.Year}";
}