using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenAIDemoAiAgentFrameWork._03_ToolCalling.BasicToolCalling
{
    internal class AgentUseToolBasic
    {
        internal static async Task TestAgentUseToolBasicTestAsync()
        {
            var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

            var apiKey = configuration["OpenAI:ApiKey"];
            var model = configuration["OpenAI:Model"];


            //create openAI client to connect with open AI models
            OpenAI.OpenAIClient client = new OpenAIClient(apiKey);

            // Create chat agent giving instruction & tools to be used
            //tool call detection
            //argument parsing
            //method invocation
            //result injection

            ChatClientAgent chatAgent = client.GetChatClient(model)
                .AsAIAgent(
                    instructions: "You are a Time Expert",
                    tools:
                    [
                        // define AI function that AI will be used by adding method to AIfunctionFactory
                       
                        // AI detect depend on user request if functions needed to call
                        // frameword call it if AI request it
                        // internally AI is make structured tool send with request
                        /*
                         * {
                              "messages":[
                              {"role":"user","content":"what time is it"}
                               ],
                               "tools":[
                                     {
                                        "type":"function",
                                        "function":{
                                        "name":"current_date_and_time",
                                        "parameters":{}
                                         }
                                     }
                                  ]

                         */
                        // parse response from model
                        // internaly AI return response call too in json
                        /*
                         * {
                           "tool_calls":[
                        { "name":"current_date_and_time", "arguments":{} }]}
                         * 
                         */



                        // result send to model

                        // model test result of tool calling with user request
                        // if anthor tools needed -----> calling it again

                        AIFunctionFactory.Create(Tools.CurrentDataAndTime, "current_date_and_time"),
                        AIFunctionFactory.Create(Tools.CurrentTimezone, "current_timezone")
                    ]
                );

            //summary
            // C# method
            //   │
            //reflection
            //   │
            //JSON tool schema
            //   │
            //send to LLM
            //   │
            //LLM decides tool
            //   │
            //tool call response
            //   │
            //framework parses
            //   │
            //execute method
            //   │
            //send result to LLM
            //   │
            //final answer

            // add session to save conversation between chat agent and user
            AgentSession session = await chatAgent.CreateSessionAsync();

            while (true)
            {
                // take input from user
                Console.Write("> ");
                string? input = Console.ReadLine();
                // pass user message to AI by creating chatmessage and define rule
                Microsoft.Extensions.AI.ChatMessage message = new(ChatRole.User, input);

                // run AI and get response
                AgentResponse response = await chatAgent.RunAsync(message, session);
                Console.WriteLine(response);
            }

        }
    }
}
