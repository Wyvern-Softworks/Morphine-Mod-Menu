using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.MasterClient;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Monke Idol Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns monke idols.", false, 13, ModType.Toggle, false)]
internal class MonkeIdolGunModule : GadgetGunModuleBase
{
	protected override string ModId => "MonkeIdolGun";

	protected override string GadgetName => "SIMonkeIdol";
}
