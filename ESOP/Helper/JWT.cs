using ESOP.Models;
using Jose;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
namespace ESOP.Helper
{
    public class JWT
    {
        public class passwordEncryptDecrypt
        {
            static readonly string PasswordHash = "P@@Sw0rd";
            static readonly string SaltKey = "S@LT&P@@sW0rDkEY";
            static readonly string VIKey = "@1B2c3D4e5F6g7H8";

            static readonly String secretKey = "S@LT&KEY";
            static readonly String initVec = "@1B2c3D4e5F6g7H8";

            public static string Encrypt(string plainText)
            {
                byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);

                byte[] keyBytes = new Rfc2898DeriveBytes(PasswordHash, Encoding.ASCII.GetBytes(SaltKey)).GetBytes(256 / 8);
                var symmetricKey = new RijndaelManaged() { Mode = CipherMode.CBC, Padding = PaddingMode.Zeros };
                var encryptor = symmetricKey.CreateEncryptor(keyBytes, Encoding.ASCII.GetBytes(VIKey));

                byte[] cipherTextBytes;

                using (var memoryStream = new MemoryStream())
                {
                    using (var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
                        cryptoStream.FlushFinalBlock();
                        cipherTextBytes = memoryStream.ToArray();
                        cryptoStream.Close();
                    }
                    memoryStream.Close();
                }
                return Convert.ToBase64String(cipherTextBytes);
            }

            public static string Decrypt(string encryptedText)
            {
                byte[] cipherTextBytes = Convert.FromBase64String(encryptedText);
                byte[] keyBytes = new Rfc2898DeriveBytes(PasswordHash, Encoding.ASCII.GetBytes(SaltKey)).GetBytes(256 / 8);
                var symmetricKey = new RijndaelManaged() { Mode = CipherMode.CBC, Padding = PaddingMode.None };

                var decryptor = symmetricKey.CreateDecryptor(keyBytes, Encoding.ASCII.GetBytes(VIKey));
                var memoryStream = new MemoryStream(cipherTextBytes);
                var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read);
                byte[] plainTextBytes = new byte[cipherTextBytes.Length];

                int decryptedByteCount = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length);
                memoryStream.Close();
                cryptoStream.Close();
                return Encoding.UTF8.GetString(plainTextBytes, 0, decryptedByteCount).TrimEnd("\0".ToCharArray());
            }

            public static String AES_decrypt(string encrypted)
            {
                byte[] encryptedBytes = Convert.FromBase64String(encrypted);
                AesCryptoServiceProvider aes = new AesCryptoServiceProvider();
                //aes.BlockSize = 128; Not Required
                //aes.KeySize = 256; Not Required
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = Encoding.UTF8.GetBytes(secretKey); //PSVJQRk9QTEpNVU1DWUZCRVFGV1VVT0 =
                aes.IV = Encoding.UTF8.GetBytes(initVec); //2314345645678765
                ICryptoTransform crypto = aes.CreateDecryptor(aes.Key, aes.IV);
                byte[] secret = crypto.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
                crypto.Dispose();
                return System.Text.ASCIIEncoding.ASCII.GetString(secret);
            }


            public static string EncryptStringAES(string plainText)
            {
                var keybytes = Encoding.UTF8.GetBytes(SaltKey);
                var iv = Encoding.UTF8.GetBytes(VIKey);

                var encryptedFromJavascript = EncryptStringToBytes(plainText, keybytes, iv);
                return Convert.ToBase64String(encryptedFromJavascript);
            }

            public static byte[] EncryptStringToBytes(string plainText, byte[] key, byte[] iv)
            {
                // Check arguments.  
                if (plainText == null || plainText.Length <= 0)
                {
                    throw new ArgumentNullException("plainText");
                }
                if (key == null || key.Length <= 0)
                {
                    throw new ArgumentNullException("key");
                }
                if (iv == null || iv.Length <= 0)
                {
                    throw new ArgumentNullException("key");
                }
                byte[] encrypted;
                // Create a RijndaelManaged object  
                // with the specified key and IV.  
                using (var rijAlg = new RijndaelManaged())
                {
                    //rijAlg.Mode = CipherMode.CBC;
                    //rijAlg.Padding = PaddingMode.PKCS7;
                    //rijAlg.FeedbackSize = 128;

                    rijAlg.Key = key;
                    rijAlg.IV = iv;

                    // Create a decrytor to perform the stream transform.  
                    var encryptor = rijAlg.CreateEncryptor(rijAlg.Key, rijAlg.IV);

                    // Create the streams used for encryption.  
                    using (var msEncrypt = new MemoryStream())
                    {
                        using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                        {
                            using (var swEncrypt = new StreamWriter(csEncrypt))
                            {
                                //Write all data to the stream.  
                                swEncrypt.Write(plainText);
                            }
                            encrypted = msEncrypt.ToArray();
                        }
                    }
                }
                // Return the encrypted bytes from the memory stream.  
                return encrypted;
            }

            public static string DecryptStringAES(string cipherText)
            {
                var keybytes = Encoding.UTF8.GetBytes(SaltKey);
                var iv = Encoding.UTF8.GetBytes(VIKey);

                var encrypted = Convert.FromBase64String(cipherText);
                var decriptedFromJavascript = DecryptStringFromBytes(encrypted, keybytes, iv);
                return string.Format(decriptedFromJavascript);
            }

            private static string DecryptStringFromBytes(byte[] cipherText, byte[] key, byte[] iv)
            {
                // Check arguments.  
                if (cipherText == null || cipherText.Length <= 0)
                {
                    throw new ArgumentNullException("cipherText");
                }
                if (key == null || key.Length <= 0)
                {
                    throw new ArgumentNullException("key");
                }
                if (iv == null || iv.Length <= 0)
                {
                    throw new ArgumentNullException("key");
                }

                // Declare the string used to hold  
                // the decrypted text.  
                string plaintext = null;

                // Create an RijndaelManaged object  
                // with the specified key and IV.  
                using (var rijAlg = new RijndaelManaged())
                {
                    //Settings  
                    rijAlg.Mode = CipherMode.CBC;
                    rijAlg.Padding = PaddingMode.PKCS7;
                    rijAlg.FeedbackSize = 128;
                    rijAlg.KeySize = 128;
                    //rijAlg.BlockSize = 128;
                    rijAlg.Key = key;
                    rijAlg.IV = iv;

                    // Create a decrytor to perform the stream transform.  
                    var decryptor = rijAlg.CreateDecryptor(rijAlg.Key, rijAlg.IV);

                    try
                    {
                        // Create the streams used for decryption.  
                        using (var msDecrypt = new MemoryStream(cipherText))
                        {
                            using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                            {

                                using (var srDecrypt = new StreamReader(csDecrypt))
                                {
                                    // Read the decrypted bytes from the decrypting stream  
                                    // and place them in a string. 
                                    plaintext = srDecrypt.ReadToEnd();

                                }

                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        plaintext = "keyError";
                        throw ex;
                    }
                }

                return plaintext;
            }


        }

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

        public string createToken(string sub, string device)
        {
            int expiresTimestamp;
            if (string.IsNullOrEmpty(sub))
            {
                sub = "0";
            }
            if (string.IsNullOrEmpty(device))
            {
                device = "0";
            }
            DateTime expiresDateTime = DateTime.Now;
            expiresDateTime = expiresDateTime.AddMinutes(double.Parse(ConfigurationManager.AppSettings["DefaultTimeoutInMinutes"]));

            //xpiresDateTime = expiresDateTime.AddMinutes(5256);

            db.Database.ExecuteSqlCommand("usp_refreshLogin @TokenId,@DeviceId",
                       new SqlParameter("TokenId", sub),
                       new SqlParameter("DeviceId", device)
                       );

            expiresTimestamp = (Int32)(expiresDateTime.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;
            var payloadraw = new Dictionary<string, object>()
            {
                { "sub", sub },{ "device", device},{ "iss", ConfigurationManager.AppSettings["Issuer"] }, { "exp", expiresTimestamp }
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

        public string authenticateToken(string token, out string refreshedtoken, string userName, string deviceNumber)
        {
            refreshedtoken = "";
            try
            {
                esopdbEntities db = new esopdbEntities();
                string json = Jose.JWT.Decode(token.Remove(0,7), Encoding.ASCII.GetBytes(ConfigurationManager.AppSettings["JWTSecret"]));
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
                if (subraw.Split('_').Length >0)
                {
                    if (subraw.Split('_')[0] == userName)
                    {
                        System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
                        List<int> tc = new List<int>();
                        tc = db.Database.SqlQuery<int>(
                                        "usp_checkLoginToken @LoginToken,@TokenId",
                                        new SqlParameter("LoginToken", userName),
                                        new SqlParameter("TokenId", userName)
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

        public string authenticateTokenLegacy(string token, string tokenid, out string refreshedtoken)
        {
            refreshedtoken = "";
            try
            {


                string jsonraw = Jose.JWT.Decode(token, Encoding.ASCII.GetBytes(ConfigurationManager.AppSettings["JWTSecret"]));
                byte[] bytes = Convert.FromBase64String(jsonraw);
                Payload payload = JsonConvert.DeserializeObject<Payload>(Encoding.UTF8.GetString(bytes));
                string subraw = payload.sub;
                if (subraw != null)
                {
                    if (subraw == tokenid)
                    {
                        System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
                        List<int> tc = new List<int>();
                        tc = db.Database.SqlQuery<int>(
                                        "usp_IsTokenIdValid @TokenId",
                                        new SqlParameter("TokenId", tokenid)
                                        ).ToList();
                        if (tc != null)
                        {
                            if (tc[0] == 1)
                            {
                                dtDateTime = dtDateTime.AddSeconds(payload.exp);
                                if (dtDateTime >= DateTime.Now)
                                {
                                    refreshedtoken = createToken(payload.sub, tokenid);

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

    }
}