using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.Diagnostics;


namespace GenAIDemoAiAgentFrameWork._02_ChatThread
{
    internal class ChatSession
    {
        internal static async Task ChatThreadTestAsync()
        {
            var configuration = new ConfigurationBuilder()
             .AddJsonFile("appsettings.json", optional: false)
             .Build();

            var apiKey = configuration["OpenAI:ApiKey"];
            var model = configuration["OpenAI:Model"];


            //create openAI client to connect with open AI models
            OpenAI.OpenAIClient client = new OpenAIClient(apiKey);

            // Persistent Conversations in memory
            // create chat client
            // then create AIAgent with chat options with instructions and history provider
            // history provider -----> in memory 

            var chatAgent = client
                .GetChatClient(model)
                .AsAIAgent(new ChatClientAgentOptions
                {
                    ChatOptions = new ChatOptions
                    {
                        Instructions = "you are Friendly chat bot"
                    },
                    ChatHistoryProvider = new InMemoryChatHistoryProvider() //Note this is needed now in order to get the restored messages
                });

            // Set this to true to test resume of previous conversations from json file
            const bool optionToResume = true;

            AgentSession session;
            if (optionToResume)
            {
                session = await AgentSessionPersistence.ResumeChatSessionAsync(chatAgent);
            }
            else
            {
                // create new session with chat in memory of program
                session = await chatAgent.CreateSessionAsync();
            }

            while (true)
            {
                // take user input
                Console.Write("> ");
                string? input = Console.ReadLine();

                //vaildate input 
                if (!string.IsNullOrWhiteSpace(input))
                {
                    // create object from ChatMessage
                    // define role is user & input to model
                    Microsoft.Extensions.AI.ChatMessage message = new(ChatRole.User, input);
                    await foreach (AgentResponseUpdate update in chatAgent.RunStreamingAsync(message, session))
                    {
                        Console.Write(update);
                    }
                }

            

                if (optionToResume)
                {
                    await AgentSessionPersistence.StoreSessionAsync(chatAgent, session);
                }
            }




        }

    }
}
