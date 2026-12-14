using ESOP.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static ESOP.Models.FAQBindingModel;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] { 1, 2,3,4,5,6,7,8, 9, 10, 11 })]
    public class FAQController : ApiController
    {
        esopdbEntities db = new esopdbEntities();
        [ActionName("GetFAQ")]
        [HttpPost]
        public IHttpActionResult GetFAQ([FromBody]GetFAQ getFAQ)
        {
            try
            {
                List<EmployeeMaster> emplist = new List<EmployeeMaster>();

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                else
                {
                    //var faq = (from fm in db.FAQMasters
                    //           join fmap in db.FAQMappings on fm.ID equals fmap.FAQID
                    //           // join rolemap in db.RoleMappings on fmap.RoleID equals rolemap.RoleID
                    //           // where (rolemap.EmpID== getFAQ.EId) 
                    //           where (fm.IsActive == true)
                    //           select new
                    //           {
                    //               fm.Question,
                    //               fm.Answer,
                    //               fm.ID
                    //           }).ToList().GroupBy(p => p.ID);
                    var faq = (from fm in db.FAQMasters.Where(x => x.IsActive == true)
                               select new
                               {
                                   fm.ID,
                                   fm.Question,
                                   fm.Answer

                               }).ToList();
                    //int iPageSize = 10;

                    // var PagedData = faq.OrderByDescending(c => c.ID).Skip((int.Parse(getFAQ.PageNo.ToString()) - 1) * iPageSize).Take(iPageSize).ToList();


                    //List<GetAllFAQ> lstFAQ = faq.AsEnumerable().Select(
                    //    o => new GetAllFAQ
                    //    { Id = o.ID,
                    //      Question = o.Question,
                    //      Answer=o.Answer                           
                    //    }
                    //    ).ToList();

                    return Ok(faq);
                }
            }
            catch (Exception ex)
            {
                getFAQ.statusMessage = "Error while fetching FAQ list" + Environment.NewLine + "Error :" + ex.Message;
                return BadRequest();
            }
        }


        [ActionName("CreateFAQ")]
        [HttpPost]
        public IHttpActionResult CreateFAQ([FromBody]CreateFAQ faq)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                else
                {                    
                    FAQMaster faqM = new FAQMaster();
                    faqM.Question = faq.Question;
                    faqM.Answer = faq.Answer;
                    faqM.IsActive = true;
                    faqM.CreatedBy = 1;
                    faqM.ModifiedBy = 0;
                    faqM.CreatedDate = DateTime.Now;
                    faqM.ModifiedDate = DateTime.Now;
                        db.FAQMasters.Add(faqM);
                        db.SaveChanges();
                        int id = faqM.ID;
                        FAQMapping faqMap = new FAQMapping();
                        for (int i = 0; i < faq.roleID.Length; i++)
                        {
                            faqMap.RoleID = faq.roleID[i];
                            faqMap.FAQID = id;
                            faqMap.IsActive = true;
                            faqMap.CreatedBy = 1;
                            faqMap.ModifiedBy = 0;
                            faqMap.CreatedDate = DateTime.Now;
                            faqMap.ModifiedDate = DateTime.Now;
                            db.FAQMappings.Add(faqMap);
                            db.SaveChanges();
                        }
                    faq.status = 1;
                    faq.statusMessage = "FAQ Created Successfully!!";
                }
            }
            catch (Exception ex)
            {
                faq.status = 0;
                faq.statusMessage = "There was an error in Login";

            }
            return Ok(faq);


        }
    }
}