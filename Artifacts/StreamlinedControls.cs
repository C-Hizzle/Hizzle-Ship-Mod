using HizzleShipMod.Cards;
using Nanoray.PluginManager;
using Nickel;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace HizzleShipMod.Artifacts;

public class StreamlinedControls : Artifact, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Artifacts.RegisterArtifact(new ArtifactConfiguration
        {
            ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new ArtifactMeta
            {
                pools = [ArtifactPool.Common],
                owner = Deck.colorless,
                unremovable = true
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "StreamlinedControls", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "StreamlinedControls", "desc"]).Localize,
            Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Artifact/StreamlinedControls.png")).Sprite
        });
    }

    public override void OnPlayerPlayCard(int energyCost, Deck deck, Card card, State state, Combat combat, int handPosition, int handCount)
    {
        if (card is VersatileSystems)
        {
            combat.Queue(new AStatus { targetPlayer = true, mode = AStatusMode.Add, status = Status.drawNextTurn, statusAmount = 1 });
        }
    }
}