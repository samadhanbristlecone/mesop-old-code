using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static ESOPLDAP.Models.SAPIntegrationModel;

namespace ESOPLDAP.Controllers
{
    public class IntegrationController : ApiController
    {
        esopdbEntities db = new esopdbEntities();
        //SAPFIPush  
        #region PaymentDetails

        [HttpPost, ActionName("SAPFIPush")]
        public IHttpActionResult SAPFIPush([FromBody]SAPType req)
        {
            var SAPResponse = new SAPResponse();
            try
            {

                if (!ModelState.IsValid)
                {
                    SAPResponse = new SAPResponse() { ID = 0, ResponseData = ModelState, Message = "Error" }; return Ok(new SAPResponse());

                }
                if (req.Type == "ChequeDeposit")
                {
                    SAPGetChequeDetails cd = new SAPGetChequeDetails();
                    cd.CompanyCode = "9011";
                    cd.DocumentType = "DZ";
                    cd.DocumentDate = Convert.ToDateTime("07/13/2019");
                    cd.PostingDate = Convert.ToDateTime("07/13/2019");
                    cd.CurrencyCode = "INR";
                    cd.DocumentHeader = "";
                    cd.ReferenceKey = "";
                    cd.DebitCreditIndicator = "Credit";
                    cd.GeneralLedgerAccount = "13910712";
                    cd.AssignmentField = "TokenNo";
                    cd.ItemText = "";
                    cd.ProfitCenter = "ESOPFUND";
                    cd.AmountInDocumentCurrency = "100.00";
                    cd.CostCenter = "";
                    cd.Segment = "";

                    if (cd != null)
                    {

                        SAPResponse = new SAPResponse()
                        {
                            ID = 1,
                            ResponseData = cd,
                            Message = "Success"
                        };

                    }
                    return Ok(SAPResponse);
                }

                else if (req.Type == "Payment Details")
                {
                    var Result = db.Database.SqlQuery<SAPGetPaymentDeatils>("sp_SAPGetPaymentDeatils").ToList();
                    if (Result != null)
                    {

                        SAPResponse = new SAPResponse()
                        {
                            ID = 1,
                            ResponseData = Result,
                            Message = "Success"
                        };

                    }
                    return Ok(SAPResponse);
                }
                else
                {
                    SAPResponse = new SAPResponse() { ID = 0, ResponseData = null, Message = "Data not found" };
                    return Ok(SAPResponse);
                }

            }

            catch (Exception ex)
            {
                SAPResponse = new SAPResponse() { ID = 0, ResponseData = null, Message = ex.Message }; return Ok(new SAPResponse());

            }
        }

        #endregion
    }
}
