using System;
using System.Collections.Generic;
using System.Text;
using ClinicLibrary.Events;
using ClinicLibrary.Models;

namespace ClinicLibrary.Interfaces;

/// <summary>Контракт объектов, которые могут быть записаны на приём.</summary>
public interface IBookable
{
    int Id { get; }
    bool IsAvailable(DateTime start, int durationMin);
    void Book(Appointment apt);
    void Cancel(int appointmentId, string reason);
}