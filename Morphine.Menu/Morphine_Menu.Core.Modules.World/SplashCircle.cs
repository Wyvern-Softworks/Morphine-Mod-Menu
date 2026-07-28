using System;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.World;

[Mod("Splash Circle", "World", "Expanding circle of splashes.", false, 7, ModType.Toggle, false)]
internal class SplashCircle : MonoBehaviour
{
	private float float_0;

	private float float_1;

	private int int_0;

	private void OnEnable()
	{
		float_1 = 0.3f;
		int_0 = 0;
	}

	private void Update()
	{
		if (PhotonNetwork.InRoom && Time.time >= float_0 + 0.08f)
		{
			float_0 = Time.time;
			float_1 += 0.8f * Time.deltaTime;
			if (!(float_1 <= 2.5f))
			{
				float_1 = 0.3f;
			}
			Vector3 position = ((Component)GorillaTagger.Instance.offlineVRRig).transform.position;
			float f = (float)int_0 * (Mathf.PI / 180f);
			object obj = position + new Vector3(Mathf.Cos(f) * float_1, 0.1f, Mathf.Sin(f) * float_1);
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
			int_0 = (int_0 + 45) % 360;
		}
	}
}
