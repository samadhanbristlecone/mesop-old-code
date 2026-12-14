using System;
using System.IO;
using System.Configuration;
namespace ESOPAlertService.Controllers
{
    public class ClsGlobal
    {
        public void WriteLog(string Msg)
        {
            try
            {
                StreamWriter SW = new StreamWriter(ConfigurationManager.AppSettings["LogPath"]+ "Log" + DateTime.Now.ToString("yyyyMMdd") + ".LOG", true);
                SW.WriteLine(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " : " + Msg);
                SW.Close();
            }
            catch (Exception)
            {
                return;
            }

        }
    }
}