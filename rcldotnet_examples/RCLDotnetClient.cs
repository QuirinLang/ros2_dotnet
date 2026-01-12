using System;
using System.Threading;
using ROS2;
using Amr.PathPlanning.RoadNetworkModel;

namespace ConsoleApplication
{
    public static class RCLDotnetClient
    {
        public static void Main(string[] args)
        {
            RCLdotnet.Init();
            var node = RCLdotnet.CreateNode("client");

            var client = node.CreateClient<std_srvs.srv.SetBool, std_srvs.srv.SetBool_Request, std_srvs.srv.SetBool_Response>("test_dotnet_service_name");

            var serviceReadyChecks = new Dictionary<string, Func<bool>>
            {
                ["test_dotnet_service_name"] = client.ServerIsReady,
            };

            // TODO : _logger and cancellationToken are missing and the reference is missing too
            NodeHelper.WaitForActions(_logger, serviceReadyChecks, cancellationToken);

            var request = new std_srvs.srv.SetBool_Request();
            request.Data = true;

            var task = client.SendRequestAsync(request);

            Console.WriteLine("Sent request.");

            while (RCLdotnet.Ok())
            {
                RCLdotnet.SpinOnce(node, 500);

                if (task.IsCompletedSuccessfully)
                {
                    var response = task.Result;
                    Console.WriteLine($"Service responded with: Success '{response.Success}' Message '{response.Message}'");
                    break;
                }
                else if (task.IsFaulted)
                {
                    Console.WriteLine($"Task faulted. Exception {task.Exception}");
                    break;
                }
                else if (task.IsCanceled)
                {
                    Console.WriteLine("Task canceld.");
                    break;
                }
            }
        }
    }
}
