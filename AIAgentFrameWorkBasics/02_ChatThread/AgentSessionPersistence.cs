using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace GenAIDemoAiAgentFrameWork._02_ChatThread
{
    // class to save & restore chat session 
    public static class AgentSessionPersistence
    {
        // path to store conversation 
        private static string ConversationPath => Path.Combine(Path.GetTempPath(), "conversation.json");

        public static async Task<AgentSession> ResumeChatSessionAsync(ChatClientAgent agent)
        {
            // check if file exist in the path
            if (File.Exists(ConversationPath))
            {
                Console.Write("Restore previous conversation? (Y/N): ");

                // take user confimation
                ConsoleKeyInfo key = Console.ReadKey();
                Console.Clear();

                // if user want to restore session
                if (key.Key == ConsoleKey.Y)
                {
                    // read file from path
                    // deserialize filt to json elements
                    JsonElement jsonElement = JsonSerializer.Deserialize<JsonElement>(await File.ReadAllTextAsync(ConversationPath));

                    // convert json delment to agent session using agent deseralizing session from json
                    AgentSession resumedSession = await agent.DeserializeSessionAsync(jsonElement);

                    // upadate console with full old conversation
                    RestoreConsole(agent, resumedSession);
                    return resumedSession;
                }
            }

            // create new session

            return await agent.CreateSessionAsync();
        }


        // method to restore old conversation in console
        private static void RestoreConsole(AIAgent agent, AgentSession resumedSession)
        {
            // use provider to save session and get data from it
            InMemoryChatHistoryProvider? provider = agent.GetService<InMemoryChatHistoryProvider>();

            // use provider to get messages from session
            List<ChatMessage> messages = provider?.GetMessages(resumedSession) ?? [];
            // wirte messages to console
            foreach (ChatMessage message in messages!)
            {
                if (message.Role == ChatRole.User)
                {
                    Console.WriteLine($"> {message.Text}");
                }
                else if (message.Role == ChatRole.Assistant)
                {
                    Console.WriteLine($"{message.Text}");
                    Console.WriteLine();
                    Console.WriteLine(string.Empty.PadLeft(50, '*'));
                    Console.WriteLine();
                }
            }
        }


        public static async Task StoreSessionAsync(AIAgent agent, AgentSession session)
        {
            JsonElement serializedSession = await agent.SerializeSessionAsync(session);
            // write session into file saved in device
            await File.WriteAllTextAsync(ConversationPath, JsonSerializer.Serialize(serializedSession));
        }
    }
}
