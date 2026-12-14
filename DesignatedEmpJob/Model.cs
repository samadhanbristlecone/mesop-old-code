using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net.Http;

namespace DesignatedEmpJob
{
    class Model
    {

        public class DesignatedTable
        {
            public string Token { get; set; }
            public DateTime LastModifiedDateTime { get; set; }
        }
        
        // API Response Model
        public class ApiResponse
        {
            [JsonProperty("d")]
            public ApiData D { get; set; } // "d" property contains the results
        }

        // API Data Model (contains results)
        public class ApiData
        {
            [JsonProperty("results")]
            public List<ApiDataItem> Results { get; set; } // "results" is the actual data
        }

        // Single API data item
        public class ApiDataItem
        {
            [JsonProperty("cust_SEBI")]
            public string Cust_SEBI { get; set; }

            [JsonProperty("effectiveStartDate")]
            public string EffectiveStartDate { get; set; }

            [JsonProperty("externalCode")]
            public string ExternalCode { get; set; }

            [JsonProperty("lastModifiedDateTime")]
            public string LastModifiedDateTime { get; set; }

            // Custom property to convert the string date to DateTime
            public DateTime ParsedEffectiveStartDate => ParseDateTime(EffectiveStartDate);
            public DateTime ParsedLastModifiedDateTime => ParseDateTime(LastModifiedDateTime);

            // Method to parse the date from the /Date(...) format
            private DateTime ParseDateTime(string dateTime)
            {
                try
                {
                    //// Example: "/Date(1707091200000)/"
                    //var timestamp = dateTime.TrimStart('/').TrimEnd('/');
                    //long milliseconds = long.Parse(timestamp.Substring(6, timestamp.Length - 7));
                    //return DateTimeOffset.FromUnixTimeMilliseconds(milliseconds).DateTime;

                    // Ensure correct format: /Date(timestamp+offset)/
                    var timestamp = dateTime.TrimStart('/').TrimEnd('/');
                    if (timestamp.Length < 7) throw new FormatException("Invalid timestamp format.");

                    // Extract the milliseconds part (before the +offset part, if present)
                    var millisecondString = timestamp.Substring(6, timestamp.Length - 7); // Remove "/Date("

                    // Check if the string contains a time zone offset (e.g., "+0000")
                    int offsetIndex = millisecondString.LastIndexOf('+');
                    if (offsetIndex > 0)
                    {
                        // Remove the offset part
                        millisecondString = millisecondString.Substring(0, offsetIndex);
                    }

                    // Validate if millisecondString is a valid number
                    if (!long.TryParse(millisecondString, out long milliseconds))
                    {
                        throw new FormatException($"Invalid timestamp value: {millisecondString}");
                    }

                    // Convert to DateTime using UTC as the base
                    var dateTimeOffset = DateTimeOffset.FromUnixTimeMilliseconds(milliseconds);

                    // Return the local time or UTC time depending on your requirement
                    return dateTimeOffset.DateTime; // This will return a DateTime in the local time zone.
                }

                catch (FormatException ex)
                {
                    // Handle any format errors
                    Console.WriteLine($"Error: {ex.Message}");
                    throw;  // Rethrow or handle as necessary
                }
                catch (Exception ex)
                {
                    // Catch any unexpected errors
                    Console.WriteLine($"Unexpected error: {ex.Message}");
                    throw;  // Rethrow or handle as necessary
                }

            }
        }

    }
}
