using System.Collections.Generic;
using System.Reflection;
using HizzleShipMod.Cards;
using Nanoray.PluginManager;
using Nickel;

namespace HizzleShipMod.Artifacts;

public class StreamlinedControls : Artifact, IRegisterable
{
    public static Spr StreamlineOn, StreamlineOff;
    public bool activated = false;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        StreamlineOn = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Artifact/StreamlinedControls.png")).Sprite;
        StreamlineOff = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Artifact/StreamlinedControls_off.png")).Sprite;
        helper.Content.Artifacts.RegisterArtifact(new ArtifactConfiguration
        {
            ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new ArtifactMeta
            {
                pools = [ArtifactPool.EventOnly],
                owner = Deck.colorless,
                unremovable = true
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "StreamlinedControls", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "StreamlinedControls", "desc"]).Localize,
            Sprite = StreamlineOn,
        });
    }

    public override void OnCombatStart(State state, Combat combat)
    {
        activated = false;
    }
    public override void OnPlayerPlayCard(int energyCost, Deck deck, Card card, State state, Combat combat, int handPosition, int handCount)
    {
        if (card is VersatileSystems && !activated)
        {
            combat.Queue(new AEnergy
            {
                changeAmount = 1
            });
            activated = true;
        }
    }

    public override Spr GetSprite()
    {
        if (activated)
        {
            return StreamlineOff;
        }
        else
        {
            return StreamlineOn;
        }
    }
}