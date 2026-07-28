using System.Collections.Generic;
using System.Linq;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Visuals;

[Mod("Rainbow Tracers", "Visuals", "Color-cycling tracer lines to players.", false, 13, ModType.Toggle, false)]
internal class RainbowTracers : MonoBehaviour
{
	private struct TracerData(Player player, string userId, LineRenderer line)
	{
		public Player player_0 = player;

		public string string_0 = userId;

		public LineRenderer lineRenderer_0 = line;
	}

	private static List<TracerData> list_0 = new List<TracerData>();

	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			method_0();
			return;
		}
		Vector3 position = GorillaTagger.Instance.rightHandTransform.position;
		Color color = Color.HSVToRGB(Time.time % 1f, 1f, 1f);
		for (int num = list_0.Count - 1; num >= 0; num--)
		{
			TracerData tracerData = list_0[num];
			TracerData tracerData2 = tracerData;
			Object obj = tracerData2.lineRenderer_0;
			if (!(obj == null))
			{
				tracerData2 = tracerData;
				if (tracerData2.player_0 != null)
				{
					Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
					tracerData2 = tracerData;
					if (Enumerable.Contains<Player>(value: tracerData2.player_0, source: playerListOthers))
					{
						continue;
					}
				}
			}
			tracerData2 = tracerData;
			obj = tracerData2.lineRenderer_0;
			if (obj != null)
			{
				tracerData2 = tracerData;
				Component component = tracerData2.lineRenderer_0;
				obj = component.gameObject;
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
			LineRenderer lineRenderer = null;
			for (int j = 0; j < list_0.Count; j++)
			{
				if (list_0[j].string_0 == player.UserId)
				{
					lineRenderer = list_0[j].lineRenderer_0;
					break;
				}
			}
			obj = lineRenderer;
			if (obj == null)
			{
				string userId = player.UserId;
				string text = "RainbowTracer_";
				lineRenderer = new GameObject(text + userId).AddComponent<LineRenderer>();
				lineRenderer.startWidth = 0.01f;
				lineRenderer.endWidth = 0.01f;
				lineRenderer.positionCount = 2;
				lineRenderer.useWorldSpace = true;
				LineRenderer lineRenderer2 = lineRenderer;
				text = "GUI/Text Shader";
				Material material = new Material(Shader.Find(text));
				((Renderer)lineRenderer2).material = material;
				list_0.Add(new TracerData(player, player.UserId, lineRenderer));
			}
			LineRenderer lineRenderer3 = lineRenderer;
			Color startColor = color;
			LineRenderer lineRenderer4 = lineRenderer3;
			lineRenderer4.startColor = startColor;
			LineRenderer lineRenderer5 = lineRenderer;
			startColor = color;
			lineRenderer4 = lineRenderer5;
			lineRenderer4.endColor = startColor;
			lineRenderer4 = lineRenderer;
			lineRenderer4.SetPosition(0, position);
			LineRenderer lineRenderer6 = lineRenderer;
			Component component = vRRigFor;
			lineRenderer6.SetPosition(1, component.transform.position);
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
