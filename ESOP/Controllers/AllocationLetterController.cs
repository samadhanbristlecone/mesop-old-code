using ESOP.Helper;
using ESOP.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Http;
using System.Xml;
using System.Xml.Linq;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]

    public class AllocationLetterController : ApiController
    {

        public string test()
        {
            return "bhoj";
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
                    AllocationLetter al = new AllocationLetter();
                    string getPath= myKeys["SAPLetterToken"];
                    string str= getPath.Replace("_Input_", req.Token);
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
                                    case "d:Date":
                                        al.SchemeDate=DateTime.Parse(reader.ReadString());
                                        als.Add(new AllocationLetter { SchemeDate = al.SchemeDate });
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
                                        Output= reader.ReadString();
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
    }
}
