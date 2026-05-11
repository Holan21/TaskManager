using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Exceptions
{
    public class ProcessesNotFoundException : Exception
    {
        public ProcessesNotFoundException() { }

        public ProcessesNotFoundException(string message)
            : base(message)
        {
        }

        public ProcessesNotFoundException(string message, Exception inner)
            : base(message,inner)
        {
        }

    }
}
