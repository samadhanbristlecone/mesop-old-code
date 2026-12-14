// Decompiled with JetBrains decompiler
// Type: TimeAccountDetailSync.Result
// Assembly: TimeAccountSync, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9A582090-8599-4AC8-AB9E-09305BDC8BCF
// Assembly location: D:\Bcone Projects\ESOP\Prod\TimeAccountSync.exe\TimeAccountSync.exe

using System;

namespace TimeAccountDetailSync
{
  public class Result
  {
    public __Metadata __metadata { get; set; }

    public string TimeAccount_externalCode { get; set; }

    public string externalCode { get; set; }

    public string accrualPeriodId { get; set; }

    public DateTime? bookingDate { get; set; }

    public string bookingAmount { get; set; }

    public string employeeTime { get; set; }

    public string bookingUnit { get; set; }

    public string referenceObject { get; set; }

    public string bookingType { get; set; }

    public string advanced { get; set; }

    public string changeCalendar { get; set; }

    public string payoutAccrualSeparated { get; set; }
  }
}
