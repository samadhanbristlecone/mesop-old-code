using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace ESOP.Models
{
    public class Log
    {
        public void RquestLog(string sPathName, string sErrMsg, string ActionMethodName)
        {
            string sLogFormat = DateTime.Now.ToShortDateString().ToString() + " " + DateTime.Now.ToLongTimeString().ToString() + " ==> ";

            //this variable used to create log filename format "
            //for example filename : ErrorLogYYYYMMDD
            string sYear = DateTime.Now.Year.ToString();
            string sMonth = DateTime.Now.Month.ToString();
            string sDay = DateTime.Now.Day.ToString();
            string sErrorTime = sYear + sMonth + sDay;

            String commonpath = @"C:\ESOP_API\ESOPLog\" + DateTime.Now.ToShortDateString() + @"\"+ ActionMethodName+ @"\";

            if (!Directory.Exists(commonpath))
            {
                Directory.CreateDirectory(commonpath);
            }

            StreamWriter sw = new StreamWriter(commonpath + sPathName, true);
            sw.WriteLine(sLogFormat + sErrMsg);
            sw.Flush();
            sw.Close();
        }
    }
}