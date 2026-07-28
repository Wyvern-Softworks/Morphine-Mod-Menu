using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.World;

[Mod("Water Wall", "World", "Creates wall of splashes.", false, 1, ModType.Toggle, false)]
internal class WaterWallModule : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		if (PhotonNetwork.InRoom && Time.time >= float_0 + 0.05f)
		{
			float_0 = Time.time;
			VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
			Component component = offlineVRRig;
			Vector3 forward = component.transform.forward;
			component = offlineVRRig;
			Vector3 right = component.transform.right;
			component = offlineVRRig;
			Vector3 position = component.transform.position;
			float num = 1.5f;
			Vector3 vector = forward;
			Vector3 vector2 = position + vector * num;
			float num2 = Random.Range(-1f, 1f);
			float num3 = Random.Range(-0.5f, 1f);
			num = num2;
			vector = right;
			object obj = vector2 + vector * num + Vector3.up * num3;
			component = offlineVRRig;
			Vector3 position2 = component.transform.position;
			Vector3 vector3 = (Vector3)obj;
			vector = position2;
			if (!((vector - vector3).sqrMagnitude >= 9f))
			{
				PhotonView getView = GorillaTagger.Instance.myVRRig.GetView;
				object[] obj2 = new object[6]
				{
					(Vector3)obj,
					null,
					null,
					null,
					null,
					null
				};
				vector = forward;
				obj2[1] = Quaternion.LookRotation(-vector);
				obj2[2] = 1f;
				obj2[3] = 0.5f;
				obj2[4] = true;
				obj2[5] = false;
				object[] object_ = obj2;
				getView.SendRpc("RPC_PlaySplashEffect", RpcTarget.All, object_);
				GameUtilities.FlushOutgoingCommands();
			}
		}
	}
}
