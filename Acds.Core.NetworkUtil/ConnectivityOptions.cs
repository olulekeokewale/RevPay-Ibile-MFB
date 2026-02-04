using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acds.Core.NetworkUtil;

public class ConnectivityOptions
{
    /// <summary>
    /// URL used to test internet availability.
    /// </summary>
    public string TestUrl { get; set; } = "https://www.google.com";
}
