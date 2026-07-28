using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Charge Blaster Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns charge blasters.", false, 17, ModType.Toggle, false)]
internal class ChargeBlasterGunModule : GadgetGunModuleBase
{
	protected override string ModId => "ChargeBlasterGun";

	protected override string GadgetName => "ChargeBlasterGadget";
}
