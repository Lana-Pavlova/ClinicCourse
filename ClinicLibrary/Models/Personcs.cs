using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicLibrary.Models;

/// <summary>Абстрактный базовый класс человека. Содержит общие поля.</summary>
public abstract class Person
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    /// <summary>Возвращает краткое описание роли. Переопределяется потомками.</summary>
    public abstract string GetRoleDescription();

    /// <summary>Краткая контактная информация (полиморфный метод).</summary>
    public virtual string GetContactSummary()
        => $"{FullName} | Тел: {Phone} | Email: {Email}";

    public override string ToString() => GetContactSummary();
}