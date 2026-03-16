using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenAIDemoAiAgentFrameWork._01_BasicAgentChat
{
    internal class BasicAgentChat
    {
        /* Steps:
        * 1: Create an 'OpenAI API Account'
        * 2: Add Nuget Packages (OpenAI + Microsoft.Agents.AI.OpenAI)
        * 3: Create an OpenAIClient
        * 4: Get a ChatClient and Create an AI Agent from it
        * 5: Call RunAsync or RunStreamingAsync
 */

        internal static async Task BasicAgentChatTestAsync()
        {
            var configuration = new ConfigurationBuilder()
               .AddJsonFile("appsettings.json", optional: false)
               .Build();

            var apiKey = configuration["OpenAI:ApiKey"];
            var model = configuration["OpenAI:Model"];

            //create openAI client to connect with open AI models
            OpenAI.OpenAIClient client = new OpenAIClient(apiKey);

            //create chat client to chat with model
            AIAgent agent = client.GetChatClient(model).AsAIAgent();

            // call agent chat and ask and diplay response from model

            //AgentResponse response = await agent.RunAsync("hello chat");
            //Console.WriteLine(response);

            // run it as streaming response
            await foreach (AgentResponseUpdate update in agent.RunStreamingAsync("How to make soup?"))
            {
                Console.Write(update);
            }

            // make chat open between user and model
            while (true)
            {
                Console.Write(">");
                string? userMessage = Console.ReadLine();
                Microsoft.Extensions.AI.ChatMessage message = new Microsoft.Extensions.AI.ChatMessage(ChatRole.User, userMessage);

                await foreach (AgentResponseUpdate update in agent.RunStreamingAsync(message))
                {
                    Console.Write(update);
                }

            }

            // detect usage & tokens 
            /*
             * in response of request in Usage we can found 
             * input tokens
             * output tokens
             * additional tokens
             * reasanoing tokens
             */

            // the streaming will not have usage untill streaming finish

            // AI cost overview
            // calucation cost depend on input tokens , output tokens 
            // the reasoning consume much higher tokens







        }
    }
}
