using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Nanoray.PluginManager;
using Nickel;

namespace HizzleShipMod.Cards;

internal sealed class VersatileSystems : Card, IRegisterable
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard(new CardConfiguration
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new()
            {
                deck = AchillesShip.ShipDeck.Deck,
                rarity = Rarity.common,
                dontOffer = true,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Art = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Cards/hacker.png")).Sprite,
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "VersatileSystems", "name"]).Localize,
        });
    }

    public override CardData GetData(State state)
    {
        var description = ModEntry.Instance.Localizations.Localize(["card", "VersatileSystems", "desc", upgrade.ToString()]);
        return new() { cost = 1, exhaust = true, description = description };
    }

    public override List<CardAction> GetActions(State s, Combat c)
    {
        var artifact = (s.EnumerateAllArtifacts().OfType<HARDMODE>().FirstOrDefault((HARDMODE?)null));
        var worsebasic = (s.EnumerateAllArtifacts().Any(a => a.Key() == "TheJazMaster.MoreDifficulties::WorseBasics"));
        var isfunky = (artifact?.difficulty == ModEntry.Instance.MoreDifficultiesCompat?.Difficulty1 || artifact?.difficulty == ModEntry.Instance.MoreDifficultiesCompat?.Difficulty2 || worsebasic) && ModEntry.Instance.MoreDifficultiesCompat != null;
        return [new Action { Upgrade = upgrade, isfunky = isfunky }]; 
    }

    private sealed class Action : CardAction
    {
        public bool isfunky;

        public Upgrade Upgrade = Upgrade.None;
        public override List<Tooltip> GetTooltips(State s)
        {
                return GetCards().Select(card =>
                {
                    card.flipAnim = 0;
                    return new TTCard()
                    {
                        card = card
                    };
                }).ToList<Tooltip>();
        }

        public override Route BeginWithRoute(G g, State s, Combat c)
        {
            timer = 0;
            return ModEntry.Instance.KokoroApi.CardDestination.ModifyCardReward(
                new CardReward
                {
                    cards = GetCards(),
                    canSkip = false,
                }
            ).SetDestination(CardDestination.Hand).AsRoute;
        }

        public List<Card> GetCards()
        {
            if (isfunky)
            {
                return new List<Card>
                {
                    (Card)Activator.CreateInstance(ModEntry.Instance.MoreDifficultiesCompat!.BasicOffencesCardType)!,
                    (Card)Activator.CreateInstance(ModEntry.Instance.MoreDifficultiesCompat!.BasicDefencesCardType)!,
                    //(Card)Activator.CreateInstance(ModEntry.Instance.MoreDifficultiesCompat!.BasicManeuversCardType)!,
                    (Card)Activator.CreateInstance(ModEntry.Instance.MoreDifficultiesCompat!.BasicBroadcastCardType)!
                }.Select(card =>
                {
                    card.drawAnim = 1;
                    card.flipAnim = 1;
                    card.upgrade = Upgrade;
                    card.temporaryOverride = true;
                    return card;
                }).ToList();
            }
            else
            {
                return [
                    new CannonColorless { drawAnim = 1, flipAnim = 1, upgrade = Upgrade, temporaryOverride = true },
                    new BasicShieldColorless { drawAnim = 1, flipAnim = 1, upgrade = Upgrade, temporaryOverride = true },
                    //new DodgeColorless { drawAnim = 1, flipAnim = 1, upgrade = Upgrade, temporaryOverride = true },
                    new DroneshiftColorless { drawAnim = 1, flipAnim = 1, upgrade = Upgrade, temporaryOverride = true },
                ];
            }
        }
    }
}
