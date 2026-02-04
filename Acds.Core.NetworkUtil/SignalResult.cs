using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acds.Core.NetworkUtil;

public class SignalResult
{
    public int Strength { get; set; }= -1; // 0–100 or -1 if unavailable
    public string Color { get; set; } = "Red";// , "Yellow", "Red", "Gray"
}
