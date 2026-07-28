using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Bouncy Platform Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns bouncy platforms.", false, 7, ModType.Toggle, false)]
internal class BouncyPlatformGunModule : GadgetGunModuleBase
{
	protected override string ModId => "BouncyPlatformGun";

	protected override string GadgetName => "PlatformDeployerGadget_Bouncy";
}
