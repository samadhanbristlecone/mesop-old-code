using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;

public partial class CAMSPayResponse : System.Web.UI.Page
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

    protected void Page_Load(object sender, EventArgs e)
    {
           
          Entities db = new Entities();

            try
            {
                string REQKey = "ro/bEjT+ehtH/5uQ";
                byte[] REQIVVector = Encoding.UTF8.GetBytes("camspayaesvector");
                string responseraw = Request.QueryString["output"];

                if (!string.IsNullOrEmpty(responseraw))
                {
                    // Do something with the output value here
                    // Response.Write("Output value is: " + responseraw);                

                    //[start] decrypt 

                    byte[] hash = null;

                    hash = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(REQKey));

                    string hashstring = BitConverter.ToString(hash).Replace("-", "").ToLower().Substring(0, 32);
                    string responseplain = null;
                    using (var cipher = Aes.Create())
                    {
                        cipher.Mode = CipherMode.CBC;
                        cipher.Padding = PaddingMode.PKCS7;
                        cipher.KeySize = 256;
                        cipher.BlockSize = 128;
                        cipher.Key = Encoding.UTF8.GetBytes(hashstring);

                        cipher.IV = REQIVVector;

                        using (var decryptor = cipher.CreateDecryptor())
                        {
                            responseraw = responseraw.Replace('-', '+').Replace('_', '/');
                            byte[] inputBytes = Convert.FromBase64String(responseraw);
                            byte[] outputBytes = decryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length);
                            responseplain = Encoding.UTF8.GetString(outputBytes);
                        }
                    }

                    //[end] decrypt 


                    // Parse the JSON string
                    JObject jsonObject = JObject.Parse(responseplain);

                    // Get values from the JSON object
                    string CAMSPayresc = jsonObject["resc"].ToString();
                    string Message = jsonObject["msg"].ToString();
                    string transactionid = Convert.ToString(jsonObject["req"]["trxnid"]).ToString();
                    string TransactionId = Convert.ToString(jsonObject["trxnid"]);
                    string Amount = Convert.ToString(jsonObject["amount"]);
                    string camspayrefno = Convert.ToString(jsonObject["camspayrefno"]).ToString();
                    //   string camspay_ref_no = jsonObject["req"]["camspay_ref_no"].ToString();
                    string TransactionDate = Convert.ToString(jsonObject["trxndate"]);
                    string PaymentType = Convert.ToString(jsonObject["trxnpt"]);
                    string version = Convert.ToString(jsonObject["version"]).ToString();
                    string resdatetime = Convert.ToString(jsonObject["trxndate"]).ToString();
                    string BankName = Convert.ToString(jsonObject["bankname"]);
                    string IFSC = Convert.ToString(jsonObject["ifsc"]);
                    string AccountNo = Convert.ToString(jsonObject["accountno"]);
                    string AdditionalCharges = Convert.ToString(jsonObject["surchargeamount"]);


                if (CAMSPayresc == "RC111")
                    {
                        bool sresp = db.Database.SqlQuery<bool>(
                                    "SP_Update_CAMSPayTransMapping @TransactionId,@CAMSPayresc, @PaymentType,@camspayrefno,@ResponseRaw,@version,@resdatetime,@ResponsePlain,@msg,@AdditionalCharges",
                                new SqlParameter("TransactionId", transactionid),
                                new SqlParameter("CAMSPayresc", CAMSPayresc),
                                new SqlParameter("PaymentType", PaymentType),
                                new SqlParameter("camspayrefno", camspayrefno),
                                new SqlParameter("ResponseRaw", responseraw),
                                 new SqlParameter("version", version),
                                new SqlParameter("resdatetime", resdatetime),
                                new SqlParameter("ResponsePlain", Convert.ToString(responseplain)),
                                new SqlParameter("msg", Convert.ToString(Message)),
                                new SqlParameter("AdditionalCharges", AdditionalCharges)
                                ).FirstOrDefault();


                        db.Database.ExecuteSqlCommand(
                                    "usp_AddCAMSPGDetails @TransactionId,@BankName,@IFSC,@AccountNo",
                                new SqlParameter("TransactionId", TransactionId),
                                new SqlParameter("BankName", BankName),
                                new SqlParameter("IFSC", IFSC),
                                new SqlParameter("AccountNo", AccountNo)
                                );

                        lblAmount.Text = Amount;
                        lbltransaction.Text = TransactionId;

                        switch (PaymentType)
                        {
                            case "NB":
                                lblpmttype.Text = "Net Banking";
                                break;
                            case "UPI":
                                lblpmttype.Text = "UPI";
                                break;
                            case "DC":
                                lblpmttype.Text = "Debit Card";
                                break;
                            case "CC":
                                lblpmttype.Text = "Credit Card";
                                break;
                            default:
                                Console.WriteLine("Invalid payment type");
                                break;
                        }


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
                    }

                    else
                    {
                        bool sresp = db.Database.SqlQuery<bool>(
                                   "SP_Update_CAMSPayTransMapping @TransactionId,@CAMSPayresc, @PaymentType,@camspayrefno,@ResponseRaw,@version,@resdatetime,@ResponsePlain,@msg,@AdditionalCharges",
                               new SqlParameter("TransactionId", transactionid),
                               new SqlParameter("CAMSPayresc", CAMSPayresc == "FAILURE" ? "RC000" :                         CAMSPayresc),
                               new SqlParameter("PaymentType", PaymentType),
                               new SqlParameter("camspayrefno", camspayrefno),
                               new SqlParameter("ResponseRaw", responseraw),
                               new SqlParameter("version", version),
                               new SqlParameter("resdatetime", resdatetime),
                              new SqlParameter("ResponsePlain", Convert.ToString(responseplain)),
                               new SqlParameter("msg", Convert.ToString(Message)),
                                   new SqlParameter("AdditionalCharges", AdditionalCharges)
                               ).FirstOrDefault();

                        lblAmount.Text = Amount;
                        lbltransaction.Text = TransactionId;

                        switch (PaymentType)
                        {
                            case "NB":
                                lblpmttype.Text = "Net Banking";
                                break;
                            case "UPI":
                                lblpmttype.Text = "UPI";
                                break;
                            case "DC":
                                lblpmttype.Text = "Debit Card";
                                break;
                            case "CC":
                                lblpmttype.Text = "Credit Card";
                                break;
                            default:
                                Console.WriteLine("Invalid payment type");
                                break;
                        }

                        if (sresp)
                        {
                            divsuccess.Visible = false;
                            divfailed.Visible = true;
                        }
                        else
                        {
                            divfailed.Visible = false;
                            divsuccess.Visible = true;
                        }
                    }

                }

                else
                {
                    Response.Write("No Output value received from CAMSPay");
                }

            }
            catch (Exception ex)
            {
                Response.Write("<span style='color:red'>Something went wrong, kindly check the latest transaction status on the M-ESOP web portal.</span>");
                db.Database.ExecuteSqlCommand("usp_SubmitCAMSPayResponseError @Error,@URLName",
                                 new SqlParameter("Error", ex.Message),
                new SqlParameter("URLName", "CAMSPayTransactionAPI"));
            }     
       
    }


    protected void btnPrint_Click(object sender, EventArgs e)
    {
        Session["ctrl"] = pnl1;

        Control ctrl = (Control)Session["ctrl"];
        PrintHelper.PrintWebControl(ctrl);

        ClientScript.RegisterStartupScript(this.GetType(), "onclick", "<script language=javascript>window.open('CAMSPayResponse.aspx','PrintMe','height=600px,width=600px,scrollbars=1');</script>");
    }
}