using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace DVLD_Project.Global_Classes
{
    public static class clsEventLog
    {
        public static void LogExceptions(string Message,EventLogEntryType EventType)
        {
            string SourceName = "DVLDExceptions";
            if(!EventLog.SourceExists(SourceName))
            {
                EventLog.CreateEventSource(SourceName, "Application");
            }
            EventLog.WriteEntry(SourceName,Message,EventType);
        }
    }
}
