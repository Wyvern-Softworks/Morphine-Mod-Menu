using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

internal class BreakAudioGunModule : MonoBehaviour
{
	private float float_0;

	private Player player_0;

	private bool bool_0;

	private void Update()
	{
		BreakAudioGunModule breakAudioGunModule;
		if (!PhotonNetwork.InRoom)
		{
			GunUtilities.ReleaseGun("BreakAudioGun");
			breakAudioGunModule = this;
			breakAudioGunModule.player_0 = null;
			return;
		}
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("BreakAudioGun", bool_7: true, 0.1f);
		GunUtilities.GunResult gunResult2 = gunResult;
		if (!gunResult2.IsActive)
		{
			breakAudioGunModule = this;
			breakAudioGunModule.player_0 = null;
			return;
		}
		gunResult2 = gunResult;
		if (gunResult2.IsShooting)
		{
			gunResult2 = gunResult;
			if (gunResult2.Target != null)
			{
				gunResult2 = gunResult;
				player_0 = gunResult2.Target;
			}
		}
		if (player_0 != null)
		{
			gunResult2 = gunResult;
			if (gunResult2.IsShooting)
			{
				GunUtilities.RecordShot("BreakAudioGun");
				if (!(Time.time <= float_0 + 0.02f))
				{
					float_0 = Time.time;
					VRRig vRRigFor = MatBridge.GetVRRigFor(player_0);
					if (vRRigFor != null && !vRRigFor.isOfflineVRRig && !vRRigFor.isMyPlayer)
					{
						GorillaTagger.Instance.myVRRig.GetView.SendRpc("RPC_PlayHandTap", player_0, 111, bool_0, 6560f);
						bool_0 = !bool_0;
						GameUtilities.FlushOutgoingCommands();
					}
				}
				return;
			}
		}
		breakAudioGunModule = this;
		breakAudioGunModule.player_0 = null;
	}

	private void OnDisable()
	{
		GunUtilities.ReleaseGun("BreakAudioGun");
		player_0 = null;
	}

	private void OnDestroy()
	{
		GunUtilities.ReleaseGun("BreakAudioGun");
		player_0 = null;
	}
}
