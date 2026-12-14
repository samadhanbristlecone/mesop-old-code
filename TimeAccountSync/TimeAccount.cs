// Decompiled with JetBrains decompiler
// Type: TimeAccountSync.TimeAccount
// Assembly: TimeAccountSync, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9A582090-8599-4AC8-AB9E-09305BDC8BCF
// Assembly location: D:\Bcone Projects\ESOP\Prod\TimeAccountSync.exe\TimeAccountSync.exe

using System;

namespace TimeAccountSync
{
  public class TimeAccount
  {
    public int ID { get; set; }

    public string TokenId { get; set; }

    public string ExternalCode { get; set; }

    public bool? Closed { get; set; }

    public string TimeAccountType { get; set; }

    public DateTime? BookingStartDate { get; set; }

    public DateTime? BookingEndDate { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? createdDateTime { get; set; }

    public DateTime? lastModifiedDateTime { get; set; }
  }
}
