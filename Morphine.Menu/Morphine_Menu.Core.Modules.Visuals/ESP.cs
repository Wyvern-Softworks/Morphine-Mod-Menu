using System.Collections.Generic;
using System.Linq;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Settings;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Visuals;

[Mod("ESP", "Visuals", "Boxes around all players.", false, 2, ModType.Toggle, false)]
internal class ESP : MonoBehaviour
{
	private struct ESPData(Player player, string userId, GameObject box)
	{
		public Player player_0 = player;

		public string string_0 = userId;

		public GameObject gameObject_0 = box;
	}

	private static List<ESPData> list_0 = new List<ESPData>();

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
			ESPData eSPData = list_0[num];
			ESPData eSPData2 = eSPData;
			Object obj = eSPData2.gameObject_0;
			if (!(obj == null))
			{
				eSPData2 = eSPData;
				if (eSPData2.player_0 != null)
				{
					Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
					eSPData2 = eSPData;
					if (Enumerable.Contains<Player>(value: eSPData2.player_0, source: playerListOthers))
					{
						continue;
					}
				}
			}
			eSPData2 = eSPData;
			obj = eSPData2.gameObject_0;
			if (obj != null)
			{
				eSPData2 = eSPData;
				obj = eSPData2.gameObject_0;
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
			string text;
			if (obj == null)
			{
				gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
				gameObject.transform.localScale = new Vector3(0.5f, 1f, 0.5f);
				obj = gameObject.GetComponent<Collider>();
				Object.Destroy(obj);
				Renderer component = gameObject.GetComponent<Renderer>();
				text = "GUI/Text Shader";
				component.material = new Material(Shader.Find(text));
				list_0.Add(new ESPData(player, player.UserId, gameObject));
			}
			text = VisualThemeOriginalModule.CurrentTheme;
			if (text != "Original")
			{
				Color color2 = VisualThemeOriginalModule.GetCurrentColor();
				Color color3 = color2;
				float r = color3.r;
				color3 = color2;
				float g = color3.g;
				color3 = color2;
				color = new Color(r, g, color3.b, 0.3f);
			}
			else
			{
				color = (MatBridge.IsInfected(player) ? new Color(1f, 0f, 0f, 0.3f) : new Color(0f, 1f, 0f, 0.3f));
			}
			gameObject.GetComponent<Renderer>().material.color = color;
			gameObject.transform.position = ((Component)vRRigFor).transform.position;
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
