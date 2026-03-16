using GenAIDemoAiAgentFrameWork._03_ToolCalling.AdvancedToolCallilng;

namespace AIAgentFrameWorkBasics
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //await BasicAgentChat.BasicAgentChatTestAsync();
            // await ChatSession.ChatThreadTestAsync();
            //await AgentUseToolBasic.TestAgentUseToolBasicTestAsync();
            await AgentUseToolAdvanced.AgentUseToolAdvancedTestAsync();
        }
    }
}
