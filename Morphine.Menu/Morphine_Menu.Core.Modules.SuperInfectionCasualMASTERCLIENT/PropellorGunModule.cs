using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Propellor Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns propellors.", false, 15, ModType.Toggle, false)]
internal class PropellorGunModule : GadgetGunModuleBase
{
	protected override string ModId => "PropellorGun";

	protected override string GadgetName => "WristJetGadgetPropellor";
}
