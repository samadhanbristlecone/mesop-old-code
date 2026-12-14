using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;

using OneLogin.Saml;
using System.IO;
using System.Data.SqlClient;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SqlConnection conn2 = new SqlConnection("data source=mazumesomssql-svr01-svr.database.windows.net;initial catalog=esopdb-uat01;persist security info=True;user id=mesodbadmin;password=A7&<Hleid9yc;");
        //SqlConnection conn2 = new SqlConnection("data source=esopdbsrv01.database.windows.net;initial catalog=esopdb-prod;persist security info=True;user id=dbadmin;password=u8C+2odyhBoq;");
        //Response.Write("wr");

        // replace with an instance of the users account.
        //AccountSettings accountSettings = new AccountSettings();

        //OneLogin.Saml.Response samlResponse = new Response(accountSettings);
        //samlResponse.LoadXmlFromBase64(Request.Form["SAMLResponse"]);
        try
        {

            //Uri referrer = HttpContext.Current.Request.UrlReferrer;
            //if (referrer.OriginalString.ToLower().Contains("https://sts.mahindra.com/adfs"))
            //{
            XmlDocument doc = new XmlDocument();
            System.Text.ASCIIEncoding ed = new System.Text.ASCIIEncoding();
            //SqlConnection conn2 = new SqlConnection("data source=esopdbsrv01.database.windows.net;initial catalog=esopdb-uat01;persist security info=True;user id=dbadmin;password=u8C+2odyhBoq;");
            ////Response.Write("wr");
            //conn2.Open();

            //SqlCommand cmd = new SqlCommand();
            //cmd.Connection = conn2;
            //cmd.CommandText = "INSERT INTO dbo.T ([user]) VALUES (@param1)";

            //cmd.Parameters.AddWithValue("@param1", ed.GetString(Convert.FromBase64String(Request.Form["SAMLResponse"])));

            //cmd.ExecuteNonQuery();

            //conn2.Close();

            //conn2.Open();

            //SqlCommand cmd = new SqlCommand();
            //cmd.Connection = conn2;
            //cmd.CommandText = "INSERT INTO dbo.T ([user]) VALUES (@param1)";

            //cmd.Parameters.AddWithValue("@param1", ed.GetString(Convert.FromBase64String(Request.Form["SAMLResponse"])));

            //cmd.ExecuteNonQuery();

            //conn2.Close();
            doc.LoadXml(ed.GetString(Convert.FromBase64String(Request.Form["SAMLResponse"])));
            conn2.Open();

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn2;
            cmd.CommandText = "INSERT INTO dbo.T ([user]) VALUES (@param1)";

            cmd.Parameters.AddWithValue("@param1", ed.GetString(Convert.FromBase64String(Request.Form["SAMLResponse"])));

            cmd.ExecuteNonQuery();

            conn2.Close();
            //doc.LoadXml(ed.GetString(Convert.FromBase64String("PHNhbWxwOlJlc3BvbnNlIElEPSJfNTNkNjY1OTQtNWNiZi00NWJiLWI1OWYtOGFmZmNiZjI4NjAwIiBWZXJzaW9uPSIyLjAiIElzc3VlSW5zdGFudD0iMjAyMC0wNi0yNlQwNzo1MjowOC4wNjFaIiBEZXN0aW5hdGlvbj0iaHR0cHM6Ly93d3cubWVzb3AuaW4vU1NPL0NvbnN1bWUuYXNweCIgQ29uc2VudD0idXJuOm9hc2lzOm5hbWVzOnRjOlNBTUw6Mi4wOmNvbnNlbnQ6dW5zcGVjaWZpZWQiIEluUmVzcG9uc2VUbz0iXzlhOGJiMzEyLTM0YjAtNDcxMy04YjI4LTM2MWI5ZjljZDg0YiIgeG1sbnM6c2FtbHA9InVybjpvYXNpczpuYW1lczp0YzpTQU1MOjIuMDpwcm90b2NvbCI+PElzc3VlciB4bWxucz0idXJuOm9hc2lzOm5hbWVzOnRjOlNBTUw6Mi4wOmFzc2VydGlvbiI+aHR0cDovL3N0cy5tYWhpbmRyYS5jb20vYWRmcy9zZXJ2aWNlcy90cnVzdDwvSXNzdWVyPjxzYW1scDpTdGF0dXM+PHNhbWxwOlN0YXR1c0NvZGUgVmFsdWU9InVybjpvYXNpczpuYW1lczp0YzpTQU1MOjIuMDpzdGF0dXM6U3VjY2VzcyIgLz48L3NhbWxwOlN0YXR1cz48QXNzZXJ0aW9uIElEPSJfODE2Y2VlYmMtZTE0Zi00NTZhLWFiNzItZDA5ZjMxODA0MGE5IiBJc3N1ZUluc3RhbnQ9IjIwMjAtMDYtMjZUMDc6NTI6MDguMDYxWiIgVmVyc2lvbj0iMi4wIiB4bWxucz0idXJuOm9hc2lzOm5hbWVzOnRjOlNBTUw6Mi4wOmFzc2VydGlvbiI+PElzc3Vlcj5odHRwOi8vc3RzLm1haGluZHJhLmNvbS9hZGZzL3NlcnZpY2VzL3RydXN0PC9Jc3N1ZXI+PGRzOlNpZ25hdHVyZSB4bWxuczpkcz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC8wOS94bWxkc2lnIyI+PGRzOlNpZ25lZEluZm8+PGRzOkNhbm9uaWNhbGl6YXRpb25NZXRob2QgQWxnb3JpdGhtPSJodHRwOi8vd3d3LnczLm9yZy8yMDAxLzEwL3htbC1leGMtYzE0biMiIC8+PGRzOlNpZ25hdHVyZU1ldGhvZCBBbGdvcml0aG09Imh0dHA6Ly93d3cudzMub3JnLzIwMDEvMDQveG1sZHNpZy1tb3JlI3JzYS1zaGEyNTYiIC8+PGRzOlJlZmVyZW5jZSBVUkk9IiNfODE2Y2VlYmMtZTE0Zi00NTZhLWFiNzItZDA5ZjMxODA0MGE5Ij48ZHM6VHJhbnNmb3Jtcz48ZHM6VHJhbnNmb3JtIEFsZ29yaXRobT0iaHR0cDovL3d3dy53My5vcmcvMjAwMC8wOS94bWxkc2lnI2VudmVsb3BlZC1zaWduYXR1cmUiIC8+PGRzOlRyYW5zZm9ybSBBbGdvcml0aG09Imh0dHA6Ly93d3cudzMub3JnLzIwMDEvMTAveG1sLWV4Yy1jMTRuIyIgLz48L2RzOlRyYW5zZm9ybXM+PGRzOkRpZ2VzdE1ldGhvZCBBbGdvcml0aG09Imh0dHA6Ly93d3cudzMub3JnLzIwMDEvMDQveG1sZW5jI3NoYTI1NiIgLz48ZHM6RGlnZXN0VmFsdWU+ZG5qVzF2WkJtTXhPeGMxQU5JSzlDdk90MzFYdW5VdDBDeTFVVjlDVVVpVT08L2RzOkRpZ2VzdFZhbHVlPjwvZHM6UmVmZXJlbmNlPjwvZHM6U2lnbmVkSW5mbz48ZHM6U2lnbmF0dXJlVmFsdWU+Z0tCWmo5MWFiQlBmdm9CS29PanAzdUphdWF0d2Z5WVJmYnNxT1h5alF0dTNJL2c5TWVXOGlHb0NIcUswQmx4WFZ0akZHT2VKNGlzVTBkczhIdDJhSklETVllYzR4R2lMcVVYNE1hb1VpTVFwSFQ2b2VzaTc4NXEzYXBjc0d5VDN5bDZNTTVQN3UvR3hrTzZuTGdlVk5KS1pZUWNSOEhIdW15cFVaeGExVk5tc1QwUnczcG1HS3Y0UDVmL2txOWVWb3pnSlFiWmI0cmg2a2N6Q0ZjYVFhQTZYU29GKzdiUFNrWjdZa1p6eE9uTVJDMGc1dW5KbE9QNlFoTWNZTUlFU0NRQWlYWk1ESEdzcm9TdWVSOWl2MGhWRG11K3VqeGJBR200NDdjZHBDamcwaXVYaUFYT1l2bjJUT0NZb3ozRXo0N2pXMllMZzdpM0svTkh6dFRMaEZ3PT08L2RzOlNpZ25hdHVyZVZhbHVlPjxLZXlJbmZvIHhtbG5zPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwLzA5L3htbGRzaWcjIj48ZHM6WDUwOURhdGE+PGRzOlg1MDlDZXJ0aWZpY2F0ZT5NSUlDM0RDQ0FjU2dBd0lCQWdJUUdVZS95NStRYjV0TjRDOWN6SUVVZlRBTkJna3Foa2lHOXcwQkFRc0ZBREFxTVNnd0pnWURWUVFERXg5QlJFWlRJRk5wWjI1cGJtY2dMU0J6ZEhNdWJXRm9hVzVrY21FdVkyOXRNQjRYRFRFNU1EUXdPVEUxTXpFeU1Wb1hEVEl4TURRd09ERTFNekV5TVZvd0tqRW9NQ1lHQTFVRUF4TWZRVVJHVXlCVGFXZHVhVzVuSUMwZ2MzUnpMbTFoYUdsdVpISmhMbU52YlRDQ0FTSXdEUVlKS29aSWh2Y05BUUVCQlFBRGdnRVBBRENDQVFvQ2dnRUJBTDNUd3lBamxlQXhOV3ZrbWU2dzRCaXFZYllXU1BwWFl6RkVxQXhsVUw2WmVuTWNET0NHMzFLK2Zwc0VmZWJqMGlScHdsZitpay8vaURqK2VhMEhhZXJwWU9Jc1JQUWhPQmVkejJ0TjhGVFd6aXNJN3g1NEZna1hROENaMDdtSXNKbFFVc0J1RXRkV1NqdkhkeVd1OUJ0T0F6L01hM1FzbGFzdHNDd000dlQ3b0NyV3FJcVpkbkFaL2JRWEZoU3VqY3JSdDk4dnVDak5NREZldlZvcWtUMmpoV1RQbUh2Q2NTRGRFVGczVFNKSkNTQXAyM3dyUTU2WjhjdFFDQVlQRzI0TnF2ckRaeWZXTUF3Q29ud2had2dRKzd0YVY5RlVFdzVFNzM5Z1hoT2lmcjZPblprVy9LbktFMnU0WTgyM2VZelgzRVJxSWNLOVFVV0ZKOWU4VU1VQ0F3RUFBVEFOQmdrcWhraUc5dzBCQVFzRkFBT0NBUUVBckQreFJLbDJzQ1VTb1NsaisrVnlZUEFIbytPZitrQkZmUUNWMDhmTVFuMTlkczhreUF4TkJrcXMydjZVTmY5bDhkRks5M0pPWjlXWjMvV0dRU3BWSmxCTTJCUXQrbXlGOUJ4blUzWlZhVXhCakplV2E3dit3ZEd5Qld4K3U5VVNCaWUrb25pcldIdXp0MFZUSVRxU3pNV3N3YkhaVzQvdzRNaXNrTFNXOS96U0kwZnFwTG13SHEzcXRjSjRvUU43cUl4OEpsWkFqM3dlN0RVR3d1RzVGY1BuY3gwYkY0VWs5NXpvWVlQYUxZWXowZWQ2WEwwYjRaZXJXNmw5QWkyakhFU3VTNWk4N1pUM3k1bTJ2OE9oaDBYRXNRRnNPRzNVUHpLeGF3Qk9LblpweXV0K3dMSjR2a1dzckhnWGVQMVBiTDFTV3BwNTJXNisyS3JNVlcweC9RPT08L2RzOlg1MDlDZXJ0aWZpY2F0ZT48L2RzOlg1MDlEYXRhPjwvS2V5SW5mbz48L2RzOlNpZ25hdHVyZT48U3ViamVjdD48U3ViamVjdENvbmZpcm1hdGlvbiBNZXRob2Q9InVybjpvYXNpczpuYW1lczp0YzpTQU1MOjIuMDpjbTpiZWFyZXIiPjxTdWJqZWN0Q29uZmlybWF0aW9uRGF0YSBJblJlc3BvbnNlVG89Il85YThiYjMxMi0zNGIwLTQ3MTMtOGIyOC0zNjFiOWY5Y2Q4NGIiIE5vdE9uT3JBZnRlcj0iMjAyMC0wNi0yNlQwNzo1NzowOC4wNjFaIiBSZWNpcGllbnQ9Imh0dHBzOi8vd3d3Lm1lc29wLmluL1NTTy9Db25zdW1lLmFzcHgiIC8+PC9TdWJqZWN0Q29uZmlybWF0aW9uPjwvU3ViamVjdD48Q29uZGl0aW9ucyBOb3RCZWZvcmU9IjIwMjAtMDYtMjZUMDc6NTI6MDguMDYxWiIgTm90T25PckFmdGVyPSIyMDIwLTA2LTI2VDA4OjUyOjA4LjA2MVoiPjxBdWRpZW5jZVJlc3RyaWN0aW9uPjxBdWRpZW5jZT5odHRwczovL3d3dy5tZXNvcC5pbi9TU08vRGVmYXVsdC5hc3B4PC9BdWRpZW5jZT48L0F1ZGllbmNlUmVzdHJpY3Rpb24+PC9Db25kaXRpb25zPjxBdHRyaWJ1dGVTdGF0ZW1lbnQ+PEF0dHJpYnV0ZSBOYW1lPSJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy91cG4iPjxBdHRyaWJ1dGVWYWx1ZT5CT1JTSkFZLUNPTlRAbWFoaW5kcmEuY29tPC9BdHRyaWJ1dGVWYWx1ZT48L0F0dHJpYnV0ZT48L0F0dHJpYnV0ZVN0YXRlbWVudD48QXV0aG5TdGF0ZW1lbnQgQXV0aG5JbnN0YW50PSIyMDIwLTA2LTI2VDA3OjA2OjE0LjM3MVoiPjxBdXRobkNvbnRleHQ+PEF1dGhuQ29udGV4dENsYXNzUmVmPnVybjpmZWRlcmF0aW9uOmF1dGhlbnRpY2F0aW9uOndpbmRvd3M8L0F1dGhuQ29udGV4dENsYXNzUmVmPjwvQXV0aG5Db250ZXh0PjwvQXV0aG5TdGF0ZW1lbnQ+PC9Bc3NlcnRpb24+PC9zYW1scDpSZXNwb25zZT4=")));
            //doc.LoadXml(ed.GetString(Convert.FromBase64String("PHNhbWxwOlJlc3BvbnNlIElEPSJfZDA1ODZmMWUtNjVlMi00NjU0LWFmNDgtYmNkOTk5ZWMwZTAzIiBWZXJzaW9uPSIyLjAiIElzc3VlSW5zdGFudD0iMjAyMS0wMy0xNVQxNzo1Mjo1NS45MjZaIiBEZXN0aW5hdGlvbj0iaHR0cHM6Ly93d3cubWVzb3AuaW4vU1NPL0NvbnN1bWUuYXNweCIgQ29uc2VudD0idXJuOm9hc2lzOm5hbWVzOnRjOlNBTUw6Mi4wOmNvbnNlbnQ6dW5zcGVjaWZpZWQiIEluUmVzcG9uc2VUbz0iX2M5MTRjMjI0LTY5MmQtNGFhZS1iMzM1LWY0YmI5ZGJiMTMwZiIgeG1sbnM6c2FtbHA9InVybjpvYXNpczpuYW1lczp0YzpTQU1MOjIuMDpwcm90b2NvbCI + PElzc3VlciB4bWxucz0idXJuOm9hc2lzOm5hbWVzOnRjOlNBTUw6Mi4wOmFzc2VydGlvbiI + aHR0cDovL3N0cy5tYWhpbmRyYS5jb20vYWRmcy9zZXJ2aWNlcy90cnVzdDwvSXNzdWVyPjxzYW1scDpTdGF0dXM + PHNhbWxwOlN0YXR1c0NvZGUgVmFsdWU9InVybjpvYXNpczpuYW1lczp0YzpTQU1MOjIuMDpzdGF0dXM6U3VjY2VzcyIgLz48L3NhbWxwOlN0YXR1cz48QXNzZXJ0aW9uIElEPSJfMWJkODI4NTUtMTk1MC00ZTgxLTg0MmQtNzM2MmI0NWQ1MTk0IiBJc3N1ZUluc3RhbnQ9IjIwMjEtMDMtMTVUMTc6NTI6NTUuOTEwWiIgVmVyc2lvbj0iMi4wIiB4bWxucz0idXJuOm9hc2lzOm5hbWVzOnRjOlNBTUw6Mi4wOmFzc2VydGlvbiI + PElzc3Vlcj5odHRwOi8vc3RzLm1haGluZHJhLmNvbS9hZGZzL3NlcnZpY2VzL3RydXN0PC9Jc3N1ZXI + PGRzOlNpZ25hdHVyZSB4bWxuczpkcz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC8wOS94bWxkc2lnIyI + PGRzOlNpZ25lZEluZm8 + PGRzOkNhbm9uaWNhbGl6YXRpb25NZXRob2QgQWxnb3JpdGhtPSJodHRwOi8vd3d3LnczLm9yZy8yMDAxLzEwL3htbC1leGMtYzE0biMiIC8 + PGRzOlNpZ25hdHVyZU1ldGhvZCBBbGdvcml0aG09Imh0dHA6Ly93d3cudzMub3JnLzIwMDEvMDQveG1sZHNpZy1tb3JlI3JzYS1zaGEyNTYiIC8 + PGRzOlJlZmVyZW5jZSBVUkk9IiNfMWJkODI4NTUtMTk1MC00ZTgxLTg0MmQtNzM2MmI0NWQ1MTk0Ij48ZHM6VHJhbnNmb3Jtcz48ZHM6VHJhbnNmb3JtIEFsZ29yaXRobT0iaHR0cDovL3d3dy53My5vcmcvMjAwMC8wOS94bWxkc2lnI2VudmVsb3BlZC1zaWduYXR1cmUiIC8 + PGRzOlRyYW5zZm9ybSBBbGdvcml0aG09Imh0dHA6Ly93d3cudzMub3JnLzIwMDEvMTAveG1sLWV4Yy1jMTRuIyIgLz48L2RzOlRyYW5zZm9ybXM + PGRzOkRpZ2VzdE1ldGhvZCBBbGdvcml0aG09Imh0dHA6Ly93d3cudzMub3JnLzIwMDEvMDQveG1sZW5jI3NoYTI1NiIgLz48ZHM6RGlnZXN0VmFsdWU + R1FLajVMK21xT0FYVFhoVDFMdEk5eU1ZTUdENkd3TzJiQ3RPYllPcmMzZz08L2RzOkRpZ2VzdFZhbHVlPjwvZHM6UmVmZXJlbmNlPjwvZHM6U2lnbmVkSW5mbz48ZHM6U2lnbmF0dXJlVmFsdWU + TXUvNUZ2T3NGRWdVa3VQb3pmcWdWdEthYkpiU1ZlZzRCWEJnc08wVytaalk0MUNNb1Z4K3lGeSswNUlIaDFVNitsNzJNVFFPaVJLT2ZWOWFVZmhMVXB4NUFGTU1YS0JpbGVEb08wRFp1WTJjQWpnZjVjNHk4KzhFazVBNUtiYXRqZ1BnRHI5anFGaGFWYTU3L3pvZU9XbC84NUI2M3BkaTlpVVlhOE03clRVUEtOb29pWmYyYzFmRVlEWWNacEp1TXA2ZGE1S0pSeHhHV0NjRVdENTFVL1NwME4vdmZOaGRIclJqZHQ3WURrYXZydys1amtYU1RaWFZYSTNidHcrRGhhdzNGcVVSeTd2bnJ3TFJQUGhIYnBSNVY3NEliYjNqQ0ZBN0RUS0E3Y1FSVVNHRUFuTTNEMWF1SHJTMXNneG9CZTM1cGgxQzJNbHpRR1RwRjhHNURBPT08L2RzOlNpZ25hdHVyZVZhbHVlPjxLZXlJbmZvIHhtbG5zPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwLzA5L3htbGRzaWcjIj48ZHM6WDUwOURhdGE + PGRzOlg1MDlDZXJ0aWZpY2F0ZT5NSUlDM0RDQ0FjU2dBd0lCQWdJUUdVZS95NStRYjV0TjRDOWN6SUVVZlRBTkJna3Foa2lHOXcwQkFRc0ZBREFxTVNnd0pnWURWUVFERXg5QlJFWlRJRk5wWjI1cGJtY2dMU0J6ZEhNdWJXRm9hVzVrY21FdVkyOXRNQjRYRFRFNU1EUXdPVEUxTXpFeU1Wb1hEVEl4TURRd09ERTFNekV5TVZvd0tqRW9NQ1lHQTFVRUF4TWZRVVJHVXlCVGFXZHVhVzVuSUMwZ2MzUnpMbTFoYUdsdVpISmhMbU52YlRDQ0FTSXdEUVlKS29aSWh2Y05BUUVCQlFBRGdnRVBBRENDQVFvQ2dnRUJBTDNUd3lBamxlQXhOV3ZrbWU2dzRCaXFZYllXU1BwWFl6RkVxQXhsVUw2WmVuTWNET0NHMzFLK2Zwc0VmZWJqMGlScHdsZitpay8vaURqK2VhMEhhZXJwWU9Jc1JQUWhPQmVkejJ0TjhGVFd6aXNJN3g1NEZna1hROENaMDdtSXNKbFFVc0J1RXRkV1NqdkhkeVd1OUJ0T0F6L01hM1FzbGFzdHNDd000dlQ3b0NyV3FJcVpkbkFaL2JRWEZoU3VqY3JSdDk4dnVDak5NREZldlZvcWtUMmpoV1RQbUh2Q2NTRGRFVGczVFNKSkNTQXAyM3dyUTU2WjhjdFFDQVlQRzI0TnF2ckRaeWZXTUF3Q29ud2had2dRKzd0YVY5RlVFdzVFNzM5Z1hoT2lmcjZPblprVy9LbktFMnU0WTgyM2VZelgzRVJxSWNLOVFVV0ZKOWU4VU1VQ0F3RUFBVEFOQmdrcWhraUc5dzBCQVFzRkFBT0NBUUVBckQreFJLbDJzQ1VTb1NsaisrVnlZUEFIbytPZitrQkZmUUNWMDhmTVFuMTlkczhreUF4TkJrcXMydjZVTmY5bDhkRks5M0pPWjlXWjMvV0dRU3BWSmxCTTJCUXQrbXlGOUJ4blUzWlZhVXhCakplV2E3dit3ZEd5Qld4K3U5VVNCaWUrb25pcldIdXp0MFZUSVRxU3pNV3N3YkhaVzQvdzRNaXNrTFNXOS96U0kwZnFwTG13SHEzcXRjSjRvUU43cUl4OEpsWkFqM3dlN0RVR3d1RzVGY1BuY3gwYkY0VWs5NXpvWVlQYUxZWXowZWQ2WEwwYjRaZXJXNmw5QWkyakhFU3VTNWk4N1pUM3k1bTJ2OE9oaDBYRXNRRnNPRzNVUHpLeGF3Qk9LblpweXV0K3dMSjR2a1dzckhnWGVQMVBiTDFTV3BwNTJXNisyS3JNVlcweC9RPT08L2RzOlg1MDlDZXJ0aWZpY2F0ZT48L2RzOlg1MDlEYXRhPjwvS2V5SW5mbz48L2RzOlNpZ25hdHVyZT48U3ViamVjdD48U3ViamVjdENvbmZpcm1hdGlvbiBNZXRob2Q9InVybjpvYXNpczpuYW1lczp0YzpTQU1MOjIuMDpjbTpiZWFyZXIiPjxTdWJqZWN0Q29uZmlybWF0aW9uRGF0YSBJblJlc3BvbnNlVG89Il9jOTE0YzIyNC02OTJkLTRhYWUtYjMzNS1mNGJiOWRiYjEzMGYiIE5vdE9uT3JBZnRlcj0iMjAyMS0wMy0xNVQxNzo1Nzo1NS45MjZaIiBSZWNpcGllbnQ9Imh0dHBzOi8vd3d3Lm1lc29wLmluL1NTTy9Db25zdW1lLmFzcHgiIC8 + PC9TdWJqZWN0Q29uZmlybWF0aW9uPjwvU3ViamVjdD48Q29uZGl0aW9ucyBOb3RCZWZvcmU9IjIwMjEtMDMtMTVUMTc6NTI6NTUuOTEwWiIgTm90T25PckFmdGVyPSIyMDIxLTAzLTE1VDE4OjUyOjU1LjkxMFoiPjxBdWRpZW5jZVJlc3RyaWN0aW9uPjxBdWRpZW5jZT5odHRwczovL3d3dy5tZXNvcC5pbi9TU08vRGVmYXVsdC5hc3B4PC9BdWRpZW5jZT48L0F1ZGllbmNlUmVzdHJpY3Rpb24 + PC9Db25kaXRpb25zPjxBdHRyaWJ1dGVTdGF0ZW1lbnQ + PEF0dHJpYnV0ZSBOYW1lPSJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy91cG4iPjxBdHRyaWJ1dGVWYWx1ZT4yMDM0NDJAbWFoaW5kcmEuY29tPC9BdHRyaWJ1dGVWYWx1ZT48L0F0dHJpYnV0ZT48L0F0dHJpYnV0ZVN0YXRlbWVudD48QXV0aG5TdGF0ZW1lbnQgQXV0aG5JbnN0YW50PSIyMDIxLTAzLTE1VDE3OjE5OjQ2LjIwNFoiPjxBdXRobkNvbnRleHQ + PEF1dGhuQ29udGV4dENsYXNzUmVmPnVybjpvYXNpczpuYW1lczp0YzpTQU1MOjIuMDphYzpjbGFzc2VzOlBhc3N3b3JkUHJvdGVjdGVkVHJhbnNwb3J0PC9BdXRobkNvbnRleHRDbGFzc1JlZj48L0F1dGhuQ29udGV4dD48L0F1dGhuU3RhdGVtZW50PjwvQXNzZXJ0aW9uPjwvc2FtbHA6UmVzcG9uc2U+")));
            XmlNamespaceManager manager = new XmlNamespaceManager(doc.NameTable);
            manager.AddNamespace("saml", "urn:oasis:names:tc:SAML:2.0:assertion");
            manager.AddNamespace("samlp", "urn:oasis:names:tc:SAML:2.0:protocol");

            var status = doc.FirstChild["samlp:Status"].FirstChild.Attributes["Value"].Value;
            string toBeSearched = "status:";



            if (status.Substring(status.IndexOf(toBeSearched) + toBeSearched.Length) == "Success")
            {
                //XmlNodeList nodes = doc.GetElementsByTagName("AttributeValue");
                XmlNodeList nodes = doc.GetElementsByTagName("NameID");
                string user = nodes[0].InnerText.Split('@')[0];

                //success check

                conn2.Open();

                SqlCommand cmd1 = new SqlCommand();
                cmd1.Connection = conn2;
                cmd1.CommandText = "INSERT INTO dbo.T ([user]) VALUES (@param1)";

                cmd1.Parameters.AddWithValue("@param1", "success : "+user);

                cmd1.ExecuteNonQuery();

                conn2.Close();
                if (user == "TEMP1")
                    user = "Emp001";
                //Response.Redirect("https://uat.mesop.in/#/sso-redirect?id=" + System.Net.WebUtility.UrlEncode(EncryptT.EncryptStringAES(user)), false);
                Response.Redirect("https://mesop-uat.m-devsecops.com/#/sso-redirect?id=" + System.Net.WebUtility.UrlEncode(EncryptT.EncryptStringAES(user)), false);
                //Response.Redirect("https://uat.mesop.in/#/sso-redirect?id=" + user, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            else
            {
                using (StreamWriter writetext = new StreamWriter("write.txt"))
                {
                    writetext.WriteLine("-------------------fail------------------------------------------------");
                }
            }
            //}
            //else
            //{
            //    Response.Redirect("https://www.mesop.in/#/login", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //}
        }
        catch (Exception ex)
        {
            //Response.Redirect("https://www.mesop.in/#/login", false);



            //using (StreamWriter writetext = new StreamWriter(Server.MapPath("~/write.txt")))
            //{
            //    writetext.WriteLine(ex.InnerException.ToString());
            //}

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
