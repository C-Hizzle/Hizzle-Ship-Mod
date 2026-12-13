using DemoMod.Actions;
using DemoMod.Cards;
using Nanoray.PluginManager;
using Nickel;
using System.Collections.Generic;
using System.Reflection;

namespace DemoMod.Artifacts;

public class BlusteringManeuverModule : Artifact, IRegisterable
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
            Name = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "BlusteringManeuverModule", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "BlusteringManeuverModule", "desc"]).Localize,
            Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Artifact/BlusteringManeuverModule.png")).Sprite
        });
    }

    public override void OnReceiveArtifact(State state)
    {
        base.OnReceiveArtifact(state);
        state.GetCurrentQueue().QueueImmediate(new ALoseArtifact { artifactType = new PredictiveAutopilot().Key() });
        state.ship.chassisUnder = "Aeolus::Aeolus.UpgradedChassis";
    }

    public override void OnCombatStart(State state, Combat combat)
    {
        combat.Queue(new AAddCard
        {
            card = new EvasionProtocol
            {
                upgrade = Upgrade.A
            },
            destination = CardDestination.Deck
        });
    }
    public override List<Tooltip>? GetExtraTooltips()
    {
        return new List<Tooltip>
        {
            new TTCard
            {
                card = new EvasionProtocol
                {
                    upgrade = Upgrade.A
                }
            }
        };
    }
}