using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ESOPAlertService.Models
{
    public static class AlertModule
    {
        public class Trust
        {
            public class ShareTransfer
            {
                public const int Receipt_Application_InOrder = 1;
                public const int Receipt_Application_NotInOrder = 2;
                public const int Int_main_suff_bal_bankaccount = 3;
                public const int Cheque_Returned_Unpaid = 4;
                public const int TransferOfShare_EmpDematAcc = 5;
                public const int Rejected_TransferOfShare_EmpDematAcc = 6;
            }
        }
        public class Secretarial
        {
            public class ExerciseNow
            {
                public const int Preclearancenotification_Windowclosure_ProjectPeriod = 7;

            }
            public class Trading_Window_Management
            {
                public const int Closure_Trading_Window =8;
                public const int PreClearance_Trades_InClosingWindow = 9;
                public const int PreClearance_Trades_RequestRejection = 10;
                public const int Trading_During_Window_Closure_Period = 11;
            }
            public class Trade_Management
            {
                public const int FromCorporatesecretarial_Trading_Above10Lac = 12;
            }
            public class Case_Of_Voilation
            {
                public const int Proof_Employee_writtenwarning_penalty = 13;
                public const int Proved_Employee_Failtosendclarification = 14;
                public const int Violation_Generated_Duringdatacomparison = 15;
                public const int Trading_DoneaboveINR2_50_crore_NoPreclearance = 16;
                public const int FreshPreClearance_Required_Notradein7WorkingDays = 17;
            }
            public class Code_of_conduct_Agreement
            {
                public const int Mail_on_Every_year = 18;

            }
        }
        public class HR
        {
            public class GrantCreation
            {
                public const int Intimation_Employee_ProvidingGrant = 19;
            }

            public class SeprationAction
            { 
                public const int Intimation_Employee_seprationAction = 20;

            }
        }

    }

}