using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Configuration;
using ESOPAlertService.Models;
using System.IO;

namespace ESOPAlertService.Controllers
{
    public class MailController : ApiController
    {
        // GET: api/Mail
        Regex regex = new Regex(@"^[_a-z0-9-]+(.[a-z0-9-]+)@[a-z0-9-]+(.[a-z0-9-]+)*(.[a-z]{2,4})$");
        public string Get()
        {
            return "Welcome To EMAIL System";
        }

        public AlertResponse SendEmail(EmailRequest request)
        {
            try
            {
                if (request.ToEmail.Length < 7 || (!regex.IsMatch(request.ToEmail)))
                    return (new AlertResponse { Status = 0, Message = "Invalid Email Id" });
                SmtpClient client = new SmtpClient();
                try
                {
                    client.Host = ConfigurationManager.AppSettings["EMAILHOST"]; //Set your smtp host address  
                    client.Port = Convert.ToInt32(ConfigurationManager.AppSettings["EMAILPORT"]);
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["EMAILUSER"], ConfigurationManager.AppSettings["EMAILUSERPWD"]); //account name and password  
                    //client.UseDefaultCredentials = true;
                    //client.EnableSsl = true; // Set SSL = true                         
                    MailMessage message = new MailMessage();
                    message.IsBodyHtml = true; //HTML email  
                    message.From = new MailAddress(ConfigurationManager.AppSettings["EMAILFROM"].Trim()); // Sender address  
                    if (ConfigurationManager.AppSettings["EMAILBCC"].Trim() != "")
                        message.Bcc.Add(ConfigurationManager.AppSettings["EMAILBCC"].Trim());
                    if (ConfigurationManager.AppSettings["EMAILCC"].Trim() != "")
                        message.Bcc.Add(ConfigurationManager.AppSettings["EMAILCC"].Trim());
                    message.To.Add(request.ToEmail); // Add Receiver mail Address 
                    message.Priority = MailPriority.Normal;
                    message.Subject = request.Subject;
                    message.Body = request.Body;
                    if (request.Attachment != null)
                    {
                        if (request.Attachment != "")
                        {
                            if (File.Exists(System.Web.Hosting.HostingEnvironment.MapPath(request.Attachment)))
                            {
                                Attachment attachment = new Attachment(System.Web.Hosting.HostingEnvironment.MapPath(request.Attachment));
                                message.Attachments.Add(attachment);
                            }
                        }
                    }
                    client.Send(message);
                    client.Dispose();
                    return (new AlertResponse { Status = 1, Message = "Email Sent" });
                }
                catch (Exception exI)
                {
                    return (new AlertResponse { Status = 0, Message = exI.Message });
                }
            }
            catch (Exception ex)
            {
                return (new AlertResponse { Status = 0, Message = ex.Message });
            }
        }

        public AlertResponse SendEmailWithCC(EmailRequestCC request)
        {
            try
            {
                if (request.ToEmail.Length < 7 || (!regex.IsMatch(request.ToEmail)))
                    return (new AlertResponse { Status = 0, Message = "Invalid Email Id" });
                SmtpClient client = new SmtpClient();
                try
                {
                    client.Host = ConfigurationManager.AppSettings["EMAILHOST"]; //Set your smtp host address  
                    client.Port = Convert.ToInt32(ConfigurationManager.AppSettings["EMAILPORT"]);
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.Credentials = new NetworkCredential(ConfigurationManager.AppSettings["EMAILUSER"], ConfigurationManager.AppSettings["EMAILUSERPWD"]); //account name and password  
                    //client.UseDefaultCredentials = true;
                    //client.EnableSsl = true; // Set SSL = true                         
                    MailMessage message = new MailMessage();
                    message.IsBodyHtml = true; //HTML email  
                    message.From = new MailAddress(ConfigurationManager.AppSettings["EMAILFROM"].Trim()); // Sender address  
                    if (request.CC != null)
                    {
                        foreach(string e in request.CC)
                        {
                            message.CC.Add(e);
                        }                        
                    }
                    //if (ConfigurationManager.AppSettings["EMAILBCC"].Trim() != "")
                        //message.Bcc.Add(ConfigurationManager.AppSettings["EMAILBCC"].Trim());
                    //if (ConfigurationManager.AppSettings["EMAILCC"].Trim() != "")
                        //message.Bcc.Add(ConfigurationManager.AppSettings["EMAILCC"].Trim());

                    message.To.Add(request.ToEmail); // Add Receiver mail Address 
                    message.Priority = MailPriority.Normal;
                    message.Subject = request.Subject;
                    message.Body = request.Body;
                    if (request.Attachment != null)
                    {
                        if (request.Attachment != "")
                        {
                            if (File.Exists(System.Web.Hosting.HostingEnvironment.MapPath(request.Attachment)))
                            {
                                Attachment attachment = new Attachment(System.Web.Hosting.HostingEnvironment.MapPath(request.Attachment));
                                message.Attachments.Add(attachment);
                            }
                        }
                    }
                    client.Send(message);
                    client.Dispose();
                    return (new AlertResponse { Status = 1, Message = "Email Sent" });
                }
                catch (Exception exI)
                {
                    return (new AlertResponse { Status = 0, Message = exI.Message });
                }
            }
            catch (Exception ex)
            {
                return (new AlertResponse { Status = 0, Message = ex.Message });
            }
        }
    }
}
