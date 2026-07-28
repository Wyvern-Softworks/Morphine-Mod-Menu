using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Destroy All Gadgets", "Super Infection/Casual [MASTERCLIENT]", "Destroys all spawned gadgets.", true, 36, ModType.Action, false)]
internal class DestroyAllGadgetsModule : MonoBehaviour
{
	private void OnEnable()
	{
		if (PhotonNetwork.InRoom && GameUtilities.IsSuperInfectionOrCasualRoom())
		{
			GameUtilities.DestroyAllGameEntities();
		}
		Object.Destroy(this);
	}
}
