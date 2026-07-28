using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Stilt Long Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns long stilts.", false, 4, ModType.Toggle, false)]
internal class StiltLongGunModule : GadgetGunModuleBase
{
	protected override string ModId => "StiltLongGun";

	protected override string GadgetName => "StiltGadget FixedScaledLong";
}
