using System.Diagnostics;
using System.Collections.Concurrent;
using TaskManager.Enums;
using TaskManager.Models;
using TaskManager.Services.Locators;
using TaskManager.Services;

namespace TaskManager.ViewModels;

public class MainViewModel
{
    private RefreshSpeed _refreshSpeed = RefreshSpeed.Standard;
    private readonly ILocator<ProcessInfo[]> locator = new ProcessInfoLocator();

    public RefreshSpeed RefreshSpeed
    {
        get { return _refreshSpeed; }
        set { _refreshSpeed = value; }
    }
    public ProcessInfo[] GetProcessInfo() => locator.Locate();

}