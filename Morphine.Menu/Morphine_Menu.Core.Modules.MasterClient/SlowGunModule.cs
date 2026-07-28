using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Masterclient;

[Mod("Slow Gun", "Masterclient", "Slows player you shoot.", false, 4, ModType.Toggle, false)]
internal class SlowGunModule : MonoBehaviour
{
	private void Update()
	{
		if (!PhotonNetwork.InRoom || !PhotonNetwork.IsMasterClient)
		{
			GunUtilities.ReleaseGun("SlowGun");
			return;
		}
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("SlowGun", bool_7: true, 1f);
		GunUtilities.GunResult gunResult2 = gunResult;
		if (!gunResult2.IsActive)
		{
			return;
		}
		gunResult2 = gunResult;
		if (gunResult2.CanFire)
		{
			gunResult2 = gunResult;
			if (gunResult2.Target != null)
			{
				GunUtilities.RecordShot("SlowGun");
				RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
				int[] array = new int[1];
				gunResult2 = gunResult;
				array[0] = gunResult2.Target.ActorNumber;
				raiseEventOptions.TargetActors = array;
				GameUtilities.SendStatusEffect(0, raiseEventOptions);
				GameUtilities.TriggerHapticFeedback(bool_5: false, 0.5f, 0.2f);
			}
		}
	}

	private void OnDisable()
	{
		GunUtilities.ReleaseGun("SlowGun");
	}

	private void OnDestroy()
	{
		GunUtilities.ReleaseGun("SlowGun");
	}
}
