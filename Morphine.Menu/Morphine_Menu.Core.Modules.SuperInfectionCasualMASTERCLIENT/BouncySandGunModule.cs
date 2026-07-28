using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Bouncy Sand Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns bouncy sand.", false, 10, ModType.Toggle, false)]
internal class BouncySandGunModule : GadgetGunModuleBase
{
	protected override string ModId => "BouncySandGun";

	protected override string GadgetName => "SI_Resource_BouncySand";
}
