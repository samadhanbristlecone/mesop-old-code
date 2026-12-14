using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static AlertTradingWindowClosure.Helper.Alerts;

namespace AlertTradingWindowClosure
{
    class Program
    {
        static void Main(string[] args)
        {
            //AlertWeekly();
            //AlertClosureEarlier();
            AlertNonAcknowledgeDocuments();
        }
        private static void AlertWeekly()
        {
            Entities db = new Entities();
            #region Trading_Window_Closure Weekly Mailer start
            var EmailList = db.Database.SqlQuery<Trading_Window_Closure_BasicDetails_Res>("usp_Get_Trade_Window_Closure_Designated_Emails @UserName,@AlertType",
                             new SqlParameter("UserName", ((object)"") ?? DBNull.Value),
                             new SqlParameter("AlertType", ((object)"Week") ?? DBNull.Value)
                            ).ToList();
            decimal MaxOptions = 0.0M;
            string SchemeId = "0";
            if (EmailList != null)
            {
                foreach (var item in EmailList)
                {
                    AlertResponse alertResponse = new AlertResponse();
                    AlertPreClearanceRequest apr = new AlertPreClearanceRequest();
                    apr.Options = MaxOptions;
                    apr.SchemeCode = SchemeId;
                    apr.TokenNumber = item.TokenNumber;
                    apr.Type = item.Type;
                    alertResponse = SendAlertPreClearanceRequest(apr);
                }
            }
            #endregion
        }

        private static void AlertClosureEarlier()
        {
            Entities db = new Entities();
            #region Trading_Window_Closure Weekly Mailer start
            var EmailList = db.Database.SqlQuery<Trading_Window_Closure_BasicDetails_Res>("usp_Get_Trade_Window_Closure_Designated_Emails @UserName,@AlertType",
                             new SqlParameter("UserName", ((object)"") ?? DBNull.Value),
                             new SqlParameter("AlertType", ((object)"15_Days_Earlier") ?? DBNull.Value)
                            ).ToList();
            decimal MaxOptions = 0.0M;
            string SchemeId = "0";
            if (EmailList != null)
            {
                foreach (var item in EmailList)
                {
                    AlertResponse alertResponse = new AlertResponse();
                    AlertPreClearanceRequest apr = new AlertPreClearanceRequest();
                    apr.Options = MaxOptions;
                    apr.SchemeCode = SchemeId;
                    apr.TokenNumber = item.TokenNumber;
                    apr.Type = item.Type;
                    alertResponse = SendAlertPreClearanceRequest(apr); ;
                }
            }
            #endregion
        }

        private static void AlertNonAcknowledgeDocuments()
        {
            Entities db = new Entities();
            #region Trading_Window_Closure Weekly Mailer start
            var EmailList = db.Database.SqlQuery<NonAckDocuments_Details_Res>("usp_Get_NonAckDocs_Details @UserName,@AlertType",
                             new SqlParameter("UserName", ((object)"") ?? DBNull.Value),
                             new SqlParameter("AlertType", ((object)"") ?? DBNull.Value)
                            ).ToList();
            decimal MaxOptions = 0.0M;
            string SchemeId = "0";
            int cnt = 0;
            if (EmailList != null)
            {
               
                foreach (var item in EmailList)
                {
                    AlertResponse alertResponse = new AlertResponse();
                    AlertPreClearanceRequest apr = new AlertPreClearanceRequest();
                    apr.Options = MaxOptions;
                    apr.SchemeCode = SchemeId;
                    apr.TokenNumber = item.TokenNumber;
                    apr.Type = item.Type;
                    alertResponse = SendAlertNonAcknowledgeDocuments(apr, item.CC_Mailer); 
                    EmailList[cnt].isMailSent = alertResponse.EmailSent;
                    cnt++;
                }
                var dtSchemes = new SqlParameter("udf_BulkUploadNonAckDocAlertUpdate", SqlDbType.Structured);
                
                dtSchemes.Value = ToDataTable(EmailList.Select(i => new { i.TokenNumber, i.DocTypeID,i.DocID,i.Mailer_Type,i.Mailer_SenderDate,i.isMailSent}).ToList());
                dtSchemes.TypeName = "dbo.BulkUploadNonAckDocAlertUpdate";
                SqlParameter[] parameters =
               {
                    dtSchemes
                };

                var Result = db.Database.SqlQuery<string>("usp_BulkUploadNonAckDocAlertUpdate @udf_BulkUploadNonAckDocAlertUpdate",
                        parameters
                       ).FirstOrDefault();
            }
            #endregion
        }

        private static DataTable ToDataTable<T>(List<T> items)

        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            //Get all the properties

            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names
                dataTable.Columns.Add(prop.Name);
            }

            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    //inserting property values to datatable rows
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            //put a breakpoint here and check datatable
            return dataTable;
        }

        
        private static DataTable ToDataTable_S<T>(T items)

        {
            DataTable dataTable = new DataTable(typeof(T).Name);
            //Get all the properties

            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names
                if (prop.Name != "PreClearanceStatus")
                {
                    dataTable.Columns.Add(prop.Name);
                }
            }

            // foreach (T item in items)
            //{
            var values = new object[Props.Length - 1];
            for (int i = 0; i < Props.Length - 1; i++)
            {
                //inserting property values to datatable rows
                values[i] = Props[i].GetValue(items, null);
            }
            dataTable.Rows.Add(values);
            //}
            //put a breakpoint here and check datatable
            return dataTable;
        }
    }
}
