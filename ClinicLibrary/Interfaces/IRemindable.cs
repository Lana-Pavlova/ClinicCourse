using System;
using System.Collections.Generic;
using System.Text;
using ClinicLibrary.Events;
using ClinicLibrary.Models;

namespace ClinicLibrary.Interfaces;

/// <summary>Контракт объектов, поддерживающих напоминания и подтверждение визита.</summary>
public interface IRemindable
{
    event EventHandler<ReminderEventArgs> ReminderDue;
    void RaiseReminder(Appointment apt, ReminderChannel channel);
    void ConfirmVisit(int appointmentId, bool confirmed);
}