using Dalamud.Game.Command;
using SentinelScheduler.Core;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Dalamud.Plugin.Ipc;
using SentinelCore.Diagnostics;
using SentinelCore.UI;

namespace SentinelScheduler;

public sealed partial class Plugin : IDalamudPlugin
{
    private const string Command = "/sscheduler";
    private readonly IDalamudPluginInterface pluginInterface;
    private readonly ICommandManager commands;
    private readonly IFramework framework;
    private readonly WindowSystem windows = new("SentinelScheduler");
    private readonly Configuration configuration;
    private readonly Monitor monitor;
    private readonly SchedulerWindow window;
    private readonly IDisposable appearance;
    private readonly SentinelSignals signals;
    private readonly WorkflowPort port;
    private readonly ICallGateProvider<string>? summary;
    private readonly IPlayerState player;
    private readonly ICallGateProvider<int>? windowProvider;
    private DateTimeOffset nextTick;

    public Plugin(IDalamudPluginInterface pluginInterface, ICommandManager commands, IFramework framework,
        IClientState clientState, ICondition condition, IDataManager data, IChatGui chat, ITextureProvider textures, IPlayerState player)
    {
        this.pluginInterface = pluginInterface;
        this.commands = commands;
        this.framework = framework;
        this.player = player;
        configuration = pluginInterface.GetPluginConfig() as Configuration ?? new();
        configuration.Normalize();
        signals = new(pluginInterface, SignalSource.Scheduler);
        monitor = new(configuration, new(clientState, condition), new WahToolsSource(pluginInterface),
            new PvpSource(pluginInterface), () => GameOceanSource.Read(data), Save,
            message => chat.Print($"[Sentinel Scheduler] {message}"), Send, signals);
        try
        {
            var provider = pluginInterface.GetIpcProvider<int>("Sentinel.SentinelScheduler.Window.v1");
            provider.RegisterFunc(monitor.ReadWindow);
            windowProvider = provider;
        }
        catch { signals.Emit(SignalKind.DependencyFailed); }
        port = new(pluginInterface, "SentinelScheduler", monitor.Describe, Control);
        try
        {
            var provider = pluginInterface.GetIpcProvider<string>("Sentinel.SentinelScheduler.Summary.v1");
            provider.RegisterFunc(() =>
            {
                var state = monitor.Describe();
                return $"{state.Task}\n{state.Step}";
            });
            summary = provider;
        }
        catch { signals.Emit(SignalKind.DependencyFailed); }
        var directory = pluginInterface.AssemblyLocation?.DirectoryName;
        window = new(configuration, monitor, Save, textures, directory is null ? string.Empty : Path.Combine(directory, "assets", "icon.png"),
            name => pluginInterface.OpenPluginInstallerTo(searchText: name))
            { Fonts = new(pluginInterface) };
        announce=message=>chat.Print("[Sentinel Scheduler] "+message);
        window.SaveBook=SaveCalendar;

        window.Report=()=>PlanningPort.Report(pluginInterface,"SentinelScheduler");
        OpenPlanPort();
        planning=new(pluginInterface,"SentinelScheduler",Offers,snapshot:Backup,restore:Restore);
        windows.AddWindow(window);
        commands.AddHandler(Command, new CommandInfo((_, _) => window.IsOpen = !window.IsOpen)
        {
            HelpMessage = "Open or close Sentinel Scheduler."
        });
        appearance = SentinelCore.UI.Appearance.Attach(pluginInterface, "SentinelScheduler");
        pluginInterface.UiBuilder.Draw += windows.Draw;
        pluginInterface.UiBuilder.OpenMainUi += OpenWindow;
        pluginInterface.UiBuilder.OpenConfigUi += OpenWindow;
        framework.Update += Update;
    }

    public void Dispose()
    {
        framework.Update -= Update;
        if (window.Book?.Travel.Dirty == true && !window.CalendarBusy) SaveCalendar();
        try { windowProvider?.UnregisterFunc(); }
        catch { /* Dalamud may have already closed the gate. */ }
        try { summary?.UnregisterFunc(); } catch { }
        try {drawHubPort?.UnregisterFunc();}catch{}
        try {planPort?.UnregisterFunc();}catch{}
        planning.Dispose();
        port.Dispose();
        monitor.Release();
        signals.Dispose();
        pluginInterface.UiBuilder.Draw -= windows.Draw;
        appearance.Dispose();
        pluginInterface.UiBuilder.OpenMainUi -= OpenWindow;
        pluginInterface.UiBuilder.OpenConfigUi -= OpenWindow;
        commands.RemoveHandler(Command);
        windows.RemoveAllWindows();
        window.Dispose();
        monitor.Flush();
    }

    private bool Control(string action)
    {
        if (!framework.IsInFrameworkUpdateThread) return false;
        switch (action)
        {
            case "Start":
            case "Resume": monitor.SetMode(MonitorMode.Monitoring); break;
            case "Pause": monitor.SetMode(MonitorMode.Paused); break;
            case "Stop": monitor.SetMode(MonitorMode.Disabled); break;
            default: return false;
        }
        return true;
    }

    private bool Send(Proposal proposal) => proposal.Step switch
    {
        Step.StartFrontline => commands.ProcessCommand("/apsg start"),
        Step.FinishMatch => commands.ProcessCommand("/apsg finish"),
        Step.RequestFish => pluginInterface.GetIpcSubscriber<uint, int, bool>("WahTools.Feesh.Catch").InvokeFunc(proposal.Item, 1),
        Step.RequestBoat => pluginInterface.GetIpcSubscriber<bool>("WahTools.Feesh.CatchTheBoat").InvokeFunc(),
        _ => false
    };

    private void OpenWindow() => window.IsOpen = true;
    private void Save() => pluginInterface.SavePluginConfig(configuration);

    private void Update(IFramework _)
    {
        var now = DateTimeOffset.UtcNow;
        if (now < nextTick && nextTick - now <= TimeSpan.FromSeconds(1))
            return;
        nextTick = now.AddSeconds(1);
        monitor.Tick(now);
        var current = monitor.Client == ClientActivity.Offline ? 0 : player.ContentId;
        CalendarTick(current,now);
        monitor.Coordinate(pluginInterface,current,Local() && !window.CalendarBusy ? window.Book : null,() =>
        {
            if (!SaveCalendar()) return false;
            window.CalendarChanged = true;
            return true;
        });
    }
}
