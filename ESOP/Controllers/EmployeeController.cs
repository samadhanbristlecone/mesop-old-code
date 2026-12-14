using ESOP.Helper;
using ESOP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using static ESOP.Helper.Alerts;
using static ESOP.Models.EmployeeBindingModel;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using static ESOP.Models.TrustBindingModel;
using System.Net.Http.Headers;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    public class EmployeeController : ApiController
    {
        string DematUploads = System.Web.Configuration.WebConfigurationManager.AppSettings.Get("DematUploads");
        esopdbEntities db = new esopdbEntities();
        EmployeeBindingModel empBind = new EmployeeBindingModel();

        [AllRolesAuthorization(new int[] { 3 })]
        [ActionName("EmployeeInfoUpdate")]
        [HttpPost]
        public IHttpActionResult EmployeeInfoUpdate(HttpRequestMessage requestMessage, [FromBody] EmployeeUpdateRequest gettrans)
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
                    //if (r.ElementAt(0) != gettrans.TokenNo)
                    //{
                    //    return BadRequest();
                    //}

                    //else
                    //{
                    db.Database.ExecuteSqlCommand(
                                       "usp_UpdateEmployeeInfo @AltMobile, @EmailID, @OfficialEmailID, @PhoneNo, @ResidentialStatus, @TokenID, @User, @ComAddress",
                                                   new SqlParameter("AltMobile", (object)gettrans.AltMobile ?? DBNull.Value),
                                                   new SqlParameter("EmailID", gettrans.EmailID),
                                                   new SqlParameter("OfficialEmailID", gettrans.OfficialEmailID),
                                                   new SqlParameter("PhoneNo", gettrans.PhoneNo),
                                                   new SqlParameter("ResidentialStatus", (object)gettrans.ResidentialStatus ?? 1),
                                                   new SqlParameter("TokenID", gettrans.TokenID),
                                                   new SqlParameter("User", r.ElementAt(0)),
                                                   new SqlParameter("ComAddress", gettrans.CommunicationAddress)
                                                   );

                    return Ok("Success");
                    //}
                }

                else
                {
                    return BadRequest();
                }
            }

        }

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("InsertEmployeeTransferDetails")]
        [HttpPost]
        public IHttpActionResult InsertEmployeeTransferDetails([FromBody] InsertEmpTransfer gettrans)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                var em = db.EmployeeTransfers.Where(x => x.OldTokenNo == gettrans.OldTokenNo).SingleOrDefault();
                if (em == null)
                {
                    EmployeeTransfer et = new EmployeeTransfer();
                    et.OldTokenNo = gettrans.OldTokenNo;
                    et.NewTokenNo = gettrans.NewTokenNo;
                    et.NewCompany = gettrans.NewCompany;
                    et.CostCenter = gettrans.CostCenter;
                    et.Entity = gettrans.Entity;
                    et.IsActive = true;
                    et.CreatedDate = DateTime.Now;
                    db.EmployeeTransfers.Add(et);
                    db.SaveChanges();
                    return Ok("Employee transfer details added successfully!!");
                }
                else
                {
                    em.OldTokenNo = gettrans.OldTokenNo;
                    em.NewTokenNo = gettrans.NewTokenNo;
                    em.NewCompany = gettrans.NewCompany;
                    em.CostCenter = gettrans.CostCenter;
                    em.Entity = gettrans.Entity;
                    em.IsActive = true;
                    em.ModifiedDate = DateTime.Now;
                    db.SaveChanges();
                    return Ok("Employee transfer details updated successfully!!");
                }
            }



        }

        [ActionName("GetDematExerciseByToken")]
        [HttpPost]
        public IHttpActionResult GetDematExerciseByToken([FromBody] GetEmpTokenNo gettrans)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            else
            {
                var p = (from dd in db.DematAccountDetails
                         join dm in db.DematAccountMappings on dd.ID equals dm.DematID
                         join eef in db.EmployeeExerciseForms on dm.TokenID equals eef.TokenNumber
                         where (dm.Status == true && (eef.Approval.Contains("A") || eef.Approval.Contains("U") || eef.Approval.Contains("L")) && dm.DematID == dd.ID &&
                 //where (dm.Status == true &&(eef.Approval.Contains("D")) && dm.DematID == dd.ID &&
                 dm.TokenID == gettrans.TokenNo && dm.IsActive == true)
                         select new { dd.ConfirmationDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.IsActive }).FirstOrDefault();
                DematAccount daa = new DematAccount();
                if (p != null)
                {
                    daa.DepositoryID = p.DepositoryID;
                    daa.DematAccountType = p.DematAccountType;
                    daa.DematID = p.DematID;
                    daa.DepositoryParticipantName = p.DepositoryParticipantsName;
                    daa.DPIDNo = p.DPIDNo;
                    daa.ClientID = p.ClientID;
                    daa.TokenID = p.TokenID;
                    daa.AccountNo = p.AccountNo;
                    daa.Status = Convert.ToBoolean(p.Status);
                    daa.IsActive = Convert.ToBoolean(p.IsActive);

                }

                return Ok(daa);
            }

        }

        [AllRolesAuthorization(new int[] {  3, 2, 8, 9, 10, 11 })]
        [ActionName("GeAlltDematAccountByToken")]
        [HttpPost]
        public IHttpActionResult GeAlltDematAccountByToken(HttpRequestMessage requestMessage, [FromBody] GetStatusTokenNo gettrans)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            else
            {
                IEnumerable<string> test;
                //if (requestMessage.Headers.TryGetValues("UserName", out test))
                //{
                //var r = requestMessage.Headers.GetValues("UserName");
                //if (r.ElementAt(0) != gettrans.TokenNo)
                //{
                //    return BadRequest();
                //}
                //else
                //{

                List<DematAccount> daa = new List<DematAccount>();
                if (gettrans.Status == "1")
                {
                    var p1 = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.Status == true && dm.DematID == dd.ID && dm.TokenID == gettrans.TokenNo && dm.IsActive == true) select new { dd.CreatedDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.IsActive, dd.UploadFile, dm.ModifiedDate }).OrderByDescending(x => x.CreatedDate).ToList();

                    daa = p1.AsEnumerable().Distinct()
                  .Select(p => new DematAccount
                  {
                      DepositoryID = p.DepositoryID,
                      DematAccountType = p.DematAccountType,
                      DematID = p.DematID,
                      DepositoryParticipantName = p.DepositoryParticipantsName,
                      DPIDNo = p.DPIDNo,
                      ClientID = p.ClientID,
                      TokenID = p.TokenID,
                      AccountNo = p.AccountNo,
                      Status = p.Status,
                      IsActive = Convert.ToBoolean(p.IsActive),
                      ConfirmationStatus = p.ConfirmationStatus,
                      ConfirmationDate = Convert.ToDateTime(p.CreatedDate),
                      UploadFile = p.UploadFile,
                      StartDate = p.CreatedDate,
                      EndDate = p.ModifiedDate
                  }).OrderByDescending(x => x.ConfirmationDate).ToList();




                }
                else if (gettrans.Status == "0")
                {
                    var p1 = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.Status == false && dm.DematID == dd.ID && dm.TokenID == gettrans.TokenNo && dm.IsActive == true) select new { dd.CreatedDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.IsActive, dd.UploadFile, dm.ModifiedDate }).OrderByDescending(x => x.CreatedDate).ToList();

                    daa = p1.AsEnumerable().Distinct()
                  .Select(p => new DematAccount
                  {
                      DepositoryID = p.DepositoryID,
                      DematAccountType = p.DematAccountType,
                      DematID = p.DematID,
                      DepositoryParticipantName = p.DepositoryParticipantsName,
                      DPIDNo = p.DPIDNo,
                      ClientID = p.ClientID,
                      TokenID = p.TokenID,
                      AccountNo = p.AccountNo,
                      Status = p.Status,
                      IsActive = Convert.ToBoolean(p.IsActive),
                      ConfirmationStatus = p.ConfirmationStatus,
                      ConfirmationDate = Convert.ToDateTime(p.CreatedDate),
                      UploadFile = p.UploadFile,
                      StartDate = p.CreatedDate,
                      EndDate = p.ModifiedDate
                  }).OrderByDescending(x => x.ConfirmationDate).ToList();

                }
                else
                {
                    var p1 = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.DematID == dd.ID && dm.TokenID == gettrans.TokenNo) select new { dd.CreatedDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.IsActive, dd.UploadFile, dm.ModifiedDate }).OrderByDescending(x => x.CreatedDate).ToList();

                    daa = p1.AsEnumerable().Distinct()
                  .Select(p => new DematAccount
                  {
                      DepositoryID = p.DepositoryID,
                      DematAccountType = p.DematAccountType,
                      DematID = p.DematID,
                      DepositoryParticipantName = p.DepositoryParticipantsName,
                      DPIDNo = p.DPIDNo,
                      ClientID = p.ClientID,
                      TokenID = p.TokenID,
                      AccountNo = p.AccountNo,
                      Status = p.Status,
                      IsActive = Convert.ToBoolean(p.IsActive),
                      ConfirmationStatus = p.ConfirmationStatus,
                      ConfirmationDate = Convert.ToDateTime(p.CreatedDate),
                      UploadFile = p.UploadFile,
                      StartDate = p.CreatedDate,
                      EndDate = p.ModifiedDate
                  }).OrderByDescending(x => x.ConfirmationDate).ToList();
                }

                foreach (var d in daa)
                {
                    if (d.IsActive == false)
                    {
                        d.Status = null;
                    }
                }
                (from p in daa
                 where p.Status == true && p.IsActive == true
                 select p).ToList().ForEach(x => x.EndDate = null);

                //daa.SaveChanges();

                return Ok(daa);
                //}
                //}
                //else
                //{
                //    return BadRequest();
                //}


            }

        }


        [AllRolesAuthorization(new int[] {3, 2, 8, 9, 10, 11 })]
        [ActionName("GetDematAccountByToken")]
        [HttpPost]
        public IHttpActionResult GetDematAccountByToken(HttpRequestMessage requestMessage, [FromBody] GetEmpTokenNo gettrans)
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
                    if (r.ElementAt(0) != gettrans.TokenNo)
                    {
                        return BadRequest();
                    }

                    else
                    {
                        var p = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.Status == true && dm.DematID == dd.ID && dm.TokenID == gettrans.TokenNo && dm.IsActive == true) select new { dd.ConfirmationDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.IsActive, dd.UploadFile }).FirstOrDefault();
                        DematAccount daa = new DematAccount();
                        if (p != null)
                        {
                            daa.DepositoryID = p.DepositoryID;
                            daa.DematAccountType = p.DematAccountType;
                            daa.DematID = p.DematID;
                            daa.DepositoryParticipantName = p.DepositoryParticipantsName;
                            daa.DPIDNo = p.DPIDNo;
                            daa.ClientID = p.ClientID;
                            daa.TokenID = p.TokenID;
                            daa.AccountNo = p.AccountNo;
                            daa.Status = Convert.ToBoolean(p.Status);
                            daa.IsActive = Convert.ToBoolean(p.IsActive);
                            daa.UploadFile = Convert.ToString(p.UploadFile);

                        }

                        return Ok(daa);
                    }
                }

                else
                {
                    return BadRequest();
                }
            }

        }

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("GetEmployeeTransferDetails")]
        [HttpPost]
        public IHttpActionResult GetEmployeeTransferDetails([FromBody] GetEmpTransfer gettrans)
        {
            EmployeeTransfer empT = new EmployeeTransfer();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            else
            {
                var t = db.EmployeeTransfers.Where(s => s.OldTokenNo == gettrans.OldTokenNo).SingleOrDefault();
                if (t != null)
                {
                    empT.OldTokenNo = t.OldTokenNo;
                    empT.NewCompany = t.NewCompany;
                    empT.NewTokenNo = t.NewTokenNo;
                    empT.Entity = t.Entity;
                    empT.CostCenter = t.CostCenter;

                }

                return Ok(empT);
            }

        }

        [AllRolesAuthorization(new int[] { 1 })]
        [ActionName("GetEntityCostCenter")]
        [HttpPost]
        public IHttpActionResult GetEntityCostCenter()
        {
            GetCostEntity empB = new GetCostEntity();
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            else
            {
                List<EntityM> entitylist = new List<EntityM>();
                var e = db.EntityMasters.Where(ee => ee.IsActive == true).ToList();
                entitylist = e.AsEnumerable().Distinct()
                  .Select(o => new EntityM
                  {
                      EntityID = o.EntityID,
                      EntityName = o.EntityName
                  }).ToList();
                empB.entitymaster = entitylist;


                List<CostCenterM> costlist = new List<CostCenterM>();
                var cost = db.CostCenterMasters.Where(ee => ee.IsActive == true).ToList();
                costlist = cost.AsEnumerable().Distinct()
                  .Select(o => new CostCenterM
                  {
                      CostCenterID = o.CostCenterID,
                      CostCenterName = o.CostCenterName,
                      CostCenterCode = o.CostCenterCode
                  }).ToList();
                empB.costcentermaster = costlist;

                return Ok(empB);

            }

        }

        [AllRolesAuthorization(new int[] { 1,2,8,9,10,11})]
        [ActionName("GetEmployeeDetails")]
        [HttpPost]
        public IHttpActionResult GetEmployeeDetails(HttpRequestMessage requestMessage, [FromBody] GetPayroll getPayroll)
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
                    //if (r.ElementAt(0) != getPayroll.EmpCode)
                    //{
                    //    return BadRequest();
                    //}

                    //else
                    //{
                    List<CountryM> countryList = new List<CountryM>();
                    var c = db.CountryMasters.Where(a => a.IsActive == true).ToList();

                    countryList = c.AsEnumerable().Distinct()
                       .Select(o => new CountryM
                       {
                           CountryID = o.CountryID,
                           CountryName = o.CountryName
                       }).OrderBy(i => i.CountryName).ToList();
                    empBind.countrymaster = countryList;

                    List<LocationM> locationlist = new List<LocationM>();
                    var l = db.LocationMasters.Where(b => b.IsActive == true).ToList();
                    locationlist = l.AsEnumerable().Distinct()
                      .Select(o => new LocationM
                      {
                          LocationID = o.LocationID,
                          LocationName = o.LocationName
                      }).OrderBy(i => i.LocationName).ToList();
                    empBind.locationmaster = locationlist;

                    List<StatusM> status = new List<StatusM>();
                    var s = db.StatusMasters.Where(a => a.IsActive == true).ToList();
                    status = s.AsEnumerable().Distinct()
                      .Select(o => new StatusM
                      {
                          StatusID = o.StatusID,
                          StatusDesc = o.StatusDesc
                      }).ToList();
                    empBind.statusmaster = status;

                    List<GradeM> gradelist = new List<GradeM>();
                    var g = db.GradeMasters.Where(b => b.IsActive == true).ToList();
                    gradelist = g.AsEnumerable().Distinct()
                      .Select(o => new GradeM
                      {
                          GradeID = o.GradeID,
                          GradeDesc = o.GradeDesc
                      }).OrderBy(i => i.GradeDesc).ToList();
                    empBind.gradeMaster = gradelist;

                    List<EntityM> entitylist = new List<EntityM>();
                    var e = db.EntityMasters.Where(ee => ee.IsActive == true).ToList();
                    entitylist = e.AsEnumerable().Distinct()
                      .Select(o => new EntityM
                      {
                          EntityID = o.EntityID,
                          EntityName = o.EntityName
                      }).ToList();
                    empBind.entitymaster = entitylist;

                    List<DepartmentM> departlist = new List<DepartmentM>();
                    var de = db.DepartmentMasters.Where(ee => ee.IsActive == true).ToList();
                    departlist = de.AsEnumerable().Distinct()
                      .Select(o => new DepartmentM
                      {
                          DepartmentID = o.DepartmentID,
                          DepartmentName = o.DepartmentName
                      }).OrderBy(i => i.DepartmentName).ToList();
                    empBind.departmentmaster = departlist;

                    List<CostCenterM> costlist = new List<CostCenterM>();
                    var cost = db.CostCenterMasters.Where(ee => ee.IsActive == true).ToList();
                    costlist = cost.AsEnumerable().Distinct()
                      .Select(o => new CostCenterM
                      {
                          CostCenterID = o.CostCenterID,
                          CostCenterName = o.CostCenterName == null ? "N/A" : o.CostCenterName,
                          CostCenterCode = o.CostCenterCode == null ? "N/A" : o.CostCenterCode
                      }).OrderBy(i => i.CostCenterName).ToList();
                    empBind.costcentermaster = costlist;

                    List<DepositoryM> Depositorylist = new List<DepositoryM>();
                    var deposit = db.DPMasters.Where(ee => ee.IsActive == true).ToList();
                    Depositorylist = deposit.AsEnumerable().Distinct()
                      .Select(o => new DepositoryM
                      {
                          ID = o.ID,
                          DepositoryID = o.DepositoryID,
                          DepositoryName = o.DepositoryName,
                          DPName = o.DPName
                      }).ToList();
                    empBind.depositorymaster = Depositorylist;

                    List<DepositoryNameM> DNlist = new List<DepositoryNameM>();
                    var acc = db.DepositoryMasters.Where(ee => ee.IsActive == true).ToList();
                    DNlist = acc.AsEnumerable().Distinct()
                      .Select(o => new DepositoryNameM
                      {
                          ID = o.ID,
                          DepositoryNameValue = o.AccountTypeValue

                      }).ToList();
                    empBind.depositoryNamemaster = DNlist;

                    List<ConfirmationStatusM> cslist = new List<ConfirmationStatusM>();
                    var csm = db.ConfirmationStatusMasters.Where(ee => ee.IsActive == true).ToList();
                    cslist = csm.AsEnumerable().Distinct()
                      .Select(o => new ConfirmationStatusM
                      {
                          ConfirmationID = o.ConfirmationID,
                          ConfirmationStatus = o.ConfirmationStatus

                      }).ToList();
                    empBind.confstatusmaster = cslist;

                    List<RelationMaster> rellist = new List<RelationMaster>();
                    var rel = db.RelationWithEmployeeMasters.Where(ee => ee.IsActive == true).ToList();
                    rellist = rel.AsEnumerable().Distinct()
                      .Select(o => new RelationMaster
                      {
                          RelationID = o.RelationID,
                          Relation = o.Relation

                      }).ToList();
                    empBind.relationmaster = rellist;

                    List<ResidentialStatusM> residentlist = new List<ResidentialStatusM>();
                    var res = db.ResidentialStatusMasters.Where(ee => ee.IsActive == true).ToList();
                    residentlist = res.AsEnumerable().Distinct()
                      .Select(o => new ResidentialStatusM
                      {
                          ResidentialID = o.ResidentialID,
                          ResidentialStatusValue = o.ResidentialStatusValue

                      }).ToList();
                    empBind.residentialmaster = residentlist;

                    List<SBUMaster> sbulist = new List<SBUMaster>();
                    var sbu = db.SBUMasters.Where(sb => sb.IsActive == true).ToList();
                    sbulist = sbu.AsEnumerable().Distinct().Select(o => new SBUMaster
                    {
                        SBUID = o.SBUID,
                        SBUDesc = o.SBUDesc

                    }).ToList();
                    empBind.sbumaster = sbulist;

                    List<FinancialInstM> FIlist = new List<FinancialInstM>();
                    var fi = db.FinancialInstMasters.Where(sb => sb.IsActive == true).ToList();
                    FIlist = fi.AsEnumerable().Distinct().Select(o => new FinancialInstM
                    {
                        FinancialInstID = o.FinancialInstID,
                        FinancialInstitutionName = o.FinancialInstitutionName

                    }).ToList();
                    empBind.FImaster = FIlist;

                    List<BankAccType> acclist = new List<BankAccType>();
                    var account = db.AccountTypeMasters.Where(sb => sb.IsActive == true).ToList();
                    acclist = account.AsEnumerable().Distinct().Select(o => new BankAccType
                    {
                        AccountID = o.AccountID,
                        AccountType = o.AccountType

                    }).ToList();
                    empBind.bankaccmaster = acclist;

                    var dynamicObject = new ExpandoObject() as IDictionary<string, Object>;
                    var proD = db.ProfileFieldDescs.Where(sb => sb.IsActive == true).ToList();
                    foreach (var p in proD)
                    {
                        dynamicObject.Add(p.ProfileFields, p.Description);
                    }

                    //JavaScriptSerializer jss = new JavaScriptSerializer();
                    //var obj = new object();
                    //string ss;
                    //var proD = db.ProfileFieldDescs.Where(sb => sb.IsActive == true).ToList();

                    //foreach (var p in proD) {
                    //    ss= jss.Serialize(new { key = p.ProfileFields, values = p.Description });

                    //}
                    empBind.profileFieldsDesc = dynamicObject;


                    var d = db.Database.SqlQuery<EmployeeDetails>("sp_getEmployeeDetails @EmpCode",
                         new SqlParameter("EmpCode", getPayroll.EmpCode)
                         ).ToList();
                    if (d.Count > 0)
                    {
                        empBind.personalDetails = new PersonalDetails();
                        empBind.personalDetails.IsMMEmployee = Convert.ToBoolean(d[0].IsMMEmployee);
                        empBind.personalDetails.EmpCode = d[0].EmpID;
                        empBind.personalDetails.FirstName = d[0].FirstName;
                        empBind.personalDetails.MiddleName = d[0].MiddleName;
                        empBind.personalDetails.LastName = d[0].LastName;
                        empBind.personalDetails.FatherName = d[0].FatherName;
                        empBind.personalDetails.MaritalStatus = Convert.ToBoolean(d[0].MaritalStatus);
                        empBind.personalDetails.Designated = Convert.ToBoolean(d[0].Designated);
                        empBind.personalDetails.OnProject = Convert.ToBoolean(d[0].OnProject);
                        empBind.personalDetails.ResidentialStatus = d[0].ResidentialStatus;
                        empBind.personalDetails.IsActive = d[0].IsActive;
                        empBind.personalDetails.DOB = d[0].DOB == null ? (DateTime?)null : Convert.ToDateTime(d[0].DOB);
                        // empBind.personalDetails.ResidentialStatusValue = d[0].ResidentialStatusValue;
                        empBind.personalDetails.PhoneNo = d[0].PhoneNo;
                        empBind.personalDetails.PermanentAddress = d[0].PermanentAddress;
                        empBind.personalDetails.CommunicationAddress = d[0].CommunicationAddress;
                        empBind.personalDetails.PermanentPincode = d[0].PermanentPincode;
                        empBind.personalDetails.CommunicationPincode = d[0].CommunicationPincode;
                        empBind.personalDetails.CommunicationFlag = Convert.ToBoolean(d[0].CommunicationFlag);
                        empBind.personalDetails.SpouseForeignZipcode = d[0].SpouseForeignZipcode;
                        empBind.personalDetails.EmailID = d[0].EmailId;
                        empBind.personalDetails.InsiderEmp = Convert.ToBoolean(d[0].InsiderEmp);
                        empBind.personalDetails.SpouseName = d[0].SpouseName;
                        empBind.personalDetails.SpousePAN = d[0].SpousePAN;
                        empBind.personalDetails.SpouseMobileNo = d[0].SpouseMobileNo;
                        empBind.personalDetails.AltMobile = d[0].AltMobile;
                        empBind.personalDetails.SpouseEmail = d[0].SpouseEmail;
                        empBind.personalDetails.Nationality = d[0].Nationality != null ? d[0].Nationality.Value : 0;
                        empBind.personalDetails.SpouseCountry = d[0].SpouseCountry;
                        empBind.personalDetails.CountryDeputedTo = d[0].CountryDeputedTo != null ? d[0].CountryDeputedTo.Value : 0;
                        empBind.personalDetails.SpouseForeignAddress = d[0].SpouseForeignAddress;
                        empBind.personalDetails.ModeOfSeparation = d[0].ModeOfSeparation;
                        empBind.payrollCompanyDetails = new PayrollCompanyDetails();
                        // empBind.payrollCompanyDetails.Grade = d[0].GradeDesc;
                        empBind.payrollCompanyDetails.GradeID = d[0].Grade != null ? d[0].Grade.Value : 0;
                        empBind.payrollCompanyDetails.Designation = d[0].Designation;
                        empBind.payrollCompanyDetails.OfficialEmailID = d[0].OfficialEmailId;
                        empBind.payrollCompanyDetails.Department = d[0].Department != null ? d[0].Department.Value : 0;
                        //empBind.payrollCompanyDetails.DepartmentNumber = d[0].DepartmentNumber;
                        // empBind.payrollCompanyDetails.Location = d[0].LocationName;
                        empBind.payrollCompanyDetails.Location = d[0].Location ?? null;
                        //empBind.payrollCompanyDetails.SBU = d[0].SBUDesc;
                        empBind.payrollCompanyDetails.SBUID = d[0].SBU != null ? d[0].SBU.Value : 0;
                        empBind.payrollCompanyDetails.DOJ = d[0].DOJ == null ? (DateTime?)null : Convert.ToDateTime(d[0].DOJ);
                        empBind.payrollCompanyDetails.LWD = d[0].LWD == null ? (DateTime?)null : Convert.ToDateTime(d[0].LWD);
                        var modes = db.Database.SqlQuery<ESOP.Models.ModeOfSeperation>("sp_getModeOfSeperation @UserId",
                         new SqlParameter("UserId", getPayroll.ID)
                         ).ToList();
                        empBind.payrollCompanyDetails.ModeOfSeparation = modes;
                        empBind.payrollCompanyDetails.DOSeperation = d[0].DOSeperation == null ? (DateTime?)null : Convert.ToDateTime(d[0].DOSeperation);
                        empBind.payrollCompanyDetails.StatusID = d[0].Status;
                        empBind.payrollCompanyDetails.Reason = d[0].ReasonOfTerminate;
                        empBind.payrollCompanyDetails.PersonnelSubarea = d[0].PersonnelSubArea;

                        empBind.accountDetails = new AccountDetails();
                        empBind.accountDetails.PANno = d[0].PANno;
                        empBind.accountDetails.AadharNo = d[0].AadharNo;
                        empBind.accountDetails.BankAccTypeID = d[0].BankAccTypeID;
                        empBind.accountDetails.FinancialInstID = d[0].FinancialInstID;
                        empBind.accountDetails.Entity = d[0].Entity != null ? d[0].Entity.Value : 0;
                        empBind.accountDetails.EntityName = d[0].EntityName;
                        empBind.accountDetails.BackoutterminationNo = d[0].BackoutterminationNo;
                        empBind.accountDetails.BackoutterminationFlag = Convert.ToBoolean(d[0].BackoutterminationFlag);
                        empBind.accountDetails.CostCenter = d[0].CostCenter;


                        //Demat Account 
                        empBind.accountDetails.dematAcc = new DematAccount();
                        empBind.personalDetails.IsPinSet = d[0].IsPinSet;

                        List<ApprDematAccStatus> adas = new List<ApprDematAccStatus>();
                        adas = db.Database.SqlQuery<ApprDematAccStatus>("sp_GetApprDematAccStatus @TokenId",
                     new SqlParameter("TokenId", getPayroll.EmpCode)
                     ).ToList();


                        //var p = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.Status == true && dm.DematID == dd.ID && dm.TokenID == getPayroll.EmpCode && dm.IsActive == true) select new { dd.ConfirmationDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.IsActive, dd.UploadFile }).FirstOrDefault();

                        // to display records even in case of rejection
                        var p = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID 
                                 equals dm.DematID where (dm.DematID == dd.ID && dm.TokenID == getPayroll.EmpCode && dm.IsActive == true)
                                 select new { dd.ConfirmationDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.IsActive, dd.UploadFile }).FirstOrDefault();

                        empBind.accountDetails.dematAcc = new DematAccount();
                        if (p != null)
                        {
                            empBind.accountDetails.dematAcc.DepositoryID = p.DepositoryID;
                            empBind.accountDetails.dematAcc.DematAccountType = p.DematAccountType;
                            empBind.accountDetails.dematAcc.DematID = p.DematID;
                            empBind.accountDetails.dematAcc.DepositoryParticipantName = p.DepositoryParticipantsName;
                            empBind.accountDetails.dematAcc.DPIDNo = p.DPIDNo;
                            empBind.accountDetails.dematAcc.ClientID = p.ClientID;
                            empBind.accountDetails.dematAcc.TokenID = p.TokenID;
                            empBind.accountDetails.dematAcc.AccountNo = p.AccountNo;
                            empBind.accountDetails.dematAcc.Status = Convert.ToBoolean(p.Status);
                            empBind.accountDetails.dematAcc.IsActive = Convert.ToBoolean(p.IsActive);
                            empBind.accountDetails.dematAcc.UploadFile = p.UploadFile;

                        }
                       
                        if (adas != null)
                        {
                            if (adas.Count > 0)
                            {
                                if (adas[0].Status != null)
                                {
                                    empBind.accountDetails.dematAcc.ConfirmationDate = adas[0].ConfirmDate;
                                    empBind.accountDetails.dematAcc.ConfirmationStatus = adas[0].Status;
                                }

                            }
                        }
                        //Shannan status of latest active demat account
                        var latestEntry = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.DematID == dd.ID && dm.TokenID == getPayroll.EmpCode && dm.IsActive == true) orderby dd.ID descending select new { dm.Status, dd.ID }).FirstOrDefault();
                        if (latestEntry != null)
                        {
                            if (latestEntry.ID != empBind.accountDetails.dematAcc.DematID)
                            {
                                if (latestEntry.Status == null)
                                {
                                    empBind.accountDetails.dematAcc.LastEntryStatus = "Pending";
                                }
                                else if (latestEntry.Status == false)
                                {
                                    empBind.accountDetails.dematAcc.LastEntryStatus = "Rejected";
                                }
                                else if (latestEntry.Status == true)
                                {
                                    empBind.accountDetails.dematAcc.LastEntryStatus = "Approved";
                                }
                            }
                        }

                        //foreach (var dm in p)
                        //{
                        //    empBind.accountDetails.dematAcc = new DematAccount();

                        //    empBind.accountDetails.dematAcc.DepositoryID = dm.DepositoryID;
                        //    empBind.accountDetails.dematAcc.DematAccountType = dm.DematAccountType;
                        //    empBind.accountDetails.dematAcc.DematID = dm.DematID;
                        //    empBind.accountDetails.dematAcc.DepositoryParticipantName = dm.DepositoryParticipantsName;
                        //    empBind.accountDetails.dematAcc.DPIDNo = dm.DPIDNo;
                        //    empBind.accountDetails.dematAcc.ClientID = dm.ClientID;
                        //    empBind.accountDetails.dematAcc.TokenID = dm.TokenID;
                        //    empBind.accountDetails.dematAcc.AccountNo = dm.AccountNo;
                        //    empBind.accountDetails.dematAcc.Status = Convert.ToBoolean(dm.Status);
                        //    empBind.accountDetails.dematAcc.IsActive = Convert.ToBoolean(dm.IsActive);
                        //    empBind.accountDetails.dematAcc.ConfirmationDate = dm.ConfirmationDate;
                        //    empBind.accountDetails.dematAcc.ConfirmationStatus = dm.ConfirmationStatus;


                        //}
                        empBind.accountDetails.nominee = new List<Nominee>();

                        var nominee = db.EmployeeNominationDetails.Where(e1 => e1.IsActive == true && e1.EmployeeID == getPayroll.EmpCode).ToList();
                        foreach (var n in nominee)
                        {
                            List<NominationGrantList> ngl = new List<NominationGrantList>();
                            ngl = db.Database.SqlQuery<NominationGrantList>(
                                        "usp_GetNominationGrants @NomineeId, @TokenNumber",
                                        new SqlParameter("NomineeId", n.ID),
                                        new SqlParameter("TokenNumber", getPayroll.EmpCode)
                                        ).ToList();
                            empBind.accountDetails.nominee.Add(
                                new Nominee
                                {
                                    NomineeId = n.ID,
                                    NomineeName = n.NomineeName,
                                    NomineeAccNo = n.NomineeAccountNumber,
                                    NomineeDOB = n.NomineeDOB,
                                    NomineeEmail = n.NomineeEmailID,
                                    NomineeMobile = n.NomineeMobileNo,
                                    NomineeNationality = n.NomineeNationality,
                                    NomineePAN = n.NomineePAN,
                                    PercentageOfShare = n.PercentageOfShare,
                                    RelationWithEmployee = n.NomineeRelation,
                                    NomineeAddress = n.NomineeAddress,
                                    NomineeCountry = n.NomineeCountry,
                                    GuardianName = n.GuardianName,
                                    GuardianAadhar = n.GuardianAadhar,
                                    GuardianPAN = n.GuardianPAN,
                                    IsPrimary = n.IsPrimary,
                                    MinorFlag = Convert.ToBoolean(n.MinorFlag),
                                    GrantList = ngl
                                }
                                );
                        }

                        return Ok(empBind);
                    }

                    return Ok("Error in fetching employee details");
                    //}
                }

                else
                {
                    return BadRequest();
                }
            }

        }

        [AllRolesAuthorization(new int[] { 1, 2, 8, 9, 10, 11 })]
        [ActionName("GetEmployeeVersion")]
        [HttpPost]
        public IHttpActionResult GetEmployeeVersion([FromBody] GetEmployeeVersion getPayroll)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                else
                {
                    //var matched = (from EmployeeMasters in db.EmployeeMasters
                    //              join EmployeeVersions in db.EmployeeVersions on EmployeeMasters.EmpID equals EmployeeVersions.EmpID
                    //              where ((EmployeeMasters.AadharNo == EmployeeVersions.AadharNo || EmployeeMasters.AccountNo == EmployeeVersions.AccountNo || EmployeeMasters.AccountType == EmployeeVersions.AccountType
                    //              || EmployeeMasters.Approval == EmployeeVersions.Approval || EmployeeMasters.BackoutterminationFlag == EmployeeVersions.BackoutterminationFlag || EmployeeMasters.BackoutterminationNo == EmployeeVersions.BackoutterminationNo
                    //              || EmployeeMasters.AltMobile == EmployeeVersions.AltMobile || EmployeeMasters.BankAccTypeID == EmployeeVersions.BankAccTypeID
                    //              || EmployeeMasters.ClientID == EmployeeVersions.ClientID || EmployeeMasters.CommunicationAddress == EmployeeVersions.CommunicationAddress
                    //              || EmployeeMasters.CommunicationFlag == EmployeeVersions.CommunicationFlag || EmployeeMasters.CommunicationPincode == EmployeeVersions.CommunicationPincode
                    //              || EmployeeMasters.ConfirmationDate == EmployeeVersions.ConfirmationDate || EmployeeMasters.ConfirmationStatus == EmployeeVersions.ConfirmationStatus
                    //              || EmployeeMasters.ConfStatus == EmployeeVersions.ConfStatus || EmployeeMasters.CostCenter == EmployeeVersions.CostCenter
                    //              || EmployeeMasters.Country == EmployeeVersions.Country || EmployeeMasters.CountryDeputedTo == EmployeeVersions.CountryDeputedTo
                    //              || EmployeeMasters.DematAccountType == EmployeeVersions.DematAccountType || EmployeeMasters.Department == EmployeeVersions.Department
                    //              || EmployeeMasters.DepositoryID == EmployeeVersions.DepositoryID || EmployeeMasters.DepositoryParticipantName == EmployeeVersions.DepositoryParticipantName
                    //              || EmployeeMasters.Designated == EmployeeVersions.Designated || EmployeeMasters.Designation == EmployeeVersions.Designation
                    //              || EmployeeMasters.DOB == EmployeeVersions.DOB || EmployeeMasters.DOJ == EmployeeVersions.DOJ || EmployeeMasters.DOSeperation == EmployeeVersions.DOSeperation || EmployeeMasters.DPIDNo == EmployeeVersions.DPIDNo
                    //              || EmployeeMasters.EmailID == EmployeeVersions.EmailID || EmployeeMasters.EmpName == EmployeeVersions.EmpName || EmployeeMasters.Entity == EmployeeVersions.Entity || EmployeeMasters.FatherName == EmployeeVersions.FatherName
                    //              || EmployeeMasters.FirstName == EmployeeVersions.FirstName || EmployeeMasters.FinancialInstID == EmployeeVersions.FinancialInstID || EmployeeMasters.Grade == EmployeeVersions.Grade || EmployeeMasters.LastName == EmployeeVersions.LastName
                    //              || EmployeeMasters.Location == EmployeeVersions.Location || EmployeeMasters.LoginID == EmployeeVersions.LoginID || EmployeeMasters.LWD == EmployeeVersions.LWD || EmployeeMasters.MaritalStatus == EmployeeVersions.MaritalStatus
                    //              || EmployeeMasters.MiddleName == EmployeeVersions.MiddleName || EmployeeMasters.MOSeperation == EmployeeVersions.MOSeperation || EmployeeMasters.NameDPRecord == EmployeeVersions.NameDPRecord || EmployeeMasters.Nationality == EmployeeVersions.Nationality
                    //              || EmployeeMasters.OfficialEmailID == EmployeeVersions.OfficialEmailID || EmployeeMasters.PANno == EmployeeVersions.PANno || EmployeeMasters.PermanentAddress == EmployeeVersions.PermanentAddress || EmployeeMasters.PermanentPincode == EmployeeVersions.PermanentPincode
                    //              || EmployeeMasters.PersonnelSubarea == EmployeeVersions.PersonnelSubarea || EmployeeMasters.PhoneNo == EmployeeVersions.PhoneNo || EmployeeMasters.ProfilePicture == EmployeeVersions.ProfilePicture || EmployeeMasters.ReasonOfTerminate == EmployeeVersions.ReasonOfTerminate
                    //              || EmployeeMasters.ReportingManager == EmployeeVersions.ReportingManager || EmployeeMasters.ReportingManagerEmailID == EmployeeVersions.ReportingManagerEmailID || EmployeeMasters.ResidentialStatus == EmployeeVersions.ResidentialStatus || EmployeeMasters.SBU == EmployeeVersions.SBU
                    //              || EmployeeMasters.SpouseCountry == EmployeeVersions.SpouseCountry || EmployeeMasters.SpouseEmail == EmployeeVersions.SpouseEmail || EmployeeMasters.SpouseForeignAddress == EmployeeVersions.SpouseForeignAddress || EmployeeMasters.SpouseForeignZipCode == EmployeeVersions.SpouseForeignZipCode
                    //              || EmployeeMasters.SpouseMobileNo == EmployeeVersions.SpouseMobileNo || EmployeeMasters.SpouseName == EmployeeVersions.SpouseName || EmployeeMasters.SpousePAN == EmployeeVersions.SpousePAN || EmployeeMasters.Status == EmployeeVersions.Status) && EmployeeMasters.EmpID == getPayroll.EmpCode)
                    //              select EmployeeMasters).ToList();

                    Dictionary<string, object> dict = new Dictionary<string, object>();

                    var empVersion = db.EmployeeVersions.Where(o => o.EmpID == getPayroll.EmpCode && o.VersionNo == (db.EmployeeVersions.Where(b => b.EmpID == getPayroll.EmpCode).OrderByDescending(a => a.VersionNo).FirstOrDefault().VersionNo)).FirstOrDefault();
                    var emp = db.EmployeeMasters.Where(o => o.EmpID == getPayroll.EmpCode).FirstOrDefault();
                    if (empVersion != null)
                    {
                        if (empVersion.FirstName != emp.FirstName)
                        {
                            dict.Add("FirstName", emp.FirstName);
                        }
                        if (empVersion.LastName != emp.LastName)
                        {
                            dict.Add("LastName", emp.LastName);
                        }
                        if (empVersion.AadharNo != emp.AadharNo)
                        {
                            dict.Add("AadharNo", emp.AadharNo);
                        }
                        if (empVersion.AccountNo != emp.AccountNo)
                        {
                            dict.Add("AccountNo", emp.AccountNo);
                        }
                        if (empVersion.AccountType != emp.AccountType)
                        {
                            dict.Add("AccountType", emp.AccountType);
                        }
                        if (empVersion.AltMobile != emp.AltMobile)
                        {
                            dict.Add("AltMobile", emp.AltMobile);
                        }
                        if (empVersion.BackoutterminationFlag != emp.BackoutterminationFlag)
                        {
                            dict.Add("BackoutterminationFlag", emp.BackoutterminationFlag);
                        }
                        if (empVersion.BackoutterminationNo != emp.BackoutterminationNo)
                        {
                            dict.Add("BackoutterminationNo", emp.BackoutterminationNo);
                        }
                        if (empVersion.BankAccTypeID != emp.BankAccTypeID)
                        {
                            dict.Add("BankAccTypeID", emp.BankAccTypeID);
                        }
                        if (empVersion.ClientID != emp.ClientID)
                        {
                            dict.Add("ClientID", emp.ClientID);
                        }
                        if (empVersion.CommunicationAddress != emp.CommunicationAddress)
                        {
                            dict.Add("CommunicationAddress", emp.CommunicationAddress);
                        }
                        if (empVersion.CommunicationFlag != emp.CommunicationFlag)
                        {
                            dict.Add("CommunicationFlag", emp.CommunicationFlag);
                        }
                        if (empVersion.CommunicationPincode != emp.CommunicationPincode)
                        {
                            dict.Add("CommunicationPincode", emp.CommunicationPincode);
                        }
                        if (empVersion.ConfirmationDate != emp.ConfirmationDate)
                        {
                            dict.Add("ConfirmationDate", emp.ConfirmationDate);
                        }
                        if (empVersion.ConfirmationStatus != emp.ConfirmationStatus)
                        {
                            dict.Add("ConfirmationStatus", emp.ConfirmationStatus);
                        }
                        if (empVersion.ConfStatus != emp.ConfStatus)
                        {
                            dict.Add("ConfStatus", emp.ConfStatus);
                        }
                        if (empVersion.CostCenter != emp.CostCenter)
                        {
                            dict.Add("CostCenter", emp.CostCenter);
                        }
                        if (empVersion.Country != emp.Country)
                        {
                            dict.Add("Country", emp.Country);
                        }
                        if (empVersion.CountryDeputedTo != emp.CountryDeputedTo)
                        {
                            dict.Add("CountryDeputedTo", emp.CountryDeputedTo);
                        }
                        if (empVersion.DematAccountType != emp.DematAccountType)
                        {
                            dict.Add("DematAccountType", emp.DematAccountType);
                        }
                        if (empVersion.Department != emp.Department)
                        {
                            dict.Add("Department", emp.Department);
                        }
                        if (empVersion.DepositoryID != emp.DepositoryID)
                        {
                            dict.Add("DepositoryID", emp.DepositoryID);
                        }
                        if (empVersion.DepositoryParticipantName != emp.DepositoryParticipantName)
                        {
                            dict.Add("DepositoryParticipantName", emp.DepositoryParticipantName);
                        }
                        if (empVersion.Designated != emp.Designated)
                        {
                            dict.Add("Designated", emp.Designated);
                        }
                        if (empVersion.Designation != emp.Designation)
                        {
                            dict.Add("Designation", emp.Designation);
                        }
                        if (empVersion.DOB != emp.DOB)
                        {
                            dict.Add("DOB", emp.DOB);
                        }
                        if (empVersion.DOJ != emp.DOJ)
                        {
                            dict.Add("DOJ", emp.DOJ);
                        }
                        if (empVersion.DOSeperation != emp.DOSeperation)
                        {
                            dict.Add("DOSeperation", emp.DOSeperation);
                        }
                        if (empVersion.DPIDNo != emp.DPIDNo)
                        {
                            dict.Add("DPIDNo", emp.DPIDNo);
                        }
                        if (empVersion.EmailID != emp.EmailID)
                        {
                            dict.Add("EmailID", emp.EmailID);
                        }
                        if (empVersion.EmpName != emp.EmpName)
                        {
                            dict.Add("EmpName", emp.EmpName);
                        }
                        if (empVersion.Entity != emp.Entity)
                        {
                            dict.Add("Entity", emp.Entity);
                        }
                        if (empVersion.FatherName != emp.FatherName)
                        {
                            dict.Add("FatherName", emp.FatherName);
                        }
                        if (empVersion.FinancialInstID != emp.FinancialInstID)
                        {
                            dict.Add("FinancialInstID", emp.FinancialInstID);
                        }
                        if (empVersion.Grade != emp.Grade)
                        {
                            dict.Add("Grade", emp.Grade);
                        }
                        if (empVersion.InsiderEmp != emp.InsiderEmp)
                        {
                            dict.Add("InsiderEmp", emp.InsiderEmp);
                        }
                        if (empVersion.Location != emp.Location)
                        {
                            dict.Add("Location", emp.Location);
                        }
                        if (empVersion.LoginID != emp.LoginID)
                        {
                            dict.Add("LoginID", emp.LoginID);
                        }
                        if (empVersion.LWD != emp.LWD)
                        {
                            dict.Add("LWD", emp.LWD);
                        }
                        if (empVersion.MaritalStatus != emp.MaritalStatus)
                        {
                            dict.Add("MaritalStatus", emp.MaritalStatus);
                        }
                        if (empVersion.MiddleName != emp.MiddleName)
                        {
                            dict.Add("MiddleName", emp.MiddleName);
                        }
                        if (empVersion.MOSeperation != emp.MOSeperation.ToString())
                        {
                            dict.Add("MOSeperation", emp.MOSeperation);
                        }
                        if (empVersion.NameDPRecord != emp.NameDPRecord)
                        {
                            dict.Add("NameDPRecord", emp.NameDPRecord);
                        }
                        if (empVersion.Nationality != emp.Nationality)
                        {
                            dict.Add("Nationality", emp.Nationality);
                        }
                        if (empVersion.OfficialEmailID != emp.OfficialEmailID)
                        {
                            dict.Add("OfficialEmailID", emp.OfficialEmailID);
                        }
                        if (empVersion.PANno != emp.PANno)
                        {
                            dict.Add("PANno", emp.PANno);
                        }
                        if (empVersion.PermanentAddress != emp.PermanentAddress)
                        {
                            dict.Add("PermanentAddress", emp.PermanentAddress);
                        }
                        if (empVersion.PermanentPincode != emp.PermanentPincode)
                        {
                            dict.Add("PermanentPincode", emp.PermanentPincode);
                        }
                        if (empVersion.PersonnelSubarea != emp.PersonnelSubarea)
                        {
                            dict.Add("PersonnelSubarea", emp.PersonnelSubarea);
                        }
                        if (empVersion.PhoneNo != emp.PhoneNo)
                        {
                            dict.Add("PhoneNo", emp.PhoneNo);
                        }
                        if (empVersion.ProfilePicture != emp.ProfilePicture)
                        {
                            dict.Add("ProfilePicture", emp.ProfilePicture);
                        }
                        if (empVersion.ReasonOfTerminate != emp.ReasonOfTerminate)
                        {
                            dict.Add("ReasonOfTerminate", emp.ReasonOfTerminate);
                        }
                        if (empVersion.ReportingManager != emp.ReportingManager)
                        {
                            dict.Add("ReportingManager", emp.ReportingManager);
                        }
                        if (empVersion.ReportingManagerEmailID != emp.ReportingManagerEmailID)
                        {
                            dict.Add("ReportingManagerEmailID", emp.ReportingManagerEmailID);
                        }
                        if (empVersion.ResidentialStatus != emp.ResidentialStatus)
                        {
                            dict.Add("ResidentialStatus", emp.ResidentialStatus);
                        }
                        if (empVersion.SBU != emp.SBU)
                        {
                            dict.Add("SBU", emp.SBU);
                        }
                        if (empVersion.SpouseCountry != emp.SpouseCountry)
                        {
                            dict.Add("SpouseCountry", emp.SpouseCountry);
                        }
                        if (empVersion.SpouseEmail != emp.SpouseEmail)
                        {
                            dict.Add("SpouseEmail", emp.SpouseEmail);
                        }
                        if (empVersion.SpouseForeignAddress != emp.SpouseForeignAddress)
                        {
                            dict.Add("SpouseForeignAddress", emp.SpouseForeignAddress);
                        }
                        if (empVersion.SpouseForeignZipCode != emp.SpouseForeignZipCode)
                        {
                            dict.Add("SpouseForeignZipCode", emp.SpouseForeignZipCode);
                        }
                        if (empVersion.SpouseMobileNo != emp.SpouseMobileNo)
                        {
                            dict.Add("SpouseMobileNo", emp.SpouseMobileNo);
                        }
                        if (empVersion.SpouseName != emp.SpouseName)
                        {
                            dict.Add("SpouseName", emp.SpouseName);
                        }
                        if (empVersion.SpousePAN != emp.SpousePAN)
                        {
                            dict.Add("SpousePAN", emp.SpousePAN);
                        }
                        if (empVersion.Status != emp.Status)
                        {
                            dict.Add("Status", emp.Status);
                        }

                        return Ok(dict);
                    }
                    else
                    {
                        return Ok("Version not maintained!!!");
                    }
                    //var missing = (from EmployeeMasters in db.EmployeeMasters
                    //              where !matched.Contains(EmployeeMasters)
                    //              select EmployeeMasters).ToList();


                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [AllRolesAuthorization(new int[] { 1, 2,3,4,5,6,7, 8, 9, 10, 11 })]
        [ActionName("UpdateEmployeeDetails")]
        [HttpPost]
        public IHttpActionResult UpdateEmployeeDetails(HttpRequestMessage requestMessage, [FromBody] UpdateEmployeeDetails getPayroll)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                else
                {
                    //IEnumerable<string> test;
                    //if (requestMessage.Headers.TryGetValues("UserName", out test))
                    //{


                    //var r_ = requestMessage.Headers.GetValues("UserName");
                    //if (!db.Database.SqlQuery<bool>(
                    //             "usp_checkUserHR @Username",
                    //             new SqlParameter("@Username", r_.ElementAt(0))
                    //             ).FirstOrDefault())
                    //{
                    //    return BadRequest();
                    //}

                    //else
                    //{
                    //var getCurrentDP = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.DematID == dd.ID && dm.TokenID == getPayroll.EmpCode && dm.IsActive == true && dm.Status == true) select new { dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.IsActive, dm.ID }).FirstOrDefault();
                
                    //    bool filevalidity = true;
                    string magicCheck = "";
                    //if (getPayroll.dematAcc.UploadFile != null && getPayroll.dematAcc.UploadFile != "null")
                    //{
                    //    if (getPayroll.dematAcc.UploadFile != "")
                    //    {
                    //        byte[] bytes = Convert.FromBase64String(getPayroll.dematAcc.UploadFile);
                    //        string hex = BitConverter.ToString(bytes);
                    //        magicCheck = hex.Substring(0, 35);

                    //        //if (magicCheck == "FF-D8-FF-E0-00-10-4A-46-49-46-00-01" || magicCheck.Substring(0, 8) == "FF-D8-FF" || magicCheck.Substring(0, 14) == "25-50-44-46-2D" || magicCheck.Substring(0, 23) == "89-50-4E-47-0D-0A-1A-0A" || magicCheck.Substring(0, 14) == "25-50-44-46-2d" || magicCheck.Substring(0, 11) == "FF-D8-FF-DB" || magicCheck.Substring(0, 11) == "FF-D8-FF-EE" || magicCheck.Substring(0, 23) == "D0-CF-11-E0-A1-B1-1A-E1" || magicCheck.Substring(0, 11) == "50-4B-03-04")
                    //        if (1 == 1)
                    //        {
                    //            filevalidity = true;
                    //        }
                    //        else
                    //        {
                    //            filevalidity = false;
                    //        }
                    //    }
                    //}
                    //comment
                    //if (!filevalidity)
                    //{
                    //    return BadRequest("Invalid file type.");
                    //}
                    //else
                    //{

                        bool noIns = false;
                        bool empExists = false;
                        if (getPayroll.OnlyInsert != null)
                        {
                            if (getPayroll.OnlyInsert == true)
                            {
                                noIns = true;
                            }
                        }
                        EmployeeMaster empMaster = new EmployeeMaster();
                        DematAccountDetail dAcc = new DematAccountDetail();
                        DematAccountMapping dAccM = new DematAccountMapping();
                        EmployeeVersion empVersion = new EmployeeVersion();
                        UserMOSMapping userMOS = new UserMOSMapping();

                        empMaster = db.EmployeeMasters.Where(z => z.EmpID == getPayroll.EmpCode).SingleOrDefault();

                        int VersionNo;

                        if (empMaster != null)
                        {
                            empExists = true;
                            if (!noIns)
                            {
                                empVersion = db.EmployeeVersions.Where(o => o.EmpID == empMaster.EmpID).FirstOrDefault();
                                if (empVersion == null)
                                {
                                    VersionNo = 1;
                                    empVersion = new EmployeeVersion
                                    {
                                        AadharNo = empMaster.AadharNo,
                                        AccountNo = empMaster.AccountNo,
                                        DepositoryID = empMaster.DepositoryID,
                                        DepositoryParticipantName = empMaster.DepositoryParticipantName,
                                        Designated = empMaster.Designated,
                                        AccountType = empMaster.AccountType,
                                        AltMobile = empMaster.AltMobile,
                                        Approval = empMaster.Approval,
                                        BackoutterminationFlag = empMaster.BackoutterminationFlag,
                                        BankAccTypeID = empMaster.BankAccTypeID,
                                        ClientID = empMaster.ClientID,
                                        CommunicationAddress = empMaster.CommunicationAddress,
                                        BackoutterminationNo = empMaster.BackoutterminationNo,
                                        CommunicationFlag = empMaster.CommunicationFlag,
                                        CommunicationPincode = empMaster.CommunicationPincode,
                                        ConfirmationDate = empMaster.ConfirmationDate,
                                        ConfirmationStatus = empMaster.ConfirmationStatus,
                                        ConfStatus = empMaster.ConfStatus,
                                        CostCenter = empMaster.CostCenter,
                                        Country = empMaster.Country,
                                        CountryDeputedTo = empMaster.CountryDeputedTo,
                                        CreatedBy = empMaster.CreatedBy,
                                        DematAccountType = empMaster.DematAccountType,
                                        Department = empMaster.Department,
                                        Designation = empMaster.Designation,
                                        DOB = empMaster.DOB,
                                        DOJ = empMaster.DOJ,
                                        DOSeperation = empMaster.DOSeperation,
                                        DPIDNo = empMaster.DPIDNo,
                                        EmailID = empMaster.EmailID,
                                        EmpID = empMaster.EmpID,
                                        EmpName = (empMaster.FirstName ?? "" + empMaster.MiddleName ?? " " + empMaster.LastName ?? ""),//empMaster.EmpName,
                                        Entity = empMaster.Entity == 0 ? null : empMaster.Entity,
                                        CreatedDate = empMaster.CreatedDate,
                                        FatherName = empMaster.FatherName,
                                        FinancialInstID = empMaster.FinancialInstID,
                                        FirstName = empMaster.FirstName,
                                        Grade = empMaster.Grade,
                                        InsiderEmp = empMaster.InsiderEmp,
                                        LastName = empMaster.LastName,
                                        LWD = empMaster.LWD,
                                        Location = empMaster.Location,
                                        MaritalStatus = empMaster.MaritalStatus,
                                        MiddleName = empMaster.MiddleName,
                                        LoginID = empMaster.LoginID,
                                        ModifiedBy = empMaster.ModifiedBy,
                                        ModifiedDate = empMaster.ModifiedDate,
                                        MOSeperation = empMaster.MOSeperation.ToString(),
                                        NameDPRecord = empMaster.NameDPRecord,
                                        Nationality = empMaster.Nationality,
                                        OfficialEmailID = empMaster.OfficialEmailID,
                                        PANno = empMaster.PANno,
                                        Password = empMaster.Password,
                                        PermanentAddress = empMaster.PermanentAddress,
                                        PermanentPincode = empMaster.PermanentPincode,
                                        PersonnelSubarea = empMaster.PersonnelSubarea,
                                        PhoneNo = empMaster.PhoneNo,
                                        ReasonOfTerminate = empMaster.ReasonOfTerminate,
                                        ProfilePicture = empMaster.ProfilePicture,
                                        ReportingManager = empMaster.ReportingManager,
                                        ReportingManagerEmailID = empMaster.ReportingManagerEmailID,
                                        ResidentialStatus = empMaster.ResidentialStatus,
                                        SBU = empMaster.SBU,
                                        SpouseCountry = empMaster.SpouseCountry,
                                        SpouseEmail = empMaster.SpouseEmail,
                                        SpouseForeignAddress = empMaster.SpouseForeignAddress,
                                        SpouseForeignZipCode = empMaster.SpouseForeignZipCode,
                                        SpouseMobileNo = empMaster.SpouseMobileNo,
                                        SpouseName = empMaster.SpouseName,
                                        SpousePAN = empMaster.SpousePAN,
                                        Status = empMaster.Status,
                                        VersionNo = VersionNo
                                    };
                                    db.EmployeeVersions.Add(empVersion);
                                }
                                else
                                {
                                    if (empVersion.Approval.Trim() == "A")
                                    {
                                        VersionNo = empVersion.VersionNo + 1;
                                        empVersion = new EmployeeVersion
                                        {
                                            AadharNo = empMaster.AadharNo,
                                            AccountNo = empMaster.AccountNo,
                                            DepositoryID = empMaster.DepositoryID,
                                            DepositoryParticipantName = empMaster.DepositoryParticipantName,
                                            Designated = empMaster.Designated,
                                            AccountType = empMaster.AccountType,
                                            AltMobile = empMaster.AltMobile,
                                            Approval = empMaster.Approval,
                                            BackoutterminationFlag = empMaster.BackoutterminationFlag,
                                            BankAccTypeID = empMaster.BankAccTypeID,
                                            ClientID = empMaster.ClientID,
                                            CommunicationAddress = empMaster.CommunicationAddress,
                                            BackoutterminationNo = empMaster.BackoutterminationNo,
                                            CommunicationFlag = empMaster.CommunicationFlag,
                                            CommunicationPincode = empMaster.CommunicationPincode,
                                            ConfirmationDate = empMaster.ConfirmationDate,
                                            ConfirmationStatus = empMaster.ConfirmationStatus,
                                            ConfStatus = empMaster.ConfStatus,
                                            CostCenter = empMaster.CostCenter,
                                            Country = empMaster.Country,
                                            CountryDeputedTo = empMaster.CountryDeputedTo,
                                            CreatedBy = empMaster.CreatedBy,
                                            DematAccountType = empMaster.DematAccountType,
                                            Department = empMaster.Department,
                                            Designation = empMaster.Designation,
                                            DOB = empMaster.DOB,
                                            DOJ = empMaster.DOJ,
                                            DOSeperation = empMaster.DOSeperation,
                                            DPIDNo = empMaster.DPIDNo,
                                            EmailID = empMaster.EmailID,
                                            EmpID = empMaster.EmpID,
                                            EmpName = (empMaster.FirstName ?? "" + empMaster.MiddleName ?? " " + empMaster.LastName ?? ""),//empMaster.EmpName,
                                            Entity = empMaster.Entity == 0 ? null : empMaster.Entity,
                                            CreatedDate = empMaster.CreatedDate,
                                            FatherName = empMaster.FatherName,
                                            FinancialInstID = empMaster.FinancialInstID,
                                            FirstName = empMaster.FirstName,
                                            Grade = empMaster.Grade,
                                            InsiderEmp = empMaster.InsiderEmp,
                                            LastName = empMaster.LastName,
                                            LWD = empMaster.LWD,
                                            Location = empMaster.Location,
                                            MaritalStatus = empMaster.MaritalStatus,
                                            MiddleName = empMaster.MiddleName,
                                            LoginID = empMaster.LoginID,
                                            ModifiedBy = empMaster.ModifiedBy,
                                            ModifiedDate = empMaster.ModifiedDate,
                                            MOSeperation = empMaster.MOSeperation.ToString(),
                                            NameDPRecord = empMaster.NameDPRecord,
                                            Nationality = empMaster.Nationality,
                                            OfficialEmailID = empMaster.OfficialEmailID,
                                            PANno = empMaster.PANno,
                                            Password = empMaster.Password,
                                            PermanentAddress = empMaster.PermanentAddress,
                                            PermanentPincode = empMaster.PermanentPincode,
                                            PersonnelSubarea = empMaster.PersonnelSubarea,
                                            PhoneNo = empMaster.PhoneNo,
                                            ReasonOfTerminate = empMaster.ReasonOfTerminate,
                                            ProfilePicture = empMaster.ProfilePicture,
                                            ReportingManager = empMaster.ReportingManager,
                                            ReportingManagerEmailID = empMaster.ReportingManagerEmailID,
                                            ResidentialStatus = empMaster.ResidentialStatus,
                                            SBU = empMaster.SBU,
                                            SpouseCountry = empMaster.SpouseCountry,
                                            SpouseEmail = empMaster.SpouseEmail,
                                            SpouseForeignAddress = empMaster.SpouseForeignAddress,
                                            SpouseForeignZipCode = empMaster.SpouseForeignZipCode,
                                            SpouseMobileNo = empMaster.SpouseMobileNo,
                                            SpouseName = empMaster.SpouseName,
                                            SpousePAN = empMaster.SpousePAN,
                                            Status = empMaster.Status,
                                            VersionNo = VersionNo
                                        };
                                        db.EmployeeVersions.Add(empVersion);
                                    }
                                    else
                                    {
                                        VersionNo = empVersion.VersionNo;
                                        empVersion.AadharNo = empMaster.AadharNo;
                                        empVersion.AccountNo = empMaster.AccountNo;
                                        empVersion.DepositoryID = empMaster.DepositoryID;
                                        empVersion.DepositoryParticipantName = empMaster.DepositoryParticipantName;
                                        empVersion.Designated = empMaster.Designated;
                                        empVersion.AccountType = empMaster.AccountType;
                                        empVersion.AltMobile = empMaster.AltMobile;
                                        empVersion.Approval = empMaster.Approval;
                                        empVersion.BackoutterminationFlag = empMaster.BackoutterminationFlag;
                                        empVersion.BankAccTypeID = empMaster.BankAccTypeID;
                                        empVersion.ClientID = empMaster.ClientID;
                                        empVersion.CommunicationAddress = empMaster.CommunicationAddress;
                                        empVersion.BackoutterminationNo = empMaster.BackoutterminationNo;
                                        empVersion.CommunicationFlag = empMaster.CommunicationFlag;
                                        empVersion.CommunicationPincode = empMaster.CommunicationPincode;
                                        empVersion.ConfirmationDate = empMaster.ConfirmationDate;
                                        empVersion.ConfirmationStatus = empMaster.ConfirmationStatus;
                                        empVersion.ConfStatus = empMaster.ConfStatus;
                                        empVersion.CostCenter = empMaster.CostCenter;
                                        empVersion.Country = empMaster.Country;
                                        empVersion.CountryDeputedTo = empMaster.CountryDeputedTo;
                                        empVersion.CreatedBy = empMaster.CreatedBy;
                                        empVersion.DematAccountType = empMaster.DematAccountType;
                                        empVersion.Department = empMaster.Department;
                                        empVersion.Designation = empMaster.Designation;
                                        empVersion.DOB = empMaster.DOB;
                                        empVersion.DOJ = empMaster.DOJ;
                                        empVersion.DOSeperation = empMaster.DOSeperation;
                                        empVersion.DPIDNo = empMaster.DPIDNo;
                                        empVersion.EmailID = empMaster.EmailID;
                                        empVersion.EmpID = empMaster.EmpID;
                                        empVersion.EmpName = (empMaster.FirstName ?? "" + empMaster.MiddleName ?? " " + empMaster.LastName ?? "");//empMaster.EmpName;
                                        empVersion.Entity = empMaster.Entity == 0 ? null : empMaster.Entity;
                                        //empVersion.Entity = empMaster.Entity;
                                        empVersion.CreatedDate = empMaster.CreatedDate;
                                        empVersion.FatherName = empMaster.FatherName;
                                        empVersion.FinancialInstID = empMaster.FinancialInstID;
                                        empVersion.FirstName = empMaster.FirstName;
                                        empVersion.Grade = empMaster.Grade;
                                        empVersion.InsiderEmp = empMaster.InsiderEmp;
                                        empVersion.LastName = empMaster.LastName;
                                        empVersion.LWD = empMaster.LWD;
                                        empVersion.Location = empMaster.Location;
                                        empVersion.MaritalStatus = empMaster.MaritalStatus;
                                        empVersion.MiddleName = empMaster.MiddleName;
                                        empVersion.LoginID = empMaster.LoginID;
                                        empVersion.ModifiedBy = empMaster.ModifiedBy;
                                        empVersion.ModifiedDate = empMaster.ModifiedDate;
                                        empVersion.MOSeperation = empMaster.MOSeperation.ToString();
                                        empVersion.NameDPRecord = empMaster.NameDPRecord;
                                        empVersion.Nationality = empMaster.Nationality;
                                        empVersion.OfficialEmailID = empMaster.OfficialEmailID;
                                        empVersion.PANno = empMaster.PANno;
                                        empVersion.Password = empMaster.Password;
                                        empVersion.PermanentAddress = empMaster.PermanentAddress;
                                        empVersion.PermanentPincode = empMaster.PermanentPincode;
                                        empVersion.PersonnelSubarea = empMaster.PersonnelSubarea;
                                        empVersion.PhoneNo = empMaster.PhoneNo;
                                        empVersion.ReasonOfTerminate = empMaster.ReasonOfTerminate;
                                        empVersion.ProfilePicture = empMaster.ProfilePicture;
                                        empVersion.ReportingManager = empMaster.ReportingManager;
                                        empVersion.ReportingManagerEmailID = empMaster.ReportingManagerEmailID;
                                        empVersion.ResidentialStatus = empMaster.ResidentialStatus;
                                        empVersion.SBU = empMaster.SBU;
                                        empVersion.SpouseCountry = empMaster.SpouseCountry;
                                        empVersion.SpouseEmail = empMaster.SpouseEmail;
                                        empVersion.SpouseForeignAddress = empMaster.SpouseForeignAddress;
                                        empVersion.SpouseForeignZipCode = empMaster.SpouseForeignZipCode;
                                        empVersion.SpouseMobileNo = empMaster.SpouseMobileNo;
                                        empVersion.SpouseName = empMaster.SpouseName;
                                        empVersion.SpousePAN = empMaster.SpousePAN;
                                        empVersion.Status = empMaster.Status;
                                        empVersion.VersionNo = VersionNo;

                                    }
                                }

                                db.SaveChanges();
                                empMaster.Grade = getPayroll.Grade;
                                empMaster.Designation = getPayroll.Designation;
                                empMaster.Department = getPayroll.Department;
                                empMaster.Location = getPayroll.Location == 0 ? null : getPayroll.Location;
                                empMaster.SBU = getPayroll.SBU;
                                empMaster.DOJ = getPayroll.DOJ;
                                empMaster.DOB = getPayroll.DOB;
                                empMaster.LWD = getPayroll.LWD;
                                //empMaster.MOSeperation = getPayroll.ModeOfSeparation.ToInt();
                                empMaster.DOSeperation = getPayroll.DOSeperation;
                                //empMaster.Status = getPayroll.Status;
                                //empMaster.ReasonOfTerminate = getPayroll.ReasonOfTerminate;
                                empMaster.PersonnelSubarea = getPayroll.PersonnelSubArea;
                                empMaster.FirstName = getPayroll.FirstName;
                                empMaster.MiddleName = getPayroll.MiddleName;
                                empMaster.LastName = getPayroll.LastName;
                                empMaster.EmpName = (empMaster.FirstName ?? "" + empMaster.MiddleName ?? " " + empMaster.LastName ?? "");
                                empMaster.FatherName = getPayroll.FatherName;
                                empMaster.MaritalStatus = getPayroll.MaritalStatus;

                                if (getPayroll.Designated != null || getPayroll.OnProject != null)
                                {
                                    db.Database.ExecuteSqlCommand(
                                      "usp_UpdateRole @TokenId, @OnProject, @Designated",
                                      new SqlParameter("TokenId", getPayroll.EmpCode),
                                                  new SqlParameter("OnProject", getPayroll.OnProject ?? (object)DBNull.Value),
                                                  new SqlParameter("Designated", getPayroll.Designated ?? (object)DBNull.Value)
                                                  );

                                    //Entities db = new Entities();

                                    //Get Form A Id
                                    //int FormAId = db.Database.SqlQuery<int>("usp_GetFormAId @TokenId",
                                    //new SqlParameter("TokenId", empMaster.EmpID)).FirstOrDefault();                                      

                                    EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                                    new SqlParameter("mailer", "FormACreated")
                                    ).FirstOrDefault();

                                    AllEmailsFormAUrl list = db.Database.SqlQuery<AllEmailsFormAUrl>("USP_FormATransferMail @TokenId",
                                    new SqlParameter("TokenId", getPayroll.EmpCode)).FirstOrDefault();
                                    //List<AllEmails> list = new List<AllEmails>();

                                    //int emailcount = list.Count;
                                    int successful = 0;
                                    int failed = 0;

                                    if (list != null)
                                    {

                                        string str = ConfigurationManager.AppSettings["FormAUrl"] + list.FormAID.ToString();

                                        bool emailsent = Mailer.SendEmailAll(list.EmpID, list.EmployeeName, list.OfficialEmailId, data.EmailSubject, data.EmailContent.Replace("_Link_", str).Replace("_NAME_", list.EmployeeName), data.Attachment, "FormACreated");
                                        if (emailsent)
                                        {
                                            //Console.WriteLine("Email sent to '" + list[i].OfficialEmailId + "' successfully.");

                                            db.Database.ExecuteSqlCommand("USP_FormAUpdateMailURL @FormAID", new SqlParameter("FormAID", list.FormAID));

                                            successful++;
                                        }
                                        else
                                        {
                                            //Console.WriteLine("Email sending to '" + list[i].OfficialEmailId + "' failed.");
                                            failed++;
                                        }
                                        //}

                                    }

                                }

                                empMaster.Designated = getPayroll.Designated;
                                empMaster.OnProject = getPayroll.OnProject;
                                empMaster.ResidentialStatus = getPayroll.ResidentialStatus;
                                //empMaster.ResidentialStatusValue = getPayroll.ResidentialStatusValue;
                                empMaster.FinancialInstID = getPayroll.FinancialInstID;
                                empMaster.BankAccTypeID = getPayroll.BankAccTypeID;
                                empMaster.PhoneNo = getPayroll.PhoneNo;
                                empMaster.PermanentAddress = getPayroll.PermanentAddress;
                                empMaster.CommunicationAddress = getPayroll.CommunicationAddress;
                                empMaster.PermanentPincode = getPayroll.PermanentPincode == string.Empty ? (int?)null : Convert.ToInt32(getPayroll.PermanentPincode);
                                empMaster.CommunicationPincode = getPayroll.CommunicationPincode == string.Empty ? (int?)null : Convert.ToInt32(getPayroll.CommunicationPincode);
                                empMaster.CommunicationFlag = getPayroll.CommunicationFlag;
                                empMaster.SpouseForeignZipCode = getPayroll.SpouseForeignZipcode == string.Empty ? (int?)null : Convert.ToInt32(getPayroll.SpouseForeignZipcode);
                                empMaster.EmailID = getPayroll.EmailID;
                                empMaster.OfficialEmailID = getPayroll.OfficialEmailID;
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
                                empMaster.AadharNo = getPayroll.AadharNo;
                                empMaster.BackoutterminationNo = getPayroll.BackoutterminationNo;
                                empMaster.BackoutterminationFlag = getPayroll.BackoutterminationFlag;

                                empMaster.Entity = getPayroll.Entity == 0 ? null : getPayroll.Entity;
                                //empMaster.ConfirmationStatus = getPayroll.ConfirmationStatus;
                                //  empMaster.ConfirmationDate = getPayroll.ConfirmationDate;
                                //empMaster.CountryDeputedTo = getPayroll.CountryDeputedTo;
                                empMaster.CostCenter = getPayroll.CostCenter;
                                // empMaster.NameDPRecord = getPayroll.NameDPRecord;
                                empMaster.CreatedDate = DateTime.Now;
                                empMaster.CreatedBy = 1;
                                empMaster.ModifiedBy = 1;
                                empMaster.ModifiedDate = DateTime.Now;
                                if (getPayroll.IsMMEmployee != null)
                                    empMaster.IsM_MEmployee = getPayroll.IsMMEmployee;

                                //Role mapping
                                int Id = empMaster.Id;
                                var roled = db.RoleMappings.Where(z => z.EmpID == Id).FirstOrDefault();
                                if (roled != null)
                                {
                                    if (roled.RoleID == 2 || roled.RoleID == 1 || roled.RoleID == 4 || roled.RoleID == 5 || roled.RoleID == 6 || roled.RoleID == 7 || roled.RoleID == 8 || roled.RoleID == 9 || roled.RoleID == 10)
                                    {
                                        //if (getPayroll.dematAcc != null)
                                        if (getPayroll.dematAcc != null && getPayroll.dematAcc.AccountStatusUpdated == true)
                                        {
                                            //Demat Account  
                                            var p = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.DematID == dd.ID && dm.TokenID == getPayroll.EmpCode && dm.IsActive == true) select new { dd.ConfirmationDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.IsActive, dm.ID }).ToList();

                                            List<DematAccountMapping> dtm = new List<DematAccountMapping>();

                                            if (p != null)
                                            {
                                                foreach (var entry in p)
                                                {
                                                    if (entry.Status == null)
                                                    {
                                                        var entryMapping = db.DematAccountMappings.Where(x => x.ID == entry.ID).SingleOrDefault();
                                                        if (entryMapping != null)
                                                        {
                                                            entryMapping.IsActive = false;
                                                            db.SaveChanges();
                                                        }
                                                    }
                                                }
                                            }

                                            DematAccountDetail dematD = new DematAccountDetail();
                                            dematD.AccountNo = getPayroll.dematAcc.AccountNo;
                                            dematD.ClientID = getPayroll.dematAcc.ClientID;
                                            dematD.ConfirmationDate = getPayroll.dematAcc.ConfirmationDate;
                                            dematD.ConfirmationStatus = getPayroll.dematAcc.ConfirmationStatus;
                                            dematD.CreatedBy = 1;
                                            dematD.CreatedDate = DateTime.Now;
                                            dematD.DematAccountType = getPayroll.dematAcc.DematAccountType;
                                            dematD.DepositoryID = getPayroll.dematAcc.DepositoryID;
                                            dematD.DepositoryParticipantsName = getPayroll.dematAcc.DepositoryParticipantName;
                                            dematD.DPIDNo = getPayroll.dematAcc.DPIDNo;

                                            string file = DematUploads + getPayroll.dematAcc.UploadFile;
                                            if (File.Exists(file))
                                            {
                                                System.IO.Directory.Move(file, DematUploads + "DematUploads\\" + getPayroll.dematAcc.UploadFile);
                                            }

                                            //HttpResponseMessage result = null;
                                            //var httpRequest = HttpContext.Current.Request;
                                            //if (httpRequest.Files.Count > 0)
                                            //{
                                            //    var docfiles = new List<string>();
                                            //    foreach (string file in httpRequest.Files)
                                            //    {
                                            //        var postedFile = httpRequest.Files[file];
                                            //        var filePath = HttpContext.Current.Server.MapPath("~/" + postedFile.FileName);
                                            //        postedFile.SaveAs(filePath);
                                            //        docfiles.Add(filePath);

                                            //    }
                                            //}
                                            dematD.UploadFile = getPayroll.dematAcc.UploadFile;
                                            db.DematAccountDetails.Add(dematD);
                                            db.SaveChanges();
                                            int IDm = dematD.ID;

                                            DematAccountMapping damm = new DematAccountMapping();
                                            damm.DematID = IDm;
                                            damm.Status = null;
                                            damm.TokenID = getPayroll.EmpCode;
                                            damm.IsActive = true;
                                            damm.CreatedBy = 1;
                                            damm.CreatedDate = DateTime.Now;
                                            damm.ModifiedBy = 1;
                                            damm.ModifiedDate = DateTime.Now;
                                            db.DematAccountMappings.Add(damm);

                                            db.SaveChanges();

                                        }
                                    }
                                    else if (roled.RoleID == 3)
                                    {
                                        //if (getPayroll.dematAcc != null)
                                        if (getPayroll.dematAcc != null && getPayroll.dematAcc.AccountStatusUpdated == true)
                                        {
                                            //Demat Account  
                                            var p = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.DematID == dd.ID && dm.TokenID == getPayroll.EmpCode && dm.IsActive == true) select new { dd.ConfirmationDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.IsActive, dm.ID }).ToList();

                                            List<DematAccountMapping> dtm = new List<DematAccountMapping>();

                                            if (p != null)
                                            {
                                                foreach (var entry in p)
                                                {
                                                    //if (entry.Status == null)
                                                    //{
                                                    var entryMapping = db.DematAccountMappings.Where(x => x.ID == entry.ID).SingleOrDefault();
                                                    if (entryMapping != null)
                                                    {
                                                        entryMapping.IsActive = false;
                                                        db.SaveChanges();
                                                    }
                                                    //}
                                                }

                                            }

                                            DematAccountDetail dematD = new DematAccountDetail();
                                            dematD.AccountNo = getPayroll.dematAcc.AccountNo;
                                            dematD.ClientID = getPayroll.dematAcc.ClientID;
                                            dematD.ConfirmationDate = getPayroll.dematAcc.ConfirmationDate;
                                            dematD.ConfirmationStatus = getPayroll.dematAcc.ConfirmationStatus;
                                            dematD.CreatedBy = 1;
                                            dematD.CreatedDate = DateTime.Now;
                                            dematD.DematAccountType = getPayroll.dematAcc.DematAccountType;
                                            dematD.DepositoryID = getPayroll.dematAcc.DepositoryID;
                                            dematD.DepositoryParticipantsName = getPayroll.dematAcc.DepositoryParticipantName;
                                            dematD.DPIDNo = getPayroll.dematAcc.DPIDNo;

                                            string file = DematUploads + getPayroll.dematAcc.UploadFile;
                                            if (File.Exists(file))
                                            {
                                                System.IO.Directory.Move(file, DematUploads + "DematUploads\\" + getPayroll.dematAcc.UploadFile);
                                            }

                                            //HttpResponseMessage result = null;
                                            //var httpRequest = HttpContext.Current.Request;
                                            //if (httpRequest.Files.Count > 0)
                                            //{
                                            //    var docfiles = new List<string>();
                                            //    foreach (string file in httpRequest.Files)
                                            //    {
                                            //        var postedFile = httpRequest.Files[file];
                                            //        var filePath = HttpContext.Current.Server.MapPath("~/" + postedFile.FileName);
                                            //        postedFile.SaveAs(filePath);
                                            //        docfiles.Add(filePath);

                                            //    }
                                            //}
                                            dematD.UploadFile = getPayroll.dematAcc.UploadFile;
                                            db.DematAccountDetails.Add(dematD);
                                            db.SaveChanges();
                                            int IDm = dematD.ID;

                                            DematAccountMapping damm = new DematAccountMapping();
                                            damm.DematID = IDm;
                                            damm.Status = true;
                                            damm.TokenID = getPayroll.EmpCode;
                                            damm.IsActive = true;
                                            damm.CreatedBy = 1;
                                            damm.CreatedDate = DateTime.Now;
                                            damm.ModifiedBy = 1;
                                            damm.ModifiedDate = DateTime.Now;
                                            db.DematAccountMappings.Add(damm);

                                            db.SaveChanges();

                                        }
                                    }
                                }


                                //approval
                                var role = db.RoleMappings.Where(z => z.EmpID == Id).FirstOrDefault();
                                if (role != null)
                                {
                                    if (role.RoleID == 2)
                                    {
                                        empMaster.Approval = "P";

                                    }
                                    else
                                    {
                                        empMaster.Approval = "A";
                                    }
                                }
                                else
                                {
                                    empMaster.Approval = "P";
                                }
                                db.SaveChanges();

                                //var employeecode = int.Parse(getPayroll.EmpCode);
                                // var nominee = db.EmployeeNominationDetails.Where(e => e.IsActive == true && e.EmployeeID == getPayroll.EmpCode).ToList();
                                UserMOSMapping userMOSMapping = db.UserMOSMappings.FirstOrDefault(i => i.UserId == Id);// && i.IsActive==true);
                                if (userMOSMapping != null)
                                {
                                    userMOSMapping.MOSId = getPayroll.seprationID;
                                    //userMOSMapping.UserId = employeecode;
                                    db.SaveChanges();
                                }


                                //using (esopdbEntities db = new esopdbEntities())
                                //{
                                //    db.UserMOSMappings.Where(x => x.UserId != Id).ToList().ForEach(x =>
                                //   {
                                //       x.IsActive = false;
                                //   });
                                //    db.SaveChanges();
                                //}




                                //nominee
                                var nominee = db.EmployeeNominationDetails.Where(e => e.IsActive == true && e.EmployeeID == getPayroll.EmpCode).ToList();
                                List<EmployeeNominationDetail> nomination = new List<EmployeeNominationDetail>();
                                if (nominee.Count() != 0)
                                {
                                    //get existing mapped nominees
                                    List<int> nids = new List<int>();
                                    nids = db.EmployeeNominationDetails.Where(r => r.EmployeeID == getPayroll.EmpCode && r.IsActive == true).Select(x => x.ID).ToList();
                                    List<int?> newnom = new List<int?>();
                                    newnom = getPayroll.nominees.Where(x => x.NomineeId != null).Select(x => x.NomineeId).ToList();
                                    foreach (int item in nids)
                                    {
                                        if (newnom.Contains(item))
                                        {
                                            Nominee updateNominee = getPayroll.nominees.Where(x => x.NomineeId == item).FirstOrDefault();
                                            EmployeeNominationDetail existingnominee = db.EmployeeNominationDetails.Where(r => r.ID == item).FirstOrDefault();
                                            existingnominee.NomineeName = updateNominee.NomineeName;
                                            existingnominee.NomineeAccountNumber = updateNominee.NomineeAccNo;
                                            existingnominee.NomineeDOB = updateNominee.NomineeDOB;
                                            existingnominee.NomineeEmailID = updateNominee.NomineeEmail;
                                            existingnominee.NomineeMobileNo = updateNominee.NomineeMobile;
                                            existingnominee.NomineeNationality = updateNominee.NomineeNationality;
                                            existingnominee.NomineePAN = updateNominee.NomineePAN;
                                            existingnominee.PercentageOfShare = updateNominee.PercentageOfShare;
                                            existingnominee.NomineeRelation = updateNominee.RelationWithEmployee;
                                            existingnominee.NomineeAddress = updateNominee.NomineeAddress;
                                            existingnominee.NomineeCountry = updateNominee.NomineeCountry;
                                            existingnominee.MinorFlag = updateNominee.MinorFlag;
                                            existingnominee.GuardianName = updateNominee.GuardianName;
                                            existingnominee.GuardianPAN = updateNominee.GuardianPAN;
                                            existingnominee.GuardianAadhar = updateNominee.GuardianAadhar;
                                            existingnominee.CreatedBy = 1;
                                            existingnominee.ModifiedBY = 1;
                                            existingnominee.CreatedDate = DateTime.Now;
                                            existingnominee.ModifiedDate = DateTime.Now;
                                            existingnominee.IsActive = true;
                                            existingnominee.IsPrimary = updateNominee.IsPrimary;
                                            db.SaveChanges();
                                            if (updateNominee.GrantList != null)
                                            {
                                                foreach (NominationGrantList grant in updateNominee.GrantList)
                                                {
                                                    if (grant.IsChanged == true)
                                                    {
                                                        //Added by Shannan, for nominee grant mapping
                                                        db.Database.ExecuteSqlCommand(
                                                      "usp_ResetNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId",
                                                      new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                                      new SqlParameter("NomineeId", existingnominee.ID),
                                                       new SqlParameter("SchemeId", grant.SchemeId)
                                                      );
                                                    }
                                                }
                                            }


                                            if (updateNominee.GrantList != null)
                                            {
                                                foreach (NominationGrantList grant in updateNominee.GrantList)
                                                {
                                                    if (grant.IsMapped == true && grant.IsChanged == true)
                                                    {
                                                        db.Database.ExecuteSqlCommand(
                                          "usp_AddNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId, @PercentMapped, @Status",
                                          new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                          new SqlParameter("NomineeId", existingnominee.ID),
                                          new SqlParameter("SchemeId", grant.SchemeId),
                                          new SqlParameter("PercentMapped", grant.PercentMapped),
                                          new SqlParameter("Status", grant.Status)
                                          );
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            EmployeeNominationDetail existingnominee = db.EmployeeNominationDetails.Where(r => r.ID == item).FirstOrDefault();
                                            //List<EmployeeNominationDetail> en = new List<EmployeeNominationDetail>();
                                            //en = db.EmployeeNominationDetails.Where(r => r.EmployeeID == getPayroll.EmpCode).ToList();
                                            db.EmployeeNominationDetails.Remove(existingnominee);
                                            db.SaveChanges();
                                            db.Database.ExecuteSqlCommand(
                                                      "usp_ResetNominations @TokenNumber, @NomineeId",
                                                      new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                                      new SqlParameter("NomineeId", existingnominee.ID)
                                                      );

                                        }
                                    }
                                    //Delete previous nominee



                                    // add nominee
                                    foreach (var n in getPayroll.nominees)
                                    {
                                        if (n.NomineeId == null)
                                        {
                                            EmployeeNominationDetail end = new EmployeeNominationDetail()
                                            {
                                                EmployeeID = getPayroll.EmpCode,
                                                NomineeName = n.NomineeName,
                                                NomineeAccountNumber = n.NomineeAccNo,
                                                NomineeDOB = n.NomineeDOB,
                                                NomineeEmailID = n.NomineeEmail,
                                                NomineeMobileNo = n.NomineeMobile,
                                                NomineeNationality = n.NomineeNationality,
                                                NomineePAN = n.NomineePAN,
                                                PercentageOfShare = n.PercentageOfShare,
                                                NomineeRelation = n.RelationWithEmployee,
                                                NomineeAddress = n.NomineeAddress,
                                                NomineeCountry = n.NomineeCountry,
                                                MinorFlag = n.MinorFlag,
                                                GuardianName = n.GuardianName,
                                                GuardianPAN = n.GuardianPAN,
                                                GuardianAadhar = n.GuardianAadhar,
                                                CreatedBy = 1,
                                                ModifiedBY = 1,
                                                CreatedDate = DateTime.Now,
                                                ModifiedDate = DateTime.Now,
                                                IsActive = true,
                                                IsPrimary = n.IsPrimary
                                            };
                                            db.EmployeeNominationDetails.Add(end);
                                            db.SaveChanges();

                                            if (n.GrantList != null)
                                            {
                                                foreach (NominationGrantList grant in n.GrantList)
                                                {
                                                    if (grant.IsMapped == true && grant.IsChanged == true)
                                                    {
                                                        db.Database.ExecuteSqlCommand(
                                          "usp_AddNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId, @PercentMapped, @Status",
                                          new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                          new SqlParameter("NomineeId", end.ID),
                                          new SqlParameter("SchemeId", grant.SchemeId),
                                          new SqlParameter("PercentMapped", grant.PercentMapped),
                                          new SqlParameter("Status", grant.Status)
                                          );
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    foreach (var n in getPayroll.nominees)
                                    {
                                        EmployeeNominationDetail end = new EmployeeNominationDetail()
                                        {
                                            EmployeeID = getPayroll.EmpCode,
                                            NomineeName = n.NomineeName,
                                            NomineeAccountNumber = n.NomineeAccNo,
                                            NomineeDOB = n.NomineeDOB,
                                            NomineeEmailID = n.NomineeEmail,
                                            NomineeMobileNo = n.NomineeMobile,
                                            NomineeNationality = n.NomineeNationality,
                                            NomineePAN = n.NomineePAN,
                                            PercentageOfShare = n.PercentageOfShare,
                                            NomineeRelation = n.RelationWithEmployee,
                                            NomineeAddress = n.NomineeAddress,
                                            NomineeCountry = n.NomineeCountry,
                                            MinorFlag = n.MinorFlag,
                                            GuardianName = n.GuardianName,
                                            GuardianPAN = n.GuardianPAN,
                                            GuardianAadhar = n.GuardianAadhar,
                                            CreatedBy = 1,
                                            ModifiedBY = 1,
                                            CreatedDate = DateTime.Now,
                                            ModifiedDate = DateTime.Now,
                                            IsActive = true,
                                            IsPrimary = n.IsPrimary
                                        };
                                        db.EmployeeNominationDetails.Add(end);
                                        db.SaveChanges();
                                        if (n.GrantList != null)
                                        {
                                            foreach (NominationGrantList grant in n.GrantList)
                                            {
                                                if (grant.IsMapped == true && grant.IsChanged == true)
                                                {
                                                    db.Database.ExecuteSqlCommand(
                                      "usp_AddNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId, @PercentMapped, @Status",
                                      new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                      new SqlParameter("NomineeId", end.ID),
                                      new SqlParameter("SchemeId", grant.SchemeId),
                                      new SqlParameter("PercentMapped", grant.PercentMapped),
                                      new SqlParameter("Status", grant.Status)
                                      );
                                                }
                                            }
                                        }
                                    }

                                }
                            }
                        }

                        else
                        {
                            EmployeeMaster empMaster1 = new EmployeeMaster();
                            empMaster1.EmpID = getPayroll.EmpCode;
                            empMaster1.Grade = getPayroll.Grade;
                            empMaster1.Designation = getPayroll.Designation;
                            empMaster1.Department = getPayroll.Department;
                            empMaster1.Location = getPayroll.Location == 0 ? null : getPayroll.Location;
                            empMaster1.SBU = getPayroll.SBU;
                            empMaster1.DOJ = getPayroll.DOJ;
                            empMaster1.DOB = getPayroll.DOB;
                            empMaster1.LWD = getPayroll.LWD;
                            empMaster1.MOSeperation = getPayroll.ModeOfSeparation;
                            empMaster1.DOSeperation = getPayroll.DOSeperation;
                            //empMaster1.Status = getPayroll.Status;
                            //empMaster1.ReasonOfTerminate = getPayroll.ReasonOfTerminate;
                            empMaster1.PersonnelSubarea = getPayroll.PersonnelSubArea;
                            empMaster1.FirstName = getPayroll.FirstName;
                            empMaster1.MiddleName = getPayroll.MiddleName;
                            empMaster1.LastName = getPayroll.LastName;
                            //empMaster1.EmpName = (empMaster.FirstName ?? "" + empMaster.MiddleName ?? " " + empMaster.LastName ?? "");
                            empMaster1.EmpName = (getPayroll.FirstName ?? "" + getPayroll.MiddleName ?? " " + getPayroll.LastName ?? "");
                            empMaster1.FatherName = getPayroll.FatherName;
                            empMaster1.MaritalStatus = getPayroll.MaritalStatus;
                            empMaster1.Designated = getPayroll.Designated;
                            empMaster1.OnProject = getPayroll.OnProject;
                            empMaster1.ResidentialStatus = getPayroll.ResidentialStatus;
                            empMaster1.FinancialInstID = getPayroll.FinancialInstID;
                            empMaster1.BankAccTypeID = getPayroll.BankAccTypeID;
                            empMaster1.PhoneNo = getPayroll.PhoneNo;
                            empMaster1.PermanentAddress = getPayroll.PermanentAddress;
                            empMaster1.CommunicationAddress = getPayroll.CommunicationAddress;
                            empMaster1.PermanentPincode = getPayroll.PermanentPincode == string.Empty ? (int?)null : Convert.ToInt32(getPayroll.PermanentPincode);
                            empMaster1.CommunicationPincode = getPayroll.CommunicationPincode == string.Empty ? (int?)null : Convert.ToInt32(getPayroll.CommunicationPincode);
                            empMaster1.CommunicationFlag = getPayroll.CommunicationFlag;
                            empMaster1.SpouseForeignZipCode = getPayroll.SpouseForeignZipcode == string.Empty ? (int?)null : Convert.ToInt32(getPayroll.SpouseForeignZipcode);
                            empMaster1.EmailID = getPayroll.EmailID;
                            empMaster1.OfficialEmailID = getPayroll.OfficialEmailID;
                            empMaster1.InsiderEmp = getPayroll.InsiderEmp;
                            empMaster1.SpouseName = getPayroll.SpouseName;
                            empMaster1.SpousePAN = getPayroll.SpousePAN;
                            empMaster1.SpouseMobileNo = getPayroll.SpouseMobileNo;
                            empMaster1.AltMobile = getPayroll.AltMobile;
                            empMaster1.SpouseEmail = getPayroll.SpouseEmail;
                            empMaster1.Nationality = getPayroll.Nationality;
                            empMaster1.SpouseCountry = getPayroll.SpouseCountry;
                            empMaster1.SpouseForeignAddress = getPayroll.SpouseForeignAddress;
                            empMaster1.PANno = getPayroll.PANno;
                            empMaster1.AadharNo = getPayroll.AadharNo;
                            empMaster1.BackoutterminationNo = getPayroll.BackoutterminationNo;
                            empMaster1.BackoutterminationFlag = getPayroll.BackoutterminationFlag;

                            empMaster1.Entity = getPayroll.Entity == 0 ? null : getPayroll.Entity;
                            empMaster1.CostCenter = getPayroll.CostCenter;
                            empMaster1.CreatedDate = DateTime.Now;
                            empMaster1.CreatedBy = 1;
                            empMaster1.ModifiedBy = 1;
                            empMaster1.IsActive = true;
                            empMaster1.ModifiedDate = DateTime.Now;
                            if (getPayroll.IsMMEmployee != null)
                                empMaster1.IsM_MEmployee = getPayroll.IsMMEmployee;
                            empMaster1.Approval = "P";

                            db.EmployeeMasters.Add(empMaster1);
                            db.SaveChanges();
                            //Role mapping
                            int Id = empMaster1.Id;

                            if (Id != 0)
                            {
                                RoleMapping rm = new RoleMapping();
                                rm.EmpID = Id;
                                rm.RoleID = 2;
                                rm.CreatedBy = 1;
                                rm.CreatedDate = DateTime.Now;
                                rm.IsActive = true;
                                rm.ModifiedBy = 1;
                                rm.ModifiedDate = DateTime.Now;

                                db.RoleMappings.Add(rm);
                                db.SaveChanges();
                                var roled = db.RoleMappings.Where(z => z.EmpID == Id).SingleOrDefault();
                                if (roled != null)
                                {
                                    if (roled.RoleID == 2 || roled.RoleID == 1 || roled.RoleID == 4 || roled.RoleID == 5 || roled.RoleID == 6 || roled.RoleID == 7 || roled.RoleID == 8 || roled.RoleID == 9 || roled.RoleID == 10)
                                    {
                                        //if (getPayroll.dematAcc != null)
                                        if (getPayroll.dematAcc != null && getPayroll.dematAcc.AccountStatusUpdated == true)
                                        {
                                            //Demat Account  
                                            var p = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.DematID == dd.ID && dm.TokenID == getPayroll.EmpCode && dm.IsActive == true) select new { dd.ConfirmationDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.IsActive, dm.ID }).ToList();

                                            List<DematAccountMapping> dtm = new List<DematAccountMapping>();

                                            if (p != null)
                                            {
                                                foreach (var entry in p)
                                                {
                                                    if (entry.Status == null)
                                                    {
                                                        var entryMapping = db.DematAccountMappings.Where(x => x.ID == entry.ID).SingleOrDefault();
                                                        if (entryMapping != null)
                                                        {
                                                            entryMapping.IsActive = false;
                                                            db.SaveChanges();
                                                        }
                                                    }
                                                }

                                            }

                                            DematAccountDetail dematD = new DematAccountDetail();
                                            dematD.AccountNo = getPayroll.dematAcc.AccountNo;
                                            dematD.ClientID = getPayroll.dematAcc.ClientID;
                                            dematD.ConfirmationDate = getPayroll.dematAcc.ConfirmationDate;
                                            dematD.ConfirmationStatus = getPayroll.dematAcc.ConfirmationStatus;
                                            dematD.CreatedBy = 1;
                                            dematD.CreatedDate = DateTime.Now;
                                            dematD.DematAccountType = getPayroll.dematAcc.DematAccountType;
                                            dematD.DepositoryID = getPayroll.dematAcc.DepositoryID;
                                            dematD.DepositoryParticipantsName = getPayroll.dematAcc.DepositoryParticipantName;
                                            dematD.DPIDNo = getPayroll.dematAcc.DPIDNo;

                                            string file = DematUploads + getPayroll.dematAcc.UploadFile;
                                            if (File.Exists(file))
                                            {
                                                System.IO.Directory.Move(file, DematUploads + getPayroll.dematAcc.UploadFile);
                                            }

                                            //HttpResponseMessage result = null;
                                            //var httpRequest = HttpContext.Current.Request;
                                            //if (httpRequest.Files.Count > 0)
                                            //{
                                            //    var docfiles = new List<string>();
                                            //    foreach (string file in httpRequest.Files)
                                            //    {
                                            //        var postedFile = httpRequest.Files[file];
                                            //        var filePath = HttpContext.Current.Server.MapPath("~/" + postedFile.FileName);
                                            //        postedFile.SaveAs(filePath);
                                            //        docfiles.Add(filePath);

                                            //    }
                                            //}
                                            dematD.UploadFile = getPayroll.dematAcc.UploadFile;
                                            db.DematAccountDetails.Add(dematD);
                                            db.SaveChanges();
                                            int IDm = dematD.ID;


                                            DematAccountMapping damm = new DematAccountMapping();
                                            damm.DematID = IDm;
                                            damm.Status = null;
                                            damm.TokenID = getPayroll.EmpCode;
                                            damm.IsActive = true;
                                            damm.CreatedBy = 1;
                                            damm.CreatedDate = DateTime.Now;
                                            damm.ModifiedBy = 1;
                                            damm.ModifiedDate = DateTime.Now;
                                            db.DematAccountMappings.Add(damm);

                                            db.SaveChanges();

                                        }
                                    }
                                    else if (roled.RoleID == 3)
                                    {
                                        //if (getPayroll.dematAcc != null)
                                        if (getPayroll.dematAcc != null && getPayroll.dematAcc.AccountStatusUpdated == true)
                                        {
                                            //Demat Account  
                                            var p = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.DematID == dd.ID && dm.TokenID == getPayroll.EmpCode && dm.IsActive == true) select new { dd.ConfirmationDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.IsActive, dm.ID }).ToList();

                                            List<DematAccountMapping> dtm = new List<DematAccountMapping>();

                                            if (p != null)
                                            {
                                                foreach (var entry in p)
                                                {
                                                    //if (entry.Status == null)
                                                    //{
                                                    var entryMapping = db.DematAccountMappings.Where(x => x.ID == entry.ID).SingleOrDefault();
                                                    if (entryMapping != null)
                                                    {
                                                        entryMapping.IsActive = false;
                                                        db.SaveChanges();
                                                    }
                                                    //}
                                                }

                                            }

                                            DematAccountDetail dematD = new DematAccountDetail();
                                            dematD.AccountNo = getPayroll.dematAcc.AccountNo;
                                            dematD.ClientID = getPayroll.dematAcc.ClientID;
                                            dematD.ConfirmationDate = getPayroll.dematAcc.ConfirmationDate;
                                            dematD.ConfirmationStatus = getPayroll.dematAcc.ConfirmationStatus;
                                            dematD.CreatedBy = 1;
                                            dematD.CreatedDate = DateTime.Now;
                                            dematD.DematAccountType = getPayroll.dematAcc.DematAccountType;
                                            dematD.DepositoryID = getPayroll.dematAcc.DepositoryID;
                                            dematD.DepositoryParticipantsName = getPayroll.dematAcc.DepositoryParticipantName;
                                            dematD.DPIDNo = getPayroll.dematAcc.DPIDNo;

                                            string file = DematUploads + getPayroll.dematAcc.UploadFile;
                                            if (File.Exists(file))
                                            {
                                                System.IO.Directory.Move(file, DematUploads + "DematUploads\\" + getPayroll.dematAcc.UploadFile);
                                            }

                                            //HttpResponseMessage result = null;
                                            //var httpRequest = HttpContext.Current.Request;
                                            //if (httpRequest.Files.Count > 0)
                                            //{
                                            //    var docfiles = new List<string>();
                                            //    foreach (string file in httpRequest.Files)
                                            //    {
                                            //        var postedFile = httpRequest.Files[file];
                                            //        var filePath = HttpContext.Current.Server.MapPath("~/" + postedFile.FileName);
                                            //        postedFile.SaveAs(filePath);
                                            //        docfiles.Add(filePath);

                                            //    }
                                            //}
                                            dematD.UploadFile = getPayroll.dematAcc.UploadFile;
                                            db.DematAccountDetails.Add(dematD);
                                            db.SaveChanges();
                                            int IDm = dematD.ID;

                                            DematAccountMapping damm = new DematAccountMapping();
                                            damm.DematID = IDm;
                                            damm.Status = true;
                                            damm.TokenID = getPayroll.EmpCode;
                                            damm.IsActive = true;
                                            damm.CreatedBy = 1;
                                            damm.CreatedDate = DateTime.Now;
                                            damm.ModifiedBy = 1;
                                            damm.ModifiedDate = DateTime.Now;
                                            db.DematAccountMappings.Add(damm);

                                            db.SaveChanges();

                                        }
                                    }
                                }



                                //approval
                                var role = db.RoleMappings.Where(z => z.EmpID == Id).SingleOrDefault();
                                if (role != null)
                                {
                                    if (role.RoleID == 2)
                                    {
                                        empMaster1.Approval = "P";

                                    }
                                    else
                                    {
                                        empMaster1.Approval = "A";
                                    }
                                }

                                db.SaveChanges();


                                //var employeecode = int.Parse(getPayroll.EmpCode);
                                // var nominee = db.EmployeeNominationDetails.Where(e => e.IsActive == true && e.EmployeeID == getPayroll.EmpCode).ToList();
                                UserMOSMapping userMOSMapping = db.UserMOSMappings.FirstOrDefault(i => i.UserId == Id);// && i.IsActive==true);
                                if (userMOSMapping != null)
                                {
                                    userMOSMapping.MOSId = getPayroll.seprationID;
                                    //userMOSMapping.UserId = employeecode;
                                    db.SaveChanges();
                                }
                                //else {
                                //    userMOSMapping.MOSId = getPayroll.seprationID;
                                //    userMOSMapping.UserId = Id;
                                //    userMOSMapping.IsActive = true;
                                //    userMOSMapping.CreatedDate = DateTime.Now;
                                //    userMOSMapping.CreatedBy = Id;
                                //    db.UserMOSMappings.Add(userMOSMapping);
                                //     db.SaveChanges();
                                //}


                                //using (esopdbEntities db = new esopdbEntities())
                                //{
                                //    db.UserMOSMappings.Where(x => x.UserId != Id).ToList().ForEach(x =>
                                //    {
                                //        x.IsActive = false;
                                //    });
                                //    db.SaveChanges();
                                //}






                                //nominee
                                var nominee = db.EmployeeNominationDetails.Where(e => e.IsActive == true && e.EmployeeID == getPayroll.EmpCode).ToList();
                                List<EmployeeNominationDetail> nomination = new List<EmployeeNominationDetail>();
                                if (nominee.Count() != 0)
                                {
                                    //get existing mapped nominees
                                    List<int> nids = new List<int>();
                                    nids = db.EmployeeNominationDetails.Where(r => r.EmployeeID == getPayroll.EmpCode && r.IsActive==true).Select(x => x.ID).ToList();
                                    List<int?> newnom = new List<int?>();
                                    newnom = getPayroll.nominees.Where(x => x.NomineeId != null).Select(x => x.NomineeId).ToList();
                                    foreach (int item in nids)
                                    {
                                        if (newnom.Contains(item))
                                        {
                                            Nominee updateNominee = getPayroll.nominees.Where(x => x.NomineeId == item).FirstOrDefault();
                                            EmployeeNominationDetail existingnominee = db.EmployeeNominationDetails.Where(r => r.ID == item).FirstOrDefault();
                                            existingnominee.NomineeName = updateNominee.NomineeName;
                                            existingnominee.NomineeAccountNumber = updateNominee.NomineeAccNo;
                                            existingnominee.NomineeDOB = updateNominee.NomineeDOB;
                                            existingnominee.NomineeEmailID = updateNominee.NomineeEmail;
                                            existingnominee.NomineeMobileNo = updateNominee.NomineeMobile;
                                            existingnominee.NomineeNationality = updateNominee.NomineeNationality;
                                            existingnominee.NomineePAN = updateNominee.NomineePAN;
                                            existingnominee.PercentageOfShare = updateNominee.PercentageOfShare;
                                            existingnominee.NomineeRelation = updateNominee.RelationWithEmployee;
                                            existingnominee.NomineeAddress = updateNominee.NomineeAddress;
                                            existingnominee.NomineeCountry = updateNominee.NomineeCountry;
                                            existingnominee.MinorFlag = updateNominee.MinorFlag;
                                            existingnominee.GuardianName = updateNominee.GuardianName;
                                            existingnominee.GuardianPAN = updateNominee.GuardianPAN;
                                            existingnominee.GuardianAadhar = updateNominee.GuardianAadhar;
                                            existingnominee.CreatedBy = 1;
                                            existingnominee.ModifiedBY = 1;
                                            existingnominee.CreatedDate = DateTime.Now;
                                            existingnominee.ModifiedDate = DateTime.Now;
                                            existingnominee.IsActive = true;
                                            existingnominee.IsPrimary = updateNominee.IsPrimary;
                                            db.SaveChanges();
                                            if (updateNominee.GrantList != null)
                                            {
                                                foreach (NominationGrantList grant in updateNominee.GrantList)
                                                {
                                                    if (grant.IsChanged == true)
                                                    {
                                                        //Added by Shannan, for nominee grant mapping
                                                        db.Database.ExecuteSqlCommand(
                                                      "usp_ResetNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId",
                                                      new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                                      new SqlParameter("NomineeId", existingnominee.ID),
                                                       new SqlParameter("SchemeId", grant.SchemeId)
                                                      );
                                                    }
                                                }
                                            }


                                            if (updateNominee.GrantList != null)
                                            {
                                                foreach (NominationGrantList grant in updateNominee.GrantList)
                                                {
                                                    if (grant.IsMapped == true && grant.IsChanged == true)
                                                    {
                                                        db.Database.ExecuteSqlCommand(
                                          "usp_AddNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId, @PercentMapped, @Status",
                                          new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                          new SqlParameter("NomineeId", existingnominee.ID),
                                          new SqlParameter("SchemeId", grant.SchemeId),
                                          new SqlParameter("PercentMapped", grant.PercentMapped),
                                          new SqlParameter("Status", grant.Status)
                                          );
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            EmployeeNominationDetail existingnominee = db.EmployeeNominationDetails.Where(r => r.ID == item).FirstOrDefault();
                                            //List<EmployeeNominationDetail> en = new List<EmployeeNominationDetail>();
                                            //en = db.EmployeeNominationDetails.Where(r => r.EmployeeID == getPayroll.EmpCode).ToList();
                                            db.EmployeeNominationDetails.Remove(existingnominee);
                                            db.SaveChanges();
                                            db.Database.ExecuteSqlCommand(
                                                      "usp_ResetNominations @TokenNumber, @NomineeId",
                                                      new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                                      new SqlParameter("NomineeId", existingnominee.ID)
                                                      );

                                        }
                                    }
                                    //Delete previous nominee



                                    // add nominee
                                    foreach (var n in getPayroll.nominees)
                                    {
                                        if (n.NomineeId == null)
                                        {
                                            EmployeeNominationDetail end = new EmployeeNominationDetail()
                                            {
                                                EmployeeID = getPayroll.EmpCode,
                                                NomineeName = n.NomineeName,
                                                NomineeAccountNumber = n.NomineeAccNo,
                                                NomineeDOB = n.NomineeDOB,
                                                NomineeEmailID = n.NomineeEmail,
                                                NomineeMobileNo = n.NomineeMobile,
                                                NomineeNationality = n.NomineeNationality,
                                                NomineePAN = n.NomineePAN,
                                                PercentageOfShare = n.PercentageOfShare,
                                                NomineeRelation = n.RelationWithEmployee,
                                                NomineeAddress = n.NomineeAddress,
                                                NomineeCountry = n.NomineeCountry,
                                                MinorFlag = n.MinorFlag,
                                                GuardianName = n.GuardianName,
                                                GuardianPAN = n.GuardianPAN,
                                                GuardianAadhar = n.GuardianAadhar,
                                                CreatedBy = 1,
                                                ModifiedBY = 1,
                                                CreatedDate = DateTime.Now,
                                                ModifiedDate = DateTime.Now,
                                                IsActive = true,
                                                IsPrimary = n.IsPrimary
                                            };
                                            db.EmployeeNominationDetails.Add(end);
                                            db.SaveChanges();

                                            if (n.GrantList != null)
                                            {
                                                foreach (NominationGrantList grant in n.GrantList)
                                                {
                                                    if (grant.IsMapped == true && grant.IsChanged == true)
                                                    {
                                                        db.Database.ExecuteSqlCommand(
                                          "usp_AddNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId, @PercentMapped, @Status",
                                          new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                          new SqlParameter("NomineeId", end.ID),
                                          new SqlParameter("SchemeId", grant.SchemeId),
                                          new SqlParameter("PercentMapped", grant.PercentMapped),
                                          new SqlParameter("Status", grant.Status)
                                          );
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    foreach (var n in getPayroll.nominees)
                                    {
                                        EmployeeNominationDetail end = new EmployeeNominationDetail()
                                        {
                                            EmployeeID = getPayroll.EmpCode,
                                            NomineeName = n.NomineeName,
                                            NomineeAccountNumber = n.NomineeAccNo,
                                            NomineeDOB = n.NomineeDOB,
                                            NomineeEmailID = n.NomineeEmail,
                                            NomineeMobileNo = n.NomineeMobile,
                                            NomineeNationality = n.NomineeNationality,
                                            NomineePAN = n.NomineePAN,
                                            PercentageOfShare = n.PercentageOfShare,
                                            NomineeRelation = n.RelationWithEmployee,
                                            NomineeAddress = n.NomineeAddress,
                                            NomineeCountry = n.NomineeCountry,
                                            MinorFlag = n.MinorFlag,
                                            GuardianName = n.GuardianName,
                                            GuardianPAN = n.GuardianPAN,
                                            GuardianAadhar = n.GuardianAadhar,
                                            CreatedBy = 1,
                                            ModifiedBY = 1,
                                            CreatedDate = DateTime.Now,
                                            ModifiedDate = DateTime.Now,
                                            IsActive = true,
                                            IsPrimary = n.IsPrimary
                                        };
                                        db.EmployeeNominationDetails.Add(end);
                                        db.SaveChanges();
                                        if (n.GrantList != null)
                                        {
                                            foreach (NominationGrantList grant in n.GrantList)
                                            {
                                                if (grant.IsMapped == true && grant.IsChanged == true)
                                                {
                                                    db.Database.ExecuteSqlCommand(
                                      "usp_AddNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId, @PercentMapped, @Status",
                                      new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                      new SqlParameter("NomineeId", end.ID),
                                      new SqlParameter("SchemeId", grant.SchemeId),
                                      new SqlParameter("PercentMapped", grant.PercentMapped),
                                      new SqlParameter("Status", grant.Status)
                                      );
                                                }
                                            }
                                        }
                                    }


                                }
                            }
                        }
                        if (noIns && empExists)
                        {
                            return Ok("Employee already exists!");
                        }
                        else
                        {
                            #region DPChange Alert
                            //if (getPayroll.dematAcc != null && getPayroll.dematAcc.AccountStatusUpdated == true)
                            //{if (getCurrentDP.DPIDNo != getPayroll.dematAcc.DPIDNo && getCurrentDP.DepositoryID != getPayroll.dematAcc.DepositoryID && getCurrentDP.DepositoryParticipantsName != getPayroll.dematAcc.DepositoryParticipantName)
                            if (getPayroll.Designated == true)
                            {
                                AlertResponse alertResponse = new AlertResponse();
                                AlertPreClearanceRequest apr = new AlertPreClearanceRequest();
                                apr.TokenNumber = getPayroll.EmpCode;
                                apr.Type = "DPUpdate";
                                alertResponse = SendAlertDPUpdate(apr);
                            }
                            //}
                            #endregion
                            return Ok("Employee details submitted successfuly!");
                        }
                  //  } //comment
                    //}
                    //}

                    //else
                    //{
                    //    return BadRequest();  
                    //}
                }

            }
            //catch (Exception ex)
            //{
            //    return InternalServerError(ex);
            //}
            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            {
                Exception raise = dbEx;
                foreach (var validationErrors in dbEx.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        string message = string.Format("{0}:{1}",
                            validationErrors.Entry.Entity.ToString(),
                            validationError.ErrorMessage);
                        // raise a new exception nesting  
                        // the current instance as InnerException  
                        raise = new InvalidOperationException(message, raise);
                    }
                }
                throw raise;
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

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("GetEmployeeInfo")]
        [HttpPost]
        public IHttpActionResult GetEmployeeInfo([FromBody] EmployeeInput employeeInput)
        {
            try
            {
                using (var db = new esopdbEntities())
                {

                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[USP_GetEmployeeInfoWithBeneficiary]";// + req.year+","+ req.month+","+ req.tokenid;
                    command.CommandType = CommandType.StoredProcedure;
                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@ExerciseID";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = employeeInput.ExerciseNo;

                    command.Parameters.Add(param);

                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();

                    var employeesInfos = new List<EmployeesInfoNew>();
                    employeesInfos = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<EmployeesInfoNew>(reader).ToList();

                    reader.NextResult();
                    var schemeDetails = new List<SchemeDetailsNew>();
                    schemeDetails = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<SchemeDetailsNew>(reader).ToList();

                    reader.NextResult();
                    var exerciseMode = new List<Exercise_Perquesite_Mode>();
                    exerciseMode = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<Exercise_Perquesite_Mode>(reader).ToList();

                    reader.NextResult();
                    var beneficiaryInfo = new List<BeneficiaryInfo>();
                    beneficiaryInfo = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<BeneficiaryInfo>(reader).ToList();
                    if (beneficiaryInfo != null)
                    {
                        if (beneficiaryInfo.Count == 2)
                        {
                            employeesInfos[0].ExerciseBeneficiaryAccount = beneficiaryInfo.Where(b => b.PaymentType == "E").Select(i => i.BeneficiaryAccountName).FirstOrDefault();
                            employeesInfos[0].PrequisiteBeneficiaryAccount = beneficiaryInfo.Where(b => b.PaymentType == "P").Select(i => i.BeneficiaryAccountName).FirstOrDefault();
                            employeesInfos[0].PrequisiteBeneficiaryEntityName = beneficiaryInfo.Where(b => b.PaymentType == "P").Select(i => i.BeneficiaryEntityName).FirstOrDefault();
                            employeesInfos[0].ExerciseBeneficiaryAccountNumber = beneficiaryInfo.Where(b => b.PaymentType == "E").Select(i => i.BeneficiaryAccountNumber).FirstOrDefault();
                            employeesInfos[0].PrequisiteBeneficiaryAccountNumber = beneficiaryInfo.Where(b => b.PaymentType == "P").Select(i => i.BeneficiaryAccountNumber).FirstOrDefault();
                            employeesInfos[0].ExerciseBeneficiaryIFSCCode = beneficiaryInfo.Where(b => b.PaymentType == "E").Select(i => i.BeneficiaryIFSCCode).FirstOrDefault();
                            employeesInfos[0].PrequisiteBeneficiaryIFSCCode = beneficiaryInfo.Where(b => b.PaymentType == "P").Select(i => i.BeneficiaryIFSCCode).FirstOrDefault();
                            employeesInfos[0].ExerciseBeneficiaryMICRCode = beneficiaryInfo.Where(b => b.PaymentType == "E").Select(i => i.BeneficiaryMICRCode).FirstOrDefault();
                            employeesInfos[0].PrequisiteBeneficiaryMICRCode = beneficiaryInfo.Where(b => b.PaymentType == "P").Select(i => i.BeneficiaryMICRCode).FirstOrDefault();
                            employeesInfos[0].ExerciseBeneficiaryBankName = beneficiaryInfo.Where(b => b.PaymentType == "E").Select(i => i.BankName).FirstOrDefault();
                            employeesInfos[0].PrequisiteBeneficiaryBankName = beneficiaryInfo.Where(b => b.PaymentType == "P").Select(i => i.BankName).FirstOrDefault();
                        }
                    }

                    employeesInfos.FirstOrDefault().ListSchemes = schemeDetails;
                    employeesInfos.FirstOrDefault().List_Exercise_Perquesite_Mode = exerciseMode;

                    //var result = db.Database.SqlQuery<EmployeesInfo>("USP_GetEmployeeInfo @ExcerciseNo",
                    //new SqlParameter("ExcerciseNo", employeeInput.ExerciseNo)).ToList();
                    if (employeesInfos.Count() > 0)
                    {
                        var response = new
                        {
                            ID = 1,
                            Message = "Success",
                            ResponseData = employeesInfos,
                        };
                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            ID = 2,
                            Message = "Failed",
                            ResponseData = "",
                        };
                        return Ok(response);
                    }
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }

        }

        /*ProdDeploy
        [ActionName("GetEmployeeInfo")]
        [HttpPost]
        public IHttpActionResult GetEmployeeInfo([FromBody] EmployeeInput employeeInput)
        {
            try
            {
                using (var db = new esopdbEntities())
                {

                    var command = db.Database.Connection.CreateCommand();
                    command.CommandText = "[dbo].[USP_GetEmployeeInfoNew]";// + req.year+","+ req.month+","+ req.tokenid;
                    command.CommandType = CommandType.StoredProcedure;
                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@ExerciseID";
                    param.DbType = DbType.String;
                    param.Direction = ParameterDirection.Input;
                    param.Value = employeeInput.ExerciseNo;

                    command.Parameters.Add(param);

                    db.Database.Connection.Open();
                    var reader = command.ExecuteReader();

                    var employeesInfos = new List<EmployeesInfo>();
                    employeesInfos = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<EmployeesInfo>(reader).ToList();

                    reader.NextResult();
                    var schemeDetails = new List<SchemeDetailsNew>();
                    schemeDetails = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<SchemeDetailsNew>(reader).ToList();

                    reader.NextResult();
                    var exerciseMode = new List<Exercise_Perquesite_Mode>();
                    exerciseMode = ((IObjectContextAdapter)db)
                    .ObjectContext
                    .Translate<Exercise_Perquesite_Mode>(reader).ToList();


                    employeesInfos.FirstOrDefault().ListSchemes = schemeDetails;
                    employeesInfos.FirstOrDefault().List_Exercise_Perquesite_Mode = exerciseMode;

                    //var result = db.Database.SqlQuery<EmployeesInfo>("USP_GetEmployeeInfo @ExcerciseNo",
                    //new SqlParameter("ExcerciseNo", employeeInput.ExerciseNo)).ToList();
                    if (employeesInfos.Count() > 0)
                    {
                        var response = new
                        {
                            ID = 1,
                            Message = "Success",
                            ResponseData = employeesInfos,
                        };
                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            ID = 2,
                            Message = "Failed",
                            ResponseData = "",
                        };
                        return Ok(response);
                    }
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }

        }*/

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("GetNominationGrantList")]
        [HttpPost]
        public IHttpActionResult GetNominationGrantList([FromBody] NominationGrantRequest request)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<NominationGrantList> response = new List<NominationGrantList>();
                    response = db.Database.SqlQuery<NominationGrantList>(
                                    "usp_GetNominationGrantList @TokenNumber",
                                    new SqlParameter("TokenNumber", request.TokenNumber)
                                    ).ToList();

                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("GetNominationChangedEmployees")]
        [HttpPost]
        public IHttpActionResult GetNominationChangedEmployees()
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<NominationChangedEmployees> response = new List<NominationChangedEmployees>();
                    response = db.Database.SqlQuery<NominationChangedEmployees>(
                                    "usp_GetNominationChangedEmployees"
                                    ).ToList();

                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("GetNominationDetails")]
        [HttpPost]
        public IHttpActionResult GetNominationDetails([FromBody] NominationGrantRequest request)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<NomineeNew> nomineelist = new List<NomineeNew>();
                    var relations = db.RelationWithEmployeeMasters.Where(e1 => e1.IsActive == true).ToList();
                    var nominee = db.EmployeeNominationDetails.Where(e1 => e1.IsActive == true && e1.EmployeeID == request.TokenNumber).ToList();
                    foreach (var n in nominee)
                    {
                        var rel = relations.Where(o => o.RelationID == n.NomineeRelation).Select(x => x.Relation).FirstOrDefault();

                        List<NominationGrantList> ngl = new List<NominationGrantList>();
                        ngl = db.Database.SqlQuery<NominationGrantList>(
                                                        "usp_GetNominationGrants @NomineeId, @TokenNumber",
                                                        new SqlParameter("NomineeId", n.ID),
                                                        new SqlParameter("TokenNumber", request.TokenNumber)
                                                        ).ToList();
                        int age;
                        if (n.NomineeDOB != null)
                        {
                            DateTime dnom = n.NomineeDOB ?? DateTime.UtcNow;
                            age = DateTime.UtcNow.Subtract(dnom).Days / 365;
                        }
                        else
                        {
                            age = 0;
                        }
                        NomineeNew nom = new NomineeNew();
                        nom.ID = n.ID;
                        nom.NomineeName = n.NomineeName;
                        nom.NomineeAccNo = n.NomineeAccountNumber;
                        nom.NomineeDOB = n.NomineeDOB;
                        nom.NomineeEmail = n.NomineeEmailID;
                        nom.NomineeMobile = n.NomineeMobileNo;
                        nom.NomineeNationality = n.NomineeNationality;
                        nom.NomineePAN = n.NomineePAN;
                        nom.PercentageOfShare = n.PercentageOfShare;
                        nom.RelationWithEmployee = rel;
                        nom.NomineeAddress = n.NomineeAddress;
                        nom.NomineeCountry = n.NomineeCountry;
                        nom.GuardianName = n.GuardianName;
                        nom.GuardianAadhar = n.GuardianAadhar;
                        nom.GuardianPAN = n.GuardianPAN;
                        nom.IsPrimary = n.IsPrimary;
                        nom.MinorFlag = Convert.ToBoolean(n.MinorFlag);
                        nom.GrantList = ngl;
                        if (nom.NomineeDOB != null)
                        {
                            nom.NomineeAge = age;
                        }
                        else
                        {
                            nom.NomineeAge = null;
                        }
                        nomineelist.Add(nom);
                    }

                    return Ok(nomineelist);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }


        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("UpdateNominationStatus")]
        [HttpPost]
        public IHttpActionResult UpdateNominationStatus([FromBody] UpdateNominationStatusRequest request)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {

                    foreach (var n in request.NomineeList)
                    {
                        if (n.GrantList != null)
                        {
                            foreach (NominationGrantList grant in n.GrantList)
                            {
                                if (grant.IsChanged == true)
                                {
                                    //Added by Shannan, for nominee grant mapping
                                    db.Database.ExecuteSqlCommand(
                                  "usp_UpdateNominationStatus @TokenNumber, @NomineeId, @SchemeId, @Status",
                                  new SqlParameter("TokenNumber", request.TokenNumber),
                                  new SqlParameter("NomineeId", n.ID),
                                   new SqlParameter("SchemeId", grant.SchemeId),
                                   new SqlParameter("Status", grant.Status)
                                  );
                                }
                            }
                        }


                    }

                    return Ok("Success");
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }

        [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("GetNominationLog")]
        [HttpPost]
        public IHttpActionResult GetNominationLog([FromBody] NominationGrantRequest request)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<NominationLog> nomineelist = new List<NominationLog>();
                    nomineelist = db.Database.SqlQuery<NominationLog>(
                                                        "usp_GetNominationLog @TokenNumber",
                                                        new SqlParameter("TokenNumber", request.TokenNumber)
                                                        ).ToList();


                    return Ok(nomineelist);
                }
                catch (Exception ex)
                {
                    return InternalServerError();
                }
            }
        }


        [AllRolesAuthorization(new int[] { 1, 3, 2,4,5,6,7, 8, 9, 10, 11 })]
        [ActionName("UpdatePersonalDetails")]
        [HttpPost]
        public IHttpActionResult UpdatePersonalDetails([FromBody] EmpPersonalDetails request)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    db.Database.ExecuteSqlCommand(
                       "uspSubmitPersonalDetails @TokenNumber,@EmailID,@AltMobNo,@PAddress,@PPinCode,@CommFlag,@CAddress,@CPinCode,@MaritalStatus,@SpouseName,@SpousePan,@SpouseMob,@PhoneNo",
                           new SqlParameter("TokenNumber", request.EmpCode),
                           new SqlParameter("EmailID", (object)request.EmailID ?? DBNull.Value),
                           new SqlParameter("AltMobNo", (object)request.AltMobile ?? DBNull.Value),
                           new SqlParameter("PAddress", request.PermanentAddress),
                           new SqlParameter("PPinCode", request.PermanentPincode),
                           new SqlParameter("CommFlag", (object)request.CommunicationFlag ?? false),
                           new SqlParameter("CAddress", (object)request.CommunicationAddress ?? DBNull.Value),
                           new SqlParameter("CPinCode", (object)request.CommunicationPincode ?? DBNull.Value),
                           new SqlParameter("MaritalStatus", (object)request.MaritalStatus ?? false),
                           new SqlParameter("SpouseName", (object)request.SpouseName ?? DBNull.Value),
                           new SqlParameter("SpousePan", (object)request.SpousePAN ?? DBNull.Value),
                           new SqlParameter("SpouseMob", (object)request.SpouseMobileNo ?? DBNull.Value),
                           new SqlParameter("PhoneNo", (object)request.PhoneNo ?? DBNull.Value)
                           );


                    return Ok("Employee details submitted successfuly!");
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex);
                }
            }
        }

        [AllRolesAuthorization(new int[] { 1, 3, 2, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("UpdateDematDetails")]
        [HttpPost]
        public IHttpActionResult UpdateDematDetails([FromBody] EmpDematDetails request)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    List<DematAccountMapping> dtm = new List<DematAccountMapping>();

                    var p = (from dd in db.DematAccountDetails
                             join dm in db.DematAccountMappings on dd.ID equals dm.DematID
                             where (dm.DematID == dd.ID && dm.TokenID == request.TokenID && dm.IsActive == true)
                             select new
                             {
                                 dd.ConfirmationDate,
                                 dd.ConfirmationStatus,
                                 dd.DepositoryID,
                                 dd.DepositoryParticipantsName,
                                 dd.DPIDNo,
                                 dd.DematAccountType,
                                 dm.Status,
                                 dm.TokenID,
                                 dm.DematID,
                                 dd.AccountNo,
                                 dd.ClientID,
                                 dm.IsActive,
                                 dm.ID
                             }).ToList();



                    if (request.DematID != null )
                    {
                        // update 
                        db.Database.ExecuteSqlCommand(
                   "uspUpdateDematDetails @AccountNo,@DematAccountType,@DepositoryID,@DepositoryParticipantName,@DPIDNo, @ClientID,@ConfirmationStatus,@ConfirmationDate,@UploadFile,@TokenID,@DematID,@Status,@isActive",
                      new SqlParameter("AccountNo", (object)request.AccountNo ?? DBNull.Value),
                       new SqlParameter("DematAccountType", (object)request.DematAccountType ?? DBNull.Value),
                       new SqlParameter("DepositoryID", (object)request.DepositoryID ?? DBNull.Value),
                       new SqlParameter("DepositoryParticipantName", request.DepositoryParticipantName),
                       new SqlParameter("DPIDNo", (object)request.DPIDNo ?? DBNull.Value),
                       new SqlParameter("ClientID", (object)request.ClientID ?? DBNull.Value),
                       new SqlParameter("ConfirmationStatus", (object)request.ConfirmationStatus ?? DBNull.Value),
                       new SqlParameter("ConfirmationDate", (object)request.ConfirmationDate ?? DBNull.Value),
                       new SqlParameter("UploadFile", (object)request.UploadFile ?? DBNull.Value),
                       new SqlParameter("TokenID", request.TokenID),
                       new SqlParameter("DematID", (object)request.DematID ?? DBNull.Value),
                       new SqlParameter("Status", (object)request.Status ?? DBNull.Value),
                       new SqlParameter("isActive", (object)request.isActive ?? false));
                    }

                    else
                    {
                        DematAccountDetail dematD = new DematAccountDetail();
                        dematD.AccountNo = request.AccountNo;
                        dematD.ClientID = request.ClientID;
                        dematD.ConfirmationDate = request.ConfirmationDate;
                        dematD.ConfirmationStatus = request.ConfirmationStatus;
                        dematD.CreatedBy = 1;
                        dematD.CreatedDate = DateTime.Now;
                        dematD.DematAccountType = request.DematAccountType;
                        dematD.DepositoryID = request.DepositoryID;
                        dematD.DepositoryParticipantsName = request.DepositoryParticipantName;
                        dematD.DPIDNo = request.DPIDNo;
                        

                        string file = DematUploads + request.UploadFile;
                        if (File.Exists(file))
                        {
                            System.IO.Directory.Move(file, DematUploads + "DematUploads\\" + request.UploadFile);
                        }

                        dematD.UploadFile = request.UploadFile;
                        db.DematAccountDetails.Add(dematD);
                        db.SaveChanges();
                        int IDm = dematD.ID;

                        DematAccountMapping damm = new DematAccountMapping();
                        damm.DematID = IDm;
                        damm.Status = null;
                        damm.TokenID = request.TokenID;
                        damm.IsActive = true;
                        damm.CreatedBy = 1;
                        damm.CreatedDate = DateTime.Now;
                        damm.ModifiedBy = 1;
                        damm.ModifiedDate = DateTime.Now;
                        db.DematAccountMappings.Add(damm);

                        db.SaveChanges();
                    }





                   // if (p.Count == 0)

                   // {

                   //     DematAccountDetail dematD = new DematAccountDetail();
                   //     dematD.AccountNo = request.AccountNo;
                   //     dematD.ClientID = request.ClientID;
                   //     dematD.ConfirmationDate = request.ConfirmationDate;
                   //     dematD.ConfirmationStatus = request.ConfirmationStatus;
                   //     dematD.CreatedBy = 1;
                   //     dematD.CreatedDate = DateTime.Now;
                   //     dematD.DematAccountType = request.DematAccountType;
                   //     dematD.DepositoryID = request.DepositoryID;
                   //     dematD.DepositoryParticipantsName = request.DepositoryParticipantName;
                   //     dematD.DPIDNo = request.DPIDNo;

                   //     string file = DematUploads + request.UploadFile;
                   //     if (File.Exists(file))
                   //     {
                   //         System.IO.Directory.Move(file, DematUploads + "DematUploads\\" + request.UploadFile);
                   //     }

                   //     dematD.UploadFile = request.UploadFile;
                   //     db.DematAccountDetails.Add(dematD);
                   //     db.SaveChanges();
                   //     int IDm = dematD.ID;

                   //     DematAccountMapping damm = new DematAccountMapping();
                   //     damm.DematID = IDm;
                   //     damm.Status = null;
                   //     damm.TokenID = request.TokenID;
                   //     damm.IsActive = true;
                   //     damm.CreatedBy = 1;
                   //     damm.CreatedDate = DateTime.Now;
                   //     damm.ModifiedBy = 1;
                   //     damm.ModifiedDate = DateTime.Now;
                   //     db.DematAccountMappings.Add(damm);

                   //     db.SaveChanges();
                   // }
                   // else
                   // {
                   //     // update 
                   //     db.Database.ExecuteSqlCommand(
                   //"uspUpdateDematDetails @AccountNo,@DematAccountType,@DepositoryID,@DepositoryParticipantName,@DPIDNo, @ClientID,@ConfirmationStatus,@ConfirmationDate,@UploadFile,@TokenID,@DematID,@Status,@isActive",
                   //   new SqlParameter("AccountNo", (object)request.AccountNo ?? DBNull.Value),
                   //    new SqlParameter("DematAccountType", (object)request.DematAccountType ?? DBNull.Value),
                   //    new SqlParameter("DepositoryID", (object)request.DepositoryID ?? DBNull.Value),
                   //    new SqlParameter("DepositoryParticipantName", request.DepositoryParticipantName),
                   //    new SqlParameter("DPIDNo", (object)request.DPIDNo ?? DBNull.Value),
                   //    new SqlParameter("ClientID", (object)request.ClientID ?? DBNull.Value),
                   //    new SqlParameter("ConfirmationStatus", (object)request.ConfirmationStatus ?? DBNull.Value),
                   //    new SqlParameter("ConfirmationDate", (object)request.ConfirmationDate ?? DBNull.Value),
                   //    new SqlParameter("UploadFile", (object)request.UploadFile ?? DBNull.Value),
                   //    new SqlParameter("TokenID", request.TokenID),
                   //    new SqlParameter("DematID", (object)request.DematID ?? DBNull.Value),
                   //    new SqlParameter("Status", (object)request.Status ?? DBNull.Value),
                   //    new SqlParameter("isActive", (object)request.isActive ?? false));
                   // }


                    return Ok("Employee details submitted successfuly!");
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex);
                }
            }
        }


        [AllRolesAuthorization(new int[] { 1, 3, 2, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("SubmitNomineeDetailsBackUp18Jun2025")]
        [HttpPost]
        public IHttpActionResult SubmitNomineeDetailsBackUp18Jun2025(HttpRequestMessage requestMessage, [FromBody] UpdateEmployeeDetails getPayroll)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                else
                {
                    //IEnumerable<string> test;
                    //if (requestMessage.Headers.TryGetValues("UserName", out test))
                    //{


                    //var r_ = requestMessage.Headers.GetValues("UserName");
                    //if (!db.Database.SqlQuery<bool>(
                    //             "usp_checkUserHR @Username",
                    //             new SqlParameter("@Username", r_.ElementAt(0))
                    //             ).FirstOrDefault())
                    //{
                    //    return BadRequest();
                    //}

                    //else
                    //{
                    //var getCurrentDP = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.DematID == dd.ID && dm.TokenID == getPayroll.EmpCode && dm.IsActive == true && dm.Status == true) select new { dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.IsActive, dm.ID }).FirstOrDefault();

                    //    bool filevalidity = true;
                    string magicCheck = "";
                    //if (getPayroll.dematAcc.UploadFile != null && getPayroll.dematAcc.UploadFile != "null")
                    //{
                    //    if (getPayroll.dematAcc.UploadFile != "")
                    //    {
                    //        byte[] bytes = Convert.FromBase64String(getPayroll.dematAcc.UploadFile);
                    //        string hex = BitConverter.ToString(bytes);
                    //        magicCheck = hex.Substring(0, 35);

                    //        //if (magicCheck == "FF-D8-FF-E0-00-10-4A-46-49-46-00-01" || magicCheck.Substring(0, 8) == "FF-D8-FF" || magicCheck.Substring(0, 14) == "25-50-44-46-2D" || magicCheck.Substring(0, 23) == "89-50-4E-47-0D-0A-1A-0A" || magicCheck.Substring(0, 14) == "25-50-44-46-2d" || magicCheck.Substring(0, 11) == "FF-D8-FF-DB" || magicCheck.Substring(0, 11) == "FF-D8-FF-EE" || magicCheck.Substring(0, 23) == "D0-CF-11-E0-A1-B1-1A-E1" || magicCheck.Substring(0, 11) == "50-4B-03-04")
                    //        if (1 == 1)
                    //        {
                    //            filevalidity = true;
                    //        }
                    //        else
                    //        {
                    //            filevalidity = false;
                    //        }
                    //    }
                    //}
                    //comment
                    //if (!filevalidity)
                    //{
                    //    return BadRequest("Invalid file type.");
                    //}
                    //else
                    //{

                    bool noIns = false;
                    bool empExists = false;
                    if (getPayroll.OnlyInsert != null)
                    {
                        if (getPayroll.OnlyInsert == true)
                        {
                            noIns = true;
                        }
                    }
                    EmployeeMaster empMaster = new EmployeeMaster();
                    DematAccountDetail dAcc = new DematAccountDetail();
                    DematAccountMapping dAccM = new DematAccountMapping();
                    EmployeeVersion empVersion = new EmployeeVersion();
                    UserMOSMapping userMOS = new UserMOSMapping();

                    empMaster = db.EmployeeMasters.Where(z => z.EmpID == getPayroll.EmpCode).SingleOrDefault();

                    int VersionNo;

                    if (empMaster != null)
                    {
                        empExists = true;
                        if (!noIns)
                        {
                            empVersion = db.EmployeeVersions.Where(o => o.EmpID == empMaster.EmpID).FirstOrDefault();
                            if (empVersion == null)
                            {
                                VersionNo = 1;
                                empVersion = new EmployeeVersion
                                {
                                    AadharNo = empMaster.AadharNo,
                                    AccountNo = empMaster.AccountNo,
                                    DepositoryID = empMaster.DepositoryID,
                                    DepositoryParticipantName = empMaster.DepositoryParticipantName,
                                    Designated = empMaster.Designated,
                                    AccountType = empMaster.AccountType,
                                    AltMobile = empMaster.AltMobile,
                                    Approval = empMaster.Approval,
                                    BackoutterminationFlag = empMaster.BackoutterminationFlag,
                                    BankAccTypeID = empMaster.BankAccTypeID,
                                    ClientID = empMaster.ClientID,
                                    CommunicationAddress = empMaster.CommunicationAddress,
                                    BackoutterminationNo = empMaster.BackoutterminationNo,
                                    CommunicationFlag = empMaster.CommunicationFlag,
                                    CommunicationPincode = empMaster.CommunicationPincode,
                                    ConfirmationDate = empMaster.ConfirmationDate,
                                    ConfirmationStatus = empMaster.ConfirmationStatus,
                                    ConfStatus = empMaster.ConfStatus,
                                    CostCenter = empMaster.CostCenter,
                                    Country = empMaster.Country,
                                    CountryDeputedTo = empMaster.CountryDeputedTo,
                                    CreatedBy = empMaster.CreatedBy,
                                    DematAccountType = empMaster.DematAccountType,
                                    Department = empMaster.Department,
                                    Designation = empMaster.Designation,
                                    DOB = empMaster.DOB,
                                    DOJ = empMaster.DOJ,
                                    DOSeperation = empMaster.DOSeperation,
                                    DPIDNo = empMaster.DPIDNo,
                                    EmailID = empMaster.EmailID,
                                    EmpID = empMaster.EmpID,
                                    EmpName = (empMaster.FirstName ?? "" + empMaster.MiddleName ?? " " + empMaster.LastName ?? ""),//empMaster.EmpName,
                                    Entity = empMaster.Entity == 0 ? null : empMaster.Entity,
                                    CreatedDate = empMaster.CreatedDate,
                                    FatherName = empMaster.FatherName,
                                    FinancialInstID = empMaster.FinancialInstID,
                                    FirstName = empMaster.FirstName,
                                    Grade = empMaster.Grade,
                                    InsiderEmp = empMaster.InsiderEmp,
                                    LastName = empMaster.LastName,
                                    LWD = empMaster.LWD,
                                    Location = empMaster.Location,
                                    MaritalStatus = empMaster.MaritalStatus,
                                    MiddleName = empMaster.MiddleName,
                                    LoginID = empMaster.LoginID,
                                    ModifiedBy = empMaster.ModifiedBy,
                                    ModifiedDate = empMaster.ModifiedDate,
                                    MOSeperation = empMaster.MOSeperation.ToString(),
                                    NameDPRecord = empMaster.NameDPRecord,
                                    Nationality = empMaster.Nationality,
                                    OfficialEmailID = empMaster.OfficialEmailID,
                                    PANno = empMaster.PANno,
                                    Password = empMaster.Password,
                                    PermanentAddress = empMaster.PermanentAddress,
                                    PermanentPincode = empMaster.PermanentPincode,
                                    PersonnelSubarea = empMaster.PersonnelSubarea,
                                    PhoneNo = empMaster.PhoneNo,
                                    ReasonOfTerminate = empMaster.ReasonOfTerminate,
                                    ProfilePicture = empMaster.ProfilePicture,
                                    ReportingManager = empMaster.ReportingManager,
                                    ReportingManagerEmailID = empMaster.ReportingManagerEmailID,
                                    ResidentialStatus = empMaster.ResidentialStatus,
                                    SBU = empMaster.SBU,
                                    SpouseCountry = empMaster.SpouseCountry,
                                    SpouseEmail = empMaster.SpouseEmail,
                                    SpouseForeignAddress = empMaster.SpouseForeignAddress,
                                    SpouseForeignZipCode = empMaster.SpouseForeignZipCode,
                                    SpouseMobileNo = empMaster.SpouseMobileNo,
                                    SpouseName = empMaster.SpouseName,
                                    SpousePAN = empMaster.SpousePAN,
                                    Status = empMaster.Status,
                                    VersionNo = VersionNo
                                };
                                db.EmployeeVersions.Add(empVersion);
                            }
                            else
                            {
                                if (empVersion.Approval.Trim() == "A")
                                {
                                    VersionNo = empVersion.VersionNo + 1;
                                    empVersion = new EmployeeVersion
                                    {
                                        AadharNo = empMaster.AadharNo,
                                        AccountNo = empMaster.AccountNo,
                                        DepositoryID = empMaster.DepositoryID,
                                        DepositoryParticipantName = empMaster.DepositoryParticipantName,
                                        Designated = empMaster.Designated,
                                        AccountType = empMaster.AccountType,
                                        AltMobile = empMaster.AltMobile,
                                        Approval = empMaster.Approval,
                                        BackoutterminationFlag = empMaster.BackoutterminationFlag,
                                        BankAccTypeID = empMaster.BankAccTypeID,
                                        ClientID = empMaster.ClientID,
                                        CommunicationAddress = empMaster.CommunicationAddress,
                                        BackoutterminationNo = empMaster.BackoutterminationNo,
                                        CommunicationFlag = empMaster.CommunicationFlag,
                                        CommunicationPincode = empMaster.CommunicationPincode,
                                        ConfirmationDate = empMaster.ConfirmationDate,
                                        ConfirmationStatus = empMaster.ConfirmationStatus,
                                        ConfStatus = empMaster.ConfStatus,
                                        CostCenter = empMaster.CostCenter,
                                        Country = empMaster.Country,
                                        CountryDeputedTo = empMaster.CountryDeputedTo,
                                        CreatedBy = empMaster.CreatedBy,
                                        DematAccountType = empMaster.DematAccountType,
                                        Department = empMaster.Department,
                                        Designation = empMaster.Designation,
                                        DOB = empMaster.DOB,
                                        DOJ = empMaster.DOJ,
                                        DOSeperation = empMaster.DOSeperation,
                                        DPIDNo = empMaster.DPIDNo,
                                        EmailID = empMaster.EmailID,
                                        EmpID = empMaster.EmpID,
                                        EmpName = (empMaster.FirstName ?? "" + empMaster.MiddleName ?? " " + empMaster.LastName ?? ""),//empMaster.EmpName,
                                        Entity = empMaster.Entity == 0 ? null : empMaster.Entity,
                                        CreatedDate = empMaster.CreatedDate,
                                        FatherName = empMaster.FatherName,
                                        FinancialInstID = empMaster.FinancialInstID,
                                        FirstName = empMaster.FirstName,
                                        Grade = empMaster.Grade,
                                        InsiderEmp = empMaster.InsiderEmp,
                                        LastName = empMaster.LastName,
                                        LWD = empMaster.LWD,
                                        Location = empMaster.Location,
                                        MaritalStatus = empMaster.MaritalStatus,
                                        MiddleName = empMaster.MiddleName,
                                        LoginID = empMaster.LoginID,
                                        ModifiedBy = empMaster.ModifiedBy,
                                        ModifiedDate = empMaster.ModifiedDate,
                                        MOSeperation = empMaster.MOSeperation.ToString(),
                                        NameDPRecord = empMaster.NameDPRecord,
                                        Nationality = empMaster.Nationality,
                                        OfficialEmailID = empMaster.OfficialEmailID,
                                        PANno = empMaster.PANno,
                                        Password = empMaster.Password,
                                        PermanentAddress = empMaster.PermanentAddress,
                                        PermanentPincode = empMaster.PermanentPincode,
                                        PersonnelSubarea = empMaster.PersonnelSubarea,
                                        PhoneNo = empMaster.PhoneNo,
                                        ReasonOfTerminate = empMaster.ReasonOfTerminate,
                                        ProfilePicture = empMaster.ProfilePicture,
                                        ReportingManager = empMaster.ReportingManager,
                                        ReportingManagerEmailID = empMaster.ReportingManagerEmailID,
                                        ResidentialStatus = empMaster.ResidentialStatus,
                                        SBU = empMaster.SBU,
                                        SpouseCountry = empMaster.SpouseCountry,
                                        SpouseEmail = empMaster.SpouseEmail,
                                        SpouseForeignAddress = empMaster.SpouseForeignAddress,
                                        SpouseForeignZipCode = empMaster.SpouseForeignZipCode,
                                        SpouseMobileNo = empMaster.SpouseMobileNo,
                                        SpouseName = empMaster.SpouseName,
                                        SpousePAN = empMaster.SpousePAN,
                                        Status = empMaster.Status,
                                        VersionNo = VersionNo
                                    };
                                    db.EmployeeVersions.Add(empVersion);
                                }
                                else
                                {
                                    VersionNo = empVersion.VersionNo;
                                    empVersion.AadharNo = empMaster.AadharNo;
                                    empVersion.AccountNo = empMaster.AccountNo;
                                    empVersion.DepositoryID = empMaster.DepositoryID;
                                    empVersion.DepositoryParticipantName = empMaster.DepositoryParticipantName;
                                    empVersion.Designated = empMaster.Designated;
                                    empVersion.AccountType = empMaster.AccountType;
                                    empVersion.AltMobile = empMaster.AltMobile;
                                    empVersion.Approval = empMaster.Approval;
                                    empVersion.BackoutterminationFlag = empMaster.BackoutterminationFlag;
                                    empVersion.BankAccTypeID = empMaster.BankAccTypeID;
                                    empVersion.ClientID = empMaster.ClientID;
                                    empVersion.CommunicationAddress = empMaster.CommunicationAddress;
                                    empVersion.BackoutterminationNo = empMaster.BackoutterminationNo;
                                    empVersion.CommunicationFlag = empMaster.CommunicationFlag;
                                    empVersion.CommunicationPincode = empMaster.CommunicationPincode;
                                    empVersion.ConfirmationDate = empMaster.ConfirmationDate;
                                    empVersion.ConfirmationStatus = empMaster.ConfirmationStatus;
                                    empVersion.ConfStatus = empMaster.ConfStatus;
                                    empVersion.CostCenter = empMaster.CostCenter;
                                    empVersion.Country = empMaster.Country;
                                    empVersion.CountryDeputedTo = empMaster.CountryDeputedTo;
                                    empVersion.CreatedBy = empMaster.CreatedBy;
                                    empVersion.DematAccountType = empMaster.DematAccountType;
                                    empVersion.Department = empMaster.Department;
                                    empVersion.Designation = empMaster.Designation;
                                    empVersion.DOB = empMaster.DOB;
                                    empVersion.DOJ = empMaster.DOJ;
                                    empVersion.DOSeperation = empMaster.DOSeperation;
                                    empVersion.DPIDNo = empMaster.DPIDNo;
                                    empVersion.EmailID = empMaster.EmailID;
                                    empVersion.EmpID = empMaster.EmpID;
                                    empVersion.EmpName = (empMaster.FirstName ?? "" + empMaster.MiddleName ?? " " + empMaster.LastName ?? "");//empMaster.EmpName;
                                    empVersion.Entity = empMaster.Entity == 0 ? null : empMaster.Entity;
                                    //empVersion.Entity = empMaster.Entity;
                                    empVersion.CreatedDate = empMaster.CreatedDate;
                                    empVersion.FatherName = empMaster.FatherName;
                                    empVersion.FinancialInstID = empMaster.FinancialInstID;
                                    empVersion.FirstName = empMaster.FirstName;
                                    empVersion.Grade = empMaster.Grade;
                                    empVersion.InsiderEmp = empMaster.InsiderEmp;
                                    empVersion.LastName = empMaster.LastName;
                                    empVersion.LWD = empMaster.LWD;
                                    empVersion.Location = empMaster.Location;
                                    empVersion.MaritalStatus = empMaster.MaritalStatus;
                                    empVersion.MiddleName = empMaster.MiddleName;
                                    empVersion.LoginID = empMaster.LoginID;
                                    empVersion.ModifiedBy = empMaster.ModifiedBy;
                                    empVersion.ModifiedDate = empMaster.ModifiedDate;
                                    empVersion.MOSeperation = empMaster.MOSeperation.ToString();
                                    empVersion.NameDPRecord = empMaster.NameDPRecord;
                                    empVersion.Nationality = empMaster.Nationality;
                                    empVersion.OfficialEmailID = empMaster.OfficialEmailID;
                                    empVersion.PANno = empMaster.PANno;
                                    empVersion.Password = empMaster.Password;
                                    empVersion.PermanentAddress = empMaster.PermanentAddress;
                                    empVersion.PermanentPincode = empMaster.PermanentPincode;
                                    empVersion.PersonnelSubarea = empMaster.PersonnelSubarea;
                                    empVersion.PhoneNo = empMaster.PhoneNo;
                                    empVersion.ReasonOfTerminate = empMaster.ReasonOfTerminate;
                                    empVersion.ProfilePicture = empMaster.ProfilePicture;
                                    empVersion.ReportingManager = empMaster.ReportingManager;
                                    empVersion.ReportingManagerEmailID = empMaster.ReportingManagerEmailID;
                                    empVersion.ResidentialStatus = empMaster.ResidentialStatus;
                                    empVersion.SBU = empMaster.SBU;
                                    empVersion.SpouseCountry = empMaster.SpouseCountry;
                                    empVersion.SpouseEmail = empMaster.SpouseEmail;
                                    empVersion.SpouseForeignAddress = empMaster.SpouseForeignAddress;
                                    empVersion.SpouseForeignZipCode = empMaster.SpouseForeignZipCode;
                                    empVersion.SpouseMobileNo = empMaster.SpouseMobileNo;
                                    empVersion.SpouseName = empMaster.SpouseName;
                                    empVersion.SpousePAN = empMaster.SpousePAN;
                                    empVersion.Status = empMaster.Status;
                                    empVersion.VersionNo = VersionNo;

                                }
                            }

                            db.SaveChanges();
                            empMaster.Grade = getPayroll.Grade;
                            empMaster.Designation = getPayroll.Designation;
                            empMaster.Department = getPayroll.Department;
                            empMaster.Location = getPayroll.Location == 0 ? null : getPayroll.Location;
                            empMaster.SBU = getPayroll.SBU;
                            empMaster.DOJ = getPayroll.DOJ;
                            empMaster.DOB = getPayroll.DOB;
                            empMaster.LWD = getPayroll.LWD;
                            //empMaster.MOSeperation = getPayroll.ModeOfSeparation.ToInt();
                            empMaster.DOSeperation = getPayroll.DOSeperation;
                            //empMaster.Status = getPayroll.Status;
                            //empMaster.ReasonOfTerminate = getPayroll.ReasonOfTerminate;
                            empMaster.PersonnelSubarea = getPayroll.PersonnelSubArea;
                            empMaster.FirstName = getPayroll.FirstName;
                            empMaster.MiddleName = getPayroll.MiddleName;
                            empMaster.LastName = getPayroll.LastName;
                            empMaster.EmpName = (empMaster.FirstName ?? "" + empMaster.MiddleName ?? " " + empMaster.LastName ?? "");
                            empMaster.FatherName = getPayroll.FatherName;
                            empMaster.MaritalStatus = getPayroll.MaritalStatus;

                            if (getPayroll.Designated != null || getPayroll.OnProject != null)
                            {
                                db.Database.ExecuteSqlCommand(
                                  "usp_UpdateRole @TokenId, @OnProject, @Designated",
                                  new SqlParameter("TokenId", getPayroll.EmpCode),
                                              new SqlParameter("OnProject", getPayroll.OnProject ?? (object)DBNull.Value),
                                              new SqlParameter("Designated", getPayroll.Designated ?? (object)DBNull.Value)
                                              );

                                //Entities db = new Entities();

                                //Get Form A Id
                                //int FormAId = db.Database.SqlQuery<int>("usp_GetFormAId @TokenId",
                                //new SqlParameter("TokenId", empMaster.EmpID)).FirstOrDefault();                                      

                                EmailData data = db.Database.SqlQuery<EmailData>("usp_GetMailerContent @mailer",
                                new SqlParameter("mailer", "FormACreated")
                                ).FirstOrDefault();

                                AllEmailsFormAUrl list = db.Database.SqlQuery<AllEmailsFormAUrl>("USP_FormATransferMail @TokenId",
                                new SqlParameter("TokenId", getPayroll.EmpCode)).FirstOrDefault();
                                //List<AllEmails> list = new List<AllEmails>();

                                //int emailcount = list.Count;
                                int successful = 0;
                                int failed = 0;

                                if (list != null)
                                {

                                    string str = ConfigurationManager.AppSettings["FormAUrl"] + list.FormAID.ToString();

                                    bool emailsent = Mailer.SendEmailAll(list.EmpID, list.EmployeeName, list.OfficialEmailId, data.EmailSubject, data.EmailContent.Replace("_Link_", str).Replace("_NAME_", list.EmployeeName), data.Attachment, "FormACreated");
                                    if (emailsent)
                                    {
                                        //Console.WriteLine("Email sent to '" + list[i].OfficialEmailId + "' successfully.");

                                        db.Database.ExecuteSqlCommand("USP_FormAUpdateMailURL @FormAID", new SqlParameter("FormAID", list.FormAID));

                                        successful++;
                                    }
                                    else
                                    {
                                        //Console.WriteLine("Email sending to '" + list[i].OfficialEmailId + "' failed.");
                                        failed++;
                                    }
                                    //}

                                }

                            }

                            empMaster.Designated = getPayroll.Designated;
                            empMaster.OnProject = getPayroll.OnProject;
                            empMaster.ResidentialStatus = getPayroll.ResidentialStatus;
                            //empMaster.ResidentialStatusValue = getPayroll.ResidentialStatusValue;
                            empMaster.FinancialInstID = getPayroll.FinancialInstID;
                            empMaster.BankAccTypeID = getPayroll.BankAccTypeID;
                            empMaster.PhoneNo = getPayroll.PhoneNo;
                            empMaster.PermanentAddress = getPayroll.PermanentAddress;
                            empMaster.CommunicationAddress = getPayroll.CommunicationAddress;
                            empMaster.PermanentPincode = getPayroll.PermanentPincode == string.Empty ? (int?)null : Convert.ToInt32(getPayroll.PermanentPincode);
                            empMaster.CommunicationPincode = getPayroll.CommunicationPincode == string.Empty ? (int?)null : Convert.ToInt32(getPayroll.CommunicationPincode);
                            empMaster.CommunicationFlag = getPayroll.CommunicationFlag;
                            empMaster.SpouseForeignZipCode = getPayroll.SpouseForeignZipcode == string.Empty ? (int?)null : Convert.ToInt32(getPayroll.SpouseForeignZipcode);
                            empMaster.EmailID = getPayroll.EmailID;
                            empMaster.OfficialEmailID = getPayroll.OfficialEmailID;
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
                            empMaster.AadharNo = getPayroll.AadharNo;
                            empMaster.BackoutterminationNo = getPayroll.BackoutterminationNo;
                            empMaster.BackoutterminationFlag = getPayroll.BackoutterminationFlag;

                            empMaster.Entity = getPayroll.Entity == 0 ? null : getPayroll.Entity;
                            //empMaster.ConfirmationStatus = getPayroll.ConfirmationStatus;
                            //  empMaster.ConfirmationDate = getPayroll.ConfirmationDate;
                            //empMaster.CountryDeputedTo = getPayroll.CountryDeputedTo;
                            empMaster.CostCenter = getPayroll.CostCenter;
                            // empMaster.NameDPRecord = getPayroll.NameDPRecord;
                            empMaster.CreatedDate = DateTime.Now;
                            empMaster.CreatedBy = 1;
                            empMaster.ModifiedBy = 1;
                            empMaster.ModifiedDate = DateTime.Now;
                            if (getPayroll.IsMMEmployee != null)
                                empMaster.IsM_MEmployee = getPayroll.IsMMEmployee;

                            //Role mapping
                            int Id = empMaster.Id;
                            var roled = db.RoleMappings.Where(z => z.EmpID == Id).FirstOrDefault();
                            if (roled != null)
                            {
                                if (roled.RoleID == 2 || roled.RoleID == 1 || roled.RoleID == 4 || roled.RoleID == 5 || roled.RoleID == 6 || roled.RoleID == 7 || roled.RoleID == 8 || roled.RoleID == 9 || roled.RoleID == 10)
                                {
                                    //if (getPayroll.dematAcc != null)
                                    if (getPayroll.dematAcc != null && getPayroll.dematAcc.AccountStatusUpdated == true)
                                    {
                                        //Demat Account  
                                        var p = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.DematID == dd.ID && dm.TokenID == getPayroll.EmpCode && dm.IsActive == true) select new { dd.ConfirmationDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.IsActive, dm.ID }).ToList();

                                        List<DematAccountMapping> dtm = new List<DematAccountMapping>();

                                        if (p != null)
                                        {
                                            foreach (var entry in p)
                                            {
                                                if (entry.Status == null)
                                                {
                                                    var entryMapping = db.DematAccountMappings.Where(x => x.ID == entry.ID).SingleOrDefault();
                                                    if (entryMapping != null)
                                                    {
                                                        entryMapping.IsActive = false;
                                                        db.SaveChanges();
                                                    }
                                                }
                                            }
                                        }

                                        DematAccountDetail dematD = new DematAccountDetail();
                                        dematD.AccountNo = getPayroll.dematAcc.AccountNo;
                                        dematD.ClientID = getPayroll.dematAcc.ClientID;
                                        dematD.ConfirmationDate = getPayroll.dematAcc.ConfirmationDate;
                                        dematD.ConfirmationStatus = getPayroll.dematAcc.ConfirmationStatus;
                                        dematD.CreatedBy = 1;
                                        dematD.CreatedDate = DateTime.Now;
                                        dematD.DematAccountType = getPayroll.dematAcc.DematAccountType;
                                        dematD.DepositoryID = getPayroll.dematAcc.DepositoryID;
                                        dematD.DepositoryParticipantsName = getPayroll.dematAcc.DepositoryParticipantName;
                                        dematD.DPIDNo = getPayroll.dematAcc.DPIDNo;

                                        string file = DematUploads + getPayroll.dematAcc.UploadFile;
                                        if (File.Exists(file))
                                        {
                                            System.IO.Directory.Move(file, DematUploads + "DematUploads\\" + getPayroll.dematAcc.UploadFile);
                                        }

                                        //HttpResponseMessage result = null;
                                        //var httpRequest = HttpContext.Current.Request;
                                        //if (httpRequest.Files.Count > 0)
                                        //{
                                        //    var docfiles = new List<string>();
                                        //    foreach (string file in httpRequest.Files)
                                        //    {
                                        //        var postedFile = httpRequest.Files[file];
                                        //        var filePath = HttpContext.Current.Server.MapPath("~/" + postedFile.FileName);
                                        //        postedFile.SaveAs(filePath);
                                        //        docfiles.Add(filePath);

                                        //    }
                                        //}
                                        dematD.UploadFile = getPayroll.dematAcc.UploadFile;
                                        db.DematAccountDetails.Add(dematD);
                                        db.SaveChanges();
                                        int IDm = dematD.ID;

                                        DematAccountMapping damm = new DematAccountMapping();
                                        damm.DematID = IDm;
                                        damm.Status = null;
                                        damm.TokenID = getPayroll.EmpCode;
                                        damm.IsActive = true;
                                        damm.CreatedBy = 1;
                                        damm.CreatedDate = DateTime.Now;
                                        damm.ModifiedBy = 1;
                                        damm.ModifiedDate = DateTime.Now;
                                        db.DematAccountMappings.Add(damm);

                                        db.SaveChanges();

                                    }
                                }
                                else if (roled.RoleID == 3)
                                {
                                    //if (getPayroll.dematAcc != null)
                                    if (getPayroll.dematAcc != null && getPayroll.dematAcc.AccountStatusUpdated == true)
                                    {
                                        //Demat Account  
                                        var p = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.DematID == dd.ID && dm.TokenID == getPayroll.EmpCode && dm.IsActive == true) select new { dd.ConfirmationDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.IsActive, dm.ID }).ToList();

                                        List<DematAccountMapping> dtm = new List<DematAccountMapping>();

                                        if (p != null)
                                        {
                                            foreach (var entry in p)
                                            {
                                                //if (entry.Status == null)
                                                //{
                                                var entryMapping = db.DematAccountMappings.Where(x => x.ID == entry.ID).SingleOrDefault();
                                                if (entryMapping != null)
                                                {
                                                    entryMapping.IsActive = false;
                                                    db.SaveChanges();
                                                }
                                                //}
                                            }

                                        }

                                        DematAccountDetail dematD = new DematAccountDetail();
                                        dematD.AccountNo = getPayroll.dematAcc.AccountNo;
                                        dematD.ClientID = getPayroll.dematAcc.ClientID;
                                        dematD.ConfirmationDate = getPayroll.dematAcc.ConfirmationDate;
                                        dematD.ConfirmationStatus = getPayroll.dematAcc.ConfirmationStatus;
                                        dematD.CreatedBy = 1;
                                        dematD.CreatedDate = DateTime.Now;
                                        dematD.DematAccountType = getPayroll.dematAcc.DematAccountType;
                                        dematD.DepositoryID = getPayroll.dematAcc.DepositoryID;
                                        dematD.DepositoryParticipantsName = getPayroll.dematAcc.DepositoryParticipantName;
                                        dematD.DPIDNo = getPayroll.dematAcc.DPIDNo;

                                        string file = DematUploads + getPayroll.dematAcc.UploadFile;
                                        if (File.Exists(file))
                                        {
                                            System.IO.Directory.Move(file, DematUploads + "DematUploads\\" + getPayroll.dematAcc.UploadFile);
                                        }

                                        //HttpResponseMessage result = null;
                                        //var httpRequest = HttpContext.Current.Request;
                                        //if (httpRequest.Files.Count > 0)
                                        //{
                                        //    var docfiles = new List<string>();
                                        //    foreach (string file in httpRequest.Files)
                                        //    {
                                        //        var postedFile = httpRequest.Files[file];
                                        //        var filePath = HttpContext.Current.Server.MapPath("~/" + postedFile.FileName);
                                        //        postedFile.SaveAs(filePath);
                                        //        docfiles.Add(filePath);

                                        //    }
                                        //}
                                        dematD.UploadFile = getPayroll.dematAcc.UploadFile;
                                        db.DematAccountDetails.Add(dematD);
                                        db.SaveChanges();
                                        int IDm = dematD.ID;

                                        DematAccountMapping damm = new DematAccountMapping();
                                        damm.DematID = IDm;
                                        damm.Status = true;
                                        damm.TokenID = getPayroll.EmpCode;
                                        damm.IsActive = true;
                                        damm.CreatedBy = 1;
                                        damm.CreatedDate = DateTime.Now;
                                        damm.ModifiedBy = 1;
                                        damm.ModifiedDate = DateTime.Now;
                                        db.DematAccountMappings.Add(damm);

                                        db.SaveChanges();

                                    }
                                }
                            }


                            //approval
                            var role = db.RoleMappings.Where(z => z.EmpID == Id).FirstOrDefault();
                            if (role != null)
                            {
                                if (role.RoleID == 2)
                                {
                                    empMaster.Approval = "P";

                                }
                                else
                                {
                                    empMaster.Approval = "A";
                                }
                            }
                            else
                            {
                                empMaster.Approval = "P";
                            }
                            db.SaveChanges();

                            //var employeecode = int.Parse(getPayroll.EmpCode);
                            // var nominee = db.EmployeeNominationDetails.Where(e => e.IsActive == true && e.EmployeeID == getPayroll.EmpCode).ToList();
                            UserMOSMapping userMOSMapping = db.UserMOSMappings.FirstOrDefault(i => i.UserId == Id);// && i.IsActive==true);
                            if (userMOSMapping != null)
                            {
                                userMOSMapping.MOSId = getPayroll.seprationID;
                                //userMOSMapping.UserId = employeecode;
                                db.SaveChanges();
                            }


                            //using (esopdbEntities db = new esopdbEntities())
                            //{
                            //    db.UserMOSMappings.Where(x => x.UserId != Id).ToList().ForEach(x =>
                            //   {
                            //       x.IsActive = false;
                            //   });
                            //    db.SaveChanges();
                            //}




                            //nominee
                            var nominee = db.EmployeeNominationDetails.Where(e => e.IsActive == true && e.EmployeeID == getPayroll.EmpCode).ToList();
                            List<EmployeeNominationDetail> nomination = new List<EmployeeNominationDetail>();
                            if (nominee.Count() != 0)
                            {
                                //get existing mapped nominees
                                List<int> nids = new List<int>();
                                nids = db.EmployeeNominationDetails.Where(r => r.EmployeeID == getPayroll.EmpCode && r.IsActive == true).Select(x => x.ID).ToList();
                                List<int?> newnom = new List<int?>();
                                newnom = getPayroll.nominees.Where(x => x.NomineeId != null).Select(x => x.NomineeId).ToList();
                                foreach (int item in nids)
                                {
                                    if (newnom.Contains(item))
                                    {
                                        Nominee updateNominee = getPayroll.nominees.Where(x => x.NomineeId == item).FirstOrDefault();
                                        EmployeeNominationDetail existingnominee = db.EmployeeNominationDetails.Where(r => r.ID == item).FirstOrDefault();
                                        existingnominee.NomineeName = updateNominee.NomineeName;
                                        existingnominee.NomineeAccountNumber = updateNominee.NomineeAccNo;
                                        existingnominee.NomineeDOB = updateNominee.NomineeDOB;
                                        existingnominee.NomineeEmailID = updateNominee.NomineeEmail;
                                        existingnominee.NomineeMobileNo = updateNominee.NomineeMobile;
                                        existingnominee.NomineeNationality = updateNominee.NomineeNationality;
                                        existingnominee.NomineePAN = updateNominee.NomineePAN;
                                        existingnominee.PercentageOfShare = updateNominee.PercentageOfShare;
                                        existingnominee.NomineeRelation = updateNominee.RelationWithEmployee;
                                        existingnominee.NomineeAddress = updateNominee.NomineeAddress;
                                        existingnominee.NomineeCountry = updateNominee.NomineeCountry;
                                        existingnominee.MinorFlag = updateNominee.MinorFlag;
                                        existingnominee.GuardianName = updateNominee.GuardianName;
                                        existingnominee.GuardianPAN = updateNominee.GuardianPAN;
                                        existingnominee.GuardianAadhar = updateNominee.GuardianAadhar;
                                        existingnominee.CreatedBy = 1;
                                        existingnominee.ModifiedBY = 1;
                                        existingnominee.CreatedDate = DateTime.Now;
                                        existingnominee.ModifiedDate = DateTime.Now;
                                        existingnominee.IsActive = true;
                                        existingnominee.IsPrimary = updateNominee.IsPrimary;
                                        db.SaveChanges();
                                        if (updateNominee.GrantList != null)
                                        {
                                            foreach (NominationGrantList grant in updateNominee.GrantList)
                                            {
                                                if (grant.IsChanged == true)
                                                {
                                                    //Added by Shannan, for nominee grant mapping
                                                    db.Database.ExecuteSqlCommand(
                                                  "usp_ResetNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId",
                                                  new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                                  new SqlParameter("NomineeId", existingnominee.ID),
                                                   new SqlParameter("SchemeId", grant.SchemeId)
                                                  );
                                                }
                                            }
                                        }


                                        if (updateNominee.GrantList != null)
                                        {
                                            foreach (NominationGrantList grant in updateNominee.GrantList)
                                            {
                                                if (grant.IsMapped == true && grant.IsChanged == true)
                                                {
                                                    db.Database.ExecuteSqlCommand(
                                      "usp_AddNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId, @PercentMapped, @Status",
                                      new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                      new SqlParameter("NomineeId", existingnominee.ID),
                                      new SqlParameter("SchemeId", grant.SchemeId),
                                      new SqlParameter("PercentMapped", grant.PercentMapped),
                                      new SqlParameter("Status", grant.Status)
                                      );
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        EmployeeNominationDetail existingnominee = db.EmployeeNominationDetails.Where(r => r.ID == item).FirstOrDefault();
                                        //List<EmployeeNominationDetail> en = new List<EmployeeNominationDetail>();
                                        //en = db.EmployeeNominationDetails.Where(r => r.EmployeeID == getPayroll.EmpCode).ToList();
                                        db.EmployeeNominationDetails.Remove(existingnominee);
                                        db.SaveChanges();
                                        db.Database.ExecuteSqlCommand(
                                                  "usp_ResetNominations @TokenNumber, @NomineeId",
                                                  new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                                  new SqlParameter("NomineeId", existingnominee.ID)
                                                  );

                                    }
                                }
                                //Delete previous nominee



                                // add nominee
                                foreach (var n in getPayroll.nominees)
                                {
                                    if (n.NomineeId == null)
                                    {
                                        EmployeeNominationDetail end = new EmployeeNominationDetail()
                                        {
                                            EmployeeID = getPayroll.EmpCode,
                                            NomineeName = n.NomineeName,
                                            NomineeAccountNumber = n.NomineeAccNo,
                                            NomineeDOB = n.NomineeDOB,
                                            NomineeEmailID = n.NomineeEmail,
                                            NomineeMobileNo = n.NomineeMobile,
                                            NomineeNationality = n.NomineeNationality,
                                            NomineePAN = n.NomineePAN,
                                            PercentageOfShare = n.PercentageOfShare,
                                            NomineeRelation = n.RelationWithEmployee,
                                            NomineeAddress = n.NomineeAddress,
                                            NomineeCountry = n.NomineeCountry,
                                            MinorFlag = n.MinorFlag,
                                            GuardianName = n.GuardianName,
                                            GuardianPAN = n.GuardianPAN,
                                            GuardianAadhar = n.GuardianAadhar,
                                            CreatedBy = 1,
                                            ModifiedBY = 1,
                                            CreatedDate = DateTime.Now,
                                            ModifiedDate = DateTime.Now,
                                            IsActive = true,
                                            IsPrimary = n.IsPrimary
                                        };
                                        db.EmployeeNominationDetails.Add(end);
                                        db.SaveChanges();

                                        if (n.GrantList != null)
                                        {
                                            foreach (NominationGrantList grant in n.GrantList)
                                            {
                                                if (grant.IsMapped == true && grant.IsChanged == true)
                                                {
                                                    db.Database.ExecuteSqlCommand(
                                      "usp_AddNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId, @PercentMapped, @Status",
                                      new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                      new SqlParameter("NomineeId", end.ID),
                                      new SqlParameter("SchemeId", grant.SchemeId),
                                      new SqlParameter("PercentMapped", grant.PercentMapped),
                                      new SqlParameter("Status", grant.Status)
                                      );
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                foreach (var n in getPayroll.nominees)
                                {
                                    EmployeeNominationDetail end = new EmployeeNominationDetail()
                                    {
                                        EmployeeID = getPayroll.EmpCode,
                                        NomineeName = n.NomineeName,
                                        NomineeAccountNumber = n.NomineeAccNo,
                                        NomineeDOB = n.NomineeDOB,
                                        NomineeEmailID = n.NomineeEmail,
                                        NomineeMobileNo = n.NomineeMobile,
                                        NomineeNationality = n.NomineeNationality,
                                        NomineePAN = n.NomineePAN,
                                        PercentageOfShare = n.PercentageOfShare,
                                        NomineeRelation = n.RelationWithEmployee,
                                        NomineeAddress = n.NomineeAddress,
                                        NomineeCountry = n.NomineeCountry,
                                        MinorFlag = n.MinorFlag,
                                        GuardianName = n.GuardianName,
                                        GuardianPAN = n.GuardianPAN,
                                        GuardianAadhar = n.GuardianAadhar,
                                        CreatedBy = 1,
                                        ModifiedBY = 1,
                                        CreatedDate = DateTime.Now,
                                        ModifiedDate = DateTime.Now,
                                        IsActive = true,
                                        IsPrimary = n.IsPrimary
                                    };
                                    db.EmployeeNominationDetails.Add(end);
                                    db.SaveChanges();
                                    if (n.GrantList != null)
                                    {
                                        foreach (NominationGrantList grant in n.GrantList)
                                        {
                                            if (grant.IsMapped == true && grant.IsChanged == true)
                                            {
                                                db.Database.ExecuteSqlCommand(
                                  "usp_AddNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId, @PercentMapped, @Status",
                                  new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                  new SqlParameter("NomineeId", end.ID),
                                  new SqlParameter("SchemeId", grant.SchemeId),
                                  new SqlParameter("PercentMapped", grant.PercentMapped),
                                  new SqlParameter("Status", grant.Status)
                                  );
                                            }
                                        }
                                    }
                                }

                            }
                        }
                    }

                    else
                    {
                        EmployeeMaster empMaster1 = new EmployeeMaster();
                        empMaster1.EmpID = getPayroll.EmpCode;
                        empMaster1.Grade = getPayroll.Grade;
                        empMaster1.Designation = getPayroll.Designation;
                        empMaster1.Department = getPayroll.Department;
                        empMaster1.Location = getPayroll.Location == 0 ? null : getPayroll.Location;
                        empMaster1.SBU = getPayroll.SBU;
                        empMaster1.DOJ = getPayroll.DOJ;
                        empMaster1.DOB = getPayroll.DOB;
                        empMaster1.LWD = getPayroll.LWD;
                        empMaster1.MOSeperation = getPayroll.ModeOfSeparation;
                        empMaster1.DOSeperation = getPayroll.DOSeperation;
                        //empMaster1.Status = getPayroll.Status;
                        //empMaster1.ReasonOfTerminate = getPayroll.ReasonOfTerminate;
                        empMaster1.PersonnelSubarea = getPayroll.PersonnelSubArea;
                        empMaster1.FirstName = getPayroll.FirstName;
                        empMaster1.MiddleName = getPayroll.MiddleName;
                        empMaster1.LastName = getPayroll.LastName;
                        //empMaster1.EmpName = (empMaster.FirstName ?? "" + empMaster.MiddleName ?? " " + empMaster.LastName ?? "");
                        empMaster1.EmpName = (getPayroll.FirstName ?? "" + getPayroll.MiddleName ?? " " + getPayroll.LastName ?? "");
                        empMaster1.FatherName = getPayroll.FatherName;
                        empMaster1.MaritalStatus = getPayroll.MaritalStatus;
                        empMaster1.Designated = getPayroll.Designated;
                        empMaster1.OnProject = getPayroll.OnProject;
                        empMaster1.ResidentialStatus = getPayroll.ResidentialStatus;
                        empMaster1.FinancialInstID = getPayroll.FinancialInstID;
                        empMaster1.BankAccTypeID = getPayroll.BankAccTypeID;
                        empMaster1.PhoneNo = getPayroll.PhoneNo;
                        empMaster1.PermanentAddress = getPayroll.PermanentAddress;
                        empMaster1.CommunicationAddress = getPayroll.CommunicationAddress;
                        empMaster1.PermanentPincode = getPayroll.PermanentPincode == string.Empty ? (int?)null : Convert.ToInt32(getPayroll.PermanentPincode);
                        empMaster1.CommunicationPincode = getPayroll.CommunicationPincode == string.Empty ? (int?)null : Convert.ToInt32(getPayroll.CommunicationPincode);
                        empMaster1.CommunicationFlag = getPayroll.CommunicationFlag;
                        empMaster1.SpouseForeignZipCode = getPayroll.SpouseForeignZipcode == string.Empty ? (int?)null : Convert.ToInt32(getPayroll.SpouseForeignZipcode);
                        empMaster1.EmailID = getPayroll.EmailID;
                        empMaster1.OfficialEmailID = getPayroll.OfficialEmailID;
                        empMaster1.InsiderEmp = getPayroll.InsiderEmp;
                        empMaster1.SpouseName = getPayroll.SpouseName;
                        empMaster1.SpousePAN = getPayroll.SpousePAN;
                        empMaster1.SpouseMobileNo = getPayroll.SpouseMobileNo;
                        empMaster1.AltMobile = getPayroll.AltMobile;
                        empMaster1.SpouseEmail = getPayroll.SpouseEmail;
                        empMaster1.Nationality = getPayroll.Nationality;
                        empMaster1.SpouseCountry = getPayroll.SpouseCountry;
                        empMaster1.SpouseForeignAddress = getPayroll.SpouseForeignAddress;
                        empMaster1.PANno = getPayroll.PANno;
                        empMaster1.AadharNo = getPayroll.AadharNo;
                        empMaster1.BackoutterminationNo = getPayroll.BackoutterminationNo;
                        empMaster1.BackoutterminationFlag = getPayroll.BackoutterminationFlag;

                        empMaster1.Entity = getPayroll.Entity == 0 ? null : getPayroll.Entity;
                        empMaster1.CostCenter = getPayroll.CostCenter;
                        empMaster1.CreatedDate = DateTime.Now;
                        empMaster1.CreatedBy = 1;
                        empMaster1.ModifiedBy = 1;
                        empMaster1.IsActive = true;
                        empMaster1.ModifiedDate = DateTime.Now;
                        if (getPayroll.IsMMEmployee != null)
                            empMaster1.IsM_MEmployee = getPayroll.IsMMEmployee;
                        empMaster1.Approval = "P";

                        db.EmployeeMasters.Add(empMaster1);
                        db.SaveChanges();
                        //Role mapping
                        int Id = empMaster1.Id;

                        if (Id != 0)
                        {
                            RoleMapping rm = new RoleMapping();
                            rm.EmpID = Id;
                            rm.RoleID = 2;
                            rm.CreatedBy = 1;
                            rm.CreatedDate = DateTime.Now;
                            rm.IsActive = true;
                            rm.ModifiedBy = 1;
                            rm.ModifiedDate = DateTime.Now;

                            db.RoleMappings.Add(rm);
                            db.SaveChanges();
                            var roled = db.RoleMappings.Where(z => z.EmpID == Id).SingleOrDefault();
                            if (roled != null)
                            {
                                if (roled.RoleID == 2 || roled.RoleID == 1 || roled.RoleID == 4 || roled.RoleID == 5 || roled.RoleID == 6 || roled.RoleID == 7 || roled.RoleID == 8 || roled.RoleID == 9 || roled.RoleID == 10)
                                {
                                    //if (getPayroll.dematAcc != null)
                                    if (getPayroll.dematAcc != null && getPayroll.dematAcc.AccountStatusUpdated == true)
                                    {
                                        //Demat Account  
                                        var p = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.DematID == dd.ID && dm.TokenID == getPayroll.EmpCode && dm.IsActive == true) select new { dd.ConfirmationDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.IsActive, dm.ID }).ToList();

                                        List<DematAccountMapping> dtm = new List<DematAccountMapping>();

                                        if (p != null)
                                        {
                                            foreach (var entry in p)
                                            {
                                                if (entry.Status == null)
                                                {
                                                    var entryMapping = db.DematAccountMappings.Where(x => x.ID == entry.ID).SingleOrDefault();
                                                    if (entryMapping != null)
                                                    {
                                                        entryMapping.IsActive = false;
                                                        db.SaveChanges();
                                                    }
                                                }
                                            }

                                        }

                                        DematAccountDetail dematD = new DematAccountDetail();
                                        dematD.AccountNo = getPayroll.dematAcc.AccountNo;
                                        dematD.ClientID = getPayroll.dematAcc.ClientID;
                                        dematD.ConfirmationDate = getPayroll.dematAcc.ConfirmationDate;
                                        dematD.ConfirmationStatus = getPayroll.dematAcc.ConfirmationStatus;
                                        dematD.CreatedBy = 1;
                                        dematD.CreatedDate = DateTime.Now;
                                        dematD.DematAccountType = getPayroll.dematAcc.DematAccountType;
                                        dematD.DepositoryID = getPayroll.dematAcc.DepositoryID;
                                        dematD.DepositoryParticipantsName = getPayroll.dematAcc.DepositoryParticipantName;
                                        dematD.DPIDNo = getPayroll.dematAcc.DPIDNo;

                                        string file = DematUploads + getPayroll.dematAcc.UploadFile;
                                        if (File.Exists(file))
                                        {
                                            System.IO.Directory.Move(file, DematUploads + getPayroll.dematAcc.UploadFile);
                                        }

                                        //HttpResponseMessage result = null;
                                        //var httpRequest = HttpContext.Current.Request;
                                        //if (httpRequest.Files.Count > 0)
                                        //{
                                        //    var docfiles = new List<string>();
                                        //    foreach (string file in httpRequest.Files)
                                        //    {
                                        //        var postedFile = httpRequest.Files[file];
                                        //        var filePath = HttpContext.Current.Server.MapPath("~/" + postedFile.FileName);
                                        //        postedFile.SaveAs(filePath);
                                        //        docfiles.Add(filePath);

                                        //    }
                                        //}
                                        dematD.UploadFile = getPayroll.dematAcc.UploadFile;
                                        db.DematAccountDetails.Add(dematD);
                                        db.SaveChanges();
                                        int IDm = dematD.ID;


                                        DematAccountMapping damm = new DematAccountMapping();
                                        damm.DematID = IDm;
                                        damm.Status = null;
                                        damm.TokenID = getPayroll.EmpCode;
                                        damm.IsActive = true;
                                        damm.CreatedBy = 1;
                                        damm.CreatedDate = DateTime.Now;
                                        damm.ModifiedBy = 1;
                                        damm.ModifiedDate = DateTime.Now;
                                        db.DematAccountMappings.Add(damm);

                                        db.SaveChanges();

                                    }
                                }
                                else if (roled.RoleID == 3)
                                {
                                    //if (getPayroll.dematAcc != null)
                                    if (getPayroll.dematAcc != null && getPayroll.dematAcc.AccountStatusUpdated == true)
                                    {
                                        //Demat Account  
                                        var p = (from dd in db.DematAccountDetails join dm in db.DematAccountMappings on dd.ID equals dm.DematID where (dm.DematID == dd.ID && dm.TokenID == getPayroll.EmpCode && dm.IsActive == true) select new { dd.ConfirmationDate, dd.ConfirmationStatus, dd.DepositoryID, dd.DepositoryParticipantsName, dd.DPIDNo, dd.DematAccountType, dm.Status, dm.TokenID, dm.DematID, dd.AccountNo, dd.ClientID, dm.IsActive, dm.ID }).ToList();

                                        List<DematAccountMapping> dtm = new List<DematAccountMapping>();

                                        if (p != null)
                                        {
                                            foreach (var entry in p)
                                            {
                                                //if (entry.Status == null)
                                                //{
                                                var entryMapping = db.DematAccountMappings.Where(x => x.ID == entry.ID).SingleOrDefault();
                                                if (entryMapping != null)
                                                {
                                                    entryMapping.IsActive = false;
                                                    db.SaveChanges();
                                                }
                                                //}
                                            }

                                        }

                                        DematAccountDetail dematD = new DematAccountDetail();
                                        dematD.AccountNo = getPayroll.dematAcc.AccountNo;
                                        dematD.ClientID = getPayroll.dematAcc.ClientID;
                                        dematD.ConfirmationDate = getPayroll.dematAcc.ConfirmationDate;
                                        dematD.ConfirmationStatus = getPayroll.dematAcc.ConfirmationStatus;
                                        dematD.CreatedBy = 1;
                                        dematD.CreatedDate = DateTime.Now;
                                        dematD.DematAccountType = getPayroll.dematAcc.DematAccountType;
                                        dematD.DepositoryID = getPayroll.dematAcc.DepositoryID;
                                        dematD.DepositoryParticipantsName = getPayroll.dematAcc.DepositoryParticipantName;
                                        dematD.DPIDNo = getPayroll.dematAcc.DPIDNo;

                                        string file = DematUploads + getPayroll.dematAcc.UploadFile;
                                        if (File.Exists(file))
                                        {
                                            System.IO.Directory.Move(file, DematUploads + "DematUploads\\" + getPayroll.dematAcc.UploadFile);
                                        }

                                        //HttpResponseMessage result = null;
                                        //var httpRequest = HttpContext.Current.Request;
                                        //if (httpRequest.Files.Count > 0)
                                        //{
                                        //    var docfiles = new List<string>();
                                        //    foreach (string file in httpRequest.Files)
                                        //    {
                                        //        var postedFile = httpRequest.Files[file];
                                        //        var filePath = HttpContext.Current.Server.MapPath("~/" + postedFile.FileName);
                                        //        postedFile.SaveAs(filePath);
                                        //        docfiles.Add(filePath);

                                        //    }
                                        //}
                                        dematD.UploadFile = getPayroll.dematAcc.UploadFile;
                                        db.DematAccountDetails.Add(dematD);
                                        db.SaveChanges();
                                        int IDm = dematD.ID;

                                        DematAccountMapping damm = new DematAccountMapping();
                                        damm.DematID = IDm;
                                        damm.Status = true;
                                        damm.TokenID = getPayroll.EmpCode;
                                        damm.IsActive = true;
                                        damm.CreatedBy = 1;
                                        damm.CreatedDate = DateTime.Now;
                                        damm.ModifiedBy = 1;
                                        damm.ModifiedDate = DateTime.Now;
                                        db.DematAccountMappings.Add(damm);

                                        db.SaveChanges();

                                    }
                                }
                            }



                            //approval
                            var role = db.RoleMappings.Where(z => z.EmpID == Id).SingleOrDefault();
                            if (role != null)
                            {
                                if (role.RoleID == 2)
                                {
                                    empMaster1.Approval = "P";

                                }
                                else
                                {
                                    empMaster1.Approval = "A";
                                }
                            }

                            db.SaveChanges();


                            //var employeecode = int.Parse(getPayroll.EmpCode);
                            // var nominee = db.EmployeeNominationDetails.Where(e => e.IsActive == true && e.EmployeeID == getPayroll.EmpCode).ToList();
                            UserMOSMapping userMOSMapping = db.UserMOSMappings.FirstOrDefault(i => i.UserId == Id);// && i.IsActive==true);
                            if (userMOSMapping != null)
                            {
                                userMOSMapping.MOSId = getPayroll.seprationID;
                                //userMOSMapping.UserId = employeecode;
                                db.SaveChanges();
                            }
                            //else {
                            //    userMOSMapping.MOSId = getPayroll.seprationID;
                            //    userMOSMapping.UserId = Id;
                            //    userMOSMapping.IsActive = true;
                            //    userMOSMapping.CreatedDate = DateTime.Now;
                            //    userMOSMapping.CreatedBy = Id;
                            //    db.UserMOSMappings.Add(userMOSMapping);
                            //     db.SaveChanges();
                            //}


                            //using (esopdbEntities db = new esopdbEntities())
                            //{
                            //    db.UserMOSMappings.Where(x => x.UserId != Id).ToList().ForEach(x =>
                            //    {
                            //        x.IsActive = false;
                            //    });
                            //    db.SaveChanges();
                            //}






                            //nominee
                            var nominee = db.EmployeeNominationDetails.Where(e => e.IsActive == true && e.EmployeeID == getPayroll.EmpCode).ToList();
                            List<EmployeeNominationDetail> nomination = new List<EmployeeNominationDetail>();
                            if (nominee.Count() != 0)
                            {
                                //get existing mapped nominees
                                List<int> nids = new List<int>();
                                nids = db.EmployeeNominationDetails.Where(r => r.EmployeeID == getPayroll.EmpCode && r.IsActive == true).Select(x => x.ID).ToList();
                                List<int?> newnom = new List<int?>();
                                newnom = getPayroll.nominees.Where(x => x.NomineeId != null).Select(x => x.NomineeId).ToList();
                                foreach (int item in nids)
                                {
                                    if (newnom.Contains(item))
                                    {
                                        Nominee updateNominee = getPayroll.nominees.Where(x => x.NomineeId == item).FirstOrDefault();
                                        EmployeeNominationDetail existingnominee = db.EmployeeNominationDetails.Where(r => r.ID == item).FirstOrDefault();
                                        existingnominee.NomineeName = updateNominee.NomineeName;
                                        existingnominee.NomineeAccountNumber = updateNominee.NomineeAccNo;
                                        existingnominee.NomineeDOB = updateNominee.NomineeDOB;
                                        existingnominee.NomineeEmailID = updateNominee.NomineeEmail;
                                        existingnominee.NomineeMobileNo = updateNominee.NomineeMobile;
                                        existingnominee.NomineeNationality = updateNominee.NomineeNationality;
                                        existingnominee.NomineePAN = updateNominee.NomineePAN;
                                        existingnominee.PercentageOfShare = updateNominee.PercentageOfShare;
                                        existingnominee.NomineeRelation = updateNominee.RelationWithEmployee;
                                        existingnominee.NomineeAddress = updateNominee.NomineeAddress;
                                        existingnominee.NomineeCountry = updateNominee.NomineeCountry;
                                        existingnominee.MinorFlag = updateNominee.MinorFlag;
                                        existingnominee.GuardianName = updateNominee.GuardianName;
                                        existingnominee.GuardianPAN = updateNominee.GuardianPAN;
                                        existingnominee.GuardianAadhar = updateNominee.GuardianAadhar;
                                        existingnominee.CreatedBy = 1;
                                        existingnominee.ModifiedBY = 1;
                                        existingnominee.CreatedDate = DateTime.Now;
                                        existingnominee.ModifiedDate = DateTime.Now;
                                        existingnominee.IsActive = true;
                                        existingnominee.IsPrimary = updateNominee.IsPrimary;
                                        db.SaveChanges();
                                        if (updateNominee.GrantList != null)
                                        {
                                            foreach (NominationGrantList grant in updateNominee.GrantList)
                                            {
                                                if (grant.IsChanged == true)
                                                {
                                                    //Added by Shannan, for nominee grant mapping
                                                    db.Database.ExecuteSqlCommand(
                                                  "usp_ResetNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId",
                                                  new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                                  new SqlParameter("NomineeId", existingnominee.ID),
                                                   new SqlParameter("SchemeId", grant.SchemeId)
                                                  );
                                                }
                                            }
                                        }


                                        if (updateNominee.GrantList != null)
                                        {
                                            foreach (NominationGrantList grant in updateNominee.GrantList)
                                            {
                                                if (grant.IsMapped == true && grant.IsChanged == true)
                                                {
                                                    db.Database.ExecuteSqlCommand(
                                      "usp_AddNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId, @PercentMapped, @Status",
                                      new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                      new SqlParameter("NomineeId", existingnominee.ID),
                                      new SqlParameter("SchemeId", grant.SchemeId),
                                      new SqlParameter("PercentMapped", grant.PercentMapped),
                                      new SqlParameter("Status", grant.Status)
                                      );
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        EmployeeNominationDetail existingnominee = db.EmployeeNominationDetails.Where(r => r.ID == item).FirstOrDefault();
                                        //List<EmployeeNominationDetail> en = new List<EmployeeNominationDetail>();
                                        //en = db.EmployeeNominationDetails.Where(r => r.EmployeeID == getPayroll.EmpCode).ToList();
                                        db.EmployeeNominationDetails.Remove(existingnominee);
                                        db.SaveChanges();
                                        db.Database.ExecuteSqlCommand(
                                                  "usp_ResetNominations @TokenNumber, @NomineeId",
                                                  new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                                  new SqlParameter("NomineeId", existingnominee.ID)
                                                  );

                                    }
                                }
                                //Delete previous nominee



                                // add nominee
                                foreach (var n in getPayroll.nominees)
                                {
                                    if (n.NomineeId == null)
                                    {
                                        EmployeeNominationDetail end = new EmployeeNominationDetail()
                                        {
                                            EmployeeID = getPayroll.EmpCode,
                                            NomineeName = n.NomineeName,
                                            NomineeAccountNumber = n.NomineeAccNo,
                                            NomineeDOB = n.NomineeDOB,
                                            NomineeEmailID = n.NomineeEmail,
                                            NomineeMobileNo = n.NomineeMobile,
                                            NomineeNationality = n.NomineeNationality,
                                            NomineePAN = n.NomineePAN,
                                            PercentageOfShare = n.PercentageOfShare,
                                            NomineeRelation = n.RelationWithEmployee,
                                            NomineeAddress = n.NomineeAddress,
                                            NomineeCountry = n.NomineeCountry,
                                            MinorFlag = n.MinorFlag,
                                            GuardianName = n.GuardianName,
                                            GuardianPAN = n.GuardianPAN,
                                            GuardianAadhar = n.GuardianAadhar,
                                            CreatedBy = 1,
                                            ModifiedBY = 1,
                                            CreatedDate = DateTime.Now,
                                            ModifiedDate = DateTime.Now,
                                            IsActive = true,
                                            IsPrimary = n.IsPrimary
                                        };
                                        db.EmployeeNominationDetails.Add(end);
                                        db.SaveChanges();

                                        if (n.GrantList != null)
                                        {
                                            foreach (NominationGrantList grant in n.GrantList)
                                            {
                                                if (grant.IsMapped == true && grant.IsChanged == true)
                                                {
                                                    db.Database.ExecuteSqlCommand(
                                      "usp_AddNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId, @PercentMapped, @Status",
                                      new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                      new SqlParameter("NomineeId", end.ID),
                                      new SqlParameter("SchemeId", grant.SchemeId),
                                      new SqlParameter("PercentMapped", grant.PercentMapped),
                                      new SqlParameter("Status", grant.Status)
                                      );
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                foreach (var n in getPayroll.nominees)
                                {
                                    EmployeeNominationDetail end = new EmployeeNominationDetail()
                                    {
                                        EmployeeID = getPayroll.EmpCode,
                                        NomineeName = n.NomineeName,
                                        NomineeAccountNumber = n.NomineeAccNo,
                                        NomineeDOB = n.NomineeDOB,
                                        NomineeEmailID = n.NomineeEmail,
                                        NomineeMobileNo = n.NomineeMobile,
                                        NomineeNationality = n.NomineeNationality,
                                        NomineePAN = n.NomineePAN,
                                        PercentageOfShare = n.PercentageOfShare,
                                        NomineeRelation = n.RelationWithEmployee,
                                        NomineeAddress = n.NomineeAddress,
                                        NomineeCountry = n.NomineeCountry,
                                        MinorFlag = n.MinorFlag,
                                        GuardianName = n.GuardianName,
                                        GuardianPAN = n.GuardianPAN,
                                        GuardianAadhar = n.GuardianAadhar,
                                        CreatedBy = 1,
                                        ModifiedBY = 1,
                                        CreatedDate = DateTime.Now,
                                        ModifiedDate = DateTime.Now,
                                        IsActive = true,
                                        IsPrimary = n.IsPrimary
                                    };
                                    db.EmployeeNominationDetails.Add(end);
                                    db.SaveChanges();
                                    if (n.GrantList != null)
                                    {
                                        foreach (NominationGrantList grant in n.GrantList)
                                        {
                                            if (grant.IsMapped == true && grant.IsChanged == true)
                                            {
                                                db.Database.ExecuteSqlCommand(
                                  "usp_AddNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId, @PercentMapped, @Status",
                                  new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                  new SqlParameter("NomineeId", end.ID),
                                  new SqlParameter("SchemeId", grant.SchemeId),
                                  new SqlParameter("PercentMapped", grant.PercentMapped),
                                  new SqlParameter("Status", grant.Status)
                                  );
                                            }
                                        }
                                    }
                                }


                            }
                        }
                    }
                    if (noIns && empExists)
                    {
                        return Ok("Employee already exists!");
                    }
                    else
                    {
                        #region DPChange Alert
                        //if (getPayroll.dematAcc != null && getPayroll.dematAcc.AccountStatusUpdated == true)
                        //{if (getCurrentDP.DPIDNo != getPayroll.dematAcc.DPIDNo && getCurrentDP.DepositoryID != getPayroll.dematAcc.DepositoryID && getCurrentDP.DepositoryParticipantsName != getPayroll.dematAcc.DepositoryParticipantName)
                        if (getPayroll.Designated == true)
                        {
                            AlertResponse alertResponse = new AlertResponse();
                            AlertPreClearanceRequest apr = new AlertPreClearanceRequest();
                            apr.TokenNumber = getPayroll.EmpCode;
                            apr.Type = "DPUpdate";
                            alertResponse = SendAlertDPUpdate(apr);
                        }
                        //}
                        #endregion
                        return Ok("Employee details submitted successfuly!");
                    }
                    //  } //comment
                    //}
                    //}

                    //else
                    //{
                    //    return BadRequest();  
                    //}
                }

            }
            //catch (Exception ex)
            //{
            //    return InternalServerError(ex);
            //}
            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            {
                Exception raise = dbEx;
                foreach (var validationErrors in dbEx.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        string message = string.Format("{0}:{1}",
                            validationErrors.Entry.Entity.ToString(),
                            validationError.ErrorMessage);
                        // raise a new exception nesting  
                        // the current instance as InnerException  
                        raise = new InvalidOperationException(message, raise);
                    }
                }
                throw raise;
            }

        }

        [AllRolesAuthorization(new int[] { 1, 3, 2, 4, 5, 6, 7, 8, 9, 10, 11 })]
        [ActionName("SubmitNomineeDetails")]
        [HttpPost]
        public IHttpActionResult SubmitNomineeDetails(HttpRequestMessage requestMessage, [FromBody] UpdateEmployeeDetails getPayroll)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                else
                {
                    bool noIns = false;
                    bool empExists = false;
                    if (getPayroll.OnlyInsert != null)
                    {
                        if (getPayroll.OnlyInsert == true)
                        {
                            noIns = true;
                        }
                    }
                    EmployeeMaster empMaster = new EmployeeMaster();
                    DematAccountDetail dAcc = new DematAccountDetail();
                    DematAccountMapping dAccM = new DematAccountMapping();
                    EmployeeVersion empVersion = new EmployeeVersion();
                    UserMOSMapping userMOS = new UserMOSMapping();

                    empMaster = db.EmployeeMasters.Where(z => z.EmpID == getPayroll.EmpCode).SingleOrDefault();

                    int VersionNo;

                    if (empMaster != null)
                    {
                        empExists = true;
                        if (!noIns)
                        {
                            empVersion = db.EmployeeVersions.Where(o => o.EmpID == empMaster.EmpID).FirstOrDefault();
                            if (empVersion == null)
                            {
                                VersionNo = 1;
                                empVersion = new EmployeeVersion
                                {
                                    AadharNo = empMaster.AadharNo,
                                    AccountNo = empMaster.AccountNo,
                                    DepositoryID = empMaster.DepositoryID,
                                    DepositoryParticipantName = empMaster.DepositoryParticipantName,
                                    Designated = empMaster.Designated,
                                    AccountType = empMaster.AccountType,
                                    AltMobile = empMaster.AltMobile,
                                    Approval = empMaster.Approval,
                                    BackoutterminationFlag = empMaster.BackoutterminationFlag,
                                    BankAccTypeID = empMaster.BankAccTypeID,
                                    ClientID = empMaster.ClientID,
                                    CommunicationAddress = empMaster.CommunicationAddress,
                                    BackoutterminationNo = empMaster.BackoutterminationNo,
                                    CommunicationFlag = empMaster.CommunicationFlag,
                                    CommunicationPincode = empMaster.CommunicationPincode,
                                    ConfirmationDate = empMaster.ConfirmationDate,
                                    ConfirmationStatus = empMaster.ConfirmationStatus,
                                    ConfStatus = empMaster.ConfStatus,
                                    CostCenter = empMaster.CostCenter,
                                    Country = empMaster.Country,
                                    CountryDeputedTo = empMaster.CountryDeputedTo,
                                    CreatedBy = empMaster.CreatedBy,
                                    DematAccountType = empMaster.DematAccountType,
                                    Department = empMaster.Department,
                                    Designation = empMaster.Designation,
                                    DOB = empMaster.DOB,
                                    DOJ = empMaster.DOJ,
                                    DOSeperation = empMaster.DOSeperation,
                                    DPIDNo = empMaster.DPIDNo,
                                    EmailID = empMaster.EmailID,
                                    EmpID = empMaster.EmpID,
                                    EmpName = (empMaster.FirstName ?? "" + empMaster.MiddleName ?? " " + empMaster.LastName ?? ""),//empMaster.EmpName,
                                    Entity = empMaster.Entity == 0 ? null : empMaster.Entity,
                                    CreatedDate = empMaster.CreatedDate,
                                    FatherName = empMaster.FatherName,
                                    FinancialInstID = empMaster.FinancialInstID,
                                    FirstName = empMaster.FirstName,
                                    Grade = empMaster.Grade,
                                    InsiderEmp = empMaster.InsiderEmp,
                                    LastName = empMaster.LastName,
                                    LWD = empMaster.LWD,
                                    Location = empMaster.Location,
                                    MaritalStatus = empMaster.MaritalStatus,
                                    MiddleName = empMaster.MiddleName,
                                    LoginID = empMaster.LoginID,
                                    ModifiedBy = empMaster.ModifiedBy,
                                    ModifiedDate = empMaster.ModifiedDate,
                                    MOSeperation = empMaster.MOSeperation.ToString(),
                                    NameDPRecord = empMaster.NameDPRecord,
                                    Nationality = empMaster.Nationality,
                                    OfficialEmailID = empMaster.OfficialEmailID,
                                    PANno = empMaster.PANno,
                                    Password = empMaster.Password,
                                    PermanentAddress = empMaster.PermanentAddress,
                                    PermanentPincode = empMaster.PermanentPincode,
                                    PersonnelSubarea = empMaster.PersonnelSubarea,
                                    PhoneNo = empMaster.PhoneNo,
                                    ReasonOfTerminate = empMaster.ReasonOfTerminate,
                                    ProfilePicture = empMaster.ProfilePicture,
                                    ReportingManager = empMaster.ReportingManager,
                                    ReportingManagerEmailID = empMaster.ReportingManagerEmailID,
                                    ResidentialStatus = empMaster.ResidentialStatus,
                                    SBU = empMaster.SBU,
                                    SpouseCountry = empMaster.SpouseCountry,
                                    SpouseEmail = empMaster.SpouseEmail,
                                    SpouseForeignAddress = empMaster.SpouseForeignAddress,
                                    SpouseForeignZipCode = empMaster.SpouseForeignZipCode,
                                    SpouseMobileNo = empMaster.SpouseMobileNo,
                                    SpouseName = empMaster.SpouseName,
                                    SpousePAN = empMaster.SpousePAN,
                                    Status = empMaster.Status,
                                    VersionNo = VersionNo
                                };
                                db.EmployeeVersions.Add(empVersion);
                            }
                            else
                            {
                                if (empVersion.Approval.Trim() == "A")
                                {
                                    VersionNo = empVersion.VersionNo + 1;
                                    empVersion = new EmployeeVersion
                                    {
                                        AadharNo = empMaster.AadharNo,
                                        AccountNo = empMaster.AccountNo,
                                        DepositoryID = empMaster.DepositoryID,
                                        DepositoryParticipantName = empMaster.DepositoryParticipantName,
                                        Designated = empMaster.Designated,
                                        AccountType = empMaster.AccountType,
                                        AltMobile = empMaster.AltMobile,
                                        Approval = empMaster.Approval,
                                        BackoutterminationFlag = empMaster.BackoutterminationFlag,
                                        BankAccTypeID = empMaster.BankAccTypeID,
                                        ClientID = empMaster.ClientID,
                                        CommunicationAddress = empMaster.CommunicationAddress,
                                        BackoutterminationNo = empMaster.BackoutterminationNo,
                                        CommunicationFlag = empMaster.CommunicationFlag,
                                        CommunicationPincode = empMaster.CommunicationPincode,
                                        ConfirmationDate = empMaster.ConfirmationDate,
                                        ConfirmationStatus = empMaster.ConfirmationStatus,
                                        ConfStatus = empMaster.ConfStatus,
                                        CostCenter = empMaster.CostCenter,
                                        Country = empMaster.Country,
                                        CountryDeputedTo = empMaster.CountryDeputedTo,
                                        CreatedBy = empMaster.CreatedBy,
                                        DematAccountType = empMaster.DematAccountType,
                                        Department = empMaster.Department,
                                        Designation = empMaster.Designation,
                                        DOB = empMaster.DOB,
                                        DOJ = empMaster.DOJ,
                                        DOSeperation = empMaster.DOSeperation,
                                        DPIDNo = empMaster.DPIDNo,
                                        EmailID = empMaster.EmailID,
                                        EmpID = empMaster.EmpID,
                                        EmpName = (empMaster.FirstName ?? "" + empMaster.MiddleName ?? " " + empMaster.LastName ?? ""),//empMaster.EmpName,
                                        Entity = empMaster.Entity == 0 ? null : empMaster.Entity,
                                        CreatedDate = empMaster.CreatedDate,
                                        FatherName = empMaster.FatherName,
                                        FinancialInstID = empMaster.FinancialInstID,
                                        FirstName = empMaster.FirstName,
                                        Grade = empMaster.Grade,
                                        InsiderEmp = empMaster.InsiderEmp,
                                        LastName = empMaster.LastName,
                                        LWD = empMaster.LWD,
                                        Location = empMaster.Location,
                                        MaritalStatus = empMaster.MaritalStatus,
                                        MiddleName = empMaster.MiddleName,
                                        LoginID = empMaster.LoginID,
                                        ModifiedBy = empMaster.ModifiedBy,
                                        ModifiedDate = empMaster.ModifiedDate,
                                        MOSeperation = empMaster.MOSeperation.ToString(),
                                        NameDPRecord = empMaster.NameDPRecord,
                                        Nationality = empMaster.Nationality,
                                        OfficialEmailID = empMaster.OfficialEmailID,
                                        PANno = empMaster.PANno,
                                        Password = empMaster.Password,
                                        PermanentAddress = empMaster.PermanentAddress,
                                        PermanentPincode = empMaster.PermanentPincode,
                                        PersonnelSubarea = empMaster.PersonnelSubarea,
                                        PhoneNo = empMaster.PhoneNo,
                                        ReasonOfTerminate = empMaster.ReasonOfTerminate,
                                        ProfilePicture = empMaster.ProfilePicture,
                                        ReportingManager = empMaster.ReportingManager,
                                        ReportingManagerEmailID = empMaster.ReportingManagerEmailID,
                                        ResidentialStatus = empMaster.ResidentialStatus,
                                        SBU = empMaster.SBU,
                                        SpouseCountry = empMaster.SpouseCountry,
                                        SpouseEmail = empMaster.SpouseEmail,
                                        SpouseForeignAddress = empMaster.SpouseForeignAddress,
                                        SpouseForeignZipCode = empMaster.SpouseForeignZipCode,
                                        SpouseMobileNo = empMaster.SpouseMobileNo,
                                        SpouseName = empMaster.SpouseName,
                                        SpousePAN = empMaster.SpousePAN,
                                        Status = empMaster.Status,
                                        VersionNo = VersionNo
                                    };
                                    db.EmployeeVersions.Add(empVersion);
                                }
                                else
                                {
                                    VersionNo = empVersion.VersionNo;
                                    empVersion.AadharNo = empMaster.AadharNo;
                                    empVersion.AccountNo = empMaster.AccountNo;
                                    empVersion.DepositoryID = empMaster.DepositoryID;
                                    empVersion.DepositoryParticipantName = empMaster.DepositoryParticipantName;
                                    empVersion.Designated = empMaster.Designated;
                                    empVersion.AccountType = empMaster.AccountType;
                                    empVersion.AltMobile = empMaster.AltMobile;
                                    empVersion.Approval = empMaster.Approval;
                                    empVersion.BackoutterminationFlag = empMaster.BackoutterminationFlag;
                                    empVersion.BankAccTypeID = empMaster.BankAccTypeID;
                                    empVersion.ClientID = empMaster.ClientID;
                                    empVersion.CommunicationAddress = empMaster.CommunicationAddress;
                                    empVersion.BackoutterminationNo = empMaster.BackoutterminationNo;
                                    empVersion.CommunicationFlag = empMaster.CommunicationFlag;
                                    empVersion.CommunicationPincode = empMaster.CommunicationPincode;
                                    empVersion.ConfirmationDate = empMaster.ConfirmationDate;
                                    empVersion.ConfirmationStatus = empMaster.ConfirmationStatus;
                                    empVersion.ConfStatus = empMaster.ConfStatus;
                                    empVersion.CostCenter = empMaster.CostCenter;
                                    empVersion.Country = empMaster.Country;
                                    empVersion.CountryDeputedTo = empMaster.CountryDeputedTo;
                                    empVersion.CreatedBy = empMaster.CreatedBy;
                                    empVersion.DematAccountType = empMaster.DematAccountType;
                                    empVersion.Department = empMaster.Department;
                                    empVersion.Designation = empMaster.Designation;
                                    empVersion.DOB = empMaster.DOB;
                                    empVersion.DOJ = empMaster.DOJ;
                                    empVersion.DOSeperation = empMaster.DOSeperation;
                                    empVersion.DPIDNo = empMaster.DPIDNo;
                                    empVersion.EmailID = empMaster.EmailID;
                                    empVersion.EmpID = empMaster.EmpID;
                                    empVersion.EmpName = (empMaster.FirstName ?? "" + empMaster.MiddleName ?? " " + empMaster.LastName ?? "");//empMaster.EmpName;
                                    empVersion.Entity = empMaster.Entity == 0 ? null : empMaster.Entity;
                                    //empVersion.Entity = empMaster.Entity;
                                    empVersion.CreatedDate = empMaster.CreatedDate;
                                    empVersion.FatherName = empMaster.FatherName;
                                    empVersion.FinancialInstID = empMaster.FinancialInstID;
                                    empVersion.FirstName = empMaster.FirstName;
                                    empVersion.Grade = empMaster.Grade;
                                    empVersion.InsiderEmp = empMaster.InsiderEmp;
                                    empVersion.LastName = empMaster.LastName;
                                    empVersion.LWD = empMaster.LWD;
                                    empVersion.Location = empMaster.Location;
                                    empVersion.MaritalStatus = empMaster.MaritalStatus;
                                    empVersion.MiddleName = empMaster.MiddleName;
                                    empVersion.LoginID = empMaster.LoginID;
                                    empVersion.ModifiedBy = empMaster.ModifiedBy;
                                    empVersion.ModifiedDate = empMaster.ModifiedDate;
                                    empVersion.MOSeperation = empMaster.MOSeperation.ToString();
                                    empVersion.NameDPRecord = empMaster.NameDPRecord;
                                    empVersion.Nationality = empMaster.Nationality;
                                    empVersion.OfficialEmailID = empMaster.OfficialEmailID;
                                    empVersion.PANno = empMaster.PANno;
                                    empVersion.Password = empMaster.Password;
                                    empVersion.PermanentAddress = empMaster.PermanentAddress;
                                    empVersion.PermanentPincode = empMaster.PermanentPincode;
                                    empVersion.PersonnelSubarea = empMaster.PersonnelSubarea;
                                    empVersion.PhoneNo = empMaster.PhoneNo;
                                    empVersion.ReasonOfTerminate = empMaster.ReasonOfTerminate;
                                    empVersion.ProfilePicture = empMaster.ProfilePicture;
                                    empVersion.ReportingManager = empMaster.ReportingManager;
                                    empVersion.ReportingManagerEmailID = empMaster.ReportingManagerEmailID;
                                    empVersion.ResidentialStatus = empMaster.ResidentialStatus;
                                    empVersion.SBU = empMaster.SBU;
                                    empVersion.SpouseCountry = empMaster.SpouseCountry;
                                    empVersion.SpouseEmail = empMaster.SpouseEmail;
                                    empVersion.SpouseForeignAddress = empMaster.SpouseForeignAddress;
                                    empVersion.SpouseForeignZipCode = empMaster.SpouseForeignZipCode;
                                    empVersion.SpouseMobileNo = empMaster.SpouseMobileNo;
                                    empVersion.SpouseName = empMaster.SpouseName;
                                    empVersion.SpousePAN = empMaster.SpousePAN;
                                    empVersion.Status = empMaster.Status;
                                    empVersion.VersionNo = VersionNo;

                                }
                            }

                            db.SaveChanges();
                            
                            //nominee
                            var nominee = db.EmployeeNominationDetails.Where(e => e.IsActive == true && e.EmployeeID == getPayroll.EmpCode).ToList();
                            List<EmployeeNominationDetail> nomination = new List<EmployeeNominationDetail>();
                            if (nominee.Count() != 0)
                            {
                                //get existing mapped nominees
                                List<int> nids = new List<int>();
                                nids = db.EmployeeNominationDetails.Where(r => r.EmployeeID == getPayroll.EmpCode && r.IsActive == true).Select(x => x.ID).ToList();
                                List<int?> newnom = new List<int?>();
                                newnom = getPayroll.nominees.Where(x => x.NomineeId != null).Select(x => x.NomineeId).ToList();
                                foreach (int item in nids)
                                {
                                    if (newnom.Contains(item))
                                    {
                                        Nominee updateNominee = getPayroll.nominees.Where(x => x.NomineeId == item).FirstOrDefault();
                                        EmployeeNominationDetail existingnominee = db.EmployeeNominationDetails.Where(r => r.ID == item).FirstOrDefault();
                                        existingnominee.NomineeName = updateNominee.NomineeName;
                                        existingnominee.NomineeAccountNumber = updateNominee.NomineeAccNo;
                                        existingnominee.NomineeDOB = updateNominee.NomineeDOB;
                                        existingnominee.NomineeEmailID = updateNominee.NomineeEmail;
                                        existingnominee.NomineeMobileNo = updateNominee.NomineeMobile;
                                        existingnominee.NomineeNationality = updateNominee.NomineeNationality;
                                        existingnominee.NomineePAN = updateNominee.NomineePAN;
                                        existingnominee.PercentageOfShare = updateNominee.PercentageOfShare;
                                        existingnominee.NomineeRelation = updateNominee.RelationWithEmployee;
                                        existingnominee.NomineeAddress = updateNominee.NomineeAddress;
                                        existingnominee.NomineeCountry = updateNominee.NomineeCountry;
                                        existingnominee.MinorFlag = updateNominee.MinorFlag;
                                        existingnominee.GuardianName = updateNominee.GuardianName;
                                        existingnominee.GuardianPAN = updateNominee.GuardianPAN;
                                        existingnominee.GuardianAadhar = updateNominee.GuardianAadhar;
                                        existingnominee.CreatedBy = 1;
                                        existingnominee.ModifiedBY = 1;
                                        existingnominee.CreatedDate = DateTime.Now;
                                        existingnominee.ModifiedDate = DateTime.Now;
                                        existingnominee.IsActive = true;
                                        existingnominee.IsPrimary = updateNominee.IsPrimary;
                                        db.SaveChanges();
                                        if (updateNominee.GrantList != null)
                                        {
                                            foreach (NominationGrantList grant in updateNominee.GrantList)
                                            {
                                                if (grant.IsChanged == true)
                                                {
                                                    //Added by Shannan, for nominee grant mapping
                                                    db.Database.ExecuteSqlCommand(
                                                  "usp_ResetNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId",
                                                  new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                                  new SqlParameter("NomineeId", existingnominee.ID),
                                                   new SqlParameter("SchemeId", grant.SchemeId)
                                                  );
                                                }
                                            }
                                        }


                                        if (updateNominee.GrantList != null)
                                        {
                                            foreach (NominationGrantList grant in updateNominee.GrantList)
                                            {
                                                if (grant.IsMapped == true && grant.IsChanged == true)
                                                {
                                                    db.Database.ExecuteSqlCommand(
                                      "usp_AddNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId, @PercentMapped, @Status",
                                      new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                      new SqlParameter("NomineeId", existingnominee.ID),
                                      new SqlParameter("SchemeId", grant.SchemeId),
                                      new SqlParameter("PercentMapped", grant.PercentMapped),
                                      new SqlParameter("Status", grant.Status)
                                      );
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        EmployeeNominationDetail existingnominee = db.EmployeeNominationDetails.Where(r => r.ID == item).FirstOrDefault();
                                        //List<EmployeeNominationDetail> en = new List<EmployeeNominationDetail>();
                                        //en = db.EmployeeNominationDetails.Where(r => r.EmployeeID == getPayroll.EmpCode).ToList();
                                        db.EmployeeNominationDetails.Remove(existingnominee);
                                        db.SaveChanges();
                                        db.Database.ExecuteSqlCommand(
                                                  "usp_ResetNominations @TokenNumber, @NomineeId",
                                                  new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                                  new SqlParameter("NomineeId", existingnominee.ID)
                                                  );

                                    }
                                }
                                //Delete previous nominee



                                // add nominee
                                foreach (var n in getPayroll.nominees)
                                {
                                    if (n.NomineeId == null)
                                    {
                                        EmployeeNominationDetail end = new EmployeeNominationDetail()
                                        {
                                            EmployeeID = getPayroll.EmpCode,
                                            NomineeName = n.NomineeName,
                                            NomineeAccountNumber = n.NomineeAccNo,
                                            NomineeDOB = n.NomineeDOB,
                                            NomineeEmailID = n.NomineeEmail,
                                            NomineeMobileNo = n.NomineeMobile,
                                            NomineeNationality = n.NomineeNationality,
                                            NomineePAN = n.NomineePAN,
                                            PercentageOfShare = n.PercentageOfShare,
                                            NomineeRelation = n.RelationWithEmployee,
                                            NomineeAddress = n.NomineeAddress,
                                            NomineeCountry = n.NomineeCountry,
                                            MinorFlag = n.MinorFlag,
                                            GuardianName = n.GuardianName,
                                            GuardianPAN = n.GuardianPAN,
                                            GuardianAadhar = n.GuardianAadhar,
                                            CreatedBy = 1,
                                            ModifiedBY = 1,
                                            CreatedDate = DateTime.Now,
                                            ModifiedDate = DateTime.Now,
                                            IsActive = true,
                                            IsPrimary = n.IsPrimary
                                        };
                                        db.EmployeeNominationDetails.Add(end);
                                        db.SaveChanges();

                                        if (n.GrantList != null)
                                        {
                                            foreach (NominationGrantList grant in n.GrantList)
                                            {
                                                if (grant.IsMapped == true && grant.IsChanged == true)
                                                {
                                                  db.Database.ExecuteSqlCommand(
                                                  "usp_AddNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId, @PercentMapped, @Status",
                                                  new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                                  new SqlParameter("NomineeId", end.ID),
                                                  new SqlParameter("SchemeId", grant.SchemeId),
                                                  new SqlParameter("PercentMapped", grant.PercentMapped),
                                                  new SqlParameter("Status", grant.Status)
                                                  );
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                foreach (var n in getPayroll.nominees)
                                {
                                    EmployeeNominationDetail end = new EmployeeNominationDetail()
                                    {
                                        EmployeeID = getPayroll.EmpCode,
                                        NomineeName = n.NomineeName,
                                        NomineeAccountNumber = n.NomineeAccNo,
                                        NomineeDOB = n.NomineeDOB,
                                        NomineeEmailID = n.NomineeEmail,
                                        NomineeMobileNo = n.NomineeMobile,
                                        NomineeNationality = n.NomineeNationality,
                                        NomineePAN = n.NomineePAN,
                                        PercentageOfShare = n.PercentageOfShare,
                                        NomineeRelation = n.RelationWithEmployee,
                                        NomineeAddress = n.NomineeAddress,
                                        NomineeCountry = n.NomineeCountry,
                                        MinorFlag = n.MinorFlag,
                                        GuardianName = n.GuardianName,
                                        GuardianPAN = n.GuardianPAN,
                                        GuardianAadhar = n.GuardianAadhar,
                                        CreatedBy = 1,
                                        ModifiedBY = 1,
                                        CreatedDate = DateTime.Now,
                                        ModifiedDate = DateTime.Now,
                                        IsActive = true,
                                        IsPrimary = n.IsPrimary
                                    };
                                    db.EmployeeNominationDetails.Add(end);
                                    db.SaveChanges();
                                    if (n.GrantList != null)
                                    {
                                        foreach (NominationGrantList grant in n.GrantList)
                                        {
                                            if (grant.IsMapped == true && grant.IsChanged == true)
                                            {
                                                db.Database.ExecuteSqlCommand(
                                                "usp_AddNominationGrantMapping @TokenNumber, @NomineeId, @SchemeId, @PercentMapped, @Status",
                                                new SqlParameter("TokenNumber", getPayroll.EmpCode),
                                                new SqlParameter("NomineeId", end.ID),
                                                new SqlParameter("SchemeId", grant.SchemeId),
                                                new SqlParameter("PercentMapped", grant.PercentMapped),
                                                new SqlParameter("Status", grant.Status)
                                                );
                                            }
                                        }
                                    }
                                }

                            }
                        }
                    }


                    if (noIns && empExists)
                    {
                        return Ok("Employee already exists!");
                    }
                    else
                    {
                        #region DPChange Alert
                        
                        if (getPayroll.Designated == true)
                        {
                            AlertResponse alertResponse = new AlertResponse();
                            AlertPreClearanceRequest apr = new AlertPreClearanceRequest();
                            apr.TokenNumber = getPayroll.EmpCode;
                            apr.Type = "DPUpdate";
                            alertResponse = SendAlertDPUpdate(apr);
                        }
                        //}
                        #endregion
                        return Ok("Employee details submitted successfuly!");
                    }
                    
                }

            }

            catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
            {
                Exception raise = dbEx;
                foreach (var validationErrors in dbEx.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        string message = string.Format("{0}:{1}",
                            validationErrors.Entry.Entity.ToString(),
                            validationError.ErrorMessage);
                        // raise a new exception nesting  
                        // the current instance as InnerException  
                        raise = new InvalidOperationException(message, raise);
                    }
                }
                throw raise;
            }

        }


        //[Start] Beneficiary Details

        [ActionName("GetBeneficiaryDetails")]
        [HttpPost]
        public IHttpActionResult GetBeneficiaryDetails([FromBody] beneficiarylogreq request)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {

                    List<beneficiarylogres> response = new List<beneficiarylogres>();
                    response = db.Database.SqlQuery<beneficiarylogres>("uspGetDPPANName @TokenID",
                        new SqlParameter("@TokenID", ((object)request.TokenID) ?? DBNull.Value)
                        ).ToList();
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex);
                }
            }
        }

        [ActionName("UpdateBeneficiaryDet")]
        [HttpPost]
        public IHttpActionResult UpdateBeneficiaryDet([FromBody] BeneficiaryRequest request)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {

                    db.Database.ExecuteSqlCommand(
                    "uspAddBenDematDetails @Dematid,@FirstHolderPAN,@SecondHolderPAN,@SecondHolderDPName,@ThirdHolderPAN" +
                    ",@ThirdHolderDPName,@CMLDoc",
                        new SqlParameter("Dematid", request.DematID),
                        new SqlParameter("FirstHolderPAN", (object)request.FirstHolderPAN ?? DBNull.Value),
                        new SqlParameter("SecondHolderPAN", (object)request.SecondHolderPAN ?? DBNull.Value),
                        new SqlParameter("SecondHolderDPName", (object)request.SecondHolderDPName ?? DBNull.Value),
                        new SqlParameter("ThirdHolderPAN", (object)request.ThirdHolderPAN ?? DBNull.Value),
                        new SqlParameter("ThirdHolderDPName", (object)request.ThirdHolderDPName ?? DBNull.Value),
                        new SqlParameter("CMLDoc", (object)request.CMLDoc ?? DBNull.Value)
                        );
                    return Ok("Employee details submitted successfuly! ");
                }
                catch (Exception ex)
                {
                    return InternalServerError(new Exception("Kindly fill demat details details."));
                }
            }
        }

        //[ActionName("UploadAnnexurePDF")]
        //[HttpPost]
        //public IHttpActionResult UploadAnnexurePDF([FromBody] AnnexureReq request)
        //{

        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    else
        //    {
        //        try
        //        {

        //            db.Database.ExecuteSqlCommand(
        //            "uspAddAnnexureDocPDF @AnnualReport,@DisclosureDoc,@FAQ,@UnauditedReport",
        //                // new SqlParameter("AnnexureYear", (object)request.AnnexureYear ?? DBNull.Value),
        //                new SqlParameter("AnnualReport", (object)request.AnnualReport ?? DBNull.Value),
        //                new SqlParameter("DisclosureDoc", (object)request.DisclosureDoc ?? DBNull.Value),
        //                new SqlParameter("FAQ", (object)request.FAQ ?? DBNull.Value),
        //                new SqlParameter("UnauditedReport", (object)request.UnauditedReport ?? DBNull.Value)
        //                );
        //            return Ok("Annexure Documents uploaded successfuly! ");
        //        }
        //        catch (Exception ex)
        //        {
        //            return InternalServerError(new Exception("Files Not uploaded"));
        //        }
        //    }
        //}


        [AllRolesAuthorization(new int[] { 1, 3 })]
        [HttpPost]
        [ActionName("UploadAnnexurePDF")]
        public async Task<IHttpActionResult> UploadAnnexurePDF()
        {
            if (!Request.Content.IsMimeMultipartContent())
                return BadRequest("Unsupported media type");

            var provider = new MultipartMemoryStreamProvider();
            await Request.Content.ReadAsMultipartAsync(provider);

            // Read files by name
            var annualReport = provider.Contents.FirstOrDefault(c => c.Headers.ContentDisposition.Name.Trim('\"') == "AnnualReport");
            var disclosureDoc = provider.Contents.FirstOrDefault(c => c.Headers.ContentDisposition.Name.Trim('\"') == "DisclosureDoc");
            var faq = provider.Contents.FirstOrDefault(c => c.Headers.ContentDisposition.Name.Trim('\"') == "FAQ");
            var unauditedReport = provider.Contents.FirstOrDefault(c => c.Headers.ContentDisposition.Name.Trim('\"') == "UnauditedReport");

            var grantDatePart = provider.Contents.FirstOrDefault(c => c.Headers.ContentDisposition.Name.Trim('"') == "GrantDate");

            var SchemeName = provider.Contents.FirstOrDefault(c => c.Headers.ContentDisposition.Name.Trim('"') == "SchemeName");
            
            byte[] annualReportBytes = annualReport != null ? await annualReport.ReadAsByteArrayAsync() : null;
            byte[] disclosureDocBytes = disclosureDoc != null ? await disclosureDoc.ReadAsByteArrayAsync() : null;
            byte[] faqBytes = faq != null ? await faq.ReadAsByteArrayAsync() : null;
            byte[] unauditedReportBytes = unauditedReport != null ? await unauditedReport.ReadAsByteArrayAsync() : null;

            string SchemeNameString = SchemeName != null ? await SchemeName.ReadAsStringAsync() : null;
            string grantDateString = grantDatePart != null ? await grantDatePart.ReadAsStringAsync() : null;
            
            DateTime grantDate;
            if (!DateTime.TryParse(grantDateString, out grantDate))
                return BadRequest("Invalid GrantDate");

            try
            {
                db.Database.ExecuteSqlCommand(
                    "exec uspAddAnnexureDocPDF @GrantDate, @SchemeName, @AnnualReport, @DisclosureDoc, @FAQ, @UnauditedReport",
                    new SqlParameter("@GrantDate", grantDate),
                    new SqlParameter("@SchemeName", SchemeNameString),
                    new SqlParameter
                    {
                        ParameterName = "@AnnualReport",
                        SqlDbType = SqlDbType.VarBinary,
                        Value = (object)annualReportBytes ?? DBNull.Value
                    },
                    new SqlParameter
                    {
                        ParameterName = "@DisclosureDoc",
                        SqlDbType = SqlDbType.VarBinary,
                        Value = (object)disclosureDocBytes ?? DBNull.Value
                    },
                    new SqlParameter
                    {
                        ParameterName = "@FAQ",
                        SqlDbType = SqlDbType.VarBinary,
                        Value = (object)faqBytes ?? DBNull.Value
                    },
                    new SqlParameter
                    {
                        ParameterName = "@UnauditedReport",
                        SqlDbType = SqlDbType.VarBinary,
                        Value = (object)unauditedReportBytes ?? DBNull.Value
                    }
                );

                return Ok("Annexure Documents uploaded successfully!");
            }
            catch (Exception ex)
            {
                return InternalServerError(new Exception("Files not uploaded: " + ex.Message));
            }
        }

        [AllRolesAuthorization(new int[] { 1, 2, 3, 8, 9, 10, 11 })]
        [ActionName("GetAllAnnexurePDFs")]
        [HttpPost]
        public IHttpActionResult GetAllAnnexurePDFs([FromBody] AnnexureReq request)
        {
            try
            {

                //var rows = db.Database.SqlQuery<AnnexurePDFResponse>("uspGetAllAnnexurePDFs @roleId, @TokenNumber",
                //    new SqlParameter("@roleId",request.Roleid),
                //    new SqlParameter("@TokenNumber", request.TokenNumber)
                //    ).ToList();

                //if (!rows.Any())
                //    return NotFound();

                var rows = db.Database.SqlQuery<AnnexurePDFResponse>("uspGetAllAnnexurePDFs @roleId, @TokenNumber",
                    new SqlParameter("@roleId", request.Roleid),
                    new SqlParameter("@TokenNumber", request.TokenNumber)
                    )?.ToList(); // Use null-conditional operator

                if (rows == null || !rows.Any())
                {
                   return Ok(new Dictionary<string, object>()); // Return empty dictionary instead of NotFound
                }
                // Group by year and prepare final response
                var grouped = rows
                    .GroupBy(r => r.AnnexureYear)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(doc => new
                        {
                            doc.GrantDate,
                            doc.SchemeName
                        //doc.AnnexureYear,
                        //doc.DisclosureDoc,
                        //doc.FAQ,
                        //doc.UnauditedReport
                    }).ToList()
                    );

                return Ok(grouped);
               
            }
            catch (Exception ex)
            {
                // Log the exception to Debug output or return full message temporarily
                return InternalServerError(new Exception("Error fetching details: " + ex.Message));
            }
        }

        [AllRolesAuthorization(new int[] { 1, 2, 3, 8, 9, 10, 11 })]
        [ActionName("GetIndividualAnnexPDF")]
        [HttpPost]
        public IHttpActionResult GetIndividualAnnexPDF([FromBody] AnnexurePDFRequest request)
        {
            try
            {
                var doc = db.Database.SqlQuery<AnnexureIndividualPDFResponse>("uspIndividualAnnexurePDF @AnnexureYear,@GrantDate,@DocName,@SchemeName",
                        new SqlParameter("@AnnexureYear", ((object)request.AnnexureYear) ?? DBNull.Value),
                        new SqlParameter("@GrantDate", ((object)request.GrantDate.Date) ?? DBNull.Value),
                        new SqlParameter("@DocName", ((object)request.DocName) ?? DBNull.Value),
                        new SqlParameter("@SchemeName", ((object)request.SchemeName) ?? DBNull.Value)
                        ).ToList();

                return Ok(doc);
            }

            catch (Exception ex)
            {
                // Log the exception to Debug output or return full message temporarily
                return InternalServerError(new Exception("Error fetching document: " + ex.Message));
            }

        }


        //[ActionName("GetAllAnnexurePDFs")]
        //[HttpPost]
        //public IHttpActionResult GetAllAnnexurePDFs()
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    try
        //    {
        //        AnnexurePDFResponse result = db.Database.SqlQuery<AnnexurePDFResponse>(
        //            "uspGetAllAnnexurePDFs"
        //        ).FirstOrDefault();

        //        if (result == null)
        //        {
        //            return NotFound();
        //        }

        //        // Send raw binary (byte[] inside JSON)
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return InternalServerError(ex);
        //    }
        //}



        [ActionName("GetBeneficiaryLog")]
        [HttpPost]
        public IHttpActionResult GetBeneficiaryLog([FromBody] beneficiarylogreq request)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {

                    List<beneficiarylogres> response = new List<beneficiarylogres>();
                    response = db.Database.SqlQuery<beneficiarylogres>("uspGetBeneficiaryLog @TokenID",
                        new SqlParameter("@TokenID", ((object)request.TokenID) ?? DBNull.Value)
                        ).ToList();
                    return Ok(response);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex);
                }
            }
        }

        [ActionName("GetTrustBeneficiaryApproval")]
        [HttpPost]
        public IHttpActionResult GetTrustBeneficiaryApproval([FromBody] GetApproval request)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    GetPen getPen = new GetPen();
                    List<GetPendingNew> getResponseP = new List<GetPendingNew>();
                    getResponseP = db.Database.SqlQuery<GetPendingNew>(
                                        "uspGetListPendingApproval_Beneficiary @PageNo,@Search,@BenStatus",
                                 new SqlParameter("@PageNo", (object)request.PageNo ?? DBNull.Value),
                                 new SqlParameter("@Search", (object)request.Search ?? DBNull.Value),
                                 new SqlParameter("@BenStatus", (object)request.BenStatus ?? DBNull.Value)
                                        ).ToList();

                    if (getResponseP.Count > 0)
                    {
                        getPen.getPendingNew = getResponseP;
                        getPen.Message = "Success";
                        getPen.Count = Convert.ToInt32(getResponseP[0].TotalRows);

                    }

                    else
                    {
                        getPen.getPendingNew = null;
                        getPen.Count = 0;
                        getPen.Message = "No record found";
                    }

                    return Ok(getPen);
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex.InnerException);
                }
            }
        }


        [ActionName("UpdateTrustBeneficiaryDet")]
        [HttpPost]
        public IHttpActionResult UpdateTrustBeneficiaryDet([FromBody] beneficiarylogreq request)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {

                    db.Database.ExecuteSqlCommand(
                    "TrustApproval_DematBeneficiary @DematID,@Status,@RejectReason",
                        new SqlParameter("Dematid", request.DematID),
                        new SqlParameter("Status", request.Status),
                        new SqlParameter("RejectReason", request.RejectReason));
                    return Ok("Beneficiary details updated successfuly!");
                }
                catch (Exception ex)
                {
                    return InternalServerError(ex);
                }
            }
        }



        //[END] Beneficiary Details
    }

}