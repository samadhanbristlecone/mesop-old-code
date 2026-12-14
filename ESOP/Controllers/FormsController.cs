using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Http;
using ESOP.Helper;
using ESOP.Models;
namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] { 3})]
    public class FormsController : ApiController
    {
        private string FormFilePath;
        esopdbEntities db = new esopdbEntities();
        // GET: Forms
        [HttpPost]
        public IHttpActionResult UploadForm()
        {
            fileUploadData data = new fileUploadData();
            FormFilePath = ConfigurationManager.AppSettings["FormFilePath"];
            string ExerciseID = HttpContext.Current.Request.Params["ExerciseID"];
            string FormID = HttpContext.Current.Request.Params["FormID"];
            if (!string.IsNullOrEmpty(ExerciseID) && !string.IsNullOrEmpty(FormID))
            {
                HttpPostedFile uploadedFile = HttpContext.Current.Request.Files["file"];
                if (uploadedFile != null)
                {
                    string FileName = ExerciseID + "_" + DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();
                    string fExtension = Path.GetExtension(uploadedFile.FileName.ToLower());
                    if (fExtension == ".pdf" || fExtension == ".png" || fExtension == ".jpg" || fExtension == ".jpeg")
                    {
                        BinaryReader br = new BinaryReader(uploadedFile.InputStream);
                        byte[] chkbytes = br.ReadBytes(0x10);
                        string data_as_hex = BitConverter.ToString(chkbytes);
                        string magicCheck = data_as_hex.Substring(0, 35);
                        if (magicCheck == "FF-D8-FF-E0-00-10-4A-46-49-46-00-01" || magicCheck.Substring(0, 14) == "25-50-44-46-2D" || magicCheck.Substring(0, 23) == "89-50-4E-47-0D-0A-1A-0A" || magicCheck.Substring(0, 14) == "25-50-44-46-2d" || magicCheck.Substring(0, 11) == "FF-D8-FF-DB" || magicCheck.Substring(0, 11) == "FF-D8-FF-EE" || magicCheck.Substring(0, 23) == "D0-CF-11-E0-A1-B1-1A-E1" || magicCheck.Substring(0, 11) == "50-4B-03-04")

                        {
                            int iExerciseID = Convert.ToInt32(ExerciseID);
                            int iFormID = Convert.ToInt32(FormID);
                            FormFilePath = System.Web.Hosting.HostingEnvironment.MapPath("~/ExerciseForms/");
                            uploadedFile.SaveAs(FormFilePath + FileName + fExtension);
                            data.fileName = FileName;
                            data.FileSize = uploadedFile.ContentLength;
                            data.status = 1;
                            data.statusMessage = "File Uploaded Successfully";
                            var exerciseData = db.ExerciseFormMappings.Where(o => o.ExerciseID == iExerciseID && o.FormID == iFormID).FirstOrDefault();
                            if (exerciseData != null)
                            {
                                exerciseData.FileName = FileName + fExtension;
                                exerciseData.ModifiedDate = DateTime.Now;
                            }
                            else
                            {
                                db.ExerciseFormMappings.Add(
                                    new ExerciseFormMapping
                                    {
                                        CreatedDate = DateTime.Now,
                                        ExerciseID = iExerciseID,
                                        FormID = iFormID,
                                        IsActive = true,
                                        FileName = FileName + fExtension,
                                        ModifiedDate = DateTime.Now
                                    }
                                    );
                            }
                            db.SaveChanges();
                        }
                        else
                        {
                            data.statusMessage = "Please upload valid file type.";
                        }

                        return Ok(data);
                    }
                    else
                    {
                        throw new HttpResponseException(HttpStatusCode.BadRequest);
                    }
                }
                else
                {
                    throw new HttpResponseException(HttpStatusCode.BadRequest);
                }
            }
            else
            {
                throw new HttpResponseException(HttpStatusCode.BadRequest);
            }

        }

        [HttpPost, ActionName("GetUploadedFile")]
        public IHttpActionResult GetUploadedFile(GetUploadedFile_Req req)
        {
            var ListResponse = new ListResponse();
            try
            {
                var Data = db.Database.SqlQuery<GetUploadedFile_Resp>("usp_get_DocumentUploadPath @ExerciseID",
                    new SqlParameter("ExerciseID", req.ExerciseID)).ToList();

                if (Data != null && Data.Count > 0)
                {
                    ListResponse = new ListResponse()
                    {
                        ID = 1,
                        ResponseData = Data,
                        Message = "Success"
                    };
                    return Ok(ListResponse);
                }
                else

                {
                    ListResponse = new ListResponse()
                    {
                        ID = 0,
                        ResponseData = null,
                        Message = "Success"
                    };
                    return Ok(ListResponse);


                }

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
}