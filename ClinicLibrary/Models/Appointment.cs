using ClinicLibrary.Interfaces;

namespace ClinicLibrary.Models;

/// <summary>Запись на приём. С Patient — композиция.</summary>
public class Appointment : IBookable
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public int SlotId { get; set; }

    public AppointmentType Type { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? ConfirmedAt { get; set; }

    // Композиция: запись хранит ссылку на пациента
    public Patient Patient { get; set; } = null!;

    // Ассоциация: врач существует независимо
    public Doctor Doctor { get; set; } = null!;

    public ScheduleSlot Slot { get; set; } = null!;

    public bool IsAvailable(DateTime start, int durationMin) => true;

    public void Book(Appointment apt) { /* обработка в библиотеке */ }

    public void Cancel(int appointmentId, string reason)
    {
        Status = AppointmentStatus.Cancelled;
        Console.WriteLine($"Запись #{appointmentId} отменена. Причина: {reason}");
    }
}