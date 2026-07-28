using System.Collections.Generic;
using System.Linq;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Visuals;

[Mod("Distance Tags", "Visuals", "Shows distance to each player above their head.", false, 11, ModType.Toggle, false)]
internal class DistanceTags : MonoBehaviour
{
	private struct TagData(Player player, string userId, GameObject obj)
	{
		public Player player_0 = player;

		public string string_0 = userId;

		public GameObject gameObject_0 = obj;
	}

	private static List<TagData> list_0 = new List<TagData>();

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
			TagData tagData = list_0[num];
			TagData tagData2 = tagData;
			obj = tagData2.gameObject_0;
			if (!(obj == null))
			{
				tagData2 = tagData;
				if (tagData2.player_0 != null)
				{
					Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
					tagData2 = tagData;
					if (Enumerable.Contains<Player>(value: tagData2.player_0, source: playerListOthers))
					{
						continue;
					}
				}
			}
			tagData2 = tagData;
			obj = tagData2.gameObject_0;
			if (obj != null)
			{
				tagData2 = tagData;
				obj = tagData2.gameObject_0;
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
				text = "DistTag_";
				gameObject = new GameObject(text + userId);
				TextMesh textMesh2;
				TextMesh textMesh = (textMesh2 = gameObject.AddComponent<TextMesh>());
				textMesh2.alignment = TextAlignment.Center;
				textMesh2 = textMesh;
				textMesh2.anchor = TextAnchor.MiddleCenter;
				textMesh.characterSize = 0.05f;
				textMesh.fontSize = 36;
				textMesh.color = Color.white;
				list_0.Add(new TagData(player, player.UserId, gameObject));
			}
			Component component = offlineVRRig;
			Vector3 position = component.transform.position;
			component = vRRigFor;
			float num2 = Vector3.Distance(position, component.transform.position);
			TextMesh component2 = gameObject.GetComponent<TextMesh>();
			userId = "F1";
			string text2 = num2.ToString(userId);
			userId = "m";
			text = text2;
			component2.text = text + userId;
			Transform obj2 = gameObject.transform;
			component = vRRigFor;
			obj2.position = component.transform.position + Vector3.up * 0.5f;
			Transform obj3 = gameObject.transform;
			component = Camera.main;
			obj3.LookAt(component.transform);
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
