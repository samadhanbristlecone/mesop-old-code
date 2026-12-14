using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.IO;
using System.Web.UI.HtmlControls;

public partial class PaymentResponse : System.Web.UI.Page
{
    public class PrintHelper
    {
        public PrintHelper()
        {
            //  
            // TODO: Add constructor logic here  
            //  
        }
        public static void PrintWebControl(Control ctrl)
        {
            PrintWebControl(ctrl, string.Empty);
        }
        public static void PrintWebControl(Control ctrl, string Script)
        {
            StringWriter stringWrite = new StringWriter();
            System.Web.UI.HtmlTextWriter htmlWrite = new System.Web.UI.HtmlTextWriter(stringWrite);
            if (ctrl is WebControl)
            {
                Unit w = new Unit(100, UnitType.Percentage); ((WebControl)ctrl).Width = w;
            }
            Page pg = new Page();
            pg.EnableEventValidation = false;
            if (Script != string.Empty)
            {
                pg.ClientScript.RegisterStartupScript(pg.GetType(), "PrintJavaScript", Script);
            }
            HtmlForm frm = new HtmlForm();
            pg.Controls.Add(frm);
            frm.Attributes.Add("runat", "server");
            frm.Controls.Add(ctrl);
            pg.DesignerInitialize();
            pg.RenderControl(htmlWrite);
            string strHTML = stringWrite.ToString();
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.Write(strHTML);
            HttpContext.Current.Response.Write("<script>window.print();</script>");
            HttpContext.Current.Response.End();
        }
    }

    //public static void PrintWebControl(Control ctrl)
    //{
    //    PrintWebControl(ctrl, string.Empty);
    //}
    //public static void PrintWebControl(Control ctrl, string Script)
    //{
    //    StringWriter stringWrite = new StringWriter();
    //    System.Web.UI.HtmlTextWriter htmlWrite = new System.Web.UI.HtmlTextWriter(stringWrite);
    //    if (ctrl is WebControl)
    //    {
    //        Unit w = new Unit(100, UnitType.Percentage); ((WebControl)ctrl).Width = w;
    //    }
    //    Page pg = new Page();
    //    pg.EnableEventValidation = false;
    //    if (Script != string.Empty)
    //    {
    //        pg.ClientScript.RegisterStartupScript(pg.GetType(), "PrintJavaScript", Script);
    //    }
    //    HtmlForm frm = new HtmlForm();
    //    pg.Controls.Add(frm);
    //    frm.Attributes.Add("runat", "server");
    //    frm.Controls.Add(ctrl);
    //    pg.DesignerInitialize();
    //    pg.RenderControl(htmlWrite);
    //    string strHTML = stringWrite.ToString();
    //    HttpContext.Current.Response.Clear();
    //    HttpContext.Current.Response.Write(strHTML);
    //    HttpContext.Current.Response.Write("<script>window.print();</script>");
    //    HttpContext.Current.Response.End();
    //}

    //protected void btnPrint_Click(object sender, EventArgs e)
    //{
    //    Session["ctrl"] = pnl1;

    //    Control ctrl = (Control)Session["ctrl"];
    //    PrintHelper.PrintWebControl(ctrl);

    //    ClientScript.RegisterStartupScript(this.GetType(), "onclick", "<script language=javascript>window.open('Print.aspx','PrintMe','height=300px,width=300px,scrollbars=1');</script>");
    //}

    public class VerifyApiResponse
    {
        public int status { get; set; }
        public string msg { get; set; }
        public Transaction_Details transaction_details { get; set; }
    }

    public class Transaction_Details
    {
        public _7Fa6c4783a363b3da573 _7fa6c4783a363b3da573 { get; set; }
    }

    public class _7Fa6c4783a363b3da573
    {
        public string mihpayid { get; set; }
        public string request_id { get; set; }
        public string bank_ref_num { get; set; }
        public string amt { get; set; }
        public string transaction_amount { get; set; }
        public string txnid { get; set; }
        public string additional_charges { get; set; }
        public string productinfo { get; set; }
        public string firstname { get; set; }
        public string bankcode { get; set; }
        public string udf1 { get; set; }
        public string udf3 { get; set; }
        public string udf4 { get; set; }
        public string udf5 { get; set; }
        public string field2 { get; set; }
        public string field9 { get; set; }
        public string error_code { get; set; }
        public string addedon { get; set; }
        public string payment_source { get; set; }
        public string card_type { get; set; }
        public string error_Message { get; set; }
        public int net_amount_debit { get; set; }
        public string disc { get; set; }
        public string mode { get; set; }
        public string PG_TYPE { get; set; }
        public string card_no { get; set; }
        public string name_on_card { get; set; }
        public string udf2 { get; set; }
        public string field5 { get; set; }
        public string field7 { get; set; }
        public string status { get; set; }
        public string unmappedstatus { get; set; }
        public object Merchant_UTR { get; set; }
        public string Settled_At { get; set; }
    }
    public class VerifyApiRequest
    {
        public string key { get; set; }
        public string command { get; set; }
        public string var1 { get; set; }
        public string hash { get; set; }
    }




    //string strcon = ConfigurationManager.ConnectionStrings["EsopConnection"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        //Response.Write("Status:-"+Request.Form["status"]);
        //Response.Write("</br>Hash:-"+Request.Form["hash"]);
        //Response.Write("</br>Txn Id :"+Request.Form["txnid"]);

        try
        {

            //Response.Write(Request.Form["status"].ToString());
            Entities db = new Entities();
            lblGetstatus.Text = Request.Form["status"].ToString();

            //string[] merc_hash_vars_seq;
            string merc_hash_string = string.Empty;
            string merc_hash = string.Empty;
            string order_id = Request.Form["txnid"].ToString();
            //string hash_seq = "key|txnid|amount|productinfo|firstname|email|udf1|udf2|udf3|udf4|udf5|udf6|udf7|udf8|udf9|udf10";
            StringBuilder sb = new StringBuilder();

            foreach (string key in Request.Form.AllKeys)
            {
                sb.AppendLine(key + ": " + Request.Form[key].ToString());
            }

            string getexpectedhash = db.Database.SqlQuery<string>(
                    "SP_GetPaymentExpectedResponse @TransactionId, @ResponseRaw",
                new SqlParameter("TransactionId", (object)Request.Form["txnid"] ?? DBNull.Value),
                new SqlParameter("ResponseRaw", (object)sb.ToString())
                ).FirstOrDefault();


            if (Request.Form["additionalCharges"] == null || string.IsNullOrWhiteSpace(Request.Form["additionalCharges"]))
            {
                getexpectedhash = getexpectedhash.Replace("_Status_", Request.Form["status"].ToString());
            }
            else
            {
                getexpectedhash = Request.Form["additionalCharges"].ToString() + "|" + getexpectedhash.Replace("_Status_", Request.Form["status"].ToString());
            }
            if (Generatehash512(getexpectedhash) != Request.Form["hash"])
            {

                bool sresp = db.Database.SqlQuery<bool>(
                            "SP_Update_PayTransMapping @TransactionId,@status,@bankcode, @PG_TYPE,@bank_ref_num,@unmappedstatus,@Mode,@ResponseHash,@MercValue,@Amount,@Error, @User,@AdditionalCharges,@Mihpayid,@CardNo",
                        new SqlParameter("TransactionId", (object)Request.Form["txnid"] ?? DBNull.Value),
                        new SqlParameter("status", "failure"),
                        new SqlParameter("bankcode", (object)Request.Form["bankcode"] ?? DBNull.Value),
                        new SqlParameter("PG_TYPE", (object)Request.Form["PG_TYPE"] ?? DBNull.Value),
                        new SqlParameter("bank_ref_num", (object)Request.Form["bank_ref_num"] ?? DBNull.Value),
                        new SqlParameter("unmappedstatus", (object)Request.Form["unmappedstatus"] ?? DBNull.Value),
                         new SqlParameter("Mode", (object)Request.Form["mode"] ?? DBNull.Value),
                        new SqlParameter("ResponseHash", (object)Request.Form["hash"] ?? DBNull.Value),
                        new SqlParameter("MercValue", (object)merc_hash.ToString() ?? DBNull.Value),
                        new SqlParameter("Amount", Request.Form["amount"] == "" ? DBNull.Value : (object)double.Parse(Request.Form["amount"]) ?? DBNull.Value),
                        new SqlParameter("Error", "Response Tampered"),
                        new SqlParameter("User", "PayUResponse"),
                        new SqlParameter("AdditionalCharges", Request.Form["additionalCharges"] == null ? DBNull.Value : (object)double.Parse(Request.Form["additionalCharges"].ToString())),
                    new SqlParameter("Mihpayid", (object)Request.Form["mihpayid"] ?? DBNull.Value),
                    new SqlParameter("CardNo", (object)Request.Form["cardnum"] ?? DBNull.Value)
                        ).FirstOrDefault();


                string hashString123 = ConfigurationManager.AppSettings["Key"] + "|verify_payment|" + order_id + "|" + ConfigurationManager.AppSettings["Salt"];

                Newtonsoft.Json.Linq.JObject json;
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3 | System.Net.SecurityProtocolType.Tls12 | System.Net.SecurityProtocolType.Tls11 | System.Net.SecurityProtocolType.Tls;
                string url = ConfigurationManager.AppSettings["VerifyAPIUrl"] + "postservice.php?form=2";
                string paramsall = "key=" + ConfigurationManager.AppSettings["Key"] + "&command=verify_payment&var1=" + order_id + "&hash=" + Generatehash512(hashString123);
                using (System.Net.WebClient wc = new System.Net.WebClient())
                {
                    wc.Headers[System.Net.HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                    string HtmlResult = wc.UploadString(url, paramsall);
                    json = Newtonsoft.Json.Linq.JObject.Parse(HtmlResult);
                }
                if (json != null)
                {
                    if (json["status"] != null)
                    {
                        if (Int32.Parse(json["status"].ToString()) == 0)
                        {
                            if (json["transaction_details"] != null)
                            {
                                if (json["transaction_details"][order_id] != null)
                                {
                                    if (json["transaction_details"][order_id]["status"].ToString() == Request.Form["status"])
                                    {


                                        //Entities db = new Entities();
                                        db.Database.ExecuteSqlCommand(
                                                "SP_ConfirmPayment @TransactionId",
                                            new SqlParameter("TransactionId", (object)Request.Form["txnid"] ?? DBNull.Value)
                                            );
                                    }
                                }
                            }
                        }
                    }
                }


                divfailed.Visible = true;
                divsuccess.Visible = false;
            }
            else
            {

                if (Request.Form["status"] == "success")
                {
                    //merc_hash_vars_seq = hash_seq.Split('|');
                    //Array.Reverse(merc_hash_vars_seq);
                    //merc_hash_string = ConfigurationManager.AppSettings["SALT"] + "|" + Request.Form["status"];

                    ////string revhashString = salt + "|" + "_Status_" + "|||||||||||" + email + "|" + firstName + "|" + productInfo + "|" + amount + "|" + txnid + "|" + key;

                    ////string Revhash = Generatehash512(revhashString);

                    //foreach (string merc_hash_var in merc_hash_vars_seq)
                    //{
                    //    merc_hash_string += "|";
                    //    merc_hash_string = merc_hash_string + (Request.Form[merc_hash_var] != null ? Request.Form[merc_hash_var] : "");

                    //}
                    //merc_hash = Generatehash512(merc_hash_string).ToLower();

                    ////Response.Write("<br>MercValue:  "+ merc_hash.ToString());

                    //if (merc_hash != Request.Form["hash"])
                    //{
                    //    //Value didn't match that means some paramter value change between transaction 
                    //    //Response.Write("Hash value did not matched");

                    //}
                    //else
                    //{
                    //if hash value match for before transaction data and after transaction data
                    //that means success full transaction  , see more in response
                    order_id = Request.Form["txnid"];
                    //lblamount.Text = Request.Form["amount"].ToString();
                    //lbltransactionid.Text = Request.Form["txnid"].ToString();

                    //lblpaymenttype.Text = Request.Form["amount"].ToString();
                    //lblbankname.Text = Request.Form["txnid"].ToString();
                    //Response.Write("<br>bankcode:" + Request.Form["bankcode"]);
                    //Response.Write("<br>PG_TYPE:" + Request.Form["PG_TYPE"]);
                    //Response.Write("<br>bank_ref_num:" + Request.Form["bank_ref_num"]);
                    //Response.Write("<br>Amount:" + Request.Form["amount"]);
                    //Response.Write("<br>txnid:" + Request.Form["txnid"]);
                    //Response.Write("<br>unmappedstatus:" + Request.Form["unmappedstatus"]);
                    //Response.Write("<br>payumoneyId:" + Request.Form["payumoneyId"]);
                    //Response.Write("<br>mode:" + Request.Form["mode"]);

                    //Response.Write("value matched");

                    //Entities db = new Entities();
                    bool sresp = db.Database.SqlQuery<bool>(
                            "SP_Update_PayTransMapping @TransactionId,@status,@bankcode, @PG_TYPE,@bank_ref_num,@unmappedstatus,@Mode,@ResponseHash,@MercValue,@Amount,@Error,@User,@AdditionalCharges,@Mihpayid,@CardNo",
                        new SqlParameter("TransactionId", (object)Request.Form["txnid"] ?? DBNull.Value),
                        new SqlParameter("status", (object)Request.Form["status"] ?? DBNull.Value),
                        new SqlParameter("bankcode", (object)Request.Form["bankcode"] ?? DBNull.Value),
                        new SqlParameter("PG_TYPE", (object)Request.Form["PG_TYPE"] ?? DBNull.Value),
                        new SqlParameter("bank_ref_num", (object)Request.Form["bank_ref_num"] ?? DBNull.Value),
                        new SqlParameter("unmappedstatus", (object)Request.Form["unmappedstatus"] ?? DBNull.Value),
                         new SqlParameter("Mode", (object)Request.Form["mode"] ?? DBNull.Value),
                        new SqlParameter("ResponseHash", (object)Request.Form["hash"] ?? DBNull.Value),
                        new SqlParameter("MercValue", (object)merc_hash.ToString() ?? DBNull.Value),
                        new SqlParameter("Amount", Request.Form["amount"] == "" ? DBNull.Value : (object)double.Parse(Request.Form["amount"]) ?? DBNull.Value),
                        new SqlParameter("Error", (object)Request.Form["error"] ?? DBNull.Value),
                        new SqlParameter("User", "PayUResponse"),
                        new SqlParameter("AdditionalCharges", Request.Form["additionalCharges"] == null ? DBNull.Value : (object)double.Parse(Request.Form["additionalCharges"].ToString())),
                    new SqlParameter("Mihpayid", (object)Request.Form["mihpayid"] ?? DBNull.Value),
                    new SqlParameter("CardNo", (object)Request.Form["cardnum"] ?? DBNull.Value)
                        ).FirstOrDefault();


                    //---Check Response
                    //ApiAlertResponse resp = new ApiAlertResponse();
                    //HttpClient client = new HttpClient();
                    //client.BaseAddress = new Uri(ConfigurationManager.AppSettings["VerifyAPIUrl"]);
                    //client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                    ////EmailRequest request = new EmailRequest();
                    //VerifyApiRequest request = new VerifyApiRequest();

                    //request.key = ConfigurationManager.AppSettings["Key"];
                    //request.command = "verify_payment";
                    //request.var1 = order_id;
                    string hashString123 = ConfigurationManager.AppSettings["Key"] + "|verify_payment|" + order_id + "|" + ConfigurationManager.AppSettings["Salt"];

                    Newtonsoft.Json.Linq.JObject json;
                    System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3 | System.Net.SecurityProtocolType.Tls12 | System.Net.SecurityProtocolType.Tls11 | System.Net.SecurityProtocolType.Tls;
                    string url = ConfigurationManager.AppSettings["VerifyAPIUrl"] + "postservice.php?form=2";
                    string paramsall = "key=" + ConfigurationManager.AppSettings["Key"] + "&command=verify_payment&var1=" + order_id + "&hash=" + Generatehash512(hashString123);
                    using (System.Net.WebClient wc = new System.Net.WebClient())
                    {
                        wc.Headers[System.Net.HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                        string HtmlResult = wc.UploadString(url, paramsall);
                        json = Newtonsoft.Json.Linq.JObject.Parse(HtmlResult);
                    }
                    if (json != null)
                    {
                        if (json["status"] != null)
                        {
                            if (Int32.Parse(json["status"].ToString()) == 1)
                            {
                                if (json["transaction_details"] != null)
                                {
                                    if (json["transaction_details"][order_id] != null)
                                    {
                                        if (json["transaction_details"][order_id]["status"].ToString() == Request.Form["status"])
                                        {

                                            //if (json["transaction_details"][order_id]["status"].ToString() != "pending")
                                            //{
                                            //Entities db = new Entities();
                                            db.Database.ExecuteSqlCommand(
                                                    "SP_ConfirmPayment @TransactionId,@status",
                                                new SqlParameter("TransactionId", (object)Request.Form["txnid"] ?? DBNull.Value),
                                                new SqlParameter("status", (object)Request.Form["status"] ?? DBNull.Value)

                                                );
                                            //}
                                            db.Database.ExecuteSqlCommand(
                                                        "usp_AddPGDetails @TransactionId",
                                                    new SqlParameter("TransactionId", (object)Request.Form["txnid"] ?? DBNull.Value)


                                                    );
                                        }
                                        else
                                        {
                                            if (json["transaction_details"][order_id]["status"].ToString() == "pending" || json["transaction_details"][order_id]["status"].ToString() == "failure")
                                            {
                                                bool srespv = db.Database.SqlQuery<bool>(
                            "SP_Update_PayTransMapping @TransactionId,@status,@bankcode, @PG_TYPE,@bank_ref_num,@unmappedstatus,@Mode,@ResponseHash,@MercValue,@Amount,@Error,@User,@AdditionalCharges,@Mihpayid,@CardNo",
                        new SqlParameter("TransactionId", (object)Request.Form["txnid"] ?? DBNull.Value),
                        new SqlParameter("status", (object)json["transaction_details"][order_id]["status"].ToString() ?? DBNull.Value),
                        new SqlParameter("bankcode", (object)json["transaction_details"][order_id]["bankcode"].ToString() ?? DBNull.Value),
                        new SqlParameter("PG_TYPE", (object)json["transaction_details"][order_id]["PG_TYPE"].ToString() ?? DBNull.Value),
                        new SqlParameter("bank_ref_num", (object)json["transaction_details"][order_id]["bank_ref_num"].ToString() ?? DBNull.Value),
                        new SqlParameter("unmappedstatus", (object)json["transaction_details"][order_id]["unmappedstatus"].ToString() ?? DBNull.Value),
                         new SqlParameter("Mode", (object)json["transaction_details"][order_id]["mode"].ToString() ?? DBNull.Value),
                        new SqlParameter("ResponseHash", (object)Request.Form["hash"] ?? DBNull.Value),
                        new SqlParameter("MercValue", (object)merc_hash.ToString() ?? DBNull.Value),
                        new SqlParameter("Amount", Request.Form["amount"] == "" ? DBNull.Value : (object)double.Parse(Request.Form["amount"]) ?? DBNull.Value),
                        new SqlParameter("Error", (object)json["transaction_details"][order_id]["error_code"].ToString() ?? DBNull.Value),
                                                    new SqlParameter("User", "PayUVerify"),
                    new SqlParameter("AdditionalCharges", json["transaction_details"][order_id]["additional_charges"].ToString() == "" ? DBNull.Value : (object)double.Parse(json["transaction_details"][order_id]["additional_charges"].ToString())),
                    new SqlParameter("Mihpayid", (object)json["transaction_details"][order_id]["mihpayid"].ToString() ?? DBNull.Value),
                    new SqlParameter("CardNo", (object)json["transaction_details"][order_id]["card_no"].ToString() ?? DBNull.Value)
                    ).FirstOrDefault();


                                                //Entities db = new Entities();
                                                db.Database.ExecuteSqlCommand(
                                                        "SP_ConfirmPayment @TransactionId,@status",
                                                    new SqlParameter("TransactionId", (object)Request.Form["txnid"] ?? DBNull.Value),
                                                    new SqlParameter("status", (object)json["transaction_details"][order_id]["status"].ToString() ?? DBNull.Value)


                                                    );


                                                //Response.Write("usp_AddPGDetails : " + (object)Request.Form["txnid"]);

                                            }
                                        }

                                        //Response.Write(json["transaction_details"][order_id]["mihpayid"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["bank_ref_num"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["transaction_amount"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["additional_charges"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["bankcode"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["card_type"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["mode"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["PG_TYPE"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["status"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["unmappedstatus"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["error_code"].ToString());
                                    }
                                }
                            }
                        }
                    }



                    //request.hash = Generatehash512(hashString);
                    //var postTask = client.PostAsJsonAsync("postservice?form=2", request);
                    //postTask.Wait();
                    //var result = postTask.Result;

                    //var client = new HttpClient();
                    //client.BaseAddress = new Uri(ConfigurationManager.AppSettings["VerifyAPIUrl"]);
                    //var request = new HttpRequestMessage(HttpMethod.Post, "postservice.php?form=2");
                    //var keyValues = new List<KeyValuePair<string, string>>();

                    //keyValues.Add(new KeyValuePair<string, string>("key", ConfigurationManager.AppSettings["Key"]));
                    //keyValues.Add(new KeyValuePair<string, string>("command", "verify_payment"));
                    //keyValues.Add(new KeyValuePair<string, string>("var1", order_id));
                    //keyValues.Add(new KeyValuePair<string, string>("hash", Generatehash512(hashString)));
                    //request.Content = new FormUrlEncodedContent(keyValues);
                    //var response = client.SendAsync(request);
                    //response.Wait();


                    ////Response.Write(result.IsSuccessStatusCode)
                    //if (response.IsCompleted)
                    //{
                    //    var data = response.ToString();
                    //    Response.Write("Verify Status :" + data + "<br>");
                    //    //Response.Write("Verify msg :" + data.msg + "<br>");
                    //    //Response.Write("Verify transaction_details :" + data.transaction_details + "<br>");


                    //}

                    //if (result.IsSuccessStatusCode)
                    //{
                    //    var readTask = result.Content.ReadAsAsync<ApiAlertResponse>();
                    //    readTask.Wait();
                    //    resp = readTask.Result;
                    //    LogItem i = new LogItem
                    //    {
                    //        Content = request.Body,
                    //        IsSent = Convert.ToBoolean(resp.Status),
                    //        Email = ai.Email,
                    //        Token = ai.TokenNumber,
                    //        ResponseMessage = resp.Message,
                    //        Type = "Email"
                    //    };
                    ResponseDetails respd = new ResponseDetails();
                    respd = db.Database.SqlQuery<ResponseDetails>(
                            "usp_GetPaymentResponseDetails @BankCode,@Mode",
                        new SqlParameter("BankCode", (object)Request.Form["bankcode"] ?? DBNull.Value),
                        new SqlParameter("Mode", (object)Request.Form["mode"] ?? DBNull.Value)
                        ).FirstOrDefault();



                    lblAmount.Text = Request.Form["amount"].ToString();
                    lblpmttype.Text = respd == null ? Request.Form["mode"].ToString() : respd.ModeName;
                    lbltransaction.Text = Request.Form["txnid"].ToString();
                    lblbankname.Text = respd == null ? Request.Form["bankcode"].ToString() : respd.BankName;


                    if (sresp)
                    {
                        divsuccess.Visible = true;
                        divfailed.Visible = false;
                    }
                    else
                    {
                        divfailed.Visible = true;
                        divsuccess.Visible = false;
                    }
                    //Hash value did not matched
                    //}

                }

                else
                {
                    //Response.Write("success else");
                    //Response.Write("<br>error:" + Request.Form["error"]);
                    //Response.Write("<br>bankcode:" + Request.Form["bankcode"]);
                    //Response.Write("<br>PG_TYPE:" + Request.Form["PG_TYPE"]);
                    //Response.Write("<br>bank_ref_num:" + Request.Form["bank_ref_num"]);
                    //Response.Write("<br>Amount:" + Request.Form["amount"]);
                    //Response.Write("<br>txnid:" + Request.Form["txnid"]);
                    //Response.Write("<br>unmappedstatus:" + Request.Form["unmappedstatus"]);
                    //Response.Write("Hash value did not matched");
                    //Response.Write("<br>payumoneyId:" + Request.Form["payumoneyId"]);
                    //Response.Write("<br>mode:" + Request.Form["mode"]);
                    // osc_redirect(osc_href_link(FILENAME_CHECKOUT, 'payment' , 'SSL', null, null,true));


                    //Entities db = new Entities();
                    bool sresp = db.Database.SqlQuery<bool>(
                            "SP_Update_PayTransMapping @TransactionId,@status,@bankcode, @PG_TYPE,@bank_ref_num,@unmappedstatus,@Mode,@ResponseHash,@MercValue,@Amount,@Error, @User,@AdditionalCharges,@Mihpayid,@CardNo",
                        new SqlParameter("TransactionId", (object)Request.Form["txnid"] ?? DBNull.Value),
                        new SqlParameter("status", (object)Request.Form["status"] ?? DBNull.Value),
                        new SqlParameter("bankcode", (object)Request.Form["bankcode"] ?? DBNull.Value),
                        new SqlParameter("PG_TYPE", (object)Request.Form["PG_TYPE"] ?? DBNull.Value),
                        new SqlParameter("bank_ref_num", (object)Request.Form["bank_ref_num"] ?? DBNull.Value),
                        new SqlParameter("unmappedstatus", (object)Request.Form["unmappedstatus"] ?? DBNull.Value),
                         new SqlParameter("Mode", (object)Request.Form["mode"] ?? DBNull.Value),
                        new SqlParameter("ResponseHash", (object)Request.Form["hash"] ?? DBNull.Value),
                        new SqlParameter("MercValue", (object)merc_hash.ToString() ?? DBNull.Value),
                        new SqlParameter("Amount", Request.Form["amount"] == "" ? DBNull.Value : (object)double.Parse(Request.Form["amount"]) ?? DBNull.Value),
                        new SqlParameter("Error", (object)Request.Form["error"] ?? DBNull.Value),
                        new SqlParameter("User", "PayUResponse"),
                        new SqlParameter("AdditionalCharges", Request.Form["additionalCharges"] == null ? DBNull.Value : (object)double.Parse(Request.Form["additionalCharges"].ToString())),
                    new SqlParameter("Mihpayid", (object)Request.Form["mihpayid"] ?? DBNull.Value),
                    new SqlParameter("CardNo", (object)Request.Form["cardnum"] ?? DBNull.Value)
                        ).FirstOrDefault();


                    string hashString123 = ConfigurationManager.AppSettings["Key"] + "|verify_payment|" + order_id + "|" + ConfigurationManager.AppSettings["Salt"];

                    Newtonsoft.Json.Linq.JObject json;
                    System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3 | System.Net.SecurityProtocolType.Tls12 | System.Net.SecurityProtocolType.Tls11 | System.Net.SecurityProtocolType.Tls;
                    string url = ConfigurationManager.AppSettings["VerifyAPIUrl"] + "postservice.php?form=2";
                    string paramsall = "key=" + ConfigurationManager.AppSettings["Key"] + "&command=verify_payment&var1=" + order_id + "&hash=" + Generatehash512(hashString123);
                    //string ree = "";
                    using (System.Net.WebClient wc = new System.Net.WebClient())
                    {
                        wc.Headers[System.Net.HttpRequestHeader.ContentType] = "application/x-www-form-urlencoded";
                        string HtmlResult = wc.UploadString(url, paramsall);
                        json = Newtonsoft.Json.Linq.JObject.Parse(HtmlResult);
                        //ree = HtmlResult;
                    }
                    //Response.Write(paramsall);
                    if (json != null)
                    {
                        if (json["status"] != null)
                        {
                            if (Int32.Parse(json["status"].ToString()) == 1)
                            {
                                //Response.Write("verify got response");
                                if (json["transaction_details"] != null)
                                {
                                    if (json["transaction_details"][order_id] != null)
                                    {
                                        if (json["transaction_details"][order_id]["status"].ToString() == Request.Form["status"])
                                        {
                                            if (json["transaction_details"][order_id]["status"].ToString() != "pending")
                                            {
                                                //Response.Write("verify not failure sub loop");

                                                //Entities db = new Entities();
                                                db.Database.ExecuteSqlCommand(
                                                    "SP_ConfirmPayment @TransactionId, @status",
                                                new SqlParameter("TransactionId", (object)Request.Form["txnid"] ?? DBNull.Value),
                                                new SqlParameter("status", (object)json["transaction_details"][order_id]["status"].ToString() ?? DBNull.Value)
                                                );
                                            }

                                        }
                                        else
                                        {
                                            if (json["transaction_details"][order_id]["status"].ToString() == "failure")
                                            {
                                                bool srespv = db.Database.SqlQuery<bool>(
                                "SP_Update_PayTransMapping @TransactionId,@status,@bankcode, @PG_TYPE,@bank_ref_num,@unmappedstatus,@Mode,@ResponseHash,@MercValue,@Amount,@Error,@User,@AdditionalCharges,@Mihpayid,@CardNo",
                            new SqlParameter("TransactionId", (object)Request.Form["txnid"] ?? DBNull.Value),
                            new SqlParameter("status", (object)json["transaction_details"][order_id]["status"].ToString() ?? DBNull.Value),
                            new SqlParameter("bankcode", (object)json["transaction_details"][order_id]["bankcode"].ToString() ?? DBNull.Value),
                            new SqlParameter("PG_TYPE", (object)json["transaction_details"][order_id]["PG_TYPE"].ToString() ?? DBNull.Value),
                            new SqlParameter("bank_ref_num", (object)json["transaction_details"][order_id]["bank_ref_num"].ToString() ?? DBNull.Value),
                            new SqlParameter("unmappedstatus", (object)json["transaction_details"][order_id]["unmappedstatus"].ToString() ?? DBNull.Value),
                             new SqlParameter("Mode", (object)json["transaction_details"][order_id]["mode"].ToString() ?? DBNull.Value),
                            new SqlParameter("ResponseHash", (object)Request.Form["hash"] ?? DBNull.Value),
                            new SqlParameter("MercValue", (object)merc_hash.ToString() ?? DBNull.Value),
                            new SqlParameter("Amount", Request.Form["amount"] == "" ? DBNull.Value : (object)double.Parse(Request.Form["amount"]) ?? DBNull.Value),
                            new SqlParameter("Error", (object)json["transaction_details"][order_id]["error_code"].ToString() ?? DBNull.Value),
                                                        new SqlParameter("User", "PayUVerify"),
                        new SqlParameter("AdditionalCharges", json["transaction_details"][order_id]["additional_charges"].ToString() == "" ? DBNull.Value : (object)double.Parse(json["transaction_details"][order_id]["additional_charges"].ToString())
                            ),
                        new SqlParameter("Mihpayid", (object)json["transaction_details"][order_id]["mihpayid"].ToString() ?? DBNull.Value),
                    new SqlParameter("CardNo", (object)json["transaction_details"][order_id]["card_no"].ToString() ?? DBNull.Value)
                            ).FirstOrDefault();
                                                db.Database.ExecuteSqlCommand(
                                                    "SP_ConfirmPayment @TransactionId, @status",
                                                new SqlParameter("TransactionId", (object)Request.Form["txnid"] ?? DBNull.Value),
                                                new SqlParameter("status", (object)json["transaction_details"][order_id]["status"].ToString() ?? DBNull.Value)
                                                );

                                            }
                                            else
                                            {
                                                bool srespv = db.Database.SqlQuery<bool>(
                                "SP_Update_PayTransMapping @TransactionId,@status,@bankcode, @PG_TYPE,@bank_ref_num,@unmappedstatus,@Mode,@ResponseHash,@MercValue,@Amount,@Error,@User,@AdditionalCharges,@Mihpayid,@CardNo",
                            new SqlParameter("TransactionId", (object)Request.Form["txnid"] ?? DBNull.Value),
                            new SqlParameter("status", (object)json["transaction_details"][order_id]["status"].ToString() ?? DBNull.Value),
                            new SqlParameter("bankcode", (object)json["transaction_details"][order_id]["bankcode"].ToString() ?? DBNull.Value),
                            new SqlParameter("PG_TYPE", (object)json["transaction_details"][order_id]["PG_TYPE"].ToString() ?? DBNull.Value),
                            new SqlParameter("bank_ref_num", (object)json["transaction_details"][order_id]["bank_ref_num"].ToString() ?? DBNull.Value),
                            new SqlParameter("unmappedstatus", (object)json["transaction_details"][order_id]["unmappedstatus"].ToString() ?? DBNull.Value),
                             new SqlParameter("Mode", (object)json["transaction_details"][order_id]["mode"].ToString() ?? DBNull.Value),
                            new SqlParameter("ResponseHash", (object)Request.Form["hash"] ?? DBNull.Value),
                            new SqlParameter("MercValue", (object)merc_hash.ToString() ?? DBNull.Value),
                            new SqlParameter("Amount", Request.Form["amount"] == "" ? DBNull.Value : (object)double.Parse(Request.Form["amount"]) ?? DBNull.Value),
                            new SqlParameter("Error", (object)json["transaction_details"][order_id]["error_code"].ToString() ?? DBNull.Value),
                                                        new SqlParameter("User", "PayUVerify"),
                        new SqlParameter("AdditionalCharges", json["transaction_details"][order_id]["additional_charges"].ToString() == "" ? DBNull.Value : (object)double.Parse(json["transaction_details"][order_id]["additional_charges"].ToString())
                            ),
                        new SqlParameter("Mihpayid", (object)json["transaction_details"][order_id]["mihpayid"].ToString() ?? DBNull.Value),
                    new SqlParameter("CardNo", (object)json["transaction_details"][order_id]["card_no"].ToString() ?? DBNull.Value)
                            ).FirstOrDefault();
                                                db.Database.ExecuteSqlCommand(
                                                    "SP_ConfirmPayment @TransactionId, @status",
                                                new SqlParameter("TransactionId", (object)Request.Form["txnid"] ?? DBNull.Value),
                                                new SqlParameter("status", (object)json["transaction_details"][order_id]["status"].ToString() ?? DBNull.Value)
                                                );


                                            }

                                        }

                                        //Response.Write(json["transaction_details"][order_id]["mihpayid"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["bank_ref_num"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["transaction_amount"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["additional_charges"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["bankcode"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["card_type"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["mode"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["PG_TYPE"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["status"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["unmappedstatus"].ToString());
                                        //Response.Write(json["transaction_details"][order_id]["error_code"].ToString());
                                    }
                                }
                            }
                        }
                    }


                    divfailed.Visible = true;
                    divsuccess.Visible = false;
                    if (json["transaction_details"][order_id]["status"].ToString() == "success")
                    {
                        db.Database.ExecuteSqlCommand(
                                                            "usp_AddPGDetails @TransactionId",
                                                        new SqlParameter("TransactionId", (object)Request.Form["txnid"] ?? DBNull.Value)


                                                        );
                        //Response.Write("usp_AddPGDetails : " + (object)Request.Form["txnid"]);
                    }

                }
            }
        }
        catch (Exception ex)
        {
            //Response.Write("<span style='color:red'>" + ex.Message + "</span>");
            Response.Write("<span style='color:red'>Something went wrong, kindly check the latest transaction status on the M-ESOP web portal.</span>");
            Entities db1 = new Entities();
            db1.Database.ExecuteSqlCommand(
                                                "usp_SubmitPayResponseError @TransactionId, @Error",
                                            new SqlParameter("TransactionId", (object)Request.Form["txnid"] ?? DBNull.Value),
                              new SqlParameter("Error", ex.Message+" || "+ ex.InnerException.ToString()));
            //Response.Write("<span style='color:green'>" + ex.InnerException + "</span>");

        }
    }
    /// <summary>
    /// Generate HASH for encrypt all parameter passing while transaction
    /// </summary>
    /// <param name="text"></param>
    /// <returns></returns>
    public string Generatehash512(string text)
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

    public class ResponseDetails
    {
        public string ModeName { get; set; }
        public string BankName { get; set; }
    }

    protected void btnPrint_Click(object sender, EventArgs e)
    {
        Session["ctrl"] = pnl1;

        Control ctrl = (Control)Session["ctrl"];
        PrintHelper.PrintWebControl(ctrl);

        ClientScript.RegisterStartupScript(this.GetType(), "onclick", "<script language=javascript>window.open('PaymentResponse.aspx','PrintMe','height=600px,width=600px,scrollbars=1');</script>");
    }
}

