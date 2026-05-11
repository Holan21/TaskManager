using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Services.Locators
{
    public interface ILocator<T>
    {
        T Locate();
    }
}
