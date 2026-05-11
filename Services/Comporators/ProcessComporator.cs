using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace TaskManager.Services.Comporators
{
    internal class ProcessComporator : IEqualityComparer<Process>
    {
        public bool Equals(Process? x, Process? y)
        {
            return x.Id.Equals(y.Id);
        }

        public int GetHashCode([DisallowNull] Process obj)
        {
            return obj.GetHashCode();
        }
    }
}
