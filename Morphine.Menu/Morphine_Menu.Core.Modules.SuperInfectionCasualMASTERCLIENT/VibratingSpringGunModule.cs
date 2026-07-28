using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Vibrating Spring Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns vibrating springs.", false, 12, ModType.Toggle, false)]
internal class VibratingSpringGunModule : GadgetGunModuleBase
{
	protected override string ModId => "VibratingSpringGun";

	protected override string GadgetName => "SI_Resource_VibratingSpring";
}
