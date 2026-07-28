using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Turkey Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns turkeys.", false, 14, ModType.Toggle, false)]
internal class TurkeyGunModule : GadgetGunModuleBase
{
	protected override string ModId => "TurkeyGun";

	protected override string GadgetName => "StiltGadget Turkey";
}
