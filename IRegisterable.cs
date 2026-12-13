using Nanoray.PluginManager;
using Nickel;

namespace HizzleShipMod;

internal interface IRegisterable
{
    static abstract void Register(IPluginPackage<IModManifest> package, IModHelper helper);
}