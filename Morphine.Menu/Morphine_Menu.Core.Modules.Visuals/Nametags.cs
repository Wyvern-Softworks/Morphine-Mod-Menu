using System.Collections.Generic;
using System.Linq;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Visuals;

[Mod("Nametags", "Visuals", "Shows player names above heads.", false, 14, ModType.Toggle, false)]
internal class Nametags : MonoBehaviour
{
	private struct NametagData(Player player, string userId, GameObject obj)
	{
		public Player player_0 = player;

		public string string_0 = userId;

		public GameObject gameObject_0 = obj;
	}

	private static List<NametagData> list_0 = new List<NametagData>();

	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			method_0();
			return;
		}
		VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
		Object obj = offlineVRRig;
		if (obj == null)
		{
			return;
		}
		for (int num = list_0.Count - 1; num >= 0; num--)
		{
			NametagData nametagData = list_0[num];
			NametagData nametagData2 = nametagData;
			obj = nametagData2.gameObject_0;
			if (!(obj == null))
			{
				nametagData2 = nametagData;
				if (nametagData2.player_0 != null)
				{
					Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
					nametagData2 = nametagData;
					if (Enumerable.Contains<Player>(value: nametagData2.player_0, source: playerListOthers))
					{
						continue;
					}
				}
			}
			nametagData2 = nametagData;
			obj = nametagData2.gameObject_0;
			if (obj != null)
			{
				nametagData2 = nametagData;
				obj = nametagData2.gameObject_0;
				Object.Destroy(obj);
			}
			list_0.RemoveAt(num);
		}
		Player[] playerListOthers2 = PhotonNetwork.PlayerListOthers;
		foreach (Player player in playerListOthers2)
		{
			VRRig vRRigFor = MatBridge.GetVRRigFor(player);
			obj = vRRigFor;
			if (obj == null || vRRigFor.isOfflineVRRig)
			{
				continue;
			}
			GameObject gameObject = null;
			for (int j = 0; j < list_0.Count; j++)
			{
				if (list_0[j].string_0 == player.UserId)
				{
					gameObject = list_0[j].gameObject_0;
					break;
				}
			}
			obj = gameObject;
			string userId;
			string text;
			if (obj == null)
			{
				userId = player.UserId;
				text = "Nametag_";
				gameObject = new GameObject(text + userId);
				TextMesh textMesh2;
				TextMesh textMesh = (textMesh2 = gameObject.AddComponent<TextMesh>());
				textMesh2.alignment = TextAlignment.Center;
				textMesh2 = textMesh;
				textMesh2.anchor = TextAnchor.MiddleCenter;
				textMesh.characterSize = 0.03f;
				textMesh.fontSize = 48;
				textMesh.color = Color.white;
				list_0.Add(new NametagData(player, player.UserId, gameObject));
			}
			Component component = offlineVRRig;
			Vector3 position = component.transform.position;
			component = vRRigFor;
			float num2 = Vector3.Distance(position, component.transform.position);
			object obj2 = player.NickName ?? "Unknown";
			TextMesh component2 = gameObject.GetComponent<TextMesh>();
			userId = "F1";
			string text2 = num2.ToString(userId);
			userId = " (";
			text = (string)obj2;
			component2.text = text + userId + text2 + "m)";
			float num3 = Mathf.Clamp(num2 * 0.1f, 0.3f, 2f);
			gameObject.transform.localScale = Vector3.one * num3;
			Transform obj3 = gameObject.transform;
			component = vRRigFor;
			obj3.position = component.transform.position + Vector3.up * 0.6f;
			Transform obj4 = gameObject.transform;
			component = Camera.main;
			obj4.LookAt(component.transform);
			gameObject.transform.Rotate(0f, 180f, 0f);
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
