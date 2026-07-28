using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Blast Lobber Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns blast lobbers.", false, 19, ModType.Toggle, false)]
internal class BlastLobberGunModule : GadgetGunModuleBase
{
	protected override string ModId => "BlastLobberGun";

	protected override string GadgetName => "BlastLobberGadget";
}
