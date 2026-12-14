using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ESOPAlertService.Models;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace ESOPAlertService.Controllers
{
    public class AlertsController : ApiController
    {
        public string Get()
        {
            return "Welcome To Alert System";
        }
        //public List<Response> SendAlert(Request request)
        //{
        //    List<Response> responses = new List<Response>(); 
        //    try
        //    {
        //        Employee emp = GetEmployee(request.Token);

        //        if (emp.Reqstatus != "0")
        //        {
        //            responses.Add(new Response("Error",emp.Reqstatus, emp.ReqRemark));
        //            return responses;
        //        }
        //        switch (request.AlertID)
        //        {
        //            case AlertModule.Trust.ShareTransfer.Receipt_Application_InOrder:
        //                //SMS
        //                try
        //                {
        //                    SMSController sms = new SMSController();
        //                    responses.Add(sms.SendSMS(new SMSRequest(emp.Mobilenumber, "MM ESOP Appl &amp; chqs recd. are in order will process as per cycle.")));
                            
        //                }
        //                catch(Exception ExS)
        //                {
        //                    responses.Add(new Response("ERROR", "Error : SendAlert", "switch Catch SMS : " + ExS.Message));
        //                }
        //                //EMail
        //                try
        //                {
        //                    string Body = "<html><head></head><body><br>Date :- " + System.DateTime.Now.ToString("dd-MMM-yyyy")
        //                                   + "<br>Token No.  :-" + emp.Tokenid + "<br> + Name         :- " + emp.Employeename  + "< br >"
        //                                   + "This is to acknowledge the receipt of ESOP Exercise Application Form No. " + request.Information_1 + " dated " + request.Information_2 + " exercising " + request.Information_3 + " options along with cheques for exercise and perquisite tax which are in order and will be processed as per the timeline given in the footnote to ESOP Exercise Application Form."
        //                                   + "<br>---------------------------------------------------------------------------------------------------------------------------------------------- -"
        //                                   + "</body></html> "; 
        //                    MailController mail = new MailController();
        //                    responses.Add(mail.SendEmail(new EmailRequest(emp.Emailid, "ESOP - Mahindra", Body)));
        //                }
        //                catch(Exception ExM)
        //                {
        //                    responses.Add(new Response("ERROR", "Error : SendAlert", "switch Catch EMAIL : " + ExM.Message));
        //                }
        //                break;
        //            case AlertModule.Trust.ShareTransfer.Receipt_Application_NotInOrder:
        //                //SMS
        //                try
        //                {
        //                    SMSController sms = new SMSController();
        //                    responses.Add(sms.SendSMS(new SMSRequest(emp.Mobilenumber, "MM ESOP Appl &amp; chqs recd with discrepancy. Refer email sent & clear discrepancy.")));
        //                }
        //                catch (Exception ExS)
        //                {
        //                    responses.Add(new Response("ERROR", "Error : SendAlert", "switch Catch : " + ExS.Message));
        //                }
        //                //EMail
        //                try
        //                {
        //                    string Body = "<html><head></head><body><br>Date :- " + System.DateTime.Now.ToString("dd-MMM-yyyy")
        //                                   + "<br>Token No.  :-" + emp.Tokenid + "<br> + Name         :- " + emp.Employeename + "< br >"
        //                                   + "This is to acknowledge the receipt of ESOP Exercise Application Form No. " + request.Information_1 + " dated " + request.Information_2 + " exercising " + request.Information_3 + " options along with cheques for exercise and perquisite tax having following discrepancy which you are requested clear within next three working days :"
        //                                    + " Free field to update specific message on discrepancy or nonreceipt of document 2 liner is sufficient"
        //                                   + "<br>---------------------------------------------------------------------------------------------------------------------------------------------- -"
        //                                   + "</body></html> ";
        //                    MailController mail = new MailController();
        //                    responses.Add(mail.SendEmail(new EmailRequest(emp.Emailid, "ESOP - Mahindra", Body)));
        //                }
        //                catch (Exception ExM)
        //                {
        //                    responses.Add(new Response("ERROR", "Error : SendAlert", "switch Catch EMAIL : " + ExM.Message));
        //                }
        //                break;
        //            case AlertModule.Trust.ShareTransfer.Int_main_suff_bal_bankaccount:
        //                //SMS
        //                try
        //                {
        //                    SMSController sms = new SMSController();
        //                    responses.Add(sms.SendSMS(new SMSRequest(emp.Mobilenumber, "MM ESOP Chqs will be deposited within next day or two. Maintain sufficient bank balance.")));
        //                }
        //                catch (Exception ExS)
        //                {
        //                    responses.Add(new Response("ERROR", "Error : SendAlert", "switch Catch : " + ExS.Message));
        //                }
        //                //EMail
        //                try
        //                {
        //                    string Body = "<html><head></head><body><br>Date :- " + System.DateTime.Now.ToString("dd-MMM-yyyy")
        //                                   + "<br>Token No.  :-" + emp.Tokenid + "<br> + Name         :- " + emp.Employeename + "<br>"
        //                                   + "Please note that your ESOP Exercise Application has been processed successfully and cheque will be deposited within next day or two.  You are requested to maintain sufficient balance in the bank account for smooth clearance of both the cheques."
        //                                   + "<br>---------------------------------------------------------------------------------------------------------------------------------------------- -"
        //                                   + "</body></html> ";
        //                    MailController mail = new MailController();
        //                    responses.Add(mail.SendEmail(new EmailRequest(emp.Emailid, "ESOP - Mahindra", Body)));
        //                }
        //                catch (Exception ExM)
        //                {
        //                    responses.Add(new Response("ERROR", "Error : SendAlert", "switch Catch EMAIL : " + ExM.Message));
        //                }
        //                break;
        //            case AlertModule.Trust.ShareTransfer.Cheque_Returned_Unpaid:
        //                //SMS
        //                try
        //                {
        //                    SMSController sms = new SMSController();
        //                    responses.Add(sms.SendSMS(new SMSRequest(emp.Mobilenumber, @"MM ESOP-Chq/s returned unpaid-refer email. Plz submit fresh chq/s to ESOP Trust.")));
        //                }
        //                catch (Exception ExS)
        //                {
        //                    responses.Add(new Response("ERROR", "Error : SendAlert", "switch Catch : " + ExS.Message));
        //                }
        //                //EMail
        //                try
        //                {
        //                    string Body = "<html><head></head><body><br>Date :- " + System.DateTime.Now.ToString("dd-MMM-yyyy")
        //                                   + "<br>Token No.  :-" + emp.Tokenid + "<br> + Name         :- " + emp.Employeename + "<br>"
        //                                   + "In connection with your exercise of options under M&M ESOP Scheme, please note that cheque issued for exercise / perquisite tax amount has/have been returned unpaid due to following reason :  "
        //                                   + "<br>" + request.Information_1 + "<br>"
        //                                   + "You are requested to submit fresh cheque within next three working days to enable us to process further."
        //                                   + "</body></html> ";
        //                    MailController mail = new MailController();
        //                    responses.Add(mail.SendEmail(new EmailRequest(emp.Emailid, "ESOP - Mahindra", Body)));
        //                }
        //                catch (Exception ExM)
        //                {
        //                    responses.Add(new Response("ERROR", "Error : SendAlert", "switch Catch EMAIL : " + ExM.Message));
        //                }
        //                break;
        //            case AlertModule.Trust.ShareTransfer.TransferOfShare_EmpDematAcc:
        //                //SMS
        //                try
        //                {
        //                    SMSController sms = new SMSController();
        //                    responses.Add(sms.SendSMS(new SMSRequest(emp.Mobilenumber, "MM ESOP -  " + request.Information_1 + "  no. shares transferred.  Plz check & ensure credit.")));
        //                }
        //                catch (Exception ExS)
        //                {
        //                    responses.Add(new Response("ERROR", "Error : SendAlert", "switch Catch : " + ExS.Message));
        //                }
        //                //EMail
        //                try
        //                {
        //                    string Body = "<html><head></head><body><br>Date :- " + System.DateTime.Now.ToString("dd-MMM-yyyy")
        //                                   + "<br>Token No.  :-" + emp.Tokenid + "<br> + Name         :- " + emp.Employeename + "<br>"
        //                                   + "Please note that " + request.Information_2 + " shares have been transferred by the ESOP Trust to your demat account on " + request.Information_3
        //                                   + " as per the option exercised by you on " + request.Information_4 + " @ Rs " + request.Information_5
        //                                   + " per share under Mahindra & Mahindra Employees’ Stock Option Scheme.<br>Kindly check up with your DP for the above mentioned M & M Shares credited to your Demat Account.<br>"
        //                                   + "<br> -----------------------------------------------------------------------------------------------------------------------------------------"
        //                                   + "</body></html> ";
        //                    MailController mail = new MailController();
        //                    responses.Add(mail.SendEmail(new EmailRequest(emp.Emailid, "ESOP - Mahindra", Body)));
        //                }
        //                catch (Exception ExM)
        //                {
        //                    responses.Add(new Response("ERROR", "Error : SendAlert", "switch Catch EMAIL : " + ExM.Message));
        //                }
        //                break;
        //            case AlertModule.Trust.ShareTransfer.Rejected_TransferOfShare_EmpDematAcc:
        //                //SMS
        //                try
        //                {
        //                    SMSController sms = new SMSController();
        //                    responses.Add(sms.SendSMS(new SMSRequest(emp.Mobilenumber, "MM ESOP -  " + request.Information_1 + @"  no. share transfer rejected.  Plz submit Client Master List of your demat a/c.")));
        //                }
        //                catch (Exception ExS)
        //                {
        //                    responses.Add(new Response("ERROR", "Error : SendAlert", "switch Catch : " + ExS.Message));
        //                }
        //                //EMail
        //                try
        //                {
        //                    string Body = "<html><head></head><body><br>Date :- " + System.DateTime.Now.ToString("dd-MMM-yyyy")
        //                                   + "<br>Token No.  :-" + emp.Tokenid + "<br> + Name         :- " + emp.Employeename + "<br>"
        //                                   + "Please note that " + request.Information_2 + " shares lodged for transfer to your demat account, have been rejected due to following reason :  <br>"
        //                                   + request.Information_3
        //                                   + " Kindly arrange to submit latest copy of document known as “Client Master List” (CML) of your demat account to verify the demat details and re-lodge for transfer.<br>"
        //                                   + "<br> -----------------------------------------------------------------------------------------------------------------------------------------"
        //                                   + "</body></html> ";
        //                    MailController mail = new MailController();
        //                    responses.Add(mail.SendEmail(new EmailRequest(emp.Emailid, "ESOP - Mahindra", Body)));
        //                }
        //                catch (Exception ExM)
        //                {
        //                    responses.Add(new Response("ERROR", "Error : SendAlert", "switch Catch EMAIL : " + ExM.Message));
        //                }
        //                break;
        //            default:
        //                break;
        //        }
        //    }
        //    catch(Exception ex)
        //    { 
        //        responses.Add(new Response("ERROR", "Error : SendAlert", "Main Catch : " + ex.Message));
        //    }
        //    return responses;
        //}
        private Employee GetEmployee(string token)
        {
            Employee emp;
            SqlConnection CON = new SqlConnection(ConfigurationManager.AppSettings["DBConnection"]);
            SqlDataAdapter ADAP = new SqlDataAdapter();
            DataTable Dt = new DataTable();
            try
            {
                CON.Open();
                ADAP = new SqlDataAdapter(@"select * from employeemaster where empid = " + token, CON);
               // ADAP = new SqlDataAdapter(@"select * from employeemaster where empid = '375' " , CON);

                ADAP.Fill(Dt);
                if (Dt.Rows.Count != 1)
                {
                    emp = (new Employee("Error", " Employee details not found"));
                }
                else
                {
                    emp = new Employee
                    {
                        Tokenid = Dt.Rows[0]["empid"].ToString(),
                        Employeename = Dt.Rows[0]["empname"].ToString(),
                        Mobilenumber = Dt.Rows[0]["phoneno"].ToString(),
                        Emailid = Dt.Rows[0]["emailid"].ToString(),
                        Reqstatus = "0"
                    };
                }
            }
            catch (Exception ex)
            {
                emp = (new Employee("Error : GetEmployee", ex.Message));
            }
            finally
            {
                if (CON.State != ConnectionState.Closed)
                    CON.Close();
                CON.Dispose();
                ADAP.Dispose();
            }
            return emp;
        }

    }
}
