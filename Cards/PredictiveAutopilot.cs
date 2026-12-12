using System.Collections.Generic;
using System.Reflection;
using Nanoray.PluginManager;
using Nickel;

namespace DemoMod.Cards;

internal sealed class PredictiveAutopilot : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard(new CardConfiguration
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new CardMeta
            {
                deck = AeolusShip.ShipDeck.Deck,
                rarity = Rarity.common,
                dontOffer = true,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Art = ModEntry.RegisterSprite(package, "assets/Card/Dodge.png").Sprite, //I think this is not working.
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "PredictiveAutopilot", "name"]).Localize,
        });
    }

    public override List<CardAction> GetActions(State s, Combat c)
        => upgrade switch
        {
            Upgrade.A => [
                new AStatus { targetPlayer = true, mode = AStatusMode.Add, status = Status.autododgeLeft, statusAmount = 1 },
            ],
            Upgrade.B => [
                new AStatus { targetPlayer = true, mode = AStatusMode.Add, status = Status.autododgeLeft, statusAmount = 1 },
            ],
            _ => [
                new AStatus { targetPlayer = true, mode = AStatusMode.Add, status = Status.autododgeRight, statusAmount = 1 },
            ],
        };


    public override CardData GetData(State state)
        => upgrade switch
           {
               Upgrade.A => new() { cost = 1, temporary = true, retain = true },
               Upgrade.B => new() { cost = 0, temporary = true },
               _ => new() { cost = 1, temporary = true }, //maybe raise the cost back up for them all if this is too overpowered?
           };
}