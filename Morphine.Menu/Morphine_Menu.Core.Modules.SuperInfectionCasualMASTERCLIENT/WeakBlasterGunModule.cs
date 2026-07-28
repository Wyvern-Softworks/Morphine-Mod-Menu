using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Weak Blaster Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns weak blasters.", false, 16, ModType.Toggle, false)]
internal class WeakBlasterGunModule : GadgetGunModuleBase
{
	protected override string ModId => "WeakBlasterGun";

	protected override string GadgetName => "WeakBlasterGadget";
}
