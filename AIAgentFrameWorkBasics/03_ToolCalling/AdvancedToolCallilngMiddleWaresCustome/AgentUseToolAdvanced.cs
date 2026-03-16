//using GenAIDemoAiAgentFrameWork._03_ToolCalling.AdvancedToolCallilngMiddleWaresCustome.Tools;
//using Microsoft.Agents.AI;
//using Microsoft.Extensions.AI;
//using Microsoft.Extensions.Configuration;
//using OpenAI;
//using OpenAI.Chat;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Reflection;
//using System.Text;
//using System.Threading.Tasks;

//namespace GenAIDemoAiAgentFrameWork._03_ToolCalling.AdvancedToolCallilngMiddleWaresCustome
//{
//    internal class AgentUseToolAdvanced
//    {
//        internal static async Task AgentUseToolAdvancedTestAsync()
//        {
//            var configuration = new ConfigurationBuilder()
//                .AddJsonFile("appsettings.json", optional: false)
//                .Build();

//            var apiKey = configuration["OpenAI:ApiKey"];
//            var model = configuration["OpenAI:Model"];


//            //create openAI client to connect with open AI models
//            OpenAI.OpenAIClient client = new OpenAIClient(apiKey);

//            //Get all methods in file tool class to be used as tools
//            FileSystemTools targetToolsClass = new();

//            // get FileSystemTools class & read its methods 
//            // choose in get methods the methods and if you want ot apply any constrains
//            // get public and non static methods

//            MethodInfo[] methods = typeof(FileSystemTools).GetMethods(BindingFlags.Public | BindingFlags.Instance);

//            // to define method name & it's safety level
//            Dictionary<string, ToolSafetyLevel> toolSafety = new();

//            List<AITool> listOfTools = new();

//            // select methods and create it as AI tool from AIfunctionFactory
//            // loop in methods 
//            // add it as tool
//            // read attribute of safety to define tool & safety level
//            foreach (var method in methods)
//            {
//                var tool = AIFunctionFactory.Create(method, targetToolsClass);
//                listOfTools.Add((AITool)tool);

//                var attr = method.GetCustomAttribute<ToolSafetyAttribute>();

//                toolSafety[method.Name] =
//                    attr?.Level ?? ToolSafetyLevel.Safe;
//            }

//            //we can define if tools need approve 
//            /*
//             LLM
//                 ↓
//                Tool Request
//                 ↓
//                Tool Validator
//                 ↓
//                Tool Approval (optional human)
//                 ↓
//                Tool Execution
//                 ↓
//                Return Result
//            */
//            //#pragma warning disable MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
//            //            listOfTools.Add(new ApprovalRequiredAIFunction(AIFunctionFactory.Create()));
//            //#pragma warning restore MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.

//            // create agent that handle document 
//            // define tools from file
//            AIAgent JuniorDeveloperAgent = client
//                .GetChatClient(model)
//                .AsAIAgent(
//                    instructions: "You are junior developer. who wirte code in files locally in the device",
//                    tools: listOfTools
//                )

//                // define it as builder to add addational behaviours
//                .AsBuilder()

//                // use custom middle ware to call it before tools callin
//                .Use(ToolCallingMiddleware) //Middleware
//                .Build();

//            AgentSession session = await JuniorDeveloperAgent.CreateSessionAsync();

//            while (true)
//            {
//                // take request
//                Console.Write("> ");
//                string? input = Console.ReadLine();
//                // create message 
//                Microsoft.Extensions.AI.ChatMessage message = new(ChatRole.User, input);

//                // call agent
//                AgentResponse response = await JuniorDeveloperAgent.RunAsync(message, session);

//                // select from response tools to be called
//                var toolCalls = response.Messages
//                    .SelectMany(m => m.Contents)
//                    .OfType<FunctionCallContent>()
//                    .ToList();

//                // there is tools to be called
//                foreach (var call in toolCalls)
//                {
//                    if (!toolSafety.TryGetValue(call.Name, out var level))
//                        level = ToolSafetyLevel.Safe;

//                    switch (level)
//                    {
//                        case ToolSafetyLevel.Safe:
//                            await context.InvokeToolAsync(call);
//                            break;

//                        case ToolSafetyLevel.Sensitive:

//                            Console.WriteLine($"Tool '{call.Name}' requires approval.");
//                            Console.Write("Approve? (y/n): ");

//                            if (Console.ReadLine()?.ToLower() == "y")
//                                await context.InvokeToolAsync(call);
//                            else
//                                Console.WriteLine("Execution denied.");

//                            break;

//                        case ToolSafetyLevel.Dangerous:

//                            Console.WriteLine($"Tool '{call.Name}' is blocked for safety.");
//                            break;
//                    }
//                }
//                while (toolCalls.Count > 0)
//                {
                   

//                    List<Microsoft.Extensions.AI.ChatMessage> userInputResponses = toolCalls
//                        .Select(functionCallRequest =>
//                        {
//                            Console.WriteLine($"The agent would like to invoke the following function, please reply Y to approve: Name {functionApprovalRequest}");
//                            return new ChatMessage(ChatRole.User, [functionApprovalRequest.CreateResponse(Console.ReadLine()?.Equals("Y", StringComparison.OrdinalIgnoreCase) ?? false)]);
//                        })
//                        .ToList();

//                    response = await JuniorDeveloperAgent.RunAsync(userInputResponses, session);
//                    userInputRequests = response.Messages.SelectMany(x => x.Contents).OfType<FunctionApprovalRequestContent>().ToList();
//                }

//                Console.WriteLine(response);

//                Utils.Separator();
//            }
//        }





//        async ValueTask<object?> ToolCallingMiddleware(AIAgent callingAgent, FunctionInvocationContext context, Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next, CancellationToken cancellationToken)
//        {
//            StringBuilder functionCallDetails = new();
//            functionCallDetails.Append($"- Tool Call: '{context.Function.Name}'");
//            if (context.Arguments.Count > 0)
//            {
//                functionCallDetails.Append($" (Args: {string.Join(",", context.Arguments.Select(x => $"[{x.Key} = {x.Value}]"))}");
//            }

//            Utils.Gray(functionCallDetails.ToString());

//            return await next(context, cancellationToken);
//        }

//        //Alternative way to register the middleware to reside inside a class (if you need extra dependencies)
//        /*
//        var services = new ServiceCollection()
//           .AddSingleton<MyFilterClass>()
//           .BuildServiceProvider();

//        AIAgent agent = client
//            .GetChatClient(configuration.ChatDeploymentName)
//            .AsAIAgent(
//                instructions: "You are a File Expert. When working with files you need to provide the full path; not just the filename",
//                tools: listOfTools
//            )
//            .AsBuilder()
//            .Use(services.GetRequiredService<MyFilterClass>().FunctionCallMiddleware) //Middleware
//            .Build();

//        public class MyFilterClass
//           {
//               private readonly ILogger<MyFilterClass> _logger;

//               public MyFilterClass(ILoggerFactory loggerFactory)
//               {
//                   this._logger = loggerFactory.CreateLogger<MyFilterClass>();
//               }

//               public async ValueTask<object?> FunctionCallMiddleware(AIAgent agent, FunctionInvocationContext context, Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next, CancellationToken cancellationToken)
//               {
//                   this._logger.LogInformation($"Function Name: {context!.Function.Name} - Middleware 1 Pre-Invoke");
//                   var result = await next(context, cancellationToken);
//                   this._logger.LogInformation($"Function Name: {context!.Function.Name} - Middleware 1 Post-Invoke");

//                   return result;
//               }
//           }
//        */
//    }
//}
