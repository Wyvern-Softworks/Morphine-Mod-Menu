using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Stilt Short Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns short stilts.", false, 3, ModType.Toggle, false)]
internal class StiltShortGunModule : GadgetGunModuleBase
{
	protected override string ModId => "StiltShortGun";

	protected override string GadgetName => "StiltGadget FixedScaledShort";
}
