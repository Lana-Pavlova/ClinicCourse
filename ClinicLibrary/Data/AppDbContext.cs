using System;
using System.Collections.Generic;
using System.Text;

using ClinicLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicLibrary.Data;

/// <summary>Контекст базы данных EF Core. SQL Server LocalDB.</summary>
public class AppDbContext : DbContext
{
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<ScheduleSlot> ScheduleSlots => Set<ScheduleSlot>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    //protected override void OnConfiguring(DbContextOptionsBuilder options)
    //{
    //    // LocalDB устанавливается вместе с Visual Studio
    //    options.UseSqlServer(
    //        @"Server=(localdb)\mssqllocaldb;Database=ClinicDb;Trusted_Connection=true;TrustServerCertificate=true;");
    //}
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(
            @"Server=(localdb)\mssqllocaldb;Database=ClinicDb;Trusted_Connection=true;TrustServerCertificate=true;",
            sqlOptions => sqlOptions.EnableRetryOnFailure(  // <-- Эта строка
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorNumbersToAdd: null));
    }
    protected override void OnModelCreating(ModelBuilder model)
    {
        // —— Композиция: Patient входит в Appointment, каскадное удаление ——
        model.Entity<Appointment>()
            .HasOne(a => a.Patient)
            .WithMany()
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        // —— Ассоциация: Doctor существует независимо, каскад запрещён ——
        model.Entity<Appointment>()
            .HasOne(a => a.Doctor)
            .WithMany()
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        // —— Агрегация: слот существует отдельно ——
        model.Entity<ScheduleSlot>()
            .HasOne(s => s.Doctor)
            .WithMany(d => d.Schedule)
            .HasForeignKey(s => s.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        SeedData(model);
    }

    private static void SeedData(ModelBuilder model)
    {
        model.Entity<Doctor>().HasData(
            new Doctor
            {
                Id = 1,
                FullName = "Иванов И.И.",
                Specialization = "Терапевт",
                Phone = "+7-900-111-22-33",
                Email = "ivanov@clinic.ru",
                DefaultDurationMin = 20
            },
            new Doctor
            {
                Id = 2,
                FullName = "Петрова А.С.",
                Specialization = "Кардиолог",
                Phone = "+7-900-444-55-66",
                Email = "petrova@clinic.ru",
                DefaultDurationMin = 30
            },
            new Doctor
            {
                Id = 3,
                FullName = "Сидоров В.П.",
                Specialization = "Невролог",
                Phone = "+7-900-777-88-99",
                Email = "sidorov@clinic.ru",
                DefaultDurationMin = 40
            }
        );

        model.Entity<Patient>().HasData(
            new Patient
            {
                Id = 1,
                FullName = "Смирнов А.А.",
                Phone = "+7-911-000-11-22",
                Email = "smirnov@mail.ru",
                DateOfBirth = new DateTime(1985, 3, 12)
            },
            new Patient
            {
                Id = 2,
                FullName = "Кузнецова М.В.",
                Phone = "+7-911-333-44-55",
                Email = "kuznetsova@mail.ru",
                DateOfBirth = new DateTime(1992, 7, 25)
            }
        );        
    }
}