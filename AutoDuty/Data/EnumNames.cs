using System;
using System.Linq;
using AutoDuty.IPC;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;

namespace AutoDuty.Data;

// Display text for enum values drawn in the interface. Outside tw it returns exactly ToCustomString(),
// so the English interface is unchanged; the value itself (saved, compared or sent) stays English.
internal static class EnumNames
{
    public static string Of(Enum value)
    {
        string english = value.ToCustomString();
        if (!Loc.IsTraditionalChinese)
            return english;

        return Translate(value) ?? english;
    }

    // For a selectable, combo item or button whose text is also its ImGui ID: English stays as it was,
    // the translation keeps the English as its ID.
    public static string Label(Enum value)
    {
        string english = value.ToCustomString();
        string text = Of(value);
        return text == english ? english : text + "###" + english;
    }

    private static string? Translate(Enum value) =>
        value switch
        {
            RotationPlugin v => v switch
            {
                RotationPlugin.All => Loc.T("All"),
                _ => null
            },
            Wrath_IPCSubscriber.DPSRotationMode v => v switch
            {
                Wrath_IPCSubscriber.DPSRotationMode.Manual => Loc.T("Manual"),
                Wrath_IPCSubscriber.DPSRotationMode.Highest_Max => Loc.T("Highest Max"),
                Wrath_IPCSubscriber.DPSRotationMode.Lowest_Max => Loc.T("Lowest Max"),
                Wrath_IPCSubscriber.DPSRotationMode.Highest_Current => Loc.T("Highest Current"),
                Wrath_IPCSubscriber.DPSRotationMode.Lowest_Current => Loc.T("Lowest Current"),
                Wrath_IPCSubscriber.DPSRotationMode.Tank_Target => Loc.T("Tank Target"),
                Wrath_IPCSubscriber.DPSRotationMode.Nearest => Loc.T("Nearest"),
                Wrath_IPCSubscriber.DPSRotationMode.Furthest => Loc.T("Furthest"),
                _ => null
            },
            RSR_IPCSubscriber.TargetingType v => v switch
            {
                RSR_IPCSubscriber.TargetingType.Big => Loc.T("Big"),
                RSR_IPCSubscriber.TargetingType.Small => Loc.T("Small"),
                RSR_IPCSubscriber.TargetingType.HighHP => Loc.T("High HP"),
                RSR_IPCSubscriber.TargetingType.LowHP => Loc.T("Low HP"),
                RSR_IPCSubscriber.TargetingType.HighHPPercent => Loc.T("High HP%"),
                RSR_IPCSubscriber.TargetingType.LowHPPercent => Loc.T("Low HP%"),
                RSR_IPCSubscriber.TargetingType.HighMaxHP => Loc.T("High Max HP"),
                RSR_IPCSubscriber.TargetingType.LowMaxHP => Loc.T("Low Max HP"),
                RSR_IPCSubscriber.TargetingType.Nearest => Loc.T("Nearest"),
                RSR_IPCSubscriber.TargetingType.Farthest => Loc.T("Farthest"),
                _ => null
            },
            Positional v => v switch
            {
                Positional.Any => Loc.T("Any"),
                Positional.Flank => Loc.T("Flank"),
                Positional.Rear => Loc.T("Rear"),
                Positional.Front => Loc.T("Front"),
                _ => null
            },
            LootMethod v => v switch
            {
                LootMethod.All => Loc.T("All"),
                _ => null
            },
            RetireLocation v => v switch
            {
                RetireLocation.Inn => Loc.T("Inn"),
                RetireLocation.Apartment => Loc.T("Apartment"),
                RetireLocation.Personal_Home => Loc.T("Personal Home"),
                RetireLocation.FC_Estate => Loc.T("FC Estate"),
                RetireLocation.GC_Barracks => Loc.T("GC Barracks"),
                _ => null
            },
            GearsetUpdateSource v => v switch
            {
                GearsetUpdateSource.Vanilla => Loc.T("Vanilla"),
                _ => null
            },
            AgentSalvage.SalvageItemCategory v => v switch
            {
                AgentSalvage.SalvageItemCategory.InventoryEquipment => Loc.T("Inventory (Equipment)"),
                AgentSalvage.SalvageItemCategory.InventoryHousing => Loc.T("Inventory (Housing)"),
                AgentSalvage.SalvageItemCategory.ArmouryMainOff => Loc.T("Armoury Chest (Main Hand/Off Hand)"),
                AgentSalvage.SalvageItemCategory.ArmouryHeadBodyHands => Loc.T("Armoury Chest (Head/Body/Hands)"),
                AgentSalvage.SalvageItemCategory.ArmouryLegsFeet => Loc.T("Armoury Chest (Legs/Feet)"),
                AgentSalvage.SalvageItemCategory.ArmouryNeckEars => Loc.T("Armoury Chest (Neck/Ears)"),
                AgentSalvage.SalvageItemCategory.ArmouryWristsRings => Loc.T("Armoury Chest (Wrists/Ring)"),
                AgentSalvage.SalvageItemCategory.Equipped => Loc.T("Equipped"),
                _ => null
            },
            SummoningBellLocations v => v switch
            {
                SummoningBellLocations.Inn => Loc.T("Inn"),
                SummoningBellLocations.Apartment => Loc.T("Apartment"),
                SummoningBellLocations.Personal_Home => Loc.T("Personal Home"),
                SummoningBellLocations.FC_Estate => Loc.T("FC Estate"),
                SummoningBellLocations.Limsa_Lominsa_Lower_Decks => Loc.T("Limsa Lominsa Lower Decks"),
                SummoningBellLocations.Old_Gridania => Loc.T("Old Gridania"),
                SummoningBellLocations.Uldah_Steps_of_Thal => Loc.T("Ul'dah - Steps of Thal"),
                SummoningBellLocations.The_Pillars => Loc.T("The Pillars"),
                SummoningBellLocations.Rhalgrs_Reach => Loc.T("Rhalgr's Reach"),
                SummoningBellLocations.Kugane => Loc.T("Kugane"),
                SummoningBellLocations.The_Doman_Enclave => Loc.T("The Doman Enclave"),
                SummoningBellLocations.The_Crystarium => Loc.T("The Crystarium"),
                SummoningBellLocations.Eulmore => Loc.T("Eulmore"),
                SummoningBellLocations.Old_Sharlayan => Loc.T("Old Sharlayan"),
                SummoningBellLocations.Radz_at_Han => Loc.T("Radz-at-Han"),
                SummoningBellLocations.Tuliyollal => Loc.T("Tuliyollal"),
                SummoningBellLocations.Nexus_Arcade => Loc.T("Nexus Arcade"),
                _ => null
            },
            TerminationMode v => v switch
            {
                TerminationMode.Do_Nothing => Loc.T("Do Nothing"),
                TerminationMode.Logout => Loc.T("Logout"),
                TerminationMode.Start_AR_Multi_Mode => Loc.T("Start AR Multi Mode"),
                TerminationMode.Kill_Client => Loc.T("Kill Client"),
                TerminationMode.Kill_PC => Loc.T("Kill PC"),
                TerminationMode.Start_AR_Night_Mode => Loc.T("Start AR Night Mode"),
                _ => null
            },
            DutyMode v => v switch
            {
                DutyMode.None => Loc.T("None"),
                DutyMode.Support => Loc.T("Duty Support"),
                DutyMode.Trust => Loc.T("Trust"),
                DutyMode.Squadron => Loc.T("Squadron"),
                DutyMode.Regular => Loc.T("Regular"),
                DutyMode.Trial => Loc.T("Trial"),
                DutyMode.Raid => Loc.T("Raid"),
                DutyMode.Variant => Loc.T("Variant"),
                _ => null
            },
            ActionTag v when v != 0 && (v & (v - 1)) != 0 => string.Join(", ", v.ToString().Split(", ").Select(name => Of(Enum.Parse<ActionTag>(name)))),
            ActionTag v => v switch
            {
                ActionTag.None => Loc.T("None"),
                ActionTag.Synced => Loc.T("Synced"),
                ActionTag.Unsynced => Loc.T("Unsynced"),
                ActionTag.Treasure => Loc.T("Treasure"),
                _ => null
            },
            Stage v => v switch
            {
                Stage.Moving => Loc.T("Moving"),
                Stage.Waiting_For_Combat => Loc.T("Waiting For Combat"),
                Stage.Paused => Loc.T("Paused"),
                Stage.Dead => Loc.T("Dead"),
                Stage.Revived => Loc.T("Revived"),
                Stage.Interactable => Loc.T("Interactable"),
                Stage.Idle => Loc.T("Idle"),
                _ => null
            },
            JobWithRole v => string.Join("、", v.ToString().Split(", ").Select(name => JobWithRoleHelper.DisplayName(Enum.Parse<JobWithRole>(name)))),
            _ => null
        };
}
