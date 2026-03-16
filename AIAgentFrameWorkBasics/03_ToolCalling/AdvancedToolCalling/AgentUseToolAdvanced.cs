using GenAIDemoAiAgentFrameWork._03_ToolCalling.AdvancedToolCallilng.Tools;
using GenAIDemoAiAgentFrameWork._03_ToolCalling.AdvancedToolCalling.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;
using System;
using System.Reflection;
using System.Text;

namespace GenAIDemoAiAgentFrameWork._03_ToolCalling.AdvancedToolCallilng
{
    internal class AgentUseToolAdvanced
    {
        internal static async Task AgentUseToolAdvancedTestAsync()
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var apiKey = configuration["OpenAI:ApiKey"];
            var model = configuration["OpenAI:Model"];


            //create openAI client to connect with open AI models
            OpenAI.OpenAIClient client = new OpenAIClient(apiKey);

            //Get all methods in file tool class to be used as tools
            FileSystemTools targetToolsClass = new();

            // get FileSystemTools class & read its methods 
            // choose in get methods the methods and if you want ot apply any constrains
            // get public and non static methods

            MethodInfo[] methods = typeof(FileSystemTools).GetMethods(BindingFlags.Public | BindingFlags.Instance);

            // select methods and create it as AI tool from AIfunctionFactory
            // loop in methods 
            // add it as tool
            List<AITool> listOfTools = methods.Select(x => AIFunctionFactory.Create(x, targetToolsClass)).Cast<AITool>().ToList();

            //Approval Tools
            // methods need to be approved by user
#pragma warning disable MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
            listOfTools.Add(new ApprovalRequiredAIFunction(AIFunctionFactory.Create(DangerousTools.SomethingDangerous)));

            //we can define if tools need approve 
            /*
             LLM
                 ↓
                Tool Request
                 ↓
                Tool Validato
                 ↓
                Tool Approval (optional human)
                 ↓
                Tool Execution
                 ↓
                Return Result
            */

            // create agent that handle document 
            AIAgent JuniorDeveloperAgent = client
                .GetChatClient(model)
                .AsAIAgent(
                    instructions: "You are junior developer. " +
                     " When working with files you need to provide the full path Read it from root; not just the filename",
                    tools: listOfTools
                )

                // define it as builder to add addational behaviours
                .AsBuilder()

                // use custom middle ware to call it before tools callin
                // toolCalling method 
                /*
                 run method with this overload
                async ValueTask<object?> ToolCallingMiddleware(AIAgent callingAgent, FunctionInvocationContext context, Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next, CancellationToken cancellationToken)
                 */
                .Use(ToolCallingMiddleware)//Middleware
                .Build();

            AgentSession session = await JuniorDeveloperAgent.CreateSessionAsync();

            // start conversation
            while (true)
            {
                Console.Write("> ");
                string? input = Console.ReadLine();
                // create user request
                Microsoft.Extensions.AI.ChatMessage message = new(ChatRole.User, input);

                // call agent
                AgentResponse response = await JuniorDeveloperAgent.RunAsync(message, session);

                // get from response the tool call request to be vaildate
                /* response : 
                 *             approvedToolsTobeCalled
                 *             response
                 * 
                 * */


                // the methods needed user approval           
                List<FunctionApprovalRequestContent> toolsNeedUserAppoval = response.Messages.SelectMany(x => x.Contents).OfType<FunctionApprovalRequestContent>().ToList();

                while (toolsNeedUserAppoval.Count > 0)
                {
                    // ask user for approval
                    // create new chat with function approval request with true if user vaildate
                    List<Microsoft.Extensions.AI.ChatMessage> userInputResponses = toolsNeedUserAppoval
                        .Select(functionApprovalRequest =>
                        {
                            Console.WriteLine($"The agent would like to invoke the following function, please reply Y to approve: Name {functionApprovalRequest.FunctionCall.Name}");
                            return new Microsoft.Extensions.AI.ChatMessage(ChatRole.User, [functionApprovalRequest.CreateResponse(Console.ReadLine()?.Equals("Y", StringComparison.OrdinalIgnoreCase) ?? false)]);
                        })
                        .ToList();

                    // send user chat with vaildation to agent
                    response = await JuniorDeveloperAgent.RunAsync(userInputResponses, session);

                    // agent update tools need to be approved with new tools needed
                    toolsNeedUserAppoval = response.Messages.SelectMany(x => x.Contents).OfType<FunctionApprovalRequestContent>().ToList();
                }

                Console.WriteLine(response);

#pragma warning restore MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.

            }


            async ValueTask<object?> ToolCallingMiddleware(AIAgent callingAgent, FunctionInvocationContext context, Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next, CancellationToken cancellationToken)
            {
                StringBuilder functionCallDetails = new();
                functionCallDetails.Append($"- Tool Call: '{context.Function.Name}'");
                if (context.Arguments.Count > 0)
                {
                    functionCallDetails.Append($" (Args: {string.Join(",", context.Arguments.Select(x => $"[{x.Key} = {x.Value}]"))}");
                }

                Console.WriteLine(functionCallDetails.ToString());

                return await next(context, cancellationToken);
            }


            #region register middleware inside class
            //Alternative way to register the middleware to reside inside a class (if you need extra dependencies)
            /*
            var services = new ServiceCollection()
               .AddSingleton<MyFilterClass>()
               .BuildServiceProvider();

            AIAgent agent = client
                .GetChatClient(configuration.ChatDeploymentName)
                .AsAIAgent(
                    instructions: "You are a File Expert. When working with files you need to provide the full path; not just the filename",
                    tools: listOfTools
                )
                .AsBuilder()
                .Use(services.GetRequiredService<MyFilterClass>().FunctionCallMiddleware) //Middleware
                .Build();

            public class MyFilterClass
               {
                   private readonly ILogger<MyFilterClass> _logger;

                   public MyFilterClass(ILoggerFactory loggerFactory)
                   {
                       this._logger = loggerFactory.CreateLogger<MyFilterClass>();
                   }

                   public async ValueTask<object?> FunctionCallMiddleware(AIAgent agent, FunctionInvocationContext context, Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next, CancellationToken cancellationToken)
                   {
                       this._logger.LogInformation($"Function Name: {context!.Function.Name} - Middleware 1 Pre-Invoke");
                       var result = await next(context, cancellationToken);
                       this._logger.LogInformation($"Function Name: {context!.Function.Name} - Middleware 1 Post-Invoke");

                       return result;
                   }
               }
            */
            #endregion




        }
    }
}
