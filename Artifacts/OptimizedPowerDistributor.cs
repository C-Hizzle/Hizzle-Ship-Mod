using HarmonyLib;
using HizzleShipMod.Cards;
using Nanoray.PluginManager;
using Nickel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TheJazMaster.MoreDifficulties;

namespace HizzleShipMod.Artifacts;

public class OptimizedPowerDistributor : Artifact, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Artifacts.RegisterArtifact(new ArtifactConfiguration
        {
            ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new ArtifactMeta
            {
                pools = [ArtifactPool.Boss],
                owner = Deck.colorless,
                unremovable = true
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "OptimizedPowerDistributor", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "OptimizedPowerDistributor", "desc"]).Localize,
            Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Artifact/OptimizedPowerDistributor.png")).Sprite,
        });

        var isSilly = ModEntry.Instance.MoreDifficultiesCompat != null;

        if (isSilly)
        {
            ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(BasicShieldColorless), nameof(Card.GetActions)),
            postfix: new HarmonyMethod(typeof(OptimizedPowerDistributor), nameof(BasicShieldColorless_GetActions_Postfix))
            );
            ModEntry.Instance.Harmony.Patch(
                original: AccessTools.DeclaredMethod(typeof(DodgeColorless), nameof(Card.GetActions)),
                postfix: new HarmonyMethod(typeof(OptimizedPowerDistributor), nameof(DodgeColorless_GetActions_Postfix))
            );
            ModEntry.Instance.Harmony.Patch(
                original: AccessTools.DeclaredMethod(typeof(DroneshiftColorless), nameof(Card.GetActions)),
                postfix: new HarmonyMethod(typeof(OptimizedPowerDistributor), nameof(DroneshiftColorless_GetActions_Postfix))
            );
            ModEntry.Instance.Harmony.Patch(
                original: AccessTools.DeclaredMethod(ModEntry.Instance.MoreDifficultiesCompat!.BasicDefencesCardType, nameof(Card.GetActions)),
                postfix: new HarmonyMethod(typeof(OptimizedPowerDistributor), nameof(BasicDefencesCardType_GetActions_Postfix))
            );
            ModEntry.Instance.Harmony.Patch(
                original: AccessTools.DeclaredMethod(ModEntry.Instance.MoreDifficultiesCompat!.BasicManeuversCardType, nameof(Card.GetActions)),
                postfix: new HarmonyMethod(typeof(OptimizedPowerDistributor), nameof(BasicManeuversCardType_GetActions_Postfix))
            );
            ModEntry.Instance.Harmony.Patch(
                original: AccessTools.DeclaredMethod(ModEntry.Instance.MoreDifficultiesCompat!.BasicBroadcastCardType, nameof(Card.GetActions)),
                postfix: new HarmonyMethod(typeof(OptimizedPowerDistributor), nameof(BasicBroadcastCardType_GetActions_Postfix))
            );
        }
        else
        {
            ModEntry.Instance.Harmony.Patch(
            original: AccessTools.DeclaredMethod(typeof(BasicShieldColorless), nameof(Card.GetActions)),
            postfix: new HarmonyMethod(typeof(OptimizedPowerDistributor), nameof(BasicShieldColorless_GetActions_Postfix))
            );
            ModEntry.Instance.Harmony.Patch(
                original: AccessTools.DeclaredMethod(typeof(DodgeColorless), nameof(Card.GetActions)),
                postfix: new HarmonyMethod(typeof(OptimizedPowerDistributor), nameof(DodgeColorless_GetActions_Postfix))
            );
            ModEntry.Instance.Harmony.Patch(
                original: AccessTools.DeclaredMethod(typeof(DroneshiftColorless), nameof(Card.GetActions)),
                postfix: new HarmonyMethod(typeof(OptimizedPowerDistributor), nameof(DroneshiftColorless_GetActions_Postfix))
            );
        } //I feel like this shouldn't have worked this easily. I feel like something broke somewhere but it doesn't seem like it.
    }
    public override int ModifyBaseDamage(int baseDamage, Card? card, State state, Combat? combat, bool fromPlayer)
    {
        if (!fromPlayer)
        {
            return 0;
        }

        if (card is CannonColorless)
        {
            return 1;
        }

        return 0;
    }
    //AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA
    public static void BasicShieldColorless_GetActions_Postfix(Card __instance, List<CardAction> __result, State s)
    {
        if (s.EnumerateAllArtifacts().OfType<OptimizedPowerDistributor>().FirstOrDefault((OptimizedPowerDistributor?)null) is not {} artifact) return;
        foreach (CardAction action in __result)
        {
            if (action is AStatus status && status.status == Status.shield)
            {
                status.statusAmount += 1;
            }
        }
    }
    public static void DodgeColorless_GetActions_Postfix(Card __instance, List<CardAction> __result, State s)
    {
        if (s.EnumerateAllArtifacts().OfType<OptimizedPowerDistributor>().FirstOrDefault((OptimizedPowerDistributor?)null) is not { } artifact) return;
        foreach (CardAction action in __result)
        {
            if (action is AStatus status)
            {
                status.statusAmount += 1;
            }
        }
    }
    public static void DroneshiftColorless_GetActions_Postfix(Card __instance, List<CardAction> __result, State s)
    {
        if (s.EnumerateAllArtifacts().OfType<OptimizedPowerDistributor>().FirstOrDefault((OptimizedPowerDistributor?)null) is not { } artifact) return;
        foreach (CardAction action in __result)
        {
            if (action is AStatus status)
            {
                status.statusAmount += 1;
            }
        }
    }
    public static void BasicDefencesCardType_GetActions_Postfix(Card __instance, List<CardAction> __result, State s)
    {
        if (s.EnumerateAllArtifacts().OfType<OptimizedPowerDistributor>().FirstOrDefault((OptimizedPowerDistributor?)null) is not { } artifact) return;
        foreach (CardAction action in __result)
        {
            if (action is AStatus status && status.status == Status.shield)
            {
                status.statusAmount += 1;
            }
        }
    }
    public static void BasicManeuversCardType_GetActions_Postfix(Card __instance, List<CardAction> __result, State s)
    {
        if (s.EnumerateAllArtifacts().OfType<OptimizedPowerDistributor>().FirstOrDefault((OptimizedPowerDistributor?)null) is not { } artifact) return;
        foreach (CardAction action in __result)
        {
            if (action is AStatus status && status.status == Status.evade)
            {
                status.statusAmount += 1;
            }
        }
    }
    public static void BasicBroadcastCardType_GetActions_Postfix(Card __instance, List<CardAction> __result, State s)
    {
        if (s.EnumerateAllArtifacts().OfType<OptimizedPowerDistributor>().FirstOrDefault((OptimizedPowerDistributor?)null) is not { } artifact) return;
        foreach (CardAction action in __result)
        {
            if (action is AStatus status && status.status == Status.droneShift)
            {
                status.statusAmount += 1;
            }
        }
    }
    public override List<Tooltip>? GetExtraTooltips()
    {
        List<Tooltip> list = new List<Tooltip>();
        list.Add(new TTGlossary("status.shield"));
        list.Add(new TTGlossary("status.evade"));
        list.Add(new TTGlossary("status.droneShift"));
        return list;
    }
}