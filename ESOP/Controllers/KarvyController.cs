using ESOP.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Data.SqlClient;
using static ESOP.Helper.Alerts;
using System.Data;
using ESOP.Helper;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] { 5})]
    public class KarvyController : ApiController
    {
        [ActionName("KarvyBulkUpload")]
        [HttpPost]
        public HttpResponseMessage KarvyBulkUpload()
        {
            try
            {
                var uploadedFile = HttpContext.Current.Request.Files["file"];
                if (uploadedFile == null)
                {
                    return Request.CreateResponse(HttpStatusCode.Forbidden, "Please upload file.");
                }
                //else if ((Path.GetExtension(uploadedFile.FileName) != ".xls") || (Path.GetExtension(uploadedFile.FileName) != ".xlsx"))
                //{
                //    return Request.CreateResponse(HttpStatusCode.Forbidden, "Please upload valid excel file");
                //}
                BinaryReader br = new BinaryReader(uploadedFile.InputStream);
                byte[] chkbytes = br.ReadBytes(0x10);
                string data_as_hex = BitConverter.ToString(chkbytes);
                string magicCheck = data_as_hex.Substring(0, 23);
                if (magicCheck == "D0-CF-11-E0-A1-B1-1A-E1" || magicCheck.Substring(0, 11) == "50-4B-03-04")
                {
                    var result = new BulkUploadBusinessLogic().BulkUploadExcel(uploadedFile);
                    return Request.CreateResponse(HttpStatusCode.OK, new { Message = "Success" });
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.OK, new { Message = "Kindly upload excel file only." });
                }

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }
            finally
            {
                GC.Collect();
            }
        }

        [HttpPost, ActionName("KarvyReport")]
        public HttpResponseMessage KarvyReport([FromBody]KarvyInput karvyInput)
        {
            try
            {

                using (var db = new esopdbEntities())
                {
                    var karvyList = new List<KarvyData>();
                    var result = db.Database.SqlQuery<KarvyReport>("SP_KarvyReportFilter @PageNo, @SearchVal,@ViolationAmount,@FromDate," +
                        "@ToDate, @EmpOrPanNo, @SearchType",
                    new SqlParameter("PageNo", karvyInput.PageNo),
                    new SqlParameter("SearchVal", ((object)karvyInput.SearchVal) ?? DBNull.Value),
                    new SqlParameter("ViolationAmount", ((object)karvyInput.ViolationAmount) ?? DBNull.Value),
                    new SqlParameter("FromDate", ((object)karvyInput.FromDate) ?? DBNull.Value),
                    new SqlParameter("ToDate", ((object)karvyInput.ToDate) ?? DBNull.Value),
                    new SqlParameter("EmpOrPanNo", ((object)karvyInput.EmpOrPanNo) ?? DBNull.Value),
                    new SqlParameter("SearchType", ((object)karvyInput.SearchType) ?? DBNull.Value)).ToList();
                    var response = new KarvyResponse();
                    if (result.Count() > 0)
                    {
                        response.ID = 1;
                        response.Message = "Success";
                        response.ResponseData = result;
                        response.Count = result.Count;
                    }
                    else
                    {
                        response.ID = 2;
                        response.Message = "Data Not Found";
                        response.ResponseData = result;
                        //response.Count = result.FirstOrDefault().Serial;

                    }

                    return Request.CreateResponse(HttpStatusCode.OK, response);

                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }
        }



        [HttpPost, ActionName("KarvyAskForDeclaration")]
        public HttpResponseMessage KarvyAskForDeclaration([FromBody]KarvyAskForDeclarationInput req)
        {
            try
            {

                var response = new KarvyResponse();
                if (req == null)
                {
                    response = new KarvyResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" };
                    return Request.CreateResponse(HttpStatusCode.OK, response);
                }

                using (var db = new esopdbEntities())
                {
                    int count = 0;
                    string outsideEmp = "";

                    var customDateDiff = (req.ToDate != null && req.FromDate != null) ? Convert.ToInt32((req.ToDate - req.FromDate).Value.TotalDays.ToString()) : 0;

                    foreach (KarvyAskForDeclarationInputFinal karvyData in req.AskForDeclarationInput)
                    {

                        SqlParameter returnCode = new SqlParameter("@Output", System.Data.SqlDbType.Int, 10);
                        returnCode.Direction = System.Data.ParameterDirection.Output;

                        SqlParameter returnEmp = new SqlParameter("@OutsideEmp", System.Data.SqlDbType.VarChar, 100);
                        returnEmp.Direction = System.Data.ParameterDirection.Output;

                        var Result =
                            db.Database.SqlQuery<KarvyAskForDeclarationInputFinal>("SP_InsertKarvyAskForDeclare @DPID, @CLID, @Name, @JT1, @JT2, @MCode," +
                            " @PAN_No, @TransactionDate, @TransactionAmount, @TransactionEndDate, @Bought, @Sold, @CreatedBy, @Remark, " +
                            " @ViolationType, @ViolationStatusID, @RID, @Output out, @OutsideEmp out ",
                                  new SqlParameter("DPID", ((object)karvyData.DPID) ?? DBNull.Value),
                                  new SqlParameter("CLID", ((object)karvyData.CLID) ?? DBNull.Value),
                                  new SqlParameter("Name", ((object)karvyData.Name) ?? DBNull.Value),
                                  new SqlParameter("JT1", ((object)karvyData.JT1) ?? DBNull.Value),
                                  new SqlParameter("JT2", ((object)karvyData.JT2) ?? DBNull.Value),
                                  new SqlParameter("MCode", ((object)karvyData.MCode) ?? DBNull.Value),
                                  new SqlParameter("PAN_No", ((object)karvyData.PAN_No) ?? DBNull.Value),
                                  new SqlParameter("TransactionDate", ((object)karvyData.TransactionDate) ?? DBNull.Value),
                                  new SqlParameter("TransactionAmount", ((object)karvyData.TransactionAmount) ?? DBNull.Value),
                                  new SqlParameter("TransactionEndDate", ((object)karvyData.TransactionEndDate) ?? DBNull.Value),
                                  new SqlParameter("Bought", ((object)karvyData.Bought) ?? DBNull.Value),
                                  new SqlParameter("Sold", ((object)karvyData.Sold) ?? DBNull.Value),
                                  new SqlParameter("CreatedBy", ((object)req.CreatedBy) ?? DBNull.Value),
                                  new SqlParameter("Remark", ((object)req.Remark) ?? DBNull.Value),
                                  new SqlParameter("ViolationType", ((object)req.ViolationType) ?? DBNull.Value),
                                  new SqlParameter("ViolationStatusID", ((object)req.ViolationStatusID) ?? DBNull.Value),
                                  new SqlParameter("RID", ((object)karvyData.ID) ?? DBNull.Value),
                                  returnCode, returnEmp).ToList();

                        var result = (object)returnCode.Value == DBNull.Value ? 0 : (int)returnCode.Value;
                        count = 0 < result ? (count + 1) : count;

                        outsideEmp = string.IsNullOrEmpty(returnEmp.Value.ToString()) ? outsideEmp : outsideEmp + "," + returnEmp.Value.ToString();
                        
                        var violationType = req.ViolationType == "10lakhs" ? "CaseOfViolation_10Lakhs" :
                                          req.ViolationType == "2.5cr" ? "CaseOfViolation_2.5Cr" :
                                          (req.ViolationType == "tradeincw" && 7 <= customDateDiff) ? "CaseOfViolation_WC" : "";

                        if (violationType != "" && 0 < result)
                        {
                            var vd = db.Database.SqlQuery<ViolationAlertDetail>("SP_GetViolationAlertDetail @RID ",
                            new SqlParameter("RID", (object)karvyData.ID ?? DBNull.Value)).FirstOrDefault();

                            if (vd != null && !string.IsNullOrEmpty(vd.EmpID))
                            {
                                AlertResponse alertResponse = new AlertResponse();
                                AlertViolation av = new AlertViolation();
                                var message = "Trade value exceeding : " + req.ViolationType;
                                notify(message, "Case Of Violation", DateTime.Now, vd.ID, 0, false, false);
                                var bought = (object)vd.Bought != null ? Convert.ToInt32(vd.Bought) : 0;
                                var sold = (object)vd.Sold != null ? Convert.ToInt32(vd.Sold) : 0;
                                av.TotalTrade = Convert.ToString(bought + sold);
                                av.TransactionAmount = Convert.ToString(vd.TransactionAmount);
                                av.TransactionDate = vd.TransactionDate;
                                av.TokenNumber = vd.EmpID;
                                av.Name = vd.EmpName;
                                av.FromDate = vd.FromDate;
                                av.ToDate = vd.ToDate;
                                alertResponse = SendCaseOfViolationAlert(av, violationType);
                            }
                        }

                    }

                    if (0 < count)
                    {
                        response.ID = 1;
                        response.Message = count + " Success out of " + req.AskForDeclarationInput.Count;
                        response.ResponseData = outsideEmp;
                    }
                    else
                    {
                        response.ID = 2;
                        response.Message = "Data Not Inserted";
                        response.ResponseData = outsideEmp;
                    }
                    return Request.CreateResponse(HttpStatusCode.OK, response);

                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }
        }


        [HttpPost, ActionName("GetViolationSummary")]
        public HttpResponseMessage GetViolationSummary([FromBody]ViolationSummaryInput req)
        {
            try
            {
                var response = new KarvyResponse();
                if (req == null)
                {
                    response = new KarvyResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" };
                    return Request.CreateResponse(HttpStatusCode.OK, response);
                }

                using (var db = new esopdbEntities())
                {
                    var result = db.Database.SqlQuery<ViolationSummary>("SP_GetViolationSummary @PageNo, @EmpID",
                              new SqlParameter("PageNo", req.PageNo),
                              new SqlParameter("EmpID", req.EmpID ?? string.Empty)).ToList();

                    if (0 < result.Count())
                    {
                        response.ID = 1;
                        response.Message = "Success";
                        response.ResponseData = result;
                        response.Count = result.Count;
                    }
                    else
                    {
                        response.ID = 2;
                        response.Message = "Data Not Found";
                        response.ResponseData = result;
                    }
                    return Request.CreateResponse(HttpStatusCode.OK, response);

                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }
        }


        [HttpPost, ActionName("UpdateViolationStatus")]
        public HttpResponseMessage UpdateViolationStatus()
        {
            try
            {

                var response = new KarvyResponse();
                string DocFilePath = System.Web.Hosting.HostingEnvironment.MapPath("~/KarvyExceptionDocuments");
                var httpRequest = HttpContext.Current.Request;

                string CreatedBy = httpRequest.Params["CreatedBy"];
                string Remark = httpRequest.Params["Remark"];
                string ViolationStatusID = httpRequest.Params["ViolationStatusID"];
                string PAN_No = httpRequest.Params["PAN_No"];
                string RID = httpRequest.Params["RID"];
                string ViolationType = httpRequest.Params["ViolationType"];
                HttpPostedFile uploadedFile = httpRequest.Files.Count > 0 ? httpRequest.Files["File"] : null;
                string DocumentFileName = "";

                if (uploadedFile != null && !string.IsNullOrEmpty(uploadedFile.FileName.ToString()))
                {
                    string FileName = PAN_No + "_" + RID + "_" + DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() +
                        DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();
                    string fExtension = Path.GetExtension(uploadedFile.FileName);
                    if (!Directory.Exists(DocFilePath))
                    {
                        Directory.CreateDirectory(DocFilePath);
                    }
                    string filePath = Path.Combine(DocFilePath, FileName + fExtension);
                    uploadedFile.SaveAs(filePath);
                    DocumentFileName = FileName + fExtension;
                }

                using (var db = new esopdbEntities())
                {
                    SqlParameter returnCode = new SqlParameter("@Output", System.Data.SqlDbType.Int, 10);
                    returnCode.Direction = System.Data.ParameterDirection.Output;

                    var Result = db.Database.SqlQuery<UpdateViolationStatusInput>("SP_InsertUpdatedViolationStatus @CreatedBy, @Remark, " +
                        " @ViolationStatusID, @PAN_No, @RID, @DocumentFileName, @Output out ",
                              new SqlParameter("CreatedBy", (object)CreatedBy ?? DBNull.Value),
                              new SqlParameter("Remark", (object)Remark ?? DBNull.Value),
                              new SqlParameter("ViolationStatusID", (object)ViolationStatusID ?? DBNull.Value),
                              new SqlParameter("PAN_No", (object)PAN_No ?? DBNull.Value),
                              new SqlParameter("RID", (object)RID ?? DBNull.Value),
                              new SqlParameter("DocumentFileName", (object)DocumentFileName ?? DBNull.Value),
                              returnCode).ToList();

                    int count = (object)returnCode.Value == DBNull.Value ? 0 : (int)returnCode.Value;

                    if (0 < count)
                    {

                        if ((ViolationType == "tradeincw" && ViolationStatusID == "4") || ViolationStatusID == "7")
                        {
                            var vd = db.Database.SqlQuery<ViolationAlertDetail>("SP_GetViolationAlertDetail @RID ",
                            new SqlParameter("RID", (object)RID ?? DBNull.Value)).FirstOrDefault();
                            if (vd != null && !string.IsNullOrEmpty(vd.EmpID))
                            {
                                AlertResponse alertResponse = new AlertResponse();
                                AlertViolation av = new AlertViolation();
                                var message = ViolationStatusID == "4" ? "Approved Trade value exceeding : " + ViolationType :
                                    "Reminder for clarification";
                                notify(message, "Case Of Violation", DateTime.Now, vd.ID, 0, false, false);
                                var bought = (object)vd.Bought != null ? Convert.ToInt32(vd.Bought) : 0;
                                var sold = (object)vd.Sold != null ? Convert.ToInt32(vd.Sold) : 0;
                                av.TotalTrade = Convert.ToString(bought + sold);
                                av.TransactionAmount = vd.TransactionAmount;
                                av.TransactionDate = vd.TransactionDate;
                                av.TokenNumber = vd.EmpID;
                                av.Name = vd.EmpName;
                                av.FromDate = vd.FromDate;
                                av.ToDate = vd.ToDate;
                                var type = ViolationStatusID == "4" ? "CaseOfViolation_WC_A" : "CaseOfViolation_Reminder";
                                alertResponse = SendCaseOfViolationAlert(av, type);
                            }
                        }

                        response.ID = 1;
                        response.Message = "Data Inserted Successfully";
                        response.ResponseData = null;
                    }
                    else
                    {
                        response.ID = 2;
                        response.Message = "Data Not Inserted";
                        response.ResponseData = null;
                    }
                    return Request.CreateResponse(HttpStatusCode.OK, response);

                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }
        }

        [HttpPost, ActionName("ViolationSummaryDetails")]
        public HttpResponseMessage ViolationSummaryDetails([FromBody]ViolationSummaryDetailsInput req)
        {
            try
            {
                var response = new KarvyResponse();
                if (req == null)
                {
                    response = new KarvyResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" };
                    return Request.CreateResponse(HttpStatusCode.OK, response);
                }

                using (var db = new esopdbEntities())
                {
                    var result = db.Database.SqlQuery<ViolationSummaryDetails>("SP_GetViolationSummaryDetails @PageNo, @RID",
                              new SqlParameter("PageNo", req.PageNo),
                              new SqlParameter("RID", req.RID)).ToList();

                    if (0 < result.Count())
                    {
                        response.ID = 1;
                        response.Message = "Success";
                        response.ResponseData = result;
                        response.Count = result.Count;
                    }
                    else
                    {
                        response.ID = 2;
                        response.Message = "Data Not Found";
                        response.ResponseData = result;
                    }
                    return Request.CreateResponse(HttpStatusCode.OK, response);

                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }
        }


        [HttpPost, ActionName("GetClosingValue")]
        public HttpResponseMessage GetClosingValue([FromBody]ClosingValueReq req)
        {
            try
            {
                var response = new KarvyResponse();
                if (req == null)
                {
                    response = new KarvyResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" };
                    return Request.CreateResponse(HttpStatusCode.OK, response);
                }

                using (var db = new esopdbEntities())
                {
                    var result = db.Database.SqlQuery<ClosingValueReq>("SP_GetClosingValueToKarvyUpload @FromDate, @ToDate",
                              new SqlParameter("FromDate", ((object)req.FromDate) ?? DBNull.Value),
                              new SqlParameter("ToDate", ((object)req.ToDate) ?? DBNull.Value)).ToList();

                    if (0 < result.Count())
                    {
                        response.ID = 1;
                        response.Message = "Success";
                        response.ResponseData = result[0].ClosingValue.ToString();
                        response.Count = result.Count;
                    }
                    else
                    {
                        response.ID = 2;
                        response.Message = "Data Not Found";
                        response.ResponseData = null;
                    }
                    return Request.CreateResponse(HttpStatusCode.OK, response);

                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex);
            }
        }


        [ActionName("KarvyValidationAndPreview")]
        [HttpPost]
        public HttpResponseMessage KarvyValidationAndPreview()
        {
            try
            {
                var fromDate = DateTime.MinValue;
                DateTime.TryParse(HttpContext.Current.Request.Params["FromDate"], out fromDate);

                var toDate = DateTime.MaxValue;
                DateTime.TryParse(HttpContext.Current.Request.Params["ToDate"], out toDate);

                var uploadedFile = HttpContext.Current.Request.Files["file"];

                if (uploadedFile == null || string.IsNullOrEmpty(uploadedFile.FileName))
                {
                    return Request.CreateResponse(HttpStatusCode.Forbidden, "Please upload .xls file.");
                }

                BinaryReader br = new BinaryReader(uploadedFile.InputStream);
                byte[] chkbytes = br.ReadBytes(0x10);
                string data_as_hex = BitConverter.ToString(chkbytes);
                string magicCheck = data_as_hex.Substring(0, 23);
                if (magicCheck == "D0-CF-11-E0-A1-B1-1A-E1" || magicCheck.Substring(0, 11) == "50-4B-03-04")
                {
                    uploadedFile.SaveAs(System.Web.Hosting.HostingEnvironment.MapPath("~/KarvyFiles/") + "\\" + uploadedFile.FileName); //upload files to folder
                    string excelPath = System.Web.Hosting.HostingEnvironment.MapPath("~/KarvyFiles/") + Path.GetFileName(uploadedFile.FileName); //get server path
                    var dtExcelData = ExcelReaders.ReadExcel(excelPath); //Read Excel File Convert to DataTable
                    File.Delete(excelPath);//delete file from KarvyFiles folder
                    var response = new KarvyResponse();

                    int flag = 0;
                    List<KarvyDataUpload> karvyData = new List<KarvyDataUpload>();

                    if (dtExcelData.Columns[KarvyXLIndx.DPID].ColumnName != "DPID" || dtExcelData.Columns[KarvyXLIndx.CLID].ColumnName != "CLID" ||
                        dtExcelData.Columns[KarvyXLIndx.NAME].ColumnName != "NAME" || dtExcelData.Columns[KarvyXLIndx.PAN_NO].ColumnName != "PAN_NO" ||
                        dtExcelData.Columns[KarvyXLIndx.JT1].ColumnName != "JT1" || dtExcelData.Columns[KarvyXLIndx.JT2].ColumnName != "JT2" ||
                        dtExcelData.Columns[KarvyXLIndx.TRANSACTION_DATE].ColumnName != "HOLDING_AS_ON" || dtExcelData.Columns[KarvyXLIndx.MCODE].ColumnName != "MCODE" ||
                        dtExcelData.Columns[KarvyXLIndx.HOLDING].ColumnName != "HOLDING_NO")
                    {
                        response.ID = 4;
                        response.Message = "Please upload a file of downloaded template";
                        response.ResponseData = karvyData;
                        response.Count = 0;
                        return Request.CreateResponse(HttpStatusCode.OK, response);
                    }

                    foreach (var dr in dtExcelData.Rows)
                    {
                        var col = (dr as DataRow).ItemArray;
                        DateTime TxnDate;
                        if (string.IsNullOrEmpty(col[KarvyXLIndx.DPID].ToString()) || string.IsNullOrEmpty(col[KarvyXLIndx.CLID].ToString()) ||
                        string.IsNullOrEmpty(col[KarvyXLIndx.NAME].ToString()) || string.IsNullOrEmpty(col[KarvyXLIndx.PAN_NO].ToString()) ||
                        string.IsNullOrEmpty(col[KarvyXLIndx.TRANSACTION_DATE].ToString()) || string.IsNullOrEmpty(col[KarvyXLIndx.HOLDING].ToString()) ||
                        !col[KarvyXLIndx.DPID].ToString().Any(char.IsLetterOrDigit) || !col[KarvyXLIndx.CLID].ToString().Any(char.IsLetterOrDigit) ||
                        !col[KarvyXLIndx.NAME].ToString().Any(char.IsLetterOrDigit) || !col[KarvyXLIndx.PAN_NO].ToString().Any(char.IsLetterOrDigit) ||
                        !col[KarvyXLIndx.HOLDING].ToString().All(char.IsDigit))
                        {
                            flag = 1;
                            break;
                        }
                        else if (fromDate == DateTime.MinValue || toDate == DateTime.MaxValue ||
                       !DateTime.TryParse(Convert.ToString(col[KarvyXLIndx.TRANSACTION_DATE]), out TxnDate) ||
                       TxnDate < fromDate || TxnDate > toDate)
                        {
                            flag = 2;
                            break;
                        }
                        else
                        {
                            var k = new KarvyDataUpload()
                            {
                                DPID = col[KarvyXLIndx.DPID].ToString().Trim(),
                                CLID = col[KarvyXLIndx.CLID].ToString().Trim(),
                                Name = col[KarvyXLIndx.NAME].ToString().Trim(),
                                PAN_No = col[KarvyXLIndx.PAN_NO].ToString().Trim(),
                                TransactionDate = TxnDate,
                                Holding = col[KarvyXLIndx.HOLDING].ToString().Trim(),
                                JT1 = col[KarvyXLIndx.JT1].ToString().Trim(),
                                JT2 = col[KarvyXLIndx.JT2].ToString().Trim(),
                                MCode = col[KarvyXLIndx.MCODE].ToString().Trim()
                            };
                            var isDuplicatePresent = karvyData.AsEnumerable().Where(x => (x.DPID + x.CLID) == (k.DPID + k.CLID) 
                            && x.TransactionDate == k.TransactionDate && x.PAN_No == k.PAN_No).ToList();
                            if (0 < isDuplicatePresent.Count)
                            {
                                response.ID = 5;
                                response.Message = "Remove duplicate entries from file";
                                response.ResponseData = k;
                                response.Count = isDuplicatePresent.Count;
                                return Request.CreateResponse(HttpStatusCode.OK, response);
                            }
                            else
                            {
                                karvyData.Add(k);
                            }

                        }
                    }

                    if (flag == 1)
                    {
                        response.ID = 2;
                        response.Message = "Please upload a valid file where DPID, CLID, NAME, PAN_NO, HOLDING_NO & HOLDING_AS_ON should not be empty";
                        response.ResponseData = new List<KarvyDataUpload>();
                        response.Count = 0;
                        return Request.CreateResponse(HttpStatusCode.OK, response);
                    }
                    else if (flag == 2)
                    {
                        response.ID = 3;
                        response.Message = "Please upload a valid file where HOLDING_AS_ON should be between FROM and To 'Select Period' filters";
                        response.ResponseData = new List<KarvyDataUpload>();
                        response.Count = 0;
                        return Request.CreateResponse(HttpStatusCode.OK, response);
                    }
                    else
                    {
                        response.ID = 1;
                        response.Message = "Success";
                        response.ResponseData = karvyData;//dtExcelData;
                        response.Count = karvyData.Count();//dtExcelData.Rows.Count;
                        return Request.CreateResponse(HttpStatusCode.OK, response);
                    }

                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.OK, new { Message = "Kindly upload excel (.xls) file only." });
                }

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }

        }


        [ActionName("KarvyUploadData")]
        [HttpPost]
        public HttpResponseMessage KarvyUploadData(KarvyDataUploadInput karvyInput)
        {
            try
            {

                var response = new KarvyResponse();
                if (karvyInput == null)
                {
                    response = new KarvyResponse() { ID = 0, ResponseData = null, Message = "Request body is empty" };
                    return Request.CreateResponse(HttpStatusCode.OK, response);
                }
                if (karvyInput.KarvyDataToUpload.Length == 0)
                {
                    return Request.CreateResponse(HttpStatusCode.Forbidden, "Kindly provide data to upload");
                }

                int count = 1;
                DataTable dt = new DataTable();
                foreach (var col in karvyInput.KarvyDataToUpload)
                {
                    if (dt.Columns.Count == 0)
                    {
                        dt.Columns.Add("DPID", typeof(string));
                        dt.Columns.Add("CLID", typeof(string));
                        dt.Columns.Add("Name", typeof(string));
                        dt.Columns.Add("JT1", typeof(string));
                        dt.Columns.Add("JT2", typeof(string));
                        dt.Columns.Add("MCode", typeof(string));
                        dt.Columns.Add("PAN_No", typeof(string));
                        dt.Columns.Add("TransactionDate", typeof(DateTime));
                        dt.Columns.Add("Holding", typeof(string));
                        dt.Columns.Add("TransactionAmount", typeof(string));
                        dt.Columns.Add("ID", typeof(int));
                    }
                    double TxnAmount =  Convert.ToDouble(karvyInput.ClosingValue);//Convert.ToDouble(col.Holding) *
                    dt.Rows.Add(col.DPID, col.CLID, col.Name, col.JT1, col.JT2, col.MCode, col.PAN_No, col.TransactionDate, 
                        col.Holding, TxnAmount.ToString(), count);
                    count = count + 1;
                }

                using (var db = new esopdbEntities())
                {

                    SqlParameter returnCode = new SqlParameter("@Output", SqlDbType.Int, 10);
                    returnCode.Direction = ParameterDirection.Output;

                    SqlParameter datatable = new SqlParameter("@DtOfKarvyData", SqlDbType.Structured);
                    datatable.Value = dt;
                    datatable.TypeName = "dbo.KarvyTableType";

                    var result= db.Database.SqlQuery<KarvyDataUpload>("SP_UploadKarvyData @DtOfKarvyData, @Output out",
                        datatable, returnCode).ToList();


                    if (!string.IsNullOrEmpty(returnCode.Value.ToString()) && 0 < (int)(returnCode.Value))
                    {
                        response.ID = 1;
                        response.Message = "Success";
                        response.ResponseData = null;
                        return Request.CreateResponse(HttpStatusCode.OK, response);
                    }
                    else
                    {
                        response.ID = 2;
                        response.Message = "Kindly provide valid data";
                        response.ResponseData = null;
                        response.Count = 0;
                        return Request.CreateResponse(HttpStatusCode.OK, response);
                    }

                }

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }

        }



        private void notify(string notifi, string type, DateTime specficDate, int forUser, int forRole, bool forAll, bool IsViewed)
        {
            using (var db = new esopdbEntities())
            {
                var notification = db.Database.ExecuteSqlCommand("sp_Notification @Notification,@Type,@ForSpecficDate,@ForUser,@ForRole,@ForAll,@IsViewed",
                         new SqlParameter("Notification", notifi),
                         new SqlParameter("Type", type),
                         new SqlParameter("ForSpecficDate", specficDate),
                         new SqlParameter("ForUser", forUser),
                         new SqlParameter("ForRole", forRole),
                         new SqlParameter("ForAll", forAll),
                         new SqlParameter("IsViewed", IsViewed));
            }
        }



        //[HttpPost, ActionName("GetDematAccountDetails")]
        //public IHttpActionResult GetDematAccountDetails(DematAccount_Req Req)
        //{
        //    var ListResponse = new ListResponse();
        //    try
        //    {
        //        using (var db = new esopdbEntities())
        //        {
        //            var Data = db.Database.SqlQuery<DematAccount_Resp>("USP_getDISlipList @search, @FromDate, @ToDate",
        //            new SqlParameter("TokenNo", Req.TokenNo)).ToList();

        //            if (Data != null && Data.Count > 0)
        //            {
        //                ListResponse.ID = 1;
        //                ListResponse.ResponseData = Data;
        //                ListResponse.Message = "Success";
        //                ListResponse.Count = Data.Count();
        //                return Ok(ListResponse);
        //            }

        //            else
        //            {
        //                ListResponse.ID = 0;
        //                ListResponse.ResponseData = null;
        //                ListResponse.Message = "Failed";
        //                ListResponse.Count = 0;
        //                return Ok(ListResponse);

        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        ListResponse = new ListResponse()
        //        {
        //            ID = 0,
        //            ResponseData = null,
        //            Message = "Some error occurred while processing the request" + " " + ex.Message
        //        };
        //        return Content(HttpStatusCode.InternalServerError, ListResponse);
        //    }
        //}



    }
}