using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Stilt Extendo Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns extendo stilts.", false, 5, ModType.Toggle, false)]
internal class StiltExtendoGunModule : GadgetGunModuleBase
{
	protected override string ModId => "StiltExtendoGun";

	protected override string GadgetName => "StiltGadget Extendo";
}
