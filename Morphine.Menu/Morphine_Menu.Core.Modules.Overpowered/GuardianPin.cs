using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Guardian Pin", "Overpowered", "Locks target in place via Guardian RPC.", false, 40, ModType.Toggle, false)]
internal class GuardianPin : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			GunUtilities.ReleaseGun("GuardianPin");
			return;
		}
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("GuardianPin", bool_7: true, 0f, bool_8: true);
		GunUtilities.GunResult gunResult2 = gunResult;
		if (gunResult2.LockedTarget != null && method_0() && Time.time >= float_0 + 0.1f)
		{
			float_0 = Time.time;
			int[] array = new int[1];
			gunResult2 = gunResult;
			array[0] = gunResult2.LockedTarget.ActorNumber;
			int[] int_ = array;
			PhotonView getView = GorillaTagger.Instance.myVRRig.GetView;
			getView.SendRpc("GrabbedByPlayer", int_, true, false, false);
			getView.SendRpc("DroppedByPlayer", int_, Vector3.zero);
			PhotonNetwork.SendAllOutgoingCommands();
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
		GunUtilities.ReleaseGun("GuardianPin");
	}

	private void OnDestroy()
	{
		GunUtilities.ReleaseGun("GuardianPin");
	}
}
