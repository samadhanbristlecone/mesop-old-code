using ESOP.Helper;
using ESOP.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using static ESOP.Helper.Alerts;
using System.Net.Mail;
using System.Text;
using System.Web.Script.Serialization;
using Syncfusion.HtmlConverter;
using Syncfusion.Pdf;
using ExcelDataReader;

using System.Runtime.InteropServices;

using System.Text.RegularExpressions;


namespace ESOP.Controllers
{
    [AllRolesAuthorization(new int[] {1, 3 })]
    public class FormCController : ApiController
    {
        [ActionName("GetFormCData")]
        [HttpPost]
        public HttpResponseMessage GetFormCData([FromBody] FormCData request)
        {
            if (!ModelState.IsValid)
            {
                var response_ = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response_;
            }
            else
            {
                try
                {
                    int i=request.CID;
                    using (var db = new esopdbEntities())
                    {
                        List<GetFormCData> spResult = new List<GetFormCData>();
                        spResult = db.Database.SqlQuery<GetFormCData>("SP_FormCMail @FormCId",
                        new SqlParameter("@FormCId", request.CID)).ToList();
                        
                        //var _response = Request.CreateResponse(HttpStatusCode.OK, result);
                        var firstPart = spResult[0];

                        var result = new GetFormCData
                        {
                            Designation = firstPart.Designation,
                            //ClosingPrice = firstPart.ClosingPrice,
                            CommunicationAddress = firstPart.CommunicationAddress,
                            DOB = firstPart.DOB,
                            Empid = firstPart.Empid,
                            EmployeeName = firstPart.EmployeeName,
                            ExerciseNumber = firstPart.ExerciseNumber,
                            FormCAmount = firstPart.FormCAmount,
                            FormCEndDate = firstPart.FormCEndDate,
                            FormCId = firstPart.FormCId,
                            FormCStDate = firstPart.FormCStDate,
                            OfficialEmailID = firstPart.OfficialEmailID,
                            PANno = firstPart.PANno,                           
                            PhoneNo = firstPart.PhoneNo,
                            Din=firstPart.Din,
                            IsActive=firstPart.IsActive,
                            FormSignature=firstPart.FormSignature,
                            //GetOptionDetails=firstPart.GetOptionDetails,
                            Modifiedby=firstPart.Modifiedby,
                            ModifiedDate=firstPart.ModifiedDate,
                            SubmitDate=firstPart.SubmitDate,
                            SubmitPlace=firstPart.SubmitPlace,

                              AllocationDate= firstPart.AllocationDate,
                            AnnexureId = firstPart.AnnexureId



                        };
                       result.GetOptionDetails = new  List<GetOptionDetails>();
                        result.GetOptionDetails = db.Database.SqlQuery<GetOptionDetails>("SP_FormCOption @FormCId",
                        new SqlParameter("@FormCId", request.CID)).ToList();

                        var _response = Request.CreateResponse(HttpStatusCode.OK, result);
                        return _response;
                    }
                    
                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
                    return response__;
                }
            }
        }

        public GetFormCData GetFormdata(int CID)
        {
            int i =CID;
            GetFormCData result;//= new GetFormCData;
            using (var db = new esopdbEntities())
            {
                List<GetFormCData> spResult = new List<GetFormCData>();
                spResult = db.Database.SqlQuery<GetFormCData>("SP_FormCMail @FormCId",
                new SqlParameter("@FormCId", CID)).ToList();

                //var _response = Request.CreateResponse(HttpStatusCode.OK, result);
                var firstPart = spResult[0];

                result = new GetFormCData
                {
                    Designation = firstPart.Designation,
                    //ClosingPrice = firstPart.ClosingPrice,
                    CommunicationAddress = firstPart.CommunicationAddress,
                    DOB = firstPart.DOB,
                    Empid = firstPart.Empid,
                    EmployeeName = firstPart.EmployeeName,
                    ExerciseNumber = firstPart.ExerciseNumber,
                    FormCAmount = firstPart.FormCAmount,
                    FormCEndDate = firstPart.FormCEndDate,
                    FormCId = firstPart.FormCId,
                    FormCStDate = firstPart.FormCStDate,
                    OfficialEmailID = firstPart.OfficialEmailID,
                    PANno = firstPart.PANno,
                    PhoneNo = firstPart.PhoneNo,
                    Din=firstPart.Din,
                    IsActive = firstPart.IsActive,
                    FormSignature = firstPart.FormSignature,
                    //GetOptionDetails=firstPart.GetOptionDetails,
                    Modifiedby = firstPart.Modifiedby,
                    ModifiedDate = firstPart.ModifiedDate,
                    SubmitDate = firstPart.SubmitDate,
                    SubmitPlace = firstPart.SubmitPlace


                };
                result.GetOptionDetails = new List<GetOptionDetails>();
                result.GetOptionDetails = db.Database.SqlQuery<GetOptionDetails>("SP_FormCOption @FormCId",
                new SqlParameter("@FormCId", CID)).ToList();
            }
                return result;
        }

        [ActionName("UpdateFormCData")]
        [HttpPost]
        public IHttpActionResult UpdateFormCData(HttpRequestMessage requestMessage, [FromBody]UpdateFormCData reqjson)
        {
           

            var ListResponse = new ListResponse();

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    var result = 0;
                    using (esopdbEntities db1 = new esopdbEntities())//
                    {
                        int dataupdated = db1.Database.ExecuteSqlCommand("SP_UpdateFormCEntries @SubmitDate,@SubmitPlace,@FormSignature,@Token,@FormCID,@IsActive",
                        new SqlParameter("@SubmitDate", reqjson.SubmitDate),
                        new SqlParameter("@SubmitPlace", reqjson.SubmitPlace),
                        new SqlParameter("@FormSignature", reqjson.FormSignature),
                        new SqlParameter("@Token", reqjson.Token),
                        new SqlParameter("@FormCID", reqjson.FormCId),
                        new SqlParameter("@IsActive", reqjson.IsActive)
                        );
                        result = dataupdated;
                        if (result > 0)
                        {
                           
                            //reqjson.UpdateOptionDetails = new List<UpdateOptionDetails>();
                            var a = reqjson.UpdateOptionDetails;// = new List<UpdateOptionDetails>();
                            //var b = db.Database.SqlQuery<GetOptionDetails>("SP_FormCOption @FormCId",
                        //new SqlParameter("@FormCId", reqjson.formcid)).ToList();
                           
                            int cnt = reqjson.UpdateOptionDetails.Count;
                            if (cnt > 0)
                            {
                                for (int i = 0; i < cnt; i++)
                                {
                                //int output= db1.Database.ExecuteSqlCommand("SP_UpdateFormCExerciseMapping @TransactionType,@PriorAcquisnHeldSecurities,@CalculatedPriorAcuquisnValue,@EnteredQuantity,@EnteredSharePrice," +
                                //     "@Token,@FormCID,@ExerciseId,@onExchange",
                                //new SqlParameter("@TransactionType", a[i].TransactionType),
                                //new SqlParameter("@PriorAcquisnHeldSecurities", a[i].PriorAcquisnHeldSecurities),
                                //new SqlParameter("@CalculatedPriorAcuquisnValue", a[i].CalculatedPriorAcuquisnValue),
                                ////new SqlParameter("@EnteredQuantity", a[i].EnteredQuantity),
                                ////new SqlParameter("@EnteredSharePrice", a[i].EnteredSharePrice),
                                //new SqlParameter("@Token", reqjson.Token),
                                //new SqlParameter("@FormCID", reqjson.FormCId),
                                //new SqlParameter("@ExerciseId", a[i].ExerciseId),
                                //new SqlParameter("@onExchange", a[i].OnExchange));
                                    int output = db1.Database.ExecuteSqlCommand("SP_UpdateFormCExerciseMapping @TransactionType,@PriorAcquisnHeldSecurities,@CalculatedPriorAcuquisnValue," +
                                     "@Token,@FormCID,@ExerciseId,@onExchange,@IsActive",
                                new SqlParameter("@TransactionType", a[i].TransactionType),
                                new SqlParameter("@PriorAcquisnHeldSecurities", a[i].PriorAcquisnHeldSecurities),
                                new SqlParameter("@CalculatedPriorAcuquisnValue", a[i].CalculatedPriorAcuquisnValue),
                                //new SqlParameter("@EnteredQuantity", a[i].EnteredQuantity),
                                //new SqlParameter("@EnteredSharePrice", a[i].EnteredSharePrice),
                                new SqlParameter("@Token", reqjson.Token),
                                new SqlParameter("@FormCID", reqjson.FormCId),
                                new SqlParameter("@ExerciseId", a[i].ExerciseId),
                                new SqlParameter("@onExchange", a[i].OnExchange),
                                new SqlParameter("@IsActive", reqjson.IsActive));

                                    if (output > 0)
                                    {
                                        ListResponse = new ListResponse()
                                        {
                                            ID = 1,
                                            ResponseData = result,
                                            Message = "Success",
                                            Count = result
                                        };
                                    }
                                    else
                                    {
                                        ListResponse = new ListResponse()
                                        {
                                            ID = 1,
                                            ResponseData = result,
                                            Message = "Error",
                                            Count = result
                                        };
                                    }
                                }
                            }
                            ListResponse = new ListResponse()
                            {
                                ID = 1,
                                ResponseData = result,
                                Message = "Success",
                                Count = result
                            };

                        }

                    }

                    int CID = reqjson.FormCId;//canges
                    //string apiUrl = @"https://esopwebapp01.azurewebsites.net/api/FormC";
                    ////string apiUrl = @"http://localhost:36217/api/FormC";
                    //var input = new
                    //{
                    //    CID = CID,
                    //};
                    //string inputJson = (new JavaScriptSerializer()).Serialize(input);
                    //WebClient client = new WebClient();
                    //client.Headers["Content-type"] = "application/json";
                    //client.Encoding = Encoding.UTF8;
                    //string jsonstring = client.UploadString(apiUrl + "/GetFormCData", inputJson);  ///Consume Json Output in String from API

                    ////Rootobject is class which automatic generate when we copy json data nad paste into Edit--- Paste Special  -  Paste Json as Class

                    // GetFormCData record = JsonConvert.DeserializeObject<GetFormCData>(jsonstring); //  JSON.Net   call from PropClass.cs    Main Class Of JSON     
                    GetFormCData record = GetFormdata(CID); //  JSON.Net   call from PropClass.cs    Main Class Of JSON     
                    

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
                    for (int i = 0; i < countRecord; i++)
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

                   

                    //HTML string and base URL 

                    #endregion



                    //HtmlToPdfConverter htmlConverter = new HtmlToPdfConverter(HtmlRenderingEngine.WebKit);
                    //WebKitConverterSettings settings = new WebKitConverterSettings();
                    //string baseUrl = string.Empty;
                    ////Set WebKit path
                    //settings.WebKitPath = HttpContext.Current.Server.MapPath("~/QtBinaries/");// "~/QtBinariesWindows";
                    ////Set the page orientation 
                    //settings.Orientation = PdfPageOrientation.Portrait;
                    ////Assign WebKit settings to HTML converter
                    //htmlConverter.ConverterSettings = settings;
                    ////Convert HTML to PDF
                    //PdfDocument document = htmlConverter.Convert(str, baseUrl);
                    ////Save and close the PDF document

                    //string fileName = "FormC-" + CID + ".pdf";
                    //string root = HttpContext.Current.Server.MapPath("~/FormCData/");
                    //string path = root + fileName;
                    ////var fullpath = Path.Combine(path, "myfile.txt");
                    //if (File.Exists(path))
                    //{
                    //    File.Delete(path);
                    //    FileStream stream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Write);
                    //    document.Save(stream);
                    //    document.Close(true);
                    //}
                    //else
                    //{
                    //    FileStream stream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Write);
                    //    document.Save(stream);
                    //    document.Close(true);
                    //}
                    esopdbEntities db = new esopdbEntities();

                    EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                    new SqlParameter("mailer", "FormCSubmited")
                    ).FirstOrDefault();

                    //List<AllEmailsFormCUrl> list = db.Database.SqlQuery<AllEmailsFormCUrl>("USP_FormCTransferMail").ToList();
                    //int emailcount = list.Count;
                    int successful = 0;
                    int failed = 0;

                    //string str = ConfigurationManager.AppSettings["FormCUrl"] + list[i].FormCID.ToString();
                    //Console.WriteLine("Processing of Form - C Id :" + CID.ToString());

                    bool emailsent = Mailer.SendEmailAll(record.Empid, record.EmployeeName, "nishad.lad@bcone.com", data.EmailSubject.Replace("_Token_",record.Empid), data.EmailContent.Replace("_TOKEN_", record.Empid).Replace("_DATE_",DateTime.Now.ToString("dd-MMM-yyyy")).Replace("_NAME_", record.EmployeeName).Replace("_FormCID_", record.FormCId.ToString()), data.Attachment, "FormCSubmited");

                    if (emailsent)
                    {
                       // Console.WriteLine("Email sent to bhojraj.singh@bcone.com successfully.");

                        //db.Database.ExecuteSqlCommand("USP_FormCUpdateMailURL @FormCID", new SqlParameter("FormCID", list[i].FormCID));

                        successful++;
                    }
                    else
                    {
                        //Console.WriteLine("Email sending to bhojraj.singh@bcone.com failed.");
                        failed++;
                    }

                    //Console.WriteLine("Completed! " + successful.ToString() + " sent, " + failed.ToString() + " failed.\r\nPress any key to exit.");

                    return Ok(ListResponse);

                    ///formc Mail attach to secratrial Team
                }
                catch (Exception ex)
                {
                    ListResponse = new ListResponse()
                    {
                        ID = 0,
                        ResponseData = null,
                        Message = "Some error occurred while processign the request" + " " + ex.Message
                    };
                    return Content(HttpStatusCode.InternalServerError, ListResponse);
                }

            }

        }

        static bool IsEmailValid(string emailaddress)
        {
            try
            {
                MailAddress m = new MailAddress(emailaddress);

                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        [ActionName("GetFormCHeader")]
        [HttpPost]
        public HttpResponseMessage GetFormCHeader([FromBody] FormCHeaderRequest request)
        {
            if (!ModelState.IsValid)
            {
                var response_ = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response_;
            }
            else
            {
                try
                {
                    //int i = request.CID;
                    using (var db = new esopdbEntities())
                    {
                        List<FormCHeader> result = new List<FormCHeader>();
                        result = db.Database.SqlQuery<FormCHeader>("SP_FormCHeader @RoleId,@Token",
                                new SqlParameter("@RoleId", request.RoleID),
                                new SqlParameter("@Token", request.Token)).ToList();

                        //var _response = Request.CreateResponse(HttpStatusCode.OK, result);
                        //var fc = spResult;

                        //var result = new FormCHeader
                        //{
                        //    ExerciseId = fc.ExerciseId,
                           
                        //    FormCReport = fc.FormCReport,
                        //    FormStatus = fc.FormStatus,
                        //    ID=fc.ID,
                        //    ModifiedDate=fc.ModifiedDate ,

                        //    Token=fc.Token
                        //};                       

                        var _response = Request.CreateResponse(HttpStatusCode.OK, result);
                        return _response;
                    }

                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
                    return response__;
                }
            }
        }

        [ActionName("GetFormAData")]
        [HttpGet]
        public HttpResponseMessage GetFormAData([FromBody] FormAToken request)
        {
            if (!ModelState.IsValid)
            {
                var response_ = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response_;
            }
            else
            {
                try
                {
                    //int i = request.CID;
                    using (var db = new esopdbEntities())
                    {
                        List<FormAHeader> spResult = new List<FormAHeader>();
                        spResult = db.Database.SqlQuery<FormAHeader>("SP_GetFormAUserHeading @Token",
                        new SqlParameter("@Token", request.TokenNo)).ToList();

                        //var _response = Request.CreateResponse(HttpStatusCode.OK, result);
                        //var firstPart = spResult[0];

                        //var result = new GetFormCData
                        //{
                        //    Designation = firstPart.Designation,
                        //    //ClosingPrice = firstPart.ClosingPrice,
                        //    CommunicationAddress = firstPart.CommunicationAddress,
                        //    DOB = firstPart.DOB,
                        //    Empid = firstPart.Empid,
                        //    EmployeeName = firstPart.EmployeeName,
                        //    ExerciseNumber = firstPart.ExerciseNumber,
                        //    FormCAmount = firstPart.FormCAmount,
                        //    FormCEndDate = firstPart.FormCEndDate,
                        //    FormCId = firstPart.FormCId,
                        //    FormCStDate = firstPart.FormCStDate,
                        //    OfficialEmailID = firstPart.OfficialEmailID,
                        //    PANno = firstPart.PANno,
                        //    PhoneNo = firstPart.PhoneNo,

                        //    IsActive = firstPart.IsActive,
                        //    FormSignature = firstPart.FormSignature,
                        //    //GetOptionDetails=firstPart.GetOptionDetails,
                        //    Modifiedby = firstPart.Modifiedby,
                        //    ModifiedDate = firstPart.ModifiedDate,
                        //    SubmitDate = firstPart.SubmitDate,
                        //    SubmitPlace = firstPart.SubmitPlace


                        //};
                        //result.GetOptionDetails = new List<GetOptionDetails>();
                        //result.GetOptionDetails = db.Database.SqlQuery<GetOptionDetails>("SP_FormCOption @FormCId",
                        //new SqlParameter("@FormCId", request.CID)).ToList();

                        var _response = Request.CreateResponse(HttpStatusCode.OK, spResult);
                        return _response;
                    }

                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
                    return response__;
                }
            }
        }


        [ActionName("ChkDesignatedOnproject")]
        [HttpPost]
        public HttpResponseMessage ChkDesignatedOnproject([FromBody] DesignatedOnprojectRequest request)
        {
            if (!ModelState.IsValid)
            {
                var response_ = Request.CreateResponse(HttpStatusCode.BadRequest);
                return response_;
            }
            else
            {
                try
                {
                    //int i = request.CID;
                    using (var db = new esopdbEntities())
                    {
                        List<ChkDesignatedOnproject> result = new List<ChkDesignatedOnproject>();
                        result = db.Database.SqlQuery<ChkDesignatedOnproject>("SP_ChkDesignatedOnproject @Onproject",
                                 new SqlParameter("@Onproject", request.Onproject)).ToList();
                        var _response = Request.CreateResponse(HttpStatusCode.OK, result);
                        return _response;
                    }

                }
                catch (Exception ex)
                {
                    var response__ = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
                    return response__;
                }
            }
        }




        [DllImport(@"urlmon.dll", CharSet = CharSet.Auto)]
        private extern static System.UInt32 FindMimeFromData(System.UInt32 pBC,
[MarshalAs(UnmanagedType.LPStr)] System.String pwzUrl,
[MarshalAs(UnmanagedType.LPArray)] byte[] pBuffer,
System.UInt32 cbSize, [MarshalAs(UnmanagedType.LPStr)] System.String pwzMimeProposed,
System.UInt32 dwMimeFlags,
out System.UInt32 ppwzMimeOut,
System.UInt32 dwReserverd);

        public IHttpActionResult BulkExcelUpload()
        {
            esopdbEntities db = new esopdbEntities();

            //[FromBody]SubmitRSUGrantsRequest req
            DesignatedResponse response = new DesignatedResponse();
            int fileCount = 0;
            //if (HttpContext.Current.Request.Params["Username"] != null)
            //{
            //string username = HttpContext.Current.Request.Params["Username"];
            string SchemeCode = "";
            if (HttpContext.Current.Request.Params["InsiderEmp"] != null)
            {
                SchemeCode = HttpContext.Current.Request.Params["InsiderEmp"];
            }
            if (HttpContext.Current.Request.Params["Designated"] != null)
            {
                SchemeCode = HttpContext.Current.Request.Params["Designated"];
            }
            if (HttpContext.Current.Request.Params["OnProject"] != null)
            {
                SchemeCode = HttpContext.Current.Request.Params["OnProject"];
            }
            try
            {
               
                if (HttpContext.Current.Request.Files.Count > 0)
                {

                    foreach (var f in HttpContext.Current.Request.Files)
                    {
                        fileCount++;
                    }
                    var httpPostedFile = HttpContext.Current.Request.Files[0];
                    if (httpPostedFile != null)
                    {
                        
                        if (httpPostedFile.ContentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" || httpPostedFile.ContentType == "application/vnd.ms-excel")
                       
                        {
                            BinaryReader br = new BinaryReader(httpPostedFile.InputStream);
                            byte[] chkbytes = br.ReadBytes(0x10);
                            string data_as_hex = BitConverter.ToString(chkbytes);
                            string magicCheck = data_as_hex.Substring(0, 23);
                            if (magicCheck == "D0-CF-11-E0-A1-B1-1A-E1" || magicCheck.Substring(0, 11) == "50-4B-03-04")
                            {
                                string FileName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();
                                var FileExtension = Path.GetExtension(httpPostedFile.FileName).Substring(1);
                                var Fname = FileName + "." + FileExtension;
                                var FullFilePath = System.Web.Hosting.HostingEnvironment.MapPath("~/RSUGrantBulk/") + Fname;
                                httpPostedFile.SaveAs(FullFilePath);


                                if (File.Exists(FullFilePath))
                                {
                                    IExcelDataReader excelReader;
                                    DataSet result;
                                    using (FileStream stream = File.Open(FullFilePath, FileMode.Open, FileAccess.Read))
                                    {
                                        if (FileExtension == "xls")
                                        {
                                            excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
                                        }
                                        else
                                        {
                                            excelReader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                                        }
                                        result = excelReader.AsDataSet(new ExcelDataSetConfiguration()
                                        {
                                            ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                                            {
                                                UseHeaderRow = true
                                            }
                                        });
                                    }
                                    if (File.Exists(FullFilePath))
                                    {
                                        File.Delete(FullFilePath);
                                    }
                                    if (result.Tables.Count > 0)
                                    {
                                        if (result.Tables[0].Rows.Count > 0)
                                        {
                                         
                                            bool invalid = false;
                                            DataTable dt1 = new DataTable();
                                            DataTable firstTable = new DataTable();
                                            firstTable.Columns.Add("TokenNo", System.Type.GetType("System.String"));
                                            firstTable.Columns.Add("InsiderEmp", System.Type.GetType("System.Boolean"));
                                            firstTable.Columns.Add("Designated", System.Type.GetType("System.Boolean"));
                                            firstTable.Columns.Add("OnProject", System.Type.GetType("System.Boolean"));
                                            //firstTable.Columns.Add("InsiderEmp", System.Type.GetType("System.Boolean"));
                                            foreach (DataRow dr in result.Tables[0].Rows)
                                            {
                                                DataRow dr_ = firstTable.NewRow();

                                                double val;
                                                if (double.TryParse(dr[0].ToString(), out val))
                                                {
                                                    dr_["TokenNo"] = val.ToString();
                                                }
                                                else
                                                {
                                                    dr_["TokenNo"] = dr[0].ToString();
                                                }
                                                dr_["InsiderEmp"] = dr[1];
                                                dr_["Designated"] = dr[2];
                                                dr_["OnProject"] = dr[3];
                                                //dr_["OptionsGranted"] = dr[1];

                                                Regex r = new Regex("^[a-zA-Z0-9]*$");
                                                if (!r.IsMatch(dr_["TokenNo"].ToString()))
                                                {
                                                    invalid = true;
                                                    response.Message = "Token No. should be alphanumeric.";//"Error found. "+ HttpContext.Current.Request.Files.Count.ToString()+" count" + fileCount.ToString();
                                                    response.Errors = "Token No. should be alphanumeric.";

                                                    break;
                                                }
                                                else
                                                {
                                                    if (dr_["TokenNo"].ToString().Trim() == "")
                                                    {
                                                        invalid = true;
                                                        response.Message = "Token number can't be blank, please check data and re-upload";//"Error found. "+ HttpContext.Current.Request.Files.Count.ToString()+" count" + fileCount.ToString();
                                                        response.Errors = "Token number can't be blank, please check data and re-upload";
                                                        break;
                                                    }
                                                }

                                                bool IE;
                                                if (!bool.TryParse(dr_["InsiderEmp"].ToString(), out IE))
                                                {
                                                    invalid = true;
                                                    if (dr_["InsiderEmp"].ToString().Trim() == "")
                                                    {
                                                        response.Message = "Insider Employee can't be blank, please check data and re-upload";//"Error found. "+ HttpContext.Current.Request.Files.Count.ToString()+" count" + fileCount.ToString();
                                                        response.Errors = "Insider Employee can't be blank, please check data and re-upload";
                                                    }
                                                    else
                                                    {
                                                        response.Message = "Insider Employee should be Boolean(true/false).";//"Error found. "+ HttpContext.Current.Request.Files.Count.ToString()+" count" + fileCount.ToString();
                                                        response.Errors = "Insider Employee should be Boolean(true/false).";
                                                    }
                                                    break;
                                                }

                                                bool DP;
                                                if (!bool.TryParse(dr_["Designated"].ToString(), out DP))
                                                {
                                                    invalid = true;
                                                    if (dr_["Designated"].ToString().Trim() == "")
                                                    {
                                                        response.Message = "Designated Person can't be blank, please check data and re-upload";//"Error found. "+ HttpContext.Current.Request.Files.Count.ToString()+" count" + fileCount.ToString();
                                                        response.Errors = "Designated Person can't be blank, please check data and re-upload";
                                                    }
                                                    else
                                                    {
                                                        response.Message = "Designated Person should be Boolean(true/false).";//"Error found. "+ HttpContext.Current.Request.Files.Count.ToString()+" count" + fileCount.ToString();
                                                        response.Errors = "Designated Person should be Boolean(true/false).";
                                                    }
                                                    break;
                                                }

                                                bool OP;
                                                if (!bool.TryParse(dr_["OnProject"].ToString(), out OP))
                                                {
                                                    invalid = true;
                                                    if (dr_["OnProject"].ToString().Trim() == "")
                                                    {
                                                        response.Message = "OnProject Person can't be blank, please check data and re-upload";//"Error found. "+ HttpContext.Current.Request.Files.Count.ToString()+" count" + fileCount.ToString();
                                                        response.Errors = "OnProject Person can't be blank, please check data and re-upload";
                                                    }
                                                    else
                                                    {
                                                        response.Message = "OnProject Person should be Boolean(true/false).";//"Error found. "+ HttpContext.Current.Request.Files.Count.ToString()+" count" + fileCount.ToString();
                                                        response.Errors = "OnProject Person should be Boolean(true/false).";
                                                    }
                                                    break;
                                                }


                                                firstTable.Rows.Add(dr_);


                                            }

                                            if (invalid)
                                            {
                                                return Ok(response);

                                            }

                                           
                                            var dtToken = new SqlParameter("udf_BulkUpload", SqlDbType.Structured);
                                            dtToken.Value = firstTable;
                                            dtToken.TypeName = "dbo.BulkUploadTokenDesignated";

                                            var getInValidTokens = db.Database.SqlQuery<DesignatedUploadedToken>("Usp_BulkUploadTokensDesinated @udf_BulkUpload",
                                                    dtToken).ToList();


                                           
                                            if (getInValidTokens.Count > 0)
                                            {
                                                response.Errors = "Few Uploaded tokens are not exist in masters.";
                                                response.Message = "Please upload valid tokenid";
                                                //response.InValidTokens = getInValidTokens;
                                                return Ok(response);
                                            }

                                            //Coment By BhojrajSingh 24-Nov-2021

                                            //var checkSchemeAlreadyExist = (from sm in db.SchemeMasters
                                            //                               join rgm in db.RSUGrantMappings on sm.SchemeID equals rgm.SchemeID
                                            //                               where sm.SchemeCode == SchemeCode
                                            //                               select rgm
                                            //                       ).ToList();

                                            //if (checkSchemeAlreadyExist.Count > 0)
                                            //{
                                            //    //Scheme Already mapped to user
                                            //    response.Errors = "Selected schemeCode is already assigned to user's";
                                            //    response.Message = "Please select different SchemeCode";
                                            //    return Ok(response);
                                            //}

                                            var duplicates = firstTable.AsEnumerable().GroupBy(r => r[0]).Where(gr => gr.Count() > 1).ToList();
                                            Console.WriteLine("Duplicate found: {0}", duplicates.Any());


                                            
                                            if (duplicates.Count < 1)
                                            {
                                                //response.Message = "Please upload Sucess";

                                                foreach (DataRow dr in result.Tables[0].Rows)
                                                {
                                                    bool OnProject, Designated, InsiderEmp;
                                                    if (dr[1] == null)
                                                    {
                                                        InsiderEmp = false;
                                                    }
                                                    else
                                                    {
                                                        InsiderEmp = bool.Parse( dr[1].ToString());
                                                    }
                                                    if (dr[2] == null)
                                                    {
                                                        Designated = false;
                                                    }
                                                    else
                                                    {
                                                        Designated = bool.Parse(dr[2].ToString());
                                                    }
                                                    if (dr[3] == null)
                                                    {
                                                        OnProject = false;
                                                    }
                                                    else
                                                    {
                                                        OnProject = bool.Parse(dr[3].ToString());
                                                    }
                                                    db.Database.ExecuteSqlCommand(
                                                      "usp_UpdateRole_insider @TokenId,@InsiderEmp, @OnProject, @Designated",
                                                      new SqlParameter("TokenId", dr[0]),
                                                      //new SqlParameter("OnProject", getPayroll.OnProject ?? (object)DBNull.Value),
                                                      //new SqlParameter("Designated", getPayroll.Designated ?? (object)DBNull.Value)
                                                      new SqlParameter("InsiderEmp", InsiderEmp),
                                                      new SqlParameter("OnProject",OnProject ),
                                                                  new SqlParameter("Designated", Designated)
                                                                  );

                                                }

                                                response.Message = "Success";
                                                response.Errors = "File upload Success.";
                                                

                                                //if (getPayroll.Designated != null || getPayroll.OnProject != null)
                                                //{
                                                //    db.Database.ExecuteSqlCommand(
                                                //      "usp_UpdateRole @TokenId, @OnProject, @Designated",
                                                //      new SqlParameter("TokenId", getPayroll.EmpCode),
                                                //                  new SqlParameter("OnProject", getPayroll.OnProject ?? (object)DBNull.Value),
                                                //                  new SqlParameter("Designated", getPayroll.Designated ?? (object)DBNull.Value)
                                                //                  );

                                                //    //Entities db = new Entities();

                                                //    //Get Form A Id
                                                //    //int FormAId = db.Database.SqlQuery<int>("usp_GetFormAId @TokenId",
                                                //    //new SqlParameter("TokenId", empMaster.EmpID)).FirstOrDefault();                                      

                                                //    EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                                                //    new SqlParameter("mailer", "FormACreated")
                                                //    ).FirstOrDefault();

                                                //    AllEmailsFormAUrl list = db.Database.SqlQuery<AllEmailsFormAUrl>("USP_FormATransferMail @TokenId",
                                                //    new SqlParameter("TokenId", getPayroll.EmpCode)).FirstOrDefault();
                                                //    //List<AllEmails> list = new List<AllEmails>();

                                                //    //int emailcount = list.Count;
                                                //    int successful = 0;
                                                //    int failed = 0;

                                                //    if (list != null)
                                                //    {

                                                //        string str = ConfigurationManager.AppSettings["FormAUrl"] + list.FormAID.ToString();

                                                //        bool emailsent = Mailer.SendEmailAll(list.EmpID, list.EmployeeName, list.OfficialEmailId, data.EmailSubject, data.EmailContent.Replace("_Link_", str).Replace("_NAME_", list.EmployeeName), data.Attachment, "FormACreated");
                                                //        if (emailsent)
                                                //        {
                                                //            //Console.WriteLine("Email sent to '" + list[i].OfficialEmailId + "' successfully.");

                                                //            db.Database.ExecuteSqlCommand("USP_FormAUpdateMailURL @FormAID", new SqlParameter("FormAID", list.FormAID));

                                                //            successful++;
                                                //        }
                                                //        else
                                                //        {
                                                //            //Console.WriteLine("Email sending to '" + list[i].OfficialEmailId + "' failed.");
                                                //            failed++;
                                                //        }
                                                //        //}

                                                //    }

                                                //}
                                            }
                                            else
                                            {

                                                response.Message = "Please upload unique token number only";
                                                response.Errors = "Duplicate token number Found.";
                                            }
                                        }
                                        else
                                        {
                                            response.Message = "Error found.";
                                            response.Errors = "Excel file is empty.";
                                        }
                                    }
                                    else
                                    {
                                        response.Message = "Please upload file with atleast 1 record";
                                        response.Errors = "Excel file is empty.";
                                    }
                                }
                                else
                                {
                                    response.Message = "File upload failed.";
                                    response.Errors = "Something went wrong. Please try again.";
                                }
                            }
                            else
                            {
                                response.Message = "---";
                                //response.Message = mime + "     Please upload excel file only";
                                response.Errors = "Please upload excel file only";
                            }
                        }
                        else
                        {
                            response.Message = "Please upload excel file only";
                            //response.Message = mime + "     Please upload excel file only";
                            response.Errors = "Please upload excel file only";
                        }
                    }
                }
                else
                {
                    response.Message = "Please upload a file " + fileCount.ToString();
                    response.Errors = "No file found.";
                }
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.Message = "Invalid input present in excel file, please correct data and re-upload.";//"Error found. "+ HttpContext.Current.Request.Files.Count.ToString()+" count" + fileCount.ToString();
                response.Errors = "Invalid input present in excel file, please correct data and re-upload."; //ex.Message;//
                //response.Custom = "exception catch";
                return Ok(response);
            }

            //}
            //else
            //{

            //    return BadRequest();
            //}
        }

        //test
    }
}
