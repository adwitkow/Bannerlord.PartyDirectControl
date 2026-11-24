using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.InputSystem;

namespace Bannerlord.PartyDirectControl.Domain;

public static class DirectControl
{
    public static bool HandleInteractionWithoutTarget()
    {
        if (!ShouldControlDirectly())
        {
            return false;
        }

        FollowMainParty();

        return true;
    }

    public static bool HandleInteractionWithParty(MobileParty target)
    {
        if (!ShouldControlDirectly())
        {
            return false;
        }

        TargetParty(target);

        return true;
    }

    public static bool HandleInteractionWithSettlement(Settlement target)
    {
        if (!ShouldControlDirectly())
        {
            return false;
        }

        if (!target.IsHideout)
        {
            TargetSettlement(target);
        }
        else
        {
            FollowMainParty();
        }

        return true;
    }

    public static void FollowMainParty()
    {
        SubModule.DirectControlBehavior.SetTarget(null);
        SubModule.DirectControlBehavior.ApplyToPartiesUnderControl(
            party => PartyActions.EscortParty(party, MobileParty.MainParty));
    }

    public static void TargetParty(MobileParty target)
    {
        var faction = Hero.MainHero.MapFaction;

        Action<MobileParty> action;
        if (FactionManager.IsAtWarAgainstFaction(faction, target.MapFaction))
        {
            action = party => PartyActions.AttackParty(party, target);
        }
        else
        {
            action = party => PartyActions.EscortParty(party, target);
        }

        SubModule.DirectControlBehavior.SetTarget(target);
        SubModule.DirectControlBehavior.ApplyToPartiesUnderControl(action);
    }

    public static void TargetSettlement(Settlement target)
    {
        var faction = Hero.MainHero.MapFaction;
        var targetFaction = target.MapFaction;

        Action<MobileParty> action;
        if (FactionManager.IsAtWarAgainstFaction(faction, targetFaction))
        {
            if (target.IsVillage)
            {
                action = party => PartyActions.RaidVillage(party, target);
            }
            else
            {
                action = party => PartyActions.BesiegeSettlement(party, target);
            }
        }
        else if (FactionManager.IsNeutralWithFaction(faction, targetFaction))
        {
            action = party => PartyActions.VisitSettlement(party, target);
        }
        else
        {
            // allied settlement
            if (target.IsUnderSiege)
            {
                action = party => PartyActions.DefendSettlement(party, target);
            }
            else
            {
                action = party => PartyActions.VisitSettlement(party, target);
            }
        }

        SubModule.DirectControlBehavior.SetTarget(target);
        SubModule.DirectControlBehavior.ApplyToPartiesUnderControl(action);
    }

    private static bool ShouldControlDirectly()
    {
        GameKey modifierKey = Hotkeys.ModifierKey;
        
        InputKey inputKey;
        if (modifierKey.KeyboardKey is not null)
        {
            inputKey = modifierKey.KeyboardKey.InputKey;
        }
        else if (modifierKey.ControllerKey is not null)
        {
            inputKey = modifierKey.ControllerKey.InputKey;
        }
        else
        {
            inputKey = InputKey.Invalid;
        }

        return Input.IsDown(inputKey);
    }
}
