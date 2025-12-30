using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace WebApplication1.Background
{
    public interface IAGVTaskWorkService
    {
        
        Task TaskWorkAsync(CancellationToken stoppingToken);
    }

}
