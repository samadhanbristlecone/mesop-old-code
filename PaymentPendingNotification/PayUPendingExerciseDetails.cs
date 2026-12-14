using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentPendingNotification
{
    class PayUPendingExerciseDetails
    {
       public string ExerciseNumber { get; set; }
       public DateTime? ExerciseDate { get; set; }
       public string TokenNumber { get; set; }
       public int? ExerciseOptions { get; set; }
       public string OfficialEmailID { get; set; }        
       public string EmployeeName { get; set; }
       public int? ReminderDays { get; set; }
       public bool? LapseExists { get; set; }
    }
}
