using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Guardian Bring", "Overpowered", "Pulls target toward you via Guardian RPC.", false, 39, ModType.Toggle, false)]
internal class GuardianBring : MonoBehaviour
{
	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			GunUtilities.ReleaseGun("GuardianBring");
			return;
		}
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("GuardianBring", bool_7: true, 0.2f, bool_8: true);
		GunUtilities.GunResult gunResult2 = gunResult;
		if (gunResult2.LockedTarget == null || !method_0())
		{
			return;
		}
		gunResult2 = gunResult;
		if (!gunResult2.IsShooting)
		{
			return;
		}
		gunResult2 = gunResult;
		if (gunResult2.CanFire)
		{
			GunUtilities.RecordShot("GuardianBring");
			gunResult2 = gunResult;
			VRRig vRRig = NetworkExtensions.GetVRRig(gunResult2.LockedTarget);
			if (!(vRRig == null))
			{
				Component component = GorillaTagger.Instance.offlineVRRig;
				Vector3 position = component.transform.position;
				component = vRRig;
				object obj = (position - component.transform.position).normalized * 15f;
				int[] array = new int[1];
				gunResult2 = gunResult;
				array[0] = gunResult2.LockedTarget.ActorNumber;
				int[] int_ = array;
				PhotonView getView = GorillaTagger.Instance.myVRRig.GetView;
				getView.SendRpc("GrabbedByPlayer", int_, true, false, false);
				getView.SendRpc("DroppedByPlayer", int_, (Vector3)obj);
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
		GunUtilities.ReleaseGun("GuardianBring");
	}

	private void OnDestroy()
	{
		GunUtilities.ReleaseGun("GuardianBring");
	}
}
