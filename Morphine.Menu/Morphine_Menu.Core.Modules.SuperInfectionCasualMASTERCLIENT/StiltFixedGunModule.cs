using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Stilt Fixed Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns fixed stilts.", false, 2, ModType.Toggle, false)]
internal class StiltFixedGunModule : GadgetGunModuleBase
{
	protected override string ModId => "StiltFixedGun";

	protected override string GadgetName => "StiltGadget Fixed";
}
