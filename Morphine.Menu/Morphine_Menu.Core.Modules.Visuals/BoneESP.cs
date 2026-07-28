using System;
using System.Collections.Generic;
using System.Linq;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Settings;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Visuals;

[Mod("Bone ESP", "Visuals", "Skeleton lines on players.", false, 4, ModType.Toggle, false)]
internal class BoneESP : MonoBehaviour
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003Ec_0 = new _003C_003Ec();

		internal string method_0(Player player_0)
		{
			return player_0.UserId;
		}
	}

	private static List<string> list_0 = new List<string>();

	private static List<List<LineRenderer>> list_1 = new List<List<LineRenderer>>();

	private static readonly int[] int_0;

	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			BoneESP boneESP = this;
			boneESP.method_2();
			return;
		}
		Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
		List<string> list = Enumerable.Select(selector: _003C_003Ec._003C_003Ec_0.method_0, source: playerListOthers).ToList();
		for (int num = list_0.Count - 1; num >= 0; num--)
		{
			if (!list.Contains(list_0[num]))
			{
				if (num < list_1.Count && list_1[num] != null)
				{
					foreach (LineRenderer item3 in list_1[num])
					{
						UnityEngine.Object obj = item3;
						if (obj != null)
						{
							obj = ((Component)item3).gameObject;
							UnityEngine.Object.Destroy(obj);
						}
					}
				}
				list_0.RemoveAt(num);
				if (num < list_1.Count)
				{
					list_1.RemoveAt(num);
				}
			}
		}
		Player[] playerListOthers2 = PhotonNetwork.PlayerListOthers;
		foreach (Player player in playerListOthers2)
		{
			VRRig vRRigFor = MatBridge.GetVRRigFor(player);
			UnityEngine.Object obj = vRRigFor;
			if (obj == null || vRRigFor.isOfflineVRRig)
			{
				continue;
			}
			int num2 = list_0.IndexOf(player.UserId);
			List<LineRenderer> list2;
			string userId;
			string text;
			BoneESP boneESP;
			if (num2 == -1)
			{
				list2 = new List<LineRenderer>();
				userId = player.UserId;
				text = "HeadLine_";
				userId = text + userId;
				boneESP = this;
				LineRenderer item = boneESP.method_0(userId);
				list2.Add(item);
				for (int j = 0; j < 19; j++)
				{
					string userId2 = player.UserId;
					object arg = j;
					object arg2 = userId2;
					text = "BoneLine_{0}_{1}";
					userId = string.Format(text, arg2, arg);
					boneESP = this;
					LineRenderer item2 = boneESP.method_0(userId);
					list2.Add(item2);
				}
				list_0.Add(player.UserId);
				list_1.Add(list2);
			}
			else
			{
				list2 = list_1[num2];
			}
			string currentTheme = VisualThemeOriginalModule.CurrentTheme;
			userId = "Original";
			text = currentTheme;
			object obj2 = ((!(text != userId)) ? (MatBridge.IsInfected(player) ? new Color(1f, 0.15f, 0.15f, 0.9f) : new Color(0.15f, 1f, 0.15f, 0.9f)) : ((object)VisualThemeOriginalModule.GetCurrentColor()));
			list2[0].SetPosition(0, vRRigFor.headConstraint.position + new Vector3(0f, 0.16f, 0f));
			list2[0].SetPosition(1, vRRigFor.headConstraint.position - new Vector3(0f, 0.4f, 0f));
			LineRenderer lineRenderer = list2[0];
			Color color_ = (Color)obj2;
			LineRenderer lineRenderer_ = lineRenderer;
			boneESP = this;
			boneESP.method_1(lineRenderer_, color_);
			for (int k = 0; k < 19; k++)
			{
				int num3 = int_0[k * 2];
				int num4 = int_0[k * 2 + 1];
				list2[k + 1].SetPosition(0, vRRigFor.mainSkin.bones[num3].position);
				list2[k + 1].SetPosition(1, vRRigFor.mainSkin.bones[num4].position);
				LineRenderer lineRenderer2 = list2[k + 1];
				color_ = (Color)obj2;
				lineRenderer_ = lineRenderer2;
				boneESP = this;
				boneESP.method_1(lineRenderer_, color_);
			}
		}
	}

	private LineRenderer method_0(string string_0)
	{
		LineRenderer lineRenderer = new GameObject(string_0).AddComponent<LineRenderer>();
		lineRenderer.startWidth = 0.03f;
		lineRenderer.endWidth = 0.03f;
		lineRenderer.positionCount = 2;
		lineRenderer.useWorldSpace = true;
		Material material = new Material(Shader.Find("GUI/Text Shader"));
		((Renderer)lineRenderer).material = material;
		lineRenderer.numCapVertices = 8;
		lineRenderer.numCornerVertices = 8;
		return lineRenderer;
	}

	private void method_1(LineRenderer lineRenderer_0, Color color_0)
	{
		Color startColor = color_0;
		LineRenderer lineRenderer = lineRenderer_0;
		lineRenderer.startColor = startColor;
		startColor = color_0;
		lineRenderer = lineRenderer_0;
		lineRenderer.endColor = startColor;
	}

	private void method_2()
	{
		for (int i = 0; i < list_1.Count; i++)
		{
			if (list_1[i] == null)
			{
				continue;
			}
			foreach (LineRenderer item in list_1[i])
			{
				UnityEngine.Object obj = item;
				if (obj != null)
				{
					obj = ((Component)item).gameObject;
					UnityEngine.Object.Destroy(obj);
				}
			}
		}
		list_0.Clear();
		list_1.Clear();
	}

	private void OnDisable()
	{
		method_2();
	}

	private void OnDestroy()
	{
		method_2();
	}

	static BoneESP()
	{
		int[] array = new int[38];
		Array dst = array;
		byte[] array2 = new byte[152];
		array2[0] = 4;
		array2[4] = 3;
		array2[8] = 5;
		array2[12] = 4;
		array2[16] = 19;
		array2[20] = 18;
		array2[24] = 20;
		array2[28] = 19;
		array2[32] = 3;
		array2[36] = 18;
		array2[40] = 21;
		array2[44] = 20;
		array2[48] = 22;
		array2[52] = 21;
		array2[56] = 25;
		array2[60] = 21;
		array2[64] = 29;
		array2[68] = 21;
		array2[72] = 31;
		array2[76] = 29;
		array2[80] = 27;
		array2[84] = 25;
		array2[88] = 24;
		array2[92] = 22;
		array2[96] = 6;
		array2[100] = 5;
		array2[104] = 7;
		array2[108] = 6;
		array2[112] = 10;
		array2[116] = 6;
		array2[120] = 14;
		array2[124] = 6;
		array2[128] = 16;
		array2[132] = 14;
		array2[136] = 12;
		array2[140] = 10;
		array2[144] = 9;
		array2[148] = 7;
		Buffer.BlockCopy(array2, 0, dst, 0, 152);
		int_0 = array;
	}
}
