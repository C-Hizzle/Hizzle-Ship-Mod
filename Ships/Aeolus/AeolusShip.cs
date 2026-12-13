using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Nanoray.PluginManager;
using Nickel;
using HizzleShipMod.Cards;
using HizzleShipMod.Artifacts;

namespace HizzleShipMod;

internal sealed class AeolusShip : IRegisterable
{
	private static readonly List<Type> ArtifactTypes = [
        typeof(PredictiveAutopilot),
        typeof(BlusteringManeuverModule),
    ];

	private static readonly List<Type> CardTypes = [
        typeof(EvasionProtocol),
	];

	private static readonly List<Type> RegisterableTypes = [
		.. ArtifactTypes,
		.. CardTypes,
	];

	internal static IShipEntry ShipEntry { get; private set; } = null!;
    internal static IDeckEntry ShipDeck { get; private set; } = null!;

    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
        ShipDeck = helper.Content.Decks.RegisterDeck("Aeolus", new()
        {
            Definition = new() { color = new("d5d5d5"), titleColor = Colors.black },
            DefaultCardArt = StableSpr.cards_colorless,
            BorderSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Frame/Aeolus_Frame.png")).Sprite,
            Name = ModEntry.Instance.AnyLocalizations.Bind(["Ship", "Aeolus", "Name"]).Localize,
        });

        ShipEntry = helper.Content.Ships.RegisterShip("Aeolus", new()
        {
            Name = ModEntry.Instance.AnyLocalizations.Bind(["Ship", "Aeolus", "name"]).Localize,
            Description = ModEntry.Instance.AnyLocalizations.Bind(["Ship", "Aeolus", "desc"]).Localize,
            Ship = new()
            {
                ship = new()
                {
                    hull = 6,
                    hullMax = 6,
                    shieldMaxBase = 3,
                    parts = [
                        new()
                        {
                            type = PType.empty,
                            skin = helper.Content.Ships.RegisterPart("Aeolus_EmptyLeft", new()
                            {
                                Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Aeolus/Aeolus_EmptyLeft.png")).Sprite
                            }).UniqueName,
                        },
                        new()
                        {
                            type = PType.missiles,
                            skin = helper.Content.Ships.RegisterPart("Aeolus_Bay", new()
                            {
                                Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Aeolus/Aeolus_Bay.png")).Sprite
                            }).UniqueName,
                        },
                        new()
                        {
                            type = PType.cockpit,
                            skin = helper.Content.Ships.RegisterPart("Aeolus_Cockpit", new()
                            {
                                Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Aeolus/Aeolus_Cockpit.png")).Sprite
                            }).UniqueName,
                        },
                        new()
                        {
                            type = PType.cannon,
                            skin = helper.Content.Ships.RegisterPart("Aeolus_Cannon", new()
                            {
                                Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Aeolus/Aeolus_Cannon.png")).Sprite
                            }).UniqueName,
                        },
                        new()
                        {
                            type = PType.empty,
                            skin = helper.Content.Ships.RegisterPart("Aeolus_EmptyRight", new()
                            {
                                Sprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Aeolus/Aeolus_EmptyRight.png")).Sprite
                            }).UniqueName,
                        },
                     ],
                },
                artifacts = [
                    new ShieldPrep(),
                    new PredictiveAutopilot(),
                ],
                cards = [
                    new CannonColorless(),
                    new CannonColorless(),
                    new DodgeColorless(),
                    new BasicShieldColorless(),
                ],
            },
            UnderChassisSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Aeolus/Aeolus_Chassis.png")).Sprite,
            ExclusiveArtifactTypes = ArtifactTypes.ToHashSet(),
        });

        DB.parts.Add("Aeolus::Aeolus.UpgradedChassis", helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Aeolus/Aeolus_ChassisLit.png")).Sprite);
        foreach (var type in RegisterableTypes)
        AccessTools.DeclaredMethod(type, nameof(IRegisterable.Register))?.Invoke(null, [package, helper]);
	}
}
