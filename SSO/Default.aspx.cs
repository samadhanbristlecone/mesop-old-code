using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;


using OneLogin.Saml;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string u = EncryptT.DecryptStringAES(System.Net.WebUtility.UrlDecode("loM99aYi1w3gktLmxCTi0A%3D%3D"));
        //Response.Write("vevrev");
        AccountSettings accountSettings = new AccountSettings();

        OneLogin.Saml.AuthRequest req = new AuthRequest(new AppSettings(), accountSettings);
        ////request.Headers.Add(HttpRequestHeader.AcceptEncoding, "gzip, deflate");
        try
        {
            ////Response.Redirect("https://sts.mahindra.com/adfs/ls/?SAMLRequest=lZJdT8IwFIb%2FytL77ltgDVuCEOMSlAWmF96YUg7QZG1nT%2BfHv3cMTfRCEm%2FPOX2fJ286Ra6als06d9RreOkAnfeuGo1sWOSks5oZjhKZ5gqQOcE2s7sli%2F2QtdY4I0xDvHKRk%2Bf9KIzGibiik3EGNJ1sE7rNBNA4i5MURmmYZRPiPYJFaXRO%2BoT%2BIWIHpUbHtetHYRzSMKJJVIdjFscsSZ%2BIV31hrqXeSX247LQ9HyG7reuKVqtNTbwZIljXQ%2BdGY6fAbsC%2BSgEP62VOjs61yIJA8bZFX%2FFjH2C5L4wKThWseF9NqR0cLD9FBI05SE2K6WnJBn37o7HLcvxbhBT%2FxU6DH8AzvWX3PaFcVKaR4sO7MVZx97dA5EfDRO7ofjhlncYWhNxL2PUlNY15m1vgDnLibAckKM7Q39%2Bj%2BAQ%3D");
            Response.Redirect(accountSettings.idp_sso_target_url + "?SAMLRequest=" + Server.UrlEncode(req.GetRequest1(AuthRequest.AuthRequestFormat.Base64)),false);// +"&RelayState=https://www.mahindrarise.com/get_rise.php");
            Context.ApplicationInstance.CompleteRequest();
            ////Response.Redirect(accountSettings.idp_sso_target_url + "?SAMLRequest=" + req.GetRequest(AuthRequest.AuthRequestFormat.Base64)); // +"&RelayState=https://www.mahindrarise.com/get_rise.php");
        }
        catch (Exception ex)
        {
            //Response.Redirect("https://mesop-uat.m-devsecops.com/#/login", false);
            Response.Redirect("https://www.mesop.in/#/login", false);
            Context.ApplicationInstance.CompleteRequest();
        }


        ////// replace with an instance of the users account.
        //////AccountSettings accountSettings = new AccountSettings();

        //OneLogin.Saml.Response samlResponse = new Response(accountSettings);
        //samlResponse.LoadXmlFromBase64(Request.Form["SAMLResponse"]);

        //if (samlResponse.IsValid())
        //{
        //    Response.Write("OK!");
        //    Response.Write(samlResponse.GetNameID());
        //}
        //else
        //{
        //    Response.Write("Failed");
        //}

    }
}
