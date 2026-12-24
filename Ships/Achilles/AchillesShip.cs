using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Nanoray.PluginManager;
using Nickel;
using HizzleShipMod.Cards;
using HizzleShipMod.Artifacts;

namespace HizzleShipMod;

internal sealed class AchillesShip : IRegisterable
{
    private static readonly List<Type> ArtifactTypes = [
        typeof(AchillesFlightComputer),
        typeof(StreamlinedControls),
        typeof(OptimizedPowerDistributor),
    ];

    private static readonly List<Type> CardTypes = [
        typeof(VersatileSystems),
    ];

    private static readonly List<Type> RegisterableTypes = [
        .. ArtifactTypes,
        .. CardTypes,
    ];

    internal static IShipEntry ShipEntry { get; private set; } = null!;
    internal static IDeckEntry ShipDeck { get; private set; } = null!;

    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        ShipDeck = helper.Content.Decks.RegisterDeck("Achilles", new()
        {
            Definition = new() { color = new("e2c53e"), titleColor = Colors.black },
            DefaultCardArt = StableSpr.cards_colorless,
            BorderSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Frame/Achilles_Frame.png")).Sprite,
            Name = ModEntry.Instance.AnyLocalizations.Bind(["Ship", "Achilles", "Name"]).Localize,
        });

        ShipEntry = helper.Content.Ships.RegisterShip("Achilles", new()
        {
            Name = ModEntry.Instance.AnyLocalizations.Bind(["Ship", "Achilles", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["Ship", "Achilles", "desc"]).Localize,
            Ship = new()
            {
                ship = new()
                {
                    hull = 12,
                    hullMax = 12,
                    shieldMaxBase = 4,
                    parts = [
                        new()
                        {
                            type = PType.wing,
                            skin = helper.Content.Ships.RegisterPart("Achilles_WingLeft", new()
                            {
                                Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Achilles/Achilles_WingLeft.png")).Sprite
                            }).UniqueName,
                            damageModifier = PDamMod.weak,
                        },
                        new()
                        {
                            type = PType.missiles,
                            skin = helper.Content.Ships.RegisterPart("Achilles_Bay", new()
                            {
                                Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Achilles/Achilles_Bay.png")).Sprite
                            }).UniqueName,
                        },
                        new()
                        {
                            type = PType.cannon,
                            skin = helper.Content.Ships.RegisterPart("Achilles_Cannon", new()
                            {
                                Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Achilles/Achilles_Cannon.png")).Sprite
                            }).UniqueName,
                        },
                        new()
                        {
                            type = PType.cockpit,
                            skin = helper.Content.Ships.RegisterPart("Achilles_Cockpit", new()
                            {
                                Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Achilles/Achilles_Cockpit.png")).Sprite
                            }).UniqueName,
                        },
                        new()
                        {
                            type = PType.wing,
                            skin = helper.Content.Ships.RegisterPart("Achilles_WingRight", new()
                            {
                                Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Achilles/Achilles_WingRight.png")).Sprite
                            }).UniqueName,
                        },
                     ],
                },
                artifacts = [
                    new ShieldPrep(),
                    new AchillesFlightComputer(),
                ],
                cards = [
                    new DodgeColorless(),
                    new VersatileSystems(),
                    new VersatileSystems(),
                    new VersatileSystems(),
                ],
            },
            UnderChassisSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Achilles/Achilles_Chassis.png")).Sprite,
            ExclusiveArtifactTypes = ArtifactTypes.ToHashSet(),
        });

        foreach (var type in RegisterableTypes)
            AccessTools.DeclaredMethod(type, nameof(IRegisterable.Register))?.Invoke(null, [package, helper]);
    }
}
