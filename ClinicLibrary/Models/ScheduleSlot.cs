using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicLibrary.Models;

/// <summary>Слот расписания. Связан с Doctor агрегацией.</summary>
public class ScheduleSlot
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    /// <summary>Тип слота: первичный/повторный.</summary>
    public AppointmentType SlotType { get; set; }

    public Doctor? Doctor { get; set; }
}