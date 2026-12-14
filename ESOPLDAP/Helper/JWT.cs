using ESOP.Models;
using ESOPLDAP;
using Jose;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
namespace ESOP.Helper
{
    public class JWT
    {
        esopdbEntities db = new esopdbEntities();
        public string createNewToken(string sub, string device)
        {
            int expiresTimestamp;
            DateTime now = DateTime.Now;
            string tokenid = sub;
            sub = Convert.ToBase64String(Encoding.UTF8.GetBytes(sub + "_" + now.ToString()));
            db.Database.ExecuteSqlCommand("usp_updateLoginToken @LoginToken,@TokenId,@DeviceId",
                        new SqlParameter("LoginToken", sub),
                        new SqlParameter("TokenId", tokenid),
                        new SqlParameter("DeviceId", device)
                        );
            DateTime expiresDateTime = now.AddMinutes(Int32.Parse(ConfigurationManager.AppSettings["DefaultTimeoutInMinutes"]));

            expiresTimestamp = (Int32)(expiresDateTime.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;
            var payload = new Dictionary<string, object>()
            {
                { "sub", sub },
                { "device", device},
                { "iss", ConfigurationManager.AppSettings["Issuer"] },
                { "exp", expiresTimestamp }
            };
            string token = Jose.JWT.Encode(payload, Encoding.ASCII.GetBytes(ConfigurationManager.AppSettings["JWTSecret"]), JwsAlgorithm.HS256);
            return token;
        }

        public string createToken(string sub, string device)
        {
            int expiresTimestamp;
            if (string.IsNullOrEmpty(sub))
            {
                sub = "0";
            }
            if(string.IsNullOrEmpty(device))
            {
                device = "0";
            }
            DateTime expiresDateTime = DateTime.Now.AddMinutes(Int32.Parse(ConfigurationManager.AppSettings["DefaultTimeoutInMinutes"]));

            //db.Database.ExecuteSqlCommand("usp_refreshLogin @TokenId,@DeviceId",
            //           new SqlParameter("TokenId", sub),
            //           new SqlParameter("DeviceId", device)
            //           );

            var guid = Convert.ToString(Guid.NewGuid());

            db.Database.ExecuteSqlCommand("usp_refreshLoginnew @TokenId,@DeviceId",
                      new SqlParameter("TokenId", sub),
                      new SqlParameter("DeviceId", guid)
                      );


            expiresTimestamp = (Int32)(expiresDateTime.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;
            var payloadraw = new Dictionary<string, object>()
            {
                { "sub", sub },{ "device", guid},{ "iss", ConfigurationManager.AppSettings["Issuer"] }, { "exp", expiresTimestamp }
            };
            string json = JsonConvert.SerializeObject(payloadraw, Formatting.None);
            byte[] bytes = Encoding.UTF8.GetBytes(json);
            string payload = Convert.ToBase64String(bytes);
            string token = Jose.JWT.Encode(payload, Encoding.ASCII.GetBytes(ConfigurationManager.AppSettings["JWTSecret"]), JwsAlgorithm.HS256);

            var emp = db.EmployeeMasters.Where(o => o.LoginID == sub && o.IsActive == true).ToList().FirstOrDefault();
            if (emp != null)
            {
                //emp.AuthorisationTokenId = token;
                //db.Entry(emp).Property(u => u.AuthorisationTokenId).IsModified = true;
                //db.Configuration.ValidateOnSaveEnabled = false;
                //db.SaveChanges();
            }
            return token;
        }

        public string authenticateToken(string token, out string refreshedtoken,string userName,string deviceNumber) {
            refreshedtoken = "";
            try
            {
                esopdbEntities db = new esopdbEntities(); 
                string json = Jose.JWT.Decode(token, Encoding.ASCII.GetBytes(ConfigurationManager.AppSettings["JWTSecret"]));
                Payload payload = JsonConvert.DeserializeObject<Payload>(json);
                string subraw = Encoding.UTF8.GetString(Convert.FromBase64String(payload.sub));
                /*
                if (userName == payload.sub && deviceNumber  == payload.device)
                {
                    DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
                    dtDateTime = dtDateTime.AddSeconds(payload.exp);
                    if (dtDateTime >= DateTime.Now)
                    {
                        refreshedtoken = createToken(payload.sub, payload.device);
                        return "valid";
                    }
                    else
                    {
                        return "expired";
                    }
                }
                else
                  return  "UnAuthorized";
                  */
                if (subraw.Split('_').Length == 2)
                {
                    if (subraw.Split('_')[0] == userName && deviceNumber == payload.device)
                    {
                        System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
                        List<int> tc = new List<int>();
                        tc = db.Database.SqlQuery<int>(
                                        "usp_checkLoginToken @LoginToken,@TokenId,@DeviceId",
                                        new SqlParameter("LoginToken", payload.sub),
                                        new SqlParameter("TokenId", userName),
                                        new SqlParameter("DeviceId", payload.device)
                                        ).ToList();
                        if (tc != null)
                        {
                            if (tc[0] == 1)
                            {
                                dtDateTime = dtDateTime.AddSeconds(payload.exp);
                                if (dtDateTime >= DateTime.Now)
                                {
                                    refreshedtoken = createToken(payload.sub, payload.device);

                                    return "valid";
                                }
                                else
                                {
                                    return "expired";
                                }
                            }
                            else
                            {
                                return "invalid";
                            }
                        }
                        else
                        {
                            return "invalid";
                        }
                    }
                    else
                    {
                        return "invalid";
                    }
                }
                else
                {
                    return "invalid";
                }
            }
            catch (JoseException ex)
            {
                return "invalid";
            }
            catch (Exception ex)
            {
                return "invalid";
            }
        }

        public string authenticateTokenOnly(string token, out string refreshedtoken, string userName, string deviceNumber)
        {
            refreshedtoken = "";
            try
            {
                esopdbEntities db = new esopdbEntities();
                string json = Jose.JWT.Decode(token.Remove(0, 7), Encoding.ASCII.GetBytes(ConfigurationManager.AppSettings["JWTSecret"]));
                byte[] bytes = Convert.FromBase64String(json);
                Payload payload = JsonConvert.DeserializeObject<Payload>(Encoding.UTF8.GetString(bytes));
                string subraw = payload.sub;



                /*
                if (userName == payload.sub && deviceNumber  == payload.device)
                {
                    DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
                    dtDateTime = dtDateTime.AddSeconds(payload.exp);
                    if (dtDateTime >= DateTime.Now)
                    {
                        refreshedtoken = createToken(payload.sub, payload.device);
                        return "valid";
                    }
                    else
                    {
                        return "expired";
                    }
                }
                else
                  return  "UnAuthorized";
                  */
                if (subraw.Split('_').Length > 0)
                {
                    if (subraw.Split('_')[0].ToLower() == userName.ToLower())
                    {
                        System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
                        List<int> tc = new List<int>();

                        //tc = db.Database.SqlQuery<int>(
                        //                "usp_checkLoginToken @LoginToken,@TokenId",
                        //                new SqlParameter("LoginToken", userName),
                        //                new SqlParameter("TokenId", userName)
                        //                ).ToList();


                        tc = db.Database.SqlQuery<int>(
                                        "usp_checkLoginTokennew @LoginToken, @TokenId",
                                        new SqlParameter("LoginToken", payload.device),// for sso unique id
                                        new SqlParameter("TokenId", userName)
                                        ).ToList();

                        if (tc != null)
                        {
                            if (tc[0] == 1)
                            {
                                dtDateTime = dtDateTime.AddSeconds(payload.exp);
                                if (dtDateTime >= DateTime.Now)
                                {
                                    //refreshedtoken = createToken(payload.sub, payload.device);

                                    return "valid";
                                }
                                else
                                {
                                    List<int> sso = new List<int>();
                                    sso = db.Database.SqlQuery<int>(
                                    "sp_updatessoid @Device,@TokenId",
                                    new SqlParameter("Device", payload.device),// for sso unique id
                                    new SqlParameter("TokenId", userName)
                                    ).ToList();
                                    return "expired";
                                }
                            }
                            else
                            {
                                return "invalid";
                            }
                        }
                        else
                        {
                            return "invalid";
                        }
                    }
                    else
                    {
                        return "invalid";
                    }
                }
                else
                {
                    return "invalid";
                }
            }
            catch (JoseException ex)
            {
                return "invalid";
            }
            catch (Exception ex)
            {
                return "invalid";
            }
        }

        public string createRefreshToken(string sub, string device, string oldToken)
        {

            string oldjson = Jose.JWT.Decode(oldToken.Remove(0, 7), Encoding.ASCII.GetBytes(ConfigurationManager.AppSettings["JWTSecret"]));
            byte[] oldbytes = Convert.FromBase64String(oldjson);
            Payload oldpayload = JsonConvert.DeserializeObject<Payload>(Encoding.UTF8.GetString(oldbytes));
            int expiresTimestamp;
            if (string.IsNullOrEmpty(sub))
            {
                sub = "0";
            }
            if (string.IsNullOrEmpty(device))
            {
                device = "0";
            }
            TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            DateTime indianTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE);
            DateTime expiresDateTime = DateTime.Now;
            indianTime = indianTime.AddMinutes(double.Parse(ConfigurationManager.AppSettings["DefaultTimeoutInMinutes"]));

            //xpiresDateTime = expiresDateTime.AddMinutes(5256);

            db.Database.ExecuteSqlCommand("usp_refreshLogin @TokenId,@DeviceId",
                       new SqlParameter("TokenId", sub),
                       new SqlParameter("DeviceId", device)
                       );

            expiresTimestamp = (Int32)(indianTime.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;
            var payloadraw = new Dictionary<string, object>()
            {
                { "sub", sub },{ "device", oldpayload.device},{ "iss", ConfigurationManager.AppSettings["Issuer"] }, { "exp", expiresTimestamp }
            };
            string json = JsonConvert.SerializeObject(payloadraw, Formatting.None);
            byte[] bytes = Encoding.UTF8.GetBytes(json);
            string payload = Convert.ToBase64String(bytes);
            string token = Jose.JWT.Encode(payload, Encoding.ASCII.GetBytes(ConfigurationManager.AppSettings["JWTSecret"]), JwsAlgorithm.HS256);

            var emp = db.EmployeeMasters.Where(o => o.LoginID == sub && o.IsActive == true).ToList().FirstOrDefault();
            if (emp != null)
            {
                //emp.AuthorisationTokenId = token;
                //db.Entry(emp).Property(u => u.AuthorisationTokenId).IsModified = true;
                //db.Configuration.ValidateOnSaveEnabled = false;
                //db.SaveChanges();
            }
            return token;
        }
    }
}