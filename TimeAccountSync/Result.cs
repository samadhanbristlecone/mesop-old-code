// Decompiled with JetBrains decompiler
// Type: TimeAccountSync.Result
// Assembly: TimeAccountSync, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9A582090-8599-4AC8-AB9E-09305BDC8BCF
// Assembly location: D:\Bcone Projects\ESOP\Prod\TimeAccountSync.exe\TimeAccountSync.exe

using System;

namespace TimeAccountSync
{
  public class Result
  {
    public __Metadata __metadata { get; set; }

    public string externalCode { get; set; }

    public DateTime startDate { get; set; }

    public string userId { get; set; }

    public DateTime bookingEndDate { get; set; }

    public string accountType { get; set; }

    public bool accountClosed { get; set; }

    public DateTime endDate { get; set; }

    public DateTime bookingStartDate { get; set; }

    public DateTime createdDateTime { get; set; }

    public DateTime lastModifiedDateTime { get; set; }
  }
}
