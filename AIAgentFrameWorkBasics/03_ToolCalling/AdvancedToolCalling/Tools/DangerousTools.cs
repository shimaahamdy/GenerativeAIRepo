using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenAIDemoAiAgentFrameWork._03_ToolCalling.AdvancedToolCalling.Tools
{
    internal class DangerousTools
    {
        // Dangerous method need to have approvel
        public static void SomethingDangerous(int value = 42)
        {
            Console.WriteLine($"Did something dangerous with the value: {value}");
        }

    }
}
