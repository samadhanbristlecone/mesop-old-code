// Decompiled with JetBrains decompiler
// Type: TimeAccountSync.Program
// Assembly: TimeAccountSync, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9A582090-8599-4AC8-AB9E-09305BDC8BCF
// Assembly location: D:\Bcone Projects\ESOP\Prod\TimeAccountSync.exe\TimeAccountSync.exe

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using TimeAccountDetailSync;

namespace TimeAccountSync
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            MFSSEConnectEntities db = new MFSSEConnectEntities();
            //db.Database.ExecuteSqlCommand("sp_TruncateSAPEmpMaster");
            //Program.GetESOPEmpData("https://emss.mahindra.com/sap/bc/zzhr_pf_esop_n?COMP-CODE=1001", 1);
            //Program.GetESOPEmpData("https://emss.mahindra.com/sap/bc/zzhr_pf_esop_n?COMP-CODE=1019", 2);
            //Program.GetESOPEmpData("https://emss.mahindra.com/sap/bc/zzhr_pf_esop_n?COMP-CODE=1020", 3);
            //Program.GetESOPEmpData("https://emss.mahindra.com/sap/bc/zzhr_pf_esop_n?COMP-CODE=1021", 4);
            //Program.GetESOPEmpData("https://emss.mahindra.com/sap/bc/zzhr_pf_esop_n?COMP-CODE=1024", 5);
            //Program.GetESOPEmpData("https://emss.mahindra.com/sap/bc/zzhr_pf_esop_n?COMP-CODE=1071", 6);
            //Program.GetESOPEmpData("https://emss.mahindra.com/sap/bc/zzhr_pf_esop_n?COMP-CODE=1022", 7);
            //Program.GetESOPEmpData("https://emss.mahindra.com/sap/bc/zzhr_pf_esop_n?COMP-CODE=1027", 8);
            //Program.GetESOPEmpData("https://emss.mahindra.com/sap/bc/zzhr_pf_esop_n?COMP-CODE=1037", 9);
            //Program.GetESOPEmpData("https://emss.mahindra.com/sap/bc/zzhr_pf_esop_n?COMP-CODE=1046", 10);
            //Program.GetESOPEmpData("https://emss.mahindra.com/sap/bc/zzhr_pf_esop_n?COMP-CODE=1049", 11);
            //Program.GetESOPEmpData("https://emss.mahindra.com/sap/bc/zzhr_pf_esop_n?COMP-CODE=1066", 12);
            //Program.GetESOPEmpData("https://emss.mahindra.com/sap/bc/zzhr_pf_esop_n?COMP-CODE=1068", 13);
            //Program.GetESOPEmpData("https://emss.mahindra.com/sap/bc/zzhr_pf_esop_n?COMP-CODE=1070", 14);
            Program.GetESOPEmpData("https://emss.mahindra.com/sap/bc/zzhr_pf_esop_n?COMP-CODE=1045", 57);
            //db.Database.CommandTimeout = 144000;
            //db.Database.ExecuteSqlCommand("sp_SAPEmpMasterAction");
            Console.ReadKey();
        }

        public static void GetESOPEmpData(string url, int entity_)
        {
            try
            {
                Console.WriteLine("Started for " + url);
                Console.WriteLine("Time " + DateTime.Now.ToString());
                MFSSEConnectEntities esopdbEntities = new MFSSEConnectEntities();
                WebClient webClient = (WebClient)new WebClientWithTimeout();
                string str = webClient.DownloadString(url);
                webClient.Dispose();
                List<ESOPEmp> esopEmpList = JsonConvert.DeserializeObject<List<ESOPEmp>>(str);
                int tcount = esopEmpList.Count;
                int count = 0;
                foreach (ESOPEmp esopEmp in esopEmpList)
                {
                    count++;
                    Database database = esopdbEntities.Database;
                    object[] objArray = new object[38];
                    objArray[0] = (object)new SqlParameter("FirstName", (object)Program.DbNullable(esopEmp.vorna));
                    objArray[1] = (object)new SqlParameter("MiddleName", (object)Program.DbNullable(esopEmp.zzmnm));
                    objArray[2] = (object)new SqlParameter("LastName", (object)Program.DbNullable(esopEmp.nachn));
                    int pernr = esopEmp.pernr;
                    objArray[3] = (object)new SqlParameter("EmpID", (object)Program.DbNullable(pernr.ToString()));
                    objArray[4] = (object)new SqlParameter("Designation", (object)Program.DbNullable(esopEmp.plstx));
                    DateTime? date = Program.ToDate(esopEmp.doj);
                    objArray[5] = (object)new SqlParameter("DOJ", (object)(date.HasValue ? (SqlDateTime)date.GetValueOrDefault() : SqlDateTime.Null));
                    objArray[6] = (object)new SqlParameter("EmployeeSubgroup", (object)Program.DbNullable(esopEmp.ptext));
                    objArray[7] = (object)new SqlParameter("CountryOfBirth", (object)Program.DbNullable(esopEmp.gblnd));
                    objArray[8] = (object)new SqlParameter("MaritalStatus_", (object)Program.DbNullable(esopEmp.ftext));
                    objArray[9] = (object)new SqlParameter("EmploymentStatus", (object)Program.DbNullable(esopEmp.status));
                    date = Program.ToDate(esopEmp.sepDate);
                    objArray[10] = (object)new SqlParameter("DOSeperation", (object)(date.HasValue ? (SqlDateTime)date.GetValueOrDefault() : SqlDateTime.Null));
                    objArray[11] = (object)new SqlParameter("ReasonOfTerminate", (object)Program.DbNullable(esopEmp.mgtxt));
                    objArray[12] = (object)new SqlParameter("Entity", (object)entity_);
                    objArray[13] = (object)new SqlParameter("OrganizationalUnitText", (object)Program.DbNullable(esopEmp.orgtx));
                    date = Program.ToDate(esopEmp.lwd);
                    objArray[14] = (object)new SqlParameter("LWD", (object)(date.HasValue ? (SqlDateTime)date.GetValueOrDefault() : SqlDateTime.Null));
                    objArray[15] = (object)new SqlParameter("CostCenterName", (object)Program.DbNullable(esopEmp.ltext));
                    objArray[16] = (object)new SqlParameter("PersonnelArea", (object)Program.DbNullable(esopEmp.werks));
                    objArray[17] = (object)new SqlParameter("PersonnelSubarea", (object)Program.DbNullable(esopEmp.btext));
                    objArray[18] = (object)new SqlParameter("ContactNo", (object)Program.DbNullable(esopEmp.contNo));
                    objArray[19] = (object)new SqlParameter("OfficialEmailID", (object)Program.DbNullable(esopEmp.offEmail));
                    objArray[20] = (object)new SqlParameter("AlternateMobile", (object)Program.DbNullable(esopEmp.altMob));
                    objArray[21] = (object)new SqlParameter("EmailID", (object)Program.DbNullable(esopEmp.email));
                    objArray[22] = (object)new SqlParameter("PANno", (object)Program.DbNullable(esopEmp.panno));
                    objArray[23] = (object)new SqlParameter("PermanentAddress", (object)Program.DbNullable(esopEmp.permAdd));
                    objArray[24] = (object)new SqlParameter("CommunicationAddress", (object)Program.DbNullable(esopEmp.commAdd));
                    objArray[25] = (object)new SqlParameter("CountryName", (object)Program.DbNullable(esopEmp.land1));
                    objArray[26] = (object)new SqlParameter("SpouseName", (object)Program.DbNullable(esopEmp.sname));
                    objArray[27] = (object)new SqlParameter("FatherName", (object)Program.DbNullable(esopEmp.fname));
                    objArray[28] = (object)new SqlParameter("InsiderEmployee", (object)Program.DbNullable(esopEmp.iemp));
                    objArray[29] = (object)new SqlParameter("SBUName", (object)Program.DbNullable(esopEmp.sbu));
                    objArray[30] = (object)new SqlParameter("TaxSlab", (object)Program.DbNullable(esopEmp.taxslab.Trim()));
                    objArray[31] = (object)new SqlParameter("EntitySAP", (object)Program.DbNullable(esopEmp.butxt));
                    objArray[32] = (object)new SqlParameter("CostCenterCode", (object)Program.DbNullable(esopEmp.kostl));
                    objArray[33] = (object)new SqlParameter("LocationName", (object)Program.DbNullable(esopEmp.landx50));
                    if(esopEmp.taxincom!=null)
                    {
                        objArray[34] = (object)new SqlParameter("TaxableIncome", (object)Program.DbNullable(esopEmp.taxincom.Trim()));
                    }
                    else
                    {
                        objArray[34] = (object)new SqlParameter("TaxableIncome", (object)SqlString.Null);
                    }                    
                    objArray[35] = (object)new SqlParameter("AgeCode", (object)Program.DbNullable(esopEmp.ageCode));
                    objArray[36] = (object)new SqlParameter("Regime", (object)Program.DbNullable(esopEmp.regime));
                    if (esopEmp.dateOfBirth != null)
                    {
                        objArray[37] = (object)new SqlParameter("DOB", esopEmp.dateOfBirth.Trim() == "" ? (object)SqlString.Null : (object)DateTime.ParseExact(esopEmp.dateOfBirth.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture));
                    }
                    else
                    {
                        objArray[37] = (object)new SqlParameter("DOB", (object)SqlString.Null);
                    }
                    database.ExecuteSqlCommand("usp_InsertUserNew @FirstName, @MiddleName, @LastName, @EmpID, @Designation, @DOJ, @EmployeeSubgroup, @CountryOfBirth, @MaritalStatus_, @EmploymentStatus, @DOSeperation, @ReasonOfTerminate, @Entity, @OrganizationalUnitText, @LWD, @CostCenterName, @PersonnelArea, @PersonnelSubarea, @ContactNo, @OfficialEmailID, @AlternateMobile, @EmailID, @PANno, @PermanentAddress, @CommunicationAddress, @CountryName, @SpouseName, @FatherName, @InsiderEmployee, @SBUName, @TaxSlab, @EntitySAP, @CostCenterCode, @LocationName, @TaxableIncome, @AgeCode, @Regime, @DOB", objArray);
                    SqlString sqlString1 = (SqlString)"EmpID: ";
                    pernr = esopEmp.pernr;
                    SqlString sqlString2 = Program.DbNullable(pernr.ToString());
                    //Console.WriteLine((object)(sqlString1 + sqlString2));
                    Console.WriteLine("Done " + count.ToString() + " / " + tcount.ToString());
                }
                Console.WriteLine("-------------------------------------------------------------------\r\nCompleted for " + url);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception " + ex.Message);
                Console.WriteLine("Exception " + ex.StackTrace);
                Console.WriteLine("Time " + DateTime.Now.ToString());
            }
        }

        public static DateTime? ToDate(string t)
        {
            if (t == null || t == "Null--")
                return new DateTime?();
            string[] strArray = t.Split('-');
            return new DateTime?(new DateTime(Convert.ToInt32(strArray[0]), Convert.ToInt32(strArray[1]), Convert.ToInt32(strArray[2])));
        }

        public static SqlString DbNullable(string t)
        {
            return t == null ? SqlString.Null : (SqlString)t;
        }

        public static SqlDateTime DateNullable(DateTime t)
        {
            return (SqlDateTime)t;
        }

        //public static void GetTimeAccountData(string url)
        //{
        //    try
        //    {
        //        WebClient webClient = new WebClient();
        //        string base64String = Convert.ToBase64String(Encoding.ASCII.GetBytes(ConfigurationManager.AppSettings["SuccessFactorUserName"] + ":" + ConfigurationManager.AppSettings["SuccessFactorPassword"]));
        //        webClient.Headers.Add("Authorization", "Basic " + base64String);
        //        string str = webClient.DownloadString(url);
        //        webClient.Dispose();
        //        TimeAccountData timeAccountData = JsonConvert.DeserializeObject<TimeAccountData>(str);
        //        Result[] results = timeAccountData.d.results;
        //        if (((IEnumerable<Result>)results).Count<Result>() > 0)
        //        {
        //            MFSSEConnectEntities mfsseConnectEntities = new MFSSEConnectEntities();
        //            foreach (Result result in results)
        //            {
        //                mfsseConnectEntities.TimeAccounts.Add(new TimeAccount()
        //                {
        //                    TokenId = result.userId,
        //                    StartDate = new DateTime?(result.startDate),
        //                    EndDate = new DateTime?(result.endDate),
        //                    BookingStartDate = new DateTime?(result.bookingStartDate),
        //                    BookingEndDate = new DateTime?(result.bookingEndDate),
        //                    Closed = new bool?(result.accountClosed),
        //                    ExternalCode = result.externalCode,
        //                    TimeAccountType = result.accountType,
        //                    CreatedBy = "SF",
        //                    CreatedDate = new DateTime?(DateTime.Now),
        //                    createdDateTime = new DateTime?(result.createdDateTime),
        //                    lastModifiedDateTime = new DateTime?(result.lastModifiedDateTime)
        //                });
        //                mfsseConnectEntities.SaveChanges();
        //                Program.GetTimeAccountDetailData(ConfigurationManager.AppSettings["ServerUrl"] + "TimeAccountDetail?$format=json&$select=TimeAccount_externalCode,externalCode,accrualPeriodId,advanced,bookingAmount,bookingDate,bookingType,bookingUnit,changeCalendar,employeeTime,payoutAccrualSeparated,referenceObject&$filter=TimeAccount_externalCode eq %27" + result.externalCode + "%27");
        //            }
        //        }
        //        if (timeAccountData.d.__next == null || !(timeAccountData.d.__next != ""))
        //            return;
        //        Program.GetTimeAccountData(timeAccountData.d.__next);
        //    }
        //    catch (Exception ex)
        //    {
        //        Program.LogError(ex.Message.ToString());
        //    }
        //}

        //public static void GetTimeAccountDetailData(string url)
        //{
        //    try
        //    {
        //        WebClient webClient = new WebClient();
        //        string base64String = Convert.ToBase64String(Encoding.ASCII.GetBytes(ConfigurationManager.AppSettings["SuccessFactorUserName"] + ":" + ConfigurationManager.AppSettings["SuccessFactorPassword"]));
        //        webClient.Headers.Add("Authorization", "Basic " + base64String);
        //        string str = webClient.DownloadString(url);
        //        webClient.Dispose();
        //        TimeAccountDetailData accountDetailData = JsonConvert.DeserializeObject<TimeAccountDetailData>(str);
        //        TimeAccountDetailSync.Result[] results = accountDetailData.d.results;
        //        if (((IEnumerable<TimeAccountDetailSync.Result>)results).Count<TimeAccountDetailSync.Result>() > 0)
        //        {
        //            MFSSEConnectEntities mfsseConnectEntities = new MFSSEConnectEntities();
        //            foreach (TimeAccountDetailSync.Result result in results)
        //            {
        //                mfsseConnectEntities.TimeAccountDetails.Add(new TimeAccountDetail()
        //                {
        //                    AccrualPeriodId = result.accrualPeriodId,
        //                    Advanced = result.advanced,
        //                    BookingAmount = result.bookingAmount,
        //                    BookingDate = result.bookingDate,
        //                    BookingType = result.bookingType,
        //                    BookingUnit = result.bookingUnit,
        //                    ChangeCalendar = result.changeCalendar,
        //                    CreatedBy = "SF",
        //                    CreatedDate = new DateTime?(DateTime.Now),
        //                    EmployeeTime = result.employeeTime,
        //                    ExternalCode = result.externalCode,
        //                    PayoutAccrualSeparated = result.payoutAccrualSeparated,
        //                    ReferenceObject = result.referenceObject,
        //                    TimeAccountExternalCode = result.TimeAccount_externalCode
        //                });
        //                mfsseConnectEntities.SaveChanges();
        //            }
        //        }
        //        if (accountDetailData.d.__next == null || !(accountDetailData.d.__next != ""))
        //            return;
        //        Program.GetTimeAccountDetailData(accountDetailData.d.__next);
        //    }
        //    catch (Exception ex)
        //    {
        //        Program.LogError(ex.Message.ToString());
        //    }
        //}

        public static void Log(string logMessage, TextWriter w)
        {
            w.WriteLine("----------------------------------------------------------------------------------------------------------------------------");
            w.Write("Log Entry : ");
            TextWriter textWriter = w;
            DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
            string longTimeString = dateTime.ToLongTimeString();
            dateTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
            string longDateString = dateTime.ToLongDateString();
            textWriter.WriteLine("{0} {1}", (object)longTimeString, (object)longDateString);
            w.WriteLine("  :{0}", (object)logMessage);
            w.WriteLine("----------------------------------------------------------------------------------------------------------------------------");
        }

        public static void LogError(string s)
        {
            StreamWriter streamWriter = System.IO.File.AppendText(Directory.GetCurrentDirectory() + "/Errors.log");
            try
            {
                Program.Log(s, (TextWriter)streamWriter);
            }
            finally
            {
                streamWriter.Close();
            }
        }
    }
}
