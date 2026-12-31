using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Plugin.Services;
using SentinelCore.UI;
using SentinelScheduler.Core;

namespace SentinelScheduler;

internal sealed partial class SchedulerWindow : Window, IDisposable
{
    private static readonly (string Name, FontAwesomeIcon Icon)[] Pages =
    [
        ("Dashboard", FontAwesomeIcon.Home), ("Schedule", FontAwesomeIcon.CalendarAlt),
        ("Fishing", FontAwesomeIcon.Fish), ("PvP", FontAwesomeIcon.Crosshairs),
        ("Priorities", FontAwesomeIcon.SortAmountDown), ("Statistics", FontAwesomeIcon.ChartBar),
        ("Plugins", FontAwesomeIcon.Cubes), ("Settings", FontAwesomeIcon.Cog),
        ("About", FontAwesomeIcon.InfoCircle), ("Calendar", FontAwesomeIcon.CalendarAlt)
    ];

    private static readonly ObsidianPage[] ObsidianPages =
    [
        new(0, "Dashboard", ObsidianIcon.Grid),
        new(1, "Schedule", ObsidianIcon.Calendar),
        new(2, "Fishing", ObsidianIcon.Clock),
        new(3, "PvP", ObsidianIcon.Target),
        new(4, "Priorities", ObsidianIcon.Layers),
        new(5, "Statistics", ObsidianIcon.Pulse),
        new(6, "Plugins", ObsidianIcon.Puzzle, true),
        new(7, "Settings", ObsidianIcon.Gear),
        new(8, "About", ObsidianIcon.Book), new(9, "Calendar", ObsidianIcon.Calendar)
    ];

    public ObsidianFonts? Fonts { get; init; }
    private ObsidianStyle.Scope obsidianScope;
    private bool usingObsidian;
    private static float UiScale => ObsidianStyle.Active ? ObsidianStyle.Scale : ImGuiHelpers.GlobalScale;
    private readonly Configuration config;
    private readonly Monitor monitor;
    private readonly Action save;
    private readonly SentinelCardAction fishingInstaller, pvpInstaller;
    private readonly SentinelPluginCrest crest;
    private readonly SentinelModernAppShellState shell = new();
    private readonly SentinelModernStyleScope style = new();
    private readonly SentinelModernNavItem[] navigation;
    private bool minimized;
    private bool restoreSize;
    private Vector2 fullSize = new(780, 575);
    private Proposal? armed;
    private DateTimeOffset armedUntil;
    private string fish = "";
    private string opens = "";
    private string closes = "";
    private string inputFeedback = "";

    public SchedulerWindow(Configuration config, Monitor monitor, Action save, ITextureProvider textures, string iconPath, Action<string> installer)
        : base("Sentinel Scheduler###SentinelScheduler", SentinelModernWindowChrome.UseCustomHeader(ImGuiWindowFlags.None))
    {
        this.config = config;
        this.monitor = monitor;
        this.save = save;
        crest = new(textures, iconPath);
        fishingInstaller = new("Installer", true, () => installer("WahTools"));
        pvpInstaller = new("Installer", true, () => installer("Auto PvP Series Grind"));
        navigation = Pages.Select(page => new SentinelModernNavItem(page.Name, null, page.Name)
        {
            DrawIcon = context => Glyph(page.Icon, context.DrawList, context.Minimum, context.Maximum, context.Colour)
        }).ToArray();
        if (!Pages.Any(page => page.Name == config.Page))
            config.Page = "Dashboard";
        Size = new(780, 575);
        SizeCondition = ImGuiCond.FirstUseEver;
    }

    public void Dispose()
    {
        Fonts?.Dispose();
        shell.Dispose();
        style.Dispose();
    }

    public override void PreDraw()
    {
        var scale = ImGuiHelpers.GlobalScale;
        usingObsidian = Appearance.Resolve(config.Theme) == Obsidian.Theme;
        style.PushAppShell(scale);
        obsidianScope = usingObsidian ? ObsidianStyle.Push(config.Design, Fonts) : default;
        SentinelWindowOpacity.Prepare(config.WindowOpacity, true);
        var compactSize = usingObsidian ? new Vector2(710, 48) : new Vector2(460, 96);
        var normal = usingObsidian
            ? Vector2.Clamp(ImGui.GetIO().DisplaySize / scale - new Vector2(32), new Vector2(380, 400), new Vector2(976, 704))
            : new Vector2(780, 575);
        Size = minimized ? compactSize : restoreSize ? fullSize : normal;
        SizeCondition = minimized || restoreSize ? ImGuiCond.Always : ImGuiCond.FirstUseEver;
        restoreSize = false;
        Flags = SentinelModernWindowChrome.UseCustomHeader(minimized
            ? ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoSavedSettings : ImGuiWindowFlags.None);
        if (usingObsidian) Flags |= ImGuiWindowFlags.NoBackground;
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = minimized ? compactSize : new Vector2(380, 400),
            MaximumSize = minimized ? compactSize : new Vector2(float.MaxValue)
        };
    }

    public override void PostDraw()
    {
        obsidianScope.Dispose();
        obsidianScope = default;
        style.Pop();
    }

    public override void Draw()
    {
        var scale = ImGuiHelpers.GlobalScale;
        if (!minimized) fullSize = ImGui.GetWindowSize() / scale;
        var small = minimized;
        var opacity = SentinelWindowOpacity.Normalize(config.WindowOpacity);
        if (usingObsidian)
        {
            var index = Array.FindIndex(ObsidianPages, page => page.Label == config.Page);
            if (index < 0) index = 0;
            var mode = monitor.Mode;
            var color = mode == MonitorMode.Monitoring ? Obsidian.Mint : mode == MonitorMode.Paused ? Obsidian.Gold : Obsidian.Silver;
            ObsidianWindow.Draw("Sentinel Scheduler", scale, config.Design,
                new(opacity, value => config.WindowOpacity = value, save), small,
                () => { minimized = !small; restoreSize = small; armed = null; }, () => IsOpen = false,
                small ? MiniStatus() : mode.ToString(), ObsidianPages, index,
                selected => { config.Page = ObsidianPages[selected].Label; save(); },
                [new(mode.ToString(), color, monitor.Plan.Reason)], canvas =>
                {
                    canvas.Text(config.Page, 6, 42, 34, canvas.Width - 202, bold: true);
                    canvas.Pill(mode.ToString(), canvas.Width - 185, 20, 182, 44, color, dot: true);
                    canvas.Cursor(4, 82);
                    DrawPage();
                });
            return;
        }
        SentinelModernAppShell.Draw(new("SentinelScheduler.Modern", "Sentinel Scheduler", config.Page)
        {
            Scale = scale,
            DeltaTime = ImGui.GetIO().DeltaTime,
            ContextLabel = small ? monitor.Mode.ToString() : config.Page,
            IsCollapsed = small,
            CollapseTooltip = small ? "Restore" : "Minimize",
            RequestCollapse = () => { minimized = !small; restoreSize = small; armed = null; },
            Layout = small ? SentinelModernAppLayoutOptions.Compact with
            {
                HidePrimaryNavigation = true, ContentPadding = 7, MinimumContentHeight = 24
            } : SentinelModernAppLayoutOptions.Compact with
            {
                RailButtonSize = Math.Clamp((ImGui.GetWindowHeight() / scale - 112) / Pages.Length - 8, 20, 41)
            },
            ReducedMotion = config.ReducedMotion,
            WindowOpacity = new(opacity, value => config.WindowOpacity = value, save),
            CanvasOpacity = opacity,
            EnableWindowDragging = true,
            DrawPluginIcon = context => crest.Draw(context, fallback => Glyph(FontAwesomeIcon.CalendarAlt,
                fallback.DrawList, fallback.Minimum, fallback.Maximum, SentinelThemePalette.Text)),
            RequestClose = () => IsOpen = false
        }, shell, navigation, page => { config.Page = page; save(); }, small ? DrawMini : DrawPage);
    }

    private void DrawMini() => ImGui.TextUnformatted(MiniStatus());

    private string MiniStatus()
    {
        var next = monitor.Plan.Selected ?? monitor.Plan.Next;
        return next is null ? Label(monitor.Plan.State)
            : $"{next.Window.Target}  •  {(next.State == WindowState.Open ? "Open" : Countdown(next.Window.Opens))}  •  {Label(monitor.Client)}";
    }

    private void DrawHandoff()
    {
        var offer = monitor.Offer;
        if (armed != offer || DateTimeOffset.UtcNow >= armedUntil) armed = null;
        ImGui.TextWrapped(offer.Detail);
        if (offer.Step != Step.None)
        {
            var label = offer.Step switch
            {
                Step.FinishMatch => "Finish after this match",
                Step.StartFrontline => "Start Frontline",
                Step.RequestBoat => "Request Indigo boat",
                _ => "Request fish in WahTools"
            };
            if (armed is null)
            {
                if (ImGui.Button(label)) { armed = offer; armedUntil = DateTimeOffset.UtcNow.AddSeconds(15); }
            }
            else
            {
                if (ImGui.Button("Verified • " + label)) { armed = null; monitor.Confirm(offer); }
                ImGui.SameLine();
                if (ImGui.Button("Cancel")) armed = null;
            }
        }
        if (monitor.Receipt.Length > 0) ImGui.TextWrapped(monitor.Receipt);
    }

    public override void OnClose()
    {
        armed = null;
        if (minimized) { minimized = false; restoreSize = true; }
    }

    private void DrawPage()
    {
        if (config.Page != "Dashboard") armed = null;
        switch (config.Page)
        {
            case "Calendar": CalendarPage(); break;
            case "Schedule": DrawSchedule(); break;
            case "Fishing": DrawFishing(); break;
            case "PvP": DrawPvp(); break;
            case "Priorities": DrawPriorities(); break;
            case "Statistics": DrawStatistics(); break;
            case "Plugins": DrawProvider(fishing: true); DrawProvider(fishing: false); break;
            case "Settings": DrawSettings(); break;
            case "About": DrawAbout(); break;
            default: DrawDashboard(); break;
        }
    }

    private void MonitorControls(MonitorMode active, bool ready)
    {
        ButtonWithState("Start Scheduler", active == MonitorMode.Disabled, () => monitor.SetMode(MonitorMode.Monitoring));
        WrapButton(active == MonitorMode.Paused ? "Resume Scheduler" : "Pause Scheduler");
        if (active == MonitorMode.Paused)
            ButtonWithState("Resume Scheduler", true, () => monitor.SetMode(MonitorMode.Monitoring));
        else
            ButtonWithState("Pause Scheduler", ready, () => monitor.SetMode(MonitorMode.Paused));
        WrapButton("Stop Scheduler");
        ButtonWithState("Stop Scheduler", active != MonitorMode.Disabled, () => monitor.SetMode(MonitorMode.Disabled));
    }

    private void DrawDashboard()
    {
        var plan = monitor.Plan;
        if(ImGui.SmallButton("Open weekly calendar")){ config.Page="Calendar"; save(); }
        ImGui.SameLine();
        if(ImGui.SmallButton("Report Issue"))Report?.Invoke();
        if(Slots.Length>0)ImGui.TextWrapped($"Calendar · {Slots[0].Item.Activity.Plugin} · {Slots[0].Starts.ToLocalTime():ddd HH:mm}");
        var active = monitor.Mode;
        var ready = active == MonitorMode.Monitoring;
        SentinelStatusCard.Draw("monitor", "Schedule monitor", Label(plan.State),
            ready ? SentinelCardTone.Enabled : SentinelCardTone.Neutral, UiScale, plan.Reason);
        if (config.Coordination.Enabled)
        {
            Value("Sentinel workflows", monitor.CoordinationStatus);
            Value("Movement", monitor.MovementStatus);
        }
        MonitorControls(active,ready);
        if (ImGui.Button("Reevaluate Schedule"))
            monitor.Refresh();
        WrapButton("Skip Next Activity");
        ButtonWithState("Skip Next Activity", plan.Next is not null, () => monitor.Mark(plan.Next!, WindowOutcome.Skipped));

        ImGui.Spacing();
        if (ready)
        {
            DrawHandoff();
            if (plan.Selected is { } current && current.State == WindowState.Open)
            {
                var rule = FishForecast.Targets.FirstOrDefault(f => f.Name == current.Window.Target);
                if (rule is not null && ImGui.SmallButton($"Mark {rule.Name} caught"))
                {
                    config.ExcludedFish.Add(rule.Id);
                    monitor.Mark(current, WindowOutcome.Completed);
                    Changed();
                }
            }
        }
        Value("Observed activity", Label(monitor.Client));
        Value("Provider activity", monitor.Fishing.Detail);
        Value("External providers", "Supervised • confirm each request");
        var bigFish = plan.Schedule.FirstOrDefault(row => row.Window.Kind == ActivityKind.BigFish && row.IsPending);
        var voyage = plan.Schedule.FirstOrDefault(row => row.Window.Kind == ActivityKind.OceanFishing && row.IsPending);
        var next = plan.Next;
        if (next is not null)
        {
            Value("Next scheduled activity", $"{ActivityName(next.Window)} • {Time(next.Window.Opens)}");
            Value("Preparation", Countdown(next.PrepareAt));
        }
        Value("Next target fish", next?.Window.Target ?? "None scheduled");
        Value("Next Big Fish window", bigFish is null ? "None scheduled" : $"{bigFish.Window.Target} • {Time(bigFish.Window.Opens)} • {Countdown(bigFish.Window.Opens)}");
        Value("Next eligible voyage", voyage is null ? "None scheduled" : $"{Time(voyage.Window.Opens)} • {Countdown(voyage.Window.Opens)}");
        Value("PvP preparation cutoff", plan.PvpCutoff is { } cutoff ? $"{Time(cutoff)} • {Countdown(cutoff)}" : "None in the displayed schedule");
        if (plan.Selected is { } selected)
            Value("Current reservation", $"{selected.Window.Target} • closes {Time(selected.Window.Closes)}");
        ImGui.Spacing();
        DrawProvider(fishing: true);
        DrawProvider(fishing: false);
    }

    private void DrawSchedule()
    {
        var rows = monitor.Plan.Schedule
            .Where(row => row.IsPending || row.Window.Closes >= monitor.Now.AddHours(-24))
            .OrderBy(row => row.IsPending ? 0 : 1).ThenBy(row => row.Window.Opens)
            .ToArray();
        if (rows.Length == 0)
        {
            ImGui.TextWrapped("No windows to display. Add a Big Fish window or enable the Coral Manta forecast under Fishing.");
            return;
        }

        foreach (var row in rows)
        {
            ImGui.PushID(row.Window.Key);
            var title = $"{ActivityName(row.Window)} • {row.Window.Target}";
            var colour = row.State switch
            {
                WindowState.Missed => SentinelCardTone.Error,
                WindowState.Reserved => SentinelCardTone.Warning,
                WindowState.Open or WindowState.Completed => SentinelCardTone.Enabled,
                _ when row.Overlaps => SentinelCardTone.Warning,
                _ => SentinelCardTone.Neutral
            };
            var suffix = row.Overlaps ? " • Overlapping reservation" : "";
            SentinelStatusCard.Draw("window", title, $"{Label(row.State)} • P{row.Priority}{suffix}",
                colour, UiScale, row.Window.Detail);
            Value(row.Window.Kind == ActivityKind.OceanFishing ? "Registration" : "Fishing window",
                $"{Time(row.Window.Opens)} to {Time(row.Window.Closes)}");
            Value("Preparation", $"{Time(row.PrepareAt)} • {Countdown(row.PrepareAt)}");
            Value(row.State == WindowState.Open ? "Time remaining" : "Opening", Countdown(
                row.State == WindowState.Open ? row.Window.Closes : row.Window.Opens));
            if (row.IsPending && ImGui.SmallButton("Skip"))
                monitor.Mark(row, WindowOutcome.Skipped);
            if (row.State is WindowState.Open or WindowState.Elapsed or WindowState.Missed)
            {
                if (row.State == WindowState.Open)
                    ImGui.SameLine();
                if (ImGui.SmallButton("Mark completed"))
                    monitor.Mark(row, WindowOutcome.Completed);
            }
            if (row.State is WindowState.Completed or WindowState.Missed or WindowState.Skipped &&
                ImGui.SmallButton("Clear outcome"))
                monitor.ClearOutcome(row);
            ImGui.Spacing();
            ImGui.PopID();
        }
    }

    private void DrawFishing()
    {
        DrawProvider(fishing: true);
        ImGui.Separator();
        ImGui.TextUnformatted("Big Fish");
        Toggle("Include Big Fish", config.Planning.BigFishEnabled, value => config.Planning.BigFishEnabled = value);
        Minutes("Big Fish preparation", config.Planning.BigFishBufferMinutes, value => config.Planning.BigFishBufferMinutes = value);
        ImGui.TextWrapped("Local weather forecasts. Uncheck fish you have caught or want to ignore. These choices are saved locally and do not sync with WahTools.");
        foreach (var target in FishForecast.Targets)
        {
            Toggle(target.Name, !config.ExcludedFish.Contains(target.Id), enabled =>
            {
                if (enabled) config.ExcludedFish.Remove(target.Id);
                else config.ExcludedFish.Add(target.Id);
            });
            var upcoming = monitor.Plan.Schedule.FirstOrDefault(r => r.IsPending && r.Window.Target == target.Name);
            if (upcoming is not null)
                ImGui.TextWrapped($"{target.Zone} • {Time(upcoming.Window.Opens)} • {Countdown(upcoming.Window.Opens)}");
        }
        ImGui.Separator();
        ImGui.TextUnformatted("Additional manual windows");
        ImGui.SetNextItemWidth(-1);
        ImGui.InputTextWithHint("##Fish", "Target fish", ref fish, 80);
        ImGui.SetNextItemWidth(-1);
        ImGui.InputTextWithHint("##Open", "Opens • YYYY-MM-DD HH:MM +/-HH:MM", ref opens, 32);
        ImGui.SetNextItemWidth(-1);
        ImGui.InputTextWithHint("##Close", "Closes • YYYY-MM-DD HH:MM +/-HH:MM", ref closes, 32);
        if (ImGui.Button("Add window"))
            AddWindow();
        if (inputFeedback.Length > 0)
            ImGui.TextWrapped(inputFeedback);
        foreach (var window in config.BigFishWindows.OrderBy(window => window.Opens).ToArray())
        {
            ImGui.PushID(window.Key);
            if (ImGui.SmallButton("Remove"))
            {
                config.BigFishWindows.Remove(window);
                config.Outcomes.Remove(window.Key);
                Changed();
            }
            ImGui.SameLine();
            ImGui.TextWrapped($"{window.Target} • {Time(window.Opens)}");
            ImGui.PopID();
        }

        ImGui.Separator();
        ImGui.TextUnformatted("Ocean Fishing");
        Toggle("Include Ocean Fishing", config.Planning.OceanEnabled, value => config.Planning.OceanEnabled = value);
        Toggle("Track Coral Manta", config.TrackCoralManta, value => config.TrackCoralManta = value);
        Toggle("Coral Manta caught (manual)", config.CoralMantaCaught, value => config.CoralMantaCaught = value);
        Toggle("Stop tracking caught targets", config.Planning.StopTrackingCaughtOceanFish, value => config.Planning.StopTrackingCaughtOceanFish = value);
        Toggle("Resume PvP planning after the voyage", config.Planning.ResumePvpAfterVoyage, value => config.Planning.ResumePvpAfterVoyage = value);
        Minutes("Ocean Fishing preparation", config.Planning.OceanBufferMinutes, value => config.Planning.OceanBufferMinutes = value);
        Value("Indigo voyage forecast", monitor.OceanForecastAvailable ? "Calculated locally from game sheets" : "Unavailable");
        var voyage = monitor.Plan.Schedule.FirstOrDefault(row => row.Window.Kind == ActivityKind.OceanFishing && row.IsPending);
        if (voyage is not null)
        {
            Value("Next registration", $"{Time(voyage.Window.Opens)} • {voyage.Window.Detail}");
            if (ImGui.Button("Skip this voyage"))
                monitor.Mark(voyage, WindowOutcome.Skipped);
        }
    }

    private void AddWindow()
    {
        if (!ActivityWindow.TryParseBigFish(fish, opens, closes, out var window) || window is null)
            inputFeedback = "Enter the fish name and two valid timestamps with an explicit UTC offset. Closing must follow opening.";
        else if (window.Closes <= monitor.Now)
            inputFeedback = "Enter a window that is currently open or upcoming.";
        else if (config.BigFishWindows.Any(item => item.Key == window.Key))
            inputFeedback = "This target already has a window at that opening time.";
        else
        {
            config.BigFishWindows.Add(window);
            fish = opens = closes = "";
            inputFeedback = "Window added.";
            Changed();
        }
    }

    private void DrawPvp()
    {
        DrawProvider(fishing: false);
        var modes = new[] { "Frontline", "Crystalline Conflict", "Rival Wings" };
        var mode = Math.Clamp((int)config.Planning.PvpMode, 0, modes.Length - 1);
        if (ImGui.Combo("Mode estimate", ref mode, modes, modes.Length))
        {
            config.Planning.PvpMode = (PvpMode)mode;
            Changed();
        }
        Minutes("Minimum downtime", config.Planning.MinimumDowntimeMinutes, value => config.Planning.MinimumDowntimeMinutes = value);
        Minutes("Frontline queue and match", config.Planning.FrontlineQueueAndMatchMinutes, value => config.Planning.FrontlineQueueAndMatchMinutes = value);
        Minutes("Crystalline Conflict queue and match", config.Planning.ConflictQueueAndMatchMinutes, value => config.Planning.ConflictQueueAndMatchMinutes = value);
        Minutes("Rival Wings queue and match", config.Planning.RivalWingsQueueAndMatchMinutes, value => config.Planning.RivalWingsQueueAndMatchMinutes = value);
        Value("Effective time budget", $"{config.Planning.PvpTimeBudget.TotalMinutes:0} min");
        Value("Preparation cutoff", monitor.Plan.PvpCutoff is { } cutoff ? Time(cutoff) : "None scheduled");
        Value("Duty Finder", monitor.Client == ClientActivity.Queued ? "Queued" : Label(monitor.Client));
        Value("Current PvP match", monitor.Client == ClientActivity.Pvp ? "Inside a PvP duty" : "No PvP duty observed");
        Value("Series goal", "Unavailable from provider");
        ImGui.TextWrapped("Select the actual queue mode and Series goal inside Auto PvP Series Grind. This page sets the estimate used by Scheduler.");
    }

    private void DrawPriorities()
    {
        ImGui.TextWrapped("Lower numbers take priority when fishing reservations overlap. An active reservation always blocks new PvP recommendations.");
        Priority("Ocean Fishing", config.Planning.OceanPriority, value => config.Planning.OceanPriority = value);
        Priority("Open Big Fish window", config.Planning.OpenFishPriority, value => config.Planning.OpenFishPriority = value);
        Priority("Big Fish preparation", config.Planning.FishPreparationPriority, value => config.Planning.FishPreparationPriority = value);
        Priority("PvP downtime", config.Planning.PvpPriority, value => config.Planning.PvpPriority = value);
        Value("Idle priority", "5");
        Toggle("Include Big Fish##priority", config.Planning.BigFishEnabled, value => config.Planning.BigFishEnabled = value);
        Toggle("Include Ocean Fishing##priority", config.Planning.OceanEnabled, value => config.Planning.OceanEnabled = value);
        Toggle("Include PvP planning", config.Planning.PvpEnabled, value => config.Planning.PvpEnabled = value);

        ImGui.Separator();
        var options = config.Coordination;
        Toggle("Coordinate Sentinel queues while monitoring", options.Enabled, v => options.Enabled = v);
        if (!options.Enabled) return;
        Toggle("Require calendar slots for Leves and Workshop", options.CalendarOnly, v => options.CalendarOnly = v);
        ImGui.TextWrapped(options.CalendarOnly
            ? "Mark eligible entries in Calendar to request the configured queue once per slot. Other selected queues run once per monitoring session. Lower numbers take priority."
            : "Selected queues may start as soon as monitoring is active, once per session. Lower numbers take priority. Enable calendar slots before selecting Leves or Workshop for timed starts.");
        foreach (var (id, name) in CoordinationSettings.Supported)
        {
            var enabled = options.Priorities.TryGetValue(id, out var priority);
            Toggle(name, enabled, v =>
            {
                if (v) options.Priorities[id] = 3;
                else options.Priorities.Remove(id);
            });
            if (enabled) Priority($"{name} priority", priority, v => options.Priorities[id] = v);
        }
        Toggle("Reserve time for Train auto-join", options.ReserveForTrain, v => options.ReserveForTrain = v);
        if (options.ReserveForTrain)
            Minutes("Train preparation", options.TrainLeadMinutes, v => options.TrainLeadMinutes = v);
        Minutes("Minimum free time before preparation", options.MinimumGapMinutes, v => options.MinimumGapMinutes = v);
        Toggle("Reserve estimated travel time", options.UseTravelEstimates, v => options.UseTravelEstimates = v);
        if (options.UseTravelEstimates)
        {
            ImGui.TextWrapped("Reserve the median of up to 11 successful routes in addition to the minimum gap. This can advance reminders but never starts a queue before its scheduled time.");
            foreach (var (id, name) in CoordinationSettings.Supported)
            {
                int seconds = monitor.TravelSeconds(Book, id);
                if (seconds > 0) Value(name + " travel", $"{seconds}s");
            }
        }
        Value("Movement", monitor.MovementStatus);
        Toggle("Pause selected workflows for reservations or higher priorities", options.AllowInterruptions, v => options.AllowInterruptions = v);
        if (options.AllowInterruptions)
            Toggle("Resume only workflows paused by Scheduler", options.ResumeInterrupted, v => options.ResumeInterrupted = v);
        ImGui.TextWrapped("Fishing preparation uses your fishing buffers. Train must have an eligible auto-join listing. Workshop handles its own repair hold. Scheduler waits for safe boundaries and never auto-confirms fishing or PvP.");
        Value("Decision", monitor.CoordinationStatus);
    }

    private void DrawStatistics()
    {
        var time = config.Time;
        Value("Monitoring time", Duration(time.MonitoringSeconds));
        Value("Fishing observed", Duration(time.FishingSeconds));
        Value("Ocean Fishing observed", Duration(time.OceanSeconds));
        Value("PvP observed", Duration(time.PvpSeconds));
        Value("Idle observed", Duration(time.IdleSeconds));
        Value("Opportunities completed (manual)", config.Outcomes.Values.Count(item => item.Outcome == WindowOutcome.Completed).ToString());
        Value("Opportunities missed during queue or PvP", config.Outcomes.Values.Count(item => item.Outcome == WindowOutcome.Missed).ToString());
        Value("Opportunities skipped", config.Outcomes.Values.Count(item => item.Outcome == WindowOutcome.Skipped).ToString());
        Value("Last supervised request", monitor.Receipt.Length > 0 ? monitor.Receipt : "None");
        Value("Target fish caught", config.CoralMantaCaught ? "Coral Manta marked manually" : "Provider catch totals unavailable");
    }

    private void DrawAppearance()
    {
        var theme = Appearance.Resolve(config.Theme);
        if (usingObsidian)
            ImGui.SetNextItemWidth(Math.Max(80, ImGui.GetContentRegionAvail().X - ImGui.CalcTextSize("Window theme").X - ImGui.GetStyle().ItemInnerSpacing.X));
        if (ObsidianStyle.SelectTheme(ref theme, classic: false))
        {
            config.Theme = theme;
            save();
        }
        if (!usingObsidian) return;
        config.Design.DrawTextSize(save);
        var icons = config.Design.IconRail;
        if (ObsidianStyle.Checkbox("Icons only in sidebar", ref icons))
        {
            config.Design.IconRail = icons;
            save();
        }
    }

    private void DrawSettings()
    {
        if (usingObsidian)
        {
            var unit = ObsidianWindow.Unit(ImGui.GetWindowWidth(), ImGuiHelpers.GlobalScale);
            var width = ImGui.GetContentRegionAvail().X;
            var height = 3 * ImGui.GetFrameHeightWithSpacing() + ImGui.GetTextLineHeightWithSpacing() + 28 * unit;
            var card = new ObsidianCanvas(ImGui.GetCursorScreenPos(), unit, width / unit, 61 + height / unit);
            card.Card("Appearance", ObsidianIcon.Palette);
            card.Cursor(16, 73);
            var visible = ImGui.BeginChild("##Appearance", new Vector2(Math.Max(1, width - 32 * unit), height - 12 * unit), false);
            try { if (visible) DrawAppearance(); }
            finally { ImGui.EndChild(); }
            ImGui.Spacing();
            SentinelModernUi.SectionHeader("Schedule and alerts");
        }
        else
        {
            DrawAppearance();
            ImGui.Separator();
        }
        Toggle("Show preparation and missed-window messages in local chat", config.Notifications, value => config.Notifications = value);
        Toggle("Display times in UTC", config.TimesInUtc, value => config.TimesInUtc = value);
        Toggle("Reduce motion", config.ReducedMotion, value => config.ReducedMotion = value);
        Toggle("Alert when fishing prep or Frontline is due", config.HandoffAlerts, value => config.HandoffAlerts = value);
        Value("Activity switching", "Sentinel queues are optional under Priorities. Pause and Stop prevent new requests and leave existing tasks alone.");
        Value("Configuration", "Saved locally in Dalamud. Monitoring starts stopped after a restart.");
    }

    private static void DrawAbout()
    {
        Value("Sentinel Scheduler", typeof(Plugin).Assembly.GetName().Version?.ToString() ?? "Development");
        Value("Command", "/sscheduler");
        Value("Repository", "github.com/MarshalTitan/Sentinel");
        Value("UI", $"MarshalTitan SentinelCore UI {typeof(ObsidianWindow).Assembly.GetName().Version}");
        Value("Fishing integration", "WahTools by wah");
        Value("PvP integration audit", "Auto PvP Series Grind by XeldarAlz");
        Value("Forecast references", "Carbuncle Plushy (icykoneko), game sheets, Lulu's Ocean Fishing tracker, FF14 Item Route and the Eorzean Fish Guide");
        ImGui.TextWrapped("The Dashboard offers supervised actions with Auto PvP Series Grind 2.18.1.0 and WahTools 20.0.0.92. Verify provider state before each request.");
    }

    private void DrawProvider(bool fishing)
    {
        var provider = fishing ? monitor.Fishing : monitor.Pvp;
        if (string.IsNullOrEmpty(provider.Name)) return;
        var settings = config.Planning;
        var voyage = config.TrackCoralManta && !(settings.StopTrackingCaughtOceanFish && config.CoralMantaCaught);
        var requirements = ProviderRequirements.For(monitor.Mode, settings, fishing && HasFishTarget(), voyage,
            monitor.Client == ClientActivity.Pvp && monitor.Plan.Selected is not null);
        var required = fishing ? requirements.WahTools : requirements.AutoPvp;
        var commandVersion = fishing ? "20.0.0.92" : "2.18.1.0";
        var compatible = provider.Version == commandVersion;
        var status = !provider.Installed ? "Not installed" : !provider.Enabled ? "Disabled / unloaded" :
            !compatible ? "Loaded · check version" : fishing
            ? provider.Operational ? "Loaded · responding" : "Loaded · IPC unavailable"
            : "Loaded · supervised";
        var use = required ? fishing ? "Required for supervised handoffs and idle checks" : "Required for supervised Frontline"
            : "Optional for this setup";
        var version = provider.Version is null ? "" : $" · Installed {provider.Version}";
        SentinelStatusCard.DrawPlugin(provider.Name, provider.Name, status, provider.Enabled, required, UiScale,
            $"{use} · Commands require {commandVersion}{version}\n{provider.Detail}",
            primary: provider.Enabled && compatible ? null : fishing ? fishingInstaller : pvpInstaller);
    }

    private bool HasFishTarget()
    {
        if (config.BigFishWindows.Count != 0) return true;
        for (int i = 0; i < FishForecast.Targets.Count; i++)
            if (!config.ExcludedFish.Contains(FishForecast.Targets[i].Id)) return true;
        return false;
    }

    private void Toggle(string label, bool value, Action<bool> change)
    {
        if (ObsidianStyle.Checkbox(label, ref value))
        {
            change(value);
            Changed();
        }
    }

    private void Priority(string label, int value, Action<int> change)
    {
        ImGui.SetNextItemWidth(120 * UiScale);
        if (ImGui.SliderInt(label, ref value, 1, 5))
        {
            change(value);
            Changed();
        }
    }

    private void Minutes(string label, int value, Action<int> change)
    {
        ImGui.PushID(label);
        ImGui.TextUnformatted($"{label} • {value} min");
        foreach (var preset in new[] { 15, 30, 45, 60 })
        {
            if (ImGui.SmallButton($"{preset} min"))
            {
                change(preset);
                Changed();
            }
            ImGui.SameLine();
        }
        ImGui.NewLine();
        ImGui.SetNextItemWidth(105 * UiScale);
        if (ImGui.InputInt("Custom minutes", ref value, 0, 0, "%d", ImGuiInputTextFlags.EnterReturnsTrue))
        {
            change(PlanningSettings.ClampMinutes(value));
            Changed();
        }
        ImGui.PopID();
    }

    private void Changed()
    {
        save();
        armed = null;
        monitor.Refresh();
    }

    private string Time(DateTimeOffset value) =>
        (config.TimesInUtc ? value.ToUniversalTime() : value.ToLocalTime()).ToString("MMM d, HH:mm:ss zzz");

    private string Countdown(DateTimeOffset value) => value <= monitor.Now ? "Now / elapsed"
        : "in " + Duration((value - monitor.Now).TotalSeconds);

    private static string Duration(double seconds)
    {
        var value = TimeSpan.FromSeconds(Math.Clamp(seconds, 0, 1e10));
        return value.TotalHours >= 1 ? $"{Math.Floor(value.TotalHours):0}h {value.Minutes}m"
            : $"{value.Minutes}m {value.Seconds:00}s";
    }

    private static string ActivityName(ActivityWindow window) =>
        window.Kind == ActivityKind.OceanFishing ? "Ocean Fishing" : "Big Fish";

    private static string Label<T>(T value) => value switch
    {
        ClientActivity.Clear => "Outside duty",
        ClientActivity.Pvp => "PvP duty",
        ClientActivity.OceanFishing => "Ocean Fishing duty",
        PlanState.PreparingForFishing => "Big Fish preparation",
        PlanState.FishingWindowOpen => "Big Fish window open",
        PlanState.PreparingForOceanFishing => "Ocean Fishing preparation",
        PlanState.OceanRegistrationOpen => "Ocean Fishing registration open",
        PlanState.WaitingForDuty => "Waiting for duty completion",
        PlanState.WaitingForQueue => "Waiting for Duty Finder",
        PlanState.WaitingForProvider => "Waiting for provider",
        PlanState.ProviderUnavailable => "Provider status unavailable",
        PlanState.AwaitingPvpConfirmation => "Frontline available",
        PlanState.PvpDowntime => "PvP downtime",
        PlanState.KeepingFishingReady => "Keeping fishing ready",
        _ => value?.ToString() ?? ""
    };

    private static void Value(string label, string text) => ImGui.TextWrapped($"{label}  •  {text}");

    private static void WrapButton(string label)
    {
        var style = ImGui.GetStyle();
        var width = ImGui.CalcTextSize(label).X + 2 * style.FramePadding.X;
        var right = ImGui.GetCursorScreenPos().X + ImGui.GetContentRegionAvail().X;
        if (ImGui.GetItemRectMax().X + style.ItemSpacing.X + width <= right)
            ImGui.SameLine();
    }

    private static void ButtonWithState(string label, bool enabled, Action action)
    {
        ImGui.BeginDisabled(!enabled);
        var pressed = ImGui.Button(label);
        ImGui.EndDisabled();
        if (pressed)
            action();
    }

    private static void Glyph(FontAwesomeIcon icon, ImDrawListPtr draw, Vector2 minimum, Vector2 maximum, Vector4 colour)
    {
        using var font = ImRaii.PushFont(UiBuilder.IconFont);
        var text = icon.ToIconString();
        var textSize = ImGui.CalcTextSize(text);
        draw.AddText((minimum + maximum - textSize) / 2f, ImGui.GetColorU32(colour), text);
    }
}
