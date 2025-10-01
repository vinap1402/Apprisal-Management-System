using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApprSystem_Utility
{
  public class ErrorLogUtility
    {
        private static ErrorLogUtility obj = null;
        public static ErrorLogUtility GetInstance()        // Singleton method
        {
            if (obj == null)
            {
                obj = new ErrorLogUtility();
            }

            return obj;
        }
        public void LogErrorMessage(Exception ex)
        {
            string logFileName = DateTime.Now.ToString("yyyy-MM-dd") + ".txt";
            string logFilePath = @"C:\Arr_ErrorLog\Logs\" + logFileName;

            using (StreamWriter writer = new StreamWriter(logFilePath, true))
            {
                writer.WriteLine("----------- ERROR -----------");
                writer.WriteLine("Time: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                writer.WriteLine("Message: " + ex.Message);
                writer.WriteLine("StackTrace: " + ex.StackTrace);
                if (ex.InnerException != null)
                    writer.WriteLine("Inner: " + ex.InnerException.Message);
                writer.WriteLine();
            }
        }
    }
}
