using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
namespace DataAccessLayer
{
    internal class clsDataAccessSetting
    {
        public static string ConnectionString =
            "Server=.;Database=DVLD;User Id=sa;Password=sa123456;";


        public static void LogException(Exception ex)
        {
            string SourceName = "DVLD";

            if (!EventLog.SourceExists(SourceName))
            {
                EventLog.CreateEventSource(SourceName, "Application");
            }

            EventLog.WriteEntry(SourceName, ex.Message,EventLogEntryType.Error);
        }
    }
}
