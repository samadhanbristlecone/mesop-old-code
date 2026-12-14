using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LockFMV
{
    class Program
    {
        static void Main(string[] args)
        {
            Entities db = new Entities();
            bool result = db.Database.SqlQuery<bool>("spLockFMV").FirstOrDefault();

            List<ExerciseDetails> exdt = new List<ExerciseDetails>();
            exdt = db.Database.SqlQuery<ExerciseDetails>("spGetRecalculateExercises").ToList();

            if (exdt != null)
            {
                foreach (ExerciseDetails item in exdt)
                {
                    List<ExerciseDetails> exercisedet = db.Database.SqlQuery<ExerciseDetails>("spSubmitFinalPerquisiteTax @ExerciseNumber",
                    new SqlParameter("ExerciseNumber", item.ExerciseNumber)
                    ).ToList();
                }
            }

        }

        public class ExerciseDetails
            {
                public string ExerciseNumber { get; set; }
            }

    }
   
}
