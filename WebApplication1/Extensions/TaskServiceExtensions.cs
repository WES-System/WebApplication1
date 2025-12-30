using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebApplication1.Background;

namespace ShippingMode.Server.Start.Extensions
{
    public static class TaskServiceExtensions
    {
        public static bool IsRunning(this ITask1Service service, CancellationToken cancellationToken)
        {
            return IsTaskRunning(service, cancellationToken).Result;
        }

        public static bool IsRunning(this ITask2Service service, CancellationToken cancellationToken)
        {
            return IsTaskRunning(service, cancellationToken).Result;
        }

        public static bool IsRunning(this ITask3Service service, CancellationToken cancellationToken)
        {
            return IsTaskRunning(service, cancellationToken).Result;
        }

        private static async Task<bool> IsTaskRunning(ITaskService taskService, CancellationToken cancellationToken)
        {
            try
            {
                await taskService.RunTaskAsync(cancellationToken);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
