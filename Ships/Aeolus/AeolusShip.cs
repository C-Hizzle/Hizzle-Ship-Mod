using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Nanoray.PluginManager
using Nickel;

namespace DemoMod

internal sealed class AeolusShip
{
	private static readonly List<Type> ArtifactTypes = [
		];

	private static readonly List<Type> CardTypes = [
		];

	private static readonly List<Type> RegisterableTypes = [
		.. ArtifactTypes,
		.. CardTypes,
		];

	internal static IShipEntery ShipEntry { get; private set; } = null!;

	public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
	{
		ShipEntry = helper.Content.Ships.RegisterShip("Aeolus", new()
		{
			Name = ModEntry.Instance.AnyLocalizations.Bind(["Ship", "Aeolus", "name"]).Localize,
			Description = ModEntry.Instance.AnyLocalizations.Bind(["Ship", "Aeolus", "Description"]).Localize,
            UnderChassisSprite = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/Ship/Aeolus/Aeolus_Chassis.png")).Sprite,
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
                            type = PType.missle,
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
                ],
                cards = [
                    new CannonColorless(),
                    new CannonColorless(),
                    new DodgeColorless(),
                    new BasicShieldColorless(),
                ],
			},
            ExclusiveArtifactTypes = ArtifactTypes.ToHashSet(),
        });

        foreach (var type in RegisterableTypes)
            AccessTools.DeclaredMethod(type, nameof(IRegisterable.Register))?.Invoke(null, [package, helper]);
	}
}
