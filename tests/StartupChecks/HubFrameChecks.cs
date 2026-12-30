using System.Reflection;
using System.Runtime.Loader;
using Dalamud.Bindings.ImGui;

internal static class HubFrameChecks
{
    private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    internal static unsafe void Run(object window,AssemblyLoadContext context,object saved)
    {
        var type=window.GetType();
        var setCalendar=type.GetMethod("SetCalendar",Flags)!;
        var book=Activator.CreateInstance(setCalendar.GetParameters()[0].ParameterType)!;
        book.GetType().GetMethod("Import")!.Invoke(book,["""[{"Plugin":"SentinelLeves","Minutes":30},{"Plugin":"SentinelWorkshop","Minutes":60}]""",DateTimeOffset.UtcNow]);
        setCalendar.Invoke(window,[book]);
        var monitor=type.GetField("monitor",Flags)!.GetValue(window)!;
        monitor.GetType().GetProperty("Now",Flags)!.SetValue(monitor,DateTimeOffset.UtcNow);
        var options=saved.GetType().GetProperty("Coordination")!.GetValue(saved)!;
        foreach(var property in new[]{"Enabled","CalendarOnly","AllowInterruptions"})
            options.GetType().GetProperty(property)!.SetValue(options,true);
        var selected=(Dictionary<string,int>)options.GetType().GetProperty("Priorities")!.GetValue(options)!;
        selected["SentinelLeves"]=1; selected["SentinelWorkshop"]=2;
        var draw=type.GetMethod("DrawHub",Flags)!.CreateDelegate<Func<string,bool>>(window);
        var core=context.LoadFromAssemblyName(new AssemblyName("SentinelCore.UI"));
        var themes=(System.Collections.IEnumerable)core.GetType("SentinelCore.UI.ThemeSpec",true)!.GetProperty("BuiltIns")!.GetValue(null)!;
        var preview=core.GetType("SentinelCore.UI.Appearance",true)!.GetMethod("Preview")!;
        var publish=core.GetType("SentinelCore.UI.EmbeddedTheme",true)!.GetMethod("Publish")!;
        var active=core.GetType("SentinelCore.UI.ObsidianStyle",true)!.GetProperty("Active")!;
        var probe=Activator.CreateInstance(core.GetType("SentinelCore.UI.ThemeSpec",true)!)!;
        const uint marker=0xe34de3;
        probe.GetType().GetProperty("Toggle")!.SetValue(probe,marker);
        int frames=0;
        var ctx=ImGui.CreateContext();
        try
        {
            var io=ImGui.GetIO();
            io.IniFilename=null;io.LogFilename=null;
            io.DisplaySize=new(1500,1100);
            io.DeltaTime=1f/60;
            io.Fonts.AddFontDefault();
            if(!io.Fonts.Build())throw new Exception("Failed to build scheduler font atlas");
            if(draw("calendar"))throw new Exception("Accepted draw outside a child");
            foreach(var theme in themes.Cast<object>().Prepend(probe))
            {
                // End the host preview before entering the provider to model separate assemblies.
                IDisposable frame;
                using((IDisposable)preview.Invoke(null,[theme])!)
                    frame=(IDisposable)publish.Invoke(null,[2,true])!;
                using var publication=frame;
                foreach(var width in new[]{420,1100})
                foreach(var section in new[]{"calendar","","priorities",""})
                {
                    ImGui.NewFrame();
                    ImGui.SetNextWindowSize(new(width,870));
                    ImGui.Begin("Hub");
                    ImGui.BeginChild("Embedded");
                    var list=ImGui.GetWindowDrawList();
                    int start=list.VtxBuffer.Size;
                    if(!draw(section) || draw("unknown"))throw new Exception("Unexpected scheduler draw result");
                    if((bool)active.GetValue(null)!)throw new Exception("Leaked Hub style");
                    if(ReferenceEquals(theme,probe) && width==1100 && section=="priorities")
                    {
                        bool painted=false;
                        for(int i=start;i<list.VtxBuffer.Size;i++)painted|=(list.VtxBuffer[i].Col&0xffffff)==marker;
                        if(!painted)throw new Exception("Scheduler priorities lost the Hub switch palette");
                    }
                    ImGui.EndChild();
                    ImGui.End();
                    ImGui.Render();
                    ++frames;
                }
            }
            Console.WriteLine($"PASS {frames} native scheduler calendar and priority frames across built-in themes at two widths");
        }
        finally {ImGui.DestroyContext(ctx);}
    }
}
