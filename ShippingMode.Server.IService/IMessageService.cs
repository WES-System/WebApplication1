using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ShippingMode.Server.IService
{
    public interface IMessageService
    {
        Task<bool> EnqueueSnAsync(string sn, CancellationToken cancellationToken = default);
        Task<bool> RemoveSnAsync(string sn, CancellationToken cancellationToken = default);
        Task<int> GetCurrentSnCountAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<string>> GetAllSnsAsync(CancellationToken cancellationToken = default);
    }
}
