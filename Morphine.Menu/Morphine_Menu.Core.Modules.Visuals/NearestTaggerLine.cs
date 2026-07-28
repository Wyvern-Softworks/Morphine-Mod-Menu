using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Visuals;

[Mod("Nearest Tagger Line", "Visuals", "Line to closest infected player.", false, 17, ModType.Toggle, false)]
internal class NearestTaggerLine : MonoBehaviour
{
	private LineRenderer lineRenderer_0;

	private void OnEnable()
	{
		string text = "NearestTaggerLine";
		GameObject gameObject = new GameObject(text);
		lineRenderer_0 = gameObject.AddComponent<LineRenderer>();
		lineRenderer_0.startWidth = 0.015f;
		lineRenderer_0.endWidth = 0.015f;
		lineRenderer_0.positionCount = 2;
		lineRenderer_0.useWorldSpace = true;
		LineRenderer lineRenderer = lineRenderer_0;
		text = "GUI/Text Shader";
		Material material = new Material(Shader.Find(text));
		Renderer renderer = lineRenderer;
		renderer.material = material;
		lineRenderer_0.startColor = new Color(1f, 0.3f, 0f, 0.8f);
		lineRenderer_0.endColor = new Color(1f, 0.3f, 0f, 0.8f);
		renderer = lineRenderer_0;
		renderer.enabled = false;
	}

	private void Update()
	{
		Object obj;
		if (PhotonNetwork.InRoom)
		{
			obj = lineRenderer_0;
			if (!(obj == null))
			{
				Vector3 position = GorillaTagger.Instance.rightHandTransform.position;
				Player localPlayer = PhotonNetwork.LocalPlayer;
				float num = float.MaxValue;
				object obj2 = null;
				Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
				foreach (Player player in playerListOthers)
				{
					if (!GameUtilities.CanPlayerTag(player, localPlayer))
					{
						continue;
					}
					VRRig vRRigFor = MatBridge.GetVRRigFor(player);
					obj = vRRigFor;
					if (!(obj == null) && !vRRigFor.isOfflineVRRig)
					{
						Component component = vRRigFor;
						float num2 = Vector3.Distance(position, component.transform.position);
						if (!(num2 >= num))
						{
							num = num2;
							obj2 = vRRigFor;
						}
					}
				}
				obj = (Object)obj2;
				if (obj != null)
				{
					LineRenderer lineRenderer = lineRenderer_0;
					bool flag = true;
					Renderer renderer = lineRenderer;
					renderer.enabled = flag;
					lineRenderer_0.SetPosition(0, position);
					LineRenderer lineRenderer2 = lineRenderer_0;
					Component component = (Component)obj2;
					lineRenderer2.SetPosition(1, component.transform.position);
				}
				else
				{
					LineRenderer lineRenderer3 = lineRenderer_0;
					bool flag = false;
					Renderer renderer = lineRenderer3;
					renderer.enabled = flag;
				}
				return;
			}
		}
		obj = lineRenderer_0;
		if (obj != null)
		{
			LineRenderer lineRenderer4 = lineRenderer_0;
			bool flag = false;
			Renderer renderer = lineRenderer4;
			renderer.enabled = flag;
		}
	}

	private void method_0()
	{
		Object obj = lineRenderer_0;
		if (obj != null)
		{
			obj = ((Component)lineRenderer_0).gameObject;
			Object.Destroy(obj);
		}
		lineRenderer_0 = null;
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
