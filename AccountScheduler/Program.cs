using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountScheduler
{
    class Program
    {
        static void Main(string[] args)
        {
            //UpdateDematAccountBalanceDateMaster();
            //UpdateFinancialYearMaster();
        }

        private static void UpdateDematAccountBalanceDateMaster()
        {
            Entities db = new Entities();
            var response = db.Database.SqlQuery<ApiAlertResponse>("SP_UpdateDematAccountBalanceDateMaster").FirstOrDefault();
        }

        private static void UpdateFinancialYearMaster()
        {
            Entities db = new Entities();
            var response = db.Database.SqlQuery<ApiAlertResponse>("SP_UpdateFinancialYearMaster").FirstOrDefault();
        }

    }

    public class ApiAlertResponse
    {
        public int Status { get; set; }
        public string Message { get; set; }
    }
}
