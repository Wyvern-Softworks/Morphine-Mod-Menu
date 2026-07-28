using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Weird Gear Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns weird gears.", false, 8, ModType.Toggle, false)]
internal class WeirdGearGunModule : GadgetGunModuleBase
{
	protected override string ModId => "WeirdGearGun";

	protected override string GadgetName => "SI_Resource_WeirdGear";
}
