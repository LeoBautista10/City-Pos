using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Print
{
    public static class ProcessExtentions
    {
        public static async Task<bool> WaitForExitAsync(
            this Process process, TimeSpan timeout)
        {
            return await Task.Factory.StartNew(
                () => process.WaitForExit((int)timeout.TotalMilliseconds));
        }
    }
}
