using System;
using System.Collections.Generic;
using System.Text;
using ClinicLibrary.Data;
using ClinicLibrary.Events;
using ClinicLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicLibrary.Services;

/// <summary>Фасад библиотеки поликлиники. Единая точка входа для приложения.</summary>
public class PolyclinicLibrary
{
    private readonly AppDbContext _db;
    private readonly AppointmentReminder _reminder;

    public event EventHandler<ReminderEventArgs>? ReminderDue
    {
        add => _reminder.ReminderDue += value;
        remove => _reminder.ReminderDue -= value;
    }

    public PolyclinicLibrary()
    {
        _db = new AppDbContext();
        _reminder = new AppointmentReminder();
    }

    public async Task InitializeAsync()
    {
        await _db.Database.EnsureCreatedAsync();

        // Если слотов нет — сгенерируем на 7 дней вперёд от сегодняшней даты
        if (!await _db.ScheduleSlots.AnyAsync())
        {
            var doctors = await _db.Doctors.ToListAsync();
            var today = DateTime.Today;

            foreach (var doc in doctors)
            {
                for (int day = 1; day <= 7; day++)
                {
                    var date = today.AddDays(day);

                    // Утро — первичный приём
                    _db.ScheduleSlots.Add(new ScheduleSlot
                    {
                        DoctorId = doc.Id,
                        Date = date,
                        StartTime = TimeSpan.FromHours(9),
                        EndTime = TimeSpan.FromHours(12),
                        SlotType = AppointmentType.Primary
                    });

                    // Вечер — повторный приём
                    _db.ScheduleSlots.Add(new ScheduleSlot
                    {
                        DoctorId = doc.Id,
                        Date = date,
                        StartTime = TimeSpan.FromHours(14),
                        EndTime = TimeSpan.FromHours(17),
                        SlotType = AppointmentType.FollowUp
                    });
                }
            }

            await _db.SaveChangesAsync();
        }
    }

    // —— Врачи ——

    public async Task<List<Doctor>> GetDoctorsAsync()
        => await _db.Doctors.Include(d => d.Schedule).ToListAsync();

    /// <summary>Умное расписание: подбор врача по специализации, дате и типу приёма.</summary>
    public async Task<Doctor?> FindAvailableDoctorAsync(string specialization,
        DateTime date, AppointmentType type)
    {
        return await _db.Doctors
            .Include(d => d.Schedule)
            .Where(d => d.IsActive && d.Specialization.Contains(specialization))
            .FirstOrDefaultAsync(d => d.Schedule.Any(s =>
                s.Date.Date == date.Date && s.SlotType == type));
    }

    // —— Пациенты ——

    public async Task<List<Patient>> GetPatientsAsync()
        => await _db.Patients.ToListAsync();

    // —— Записи ——

    public async Task<Appointment> CreateAppointmentAsync(int patientId, int doctorId,
        int slotId, AppointmentType type)
    {
        var apt = new Appointment
        {
            PatientId = patientId,
            DoctorId = doctorId,
            SlotId = slotId,
            Type = type,
            Status = AppointmentStatus.Pending
        };
        _db.Appointments.Add(apt);
        await _db.SaveChangesAsync();
        return apt;
    }

    public async Task<List<Appointment>> GetAppointmentsAsync()
        => await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.Slot)
            .ToListAsync();

    public async Task ConfirmAppointmentAsync(int appointmentId)
    {
        var apt = await _db.Appointments.FindAsync(appointmentId);
        if (apt == null) return;
        apt.Status = AppointmentStatus.Confirmed;
        apt.ConfirmedAt = DateTime.Now;
        _reminder.ConfirmVisit(appointmentId, true);
        await _db.SaveChangesAsync();
    }

    public async Task CancelAppointmentAsync(int appointmentId, string reason)
    {
        var apt = await _db.Appointments.FindAsync(appointmentId);
        if (apt == null) return;
        apt.Status = AppointmentStatus.Cancelled;
        apt.Cancel(appointmentId, reason);
        await _db.SaveChangesAsync();
    }

    // —— Напоминания ——

    /// <summary>Массовая рассылка напоминаний на указанную дату.</summary>
    public async Task SendRemindersForDateAsync(DateTime date, ReminderChannel channel)
    {
        var apts = await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.Slot)
            .Where(a => a.Slot!.Date.Date == date.Date
                     && a.Status == AppointmentStatus.Pending)
            .ToListAsync();

        foreach (var apt in apts)
            _reminder.RaiseReminder(apt, channel);
    }

    public bool IsVisitConfirmed(int appointmentId)
        => _reminder.IsConfirmed(appointmentId);
}