using DL_ApprSystem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.DB_Utility
{
    public static class ErrorLogger
    {
        public static void LogToDatabase(Exception ex)
        {
            using (var context = new ContextApprSystem())
            {
                context.errorLogs.Add(new ErrorLog
                {
                    Message = ex.Message,
                    StackTrace = ex.StackTrace,
                    Source = ex.Source,
                    InnerException = ex.InnerException?.Message,
                    LoggedOn = DateTime.Now
                });
                context.SaveChanges();
            }

        }
    }
}
