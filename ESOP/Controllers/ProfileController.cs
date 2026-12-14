using ESOP.Helper;
using ESOP.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;
using static MMFSEConnectWebApi.Models.Helper;

namespace ESOP.Controllers
{
   [BasicAuthantication]
   [BasicAction]
   [AllRolesAuthorization(new int[] {1,2,3,4,5,6,7,8,9,10,11 })]
    public class ProfileController : ApiController
    {
        esopdbEntities db = new esopdbEntities();
        string ImageFilePath = System.Web.Configuration.WebConfigurationManager.AppSettings.Get("ImageFilePath");
        string GetImagePath = System.Web.Configuration.WebConfigurationManager.AppSettings.Get("GetImagePath");


        [ActionName("SetPin")]
        [HttpPost]
        public IHttpActionResult SetPin([FromBody]SetPin profileModel)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {


                    ResponseContent resp = new ResponseContent();
                    profileModel.UserName = passwordEncryptDecrypt.DecryptStringAES(profileModel.UserName);
                    profileModel.PIN = passwordEncryptDecrypt.DecryptStringAES(profileModel.PIN);
                    SetPinResp Result = db.Database.SqlQuery<SetPinResp>("SetPin @UserName,@PIN",
                   new SqlParameter("UserName", profileModel.UserName),
                   new SqlParameter("PIN", profileModel.PIN)
                   ).FirstOrDefault();

                    if (Result != null)
                    {

                        resp.ResponseData = Result;
                        resp.Status = true;
                        return Ok(resp);
                    }
                    else
                    {
                        resp.Status = false;
                        resp.Error = "Check Device Number Or User is not Logged In ";
                        return Ok(resp);
                    }

                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }

        }



        [ActionName("UpdatePin")]
        [HttpPost]
        public IHttpActionResult UpdatePin([FromBody]ProfileModel profileModel)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                ResponseContentNew resp = new ResponseContentNew();
                profileModel.UserName = passwordEncryptDecrypt.DecryptStringAES(profileModel.UserName);
                profileModel.NewPIN = passwordEncryptDecrypt.DecryptStringAES(profileModel.NewPIN);
                profileModel.OldPIN = passwordEncryptDecrypt.DecryptStringAES(profileModel.OldPIN);

                try
                {
                    //db.Database.ExecuteSqlCommand(
                    //                   "usp_UpdateUserPin @Token, @NewPin",
                    //                   new SqlParameter("Token", profileModel.UserName),
                    //                               new SqlParameter("NewPin", profileModel.NewPIN)
                    //                               );
                    bool result= db.Database.SqlQuery<bool>(
                                       "usp_UpdateUserPinNew @Token, @NewPin, @OldPin",
                                       new SqlParameter("Token", profileModel.UserName),
                                                   new SqlParameter("NewPin", profileModel.NewPIN),
                                                   new SqlParameter("OldPin", profileModel.OldPIN)
                                                   ).FirstOrDefault();
                    if(result)
                    {
                        resp.Message = "Success";
                        resp.Status = true;
                    }
                    else
                    {
                        resp.Message = "Old Pin is invalid.";
                        resp.Status = false;
                    }
                    return Ok(resp);
                }
                catch (Exception ex)
                {
                    //resp.ResponseData = null;
                    resp.Message = "Error occured, please try again later.";
                    resp.Status = false;
                    return Ok(resp);
                }


            }

        }


        [ActionName("UpdatePicture")]
        [HttpPut]
        public IHttpActionResult UpdateProfile([FromBody]updateProfilePicture profilePicture)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                var empid = db.EmployeeMasters.Where(z => z.LoginID == profilePicture.UserName).SingleOrDefault();
                var ID = empid.Id;
                var role = db.RoleMappings.Where(z => z.EmpID == ID && z.IsActive==true).FirstOrDefault();
                if (role.RoleID == 1)
                {
                    ResponseContent resp = new ResponseContent();
                    EmployeeMaster us = db.EmployeeMasters.FirstOrDefault(i => i.Id == profilePicture.Id);
                    us.ProfilePicture = profilePicture.profilepicture;
                    db.SaveChanges();
                    if (us.ProfilePicture != "")
                    {
                        string file = ImageFilePath + us.ProfilePicture;
                        if (File.Exists(file))
                        {
                            System.IO.Directory.Move(file, ImageFilePath + "ProfilePicture\\" + us.ProfilePicture);
                        }
                    }
                    if (us == null)
                    {
                        resp.Status = false;
                        resp.Error = "Check Id For Profile Picture Update ";
                    }
                    else
                    {
                        resp.Status = true;
                        resp.ResponseData = "Uploaded";
                    }
                    return Ok(resp);
                }
                else if (profilePicture.Id == ID)
                {
                    ResponseContent resp = new ResponseContent();
                    EmployeeMaster us = db.EmployeeMasters.FirstOrDefault(i => i.Id == profilePicture.Id);
                    us.ProfilePicture = profilePicture.profilepicture;
                    db.SaveChanges();
                    if (us.ProfilePicture != "")
                    {
                        string file = ImageFilePath + us.ProfilePicture;
                        if (File.Exists(file))
                        {
                            System.IO.Directory.Move(file, ImageFilePath + "ProfilePicture\\" + us.ProfilePicture);
                        }
                    }
                    if (us == null)
                    {
                        resp.Status = false;
                        resp.Error = "Check Id For Profile Picture Update ";
                    }
                    else
                    {
                        resp.Status = true;
                        resp.ResponseData = "Uploaded";
                    }
                    return Ok(resp);
                }
                else
                {
                    return Unauthorized();
                }
            }

        }

        [ActionName("GetProfile")]
        [HttpPost]
        public IHttpActionResult GetProfile(HttpRequestMessage requestMessage, [FromBody]GetProfile getProfile)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                IEnumerable<string> test;
                if (requestMessage.Headers.TryGetValues("UserName", out test))
                {


                    var r = requestMessage.Headers.GetValues("UserName");
                    if (r.ElementAt(0) != getProfile.UserName)
                    {
                        return BadRequest();
                    }

                    else
                    {
                        var empid = db.EmployeeMasters.Where(z => z.LoginID == getProfile.UserName).FirstOrDefault();
                        var ID = empid.Id;
                        var role = db.RoleMappings.Where(z => z.EmpID == ID && z.RoleID == 1).ToList();//Rolewise
                        if (role.Count > 0)
                        {
                            var emp = (from em in db.EmployeeMasters
                                       where (em.Id == getProfile.Id
                                      )
                                       select new { em.Id, em.EmailID, em.Designation, em.FirstName, em.MiddleName, em.LastName, em.LoginID, em.ProfilePicture, em.EmpID, em.IsM_MEmployee,em.FatherName,em.MaritalStatus,em.Designated,em.OnProject,em.ResidentialStatus,em.IsActive,em.DOB,em.PhoneNo,
                                       em.PermanentAddress,em.CommunicationAddress,em.PermanentPincode,em.CommunicationPincode,em.CommunicationFlag,em.SpouseForeignZipCode
                                       ,em.InsiderEmp,em.SpouseName,em.SpousePAN,em.SpouseMobileNo,em.SpouseEmail,em.Nationality,em.SpouseCountry,em.CountryDeputedTo,
                                       em.SpouseForeignAddress,em.MOSeperation
                                       }).FirstOrDefault();

                            ProfileData pf = new ProfileData();
                            pf.Id = emp.Id;
                            pf.EmpId = emp.EmpID;
                            pf.EmpName = emp.FirstName + " " + emp.MiddleName + " " + emp.LastName;
                            pf.Designation = emp.Designation;
                            pf.EmailID = emp.EmailID;
                            pf.FirstName = emp.FirstName;
                            pf.MiddleName = emp.MiddleName;
                            pf.LastName = emp.LastName;
                            pf.FatherName = emp.FatherName;
                            pf.MaritalStatus = emp.MaritalStatus;
                            pf.Designated = emp.Designated;
                            pf.OnProject = emp.OnProject;
                            pf.ResidentialStatus = emp.ResidentialStatus;
                            pf.isActive = emp.IsActive;
                            pf.DOB = emp.DOB;
                            pf.PhoneNo = emp.PhoneNo;
                            pf.PermanentAddress = emp.PermanentAddress;
                            pf.CommunicationAddress = emp.CommunicationAddress;
                            pf.PermanentPincode = emp.PermanentPincode;
                            pf.CommunicationPincode = emp.CommunicationPincode;
                            pf.CommunicationFlag = emp.CommunicationFlag;
                            pf.SpouseForeignZipcode = emp.SpouseForeignZipCode;
                            pf.InsiderEmp = emp.InsiderEmp;
                            pf.SpouseName = emp.SpouseName;
                            pf.SpousePAN = emp.SpousePAN;
                            pf.SpouseMobileNo = emp.SpouseMobileNo;
                            pf.SpouseEmail = emp.SpouseEmail;
                            pf.Nationality = emp.Nationality;
                            pf.SpouseCountry = emp.SpouseCountry;
                            pf.CountryDeputedTo = emp.CountryDeputedTo;
                            pf.SpouseForeignAddress = emp.SpouseForeignAddress;
                            pf.ModeOfSeparation = emp.MOSeperation;
                            bool empmm = false;
                            if (emp.IsM_MEmployee == true)
                            {
                                empmm = true;
                            }
                            pf.IsMMEmployee = empmm;
                            if (emp.ProfilePicture != null)
                            {
                                string asa = System.Web.Configuration.WebConfigurationManager.AppSettings.Get("GetImagePath") + emp.ProfilePicture;
                                pf.ProfilePicture = asa;
                            }
                            else
                            {
                                pf.ProfilePicture = emp.ProfilePicture;
                            }
                            pf.UserName = emp.LoginID;
                            if (getProfile.IsMobile == false && getProfile.IsWeb == true)
                            {
                                UserDeviceList us = db.UserDeviceLists.FirstOrDefault(i => i.DeviceNumber == getProfile.DeviceNumber && i.IsMobile == false && i.PIN != "" && i.IsLoggedIn == true && i.IsActive == true);
                                if (us != null)
                                {
                                    pf.PINflag = true;
                                }
                                else
                                {
                                    pf.PINflag = false;
                                }


                            }
                            else
                            {
                                UserDeviceList us = db.UserDeviceLists.FirstOrDefault(i => i.DeviceNumber == getProfile.DeviceNumber && i.IsMobile == true && i.PIN != "" && i.IsLoggedIn == true && i.IsActive == true);
                                if (us != null)
                                {
                                    pf.PINflag = true;
                                }
                                else
                                {
                                    pf.PINflag = false;
                                }


                            }
                            return Ok(pf);
                        }
                        else if (getProfile.Id == ID)
                        {

                            var emp = (from em in db.EmployeeMasters
                                       where (em.Id == getProfile.Id && em.IsActive == true)
                                       select new { em.Id, em.EmailID, em.Designation, em.EmpName, em.LoginID, em.ProfilePicture, em.EmpID, em.IsM_MEmployee,
                                           em.FirstName,
                                           em.MiddleName,
                                           em.LastName,
                                           em.FatherName,
                                           em.MaritalStatus,
                                           em.Designated,
                                           em.OnProject,
                                           em.ResidentialStatus,
                                           em.IsActive,
                                           em.DOB,
                                           em.PhoneNo,
                                           em.PermanentAddress,
                                           em.CommunicationAddress,
                                           em.PermanentPincode,
                                           em.CommunicationPincode,
                                           em.CommunicationFlag,
                                           em.SpouseForeignZipCode                                       ,
                                           em.InsiderEmp,
                                           em.SpouseName,
                                           em.SpousePAN,
                                           em.SpouseMobileNo,
                                           em.SpouseEmail,
                                           em.Nationality,
                                           em.SpouseCountry,
                                           em.CountryDeputedTo,
                                           em.SpouseForeignAddress,
                                           em.MOSeperation
                                       }).FirstOrDefault();

                            ProfileData pf = new ProfileData();
                            pf.Id = emp.Id;
                            pf.EmpId = emp.EmpID;
                            pf.EmpName = emp.EmpName;
                            pf.Designation = emp.Designation;
                            pf.EmailID = emp.EmailID;
                            pf.FirstName = emp.FirstName;
                            pf.MiddleName = emp.MiddleName;
                            pf.LastName = emp.LastName;
                            pf.FatherName = emp.FatherName;
                            pf.MaritalStatus = emp.MaritalStatus;
                            pf.Designated = emp.Designated;
                            pf.OnProject = emp.OnProject;
                            pf.ResidentialStatus = emp.ResidentialStatus;
                            pf.isActive = emp.IsActive;
                            pf.DOB = emp.DOB;
                            pf.PhoneNo = emp.PhoneNo;
                            pf.PermanentAddress = emp.PermanentAddress;
                            pf.CommunicationAddress = emp.CommunicationAddress;
                            pf.PermanentPincode = emp.PermanentPincode;
                            pf.CommunicationPincode = emp.CommunicationPincode;
                            pf.CommunicationFlag = emp.CommunicationFlag;
                            pf.SpouseForeignZipcode = emp.SpouseForeignZipCode;
                            pf.InsiderEmp = emp.InsiderEmp;
                            pf.SpouseName = emp.SpouseName;
                            pf.SpousePAN = emp.SpousePAN;
                            pf.SpouseMobileNo = emp.SpouseMobileNo;
                            pf.SpouseEmail = emp.SpouseEmail;
                            pf.Nationality = emp.Nationality;
                            pf.SpouseCountry = emp.SpouseCountry;
                            pf.CountryDeputedTo = emp.CountryDeputedTo;
                            pf.SpouseForeignAddress = emp.SpouseForeignAddress;
                            pf.ModeOfSeparation = emp.MOSeperation;
                            bool empmm = false;
                            if (emp.IsM_MEmployee == true)
                            {
                                empmm = true;
                            }
                            pf.IsMMEmployee = empmm;
                            if (emp.ProfilePicture != null)
                            {
                                string asa = System.Web.Configuration.WebConfigurationManager.AppSettings.Get("GetImagePath") + emp.ProfilePicture;
                                pf.ProfilePicture = asa;
                            }
                            else
                            {
                                pf.ProfilePicture = emp.ProfilePicture;
                            }
                            pf.UserName = emp.LoginID;
                            if (getProfile.IsMobile == false && getProfile.IsWeb == true)
                            {
                                UserDeviceList us = db.UserDeviceLists.FirstOrDefault(i => i.DeviceNumber == getProfile.DeviceNumber && i.IsMobile == false && i.PIN != "" && i.IsLoggedIn == true && i.IsActive == true);
                                if (us != null)
                                {
                                    pf.PINflag = true;
                                }
                                else
                                {
                                    pf.PINflag = false;
                                }
                            }
                            else
                            {
                                UserDeviceList us = db.UserDeviceLists.FirstOrDefault(i => i.DeviceNumber == getProfile.DeviceNumber && i.IsMobile == true && i.PIN != "" && i.IsLoggedIn == true && i.IsActive == true);
                                if (us != null)
                                {
                                    pf.PINflag = true;
                                }
                                else
                                {
                                    pf.PINflag = false;
                                }
                            }
                            return Ok(pf);
                        }
                        else
                        {
                            return Unauthorized();
                        }
                    }
                }

                else
                {
                    return BadRequest();
                }
            }
        }



        [ActionName("VerifyPin")]
        [HttpPost]
        public IHttpActionResult VerifyPin([FromBody] VerifyPin req)
        {
            UserDetails userDetails = new UserDetails();          
            try
            {               
                  try
                    {

                    if (req.UserName != null)
                                {
                                    req.UserName = passwordEncryptDecrypt.DecryptStringAES(req.UserName);
                                }
                                else
                                {
                                    req.UserName = "";
                                }

                                //[VAPT]
                                req.OldPIN = passwordEncryptDecrypt.DecryptStringAES(req.OldPIN);
                                string pin = req.OldPIN;
                                int pinLength = pin.Length;
                                if (pinLength == 6)
                                {

                                }                                                 



                  else
                   {
                 userDetails.Message = "Invalid Details";
                   }

                    //[VAPT]
                }
                catch (Exception ex)
                    {
                        userDetails.Message = "Authentication failed";
                        
                    }

                var _Pin = new SqlParameter { ParameterName = "Pin", Value = req.OldPIN };              
                var _UserName = new SqlParameter { ParameterName = "UserName", Value = req.UserName };
                SqlParameter returnCode = new SqlParameter("@Result", SqlDbType.VarChar, 200);
                returnCode.Direction = ParameterDirection.Output;
                var inv = db.EmployeeMasters.Where(x => x.EmpID == req.UserName).SingleOrDefault();
                db.Database.ExecuteSqlCommand("VerifyPin @Pin,@UserName,@Result out", _Pin, _UserName, returnCode);
                string Status = Convert.ToString(returnCode.Value);
                string[] st = Status.Split(',');

                if (st[0] == "Valid Pin")
                {

                    userDetails.isSuccessful = true;
                }
                else 
                {
                   
                    userDetails.isSuccessful = false;

                }

            }
            catch (Exception ex)
            {
                userDetails.isSuccessful = false; 
                userDetails.Message = userDetails.Message;
            }          
            var _response = Request.CreateResponse(HttpStatusCode.OK, userDetails);
            return Ok(userDetails);
        }

    }
}