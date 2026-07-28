using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Platform Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns platforms.", false, 6, ModType.Toggle, false)]
internal class PlatformGunModule : GadgetGunModuleBase
{
	protected override string ModId => "PlatformGun";

	protected override string GadgetName => "PlatformDeployerGadget";
}
