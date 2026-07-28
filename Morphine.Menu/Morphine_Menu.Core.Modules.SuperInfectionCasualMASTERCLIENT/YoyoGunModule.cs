using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Yoyo Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns yoyos.", false, 1, ModType.Toggle, false)]
internal class YoyoGunModule : GadgetGunModuleBase
{
	protected override string ModId => "YoyoGun";

	protected override string GadgetName => "SIGadgetDashYoyo";
}
