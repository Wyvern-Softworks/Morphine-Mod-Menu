using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Random Gadgets Gun", "Super Infection/Casual [MASTERCLIENT]", "Spawns random gadgets.", false, 21, ModType.Toggle, false)]
internal class RandomGadgetsGunModule : MonoBehaviour
{
	private int int_0;

	private void Update()
	{
		if (!PhotonNetwork.InRoom || !GameUtilities.IsSuperInfectionOrCasualRoom() || !PhotonNetwork.IsMasterClient)
		{
			GunUtilities.ReleaseGun("RandomGadgetsGun");
			return;
		}
		GameUtilities.InitializeGameEntityPrefabMap();
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("RandomGadgetsGun", bool_7: false, 0.01f);
		if (gunResult.IsActive && gunResult.IsShooting && gunResult.CanFire && gunResult.Hit.point != Vector3.zero)
		{
			GunUtilities.RecordShot("RandomGadgetsGun");
			string key = GameUtilities.string_4[int_0];
			if (GameUtilities.dictionary_2.ContainsKey(key))
			{
				GameUtilities.CreateGameEntity(GameUtilities.dictionary_2[key], gunResult.Hit.point, Random.rotation);
			}
			int_0 = (int_0 + 1) % GameUtilities.string_4.Length;
		}
	}

	private void OnDisable()
	{
		GunUtilities.ReleaseGun("RandomGadgetsGun");
	}

	private void OnDestroy()
	{
		GunUtilities.ReleaseGun("RandomGadgetsGun");
	}
}
