// Decompiled with JetBrains decompiler
// Type: TimeAccountSync.TimeAccountDetail
// Assembly: TimeAccountSync, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9A582090-8599-4AC8-AB9E-09305BDC8BCF
// Assembly location: D:\Bcone Projects\ESOP\Prod\TimeAccountSync.exe\TimeAccountSync.exe

using System;

namespace TimeAccountSync
{
  public class TimeAccountDetail
  {
    public int ID { get; set; }

    public string TimeAccountExternalCode { get; set; }

    public string ExternalCode { get; set; }

    public string AccrualPeriodId { get; set; }

    public DateTime? BookingDate { get; set; }

    public string BookingAmount { get; set; }

    public string EmployeeTime { get; set; }

    public string BookingUnit { get; set; }

    public string ReferenceObject { get; set; }

    public string BookingType { get; set; }

    public string Advanced { get; set; }

    public string ChangeCalendar { get; set; }

    public string PayoutAccrualSeparated { get; set; }

    public string CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
  }
}
