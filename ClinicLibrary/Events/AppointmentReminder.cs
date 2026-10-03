using System;
using System.Collections.Generic;
using System.Text;
using ClinicLibrary.Interfaces;
using ClinicLibrary.Models;

namespace ClinicLibrary.Events;

/// <summary>Напоминатель. Реализует IRemindable.</summary>
public class AppointmentReminder : IRemindable
{
    /// <summary>Событие срабатывания напоминания.</summary>
    public event EventHandler<ReminderEventArgs>? ReminderDue;

    private readonly Dictionary<int, bool> _confirmations = new();

    /// <summary>Инициирует напоминание.</summary>
    public virtual void RaiseReminder(Appointment apt, ReminderChannel channel)
    {
        var args = new ReminderEventArgs
        {
            AppointmentId = apt.Id,
            PatientName = apt.Patient?.FullName ?? "—",
            DoctorName = apt.Doctor?.FullName ?? "—",
            AppointmentTime = apt.Slot?.Date.Add(apt.Slot?.StartTime ?? TimeSpan.Zero) ?? DateTime.Now,
            Channel = channel
        };
        OnReminderDue(args);
    }

    /// <summary>Защищённый метод публикации — позволяет наследникам управлять событием.</summary>
    protected virtual void OnReminderDue(ReminderEventArgs e)
        => ReminderDue?.Invoke(this, e);

    /// <summary>Пациент подтверждает или отклоняет визит.</summary>
    public void ConfirmVisit(int appointmentId, bool confirmed)
    {
        _confirmations[appointmentId] = confirmed;
    }

    public bool IsConfirmed(int appointmentId)
        => _confirmations.TryGetValue(appointmentId, out var c) && c;
}