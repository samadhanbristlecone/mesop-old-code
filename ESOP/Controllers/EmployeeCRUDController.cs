using ESOP.Helper;
using ESOP.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] { 1 ,3})]
    public class EmployeeCRUDController : ApiController
    {
        esopdbEntities db = new esopdbEntities();
        [ActionName("InsertEmployee")]
        [HttpPost]
        public IHttpActionResult InsertEmployee([FromBody]InsertEmployee empData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                var empdata = db.Database.SqlQuery<InsertEmployee>(
                    "sp_InsertEmployee @EmpID,@FirstName,@MiddleName,@LastName,@EmpName,@FatherName," +
                    "@MaritalStatus,@Designation,@EmailID,@OfficialEmailID,@DOJ,@Grade,@Country, @Location,@Status,@MOSeperation, " +
                    "@DOSeperation, @ResidentialStatus, @PersonnelSubarea, @ReasonOfTerminate,@SBU,@Entity, " +
                    "@AccountNo,@Department,@PANno,@DepositoryID, @ClientID, @CommunicationAddress, " +
                    "@PermanentAddress, @PhoneNo, @InsiderEmp, @DematAccountType,@CostCenter, @Designated,@OnProject" +
                    " @BackoutterminationNo,@ConfirmationStatus, @ConfirmationDate,@SpouseName, @SpousePAN," +
                    " @SpouseMobileNo, @AltMobile, @SpouseEmail, @Nationality, @SpouseForeignAddress," +
                    "@CountryDeputedTo,@SpouseCountry, @LWD",
                    new SqlParameter("EmpID", empData.EmpID),
                    new SqlParameter("FirstName", empData.FirstName),
                    new SqlParameter("MiddleName", empData.MiddleName),
                    new SqlParameter("LastName", empData.LastName),
                    new SqlParameter("EmpName", empData.EmpName),
                    new SqlParameter("FatherName", empData.FatherName),
                    new SqlParameter("MaritalStatus", empData.MaritalStatus),
                    new SqlParameter("Designation", empData.Designation),
                    new SqlParameter("EmailID", empData.EmailID),
                    new SqlParameter("OfficialEmailID", empData.OfficialEmailID),
                    new SqlParameter("DOJ", empData.DOJ),
                    new SqlParameter("Grade", empData.Grade),
                    new SqlParameter("Country", empData.Country),
                    new SqlParameter("Location", empData.Location),
                    new SqlParameter("Status", empData.Status),
                    new SqlParameter("MOSeperation", empData.MOSeperation),
                    new SqlParameter("DOSeperation", empData.DOSeperation),
                    new SqlParameter("ResidentialStatus", empData.ResidentialStatus),
                    new SqlParameter("PersonnelSubarea", empData.PersonnelSubarea),
                    new SqlParameter("ReasonOfTerminate", empData.ReasonOfTerminate),
                    new SqlParameter("SBU", empData.SBU),
                    new SqlParameter("Entity", empData.Entity),
                    new SqlParameter("AccountNo", empData.AccountNo),
                    new SqlParameter("Department", empData.Department),
                    new SqlParameter("PANno", empData.PANno),
                    new SqlParameter("DepositoryID", empData.DepositoryID),
                    new SqlParameter("ClientID", empData.ClientID),
                    new SqlParameter("CommunicationAddress", empData.CommunicationAddress),
                    new SqlParameter("PermanentAddress", empData.PermanentAddress),
                    new SqlParameter("PhoneNo", empData.PhoneNo),
                    new SqlParameter("InsiderEmp", empData.InsiderEmp),
                    new SqlParameter("DematAccountType", empData.DematAccountType),
                    new SqlParameter("CostCenter", empData.CostCenter),
                    new SqlParameter("Designated", empData.Designated),
                    new SqlParameter("OnProject", empData.OnProject),
                    new SqlParameter("BackoutterminationNo", empData.BackoutterminationNo),
                    new SqlParameter("ConfirmationStatus", empData.ConfirmationStatus),
                    new SqlParameter("ConfirmationDate", empData.ConfirmationDate),
                    new SqlParameter("SpouseName", empData.SpouseName),
                    new SqlParameter("SpousePAN", empData.SpousePAN),
                    new SqlParameter("SpouseMobileNo", empData.SpouseMobileNo),
                    new SqlParameter("AltMobile", empData.AltMobile),
                    new SqlParameter("SpouseEmail", empData.SpouseEmail),
                    new SqlParameter("Nationality", empData.Nationality),
                    new SqlParameter("SpouseForeignAddress", empData.SpouseForeignAddress),
                    new SqlParameter("CountryDeputedTo", empData.CountryDeputedTo),
                    new SqlParameter("SpouseCountry", empData.SpouseCountry),
                    new SqlParameter("LWD", empData.LWD)
                    ).SingleOrDefault();
                return Ok("Employee has been successfully created with EmployeeCode" + empData.EmpID + "!!");
            }

        }

        [ActionName("UpdateEmployeeDetails")]
        [HttpPost]
        public IHttpActionResult UpdateEmployeeDetails([FromBody]InsertEmployee getPayroll)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                EmployeeMaster empMaster = new EmployeeMaster();
                empMaster = db.EmployeeMasters.Where(z => z.EmpID == getPayroll.EmpID).SingleOrDefault();
                if (empMaster != null)
                {
                    empMaster.Grade = getPayroll.Grade;
                    empMaster.Designation = getPayroll.Designation;
                    empMaster.Designated = Convert.ToBoolean(getPayroll.Designated);
                    empMaster.OnProject = Convert.ToBoolean(getPayroll.OnProject);
                    empMaster.Department = getPayroll.Department;
                    empMaster.Location = getPayroll.Location;
                    empMaster.SBU = getPayroll.SBU;
                    empMaster.DOJ = getPayroll.DOJ;
                    empMaster.LWD = getPayroll.LWD;
                    empMaster.MOSeperation = getPayroll.MOSeperation;
                    empMaster.DOSeperation = getPayroll.DOSeperation;
                    empMaster.Status = getPayroll.Status;
                    empMaster.ReasonOfTerminate = getPayroll.ReasonOfTerminate;
                    empMaster.PersonnelSubarea = getPayroll.PersonnelSubarea;
                    empMaster.FirstName = getPayroll.FirstName;
                    empMaster.MiddleName = getPayroll.MiddleName;
                    empMaster.LastName = getPayroll.LastName;
                    empMaster.FatherName = getPayroll.FatherName;
                    empMaster.MaritalStatus = getPayroll.MaritalStatus;
                    empMaster.ResidentialStatus = getPayroll.ResidentialStatus;
                    empMaster.PhoneNo = getPayroll.PhoneNo;
                    empMaster.PermanentAddress = getPayroll.PermanentAddress;
                    empMaster.CommunicationAddress = getPayroll.CommunicationAddress;
                    empMaster.EmailID = getPayroll.EmailID;
                    empMaster.OfficialEmailID = getPayroll.EmailID;
                    empMaster.InsiderEmp = getPayroll.InsiderEmp;
                    empMaster.SpouseName = getPayroll.SpouseName;
                    empMaster.SpousePAN = getPayroll.SpousePAN;
                    empMaster.SpouseMobileNo = getPayroll.SpouseMobileNo;
                    empMaster.AltMobile = getPayroll.AltMobile;
                    empMaster.SpouseEmail = getPayroll.SpouseEmail;
                    empMaster.Nationality = getPayroll.Nationality;
                    empMaster.SpouseCountry = getPayroll.SpouseCountry;
                    empMaster.SpouseForeignAddress = getPayroll.SpouseForeignAddress;
                    empMaster.PANno = getPayroll.PANno;
                    empMaster.DepositoryID = getPayroll.DepositoryID;
                    empMaster.DematAccountType = getPayroll.DematAccountType;
                    empMaster.BackoutterminationNo = getPayroll.BackoutterminationNo;
                    empMaster.ClientID = getPayroll.ClientID;
                    empMaster.AccountNo = getPayroll.AccountNo;
                    empMaster.Entity = getPayroll.Entity;
                    empMaster.ConfirmationStatus = getPayroll.ConfirmationStatus;
                    empMaster.ConfirmationDate = getPayroll.ConfirmationDate;
                    empMaster.CostCenter = getPayroll.CostCenter;
                    empMaster.CreatedDate = DateTime.Now;
                    empMaster.CreatedBy = 1;
                    empMaster.ModifiedBy = 1;
                    empMaster.ModifiedDate = DateTime.Now;
                    //Role mapping
                    int Id = empMaster.Id;
                    var role = db.RoleMappings.Where(z => z.EmpID == Id).SingleOrDefault();
                    if (role.RoleID == 2)
                    {
                        empMaster.Approval = "P";
                    }
                    else
                    {
                        empMaster.Approval = "A";
                    }
                    db.SaveChanges();

                    return Ok("Employee details successfully updated!!!");
                }
                else
                {
                    return Ok("Error in updating employee details!!");
                }
            }

        }


        [ActionName("GetEmployees")]
        [HttpPost]
        public IHttpActionResult GetEmployees(HttpRequestMessage requestMessage, [FromBody]GetEmp emp)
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
                    if (!db.Database.SqlQuery<bool>(
                                "usp_checkUserHR @Username",
                                new SqlParameter("@Username", r.ElementAt(0))
                                ).FirstOrDefault())
                    {
                        return BadRequest();
                    }
                    else
                    {
                        List<MOSNew> mosn = new List<MOSNew>();
                        mosn= db.Database.SqlQuery<MOSNew>("usp_getAllMOS").ToList();
                        emp.EmpID = emp.EmpID ?? "";
                        List<EmployeeMaster> empdata = new List<EmployeeMaster>();

                        if (emp.IsM_MEmployee == null && emp.Status == 0)
                        {
                            if (emp.EmpID != null)
                            {
                                empdata = db.EmployeeMasters.Where(e => (emp.EmpID == "" || e.EmpID.Contains(emp.EmpID))).ToList();
                            }
                            else
                            {
                                empdata = db.EmployeeMasters.Where(e => (emp.EmpID == "" || e.EmpID.Contains(emp.EmpID))).ToList();
                            }
                        }
                        else
                        {
                            if (emp.EmpID != null)
                            {
                                empdata = db.EmployeeMasters.Where(e => (emp.EmpID == "" || e.EmpID.Contains(emp.EmpID)) && (e.IsM_MEmployee == emp.IsM_MEmployee) && (emp.Status == 0 || e.Status == emp.Status)).ToList();
                            }
                            else
                            {
                                empdata = db.EmployeeMasters.Where(e => (emp.EmpID == "" || e.EmpID.Contains(emp.EmpID)) && (e.IsM_MEmployee == emp.IsM_MEmployee) || (emp.Status == 0 || e.Status == emp.Status)).ToList();
                            }

                        }
                        if (empdata != null)
                        {
                            int iPageSize = 10;

                            var PagedData = empdata.OrderByDescending(c => c.Id).Skip((int.Parse(emp.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();
                            List<EmployeeMNew> lstEmp = PagedData.AsEnumerable().Select(
                            o => new EmployeeMNew
                            {
                                Id = o.Id,
                                EmpID = o.EmpID,
                                FirstName = o.FirstName,
                                MiddleName = o.MiddleName,
                                LastName = o.LastName,
                                EmpName = o.EmpName,
                                FatherName = o.FatherName,
                                MaritalStatus = o.MaritalStatus,
                                Designation = o.Designation,
                                EmailID = o.EmailID,
                                OfficialEmailID = o.OfficialEmailID,
                                DOJ = o.DOJ,
                                Grade = o.Grade,
                                Country = o.Country,
                                Location = o.Location,
                                Status = o.Status,
                                MOSeperation = o.MOSeperation,
                                DOSeperation = o.DOSeperation,
                                ResidentialStatus = o.ResidentialStatus,
                                PersonnelSubarea = o.PersonnelSubarea,
                                ReasonOfTerminate = o.ReasonOfTerminate,
                                SBU = o.SBU,
                                Entity = o.Entity,
                                AccountNo = o.AccountNo,
                                Department = o.Department,
                                PANno = o.PANno,
                                DepositoryParticipantName = o.DepositoryParticipantName,
                                DepositoryID = o.DepositoryID,
                                DPIDNo = o.DPIDNo,
                                ClientID = o.ClientID,
                                CommunicationAddress = o.CommunicationAddress,
                                PermanentAddress = o.PermanentAddress,
                                PhoneNo = o.PhoneNo,
                                InsiderEmp = o.InsiderEmp,
                                DematAccountType = o.DematAccountType,
                                CostCenter = o.CostCenter,
                                Designated = o.Designated,
                                OnProject = o.OnProject,
                                BackoutterminationNo = o.BackoutterminationNo,
                                ConfirmationStatus = o.ConfirmationStatus,
                                ConfirmationDate = o.ConfirmationDate,
                                SpouseName = o.SpouseName,
                                SpousePAN = o.SpousePAN,
                                SpouseMobileNo = o.SpouseMobileNo,
                                AltMobile = o.AltMobile,
                                SpouseEmail = o.SpouseEmail,
                                Nationality = o.Nationality,
                                SpouseForeignAddress = o.SpouseForeignAddress,
                                CountryDeputedTo = o.CountryDeputedTo,
                                SpouseCountry = o.SpouseCountry,
                                LWD = o.LWD,
                                IsActive = o.IsActive,
                                Approval = o.Approval,
                                IsM_MEmployee = o.IsM_MEmployee
                            }
                            ).ToList();
                            foreach(EmployeeMNew em in lstEmp)
                            {
                               
                                if (em.MOSeperation!=null)
                                {
                                    if (em.MOSeperation != 0)
                                    {
                                        em.ModeOfSepration = mosn.Where(m => m.Id == em.MOSeperation).Select(i => i.Desc).First();
                                    }
                                }
                            }
                            GetEmpResponse res = new GetEmpResponse
                            {
                                lstEmp = lstEmp,
                                count = empdata.Count
                            };
                            return Ok(res);
                        }
                        else
                        {
                            return Ok("Employee not found!!!");
                        }
                    }
                }

                else
                {
                    return BadRequest();
                }
            }

        }

        [ActionName("GetEmployeeById")]
        [HttpPost]
        public IHttpActionResult GetEmployee([FromBody]GetEmp emp)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                if (emp.EmpID != null)
                {
                    EmployeeMaster empdata = new EmployeeMaster();
                    empdata = db.EmployeeMasters.Where(e => e.EmpID == emp.EmpID).SingleOrDefault();
                    if (empdata != null)
                    {
                        //Emp
                        return Ok(empdata);
                    }
                    else
                    {
                        return Ok("Employee not found!!!");
                    }
                }
                else
                {
                    return BadRequest(ModelState);
                }
            }

        }

        [ActionName("ApprovalById")]
        [HttpPost]
        public IHttpActionResult ApprovalById([FromBody]List<GetEmps> emp)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                if (emp != null)
                {
                    EmployeeMaster empdata = new EmployeeMaster();
                    foreach (GetEmps e in emp)
                    {
                        int eid = e.ID;
                        empdata = db.EmployeeMasters.Where(u => u.Id == eid).FirstOrDefault();

                        if (empdata != null)
                        {
                            empdata.Approval = e.Approval;
                            db.SaveChanges();
                        }

                    }
                    return Ok("ApprovalById is done");
                }
                else
                {
                    return BadRequest(ModelState);
                }
            }

        }

        [ActionName("DeleteEmployeeById")]
        [HttpPost]
        public IHttpActionResult DeleteEmployeeById([FromBody]GetEmp1 emp)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                if (emp.EmpID != null)
                {
                    EmployeeMaster empdata = new EmployeeMaster();
                    empdata = db.EmployeeMasters.Where(e => e.EmpID == emp.EmpID).SingleOrDefault();
                    if (empdata != null)
                        empdata.IsActive = emp.isActive;
                    db.SaveChanges();

                    string status = emp.isActive == true ? "activated" : "deactivated";
                    return Ok("Employee has been successfully " + status);


                }
                else
                {
                    return Ok("Employee code is not valid!!");
                }
            }

        }

        [ActionName("AddExceptionCase")]
        [HttpPost]
        public IHttpActionResult AddExceptionCase([FromBody]ExceptionCaseRequest req)
        {
            EmployeeMaster emp = db.EmployeeMasters.Where(o => o.EmpID == req.EmpID).FirstOrDefault();

            if (emp != null)
            {
                emp.DOSeperation = req.DateOfSeparation;
                emp.ReasonOfTerminate = req.exceptionCase;

                db.SaveChanges();
            }
            return Ok();
        }


    }
}