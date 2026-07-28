using System.Collections.Generic;
using System.Linq;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Visuals;

[Mod("Grip Indicator", "Visuals", "Shows green/red sphere above players for grip state.", false, 5, ModType.Toggle, false)]
internal class GripIndicator : MonoBehaviour
{
	private struct IndicatorData(Player player, string userId, VRRig rig, GameObject sphere)
	{
		public Player player_0 = player;

		public string string_0 = userId;

		public VRRig vrrig_0 = rig;

		public GameObject gameObject_0 = sphere;
	}

	private List<IndicatorData> list_0 = new List<IndicatorData>();

	private void Update()
	{
		Color color = default(Color);
		if (!PhotonNetwork.InRoom)
		{
			method_0();
			return;
		}
		for (int num = list_0.Count - 1; num >= 0; num--)
		{
			IndicatorData indicatorData = list_0[num];
			IndicatorData indicatorData2 = indicatorData;
			Object obj = indicatorData2.vrrig_0;
			if (!(obj == null))
			{
				Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
				indicatorData2 = indicatorData;
				if (Enumerable.Contains<Player>(value: indicatorData2.player_0, source: playerListOthers))
				{
					continue;
				}
			}
			indicatorData2 = indicatorData;
			obj = indicatorData2.gameObject_0;
			if (obj != null)
			{
				indicatorData2 = indicatorData;
				obj = indicatorData2.gameObject_0;
				Object.Destroy(obj);
			}
			list_0.RemoveAt(num);
		}
		Player[] playerListOthers2 = PhotonNetwork.PlayerListOthers;
		foreach (Player player in playerListOthers2)
		{
			VRRig vRRigFor = MatBridge.GetVRRigFor(player);
			Object obj = vRRigFor;
			if (obj == null || vRRigFor.isOfflineVRRig)
			{
				continue;
			}
			int num2 = -1;
			for (int j = 0; j < list_0.Count; j++)
			{
				if (list_0[j].string_0 == player.UserId)
				{
					num2 = j;
					break;
				}
			}
			if (num2 == -1)
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				gameObject.transform.localScale = Vector3.one * 0.12f;
				obj = gameObject.GetComponent<SphereCollider>();
				Object.Destroy(obj);
				gameObject.GetComponent<Renderer>().material = new Material(Shader.Find("GUI/Text Shader"));
				list_0.Add(new IndicatorData(player, player.UserId, vRRigFor, gameObject));
				num2 = list_0.Count - 1;
			}
			IndicatorData indicatorData3 = list_0[num2];
			IndicatorData indicatorData2 = indicatorData3;
			obj = indicatorData2.gameObject_0;
			if (!(obj == null))
			{
				int handSync = vRRigFor.handSync;
				int num3 = handSync / 10000 % 10;
				int num4 = handSync / 10 % 10;
				int num5 = ((num3 >= 5) ? 1 : 0);
				int num6 = ((num4 >= 5) ? 1 : 0);
				int num7 = num5 | num6;
				if (vRRigFor.leftHandLink.isReadyForGrabbing | vRRigFor.rightHandLink.isReadyForGrabbing)
				{
					float g = 1f;
					float r = 0f;
					color = new Color(r, g, 0f, 0.8f);
				}
				else if (num7 != 0)
				{
					float g = 0.6f;
					float r = 1f;
					color = new Color(r, g, 0f, 0.8f);
				}
				else
				{
					float g = 0f;
					float r = 1f;
					color = new Color(r, g, 0f, 0.8f);
				}
				indicatorData2 = indicatorData3;
				indicatorData2.gameObject_0.transform.position = ((Component)vRRigFor).transform.position + Vector3.up * 0.45f;
				indicatorData2 = indicatorData3;
				indicatorData2.gameObject_0.GetComponent<Renderer>().material.color = color;
			}
		}
	}

	private void method_0()
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			Object obj = list_0[i].gameObject_0;
			if (obj != null)
			{
				obj = list_0[i].gameObject_0;
				Object.Destroy(obj);
			}
		}
		list_0.Clear();
	}

	private void OnDisable()
	{
		method_0();
	}

	private void OnDestroy()
	{
		method_0();
	}
}
