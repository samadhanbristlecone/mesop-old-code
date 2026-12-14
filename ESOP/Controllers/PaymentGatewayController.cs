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

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    public class PaymentGatewayController : ApiController
    {
        esopdbEntities db = new esopdbEntities();
        private System.Collections.Specialized.NameValueCollection Inputs = new System.Collections.Specialized.NameValueCollection();
        public string Url = "";
        public string Method = "post";
        public string FormName = "form1";

        NameValueCollection myKeys = ConfigurationManager.AppSettings;
        public void Add(string name, string value)
        {
            Inputs.Add(name, value);
        }       

        //public object Inputs { get; private set; }       

        private string Generatetxnid(string ExNo)
        {
            //Random rnd = new Random();
            string rnd = ExNo;
            rnd = ExNo + DateTime.Now.ToString("ddMMyyhhmmss");
            //string strHash = Generatehash512(rnd.ToString() + DateTime.Now);
            //string strHash = Generatehash512(rnd.ToString());
            //string txnid1 = strHash.ToString().Substring(0, 20);

            return rnd;
        }

        private string Generatehash512(string text)
        {
            byte[] message = Encoding.UTF8.GetBytes(text);

            UnicodeEncoding UE = new UnicodeEncoding();
            byte[] hashValue;
            SHA512Managed hashString = new SHA512Managed();
            string hex = "";
            hashValue = hashString.ComputeHash(message);
            foreach (byte x in hashValue)
            {
                hex += String.Format("{0:x2}", x);
            }
            return hex;
        }
        public class RemotePost
        {
            private System.Collections.Specialized.NameValueCollection Inputs = new System.Collections.Specialized.NameValueCollection();
            public string Url = "";
            public string Method = "post";
            public string FormName = "form1";
            public void Add(string name, string value)
            {
                Inputs.Add(name, value);
            }
            public void Post()
            {
                System.Web.HttpContext.Current.Response.Clear();
                System.Web.HttpContext.Current.Response.Write("");
                System.Web.HttpContext.Current.Response.Write(string.Format("", FormName));
                System.Web.HttpContext.Current.Response.Write(string.Format("", FormName, Method, Url));
                for (int i = 0; i < Inputs.Keys.Count; i++)
                {
                    System.Web.HttpContext.Current.Response.Write(string.Format("", Inputs.Keys[i], Inputs[Inputs.Keys[i]]));
                }
                System.Web.HttpContext.Current.Response.Write("");
                System.Web.HttpContext.Current.Response.Write("");
                System.Web.HttpContext.Current.Response.End();
            }
        }

        [ActionName("RequestUrl")]//test
        [HttpPost]
        public HttpResponseMessage RequestUrl([FromBody] requesturl Req)
        {
            string output = string.Empty;
            if (!ModelState.IsValid)
            {
                var response_ = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response_;
            }
            else
            {
                try
                {
                    GetPaymnetDetails lst = new GetPaymnetDetails();
                    lst = db.Database.SqlQuery<GetPaymnetDetails>(
                        "SP_GetExercisePmtDetails @Token,@ExerciseNumber",
                    new SqlParameter("Token", Req.Token),
                    //new SqlParameter("PaymentType", Req.TaxType),
                    new SqlParameter("ExerciseNumber", Req.ExerciseNumber)                   
                    ).FirstOrDefault();

                    if (lst!=null)
                    {

                        string Surl = myKeys["SURL"];  //Change the success url here depending upon the port number of your local system.
                        string Furl = myKeys["FURL"];   //Change the failure url here depending upon the port number of your local system.
                        string Key = myKeys["Key"];
                        //Add your SaltID;  
                        string Salt = myKeys["Salt"];
                        //posting all the parameters required for integration.  
                        string SendUrl = myKeys["SendUrl"];

                        string FirstName = lst.Name;
                        string Email = lst.Email;
                        string MobileNo = lst.PhoneNo;
                        double Amount = lst.Amount;
                        string ProductInfo = "";
                        ProductInfo = "M-ESOP No. " + Req.ExerciseNumber ;

                        //if (Req.TaxType == "E")
                        //{
                        //    ProductInfo = "M-ESOP No. "+Req.ExerciseNumber+" Exercise Amount";
                        //}
                        //else
                        //{
                        //    ProductInfo = "M-ESOP No. " + Req.ExerciseNumber + " Perquisite Tax";
                        //}

                        string Txnid = Generatetxnid(Req.ExerciseNumber);
                        string hashString = Key + "|" + Txnid + "|" + Amount + "|" + ProductInfo + "|" + FirstName + "|" + Email + "|||||||||||" + Salt;

                        string Hash = Generatehash512(hashString);
                        //var item = new List<GetExerccise>();//=new List<GetExerccise>();
                        string TaxType = string.Empty;
                        //if (Req.TaxType == "P")
                        //{
                        //    TaxType = "Perquisite Tax";
                        //}
                        //else if (Req.TaxType == "E")
                        //{
                        //    TaxType = "Exercise Amount";
                        //}

                        //item.Add(new GetExerccise
                        //{
                        //    ExerciseNumber = Req.ExerciseNumber,
                        //    ExerciseAmount = Amount,
                        //    EmployeeEmail = Email,
                        //    EmployeeName = FirstName,
                        //    Furl = Furl,
                        //    Surl = Surl,
                        //    productInfo = ProductInfo,
                        //    SendUrl = SendUrl,
                        //    TransactionId = Txnid,
                        //    HashKey = Hash,
                        //    PaymentType = TaxType,
                        //    MobileNo = MobileNo
                        //});
                        string drop_category = "EMI,CASH,COD";
                        //string formID = "PostForm";
                        ////Build the form using the specified data to be posted.
                        //StringBuilder strForm = new StringBuilder();
                        //strForm.Append("<form id=\"" + formID + "\" name=\"" +
                        //formID + "\" action=\"" + Surl +
                        //"\" method=\"POST\">");
                        //output = strForm.ToString;
                        output = "<form action=" + '"' + SendUrl + '"' + " id=" + '"' + "payment_form" + '"' + " method=" + '"' + "post" + '"' + ">";
                        output += "<input type=" + '"' + "hidden" + '"' + " id=" + '"' + "surl" + '"' + " name=" + '"' + "surl" + '"' + " value=" + '"' + Surl + '"' + " />";
                        output += "<input type=" + '"' + "hidden" + '"' + " id=" + '"' + "furl" + '"' + " name=" + '"' + "furl" + '"' + " value=" + '"' + Furl + '"' + " />";
                        output += "<input type=" + '"' + "hidden" + '"' + " id=" + '"' + "curl" + '"' + " name=" + '"' + "curl" + '"' + " value=" + '"' + Furl + '"' + " />";
                        output += "<input type=" + '"' + "hidden" + '"' + " id=" + '"' + "key" + '"' + " name=" + '"' + "key" + '"' + " value=" + '"' + Key + '"' + " />";
                        output += "<input type=" + '"' + "hidden" + '"' + " id=" + '"' + "txnid" + '"' + " name=" + '"' + "txnid" + '"' + " value=" + '"' + Txnid.ToString() + '"' + " />";

                        output += "<input type=" + '"' + "hidden" + '"' + " id=" + '"' + "amount" + '"' + " name=" + '"' + "amount" + '"' + " value=" + '"' + Amount.ToString() + '"' + " />";
                        output += "<input type=" + '"' + "hidden" + '"' + " id=" + '"' + "productinfo" + '"' + " name=" + '"' + "productinfo" + '"' + " value=" + '"' + ProductInfo + '"' + " />";
                        output += "<input type=" + '"' + "hidden" + '"' + " id=" + '"' + "firstname" + '"' + " name=" + '"' + "firstname" + '"' + " value=" + '"' + FirstName.ToString() + '"' + " />";

                        output += "<input type=" + '"' + "hidden" + '"' + " id=" + '"' + "email" + '"' + " name=" + '"' + "email" + '"' + " value=" + '"' + Email + '"' + " />";
                        output += "<input type=" + '"' + "hidden" + '"' + " id=" + '"' + "hash" + '"' + " name=" + '"' + "hash" + '"' + " value=" + '"' + Hash + '"' + " />";

                        output += "<input type=" + '"' + "hidden" + '"' + " id=" + '"' + "drop_category" + '"' + " name=" + '"' + "drop_category" + '"' + " value=" + '"' + drop_category + '"' + " />";
                        output += "<input type=" + '"' + "hidden" + '"' + " id=" + '"' + "phone" + '"' + " name=" + '"' + "phone" + '"' + " value=" + '"' + MobileNo + '"' + " />";

                        output += "</form>";

                        string ss = "payment_form";
                        StringBuilder strScript = new StringBuilder();
                        strScript.Append("<script language='javascript'>");

                        strScript.Append("document.getElementById(" + '"' + ss + '"' + ").submit();");
                        strScript.Append("</script>");

                        output += strScript.ToString();
                        //output +=<input type = "hidden" id = "curl" name = "curl" value = "" />
                        //<input type="hidden" id="key" name="key" value="" />
                        //<input type="hidden" id="txnid" name="txnid" value="" />
                        //<input type="hidden" id="amount" name="amount" value="" />
                        //<input type="hidden" id="productinfo" name="productinfo" value="" />
                        //<input type="hidden" id="firstname" name="firstname" value="" />
                        //<input type="hidden" id="email" name="email" value="" />
                        //<input type="hidden" id="hash" name="hash" value="" />
                        //</form>
                        //<script type="text/javascript"><!--
                        //    document.getElementById("payment_form").submit();   
                        ////-->
                        //</script>"

                        string revhashString = Salt + "|" + "_Status_" + "|||||||||||" + Email + "|" + FirstName + "|" + ProductInfo + "|" + String.Format("{0:0.00}", Amount) + "|" + Txnid + "|" + Key;


                        bool ins = db.Database.SqlQuery<bool>(
                            //"SP_ins_PayTransMapping @ExerciseNumber,@PaymentType,@TransactionId,@CreatedBy,@Amount,@RequestHash,@ExpectedResponsehashStr",
                            "SP_ins_PayTransMapping @ExerciseNumber,@TransactionId,@CreatedBy,@Amount,@RequestHash,@ExpectedResponsehashStr",
                        new SqlParameter("ExerciseNumber", Req.ExerciseNumber),
                        //new SqlParameter("PaymentType", Req.TaxType),
                        new SqlParameter("TransactionId", Txnid),
                        new SqlParameter("CreatedBy", Req.Token.ToString()),
                        new SqlParameter("Amount", lst.Amount),
                        new SqlParameter("RequestHash", Hash),
                         new SqlParameter("ExpectedResponsehashStr", revhashString)
                        ).FirstOrDefault();




                        if (ins)
                        {
                            var _response = Request.CreateResponse(HttpStatusCode.OK, output);
                            return _response;
                        }
                        else
                        {
                            var _response = Request.CreateResponse(HttpStatusCode.OK, "Failure");
                            return _response;
                        }
                        
                    }
                    else
                    {
                        var _response = Request.CreateResponse(HttpStatusCode.OK, "Failure");
                        return _response;
                    }
                    
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }
            }
        }


        [ActionName("PaymentRequest")]
        [HttpPost]
        public HttpResponseMessage PaymentRequest([FromBody] PaymentGatewayModel m)
        //public void Demo(FormCollection form)
        {
            string t = "";
            if (!ModelState.IsValid)
            {
                var response_ = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response_;
            }
            else
            {
                try
                {

                    string firstName = m.FirstName.ToString();
                    string lastname = m.LastName.ToString();
                    string amount = m.Amount.ToString();
                    string productInfo = m.ProductInfo.ToString();
                    string email = m.Email.ToString();
                    string phone = m.Phone.ToString();
                    string surl = "http://localhost:36217/Return/Return";  //Change the success url here depending upon the port number of your local system.
                    string furl = "http://localhost:36217/Return/Return";  //Change the failure url here depending upon the port number of your local system.
                    RemotePost myremotepost = new RemotePost();
                    //Add your MarchantID;  
                    string key = "tXjTgO";
                    //Add your SaltID;  
                    string salt = "QYcSzlbk";
                    //posting all the parameters required for integration.  
                    //"https://test.payumoney.com/payment/payment/addPaymentSplit"
                    myremotepost.Url = "https://sandboxsecure.payu.in/_payment";
                    myremotepost.Add("key", "4ptctt6n");
                    string txnid = Generatetxnid(m.Phone);
                    myremotepost.Add("txnid", txnid);
                    myremotepost.Add("amount", amount);
                    myremotepost.Add("productinfo", productInfo);
                    myremotepost.Add("firstname", firstName);
                    myremotepost.Add("phone", phone);
                    myremotepost.Add("email", email);
                    myremotepost.Add("surl", "http://localhost:36217/Return/Return");//Change the success url here depending upon the port number of your local system.  
                    myremotepost.Add("furl", "http://localhost:36217/Return/Return");//Change the failure url here depending upon the port number of your local system.  
                    myremotepost.Add("service_provider", "payu_paisa");
                    string hashString = key + "|" + txnid + "|" + amount + "|" + productInfo + "|" + firstName + "|" + email + "|||||||||||" + salt;

                    

                    string hash = Generatehash512(hashString);

                   // string Revhash= Generatehash512(revhashString);

                    myremotepost.Add("hash", hash);
                    myremotepost.Post();


                    //System.Collections.Hashtable data = new System.Collections.Hashtable(); // adding values in gash table for data post
                    //data.Add("hash", hash);
                    //data.Add("txnid", txnid);
                    //data.Add("key", key);
                    //data.Add("amount", amount);
                    //data.Add("firstname", firstName);
                    //data.Add("email", email);
                    //data.Add("phone", phone);
                    //data.Add("productinfo", productInfo);
                    //data.Add("surl", "http://localhost:61818/Default/Sucess");
                    //data.Add("furl", "http://localhost:61818/Default/Failure");
                    //data.Add("service_provider", "payu_paisa");
                    //string action1 = "https://sandboxsecure.payu.in/_payment";
                    //string strForm = PreparePOSTForm(action1, data);

                    //var _response = Request.CreateResponse(HttpStatusCode.OK, strForm);
                    //_response.Headers.Add("authtoken", authtoken);
                    var _response = Request.CreateResponse(HttpStatusCode.OK, myremotepost);
                    return _response;
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, "");

                    return response__;
                }

                //return Ok(t);
            }
        }
         private string PreparePOSTForm(string url, System.Collections.Hashtable data) // post form
         {
                //Set a name for the form
                string formID = "PostForm";
                //Build the form using the specified data to be posted.
                StringBuilder strForm = new StringBuilder();
                strForm.Append("<form id=\"" + formID + "\" name=\"" +
                formID + "\" action=\"" + url +
                "\" method=\"POST\">");

                foreach (System.Collections.DictionaryEntry key in data)
                {

                    strForm.Append("<input type=\"hidden\" name=\"" + key.Key +
                    "\" value=\"" + key.Value + "\">");
                }
                strForm.Append("</form>");
                //Build the JavaScript which will do the Posting operation.
                StringBuilder strScript = new StringBuilder();
                strScript.Append("<script language='javascript'>");
                strScript.Append("var v" + formID + " = document." +
                formID + ";");
                strScript.Append("v" + formID + ".submit();");
                strScript.Append("</script>");
                //Return the form and the script concatenated.
                //(The order is important, Form then JavaScript)
                return strForm.ToString() + strScript.ToString();
            }
        }
    }

    



               
