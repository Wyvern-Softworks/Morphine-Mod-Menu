using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Floppy Metal Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns floppy metal.", false, 11, ModType.Toggle, false)]
internal class FloppyMetalGunModule : GadgetGunModuleBase
{
	protected override string ModId => "FloppyMetalGun";

	protected override string GadgetName => "SI_Resource_FloppyMetal";
}
