using System;
using System.Collections.Generic;
using System.Text;
using ClinicLibrary.Models;

namespace ClinicLibrary.Events;

/// <summary>Аргументы события напоминания.</summary>
public class ReminderEventArgs : EventArgs
{
    public int AppointmentId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public DateTime AppointmentTime { get; set; }
    public ReminderChannel Channel { get; set; }
    public bool IsConfirmed { get; set; }
}