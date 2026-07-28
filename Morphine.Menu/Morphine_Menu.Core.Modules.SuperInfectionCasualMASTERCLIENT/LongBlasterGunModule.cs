using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Long Blaster Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns long blasters.", false, 20, ModType.Toggle, false)]
internal class LongBlasterGunModule : GadgetGunModuleBase
{
	protected override string ModId => "LongBlasterGun";

	protected override string GadgetName => "LongBlasterGadget";
}
