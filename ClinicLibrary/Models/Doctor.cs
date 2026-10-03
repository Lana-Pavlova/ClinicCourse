using System;
using System.Collections.Generic;
using System.Text;
using ClinicLibrary.Interfaces;

namespace ClinicLibrary.Models;

/// <summary>Врач. Наследует Person, реализует IBookable.</summary>
public class Doctor : Person, IBookable
{
    public string Specialization { get; set; } = string.Empty;
    public int DefaultDurationMin { get; set; } = 30;
    public bool IsActive { get; set; } = true;

    // Агрегация: расписание врача (слоты существуют самостоятельно)
    public List<ScheduleSlot> Schedule { get; set; } = new();

    public override string GetRoleDescription() => "Врач-специалист";

    /// <summary>Переопределение: добавляем специализацию к контактам.</summary>
    public override string GetContactSummary()
        => $"[{Specialization}] {base.GetContactSummary()}";

    public bool IsAvailable(DateTime start, int durationMin)
    {
        var end = start.AddMinutes(durationMin);
        return Schedule.All(s =>
            s.Date.Date != start.Date ||
            s.EndTime <= start.TimeOfDay ||
            s.StartTime >= end.TimeOfDay);
    }

    public void Book(Appointment apt) { /* выполняется на уровне библиотеки */ }

    public void Cancel(int appointmentId, string reason) { /* на уровне библиотеки */ }
}