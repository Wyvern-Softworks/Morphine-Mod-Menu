using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.World;

[Mod("Splash Trail", "World", "Leaves splash trail.", false, 3, ModType.Toggle, false)]
internal class SplashTrailModule : MonoBehaviour
{
	private float float_0;

	private Vector3 vector3_0;

	private void Start()
	{
		vector3_0 = ((Component)GorillaTagger.Instance.offlineVRRig).transform.position;
	}

	private void Update()
	{
		if (PhotonNetwork.InRoom)
		{
			Vector3 position = ((Component)GorillaTagger.Instance.offlineVRRig).transform.position;
			Vector3 b = vector3_0;
			Vector3 a = position;
			if (!(Vector3.Distance(a, b) <= 0.5f) && !(Time.time <= float_0 + 0.15f))
			{
				float_0 = Time.time;
				a = position;
				vector3_0 = a;
				b = Vector3.up * 0.3f;
				a = position;
				object obj = a - b;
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
}
