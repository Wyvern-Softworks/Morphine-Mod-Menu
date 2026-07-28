using System.Collections.Generic;
using System.Linq;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Visuals;

[Mod("Velocity Arrows", "Visuals", "Shows movement direction arrows on players.", false, 12, ModType.Toggle, false)]
internal class VelocityArrows : MonoBehaviour
{
	private struct ArrowData(Player player, string userId, LineRenderer line, Vector3 prevPos)
	{
		public Player player_0 = player;

		public string string_0 = userId;

		public LineRenderer lineRenderer_0 = line;

		public Vector3 vector3_0 = prevPos;
	}

	private static List<ArrowData> list_0 = new List<ArrowData>();

	private void Update()
	{
		object obj = default(Color);
		ArrowData arrowData = default(ArrowData);
		_ = (Color)obj;
		if (!PhotonNetwork.InRoom)
		{
			method_0();
			return;
		}
		Component component = GorillaTagger.Instance.offlineVRRig;
		Vector3 position = component.transform.position;
		for (int num = list_0.Count - 1; num >= 0; num--)
		{
			ArrowData arrowData2 = list_0[num];
			ArrowData arrowData3 = arrowData2;
			Object obj2 = arrowData3.lineRenderer_0;
			if (!(obj2 == null))
			{
				arrowData3 = arrowData2;
				if (arrowData3.player_0 != null)
				{
					Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
					arrowData3 = arrowData2;
					if (Enumerable.Contains<Player>(value: arrowData3.player_0, source: playerListOthers))
					{
						continue;
					}
				}
			}
			arrowData3 = arrowData2;
			obj2 = arrowData3.lineRenderer_0;
			if (obj2 != null)
			{
				arrowData3 = arrowData2;
				component = arrowData3.lineRenderer_0;
				obj2 = component.gameObject;
				Object.Destroy(obj2);
			}
			list_0.RemoveAt(num);
		}
		Player[] playerListOthers2 = PhotonNetwork.PlayerListOthers;
		foreach (Player player in playerListOthers2)
		{
			VRRig vRRigFor = MatBridge.GetVRRigFor(player);
			Object obj2 = vRRigFor;
			if (obj2 == null || vRRigFor.isOfflineVRRig)
			{
				continue;
			}
			int num2 = -1;
			for (int j = 0; j < list_0.Count; j++)
			{
				if (list_0[j].string_0 == player.UserId)
				{
					arrowData = list_0[j];
					num2 = j;
					break;
				}
			}
			component = vRRigFor;
			Vector3 position2 = component.transform.position;
			if (num2 == -1)
			{
				string userId = player.UserId;
				string text = "VelArrow_";
				LineRenderer lineRenderer = new GameObject(text + userId).AddComponent<LineRenderer>();
				lineRenderer.startWidth = 0.02f;
				lineRenderer.endWidth = 0.005f;
				lineRenderer.positionCount = 2;
				lineRenderer.useWorldSpace = true;
				text = "GUI/Text Shader";
				Material material = new Material(Shader.Find(text));
				Renderer renderer = lineRenderer;
				renderer.material = material;
				string userId2 = player.UserId;
				Player player2 = player;
				arrowData = new ArrowData(player2, userId2, lineRenderer, position2);
				list_0.Add(arrowData);
				continue;
			}
			Vector3 vector3_ = arrowData.vector3_0;
			Vector3 vector = position2;
			Vector3 vector2 = (vector - vector3_) / Time.deltaTime;
			float magnitude = vector2.magnitude;
			if (!(magnitude <= 0.1f))
			{
				Vector3 normalized = vector2.normalized;
				float num3 = magnitude * 0.5f;
				vector = normalized;
				vector3_ = vector * num3;
				vector = position2;
				Vector3 vector3 = vector + vector3_;
				vector3_ = position2;
				vector = position;
				vector3_ = (vector - vector3_).normalized;
				vector = normalized;
				Color color = ((Vector3.Dot(vector, vector3_) > 0f) ? new Color(0f, 1f, 0f, 0.8f) : new Color(1f, 0f, 0f, 0.8f));
				arrowData.lineRenderer_0.startColor = color;
				arrowData.lineRenderer_0.endColor = color;
				LineRenderer lineRenderer_ = arrowData.lineRenderer_0;
				Vector3 position3 = position2;
				int index = 0;
				LineRenderer lineRenderer2 = lineRenderer_;
				lineRenderer2.SetPosition(index, position3);
				LineRenderer lineRenderer_2 = arrowData.lineRenderer_0;
				position3 = vector3;
				index = 1;
				lineRenderer2 = lineRenderer_2;
				lineRenderer2.SetPosition(index, position3);
				LineRenderer lineRenderer_3 = arrowData.lineRenderer_0;
				bool flag = true;
				Renderer renderer = lineRenderer_3;
				renderer.enabled = flag;
			}
			else
			{
				LineRenderer lineRenderer_4 = arrowData.lineRenderer_0;
				bool flag = false;
				Renderer renderer = lineRenderer_4;
				renderer.enabled = flag;
			}
			vector = position2;
			arrowData.vector3_0 = vector;
			list_0[num2] = arrowData;
		}
	}

	private void method_0()
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			Object obj = list_0[i].lineRenderer_0;
			if (obj != null)
			{
				obj = ((Component)list_0[i].lineRenderer_0).gameObject;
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
