using System;
using System.Collections.Generic;
using System.Text;

namespace TotalExpress
{
    public class StatusLog
    {
        public DateTime Timestamp { get; set; }
        public string Status { get; set; }

        public StatusLog(DateTime timestamp, string status)
        {
            Timestamp = timestamp;
            Status = status;
        }

        public override string ToString()
        {
            return $"{Timestamp:dd/MM/yyyy HH:mm:ss} -> {Status}";
        }
    }
}
