using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Xml;
using DidiSoft.Pgp;
using ESOP.Models;
using System.Xml.Serialization;
//using Newtonsoft.Json;
//using System.Linq;
//using System.Net.Http.Formatting;
//using System.Net.Http.Headers;
//using System.Runtime.Serialization.Json;
//using System.Text;



namespace ESOP.Controllers
{
    public class AccountController : ApiController
    {
        [HttpPost]
        [Route("api/Account/GetAccountData_XML_pgp")]
        public HttpResponseMessage GetAccountData_XML_pgp(HttpRequestMessage request)
        {
            string data = request.Content.ReadAsStringAsync().Result;

            Log lg = new Log();
            lg.RquestLog(ConfigurationManager.AppSettings["LogPath"].ToString(), data, "GetAccountData_XML_pgp");

            // create an instance of the library
            PGPLib pgp = new PGPLib();
            string plainTextExtracted;
            string PrivateKey = HttpContext.Current.Server.MapPath("/Keys/Privatekey.asc");
            string PublicKey = HttpContext.Current.Server.MapPath("/Keys/SAP_PI_TEST_PGP_PublicKey.asc");
            //string PublicKey = HttpContext.Current.Server.MapPath("/Keys/PublicKey.asc");
            string privateKeyPassword = "I love my job only when I'm on vacation.";
            bool validSigning = pgp.DecryptAndVerifyString(data, new FileInfo(PrivateKey), privateKeyPassword, new FileInfo(PublicKey), out plainTextExtracted);

            var resp = new HttpResponseMessage();

            try
            {
                //if (data != "")
                if (validSigning == true)
                {
                    string rawHtml = System.Net.WebUtility.HtmlDecode(plainTextExtracted);
                    System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                    doc.LoadXml(rawHtml);
                    XmlReader xr = new XmlNodeReader(doc);
                    DataSet ds = new DataSet();
                    ds.ReadXml(xr);
                    try
                    {
                        if (ds.Tables.Count > 0)
                        {
                            if (ds.Tables[0].Rows.Count > 0)
                            {
                                foreach (DataRow dr in ds.Tables[0].Rows)
                                {
                                    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ESOP_ConnectionString"].ConnectionString);
                                    con.Open();

                                    SqlCommand cmd = new SqlCommand("ESOPAccountData", con);
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.AddWithValue("@Indicator", dr["indicator"].ToString());
                                    cmd.Parameters.AddWithValue("@Date", dr["Date"].ToString());


                                    DataTable dt = new DataTable();
                                    dt.Load(cmd.ExecuteReader());

                                    List<Account> rq = new List<Account>();

                                    for (int i = 0; i < dt.Rows.Count; i++)
                                    {
                                        rq.Add(new Account
                                        {
                                            Date = dr["Date"].ToString(),
                                            indicator = dr["indicator"].ToString(),
                                            SrNo = dt.Rows[i]["SrNo"].ToString(),
                                            CompanyCode = dt.Rows[i]["CompanyCode"].ToString(),
                                            DocumentType = dt.Rows[i]["DocumentType"].ToString(),
                                            DocumentDate = dt.Rows[i]["DocumentDate"].ToString(),
                                            PostingDate = dt.Rows[i]["PostingDate"].ToString(),
                                            CurrencyCode = dt.Rows[i]["CurrencyCode"].ToString(),
                                            DocumentHeaderText = dt.Rows[i]["DocumentHeaderText"].ToString(),
                                            ReferenceKey = dt.Rows[i]["ReferenceKey"].ToString(),
                                            Username = dt.Rows[i]["Username"].ToString(),
                                            TransactionCode = dt.Rows[i]["TransactionCode"].ToString(),
                                            DebitCredit_Indicator = dt.Rows[i]["DebitCredit_Indicator"].ToString(),
                                            GeneralLedger_Account = dt.Rows[i]["GeneralLedger_Account"].ToString(),
                                            AssignmentField = dt.Rows[i]["AssignmentField"].ToString(),
                                            ItemText = dt.Rows[i]["ItemText"].ToString(),
                                            ProfitCenter = dt.Rows[i]["ProfitCenter"].ToString(),
                                            Amount_in_currency = dt.Rows[i]["Amount_in_currency"].ToString(),
                                            CostCenter = dt.Rows[i]["CostCenter"].ToString(),
                                            ReversalPostingDate = dt.Rows[i]["ReversalPostingDate"].ToString()
                                        });
                                    }
                                    con.Close();

                                    //string SerializeData = JsonConvert.SerializeObject(rq);

                                    // Define the root element to avoid ArrayOfBranch
                                    var serializer = new XmlSerializer(typeof(List<Account>), new XmlRootAttribute("MT_ESOP_Account_Rcv_Res"));

                                    XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
                                    ns.Add("ns0", "http://mahindra.com/pi/ECC2ESOP/Account");


                                    string encryptedAndSignedString;
                                    using (var stream = new StringWriter())
                                    {
                                        serializer.Serialize(stream, rq, ns);
                                        string SerializeData = stream.ToString();
                                        SerializeData = SerializeData.Replace("{", string.Empty).Replace("}", string.Empty);
                                        encryptedAndSignedString = pgp.SignAndEncryptString(SerializeData, new FileInfo(PrivateKey), privateKeyPassword, new FileInfo(PublicKey));
                                    }
                                    if (rq.Count == 0)
                                    {
                                        //return NotFound();
                                        resp = new HttpResponseMessage(HttpStatusCode.NotFound);
                                    }

                                    resp = new HttpResponseMessage(HttpStatusCode.OK);
                                    resp.Content = new StringContent(encryptedAndSignedString, System.Text.Encoding.UTF8, "text/plain");
                                    return resp;
                                    //return Ok(encryptedAndSignedString);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        lg.RquestLog(ConfigurationManager.AppSettings["LogPath"].ToString(), ex.Message, "GetAccountData_XML_pgp");
                    }
                }
                else
                {
                    resp = new HttpResponseMessage(HttpStatusCode.OK);
                    resp.Content = new StringContent("Invalid Data", System.Text.Encoding.UTF8, "text/plain");
                    return resp;
                }
            }
            catch (Exception ex)
            {
                lg.RquestLog(ConfigurationManager.AppSettings["LogPath"].ToString(), ex.Message, "GetAccountData_XML_pgp");
            }
            return resp;
        }

        [HttpPost]
        [Route("api/Account/UpdateAccountData_PGP")]
        public IHttpActionResult UpdateAccountData_PGP(HttpRequestMessage request)
        {
            int result = 0;
            string data = request.Content.ReadAsStringAsync().Result;

            Log lg = new Log();
            lg.RquestLog(ConfigurationManager.AppSettings["LogPath"].ToString(), data, "UpdateAccountData_PGP");

            string PrivateKey = HttpContext.Current.Server.MapPath("/Keys/Privatekey.asc");
            string PublicKey = HttpContext.Current.Server.MapPath("/Keys/SAP_PI_TEST_PGP_PublicKey.asc");
            //string PublicKey = HttpContext.Current.Server.MapPath("/Keys/PublicKey.asc");
            string privateKeyPassword = "I love my job only when I'm on vacation.";

            PGPLib pgp = new PGPLib();
            string plainTextExtracted;
            bool validSigning = pgp.DecryptAndVerifyString(data, new FileInfo(PrivateKey), privateKeyPassword, new FileInfo(PublicKey), out plainTextExtracted);
            System.Exception error = null;
            try
            {
                if (validSigning == true)
                {
                    if (data != "" && plainTextExtracted != "")
                    {
                        XmlDocument xdoc = new XmlDocument();
                        xdoc.LoadXml(plainTextExtracted);
                        XmlReader xr = new XmlNodeReader(xdoc);
                        DataSet ds = new DataSet();
                        ds.ReadXml(xr);
                        try
                        {
                            if (ds.Tables.Count > 0)
                            {
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    foreach (DataRow dr in ds.Tables[0].Rows)
                                    {
                                        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ESOP_ConnectionString"].ConnectionString);
                                        con.Open();
                                        SqlCommand cmd = new SqlCommand("ESOPUpdateAccountData", con);
                                        cmd.CommandType = CommandType.StoredProcedure;
                                        cmd.Parameters.AddWithValue("@indicator", dr["Indicator"].ToString());
                                        cmd.Parameters.AddWithValue("@ReferenceKey", dr["ReferenceKey"].ToString());
                                        cmd.Parameters.AddWithValue("@Message", dr["Message"].ToString());
                                        cmd.Parameters.AddWithValue("@DocumentNo", dr["DocumentNo"].ToString());
                                        cmd.Parameters.AddWithValue("@MessageId", dr["MessageId"].ToString());
                                        //cmd.Parameters.AddWithValue("@LastUpdateTime", Convert.ToDateTime(dr["LastUpdatedTime"].ToString()));
                                        cmd.Parameters.AddWithValue("@LastUpdateTime", DateTime.ParseExact(dr["LastUpdatedTime"].ToString(), "dd/MM/yyyy", null));
                                        cmd.ExecuteNonQuery();
                                        result = cmd.ExecuteNonQuery();
                                        con.Close();
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            lg.RquestLog(ConfigurationManager.AppSettings["LogPath"].ToString(), ex.Message, "UpdateAccountData_PGP");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                error = ex;
                lg.RquestLog(ConfigurationManager.AppSettings["LogPath"].ToString(), ex.Message, "UpdateAccountData_PGP");
            }
            if (result > 0)
            {
                return Ok();
            }
            else
            {
                return InternalServerError(error);
            }
        }
    }
}


