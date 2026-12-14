using ESOP.Helper;
using ESOP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })]
    public class MasterController : ApiController
    {
        esopdbEntities db = new esopdbEntities();

        [ActionName("SearchEmployee")]
        [HttpPost]
        public IHttpActionResult SearchEmployee([FromBody]EmpModel empModel)
        {
            List<MasterEmpModel> emplist = new List<MasterEmpModel>();

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                var emp = db.EmployeeMasters.Where(x => (x.FirstName.StartsWith(empModel.Name)) && x.IsActive == true).ToList();
                foreach(var item in emp)
                {
                    MasterEmpModel master =new MasterEmpModel();
                    master.EmpID = item.EmpID;
                    master.Id = item.Id;
                    master.Name = item.FirstName + " " + item.LastName;
                    master.LoginID = item.LoginID;
                    emplist.Add(master);
                }
                
                return Ok(emplist);
            }
        }

        [ActionName("SearchScheme")]
        [HttpPost]
        public IHttpActionResult SearchScheme([FromBody]MasterSchemeModel schemeModel)
        {
            List<MasterSchemeModel> schemelist = new List<MasterSchemeModel>();

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                var scheme = db.SchemeMasters.Where(x => x.SchemeName.Contains(schemeModel.SchemeName) && x.IsActive == true).ToList();
                foreach (var item in scheme)
                {
                    MasterSchemeModel master = new MasterSchemeModel();
                    master.Id = item.SchemeID;
                    master.SchemeName = item.SchemeName;
                    schemelist.Add(master);
                }

                return Ok(schemelist);
            }
        }


    }
}
