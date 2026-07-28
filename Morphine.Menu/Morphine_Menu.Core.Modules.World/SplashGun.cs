using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.World;

[Mod("Splash Gun", "World", "Shoots splashes at pointer.", false, 6, ModType.Toggle, false)]
internal class SplashGun : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			GunUtilities.ReleaseGun("SplashGun");
			return;
		}
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("SplashGun", bool_7: false);
		if (!gunResult.IsActive || !gunResult.IsShooting || !(Time.time >= float_0 + 0.1f))
		{
			return;
		}
		float_0 = Time.time;
		object obj = gunResult.Hit.point;
		Vector3 zero = Vector3.zero;
		Vector3 vector = (Vector3)obj;
		if (!(vector == zero))
		{
			Vector3 position = ((Component)GorillaTagger.Instance.offlineVRRig).transform.position;
			zero = (Vector3)obj;
			vector = position;
			if ((vector - zero).sqrMagnitude <= 16f)
			{
				PhotonView getView = GorillaTagger.Instance.myVRRig.GetView;
				object[] object_ = new object[6]
				{
					(Vector3)obj,
					Quaternion.identity,
					1f,
					0.5f,
					false,
					true
				};
				getView.SendRpc("RPC_PlaySplashEffect", RpcTarget.All, object_);
				GameUtilities.FlushOutgoingCommands();
			}
		}
	}

	private void OnDisable()
	{
		GunUtilities.ReleaseGun("SplashGun");
	}

	private void OnDestroy()
	{
		GunUtilities.ReleaseGun("SplashGun");
	}
}
