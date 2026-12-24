using System.Collections.Generic;
using System.Reflection;
using HizzleShipMod.Cards;
using Nanoray.PluginManager;
using Nickel;

namespace HizzleShipMod.Artifacts;

public class AchillesFlightComputer : Artifact, IRegisterable
{
    public static Spr FlightcompOn, FlightcompOff;
    public bool activated = false;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        FlightcompOn = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Artifact/AchillesFlightComputer.png")).Sprite;
        FlightcompOff = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Artifact/AchillesFlightComputer_off.png")).Sprite;
        helper.Content.Artifacts.RegisterArtifact(new ArtifactConfiguration
        {
            ArtifactType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new ArtifactMeta
            {
                pools = [ArtifactPool.EventOnly],
                owner = Deck.colorless,
                unremovable = true
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "AchillesFlightComputer", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["artifact", "AchillesFlightComputer", "desc"]).Localize,
            Sprite = FlightcompOn,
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
            return FlightcompOff;
        }
        else
        {
            return FlightcompOn;
        }
    }
}