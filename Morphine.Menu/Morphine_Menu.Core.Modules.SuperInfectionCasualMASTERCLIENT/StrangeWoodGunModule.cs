using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Strange Wood Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns strange wood.", false, 9, ModType.Toggle, false)]
internal class StrangeWoodGunModule : GadgetGunModuleBase
{
	protected override string ModId => "StrangeWoodGun";

	protected override string GadgetName => "SI_Resource_StrangeWood";
}
