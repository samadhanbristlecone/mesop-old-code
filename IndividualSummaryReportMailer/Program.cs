using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Syncfusion.HtmlConverter;
using Syncfusion.Pdf;
using System.IO;
using System.Web;
//Syncfusion.HtmlToPdfConverter.QtWebKit ------download nuget for pdf converter
//Microsoft.AspNet.WebApi.Client---downlaod nuget for //client.PostAsJsonAsync("SendEmail", request);

namespace IndividualSummaryReportMailer
{
    class Program
    {
        static void Main(string[] args)
        {
            //individualSummaryReport();

            FormCReport();
        }

        public void individualSummaryReport()
        {
            string tokennumber = "emp001";//canges
            string apiUrl = @"https://esopwebapp01.azurewebsites.net/api/Reports";
            var input = new
            {
                TokenNumber = tokennumber,
            };
            string inputJson = (new JavaScriptSerializer()).Serialize(input);
            WebClient client = new WebClient();
            client.Headers["Content-type"] = "application/json";
            client.Encoding = Encoding.UTF8;
            string jsonstring = client.UploadString(apiUrl + "/IndividualActionSummaryPDF", inputJson);  ///Consume Json Output in String from API

            //Rootobject is class which automatic generate when we copy json data nad paste into Edit--- Paste Special  -  Paste Json as Class

            Rootobject record = JsonConvert.DeserializeObject<Rootobject>(jsonstring); //  JSON.Net   call from PropClass.cs    Main Class Of JSON

            //List<Customer> customers = (new JavaScriptSerializer()).Deserialize<List<Customer>>(jsonstring);  // --------to get json value from Customer Class

            //dynamic record = JsonConvert.DeserializeObject(jsonstring);   // get json value from dynamic
            //dynamic array = JsonConvert.DeserializeObject(json);
            //foreach (var item in array)
            //{
            //    Console.WriteLine("{0} {1}", item.temp, item.vcc);
            //}

            // JArray jsonVal = JArray.Parse(jsonstring) as JArray;   // get value from array json
            //dynamic albums = record;

            if (record.ResponseData.EmpDetailsPDFReport.Length > 0)
            {
                foreach (var epr in record.ResponseData.EmpDetailsPDFReport)
                {
                    Console.WriteLine("_____________________________Employee Details______________________________________________");
                    Console.WriteLine("Employee Id:{0}\nEmployee Name :{1}\nGrade :{2}\nStatus :{3}", epr.EmployeeID, epr.EmployeeName, epr.Grade, epr.Status);
                    Console.WriteLine("___________________________________________________________________________________________");

                }

                foreach (var epr in record.ResponseData.SchemeDetails)
                {
                    Console.WriteLine("_______________________________Grant Details____________________________________________");
                    Console.WriteLine("Grant Name:{0}\nOption Number:{1}\nGrant Date :{2}\nRegistration ID :{3}", epr.SchemeName, epr.OptionNumber, epr.GrantDate, epr.RegistrationID);
                    //Schemedetail VD = JsonConvert.DeserializeObject<Schemedetail>(json); //  JSON.Net

                    Console.WriteLine("______________________________Vesting Details_____________________________________________");
                    int vesdecnt = epr.VestingDetails.Length;

                    for (int i = 0; i < vesdecnt; i++)
                    {
                        Console.WriteLine("VestingDate:{0}\nExpiryDate:{1}\nOptionsVested :{2}\nUnvastedOptions :{3}", epr.VestingDetails[i].VestingDate, epr.VestingDetails[i].ExpiryDate, epr.VestingDetails[i].OptionsVested, epr.VestingDetails[i].UnvastedOptions);

                        Console.WriteLine("____________________________________________________________________________________________");
                    }

                    Console.WriteLine("______________________________Exercise Details_____________________________________________");
                    int exerdecnt = epr.ExerciseDetails.Length;

                    for (int i = 0; i < exerdecnt; i++)
                    {
                        Console.WriteLine("Exercise Date:{0}\nExercise Price:{1}\nExercised Quantity :{2}\nPerquisite Payable :{3}", epr.ExerciseDetails[i].ExerciseDate, epr.ExerciseDetails[i].ExercisePrice, epr.ExerciseDetails[i].ExerciseQty, epr.ExerciseDetails[i].PerquisitePayable);

                        Console.WriteLine("____________________________________________________________________________________________");
                    }
                }
            }
            else
            {
                Console.WriteLine("No records found.");
            }


            #region Convert Json Data in Html


            StringBuilder sb = new StringBuilder();
            sb.Append("");
            string str = string.Empty;
            if (record.ResponseData.EmpDetailsPDFReport.Length > 0)
            {
                foreach (var epr in record.ResponseData.EmpDetailsPDFReport)
                {
                    str = $@"<!--application form-->
                        <div #content id=""printform"">
                        <div class=""main-div"" style=""border: 1px solid #000000;padding: 5px;max-width: 100%;font-size: 13px;margin:30px;"">

                        <table id=""test1"" style=""width:100%"">
                        <tr class=""text-center"">
                            <th style=""border: 1px solid #000000;padding: 5px;"" colspan=""2"">Employee Details</th>
                        </tr>
                        <tr>
                            <th style=""border: 1px solid #000000;padding: 5px;text-align: left;width:50%"" class=""side-label"">
                                Employee ID</th>
                            <td style=""border: 1px solid #000000;padding: 5px;"">
                                {epr.EmployeeID}
                            </td>
                        </tr>
                        <tr>
                            <th style=""border: 1px solid #000000;padding: 5px;text-align: left;"" class=""side-label"">
                                Employee Name</th>
                            <td style=""border: 1px solid #000000;padding: 5px;"">
                                {epr.EmployeeName}</td>
                        </tr>

                        <tr>
                            <th style=""border: 1px solid #000000;padding: 5px;text-align: left;"" class=""side-label"">
                                Grade</th>
                            <td style=""border: 1px solid #000000;padding: 5px;"">
                                {epr.Grade}
                            </td>
                        </tr>
                        <tr>
                            <th style=""border: 1px solid #000000;padding: 5px;text-align: left;"" class=""side-label"">
                                Status(Active/Seperated)</th>
                            <td style=""border: 1px solid #000000;padding: 5px;"">
                                {epr.Status}
                            </td>
                        </tr>
                    </table>";
                }

                foreach (var epr in record.ResponseData.SchemeDetails)
                {
                    // Console.WriteLine("Grant Name:{0}\nOption Number:{1}\nGrant Date :{2}\nRegistration ID :{3}", epr.SchemeName, epr.OptionNumber, epr.GrantDate, epr.RegistrationID);
                    //Schemedetail VD = JsonConvert.DeserializeObject<Schemedetail>(json); //  JSON.Net

                    str = str + $@" <div style=""padding: 30px 0 0px 0;"">
            <table id=""test2""  style=""width:100%"">
                <tr>
                    <td style=""border: 1px solid #000000;width: 50%;"">
                        <table>
                            <th style=""border-right: 1px solid black;padding:5px;text-align: left;"">Grant Name:</th>
                            <th style=""padding:5px;text-align: left"">{epr.SchemeName}</th>
                        </table>
                    </td>
                    <td style=""border: 1px solid #000000;width: 50%;"">
                        <table  style=""width:100%"">
                            <th style=""border-right: 1px solid black;padding:5px;text-align: left"">Option Number:</th>
                            <th style=""padding:5px;text-align: left"">{epr.OptionNumber}</th>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td style=""border: 1px solid;padding:5px"">Grant Date</td>
                    <td style=""border: 1px solid;padding:5px"">{epr.GrantDate}</td>
                </tr>
                <tr>
                    <td style=""border: 1px solid;padding:5px"">Registration ID</td>
                    <td style=""border: 1px solid;padding:5px"">{epr.RegistrationID}</td>
                </tr>
                <tr>
                    <td style=""border: 1px solid;padding:5px"">Grant Quantity</td>
                    <td style=""border: 1px solid;padding:5px"">{epr.GrantQty}</td>
                </tr>

                <tr>
                    <td style=""border: 1px solid;padding:5px"">Vesting Type</td>
                    <td style=""border: 1px solid;padding:5px"">{epr.VestingType}</td>
                </tr>
                <tr>
                    <td style=""border: 1px solid;padding:5px"">Frequency</td>
                    <td style=""border: 1px solid;padding:5px"">{epr.Frequency}</td>
                </tr>
                <tr>
                    <td style=""border: 1px solid;padding:5px""></td>
                    <td style=""border: 1px solid;padding:5px"">{epr.FrequencyPeriod}</td>
                </tr>
            </table>

            <table  style=""width:100%"">
                <tr style=""text-align: center"">
                    <th style=""border: 1px solid;padding: 5px"">Vesting Details</th>
                </tr>
            </table>";

                    int vesdecnt = epr.VestingDetails.Length;
                    if (vesdecnt > 0)
                    {
                        str = str + $@"<table style=""width:100%"">
                            <tr>
                                <th style=""border: 1px solid;padding: 5px"">Vesting Date</th>
                                <th style=""border: 1px solid;padding: 5px"">Expiry Date</th>
                                <th style=""border: 1px solid;padding: 5px"">Options Vested and Exercisable</th>
                                <th style=""border: 1px solid;padding: 5px"">UnVested Options</th>
                                <th style=""border: 1px solid;padding: 5px"">Lapsed Options</th>
                                <th style=""border: 1px solid;padding: 5px"">Cancelled Options</th>
                            </tr>";
                        for (int i = 0; i < vesdecnt; i++)
                        {
                            str = str + $@"<tr>
                                            <td style=""border: 1px solid;padding: 5px;text-align: center;"">
                                                {epr.VestingDetails[i].VestingDate}</td>
                                            <td style=""border: 1px solid;padding: 5px;text-align: center"">
                                                {epr.VestingDetails[i].ExpiryDate}</td>
                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.VestingDetails[i].OptionsVested}</td>
                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.VestingDetails[i].UnvastedOptions}</td>
                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.VestingDetails[i].LapsedOptions}</td>
                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.VestingDetails[i].CancelledOptions}</td>
                                        </tr>                                    
                                    ";

                            // Console.WriteLine("VestingDate:{0}\nExpiryDate:{1}\nOptionsVested :{2}\nUnvastedOptions :{3}", epr.VestingDetails[i].VestingDate, epr.VestingDetails[i].ExpiryDate, epr.VestingDetails[i].OptionsVested, epr.VestingDetails[i].UnvastedOptions);

                            //Console.WriteLine("____________________________________________________________________________________________");
                        }
                        str = str + $@"</table>";
                    }
                    else
                    {

                    }

                    int exerdecnt = epr.ExerciseDetails.Length;
                    if (exerdecnt > 0)
                    {
                        str = str + $@"<table style=""width:100%"">
                                        <tr style=""text-align: center"">
                                            <th style=""border: 1px solid;padding: 5px"">Exercise Details</th>
                                        </tr>
                                    </table> 
                    <table  style=""width:100%"">
                                <tr>
                                <th style=""border: 1px solid;padding: 5px"">Exercise Date</th>
                                <th style=""border: 1px solid;padding: 5px"">Exercise Price</th>
                                <th style=""border: 1px solid;padding: 5px"">Exercised Quantity</th>
                                <th style=""border: 1px solid;padding: 5px"">Perquisite Payable</th>
                                <th style=""border: 1px solid;padding: 5px"">Perquisite Value</th>
                                <th style=""border: 1px solid;padding: 5px"">Perq FMV</th>
                                </tr>";
                        double ttlExerciseQty = 0, ttlPerquisitePayable = 0, ttlPerquisiteValue = 0;
                        for (int i = 0; i < exerdecnt; i++)
                        {
                            str = str + $@"<tr >
                                            <td style=""border: 1px solid;padding: 5px;text-align: center"">
                                            {epr.ExerciseDetails[i].ExerciseDate}</td>
                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.ExerciseDetails[i].ExercisePrice}</td>
                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.ExerciseDetails[i].ExerciseQty}</td>
                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.ExerciseDetails[i].PerquisitePayable}</td>
                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.ExerciseDetails[i].PerquisiteValue}</td>
                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.ExerciseDetails[i].PerqFMV}</td>
                                            </tr>";
                            ttlExerciseQty = ttlExerciseQty + epr.ExerciseDetails[i].ExerciseQty;
                            ttlPerquisitePayable = ttlPerquisitePayable + epr.ExerciseDetails[i].PerquisitePayable;
                            ttlPerquisiteValue = ttlPerquisiteValue + epr.ExerciseDetails[i].PerquisiteValue;
                        }
                        str = str + $@"<tr style=""font-weight: bold; "">
                                            <td style = ""border: 1px solid;padding: 5px"" > Total </ td >
    
                                            <td style = ""border: 1px solid;padding: 5px"" ></ td >
     
                                            <td style = ""border: 1px solid;padding: 5px;text-align: right;"" >
                                            { ttlExerciseQty.ToString()} </ td >    
                                            <td style = ""border: 1px solid;padding: 5px;text-align: right;"" >
                                            { ttlPerquisitePayable.ToString() }</ td >    
                                            <td style = ""border: 1px solid;padding: 5px;text-align: right;"" >
                                            { ttlPerquisiteValue.ToString()}</ td >    
                                            <td style = ""border: 1px solid;padding: 5px;text-align: right;"" ></ td >
                    </table> ";


                    }
                    else
                    {

                    }
                }
                str = str + $@" 
        </ div >
    </ div >
</ div >
";
            }
            else
            {
                Console.WriteLine("No records found.");
            }


            //HTML string and base URL 

            #endregion



            HtmlToPdfConverter htmlConverter = new HtmlToPdfConverter(HtmlRenderingEngine.WebKit);
            WebKitConverterSettings settings = new WebKitConverterSettings();
            string baseUrl = string.Empty;
            //Set WebKit path
            settings.WebKitPath = @"../../QtBinariesWindows";
            //Set the page orientation 
            settings.Orientation = PdfPageOrientation.Portrait;
            //Assign WebKit settings to HTML converter
            htmlConverter.ConverterSettings = settings;
            //Convert HTML to PDF
            PdfDocument document = htmlConverter.Convert(str, baseUrl);
            //Save and close the PDF document

            string fileName = tokennumber + ".pdf";
            string path = @"C:\IndividualData\" + fileName;

            if (File.Exists(path))
            {
                File.Delete(path);
                FileStream stream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Write);
                document.Save(stream);
                document.Close(true);
            }
            else
            {
                FileStream stream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Write);
                document.Save(stream);
                document.Close(true);
            }

            Console.ReadLine();
        }

        public static void FormCReport()
        {
            int CID = 5;//canges
            string apiUrl = @"https://esopwebapp01.azurewebsites.net/api/FormC";
            var input = new
            {
                CID = CID,
            };
            string inputJson = (new JavaScriptSerializer()).Serialize(input);
            WebClient client = new WebClient();
            client.Headers["Content-type"] = "application/json";
            client.Encoding = Encoding.UTF8;
            string jsonstring = client.UploadString(apiUrl + "/GetFormCData", inputJson);  ///Consume Json Output in String from API

            //Rootobject is class which automatic generate when we copy json data nad paste into Edit--- Paste Special  -  Paste Json as Class

            GetFormCData record = JsonConvert.DeserializeObject<GetFormCData>(jsonstring); //  JSON.Net   call from PropClass.cs    Main Class Of JSON          

         

            #region Convert Json Data in Html


            StringBuilder sb = new StringBuilder();
            sb.Append("");
            string str = string.Empty;
            str = $@"<html>
	<head>
		<link rel=""stylesheet"" href=""Stylesheet1.css"">
	</head>

</head>

<body>
	<table class=""ion-content"">
		<caption>
			<h2>Form C</h2>
		</caption>
		<thead>
			<tr>
				<th class=""dcf-txt-center"" scope=""row"">SEBI (Prohibition of Insider Trading) Regulations, 2015</th>
			</tr>
		</thead>
		<tbody>
			<tr>
				<th class=""dcf-txt-center"" scope=""row"">[Regulation 7 (2) read with Regulation 6(2) - Continual disclosure]
				</th>
			</tr>
			<tr>
				<td>
					<table class=""dcf-table dcf-table-responsive dcf-w-100%"">
						<tbody>
							<tr>
								<td class=""from-text"" scope=""col""><span><b>Name of the Company : </b>Mahindra &amp; Mahindra
										Limited </span></td>
							</tr>
							<tr>
								<td class=""from-text"" scope=""row""><b>ISIN of the company:</b> INE101A01026</td>
							</tr>
							<tr>
								<td><br></td>
							</tr>
							<tr>
								<td>
									<div class=""from-text"" style=""font-weight:normal"">Details of change in holding of
										Securities
										of Promoter, Member of Promoter Group,
										Designated Person or Director of a listed company and immediate relatives of such
										persons
										and
										other such persons as mentioned in Regulation 6(2).</div>
								</td>
							</tr>
						</tbody>
					</table>
					<table id=""myTable"" class=""table order-list3 table-bordered""
						style=""border: 1px solid #333; border-collapse: collapse; width: 100%;"">
						<thead>
							<tr>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""400px"" rowspan=""2"">Name, PAN, <del>CIN/DIN</del>, & address with contact nos.
								</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" rowspan=""2"">Category of Person <del>(Promoters/Member of Promoter
										Group/Designated
										Person/ /Directors/ immediate relatives /others etc.)</del></th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" colspan=""2"">Securities held prior to acquisition/<del>disposal</del>
								</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" colspan=""4"">Securities acquired/ Disposed</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" colspan=""2"">Securities held prior to acquisition/<del>disposal</del>
								</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" colspan=""2"">Date of allotment advice/acquisition of shares/disposal of
									shares,
									specify</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" rowspan=""2"">Date of intimation to company</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" rowspan=""2"">Mode of acquisition/disposal (on market / public rights/
									preferential
									offer/ off market/ Inter-se transfer, ESOPs etc.)</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" rowspan=""2"">Exchange on which the trade was executed</th>
							</tr>
							<tr>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" scope=""col"">Type of security (For eg. - Shares, <del>Warrants,
										Convertible
										Debentures, Rights Entitlements etc.)</del></th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" scope=""col"">No. and % of shareholding</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" scope=""col"">Type of security (For eg. - Shares, <del>Warrants,
										Convertible
										Debentures, Rights Entitlements etc.)</del></th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" scope=""col"">No.</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" scope=""col"">Value</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" scope=""col"">Transaction Type (Purchase/<del> Sale/ Pledge/ Revocation/
										Invocation/others - please specify)</del></th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" scope=""col"">Type of security (For eg. - Shares, <del>Warrants,
										Convertible
										Debentures, Rights Entitlements etc.)</del></th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" scope=""col"">No. and % of shareholding</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" scope=""col"">From</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									width=""200px"" scope=""col"">To</th>
							</tr>
						</thead>
						<tbody>
							<tr>
								<td
									style=""text-align:center; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									1</td>
								<td
									style=""text-align:center; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									2</td>
								<td
									style=""text-align:center; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									3</td>
								<td
									style=""text-align:center; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									4</td>
								<td
									style=""text-align:center; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									5</td>
								<td
									style=""text-align:center; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									6</td>
								<td
									style=""text-align:center; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									7</td>
								<td
									style=""text-align:center; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									8</td>
								<td
									style=""text-align:center; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									9</td>
								<td
									style=""text-align:center; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									10</td>
								<td
									style=""text-align:center; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									11</td>
								<td
									style=""text-align:center; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									12</td>
								<td
									style=""text-align:center; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									13</td>
								<td
									style=""text-align:center; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									14</td>
								<td
									style=""text-align:center; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									15</td>
							</tr>";
            int countRecord = record.GetOptionDetails.Count;
            for(int i=0;i< countRecord;i++)
            { 
                        str = str + $@"<tr>
								<td style=""width: 220px;border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									class=""minCellWidthBig"">Name: {record.EmployeeName} <br>
									PAN: { record.PANno } <br>
									Address: { record.CommunicationAddress } <br>
									Contact No: { record.PhoneNo }
								</td>
								<td style=""width: 120px; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									class=""minCellWidthSmall"">Designated Person</td>
								<td style=""width: 140px; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									class=""minCellWidthSmall"">Equity Shares</td>
								<td style=""width: 80px; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									class=""minCellWidthMed"">
									<div style=""margin-bottom: 4px;"">
										{ record.GetOptionDetails[i].PriorAcquisnHeldSecurities }
									</div>
									<div>
										{ record.GetOptionDetails[i].CalculatedPriorAcuquisnValue }
									</div>
								</td>
								<td style=""width: 80px; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									class=""minCellWidth"">Equity Shares</td>
								<td style=""width: 80px; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									class=""minCellWidth"">
									<div>
										{record.GetOptionDetails[i].ExerciseOptions }
									</div>
									<div style=""margin-bottom: 4px;"">
										{record.GetOptionDetails[i].EnteredQuantity }
									</div>
									<div>
										{record.GetOptionDetails[i].EnteredSharePrice }
									</div>
								</td>
								<td style=""width: 100px; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									class=""minCellWidth"">#Rs.
									{record.GetOptionDetails[i].ExerciseOptions * record.GetOptionDetails[i].ClosingPrice }</td>
								<td style=""width: 100px; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									class=""minCellWidth"">
									{record.GetOptionDetails[i].TransactionType }
								</td>
								<td style=""width: 100px;border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									class=""minCellWidth"">Equity Shares</td>
								<td style=""width: 100px;border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									class=""minCellWidth"">
									{record.GetOptionDetails[i].PriorAcquisnHeldSecurities + record.GetOptionDetails[i].ExerciseOptions }</td>
								<td style=""width: 100px;border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									class=""minCellWidth"">
									{ record.FormCStDate }</td>
								<td style=""width: 100px; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									class=""minCellWidth"">
									{record.FormCEndDate}</td>
								<td style=""width: 100px; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									class=""minCellWidth"">
									{record.GetOptionDetails[i].ModifiedDate}</td>
								<td style=""width: 80px; border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									class=""minCellWidth"">
									ESOPs
								</td>
								<td style=""width: 140px;border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									class=""minCellWidth"">
									{record.GetOptionDetails[i].OnExchange }
								</td>
							</tr>";
            }

            str = str + $@"
						</tbody>
					</table>

					<div class=""sir-d""># The value is calculated based on the closing price of the shares of the
						Company as on the
						date of credit of shares
						<b>({record.ModifiedDate})</b> upon exercise of
						options.
					</div>
					<br>
					<div class=""sir-d from-text"">Note:</div>
					<div class=""sir-d"">(i)“Securities” shall have the meaning as defined under
						regulation 2(1)(i) of SEBI (Prohibition of Insider Trading) Regulations, 2015
					</div>
					<div class=""sir-d"">(ii) Excludes taxes/brokerage/any other charges</div>
					<div class=""sir-d from-text"" style=""font-weight:normal"">Details of trading in derivatives of
						the company by Promoter, Member of Promoter Group,
						Designated Person or Director of a listed company and immediate relatives of such persons
						and other such persons as mentioned in Regulation 6(2).</div>
					<table id=""myTable"" class="" table order-list3 table-bordered""
						style=""border-collapse: collapse;border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
						<thead>
							<tr>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									colspan=""6"">Trading in derivatives (Specify type of contract, Futures or Options
									etc)</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									rowspan=""3"">Exchange on which the trade was executed</th>
							</tr>
							<tr>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									rowspan=""2"">Type of contract</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									rowspan=""2"">Contract specifications</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									colspan=""2"">Buy</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									colspan=""2"">Sell</th>
							</tr>
							<tr>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									scope=""col"">Notional Value</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									scope=""col"">Number of units (contracts *lots size)</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									scope=""col"">Notional Value</th>
								<th class=""dcf-txt-center""
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;""
									scope=""col"">Number of units (contracts *lots size)</th>
							</tr>
						</thead>
						<tbody>
							<tr>
								<td style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;
								text-align:center;"">16</td>
								<td style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;
								text-align:center;"">17</td>
								<td style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;
								text-align:center;"">18</td>
								<td style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;
								text-align:center;"">19</td>
								<td style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;
								text-align:center;"">20</td>
								<td style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;
								text-align:center;"">21</td>
								<td style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;
							text-align:center;"">22</td>
							</tr>
							<tr *ngFor=""let optionsData of record.GetOptionDetails;let j=index"">
								<td
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									N.A</td>
								<td
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									N.A</td>
								<td
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									N.A</td>
								<td
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									N.A</td>
								<td
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									N.A</td>
								<td
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									N.A</td>
								<td
									style=""border: 1px solid #333; border-bottom-width: 1px; padding: 5px 5px; font-size: 12px;"">
									N.A</td>
							</tr>
						</tbody>
					</table>
					<div class=""sir-d""><span class=""from-text"">Note: </span>In case of Options, notional value shall
						be calculated based on Premium plus strike price of options.
					</div>
					<br>
					<table>
						<thead>
							<tr>
								<th style=""text-align: left;height:40px"" class=""minCellWidth"" scope=""col"">Name &amp; Signature:</th>
								<td style=""text-align: left;"" class=""minCellWidth"" scope=""col"">
									{record.EmployeeName}
									<img id=""blah"" src=""base64Img1"" style=""width: 30px; height:20px"">
								</td>
							</tr>
						</thead>
						<br>
						<tbody>
							<tr>
								<th class=""minCellWidth"" style=""text-align: left;height:40px"" scope=""row"">Designation:</th>
								<td class=""minCellWidth"" data-label=""1"" style=""text-align: left;"">
									{ record.Designation }</td>
							</tr>
							<br>
							<tr>
								<th class=""minCellWidth"" scope=""row"" style=""text-align: left;height:40px"">Date :</th>
								<td class=""minCellWidth"" data-label=""1"" style=""text-align: left;"">
									{ record.SubmitDate }</td>
							</tr>
							<br>
							<tr>
								<th class=""minCellWidth"" scope=""row"" style=""text-align: left;height:40px"">Place :</th>
								<td class=""minCellWidth"" data-label=""1"" style=""text-align: left;"">
									{ record.SubmitPlace }</td>
							</tr>
						</tbody>
					</table>
				</td>
			</tr>
		</tbody>
	</table>
</body>

</html>";

//            if (record.ResponseData.EmpDetailsPDFReport.Length > 0)
//            {
//                foreach (var epr in record.ResponseData.EmpDetailsPDFReport)
//                {
//                    str = $@"<!--application form-->
//                        <div #content id=""printform"">
//                        <div class=""main-div"" style=""border: 1px solid #000000;padding: 5px;max-width: 100%;font-size: 13px;margin:30px;"">

//                        <table id=""test1"" style=""width:100%"">
//                        <tr class=""text-center"">
//                            <th style=""border: 1px solid #000000;padding: 5px;"" colspan=""2"">Employee Details</th>
//                        </tr>
//                        <tr>
//                            <th style=""border: 1px solid #000000;padding: 5px;text-align: left;width:50%"" class=""side-label"">
//                                Employee ID</th>
//                            <td style=""border: 1px solid #000000;padding: 5px;"">
//                                {epr.EmployeeID}
//                            </td>
//                        </tr>
//                        <tr>
//                            <th style=""border: 1px solid #000000;padding: 5px;text-align: left;"" class=""side-label"">
//                                Employee Name</th>
//                            <td style=""border: 1px solid #000000;padding: 5px;"">
//                                {epr.EmployeeName}</td>
//                        </tr>

//                        <tr>
//                            <th style=""border: 1px solid #000000;padding: 5px;text-align: left;"" class=""side-label"">
//                                Grade</th>
//                            <td style=""border: 1px solid #000000;padding: 5px;"">
//                                {epr.Grade}
//                            </td>
//                        </tr>
//                        <tr>
//                            <th style=""border: 1px solid #000000;padding: 5px;text-align: left;"" class=""side-label"">
//                                Status(Active/Seperated)</th>
//                            <td style=""border: 1px solid #000000;padding: 5px;"">
//                                {epr.Status}
//                            </td>
//                        </tr>
//                    </table>";
//                }

//                foreach (var epr in record.ResponseData.SchemeDetails)
//                {
//                    // Console.WriteLine("Grant Name:{0}\nOption Number:{1}\nGrant Date :{2}\nRegistration ID :{3}", epr.SchemeName, epr.OptionNumber, epr.GrantDate, epr.RegistrationID);
//                    //Schemedetail VD = JsonConvert.DeserializeObject<Schemedetail>(json); //  JSON.Net

//                    str = str + $@" <div style=""padding: 30px 0 0px 0;"">
//            <table id=""test2""  style=""width:100%"">
//                <tr>
//                    <td style=""border: 1px solid #000000;width: 50%;"">
//                        <table>
//                            <th style=""border-right: 1px solid black;padding:5px;text-align: left;"">Grant Name:</th>
//                            <th style=""padding:5px;text-align: left"">{epr.SchemeName}</th>
//                        </table>
//                    </td>
//                    <td style=""border: 1px solid #000000;width: 50%;"">
//                        <table  style=""width:100%"">
//                            <th style=""border-right: 1px solid black;padding:5px;text-align: left"">Option Number:</th>
//                            <th style=""padding:5px;text-align: left"">{epr.OptionNumber}</th>
//                        </table>
//                    </td>
//                </tr>
//                <tr>
//                    <td style=""border: 1px solid;padding:5px"">Grant Date</td>
//                    <td style=""border: 1px solid;padding:5px"">{epr.GrantDate}</td>
//                </tr>
//                <tr>
//                    <td style=""border: 1px solid;padding:5px"">Registration ID</td>
//                    <td style=""border: 1px solid;padding:5px"">{epr.RegistrationID}</td>
//                </tr>
//                <tr>
//                    <td style=""border: 1px solid;padding:5px"">Grant Quantity</td>
//                    <td style=""border: 1px solid;padding:5px"">{epr.GrantQty}</td>
//                </tr>

//                <tr>
//                    <td style=""border: 1px solid;padding:5px"">Vesting Type</td>
//                    <td style=""border: 1px solid;padding:5px"">{epr.VestingType}</td>
//                </tr>
//                <tr>
//                    <td style=""border: 1px solid;padding:5px"">Frequency</td>
//                    <td style=""border: 1px solid;padding:5px"">{epr.Frequency}</td>
//                </tr>
//                <tr>
//                    <td style=""border: 1px solid;padding:5px""></td>
//                    <td style=""border: 1px solid;padding:5px"">{epr.FrequencyPeriod}</td>
//                </tr>
//            </table>

//            <table  style=""width:100%"">
//                <tr style=""text-align: center"">
//                    <th style=""border: 1px solid;padding: 5px"">Vesting Details</th>
//                </tr>
//            </table>";

//                    int vesdecnt = epr.VestingDetails.Length;
//                    if (vesdecnt > 0)
//                    {
//                        str = str + $@"<table style=""width:100%"">
//                            <tr>
//                                <th style=""border: 1px solid;padding: 5px"">Vesting Date</th>
//                                <th style=""border: 1px solid;padding: 5px"">Expiry Date</th>
//                                <th style=""border: 1px solid;padding: 5px"">Options Vested and Exercisable</th>
//                                <th style=""border: 1px solid;padding: 5px"">UnVested Options</th>
//                                <th style=""border: 1px solid;padding: 5px"">Lapsed Options</th>
//                                <th style=""border: 1px solid;padding: 5px"">Cancelled Options</th>
//                            </tr>";
//                        for (int i = 0; i < vesdecnt; i++)
//                        {
//                            str = str + $@"<tr>
//                                            <td style=""border: 1px solid;padding: 5px;text-align: center;"">
//                                                {epr.VestingDetails[i].VestingDate}</td>
//                                            <td style=""border: 1px solid;padding: 5px;text-align: center"">
//                                                {epr.VestingDetails[i].ExpiryDate}</td>
//                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.VestingDetails[i].OptionsVested}</td>
//                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.VestingDetails[i].UnvastedOptions}</td>
//                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.VestingDetails[i].LapsedOptions}</td>
//                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.VestingDetails[i].CancelledOptions}</td>
//                                        </tr>                                    
//                                    ";

//                            // Console.WriteLine("VestingDate:{0}\nExpiryDate:{1}\nOptionsVested :{2}\nUnvastedOptions :{3}", epr.VestingDetails[i].VestingDate, epr.VestingDetails[i].ExpiryDate, epr.VestingDetails[i].OptionsVested, epr.VestingDetails[i].UnvastedOptions);

//                            //Console.WriteLine("____________________________________________________________________________________________");
//                        }
//                        str = str + $@"</table>";
//                    }
//                    else
//                    {

//                    }

//                    int exerdecnt = epr.ExerciseDetails.Length;
//                    if (exerdecnt > 0)
//                    {
//                        str = str + $@"<table style=""width:100%"">
//                                        <tr style=""text-align: center"">
//                                            <th style=""border: 1px solid;padding: 5px"">Exercise Details</th>
//                                        </tr>
//                                    </table> 
//                    <table  style=""width:100%"">
//                                <tr>
//                                <th style=""border: 1px solid;padding: 5px"">Exercise Date</th>
//                                <th style=""border: 1px solid;padding: 5px"">Exercise Price</th>
//                                <th style=""border: 1px solid;padding: 5px"">Exercised Quantity</th>
//                                <th style=""border: 1px solid;padding: 5px"">Perquisite Payable</th>
//                                <th style=""border: 1px solid;padding: 5px"">Perquisite Value</th>
//                                <th style=""border: 1px solid;padding: 5px"">Perq FMV</th>
//                                </tr>";
//                        double ttlExerciseQty = 0, ttlPerquisitePayable = 0, ttlPerquisiteValue = 0;
//                        for (int i = 0; i < exerdecnt; i++)
//                        {
//                            str = str + $@"<tr >
//                                            <td style=""border: 1px solid;padding: 5px;text-align: center"">
//                                            {epr.ExerciseDetails[i].ExerciseDate}</td>
//                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.ExerciseDetails[i].ExercisePrice}</td>
//                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.ExerciseDetails[i].ExerciseQty}</td>
//                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.ExerciseDetails[i].PerquisitePayable}</td>
//                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.ExerciseDetails[i].PerquisiteValue}</td>
//                                            <td style=""border: 1px solid;padding: 5px;text-align: right;"">{epr.ExerciseDetails[i].PerqFMV}</td>
//                                            </tr>";
//                            ttlExerciseQty = ttlExerciseQty + epr.ExerciseDetails[i].ExerciseQty;
//                            ttlPerquisitePayable = ttlPerquisitePayable + epr.ExerciseDetails[i].PerquisitePayable;
//                            ttlPerquisiteValue = ttlPerquisiteValue + epr.ExerciseDetails[i].PerquisiteValue;
//                        }
//                        str = str + $@"<tr style=""font-weight: bold; "">
//                                            <td style = ""border: 1px solid;padding: 5px"" > Total </ td >
    
//                                            <td style = ""border: 1px solid;padding: 5px"" ></ td >
     
//                                            <td style = ""border: 1px solid;padding: 5px;text-align: right;"" >
//                                            { ttlExerciseQty.ToString()} </ td >    
//                                            <td style = ""border: 1px solid;padding: 5px;text-align: right;"" >
//                                            { ttlPerquisitePayable.ToString() }</ td >    
//                                            <td style = ""border: 1px solid;padding: 5px;text-align: right;"" >
//                                            { ttlPerquisiteValue.ToString()}</ td >    
//                                            <td style = ""border: 1px solid;padding: 5px;text-align: right;"" ></ td >
//                    </table> ";


//                    }
//                    else
//                    {

//                    }
//                }
//                str = str + $@" 
//        </ div >
//    </ div >
//</ div >
//";
//            }
//            else
//            {
//                Console.WriteLine("No records found.");
//            }


            //HTML string and base URL 

            #endregion



            HtmlToPdfConverter htmlConverter = new HtmlToPdfConverter(HtmlRenderingEngine.WebKit);
            WebKitConverterSettings settings = new WebKitConverterSettings();
            string baseUrl = string.Empty;
            //Set WebKit path
            settings.WebKitPath = @"../../QtBinariesWindows";
            //Set the page orientation 
            settings.Orientation = PdfPageOrientation.Portrait;
            //Assign WebKit settings to HTML converter
            htmlConverter.ConverterSettings = settings;
            //Convert HTML to PDF
            PdfDocument document = htmlConverter.Convert(str, baseUrl);
            //Save and close the PDF document

            string fileName ="FormC-"+ CID + ".pdf";
            string path = @"C:\IndividualData\" + fileName;


            //string root = HttpContext.Current.Server.MapPath("~/App_Data");
            var fullpath = Path.Combine(path, "myfile.txt");

            if (File.Exists(path))
            {
                File.Delete(path);
                FileStream stream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Write);
                document.Save(stream);
                document.Close(true);
            }
            else
            {
                FileStream stream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Write);
                document.Save(stream);
                document.Close(true);
            }

            Console.ReadLine();
        }
    }
}
