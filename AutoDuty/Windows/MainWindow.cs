using System;
using System.Collections.Generic;
using System.Numerics;
using AutoDuty.Helpers;
using AutoDuty.IPC;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using ECommons;
using ECommons.EzSharedDataManager;
using ECommons.Funding;
using ECommons.ImGuiMethods;
using ECommons.Schedulers;
using ECommons.Throttlers;
using FFXIVClientStructs.FFXIV.Client.Game;
using Dalamud.Bindings.ImGui;

namespace AutoDuty.Windows;

public class MainWindow : Window, IDisposable
{
    internal static string CurrentTabName = "";

    private static bool _showPopup = false;
    private static bool _nestedPopup = false;
    private static string _popupText = "";
    private static string _popupTitle = "";
    private static string openTabName = "";

    public MainWindow() : base(
        $"AutoDuty v0.0.0.{Plugin.Version}###Autoduty")
    {
        this.SizeConstraints = new WindowSizeConstraints
                               {
                                   MinimumSize = new Vector2(10, 10),
                                   MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
                               };

        this.TitleBarButtons.Add(new TitleBarButton { Icon        = FontAwesomeIcon.Cog, IconOffset                         = new Vector2(1, 1), Click          = _ => OpenTab("Config") });
        this.TitleBarButtons.Add(new TitleBarButton { ShowTooltip = () => ImGui.SetTooltip(Loc.T("Support erdelf on Ko-fi")), Icon = FontAwesomeIcon.Heart, IconOffset = new Vector2(1, 1), Click = _ => GenericHelpers.ShellStart("https://ko-fi.com/erdelf") });
    }

    internal static void SetCurrentTabName(string tabName)
    {
        if (CurrentTabName != tabName)
            CurrentTabName = tabName;
    }

    internal static void OpenTab(string tabName)
    {
        openTabName = tabName;
        _ = new TickScheduler(delegate
        {
            openTabName = "";
        }, 25);
    }

    public void Dispose()
    {
    }

    internal static void Start()
    {
        ImGui.SameLine(0, 5);
    }

    internal static void LoopsConfig()
    {
        using ImRaii.IEndObject _ = ImRaii.Disabled(ConfigurationMain.Instance.MultiBox && !ConfigurationMain.Instance.host);

        if ((Plugin.Configuration.UseSliderInputs  && ImGui.SliderInt(Loc.T("Times"), ref Plugin.Configuration.LoopTimes, 0, 100)) || 
            (!Plugin.Configuration.UseSliderInputs && ImGui.InputInt(Loc.T("Times"), ref Plugin.Configuration.LoopTimes, 1)))
        {
            if (Plugin.Configuration.AutoDutyModeEnum == AutoDutyMode.Playlist)
                if (Plugin.PlaylistCurrentEntry != null)
                    Plugin.PlaylistCurrentEntry.count = Plugin.Configuration.LoopTimes;

            Plugin.Configuration.Save();
        }
    }

    internal static void StopResumePause()
    {
        using (ImRaii.Disabled(!Plugin.States.HasFlag(PluginState.Looping) && !Plugin.States.HasFlag(PluginState.Navigating) && RepairHelper.State != ActionState.Running && GotoHelper.State != ActionState.Running && GotoInnHelper.State != ActionState.Running && GotoBarracksHelper.State != ActionState.Running && GCTurninHelper.State != ActionState.Running && ExtractHelper.State != ActionState.Running && DesynthHelper.State != ActionState.Running))
        {
            if (ImGui.Button(Loc.T("Stop###Stop2")))
            {
                StopAndReset();
                return;
            }
            ImGui.SameLine(0, 5);
        }

        using (ImRaii.Disabled((!Plugin.States.HasFlag(PluginState.Looping) && !Plugin.States.HasFlag(PluginState.Navigating) && RepairHelper.State != ActionState.Running && GotoHelper.State != ActionState.Running && GotoInnHelper.State != ActionState.Running && GotoBarracksHelper.State != ActionState.Running && GCTurninHelper.State != ActionState.Running && ExtractHelper.State != ActionState.Running && DesynthHelper.State != ActionState.Running) || Plugin.CurrentTerritoryContent == null))
        {
            if (Plugin.Stage == Stage.Paused)
            {
                if (ImGui.Button(Loc.T("Resume")))
                {
                    Plugin.taskManager.StepMode = false;
                    Plugin.Stage = Plugin.PreviousStage;
                    Plugin.States &= ~PluginState.Paused;
                }
            }
            else
            {
                if (ImGui.Button(Loc.T("Pause"))) Plugin.Stage = Stage.Paused;
            }
        }
    }

    private static void StopAndReset()
    {
        Plugin.PlaylistIndex = 0;
        Plugin.Stage = Stage.Stopped;
    }

    internal static void GotoAndActions()
    {
        if(Plugin.States.HasFlag(PluginState.Other))
        {
            if(ImGui.Button(Loc.T("Stop###Stop1")))
                StopAndReset();
            ImGui.SameLine(0,5);
        }

        using (ImRaii.Disabled(Plugin.States.HasFlag(PluginState.Looping) || Plugin.States.HasFlag(PluginState.Navigating)))
        {
            using (ImRaii.Disabled(Plugin.Configuration is { OverrideOverlayButtons: true, GotoButton: false }))
            {
                using (ImRaii.Disabled(Plugin.States.HasFlag(PluginState.Other)))
                {
                    if (ImGui.Button(Loc.T("Goto")))
                    {
                        ImGui.OpenPopup("GotoPopup");
                    }   
                }
            }

            if (ImGui.BeginPopup("GotoPopup"))
            {
                if (ImGui.Selectable(Loc.T("Barracks"))) GotoBarracksHelper.Invoke();
                if (ImGui.Selectable(Loc.T("Inn"))) GotoInnHelper.Invoke();
                if (ImGui.Selectable(Loc.T("GCSupply"))) GotoHelper.Invoke(PlayerHelper.GetGrandCompanyTerritoryType(PlayerHelper.GetGrandCompany()), [GCTurninHelper.GCSupplyLocation], 0.25f, 3f);
                if (ImGui.Selectable(Loc.T("Flag Marker"))) MapHelper.MoveToMapMarker();
                if (ImGui.Selectable(Loc.T("Summoning Bell"))) SummoningBellHelper.Invoke(Plugin.Configuration.PreferredSummoningBellEnum);
                if (ImGui.Selectable(Loc.T("Apartment"))) GotoHousingHelper.Invoke(Housing.Apartment);
                if (ImGui.Selectable(Loc.T("Personal Home"))) GotoHousingHelper.Invoke(Housing.Personal_Home);
                if (ImGui.Selectable(Loc.T("FC Estate"))) GotoHousingHelper.Invoke(Housing.FC_Estate);

                if (ImGui.Selectable(Loc.T("Triple Triad Trader"))) GotoHelper.Invoke(TripleTriadCardSellHelper.GoldSaucerTerritoryType, TripleTriadCardSellHelper.TripleTriadCardVendorLocation);
                ImGui.EndPopup();
            }



            ImGui.SameLine(0, 5);
            using (ImRaii.Disabled(Plugin.Configuration is { AutoGCTurnin: false, OverrideOverlayButtons: false } || !Plugin.Configuration.TurninButton))
            {
                using (ImRaii.Disabled(Plugin.States.HasFlag(PluginState.Other)))
                {
                    if (ImGui.Button(Loc.T("TurnIn")))
                    {
                        if (AutoRetainer_IPCSubscriber.IsEnabled)
                            GCTurninHelper.Invoke();
                        else
                            ShowPopup(Loc.T("Missing Plugin"), Loc.T("GC Turnin Requires AutoRetainer plugin. Get @ https://love.puni.sh/ment.json"));
                    }
                    if (AutoRetainer_IPCSubscriber.IsEnabled)
                        ToolTip(Loc.T("Click to Goto GC Turnin and Invoke AutoRetainer's GC Turnin"));
                    else
                        ToolTip(Loc.T("GC Turnin Requires AutoRetainer plugin. Get @ https://love.puni.sh/ment.json"));
                }
            }
            ImGui.SameLine(0, 5);
            using (ImRaii.Disabled(Plugin.Configuration is { AutoDesynth: false, OverrideOverlayButtons: false } || !Plugin.Configuration.DesynthButton))
            {
                using (ImRaii.Disabled(Plugin.States.HasFlag(PluginState.Other)))
                {
                    if (ImGui.Button(Loc.T("Desynth")))
                        DesynthHelper.Invoke();
                    ToolTip(Loc.T("Click to Desynth all Items in Inventory"));
                    
                }
            }
            ImGui.SameLine(0, 5);
            using (ImRaii.Disabled(Plugin.Configuration is { AutoExtract: false, OverrideOverlayButtons: false } || !Plugin.Configuration.ExtractButton))
            {
                using (ImRaii.Disabled(Plugin.States.HasFlag(PluginState.Other)))
                {
                    if (ImGui.Button(Loc.T("Extract")))
                    {
                        if (QuestManager.IsQuestComplete(66174))
                            ExtractHelper.Invoke();
                        else
                            ShowPopup(Loc.T("Missing Quest Completion"), Loc.T("Materia Extraction requires having completed quest: Forging the Spirit"));
                    }
                    if (QuestManager.IsQuestComplete(66174))
                        ToolTip(Loc.T("Click to Extract Materia"));
                    else
                        ToolTip(Loc.T("Materia Extraction requires having completed quest: Forging the Spirit"));
                }
            }
            
            ImGui.SameLine(0, 5);
            using (ImRaii.Disabled(Plugin.Configuration is { AutoRepair: false, OverrideOverlayButtons: false } || !Plugin.Configuration.RepairButton))
            {
                using (ImRaii.Disabled(Plugin.States.HasFlag(PluginState.Other)))
                {
                    if (ImGui.Button(Loc.T("Repair")))
                    {
                        if (InventoryHelper.CanRepair(100))
                            RepairHelper.Invoke();
                        //else
                            //ShowPopup("", "");
                    }
                    //if ()
                        ToolTip(Loc.T("Click to Repair"));
                    //else
                        //ToolTip("");
                    
                }
            }
            ImGui.SameLine(0, 5);
            using (ImRaii.Disabled(Plugin.Configuration is { AutoEquipRecommendedGear: false, OverrideOverlayButtons: false } || !Plugin.Configuration.EquipButton))
            {
                using (ImRaii.Disabled(Plugin.States.HasFlag(PluginState.Other)))
                {
                    if (ImGui.Button(Loc.T("Equip")))
                    {
                        AutoEquipHelper.Invoke();
                        //else
                        //ShowPopup("", "");
                    }

                    //if ()
                    ToolTip(Loc.T("Click to Equip Gear"));
                    //else
                    //ToolTip("");
                }
            }

            ImGui.SameLine(0, 5);
            using (ImRaii.Disabled(Plugin.Configuration is { AutoOpenCoffers: false, OverrideOverlayButtons: false } || !Plugin.Configuration.CofferButton))
            {
                using (ImRaii.Disabled(Plugin.States.HasFlag(PluginState.Other)))
                {
                    if (ImGui.Button(Loc.T("Coffers"))) 
                        CofferHelper.Invoke();
                    ToolTip(Loc.T("Click to open coffers"));
                }
            }
            ImGui.SameLine(0, 5);

            using (ImRaii.Disabled(!(Plugin.Configuration.TripleTriadRegister || Plugin.Configuration.TripleTriadSell) && (!Plugin.Configuration.OverrideOverlayButtons || !Plugin.Configuration.TTButton)))
            {
                using (ImRaii.Disabled(Plugin.States.HasFlag(PluginState.Other)))
                {
                    if (ImGui.Button(Loc.T("Triple Triad")))
                        ImGui.OpenPopup("TTPopup");
                    
                }
            }

            if (ImGui.BeginPopup("TTPopup"))
            {
                if (ImGui.Selectable(Loc.T("Register TT Cards")))
                    TripleTriadCardUseHelper.Invoke();
                if (ImGui.Selectable(Loc.T("Sell TT Cards"))) 
                    TripleTriadCardSellHelper.Invoke();
                ImGui.EndPopup();
            }
        }
    }

    internal static void ToolTip(string text)
    {
        if (ImGui.IsItemHovered())
        {
            ImGui.BeginTooltip();
            ImGui.PushTextWrapPos(ImGui.GetFontSize() * 35f);
            ImGuiEx.Text(text);
            ImGui.PopTextWrapPos();
            ImGui.EndTooltip();
            ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
        }
    }

    internal static void ShowPopup(string popupTitle, string popupText, bool nested = false)
    {
        _popupTitle = popupTitle;
        _popupText = popupText;
        _showPopup = true;
        _nestedPopup = nested;
    }

    internal static void DrawPopup(bool nested = false)
    {
        if (!_showPopup || (_nestedPopup && !nested) || (!_nestedPopup && nested)) return;

        if (!ImGui.IsPopupOpen($"{_popupTitle}###Popup"))
            ImGui.OpenPopup($"{_popupTitle}###Popup");

        Vector2 textSize = ImGui.CalcTextSize(_popupText);
        ImGui.SetNextWindowSize(new Vector2(textSize.X + 25, textSize.Y + 100));
        if (ImGui.BeginPopupModal($"{_popupTitle}###Popup", ref _showPopup, ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoMove))
        {
            ImGuiEx.TextCentered(_popupText);
            ImGui.Spacing();
            if (ImGuiHelper.CenteredButton(Loc.T("OK"), .5f, 15))
            {
                _showPopup = false;
                ImGui.CloseCurrentPopup();
            }

            ImGui.EndPopup();
        }
    }

    private static void KofiLink()
    {
        OpenTab(CurrentTabName);
        if (EzThrottler.Throttle("KofiLink", 15000))
            _ = new TickScheduler(delegate
                                  {
                                      GenericHelpers.ShellStart("https://ko-fi.com/erdelf");
                                  }, 500);
    }

    //ECommons
    static uint ColorNormal
    {
        get
        {
            Vector4 vector1 = ImGuiEx.Vector4FromRGB(0x022594);
            Vector4 vector2 = ImGuiEx.Vector4FromRGB(0x940238);

            uint    gen                                                                       = GradientColor.Get(vector1, vector2).ToUint();
            uint[]? data                                                                      = EzSharedData.GetOrCreate<uint[]>("ECommonsPatreonBannerRandomColor", [gen]);
            if (!GradientColor.IsColorInRange(data[0].ToVector4(), vector1, vector2)) data[0] = gen;
            return data[0];
        }
    }

    public static void EzTabBar(string id, string? KoFiTransparent, string openTabName, ImGuiTabBarFlags flags, params (string name, Action function, Vector4? color, bool child)[] tabs)
    {
        ImGui.BeginTabBar(id, flags);


        bool valid = (BossMod_IPCSubscriber.IsEnabled  || Plugin.Configuration.UsingAlternativeBossPlugin)     &&
                     (VNavmesh_IPCSubscriber.IsEnabled || Plugin.Configuration.UsingAlternativeMovementPlugin) &&
                     (BossMod_IPCSubscriber.IsEnabled  || Plugin.Configuration.UsingAlternativeRotationPlugin);

        if (!valid)
            openTabName = "Info";

        foreach ((string name, Action function, Vector4? color, bool child) x in tabs)
        {
            if (x.name.IsNullOrEmpty()) 
                continue;
            if (x.color != null) 
                ImGui.PushStyleColor(ImGuiCol.Tab, x.color.Value);
            
            if ((valid || x.name == "Info") && ImGui.BeginTabItem($"{Loc.T(x.name)}###{x.name}", openTabName == x.name ? ImGuiTabItemFlags.SetSelected : ImGuiTabItemFlags.None))
            {
                if (x.color != null) 
                    ImGui.PopStyleColor();
                if (x.child) 
                    ImGui.BeginChild(x.name + "child");

                if(!valid)
                {
                    ImGui.NewLine();
                    ImGui.TextColored(EzColor.Red, Loc.T("You need to do the basic setup below. Enjoy"));
                }

                x.function();

                if (x.child) 
                    ImGui.EndChild();
                ImGui.EndTabItem();
            }
            else
            {
                if (x.color != null) 
                    ImGui.PopStyleColor();
            }
        }
        if (KoFiTransparent != null) 
            PatreonBanner.RightTransparentTab();
        
        ImGui.EndTabBar();
    }

    private static readonly List<(string, Action, Vector4?, bool)> tabList =
    [
        ("Main", MainTab.Draw, null, false), 
        ("Build", BuildTab.Draw, null, false), 
        ("Paths", PathsTab.Draw, null, false), 
        ("Config", ConfigTab.Draw, null, false), 
        ("Info", InfoTab.Draw, null, false), 
        ("Logs", LogTab.Draw, null, false),
        ("Support AutoDuty", KofiLink, ImGui.ColorConvertU32ToFloat4(ColorNormal), false)
    ];

    public override void Draw()
    {
        DrawPopup();

        if(DalamudInfoHelper.IsOnStaging())
        {
            ImGui.TextColored(GradientColor.Get(ImGuiHelper.ExperimentalColor, ImGuiHelper.ExperimentalColor2, 500), Loc.T("NOT SUPPORTED ON STAGING."));
            ImGui.Text(Loc.T("Please type in \"/xlbranch\" and pick Release, then restart the game."));

            if (!ImGui.CollapsingHeader(Loc.T("Use despite staging. Support will not be given##stagingHeader")))
                return;
        }

        EzTabBar("MainTab", null, openTabName, ImGuiTabBarFlags.None, tabList.ToArray());
    }
}
