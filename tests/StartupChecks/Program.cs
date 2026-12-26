using System.Reflection;
using System.Runtime.Loader;
using Dalamud.Game.Command;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

if (args.Length != 2)
    throw new ArgumentException("Pass the built plugin directory and API 15 Dalamud directory.");
var install = Path.GetFullPath(Path.Combine(args[0], "SentinelScheduler.dll"));
var libraries = Path.GetFullPath(args[1]);
var defaultContext = AssemblyLoadContext.Default;
defaultContext.Resolving += (context, name) =>
{
    var path = Path.Combine(libraries, name.Name + ".dll");
    return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
};
var context = new PluginContext(Path.GetDirectoryName(install)!);
using var stream = File.OpenRead(install);
var asm = context.LoadFromStream(stream);
if (asm.Location.Length != 0)
    throw new Exception("Expected in-memory plugin assembly.");
var type = asm.GetType("SentinelScheduler.Plugin", true)!;
foreach (var location in new FileInfo?[] { new(install), null })
{
    var messages = new List<string>();
    Func<int>? readWindow = null;
    Func<string,bool>? draw = null;
    var configType = asm.GetType("SentinelScheduler.Configuration", true)!;
    var saved = Activator.CreateInstance(configType)!;
    var theme = configType.GetProperty("Theme")!;
    if (!Equals(theme.GetValue(saved), 2)) throw new Exception("New configurations must select Obsidian.");
    var selected = location is null ? 2 : 1;
    theme.SetValue(saved, selected);
    var design = configType.GetProperty("Design")!.GetValue(saved)!;
    var size = design.GetType().GetProperty("TextScale")!;
    size.SetValue(design, 1.25f);
    configType.GetProperty("Page")!.SetValue(saved, "Fishing");
    configType.GetProperty("WindowOpacity")!.SetValue(saved, 0.60f);
    var ui = HostProxy.Create(typeof(IDalamudPluginInterface).GetProperty("UiBuilder")!.PropertyType, (m,a) => null);
    var framework = (IFramework)HostProxy.Create(typeof(IFramework), (m,a) =>
    {
        if (m.Name == "add_Update") messages.Add("framework subscribed");
        if (m.Name == "remove_Update") messages.Add("framework released");
        return null;
    });
    var client = (IClientState)HostProxy.Create(typeof(IClientState), (m,a) => m.Name == "get_IsLoggedIn" ? false : null);
    var pluginInterface = (IDalamudPluginInterface)HostProxy.Create(typeof(IDalamudPluginInterface), (m,a) => m.Name switch
    {
        "get_AssemblyLocation" => location,
        "get_UiBuilder" => ui,
        "GetPluginConfig" => saved,
        "GetIpcProvider" when location != null && Equals(a![0], "Sentinel.SentinelScheduler.Window.v1")
            => HostProxy.Create(m.ReturnType, (method, argv) =>
            {
                if (method.Name == "RegisterFunc") readWindow = (Func<int>)argv![0]!;
                if (method.Name == "UnregisterFunc") readWindow = null;
                return null;
            }),
        "GetIpcProvider" when location != null && Equals(a![0], "Sentinel.SentinelScheduler.DrawHub.v1")
            => HostProxy.Create(m.ReturnType, (method, argv) =>
            {
                if (method.Name == "RegisterFunc") draw = (Func<string,bool>)argv![0]!;
                if (method.Name == "UnregisterFunc") draw = null;
                return null;
            }),
        "GetIpcProvider" => throw new InvalidOperationException("IPC unavailable in the fallback fixture"),
        "GetIpcSubscriber" => HostProxy.Create(m.ReturnType,(method,argv) => throw new InvalidOperationException("No published plugin status in this fixture")),
        _ => null
    });
    var commands = (ICommandManager)HostProxy.Create(typeof(ICommandManager), (m,a) =>
    {
        if (m.Name is "AddHandler" or "RemoveHandler")
        {
            messages.Add(m.Name + " " + a![0]);
            return true;
        }
        return null;
    });
    var plugin = (IDalamudPlugin)Activator.CreateInstance(type,
        [pluginInterface, commands, framework, client, null, null, null, null, null])!;
    var window = type.GetField("window", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(plugin)!;
    var crest = window.GetType().GetField("crest", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(window)!;
    var path = (string)crest.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic).Single(f => f.FieldType == typeof(string)).GetValue(crest)!;
    if (location is null ? path != string.Empty : !File.Exists(path))
        throw new Exception("Invalid crest path or fallback.");
    var configuration = type.GetField("configuration", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(plugin)!;
    if (!ReferenceEquals(configuration, saved) || !Equals(configType.GetProperty("Page")!.GetValue(configuration), "Fishing")
        || !Equals(configType.GetProperty("WindowOpacity")!.GetValue(configuration), 0.60f))
        throw new Exception("Saved page and opacity were not restored by startup.");
    if (!Equals(theme.GetValue(configuration), selected) || !Equals(size.GetValue(design), 1.25f))
        throw new Exception("Startup changed the theme or saved text scale.");
    if (location != null && readWindow?.Invoke() != -1)
        throw new Exception("Expected the window IPC to return unavailable before the first observation.");
    if (location != null && (draw == null || draw("calendar") || draw("priorities") || draw("unexpected")))
        throw new Exception("Hub controls should be registered but unavailable before login.");
    if (location != null) HubFrameChecks.Run(window,context,saved);
    plugin.Dispose();
    if (draw != null) throw new Exception("Hub IPC leaked after shutdown.");
    if (readWindow != null) throw new Exception("Window IPC leaked after shutdown.");
    if (!messages.SequenceEqual(new[]{"AddHandler /sscheduler","framework subscribed","framework released","RemoveHandler /sscheduler"}))
        throw new Exception("Unexpected startup/shutdown events: " + string.Join(", ", messages));
}
Console.WriteLine("PASS in-memory plugin startup, saved preferences, command registration, disposal and crest path/fallback using a simulated Dalamud host.");

public class HostProxy : DispatchProxy
{
    private Func<MethodInfo,object?[]?,object?>? call;
    public static object Create(Type type, Func<MethodInfo,object?[]?,object?> call)
    {
        var result = DispatchProxy.Create(type, typeof(HostProxy));
        ((HostProxy)result).call = call;
        return result;
    }

    protected override object? Invoke(MethodInfo? method, object?[]? arguments) =>
        call?.Invoke(method!, arguments);
}

public class PluginContext(string path) : AssemblyLoadContext("Sentinel Scheduler preview fixture", true)
{
    protected override Assembly? Load(AssemblyName name)
    {
        var file = Path.Combine(path, name.Name + ".dll");
        return name.Name != "SentinelScheduler" && File.Exists(file) ? LoadFromAssemblyPath(file) : null;
    }
}
