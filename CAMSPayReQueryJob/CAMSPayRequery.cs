using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAMSPayReQueryJob
{
    class CAMSPayRequery
    {
        public class ReQueryRequest
        {
            public string requeryKey { get; set; }
            public string trxnno { get; set; }
            public string orderno { get; set; }
            public string merchantid { get; set; }
            public string subbillerid { get; set; }
        }

        public class ReQueryResponse
        {
            public string ResponseRaw { get; set; }
        }

        public class PendingTrans
        {
            public string TransactionID { get; set; }
            public string OrderNo { get; set; }
        }

    }
}
