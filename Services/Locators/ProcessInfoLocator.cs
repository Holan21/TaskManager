using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Services.Locators
{
    public class ProcessInfoLocator : ILocator<ProcessInfo[]>
    {
        public ProcessInfo[] Locate()
        {
            var list = new List<ProcessInfo>();
            var processes = Process.GetProcesses();

            foreach (var p in processes)
            {
                try
                {
                    list.Add(new ProcessInfo()
                    {
                        Id = p.Id,
                        Name = p.ProcessName,
                        Status = p.Responding ? 
                            ResourceProvider.GetString("ProcessStatusRunning") :
                            ResourceProvider.GetString("ProcessStatusNotResponding"),
                        MemoryBytes = p.PrivateMemorySize64,
                    });
                }
                catch { continue; }
            }
            return list.OrderBy(x => x.Name).ToArray();
        }
    }
}
