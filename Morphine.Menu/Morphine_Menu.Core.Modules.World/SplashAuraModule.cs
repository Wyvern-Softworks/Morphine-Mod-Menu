using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.World;

[Mod("Splash Aura", "World", "Splashes around you.", false, 2, ModType.Toggle, false)]
internal class SplashAuraModule : MonoBehaviour
{
	private float float_0;

	private void Update()
	{
		Vector3 vector = default(Vector3);
		if (PhotonNetwork.InRoom && Time.time >= float_0 + 0.1f)
		{
			float_0 = Time.time;
			Vector3 position = ((Component)GorillaTagger.Instance.offlineVRRig).transform.position;
			float num = Random.Range(-1.5f, 1.5f);
			float num2 = Random.Range(0f, 0.5f);
			float z = Random.Range(-1.5f, 1.5f);
			float y = num2;
			float x = num;
			vector = new Vector3(x, y, z);
			object obj = position + vector;
			if (!((position - (Vector3)obj).sqrMagnitude >= 9f))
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
}
