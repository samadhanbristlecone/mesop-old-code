// Decompiled with JetBrains decompiler
// Type: TimeAccountSync.WebClientWithTimeout
// Assembly: TimeAccountSync, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9A582090-8599-4AC8-AB9E-09305BDC8BCF
// Assembly location: D:\Bcone Projects\ESOP\Prod\TimeAccountSync.exe\TimeAccountSync.exe

using System;
using System.Net;

namespace TimeAccountSync
{
  internal class WebClientWithTimeout : WebClient
  {
    protected override WebRequest GetWebRequest(Uri address)
    {
      WebRequest webRequest = base.GetWebRequest(address);
      webRequest.Timeout = 36000000;
      return webRequest;
    }
  }
}
