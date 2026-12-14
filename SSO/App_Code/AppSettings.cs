using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for AppSettings
/// </summary>
public class AppSettings
{
    //public string assertionConsumerServiceUrl = "http://localhost:49573/SamlConsumer/Consume.aspx";
    //public string issuer = "test-app";

    //public string assertionConsumerServiceUrl = "https://samvaad.mahindra.com/360DegreeFeedback/saml";
    //public string issuer = "https://samvaad.mahindra.com/360DegreeFeedback/";

    //public string assertionConsumerServiceUrl = "https://uat.mesop.in/SSO/Consume.aspx";
    //public string issuer = "https://uat.mesop.in/SSO/Default.aspx";

    //public string assertionConsumerServiceUrl = "https://www.mesop.in/SSO/Consume.aspx";
    //public string issuer = "https://www.mesop.in/SSO/Default.aspx";

    public string assertionConsumerServiceUrl = "https://mesop-uat.m-devsecops.com/SSO/Consume.aspx";
    public string issuer = "https://mesop-uat.m-devsecops.com/SSO/Default.aspx";

    //public string assertionConsumerServiceUrl = "https://mapps.mahindra.com/samlOauthIntegration/login";
    //public string issuer = "https://mapps.mahindra.com/samlOauthIntegration/";

    //public string assertionConsumerServiceUrl = "https://sts.mahindra.com/adfs/ls/";
    //public string issuer = "mahindrarise.com";
}
