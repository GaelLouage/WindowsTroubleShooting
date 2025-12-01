using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsTroubleShooting.Services.Interfaces;

namespace WindowsTroubleShooting.Services.Classes
{
    public class TroubleShootingService : ITroubleShootingService
    {
        public void OpenMMC(string snapinOrExe)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = snapinOrExe,
                    UseShellExecute = true // Important for launching Windows apps
                });
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
                Console.WriteLine($"Error opening {snapinOrExe}: {ex.Message}");
            }
        }
        public void OpenResourceMonitor()
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "resmon.exe",
                UseShellExecute = true
            });
        }
    }
}
