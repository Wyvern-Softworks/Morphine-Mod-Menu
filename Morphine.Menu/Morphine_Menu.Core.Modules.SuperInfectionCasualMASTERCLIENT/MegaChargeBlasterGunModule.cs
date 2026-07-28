using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Mega Charge Blaster Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns mega charge blasters.", false, 18, ModType.Toggle, false)]
internal class MegaChargeBlasterGunModule : GadgetGunModuleBase
{
	protected override string ModId => "MegaChargeBlasterGun";

	protected override string GadgetName => "MegaChargeBlasterGadget";
}
