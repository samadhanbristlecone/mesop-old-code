using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Net.Http;
using static DesignatedEmpJob.Model;


namespace DesignatedEmpJob
{
    class Program
    {
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

        private static readonly string apiUrl = ConfigurationManager.AppSettings["ApiUrl"];
        private static readonly string apiUsername = ConfigurationManager.AppSettings["ApiUsername"];
        private static readonly string apiPassword = ConfigurationManager.AppSettings["ApiPassword"];


        static async Task Main(string[] args)
        {
            try
            {
                Entities1 db = new Entities1();

                List<DesignatedTable> data = db.Database.SqlQuery<DesignatedTable>("usp_GetDesignatedEmp").ToList();

                // Step 1: Call the API
                var apiResponse = await GetApiDataAsync();


                if (apiResponse != null)
                {
                    // Step 2: Process and print extracted data
                    foreach (var item in apiResponse.D.Results)
                    {
                        //Console.WriteLine($"External Code: {item.ExternalCode}");
                        //Console.WriteLine($"Effective Start Date: {item.ParsedEffectiveStartDate}");
                        //Console.WriteLine($"Last Modified Date: {item.ParsedLastModifiedDateTime}");
                        //Console.WriteLine($"Cust SEBI: {item.Cust_SEBI}");
                        //Console.WriteLine("----------------------");

                        var matchingData = data.FirstOrDefault(d => d.Token == item.ExternalCode);

                        //DateTime matchingdatetime = matchingData.LastModifiedDateTime;
                        if (matchingData != null)
                        {
                            if (matchingData.LastModifiedDateTime != item.ParsedLastModifiedDateTime)
                            {

                                db.Database.ExecuteSqlCommand(
                                               "usp_InsertDesignatedEmp @Token, @EffectiveStartDate, @LastModifiedDateTime, @Designated",
                                                           new SqlParameter("@Token", item.ExternalCode),
                                                           new SqlParameter("@EffectiveStartDate", item.ParsedEffectiveStartDate),
                                                           new SqlParameter("@LastModifiedDateTime", item.ParsedLastModifiedDateTime == DateTime.MinValue ? (object)DBNull.Value : item.ParsedLastModifiedDateTime),
                                                           new SqlParameter("@Designated", item.Cust_SEBI)
                                                           );

                            }
                        }

                        else
                        {
                            db.Database.ExecuteSqlCommand(
                                              "usp_InsertDesignatedEmp @Token, @EffectiveStartDate, @LastModifiedDateTime, @Designated",
                                                          new SqlParameter("@Token", item.ExternalCode),
                                                          new SqlParameter("@EffectiveStartDate", item.ParsedEffectiveStartDate),
                                                          new SqlParameter("@LastModifiedDateTime", item.ParsedLastModifiedDateTime == DateTime.MinValue ? (object)DBNull.Value : item.ParsedLastModifiedDateTime),
                                                          new SqlParameter("@Designated", item.Cust_SEBI)
                                                          );
                        }


                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        // Step 1: Get data from the API
        private static async Task<ApiResponse> GetApiDataAsync()
        {
            using (HttpClient client = new HttpClient())
            {
                // Add basic authorization header
                string authValue = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{apiUsername}:{apiPassword}"));
                client.DefaultRequestHeaders.Add("Authorization", $"Basic {authValue}");

                // Send GET request
                HttpResponseMessage response = await client.GetAsync(apiUrl);
                if (response.IsSuccessStatusCode)
                {
                    // Parse JSON response into C# object
                    string responseData = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<ApiResponse>(responseData);
                }
                else
                {
                    Console.WriteLine("Failed to get data from API. Status Code: " + response.StatusCode);
                    return null;
                }
            }
        }
        
    }
    
}
