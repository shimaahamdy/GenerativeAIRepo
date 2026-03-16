//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace GenAIDemoAiAgentFrameWork._03_ToolCalling.AdvancedToolCallilngMiddleWaresCustome.Tools
//{
//    internal enum ToolSafetyLevel
//    {
//        Safe,
//        Sensitive,
//        Dangerous
//    }

//    // define class to be used as attribute
//    // attribute can be used on method
//    //inhirt from attribute to be used as attribute to define meta data
//    // custome attribute
//    [AttributeUsage(AttributeTargets.Method)]
//    public class ToolSafetyAttribute : Attribute
//    {
//        internal ToolSafetyLevel Level { get; }

//        internal ToolSafetyAttribute(ToolSafetyLevel level)
//        {
//            Level = level;
//        }
//    }
//}
