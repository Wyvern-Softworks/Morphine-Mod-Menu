using System;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.World;

[Mod("Splash Ring", "World", "Creates ring of splashes.", false, 5, ModType.Toggle, false)]
internal class SplashRingModule : MonoBehaviour
{
	private float float_0;

	private int int_0;

	private void Update()
	{
		if (PhotonNetwork.InRoom && Time.time >= float_0 + 0.1f)
		{
			float_0 = Time.time;
			Vector3 position = ((Component)GorillaTagger.Instance.offlineVRRig).transform.position;
			float f = (float)int_0 * (Mathf.PI / 180f);
			object obj = position + new Vector3(Mathf.Cos(f) * 1.5f, 0.2f, Mathf.Sin(f) * 1.5f);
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
			int_0 = (int_0 + 30) % 360;
		}
	}
}
