using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenAIDemoAiAgentFrameWork._03_ToolCalling.BasicToolCalling
{
    // here we define methods (tools) that AI should call if AI decide to call it
    internal static class Tools
    {
        // method that returns time
        internal static DateTime CurrentDataAndTime(TimeType type)
        {
            return type switch
            {
                TimeType.Local => DateTime.Now,
                TimeType.Utc => DateTime.UtcNow,
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };
        }

        internal static string CurrentTimezone()
        {
            return TimeZoneInfo.Local.DisplayName;
        }

        internal enum TimeType
        {
            Local,
            Utc
        }
    }
}
