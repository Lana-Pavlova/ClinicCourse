using System;
using System.Collections.Generic;
using System.Text;

using System.Collections.ObjectModel;
using System.Windows;
using ClinicApp.Commands;
using ClinicLibrary.Events;
using ClinicLibrary.Models;
using ClinicLibrary.Services;

namespace ClinicApp.ViewModels;

/// <summary>Главная ViewModel окна. Связывает UI с библиотекой поликлиники.</summary>
public class MainViewModel : ViewModelBase
{
    private readonly PolyclinicLibrary _lib = new();

    // —— Коллекции для привязки ——
    public ObservableCollection<Doctor> Doctors { get; } = new();
    public ObservableCollection<Patient> Patients { get; } = new();
    public ObservableCollection<Appointment> Appointments { get; } = new();
    public Array AppointmentTypes { get; } = Enum.GetValues(typeof(AppointmentType));

    // —— Выбранные значения ——
    private Doctor? _selectedDoctor;
    public Doctor? SelectedDoctor
    {
        get => _selectedDoctor;
        set => SetProperty(ref _selectedDoctor, value);
    }

    private Patient? _selectedPatient;
    public Patient? SelectedPatient
    {
        get => _selectedPatient;
        set => SetProperty(ref _selectedPatient, value);
    }

    private Appointment? _selectedAppointment;
    public Appointment? SelectedAppointment
    {
        get => _selectedAppointment;
        set => SetProperty(ref _selectedAppointment, value);
    }

    private AppointmentType _selectedType = AppointmentType.Primary;
    public AppointmentType SelectedType
    {
        get => _selectedType;
        set => SetProperty(ref _selectedType, value);
    }

    private DateTime _selectedDate = DateTime.Today.AddDays(1);
    public DateTime SelectedDate
    {
        get => _selectedDate;
        set => SetProperty(ref _selectedDate, value);
    }

    private string _statusMessage = "Готово.";
    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    // —— Команды ——
    public RelayCommand BookCommand { get; }
    public RelayCommand ConfirmCommand { get; }
    public RelayCommand CancelCommand { get; }
    public RelayCommand RemindCommand { get; }

    public MainViewModel()
    {
        BookCommand = new RelayCommand(async _ => await BookAsync(),
            _ => SelectedDoctor != null && SelectedPatient != null);

        ConfirmCommand = new RelayCommand(async _ => await ConfirmAsync(),
            _ => SelectedAppointment != null);

        CancelCommand = new RelayCommand(async _ => await CancelAsync(),
            _ => SelectedAppointment != null);

        RemindCommand = new RelayCommand(async _ => await RemindAsync());

        // Подписка на событие напоминания из библиотеки
        _lib.ReminderDue += OnReminderDue;

        _ = InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        try
        {
            await _lib.InitializeAsync();
            await ReloadAsync();
            StatusMessage = "Данные загружены.";
        }
        catch (Exception ex)
        {
            StatusMessage = "Ошибка инициализации: " + ex.Message;
        }
    }

    private async Task ReloadAsync()
    {
        Doctors.Clear();
        foreach (var d in await _lib.GetDoctorsAsync()) Doctors.Add(d);

        Patients.Clear();
        foreach (var p in await _lib.GetPatientsAsync()) Patients.Add(p);

        Appointments.Clear();
        foreach (var a in await _lib.GetAppointmentsAsync()) Appointments.Add(a);

        // Автовыбор первого врача, если ничего не выбрано
        if (SelectedDoctor == null && Doctors.Count > 0)
            SelectedDoctor = Doctors[0];

        // Автовыбор первого пациента
        if (SelectedPatient == null && Patients.Count > 0)
            SelectedPatient = Patients[0];

        // Автовыбор даты: берём ближайшую дату первого слота выбранного врача
        if (SelectedDoctor?.Schedule.Count > 0)
        {
            var firstSlotDate = SelectedDoctor.Schedule.Min(s => s.Date);
            SelectedDate = firstSlotDate;
        }
    }

    private async Task BookAsync()
    {
        try
        {
            // Умное расписание: ищем подходящий слот у выбранного врача
            var slot = SelectedDoctor!.Schedule
                .FirstOrDefault(s => s.Date.Date == SelectedDate.Date
                                  && s.SlotType == SelectedType);

            if (slot == null)
            {
                StatusMessage = "❌ На выбранную дату нет слота нужного типа.";
                return;
            }

            var apt = await _lib.CreateAppointmentAsync(
                SelectedPatient!.Id, SelectedDoctor.Id, slot.Id, SelectedType);

            StatusMessage = $"✅ Запись #{apt.Id} создана.";
            await ReloadAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = "Ошибка записи: " + ex.Message;
        }
    }

    private async Task ConfirmAsync()
    {
        if (SelectedAppointment == null) return;
        await _lib.ConfirmAppointmentAsync(SelectedAppointment.Id);
        StatusMessage = $"✅ Запись #{SelectedAppointment.Id} подтверждена.";
        await ReloadAsync();
    }

    private async Task CancelAsync()
    {
        if (SelectedAppointment == null) return;
        await _lib.CancelAppointmentAsync(SelectedAppointment.Id, "Отменено пользователем");
        StatusMessage = $"❌ Запись #{SelectedAppointment.Id} отменена.";
        await ReloadAsync();
    }

    private async Task RemindAsync()
    {
        await _lib.SendRemindersForDateAsync(SelectedDate, ReminderChannel.InApp);
        StatusMessage = $"📨 Напоминания разосланы на {SelectedDate:dd.MM.yyyy}.";
    }

    /// <summary>Обработчик события из библиотеки — обновляем UI в потоке диспетчера.</summary>
    private void OnReminderDue(object? sender, ReminderEventArgs e)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            StatusMessage = $"⏰ Напоминание: {e.PatientName} → {e.DoctorName} " +
                            $"({e.AppointmentTime:dd.MM HH:mm})";
        });
    }
}