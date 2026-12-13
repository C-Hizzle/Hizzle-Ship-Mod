using System.Collections.Generic;
using System.Reflection;
using Nanoray.PluginManager;
using Nickel;

namespace HizzleShipMod.Cards;

internal sealed class EvasionProtocol : Card, IRegisterable
{
    private static Spr DodgeSpriteA, DodgeSpriteB;

    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard(new CardConfiguration
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = AeolusShip.ShipDeck.Deck,
                rarity = Rarity.common,
                dontOffer = true,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "EvasionProtocol", "name"]).Localize,
        });
        DodgeSpriteA = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cards/Dodge.png")).Sprite;
        DodgeSpriteB = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cards/DodgeFlipped.png")).Sprite;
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
               Upgrade.A => new() { cost = 2, temporary = true, retain = true, art = DodgeSpriteB },
               Upgrade.B => new() { cost = 1, temporary = true, art = DodgeSpriteB },
               _ => new() { cost = 2, temporary = true, art = DodgeSpriteA },
           };
}