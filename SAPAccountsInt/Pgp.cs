//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;

using DidiSoft.Pgp;
using DidiSoft.Pgp.Exceptions;
//using OfficeOpenXml;
//using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Xml.Serialization;

//namespace DepotPlantCommon
namespace ESOP
{
    public static class ResponseCode
    {
        public static string Fail = "100";

        public static string Success = "200";

        public static string Error = "300";

        public static string Upgrade = "400";

        public static string Other = "500";
    }

    public static class ResponseMessage
    {
        public static string InvalidInput = "Invalid input data.";
    }

    public static class Common
    {

        public static string BaseURL = WebConfigurationManager.AppSettings.Get("baseUrl");

        public static string LogoPath = WebConfigurationManager.AppSettings.Get("LogoPath");

        public static string PDIDetails = WebConfigurationManager.AppSettings.Get("PDIDetails"); 

        public static string ClaimDetails = WebConfigurationManager.AppSettings.Get("ClaimDetails");

        public static string PDIDetailsSavePath = WebConfigurationManager.AppSettings.Get("PDIDetailsSavePath");

        public static string PDIDetailsGetPath = WebConfigurationManager.AppSettings.Get("baseUrl") + WebConfigurationManager.AppSettings.Get("PDIDetailsGetPath");

        public static string FilesGetPath = WebConfigurationManager.AppSettings.Get("baseUrl") + WebConfigurationManager.AppSettings.Get("FilesGetPath");

        public static string SuccessResponse = string.Format("${0}", ResponseCode.Success);

        public static string FailResponseFormat = "${0}-{1}";

        public static string PDIItemHtmlPath = WebConfigurationManager.AppSettings.Get("PDIItemHtmlPath");

        public static string PDIImageHtmlPath = WebConfigurationManager.AppSettings.Get("PDIImageHtmlPath");

        public static string ClaimPartsHtmlPath = WebConfigurationManager.AppSettings.Get("ClaimPartsHtmlPath");

        public static string WarrantyClaimLabourHtmlPath = WebConfigurationManager.AppSettings.Get("WarrantyClaimLabourHtmlPath");

        public static string InvoiceDetails = WebConfigurationManager.AppSettings.Get("InvoiceDetails");

        public static string InvoicePartsHtmlPath = WebConfigurationManager.AppSettings.Get("InvoicePartsHtmlPath");

        public static string InvoiceLabourHtmlPath = WebConfigurationManager.AppSettings.Get("InvoiceLabourHtmlPath");

        public static string CreditNoteDetails = WebConfigurationManager.AppSettings.Get("CreditNoteDetails");

        public static string CreditNotePartsHtmlPath = WebConfigurationManager.AppSettings.Get("CreditNotePartsHtmlPath");

        public static string PGP_CDMSPrivateKeyPath = Convert.ToString(WebConfigurationManager.AppSettings.Get("PGP_CDMSPrivateKeyPath"));

        public static string PGP_CDMSPassPhrase = Convert.ToString(WebConfigurationManager.AppSettings.Get("PGP_CDMSPassPhrase"));

        public static string ConnStr = Convert.ToString(WebConfigurationManager.AppSettings.Get("constrsap"));

        public static string PDIImagePath = WebConfigurationManager.AppSettings.Get("PDIImagePath");

        public static string SAPresponseSuccessMessage = WebConfigurationManager.AppSettings.Get("SAPresponseSuccessMessage");

        public static string ESignPathTemp = WebConfigurationManager.AppSettings.Get("ESignPathTemp");

        public static string ESignPath = WebConfigurationManager.AppSettings.Get("ESignPath");

        public static string FormatDate(string str)

        {

            var date = Convert.ToDateTime(str, CultureInfo.CurrentCulture).ToString("dd-MM-yyyy hh:MM:ss");
            
            string frmFormat = "dd-MM-yyyy hh:mm:ss";

            string toFormat = ConfigurationManager.AppSettings["dateFormat"];

            //DateTime? returnDate = null;

            DateTime d = DateTime.MinValue;

            if (!string.IsNullOrWhiteSpace(str))

                DateTime.TryParseExact(date, new[] { frmFormat }, CultureInfo.InvariantCulture, DateTimeStyles.None, out d);

            string result = d.ToString(toFormat, CultureInfo.InvariantCulture);

            //returnDate = Convert.ToDateTime(result, System.Globalization.CultureInfo.InvariantCulture);

            return result;

        }

        public static string FormatDateForSQL(string str)
        {
            string frmFormat = ConfigurationManager.AppSettings["mobileDateFormat"];

            string toFormat = ConfigurationManager.AppSettings["sqlDateFormat"];

            //DateTime? returnDate = null;

            DateTime d = DateTime.MinValue;

            if (!string.IsNullOrWhiteSpace(str))

                DateTime.TryParseExact(str, new[] { frmFormat }, CultureInfo.InvariantCulture, DateTimeStyles.None, out d);

            string result = d.ToString(toFormat, CultureInfo.InvariantCulture);

            //returnDate = Convert.ToDateTime(result, System.Globalization.CultureInfo.InvariantCulture);

            return result;

        }
        
        public static string FormatDateForSQLFromWeb(string str)

        {

            string frmFormat = "dd/MM/yyyy";

            string toFormat = ConfigurationManager.AppSettings["sqlDateFormatForWeb"];

            //DateTime? returnDate = null;

            DateTime d = DateTime.MinValue;

            if (!string.IsNullOrWhiteSpace(str))

                DateTime.TryParseExact(str, new[] { frmFormat }, CultureInfo.InvariantCulture, DateTimeStyles.None, out d);

            string result = d.ToString(toFormat, CultureInfo.InvariantCulture);

            //returnDate = Convert.ToDateTime(result, System.Globalization.CultureInfo.InvariantCulture);

            return result;

        }
        
        public static string FormatClaimPartDate(string str)

        {

            string result = "";

            string[] dateparts = str.Split('-');

            result = dateparts[1] + "-" + dateparts[0] + "-" + dateparts[2].Substring(2, 2);

            return result;

        }
        
        public static string FormatDateCCM(string str)

        {

            string frmFormat = "dd-MM-yyyy";

            string toFormat = "MM/dd/yyyy";

            //DateTime? returnDate = null;

            DateTime d = DateTime.MinValue;

            if (!string.IsNullOrWhiteSpace(str))

                DateTime.TryParseExact(str, new[] { frmFormat }, CultureInfo.InvariantCulture, DateTimeStyles.None, out d);

            string result = d.ToString(toFormat, CultureInfo.InvariantCulture);

            //returnDate = Convert.ToDateTime(result, System.Globalization.CultureInfo.InvariantCulture);

            return result;

        }
        
        #region convert number to words

        public static string ConvertToWords(string numb)

        {

            string val = "", wholeNo = numb, points = "", andStr = "", pointStr = "";

            String endStr = "Only";

            try

            {

                int decimalPlace = numb.IndexOf(".");

                if (decimalPlace > 0)

                {

                    wholeNo = numb.Substring(0, decimalPlace);

                    points = numb.Substring(decimalPlace + 1);

                    if (Convert.ToInt32(points) > 0)

                    {

                        andStr = "and";// just to separate whole numbers from points/cents   

                        endStr = "Paisa " + endStr;//Cents   

                        pointStr = ConvertDecimals(points);

                    }

                }

                val = String.Format("{0} {1}{2} {3}", ConvertWholeNumber(wholeNo).Trim(), andStr, pointStr, endStr);

            }

            catch { }

            return val;

        }



        private static string ConvertDecimals(string number)

        {

            String cd = "", digit = "", engOne = "";

            for (int i = 0; i < number.Length; i++)

            {

                digit = number[i].ToString();

                if (digit.Equals("0"))

                {

                    engOne = "Zero";

                }

                else

                {

                    engOne = GetOnes(digit);

                }

                cd += " " + engOne;

            }

            return cd;

        }



        private static string ConvertWholeNumber(string Number)

        {

            string word = "";

            try

            {

                bool beginsZero = false;//tests for 0XX   

                bool isDone = false;//test if already translated   

                double dblAmt = (Convert.ToDouble(Number));

                //if ((dblAmt > 0) && number.StartsWith("0"))   

                if (dblAmt > 0)

                {//test for zero or digit zero in a nuemric   

                    beginsZero = Number.StartsWith("0");



                    int numDigits = Number.Length;

                    int pos = 0;//store digit grouping   

                    String place = "";//digit grouping name:hundres,thousand,etc...   

                    switch (numDigits)

                    {

                        case 1://ones' range   



                            word = GetOnes(Number);

                            isDone = true;

                            break;

                        case 2://tens' range   

                            word = GetOnes(Number);

                            isDone = true;

                            break;

                        case 3://hundreds' range   

                            pos = (numDigits % 3) + 1;

                            place = " Hundred ";

                            break;

                        case 4://thousands' range   

                        case 5:

                        case 6:

                            pos = (numDigits % 4) + 1;

                            place = " Thousand ";

                            break;

                        case 7://millions' range   

                        case 8:

                        case 9:

                            pos = (numDigits % 7) + 1;

                            place = " Million ";

                            break;

                        case 10://Billions's range   

                        case 11:

                        case 12:



                            pos = (numDigits % 10) + 1;

                            place = " Billion ";

                            break;

                        //add extra case options for anything above Billion...   

                        default:

                            isDone = true;

                            break;

                    }

                    if (!isDone)

                    {//if transalation is not done, continue...(Recursion comes in now!!)   

                        if (Number.Substring(0, pos) != "0" && Number.Substring(pos) != "0")

                        {

                            try

                            {

                                word = ConvertWholeNumber(Number.Substring(0, pos)) + place + ConvertWholeNumber(Number.Substring(pos));

                            }

                            catch { }

                        }

                        else

                        {

                            word = ConvertWholeNumber(Number.Substring(0, pos)) + ConvertWholeNumber(Number.Substring(pos));

                        }



                        //check for trailing zeros   

                        //if (beginsZero) word = " and " + word.Trim();   

                    }

                    //ignore digit grouping names   

                    if (word.Trim().Equals(place.Trim())) word = "";

                }

            }

            catch { }

            return word.Trim();

        }



        private static string GetOnes(string Number)

        {

            int _Number = Convert.ToInt32(Number);

            String name = "";

            switch (_Number)

            {

                case 1:

                    name = "One";

                    break;

                case 2:

                    name = "Two";

                    break;

                case 3:

                    name = "Three";

                    break;

                case 4:

                    name = "Four";

                    break;

                case 5:

                    name = "Five";

                    break;

                case 6:

                    name = "Six";

                    break;

                case 7:

                    name = "Seven";

                    break;

                case 8:

                    name = "Eight";

                    break;

                case 9:

                    name = "Nine";

                    break;

            }

            return name;

        }



        private static string GetTens(string Number)

        {

            int _Number = Convert.ToInt32(Number);

            String name = null;

            switch (_Number)

            {

                case 10:

                    name = "Ten";

                    break;

                case 11:

                    name = "Eleven";

                    break;

                case 12:

                    name = "Twelve";

                    break;

                case 13:

                    name = "Thirteen";

                    break;

                case 14:

                    name = "Fourteen";

                    break;

                case 15:

                    name = "Fifteen";

                    break;

                case 16:

                    name = "Sixteen";

                    break;

                case 17:

                    name = "Seventeen";

                    break;

                case 18:

                    name = "Eighteen";

                    break;

                case 19:

                    name = "Nineteen";

                    break;

                case 20:

                    name = "Twenty";

                    break;

                case 30:

                    name = "Thirty";

                    break;

                case 40:

                    name = "Fourty";

                    break;

                case 50:

                    name = "Fifty";

                    break;

                case 60:

                    name = "Sixty";

                    break;

                case 70:

                    name = "Seventy";

                    break;

                case 80:

                    name = "Eighty";

                    break;

                case 90:

                    name = "Ninety";

                    break;

                default:

                    if (_Number > 0)

                    {

                        name = GetTens(Number.Substring(0, 1) + "0") + " " + GetOnes(Number.Substring(1));

                    }

                    break;

            }

            return name;

        }

        #endregion



        //public static string Decrypt(string input, ref bool error, ref string message)
        //{
        //    error = true;
        //    message = string.Empty;
        //    string plain_text = string.Empty;
        //    try
        //    {
        //        PGPLib pgp = new PGPLib();
        //        plain_text = pgp.DecryptString(input, new FileInfo(HttpContext.Current.Server.MapPath(Common.PGP_CDMSPrivateKeyPath)), Common.PGP_CDMSPassPhrase);
        //        error = false;
        //    }
        //    catch (IOException ex)
        //    {
        //        // error reading input or writing output
        //        //log.Error("Decrypt: IOException", ex);
        //        message = ex.Message;
        //    }
        //    catch (PGPException ex)
        //    {
        //        if (ex is NonPGPDataException)
        //        {
        //            // the passed encrypted input is not a valid OpenPGP archive
        //            //log.Error("Decrypt: NonPGPDataException", ex);
        //            message = ex.Message;
        //        }
        //        else if (ex is IntegrityCheckException)
        //        {
        //            // the passed encrypted input is corrupted
        //            //log.Error("Decrypt: IntegrityCheckException", ex);
        //            message = ex.Message;
        //        }
        //        else if (ex is FileIsPBEEncryptedException)
        //        {
        //            // the passed encrypted input is encrypted with a password,
        //            // but we try to decrypt it with a private key
        //            //log.Error("Decrypt: FileIsPBEEncryptedException", ex);
        //            message = ex.Message;
        //        }
        //        else if (ex is WrongPrivateKeyException)
        //        {
        //            // the encrypted input was encrypted with a different private key
        //            // than the provided one
        //            //log.Error("Decrypt: WrongPrivateKeyException", ex);
        //            message = ex.Message;
        //        }
        //        else if (ex is WrongPasswordException)
        //        {
        //            // the password for the provided private key is wrong
        //            //log.Error("Decrypt: WrongPasswordException", ex);
        //            message = ex.Message;
        //        }
        //        else
        //        {
        //            // general decryption error not among the above ones
        //            //log.Error("Decrypt: PGPException", ex);
        //            message = ex.Message;
        //        }
        //    }

        //    catch (Exception ex)

        //    {

        //        //log.Error("Decrypt: Exception", ex);

        //        message = ex.Message;

        //    }

        //    return plain_text;

        //}



        public class Utf8StringWriter : StringWriter

        {

            public override Encoding Encoding { get { return Encoding.UTF8; } }

        }



        public static class XmlConvert

        {

            //private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

            public static string Serialize<T>(T obj, string ns_prefix = "", string ns = "", bool is_ns_required = true)

            {

                string xml = string.Empty;

                try

                {

                    if (obj != null)

                    {

                        using (StringWriter sw = new Utf8StringWriter())

                        {

                            XmlSerializer srz = new XmlSerializer(typeof(T));

                            if (string.IsNullOrEmpty(ns_prefix) && is_ns_required)

                                srz.Serialize(sw, obj);

                            else

                            {

                                XmlSerializerNamespaces srzns = new XmlSerializerNamespaces();

                                if (is_ns_required)

                                    srzns.Add(ns_prefix, ns);

                                else

                                    srzns.Add("", "");

                                srz.Serialize(sw, obj, srzns);

                            }

                            xml = sw.ToString();

                        }

                    }

                }

                catch (Exception ex)

                {

                    //log.Error("Error in Serialize", ex);

                }

                return xml;

            }



            public static T Deserialize<T>(string xml)

            {

                T obj = default(T);

                try

                {

                    if (!string.IsNullOrEmpty(xml))

                    {

                        using (StringReader sr = new StringReader(xml))

                        {

                            var srz = new XmlSerializer(typeof(T));

                            obj = (T)srz.Deserialize(sr);

                        }

                    }

                }

                catch (Exception ex)

                {

                    //log.Error("Error in Deserialize", ex);

                }

                return obj;

            }

        }

    }
}






