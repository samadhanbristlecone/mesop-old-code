using ESOP.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESOP_StockData
{
  static class Program
    {
      static void Main(string[] args)
        {
            try
            {
                new StockDataController().SaveStockDate();
            }
            catch (Exception e)
            {
                Console.Out.WriteLine("-----------------");
                Console.Out.WriteLine(e.Message);
            }
        }


      

    }
}
