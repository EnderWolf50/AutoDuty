using AutoDuty.Helpers;
using Dalamud.Bindings.ImGui;
using ECommons.ImGuiMethods;
using System.Diagnostics;

namespace AutoDuty.Windows
{
    using global::AutoDuty.IPC;

    internal static class InfoTab
    {
        static string infoUrl = "https://docs.google.com/spreadsheets/d/151RlpqRcCpiD_VbQn6Duf-u-S71EP7d0mx3j1PDNoNA";
        static string gitIssueUrl = "https://github.com/erdelf/AutoDuty/issues";
        static string punishDiscordUrl = "https://discord.com/channels/1001823907193552978/1236757595738476725";
        
        private static Configuration Configuration = Plugin.Configuration;

        public static void Draw()
        {
            if (MainWindow.CurrentTabName != "Info")
                MainWindow.CurrentTabName = "Info";
            ImGui.NewLine();
            ImGuiEx.TextWrapped(Loc.T("For assistance with general setup for both AutoDuty and it's dependencies, be sure to check out the setup guide below for more information:"));
            ImGui.NewLine();
            ImGui.SetCursorPosX((ImGui.GetContentRegionAvail().X - ImGui.CalcTextSize(Loc.T("Information and Setup")).X) / 2);
            if (ImGui.Button(Loc.T("Information and Setup")))
                Process.Start("explorer.exe", infoUrl);
            ImGui.NewLine();
            ImGuiEx.TextWrapped(Loc.T("The above guide also has information on the status of each path, such as Path maturity, module maturity, and general consistency of each path. You can also review additional notes or considerations, that may need to be made on your part for successful looping. For requests, issues, or contributions to AD, please use the AutoDuty Github to open an issue:"));
            ImGui.NewLine();
            ImGui.SetCursorPosX((ImGui.GetContentRegionAvail().X - ImGui.CalcTextSize(Loc.T("GitHub Issues")).X) / 2);
            if (ImGui.Button(Loc.T("GitHub Issues")))
                Process.Start("explorer.exe", gitIssueUrl);
            ImGui.NewLine();
            ImGuiEx.TextCentered(Loc.T("For everything else, join the discord!"));
            ImGui.NewLine();
            ImGui.SetCursorPosX((ImGui.GetContentRegionAvail().X - ImGui.CalcTextSize(Loc.T("Punish Discord")).X) / 2);
            if (ImGui.Button(Loc.T("Punish Discord")))
                Process.Start("explorer.exe", punishDiscordUrl);

            ImGui.NewLine();

            int id = 0;

            void PluginInstallLine(ExternalPlugin plugin, string message)
            {
                bool isReady = plugin == ExternalPlugin.BossMod ? 
                                   BossMod_IPCSubscriber.IsEnabled : 
                                   IPCSubscriber_Common.IsReady(plugin.GetExternalPluginData().name);
                
                if(!isReady)
                    if (ImGui.Button(Loc.F("Install##InstallExternalPlugin_{0}_{1}", plugin, id++)))
                        PluginInstaller.InstallPlugin(plugin);

                ImGui.NextColumn();
                ImGui.AlignTextToFramePadding();
                ImGui.TextColored(isReady ? EzColor.Green : EzColor.Red, plugin.GetExternalPluginName());

                ImGui.NextColumn();
                ImGui.AlignTextToFramePadding();
                ImGui.Text(message);
                ImGui.NextColumn();
            }

            ImGui.SetCursorPosX((ImGui.GetContentRegionAvail().X - ImGui.CalcTextSize(Loc.T("Required Plugins")).X) / 2);
            ImGui.Text(Loc.T("Required Plugins"));

            ImGui.Columns(3, "PluginInstallerRequired", false);
            ImGui.SetColumnWidth(0, 60);
            ImGui.SetColumnWidth(1, 100);

            PluginInstallLine(ExternalPlugin.BossMod, Loc.T("handles boss fights for you"));
            PluginInstallLine(ExternalPlugin.vnav, Loc.T("can move you around"));

            ImGui.Columns(1);
            ImGui.NewLine();
            ImGui.SetCursorPosX((ImGui.GetContentRegionAvail().X - ImGui.CalcTextSize(Loc.T("Combat Plugins")).X) / 2);
            ImGui.Text(Loc.T("Combat Plugins"));

            ImGui.Indent(65f);
            ImGui.TextColored(EzColor.Cyan, Loc.T("Hotly debated, pick your favorite. You can configure it in the config"));
            ImGui.Unindent(65f);

            ImGui.Columns(3, "PluginInstallerCombat", false);
            ImGui.SetColumnWidth(0, 60);
            ImGui.SetColumnWidth(1, 100);

            PluginInstallLine(ExternalPlugin.BossMod,              Loc.T("has integrated rotations"));
            PluginInstallLine(ExternalPlugin.WrathCombo,           Loc.T("Puni.sh's dedicated rotation plugin"));
            PluginInstallLine(ExternalPlugin.RotationSolverReborn, Loc.T("Reborn's rotation plugin"));

            ImGui.Columns(1);
            ImGui.NewLine();
            ImGui.SetCursorPosX((ImGui.GetContentRegionAvail().X - ImGui.CalcTextSize(Loc.T("Recommended Plugins")).X) / 2);
            ImGui.Text(Loc.T("Recommended Plugins"));
            ImGui.NewLine();
            ImGui.Columns(3, "PluginInstallerRecommended", false);
            ImGui.SetColumnWidth(0, 60);
            ImGui.SetColumnWidth(1, 100);

            PluginInstallLine(ExternalPlugin.AntiAFK,      Loc.T("keeps you from being marked as afk"));
            PluginInstallLine(ExternalPlugin.AutoRetainer, Loc.T("can be triggered, does GC delivery and discarding"));
            PluginInstallLine(ExternalPlugin.Avarice,      Loc.T("is read for positionals"));
            PluginInstallLine(ExternalPlugin.Lifestream,   Loc.T("incredibly extensive teleporting"));
            PluginInstallLine(ExternalPlugin.Pandora,      Loc.T("chest looting + tankstance"));
            PluginInstallLine(ExternalPlugin.Gearsetter,   Loc.T("recommend items to equip"));
            PluginInstallLine(ExternalPlugin.Stylist,      Loc.T("recommend items to equip"));


            ImGui.Columns(1);
        }
    }
}
