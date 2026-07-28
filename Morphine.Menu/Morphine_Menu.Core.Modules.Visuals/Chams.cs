using System.Collections.Generic;
using System.Linq;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Settings;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Visuals;

[Mod("Chams", "Visuals", "See players through walls.", false, 3, ModType.Toggle, false)]
internal class Chams : MonoBehaviour
{
	private struct ChamsData(Player player, string userId, VRRig rig, Shader originalShader)
	{
		public Player player_0 = player;

		public string string_0 = userId;

		public VRRig vrrig_0 = rig;

		public Shader shader_0 = originalShader;
	}

	private List<ChamsData> list_0 = new List<ChamsData>();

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
			ChamsData chamsData = list_0[num];
			ChamsData chamsData2 = chamsData;
			Object obj = chamsData2.vrrig_0;
			if (!(obj == null))
			{
				Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
				chamsData2 = chamsData;
				if (Enumerable.Contains<Player>(value: chamsData2.player_0, source: playerListOthers))
				{
					continue;
				}
			}
			chamsData2 = chamsData;
			obj = chamsData2.vrrig_0;
			if (obj != null)
			{
				chamsData2 = chamsData;
				obj = chamsData2.vrrig_0.mainSkin;
				if (obj != null)
				{
					chamsData2 = chamsData;
					Renderer renderer = chamsData2.vrrig_0.mainSkin;
					Material material = renderer.material;
					chamsData2 = chamsData;
					material.shader = chamsData2.shader_0;
					chamsData2 = chamsData;
					renderer = chamsData2.vrrig_0.mainSkin;
					obj = renderer.material;
					string text = obj.name;
					string value = "gorilla_body";
					string text2 = text;
					if (text2.Contains(value))
					{
						chamsData2 = chamsData;
						renderer = chamsData2.vrrig_0.mainSkin;
						Material material2 = renderer.material;
						chamsData2 = chamsData;
						material2.color = chamsData2.vrrig_0.playerColor;
					}
				}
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
			obj = vRRigFor.mainSkin;
			if (obj == null)
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < list_0.Count; j++)
			{
				if (list_0[j].string_0 == player.UserId)
				{
					flag = true;
					break;
				}
			}
			Renderer renderer;
			if (!flag)
			{
				List<ChamsData> list = list_0;
				string userId = player.UserId;
				renderer = vRRigFor.mainSkin;
				list.Add(new ChamsData(player, userId, vRRigFor, renderer.material.shader));
			}
			string currentTheme = VisualThemeOriginalModule.CurrentTheme;
			string value = "Original";
			string text2 = currentTheme;
			if (text2 != value)
			{
				Color color2 = VisualThemeOriginalModule.GetCurrentColor();
				Color color3 = color2;
				float r = color3.r;
				color3 = color2;
				float g = color3.g;
				color3 = color2;
				color = new Color(r, g, color3.b, 0.6f);
			}
			else
			{
				color = (MatBridge.IsInfected(player) ? new Color(1f, 0f, 0f, 0.6f) : new Color(0f, 1f, 0f, 0.6f));
			}
			renderer = vRRigFor.mainSkin;
			Material material3 = renderer.material;
			text2 = "GUI/Text Shader";
			material3.shader = Shader.Find(text2);
			renderer = vRRigFor.mainSkin;
			renderer.material.color = color;
		}
	}

	private void method_0()
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			ChamsData chamsData = list_0[i];
			ChamsData chamsData2 = chamsData;
			Object obj = chamsData2.vrrig_0;
			if (!(obj != null))
			{
				continue;
			}
			chamsData2 = chamsData;
			obj = chamsData2.vrrig_0.mainSkin;
			if (obj != null)
			{
				chamsData2 = chamsData;
				Renderer renderer = chamsData2.vrrig_0.mainSkin;
				Material material = renderer.material;
				chamsData2 = chamsData;
				material.shader = chamsData2.shader_0;
				chamsData2 = chamsData;
				renderer = chamsData2.vrrig_0.mainSkin;
				obj = renderer.material;
				if (obj.name.Contains("gorilla_body"))
				{
					chamsData2 = chamsData;
					renderer = chamsData2.vrrig_0.mainSkin;
					Material material2 = renderer.material;
					chamsData2 = chamsData;
					material2.color = chamsData2.vrrig_0.playerColor;
				}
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
