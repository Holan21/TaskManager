using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Models
{
    public class ProcessInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
        public long MemoryBytes { get; set; }
    }
}
