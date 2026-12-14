using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAPEmployeeMasterSync
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Entities db = new Entities();
                db.Database.CommandTimeout = 144000;
                db.Database.ExecuteSqlCommand("sp_SAPEmpMasterActionNew");                
                Console.WriteLine("Success");
            }
            catch (Exception ex)
            {
                throw ex;
            }
           
        }      

    }
}
