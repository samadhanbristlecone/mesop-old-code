using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class BulkUploadBusinessLogic
    {
        public string BulkUploadExcel(HttpPostedFile postedFile)
        {
            try
            {
                postedFile.SaveAs(System.Web.Hosting.HostingEnvironment.MapPath("~/KarvyFiles/") + "\\" + postedFile.FileName); //upload files to folder
                string excelPath = System.Web.Hosting.HostingEnvironment.MapPath("~/KarvyFiles/") + Path.GetFileName(postedFile.FileName); //get server path
                #region Commented Code
                //string conString = string.Empty;
                //string extension = Path.GetExtension(postedFile.FileName);
                //switch (extension)
                //{
                //    case ".xls": //Excel 97-03
                //        conString = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                //        break;
                //    case ".xlsx": //Excel 07 or higher
                //        conString = ConfigurationManager.ConnectionStrings["Excel07+ConString"].ConnectionString;
                //        break;

                //}
                //conString = string.Format(conString, excelPath);
                //using (OleDbConnection excel_con = new OleDbConnection(conString))
                //{
                //    excel_con.Open();
                //    string sheet1 = excel_con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null).Rows[0]["TABLE_NAME"].ToString();
                //    DataTable dtExcelData = new DataTable();
                //    using (OleDbDataAdapter oda = new OleDbDataAdapter("SELECT * FROM [" + sheet1 + "]", excel_con))
                //    {
                //        oda.Fill(dtExcelData);
                //    }
                //    excel_con.Close();
                #endregion
                var dtExcelData = ExcelReaders.ReadExcel(excelPath); //Read Excel File Convert to DataTable
                System.IO.File.Delete(excelPath);
                dtExcelData = DataTableConversion.FormatValues(dtExcelData); //Formatted DataTable
                //new BulkSQLInsertion().BulkInsert(dtExcelData);//Sql Insertion
                new BulkSQLInsertion().KarvyBulkInsert(dtExcelData);//Sql Insertion
                return "Successfully excel uploaded";
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                GC.Collect();
            }
        }
    }

    public class DataTableConversion
    {
        public static DataTable FormatValues(DataTable dataTable)
        {
            try
            {
                //dataTable.Rows[0].Delete();
                //dataTable.Rows[1].Delete();
                dataTable.AcceptChanges();
               /* for (int i = 0; i < dataTable.Columns.Count; i++)
                {
                    if (string.IsNullOrEmpty(Convert.ToString(dataTable.Rows[0][i])))
                    {
                        dataTable.Columns[i].ColumnName = Convert.ToString(i);
                    }
                    else
                    {
                        if (dataTable.Columns.Contains(Convert.ToString(dataTable.Rows[0][i])))
                        {
                            dataTable.Columns[i].ColumnName = Convert.ToString(dataTable.Rows[0][i] + "#" + i);
                        }
                        else
                        {
                            dataTable.Columns[i].ColumnName = Convert.ToString(dataTable.Rows[0][i]);
                        }
                    }
                }
                dataTable.Rows[0].Delete();*/
                dataTable.AcceptChanges();
                return dataTable;
            }
            catch (Exception ex)
            {
                throw new Exception("Not able format DataTable" + ex.Message);
            }
            finally
            {
                GC.Collect();
            }
        }
    }
    public class BulkSQLInsertion
    {
        public void BulkInsert(DataTable dt)
        {
            try
            {
                using (var db = new esopdbEntities())
                {
                    foreach (DataRow item in dt.Rows)
                    {
                        if (string.IsNullOrEmpty(Convert.ToString(item[0])))
                        {
                            break;
                        }
                        var karvyDetails = new KarvyComparisionReport()
                        {
                            DPID = item[0].ToString(),
                            CLID = item[1].ToString(),
                            Name = item[2].ToString(),
                            JT1 = item[3].ToString(),
                            JT2 = item[4].ToString(),
                            MCode = item["MCODE"].ToString(),
                            PAN_No = item["PAN_NO"].ToString(),
                        };
                        db.KarvyComparisionReports.Add(karvyDetails);
                        db.SaveChanges();
                        for (int i = 7; i < (dt.Columns.Count); i++)
                        {
                            if (i == 7)
                            {
                                var karvyTxn = new KarvyTransaction();
                                karvyTxn.ComarisionID = karvyDetails.ID;
                                var txnDate = string.Empty;
                                int result; DateTime dateTime;
                                if (int.TryParse(Convert.ToString(dt.Columns[i]), out result))
                                {
                                    txnDate = Convert.ToString(DateTime.FromOADate(Convert.ToInt32(Convert.ToString(dt.Columns[i]))));
                                    if (DateTime.TryParse(txnDate, out dateTime))
                                    {
                                        karvyTxn.TransactionDate = Convert.ToDateTime(txnDate);
                                    }
                                }
                                else if (DateTime.TryParse(Convert.ToString(dt.Columns[i]), out dateTime))
                                {
                                    karvyTxn.TransactionDate = Convert.ToDateTime(dt.Columns[i].ToString());
                                }
                                karvyTxn.TransactionAmount = Convert.ToString(item[i]) ?? null;
                                karvyTxn.Bought = Convert.ToString(item[i + 2]) ?? null;
                                karvyTxn.Sold = Convert.ToString(item[i + 3]) ?? null;
                                if (DateTime.TryParse(Convert.ToString(dt.Columns[i + 1]), out dateTime))
                                {
                                    karvyTxn.TransactionEndDate = Convert.ToDateTime(Convert.ToString(dt.Columns[i + 1]));
                                }
                                karvyTxn.TransactionEndAmount = Convert.ToString(item[i + 1]);
                                db.KarvyTransactions.Add(karvyTxn);
                            }
                            else if (i % 4 == 3)
                            {
                                var karvyTxn = new KarvyTransaction();
                                karvyTxn.ComarisionID = karvyDetails.ID;
                                var txnDate = string.Empty;
                                int result;
                                DateTime dateTime;
                                if (Convert.ToString(dt.Columns[i]).Contains('#'))
                                {

                                    txnDate = Convert.ToString(dt.Columns[i]).Substring(0, Convert.ToString(dt.Columns[i]).ToString().IndexOf("#"));
                                    if (int.TryParse(txnDate, out result))
                                    {
                                        txnDate = Convert.ToString(DateTime.FromOADate(Convert.ToInt32(txnDate)));
                                    }
                                }
                                else if (int.TryParse(Convert.ToString(dt.Columns[i]), out result))
                                {
                                    txnDate = Convert.ToString(DateTime.FromOADate(Convert.ToInt32(dt.Columns[i].ToString())));
                                }
                                else if (DateTime.TryParse(Convert.ToString(dt.Columns[i]), out dateTime))
                                {
                                    karvyTxn.TransactionDate = Convert.ToDateTime(dt.Columns[i].ToString());
                                }
                                if (DateTime.TryParse(txnDate, out dateTime))
                                {
                                    karvyTxn.TransactionDate = Convert.ToDateTime(txnDate);
                                }
                                karvyTxn.TransactionAmount = Convert.ToString(item[i]) ?? null;
                                karvyTxn.Bought = Convert.ToString(item[i + 2]) ?? null;
                                karvyTxn.Sold = Convert.ToString(item[i + 3]) ?? null;
                                if (DateTime.TryParse(Convert.ToString(dt.Columns[i + 1]), out dateTime))
                                {
                                    karvyTxn.TransactionEndDate = Convert.ToDateTime(Convert.ToString(dt.Columns[i + 1]));
                                }
                                karvyTxn.TransactionEndAmount = Convert.ToString(item[i + 1]) ?? null;
                                db.KarvyTransactions.Add(karvyTxn);
                            }
                        }
                    }
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("SQL Insertion Exception " + ex.Message);
            }
            finally
            {
                GC.Collect();
            }
        }


        public void KarvyBulkInsert(DataTable dt)
        {
            try
            {
                using (var db = new esopdbEntities())
                {
                    foreach (DataRow item in dt.Rows)
                    {
                        if (string.IsNullOrEmpty(Convert.ToString(item[0])))
                        {
                            break;
                        }
                        var karvyDetails = new KarvyComparisionReport()
                        {
                            DPID = item[0].ToString(),
                            CLID = item[1].ToString(),
                            Name = item[2].ToString(),
                            JT1 = item[3].ToString(),
                            JT2 = item[4].ToString(),
                            MCode = item["MCODE"].ToString(),
                            PAN_No = item["PAN_NO"].ToString(),
                        };
                        db.KarvyComparisionReports.Add(karvyDetails);
                        db.SaveChanges();

                        var karvyTxn = new KarvyTransaction();
                        karvyTxn.ComarisionID = karvyDetails.ID;
                        var txnDate = string.Empty;
                        int result; DateTime dateTime;
                        if (DateTime.TryParse(Convert.ToString(item["TRANSACTION_DATE"]), out dateTime))
                        {
                            karvyTxn.TransactionDate = Convert.ToDateTime(item["TRANSACTION_DATE"].ToString());
                        }
                        karvyTxn.TransactionAmount = Convert.ToString(item["HOLDING_AMOUNT"]) ?? null;
                        karvyTxn.Bought = "0";
                        karvyTxn.Sold = "0";

                        db.KarvyTransactions.Add(karvyTxn);
                    }
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("SQL Insertion Exception " + ex.Message);
            }
            finally
            {
                GC.Collect();
            }
        }
    }

    public class ExcelReaders
    {
        public static DataTable ReadExcel(string filePath)
        {
            var dt = new DataTable();
            using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
            {
                // Auto-detect format, supports:
                //  - Binary Excel files (2.0-2003 format; *.xls)
                //  - OpenXml Excel files (2007 format; *.xlsx)
                using (var reader = ExcelDataReader.ExcelReaderFactory.CreateReader(stream))
                {
                    // var ds = reader.AsDataSet();
                    var ds = reader.AsDataSet(new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                        {
                            UseHeaderRow = true
                        }
                    });
                    return ds.Tables[0];
                }
            }

        }
    }
}