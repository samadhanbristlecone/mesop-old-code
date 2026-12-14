using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using ESOP.Helper;
using ESOP.Models;
using System.Net.Http.Headers;
using IPOINTS.Models;
using System.Data.SqlClient;
//using ImageMagick.ImageOptimizers;


namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    public class UploadController : ApiController
    {
        string ImageFilePath = System.Web.Configuration.WebConfigurationManager.AppSettings.Get("ImageFilePath");
       
        public IHttpActionResult Upload()
        {
            string rp = "";
            fileUploadData fileUploadData = new fileUploadData();
            try
            {
                if (HttpContext.Current.Request.Files.Count>0)
                {
                    string g;
                }
                   //pick file with name: file
                   var t = HttpContext.Current.Request.Files.Count.ToString();
                HttpPostedFile uploadedFile = HttpContext.Current.Request.Files["file"];
                if (uploadedFile == null)
                {
                    throw new HttpResponseException(HttpStatusCode.BadRequest);
                }
                //validate and save / process the file as you wish...
                BinaryReader br = new BinaryReader(uploadedFile.InputStream);
                byte[] chkbytes = br.ReadBytes(0x10);
                string data_as_hex = BitConverter.ToString(chkbytes);
                string magicCheck = data_as_hex.Substring(0, 35);

                if (magicCheck.Substring(0, 14) == "25-50-44-46-2D" || magicCheck.Substring(0, 23) == "89-50-4E-47-0D-0A-1A-0A" || magicCheck.Substring(0, 14) == "25-50-44-46-2d" || magicCheck.Substring(0, 23) == "D0-CF-11-E0-A1-B1-1A-E1" || magicCheck.Substring(0, 11) == "50-4B-03-04" || magicCheck.Substring(0, 8) == "FF-D8-FF")
                {
                    string FileName = DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Second.ToString() + DateTime.Now.Millisecond.ToString();
                    var FileExtension = Path.GetExtension(uploadedFile.FileName).Substring(1);
                    var Fname = FileName + "." + FileExtension;
                    uploadedFile.SaveAs(System.Web.Hosting.HostingEnvironment.MapPath("~/" + ImageFilePath + "/") + Fname);



                    fileUploadData.status = 1;
                    fileUploadData.FileSize = uploadedFile.ContentLength;
                    fileUploadData.statusMessage = "File Uploaded successfully";
                    fileUploadData.fileName = Fname;

                }
                else
                {
                    fileUploadData.status = 0;
                    fileUploadData.statusMessage = "The uploaded file is not supported, please contact technical support for more information.";
                    fileUploadData.fileName = "";
                }
                return Ok(fileUploadData);
            }
            catch (Exception ex)
            {
                //fileUploadData.status = 0;
                //fileUploadData.fileName = "";
                //fileUploadData.statusMessage = ex.Message;
                //fileUploadData.FileSize = 0;
                return InternalServerError();
            }

            

        }

        //public IHttpActionResult UploadFile()
        //{
        //    return Ok("success");
        //}

            private MemoryStream ResizeImage(Stream fs, string fileType)
        {
            // Create a bitmap with the uploaded file content 
            Bitmap originalBMP = new Bitmap(fs);

            // get the original dimensions
            int origWidth = originalBMP.Width; //12000
            int origHeight = originalBMP.Height; //9000

            //calculate the current aspect ratio
            float aspectRatio = origWidth / origHeight;

            //if the aspect ration is less than 0, default to 1 
            if (aspectRatio <= 0)

                aspectRatio = 1;

            //new width of the thumbnail image
            int newWidth = 1280;

            //calculate the height based on the aspect ratio 
            float newHeight = newWidth / aspectRatio;
            int inewHeight = Convert.ToInt32(Math.Round(newHeight, MidpointRounding.AwayFromZero));
            // Create a new bitmap to store the new image 
            Bitmap newBMP = new Bitmap(originalBMP, newWidth, inewHeight);

            // Create a graphic based on the new bitmap 
            Graphics graphics = Graphics.FromImage(newBMP);

            // Set the properties for the new graphic file 
            graphics.SmoothingMode = SmoothingMode.AntiAlias; graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // Draw the new graphic based on the resized bitmap 
            graphics.DrawImage(originalBMP, 0, 0, newWidth, newHeight);

            //save the bitmap into a memory stream 
            System.IO.MemoryStream stream = new System.IO.MemoryStream();
            newBMP.Save(stream, GetImageFormat(fileType));

            // dispose drawing objects 
            originalBMP.Dispose();
            newBMP.Dispose();
            graphics.Dispose();

            return stream;
        }

        private System.Drawing.Imaging.ImageFormat GetImageFormat(string extension)
        {
            switch (extension.ToLower())
            {
                case "jpg":
                    return System.Drawing.Imaging.ImageFormat.Jpeg;
                case "bmp":
                    return System.Drawing.Imaging.ImageFormat.Bmp;
                case "png":
                    return System.Drawing.Imaging.ImageFormat.Png;
            }
            return System.Drawing.Imaging.ImageFormat.Jpeg;
        }


        //[HttpPost, ActionName("SendAutoMailer")]
        //public IHttpActionResult  SendAutoMailer(HttpRequestMessage requestMessage, [FromBody] AutoMailer request)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    else
        //    {
        //        try
        //        {
        //            int fileCount = 0;

        //            if (HttpContext.Current.Request.Files.Count > 0)
        //            {
        //                foreach (var f in HttpContext.Current.Request.Files)
        //                {
        //                    fileCount++;
        //                }

        //                var httpPostedFile = HttpContext.Current.Request.Files[0];
        //                if (httpPostedFile != null)
        //                {
        //                    ApiAlertResponse resp = new ApiAlertResponse();
        //                    HttpClient client = new HttpClient();
        //                    // client.BaseAddress = new Uri("http://104.211.76.95/Auth/api/Mail/"); //prod

        //                    client.BaseAddress = new Uri("http://52.172.157.47/Auth/api/Mail/");// UAT
        //                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        //                    IPOINTS.Models.EmailRequest smtp = new IPOINTS.Models.EmailRequest();

        //                    smtp.ToEmail = request.Email;
        //                    smtp.Body = request.Body;
        //                    smtp.Attachment = request.Attachment;
        //                    smtp.Subject = request.Subject;

        //                    var postTask = client.PostAsJsonAsync("SendEmail", smtp);
        //                    postTask.Wait();
        //                    var result = postTask.Result;
        //                    if (result.IsSuccessStatusCode)
        //                    {
        //                        var readTask = result.Content.ReadAsAsync<ApiAlertResponse>();
        //                        readTask.Wait();
        //                        resp = readTask.Result;
        //                        IPOINTS.Models.LogItem i = new IPOINTS.Models.LogItem
        //                        {
        //                            Content = request.Body,
        //                            IsSent = Convert.ToBoolean(resp.Status),
        //                            Email = request.Email,
        //                            Token = request.TokenNumber,
        //                            ResponseMessage = resp.Message,
        //                            Type = request.Type
        //                        };

        //                        AlertLog(i);

        //                        return Ok<bool>(true);
        //                    }
        //                }


                       
        //                else
        //                {
        //                    return Ok<bool>(false);
        //                }
        //            }
                       
                    
        //            else
        //            {
        //                return Ok("Error found." + fileCount.ToString());
        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            return InternalServerError(ex);
        //        }
        //    }
        //}

        public static void AlertLog(IPOINTS.Models.LogItem i)
        {
            try
            {
                esopdbEntities db = new esopdbEntities();
                db.Database.ExecuteSqlCommand(
                                           "usp_logAlert @Token, @MobileNo, @Email, @Content, @IsSent, @Type, @ResponseMessage",
                                                       new SqlParameter("@Token", i.Token),
                                                       new SqlParameter("@MobileNo", i.MobileNo ?? (object)DBNull.Value),
                                                       new SqlParameter("@Email", i.Email),
                                                       new SqlParameter("@Content", i.Content),
                                                       new SqlParameter("@IsSent", i.IsSent),
                                                       new SqlParameter("@Type", i.Type),
                                                       new SqlParameter("@ResponseMessage", i.ResponseMessage)
                                                       );
            }
            catch (Exception)
            {
                
            }

        }


    }
}
