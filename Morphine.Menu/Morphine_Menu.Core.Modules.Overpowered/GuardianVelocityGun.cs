using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Guardian Velocity Gun", "Overpowered", "Flings target via Guardian RPC. No grip needed.", false, 38, ModType.Toggle, false)]
internal class GuardianVelocityGun : MonoBehaviour
{
	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			GunUtilities.ReleaseGun("GuardianVelocityGun");
			return;
		}
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("GuardianVelocityGun", bool_7: true, 0.3f, bool_8: true);
		GunUtilities.GunResult gunResult2 = gunResult;
		if (gunResult2.LockedTarget == null || !method_0())
		{
			return;
		}
		gunResult2 = gunResult;
		if (gunResult2.IsShooting)
		{
			gunResult2 = gunResult;
			if (gunResult2.CanFire)
			{
				GunUtilities.RecordShot("GuardianVelocityGun");
				int[] array = new int[1];
				gunResult2 = gunResult;
				array[0] = gunResult2.LockedTarget.ActorNumber;
				int[] int_ = array;
				PhotonView getView = GorillaTagger.Instance.myVRRig.GetView;
				getView.SendRpc("GrabbedByPlayer", int_, true, false, false);
				getView.SendRpc("DroppedByPlayer", int_, Vector3.up * 19.9f);
				PhotonNetwork.SendAllOutgoingCommands();
			}
		}
	}

	private bool method_0()
	{
		GameObject gameObject = GameObject.Find("GT Systems/GameModeSystem/Gorilla Guardian Manager");
		Object obj = gameObject;
		if (obj == null)
		{
			return false;
		}
		GorillaGuardianManager component = gameObject.GetComponent<GorillaGuardianManager>();
		obj = component;
		if (obj == null)
		{
			return false;
		}
		return component.IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer);
	}

	private void OnDisable()
	{
		GunUtilities.ReleaseGun("GuardianVelocityGun");
	}

	private void OnDestroy()
	{
		GunUtilities.ReleaseGun("GuardianVelocityGun");
	}
}
