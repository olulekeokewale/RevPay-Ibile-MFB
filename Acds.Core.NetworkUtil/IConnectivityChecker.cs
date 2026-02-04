using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acds.Core.NetworkUtil;

public interface IConnectivityChecker
{
    Task<bool> IsInternetAvailableAsync();
    SignalResult GetSignalStrength();
    string GetLocalIp();
    string GetClientIpFromContext(object httpContext);
}
