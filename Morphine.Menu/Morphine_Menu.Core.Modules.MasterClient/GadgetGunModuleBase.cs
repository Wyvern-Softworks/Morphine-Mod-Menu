using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.MasterClient;

internal abstract class GadgetGunModuleBase : MonoBehaviour
{
	protected abstract string ModId { get; }

	protected abstract string GadgetName { get; }

	private void Update()
	{
		if (!PhotonNetwork.InRoom || !GameUtilities.IsSuperInfectionOrCasualRoom() || !PhotonNetwork.IsMasterClient)
		{
			GunUtilities.ReleaseGun(ModId);
			return;
		}
		GameUtilities.InitializeGameEntityPrefabMap();
		if (GameUtilities.dictionary_2.ContainsKey(GadgetName))
		{
			GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput(ModId, bool_7: false, 0.01f);
			if (gunResult.IsActive && gunResult.IsShooting && gunResult.CanFire && gunResult.Hit.point != Vector3.zero)
			{
				GunUtilities.RecordShot(ModId);
				GameUtilities.CreateGameEntity(GameUtilities.dictionary_2[GadgetName], gunResult.Hit.point, Random.rotation);
			}
		}
	}

	private void OnDisable()
	{
		GunUtilities.ReleaseGun(ModId);
	}

	private void OnDestroy()
	{
		GunUtilities.ReleaseGun(ModId);
	}
}
