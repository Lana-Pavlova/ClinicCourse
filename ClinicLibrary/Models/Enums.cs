using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicLibrary.Models;

/// <summary>Тип приёма: первичный или повторный.</summary>
public enum AppointmentType { Primary = 0, FollowUp = 1 }

/// <summary>Статус записи на приём.</summary>
public enum AppointmentStatus { Pending, Confirmed, Cancelled, Completed }

/// <summary>Канал доставки напоминания.</summary>
public enum ReminderChannel { InApp = 0, Email = 1, Sms = 2 }