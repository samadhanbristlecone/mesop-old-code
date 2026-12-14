using ESOP.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using static ESOP.Models.TrustBindingModel;

namespace ESOP.Controllers
{
    [BasicAuthantication]
    [BasicAction]
    [AllRolesAuthorization(new int[] {3, 2, 8, 9, 10, 11 })]
    public class TrustProfileController : ApiController
    {
        esopdbEntities db = new esopdbEntities();


        [ActionName("GetTrustProfile")]
        [HttpPost]
        public IHttpActionResult GetTrustProfile(HttpRequestMessage requestMessage, [FromBody]GetProfile getP)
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
                                 "usp_checkUserTrust @Username",
                                 new SqlParameter("@Username", r.ElementAt(0))
                                 ).FirstOrDefault())
                    {
                        return BadRequest();
                    }

                    else
                    {
                        GetProfileResponse getResponse = new GetProfileResponse();
                        var command = db.Database.Connection.CreateCommand();
                        command.CommandText = "[dbo].[GetTrustProfile]";
                        command.CommandType = CommandType.StoredProcedure;

                        DbParameter param = command.CreateParameter();
                        param.ParameterName = "@Token_No";
                        param.DbType = DbType.String;
                        param.Direction = ParameterDirection.Input;
                        param.Value = getP.TokenNo;

                        command.Parameters.Add(param);

                        db.Database.Connection.Open();
                        var reader = command.ExecuteReader();

                        List<TrustProfile> trustProfiles = new List<TrustProfile>();
                        trustProfiles = ((IObjectContextAdapter)db)
                        .ObjectContext
                        .Translate<TrustProfile>(reader).ToList();

                        if (trustProfiles.Count != 0)
                        {
                            trustProfiles = trustProfiles.ToList();
                        }

                        reader.NextResult();

                        List<Trustee> trustees = new List<Trustee>();
                        trustees = ((IObjectContextAdapter)db)
                        .ObjectContext
                        .Translate<Trustee>(reader).ToList();

                        if (trustees.Count != 0)
                        {
                            trustees = trustees.ToList();
                        }

                        reader.NextResult();

                        List<Contacts> contacts = new List<Contacts>();
                        contacts = ((IObjectContextAdapter)db)
                        .ObjectContext
                        .Translate<Contacts>(reader).ToList();

                        if (contacts.Count != 0)
                        {
                            contacts = contacts.ToList();
                        }

                        reader.NextResult();

                        List<Signatory> signatories = new List<Signatory>();
                        signatories = ((IObjectContextAdapter)db)
                        .ObjectContext
                        .Translate<Signatory>(reader).ToList();

                        if (signatories.Count != 0)
                        {
                            signatories = signatories.ToList();
                        }

                        reader.NextResult();
                        List<Demat> demats = new List<Demat>();
                        demats = ((IObjectContextAdapter)db)
                        .ObjectContext
                        .Translate<Demat>(reader).ToList();

                        if (demats.Count != 0)
                        {
                            demats = demats.ToList();
                        }

                        reader.NextResult();
                        List<Client> clients = new List<Client>();
                        clients = ((IObjectContextAdapter)db)
                        .ObjectContext
                        .Translate<Client>(reader).ToList();

                        if (clients.Count != 0)
                        {
                            clients = clients.ToList();
                        }

                        reader.NextResult();

                        List<Entity> entities = new List<Entity>();
                        entities = ((IObjectContextAdapter)db)
                        .ObjectContext
                        .Translate<Entity>(reader).ToList();

                        if (entities.Count != 0)
                        {
                            entities = entities.ToList();
                        }

                        getResponse.trustProfiles = trustProfiles;
                        getResponse.trustees = trustees;
                        getResponse.contacts = contacts;
                        getResponse.signatories = signatories;
                        getResponse.demats = demats;
                        getResponse.clients = clients;
                        getResponse.entities = entities;
                        return Ok(getResponse);
                    }
                }

                else
                {
                    return BadRequest();
                }
            }
        }
    }
}