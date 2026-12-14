using ESOP.Helper;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.Http;
using System.Web.Http.Cors;
using static ESOPLDAP.Models.SAPIntegrationModel;

using Newtonsoft.Json;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using ESOPLDAP.Models;
using System.Globalization;
using System.Data.SqlTypes;
using System.Net.Http.Headers;

namespace ESOPLDAP.Controllers
{

    //[InvalidUrlExceptionFilter]
    public class SAPController : ApiController
    {
        esopdbEntities db = new esopdbEntities();

       // [SAPAuthorization]


        [ActionName("PostTaxDeductedTillDate")]
        [EnableCors(origins: "*", headers: "*", methods: "*", exposedHeaders: "*")]
        [HttpPost]
        public IHttpActionResult PostTaxDeductedTillDate([FromBody] List<PostTaxDeductedTillDateRequest> request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            else
            {
                try
                {
                    foreach (PostTaxDeductedTillDateRequest item in request)
                    {
                        db.Database.ExecuteSqlCommand("usp_SubmitSAPTaxDeducted @EmpId, @FY, @WageType, @Amount, @LatestMonth, @User",
                                                                  new SqlParameter("EmpId", ((item.pernr + 365) / 2).ToString()),
                                                                  new SqlParameter("FY", item.year),
                                                                  new SqlParameter("WageType", item.wagetype),
                                                                  new SqlParameter("Amount", item.totalamount),
                                                                  new SqlParameter("LatestMonth", (object)item.latest_fpper??DBNull.Value),
                                                                  new SqlParameter("User", "SAPAPI")
                                                                    );
                    }
                    return Ok("Data updated successfully!");
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex.InnerException);
                }
            }
        }

        [SAPAuthorization]
        [ActionName("SAPEmployeeDetails")]
        [EnableCors(origins: "*", headers: "*", methods: "*", exposedHeaders: "*")]
        [HttpPost]
        public IHttpActionResult SAPEmployeeDetails([FromBody] List<SAPEmpData> request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            else
            {
                string token = "";
                try
                {
                    foreach (SAPEmpData esopEmp in request)
                    {
                        object[] objArray = new object[38];
                        objArray[0] = (object)new SqlParameter("FirstName", (object)DbNullable(esopEmp.vorna));
                        objArray[1] = (object)new SqlParameter("MiddleName", (object)DbNullable(esopEmp.zzmnm));
                        objArray[2] = (object)new SqlParameter("LastName", (object)DbNullable(esopEmp.nachn));
                        int pernr = esopEmp.pernr;
                        token = pernr.ToString();
                        objArray[3] = (object)new SqlParameter("EmpID", (object)DbNullable(pernr.ToString()));
                        objArray[4] = (object)new SqlParameter("Designation", (object)Designation(esopEmp.designation, esopEmp.plstx));
                        DateTime? date = ToDate(esopEmp.doj);
                        objArray[5] = (object)new SqlParameter("DOJ", (object)(date.HasValue ? (SqlDateTime)date.GetValueOrDefault() : SqlDateTime.Null));
                        objArray[6] = (object)new SqlParameter("EmployeeSubgroup", (object)DbNullable(esopEmp.ptext));
                        objArray[7] = (object)new SqlParameter("CountryOfBirth", (object)DbNullable(esopEmp.gblnd));
                        objArray[8] = (object)new SqlParameter("MaritalStatus_", (object)DbNullable(esopEmp.ftext));
                        objArray[9] = (object)new SqlParameter("EmploymentStatus", (object)DbNullable(esopEmp.status));
                        date = ToDate(esopEmp.sepDate);
                        objArray[10] = (object)new SqlParameter("DOSeperation", (object)(date.HasValue ? (SqlDateTime)date.GetValueOrDefault() : SqlDateTime.Null));
                        objArray[11] = (object)new SqlParameter("ReasonOfTerminate", (object)DbNullable(esopEmp.mgtxt));
                        //objArray[12] = (object)new SqlParameter("Entity", (object)GetEntityId(esopEmp.entity));
                        objArray[12] = (object)new SqlParameter("Entity", (object)DbNullable(esopEmp.entity));
                        objArray[13] = (object)new SqlParameter("OrganizationalUnitText", (object)DbNullable(esopEmp.orgtx));
                        date = ToDate(esopEmp.lwd);
                        objArray[14] = (object)new SqlParameter("LWD", (object)(date.HasValue ? (SqlDateTime)date.GetValueOrDefault() : SqlDateTime.Null));
                        objArray[15] = (object)new SqlParameter("CostCenterName", (object)DbNullable(esopEmp.ltext));
                        objArray[16] = (object)new SqlParameter("PersonnelArea", (object)DbNullable(esopEmp.werks));
                        objArray[17] = (object)new SqlParameter("PersonnelSubarea", (object)DbNullable(esopEmp.btext));
                        objArray[18] = (object)new SqlParameter("ContactNo", (object)DbNullable(esopEmp.contNo));
                        objArray[19] = (object)new SqlParameter("OfficialEmailID", (object)DbNullable(esopEmp.offEmail));
                        objArray[20] = (object)new SqlParameter("AlternateMobile", (object)DbNullable(esopEmp.altMob));
                        objArray[21] = (object)new SqlParameter("EmailID", (object)DbNullable(esopEmp.email));
                        objArray[22] = (object)new SqlParameter("PANno", (object)DbNullable(esopEmp.panno));
                        objArray[23] = (object)new SqlParameter("PermanentAddress", (object)DbNullable(esopEmp.permAdd));
                        objArray[24] = (object)new SqlParameter("CommunicationAddress", (object)DbNullable(esopEmp.commAdd));
                        objArray[25] = (object)new SqlParameter("CountryName", (object)DbNullable(esopEmp.land1));
                        objArray[26] = (object)new SqlParameter("SpouseName", (object)DbNullable(esopEmp.sname));
                        objArray[27] = (object)new SqlParameter("FatherName", (object)DbNullable(esopEmp.fname));
                        objArray[28] = (object)new SqlParameter("InsiderEmployee", (object)DbNullable(esopEmp.iemp));
                        objArray[29] = (object)new SqlParameter("SBUName", (object)DbNullable(esopEmp.sbu));
                        objArray[30] = (object)new SqlParameter("TaxSlab", (object)DbNullable(esopEmp.taxslab.Trim()));
                        objArray[31] = (object)new SqlParameter("EntitySAP", (object)DbNullable(esopEmp.butxt));
                        objArray[32] = (object)new SqlParameter("CostCenterCode", (object)DbNullable(esopEmp.kostl));
                        objArray[33] = (object)new SqlParameter("LocationName", (object)DbNullable(esopEmp.landx50));
                        if (esopEmp.taxincom != null)
                        {
                            objArray[34] = (object)new SqlParameter("TaxableIncome", (object)DbNullable(esopEmp.taxincom.Trim()));
                        }
                        else
                        {
                            objArray[34] = (object)new SqlParameter("TaxableIncome", (object)SqlString.Null);
                        }
                        objArray[35] = (object)new SqlParameter("AgeCode", (object)DbNullable(esopEmp.ageCode));
                        objArray[36] = (object)new SqlParameter("Regime", (object)DbNullable(esopEmp.regime));
                        if (esopEmp.dateOfBirth != null)
                        {
                            objArray[37] = (object)new SqlParameter("DOB", esopEmp.dateOfBirth.Trim() == "" ? (object)SqlString.Null : (object)DateTime.ParseExact(esopEmp.dateOfBirth.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            objArray[37] = (object)new SqlParameter("DOB", (object)SqlString.Null);
                        }
                        using (esopdbEntities dbobj = new esopdbEntities())
                        {
                            dbobj.Database.ExecuteSqlCommand("usp_InsertUserEmpSAP @FirstName, @MiddleName, @LastName, @EmpID, @Designation, @DOJ, @EmployeeSubgroup, @CountryOfBirth, @MaritalStatus_, @EmploymentStatus, @DOSeperation, @ReasonOfTerminate, @Entity, @OrganizationalUnitText, @LWD, @CostCenterName, @PersonnelArea, @PersonnelSubarea, @ContactNo, @OfficialEmailID, @AlternateMobile, @EmailID, @PANno, @PermanentAddress, @CommunicationAddress, @CountryName, @SpouseName, @FatherName, @InsiderEmployee, @SBUName, @TaxSlab, @EntitySAP, @CostCenterCode, @LocationName, @TaxableIncome, @AgeCode, @Regime, @DOB", objArray);
                        }
                    }
                    return Ok("Data updated successfully!");
                }
                catch (Exception ex)
                {
                    using (esopdbEntities dbobj = new esopdbEntities())
                    {
                        dbobj.Database.ExecuteSqlCommand("usp_InsertEmpMasterSAPError @Token, @Error",
                            new SqlParameter("Token", (object)token ?? DBNull.Value),
                        new SqlParameter("Error", (object)ex.InnerException.ToString() ?? DBNull.Value));
                    }
                    return InternalServerError();
                }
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

        public static SqlString Designation(string d, string p)
        {
            if (d == null)
            {
                return p == null ? SqlString.Null : (SqlString)p;
            }
            else if (d=="")
            {
                return p == null ? SqlString.Null : (SqlString)p;
            }
            else
            {
                return (SqlString)d;
            }
            
        }

        public static int GetEntityId(string entity)
        {
            int e;
            switch (entity)
            {
                case "1001":
                    e = 1;
                    break;
                case "1019":
                    e = 2;
                    break;
                case "1020":
                    e = 3;
                    break;
                case "1021":
                    e = 4;
                    break;
                case "1024":
                    e = 5;
                    break;
                case "1071":
                    e = 6;
                    break;
                case "1022":
                    e = 7;
                    break;
                case "1027":
                    e = 8;
                    break;
                case "1037":
                    e = 9;
                    break;
                case "1046":
                    e = 10;
                    break;
                case "1049":
                    e = 11;
                    break;
                case "1066":
                    e = 12;
                    break;
                case "1068":
                    e = 13;
                    break;
                case "1070":
                    e = 14;
                    break;
                case "1045":
                    e = 57;
                    break;
                case "1079":
                    e = 130;
                    break;
                case "1081":
                    e = 132;
                    break;
                case "9026":
                    e = 125;
                    break;
                case "9017":
                    e = 120;
                    break;
                default:
                    e = 0;
                    break;
            }
            return e;
        }

        NameValueCollection myKeys = ConfigurationManager.AppSettings;
        [ActionName("GetLetterDate")]
        [HttpPost]
        public IHttpActionResult GetLetterDate([FromBody] AllocationLetterRequest req)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                   
                    List<AllocationLetter> als = new List<AllocationLetter>();
                    
                    string getPath = myKeys["SAPLetterToken"];
                    string str = getPath.Replace("_Input_", req.Token);


                    //For testing In prod server
                   // db.Database.ExecuteSqlCommand("sp_tblsaptest @var",new SqlParameter("var", str));




                    //using (XmlReader reader = XmlReader.Create("https://qaapps.mahindra.com/sap/opu/odata/sap/ZHR_SF_PAYROLL_NEW_SRV/ES_ESOP(User='"+req.Token+"',Date='')/NAV_GET_ESOP_RECS?sap-client=100"))                        
                    using (XmlReader reader = XmlReader.Create(str))
                    {
                       
                        while (reader.Read())
                        {
                          
                            if (reader.IsStartElement())
                            {
                              
                                //return only when you have START tag  
                                switch (reader.Name.ToString())//
                                {
                                    case "d:Date":
                                        AllocationLetter al = new AllocationLetter();
                                        DateTime dt=DateTime.ParseExact(reader.ReadString(), "dd.MM.yyyy", CultureInfo.InvariantCulture);

                                        AlloactaionVestingNew av = new AlloactaionVestingNew();
                                        av= db.Database.SqlQuery<AlloactaionVestingNew>("sp_allocationVesting @SchemeDate,@TokenNumber",
                        new SqlParameter("SchemeDate", dt), new SqlParameter("TokenNumber", req.Token)).FirstOrDefault();

                                        if (av.Options != null && av.Vestings != null)
                                        {


                                            al.SchemeDate = dt;
                                            al.Options = av.Options??0;
                                            al.Vestings = av.Vestings??0;
                                            als.Add(al);
                                        }
                                        break;

                                        //case "d:DocVersion":
                                        //    al.DocVersion = reader.ReadString();                                       
                                        //    break;
                                        //case "d:Guid":
                                        //    al.Guid = reader.ReadString();                                       

                                        //    break;
                                        //als.Add(new AllocationLetter { SchemeDate = al.SchemeDate, DocVersion = al.DocVersion });
                                }

                            }

                            //Console.WriteLine("");
                        }

                        //als.Add(al);
                    }
                    return Ok(als);

                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }
        [ActionName("GetLetter")]
        [HttpPost]
        public IHttpActionResult GetLetter([FromBody] AllocationLetterRequestDate req)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    string Output = string.Empty;
                    string getPath = myKeys["SAPLetterTokenDate"];
                    string str = getPath.Replace("_Input1_", req.Token).Replace("_Input2_", req.SchemeDate.ToString("dd.MM.yyyy"));
                    //string Finalstr= str.Replace("_Input2_", req.SchemeDate.ToString("dd.MM.yyyy"));
                    //using (XmlReader reader = XmlReader.Create("https://qaapps.mahindra.com/sap/opu/odata/sap/ZHR_SF_PAYROLL_NEW_SRV/ES_ESOP(User='"+req.Token+"',Date='')/NAV_GET_ESOP_RECS?sap-client=100"))                        
                    using (XmlReader reader = XmlReader.Create(str))
                    {
                        while (reader.Read())
                        {
                            if (reader.IsStartElement())
                            {
                                //return only when you have START tag  
                                switch (reader.Name.ToString())
                                {
                                    case "d:Content":
                                        Output = reader.ReadString();
                                        break;
                                }
                            }
                            //Console.WriteLine("");
                        }
                        //als.Add(al);
                    }
                    return Ok(Output);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [BasicAuthanticationAPI]
        [BasicAction]
        
        [ActionName("SubmitSAPTaxUpdation")]
        [HttpPost]
        public IHttpActionResult SubmitSAPTaxUpdation([FromBody] List<PendingSAPTaxUpdation> request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    string RespMessage = "";
                    List<SAPTaxItemResponse> SAPResponse = new List<SAPTaxItemResponse>();
                    TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                    DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE);
                    List<SAPTaxItem> items = new List<SAPTaxItem>();
                    foreach (PendingSAPTaxUpdation psitem in request)
                    {
                        items.Add(new SAPTaxItem
                        {
                            currency = "INR",
                            date1 = indianTime.ToString("yyyyMMdd"),
                            esop_adj = String.Format("{0:0.00}", psitem.PerquisiteTax),
                            esop_emp_name = psitem.Name,
                            esop_vol_tax = "",
                            pernr = psitem.TokenNumber,
                            perq_value = String.Format("{0:0.00}", psitem.PerquisiteValue),
                            exercise_num = psitem.ExerciseNumber,
                            exercise_date = psitem.ExerciseDate.ToString("yyyyMMdd")
                        });
                    }
                    HttpClient client = new HttpClient();
                    var creds = ConfigurationManager.AppSettings["SAPTaxUpdationAPIUsername"] + ":" + ConfigurationManager.AppSettings["SAPTaxUpdationAPIPassword"];
                    var bcreds = System.Text.Encoding.ASCII.GetBytes(creds);
                    var base64Creds = Convert.ToBase64String(bcreds);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic",
        base64Creds);
                       client.BaseAddress = new Uri(ConfigurationManager.AppSettings["SAPTaxUpdationAPI"]);

                   
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    var postTask = client.PostAsJsonAsync("", items);
                    var result = postTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        var readTask = result.Content.ReadAsAsync<List<SAPTaxItemResponse>>();
                        readTask.Wait();
                        SAPResponse = readTask.Result;
                        int scount = 0;
                        int fcount = 0;
                        if (SAPResponse != null)
                        {
                            foreach (SAPTaxItemResponse item in SAPResponse)
                            {
                                if (item.sapStatusType == "S")
                                {
                                    //int? resps = 1;
                                    using (esopdbEntities dbobj = new esopdbEntities())
                                    {
                                        int? resps = dbobj.Database.SqlQuery<int>(
                                                            "usp_UpdateSAPTaxUpdation @ExNo",
                                                     new SqlParameter("@ExNo", item.exerciseNum)
                                                            ).FirstOrDefault();
                                        if (resps != null)
                                        {
                                            if (resps == 0)
                                            {
                                                fcount++;
                                            }
                                            else
                                            {
                                                scount++;
                                            }
                                        }
                                        else
                                        {
                                            fcount++;
                                        }
                                    }
                                        
                                    
                                }
                                else
                                {
                                    fcount++;
                                }
                            }
                        }
                        if (scount > 0)
                        {
                            RespMessage = scount.ToString() + " item(s) pushed to SAP successfully. ";
                        }
                        if (fcount > 0)
                        {
                            RespMessage += "Pushing of " + fcount.ToString() + " items to SAP failed.";
                        }
                    }
                    else
                    {
                        RespMessage = "Something went wrong, please try again later.";
                    }

                    return Ok(RespMessage);
                }
                catch (Exception ex)
                {
                    //return InternalServerError();

                }

                return Ok();
            }
        }
    }
}