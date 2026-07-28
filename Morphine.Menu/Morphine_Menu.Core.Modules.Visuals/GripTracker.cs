using System.Collections.Generic;
using System.Linq;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Visuals;

[Mod("Grip Tracker", "Visuals", "Colors players by grip tendency. Green=gripping, Red=never.", false, 4, ModType.Toggle, false)]
internal class GripTracker : MonoBehaviour
{
	private struct GripData(Player player, string userId, VRRig rig, Shader originalShader, int total)
	{
		public Player player_0 = player;

		public string string_0 = userId;

		public VRRig vrrig_0 = rig;

		public Shader shader_0 = originalShader;

		public int int_0 = 0;

		public int int_1 = total;
	}

	private List<GripData> list_0 = new List<GripData>();

	private float float_0;

	private void Update()
	{
		GripTracker gripTracker;
		if (!PhotonNetwork.InRoom)
		{
			gripTracker = this;
			gripTracker.method_1();
			return;
		}
		gripTracker = this;
		for (int num = gripTracker.list_0.Count - 1; num >= 0; num--)
		{
			gripTracker = this;
			GripData gripData = gripTracker.list_0[num];
			GripData gripData2 = gripData;
			Object obj = gripData2.vrrig_0;
			if (!(obj == null))
			{
				Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
				gripData2 = gripData;
				if (Enumerable.Contains<Player>(value: gripData2.player_0, source: playerListOthers))
				{
					continue;
				}
			}
			gripData2 = gripData;
			obj = gripData2.vrrig_0;
			if (obj != null)
			{
				gripData2 = gripData;
				obj = gripData2.vrrig_0.mainSkin;
				if (obj != null)
				{
					gripData2 = gripData;
					Renderer renderer = gripData2.vrrig_0.mainSkin;
					Material material = renderer.material;
					gripData2 = gripData;
					material.shader = gripData2.shader_0;
					gripData2 = gripData;
					renderer = gripData2.vrrig_0.mainSkin;
					obj = renderer.material;
					string text = obj.name;
					string value = "gorilla_body";
					string text2 = text;
					if (text2.Contains(value))
					{
						gripData2 = gripData;
						renderer = gripData2.vrrig_0.mainSkin;
						Material material2 = renderer.material;
						gripData2 = gripData;
						material2.color = gripData2.vrrig_0.playerColor;
					}
				}
			}
			gripTracker = this;
			gripTracker.list_0.RemoveAt(num);
		}
		Player[] playerListOthers2 = PhotonNetwork.PlayerListOthers;
		foreach (Player player in playerListOthers2)
		{
			object vRRigFor = MatBridge.GetVRRigFor(player);
			Object obj = (Object)vRRigFor;
			if (obj == null)
			{
				continue;
			}
			VRRig vRRig = (VRRig)vRRigFor;
			if (vRRig.isOfflineVRRig)
			{
				continue;
			}
			vRRig = (VRRig)vRRigFor;
			obj = vRRig.mainSkin;
			if (obj == null)
			{
				continue;
			}
			int num2 = -1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				gripTracker = this;
				if (num4 >= gripTracker.list_0.Count)
				{
					break;
				}
				gripTracker = this;
				if (gripTracker.list_0[num3].string_0 == player.UserId)
				{
					num2 = num3;
					break;
				}
				num3++;
			}
			Renderer renderer;
			if (num2 == -1)
			{
				gripTracker = this;
				List<GripData> list = gripTracker.list_0;
				string userId = player.UserId;
				vRRig = (VRRig)vRRigFor;
				renderer = vRRig.mainSkin;
				Shader shader = renderer.material.shader;
				VRRig rig = (VRRig)vRRigFor;
				string value = userId;
				list.Add(new GripData(player, value, rig, shader, 0));
				gripTracker = this;
				num2 = gripTracker.list_0.Count - 1;
			}
			gripTracker = this;
			GripData value2 = gripTracker.list_0[num2];
			float time = Time.time;
			gripTracker = this;
			if (time - gripTracker.float_0 >= 0.1f)
			{
				bool flag = false;
				try
				{
					vRRig = (VRRig)vRRigFor;
					int num5;
					if (!vRRig.leftHandLink.isReadyForGrabbing)
					{
						vRRig = (VRRig)vRRigFor;
						num5 = (vRRig.rightHandLink.isReadyForGrabbing ? 1 : 0);
					}
					else
					{
						num5 = 1;
					}
					flag = (byte)num5 != 0;
				}
				catch
				{
				}
				value2.int_1++;
				if (flag)
				{
					value2.int_0++;
				}
				gripTracker = this;
				gripTracker.list_0[num2] = value2;
			}
			float float_ = ((value2.int_1 > 0) ? ((float)value2.int_0 / (float)value2.int_1) : 0f);
			gripTracker = this;
			Color color = gripTracker.method_0(float_);
			float a = 0.6f;
			color.a = a;
			vRRig = (VRRig)vRRigFor;
			renderer = vRRig.mainSkin;
			Material material3 = renderer.material;
			string text2 = "GUI/Text Shader";
			material3.shader = Shader.Find(text2);
			vRRig = (VRRig)vRRigFor;
			renderer = vRRig.mainSkin;
			renderer.material.color = color;
		}
		float time2 = Time.time;
		gripTracker = this;
		if (time2 - gripTracker.float_0 >= 0.1f)
		{
			float a = Time.time;
			float_0 = a;
		}
	}

	private Color method_0(float float_1)
	{
		float num = 1f;
		float num2 = 0f;
		for (int i = 0; i < list_0.Count; i++)
		{
			if (list_0[i].int_1 >= 5)
			{
				float num3 = (float)list_0[i].int_0 / (float)list_0[i].int_1;
				if (!(num3 >= num))
				{
					num = num3;
				}
				if (!(num3 <= num2))
				{
					num2 = num3;
				}
			}
		}
		float num4 = num2 - num;
		return Color.HSVToRGB(Mathf.Clamp01((num4 > 0.001f) ? ((float_1 - num) / num4) : float_1) * 0.33f, 1f, 1f);
	}

	private void method_1()
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			GripData gripData = list_0[i];
			GripData gripData2 = gripData;
			Object obj = gripData2.vrrig_0;
			if (!(obj != null))
			{
				continue;
			}
			gripData2 = gripData;
			obj = gripData2.vrrig_0.mainSkin;
			if (obj != null)
			{
				gripData2 = gripData;
				Renderer renderer = gripData2.vrrig_0.mainSkin;
				Material material = renderer.material;
				gripData2 = gripData;
				material.shader = gripData2.shader_0;
				gripData2 = gripData;
				renderer = gripData2.vrrig_0.mainSkin;
				obj = renderer.material;
				if (obj.name.Contains("gorilla_body"))
				{
					gripData2 = gripData;
					renderer = gripData2.vrrig_0.mainSkin;
					Material material2 = renderer.material;
					gripData2 = gripData;
					material2.color = gripData2.vrrig_0.playerColor;
				}
			}
		}
		list_0.Clear();
	}

	private void OnDisable()
	{
		method_1();
	}

	private void OnDestroy()
	{
		method_1();
	}
}
