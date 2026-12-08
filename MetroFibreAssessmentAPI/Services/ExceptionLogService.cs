using MetroFibreAssessmentAPI.Migrations;
using MetroFibreAssessmentAPI.Models;

namespace MetroFibreAssessmentAPI.Services
{
    public class ExceptionLogService
    {
        private ApplicationDBContext db;

        public ExceptionLogService(ApplicationDBContext applicationDBContext)
        {
            db = applicationDBContext;


        }

        public async Task LogException(Exception ex, string methodeName, string controllerName)
        {
            try
            {
                ExceptionLog exceptionLog = new ExceptionLog();
                if (String.IsNullOrEmpty(ex.StackTrace))
                {
                    exceptionLog.StackTrace = "na";

                }
                else
                {
                    exceptionLog.StackTrace = ex.StackTrace;

                }
                exceptionLog.ExceptionMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    exceptionLog.InnerExceptionMessage = ex.InnerException.Message;
                    exceptionLog.InnerExceptionStackTrace = ex.InnerException.StackTrace;
                }

                exceptionLog.MethodName = $"{controllerName}/{methodeName}";
                db.ChangeTracker.Clear();
                db.ExceptionLogs.Add(exceptionLog);
                await db.SaveChangesAsync();
            }
            catch (Exception)
            {


            }
        }
    }
}
