using Morphine_Menu.Core.Attributes;
using UnityEngine;
using UnityEngine.XR;

namespace Morphine_Menu.Core.Modules.Movement;

[Mod("NoClip", "Movement", "Left trigger to phase through walls.", false, 5, ModType.Toggle, false)]
internal class NoClipModule : MonoBehaviour
{
	private bool bool_0;

	private bool bool_1;

	private void OnEnable()
	{
		bool_1 = !XRSettings.isDeviceActive;
		if (bool_1 && !bool_0)
		{
			MeshCollider[] array = Resources.FindObjectsOfTypeAll<MeshCollider>();
			foreach (MeshCollider meshCollider in array)
			{
				Component component = meshCollider;
				Transform obj = component.transform;
				component = meshCollider;
				obj.localScale = component.transform.localScale / 10000f;
			}
			bool_0 = true;
		}
	}

	private void Update()
	{
		if (bool_1)
		{
			return;
		}
		if (!(ControllerInputPoller.TriggerFloat(XRNode.LeftHand) <= 0.4f))
		{
			if (!bool_0)
			{
				MeshCollider[] array = Resources.FindObjectsOfTypeAll<MeshCollider>();
				foreach (MeshCollider meshCollider in array)
				{
					Component component = meshCollider;
					Transform obj = component.transform;
					component = meshCollider;
					obj.localScale = component.transform.localScale / 10000f;
				}
				bool_0 = true;
			}
		}
		else if (bool_0)
		{
			MeshCollider[] array = Resources.FindObjectsOfTypeAll<MeshCollider>();
			foreach (MeshCollider meshCollider2 in array)
			{
				Component component = meshCollider2;
				Transform obj2 = component.transform;
				component = meshCollider2;
				obj2.localScale = component.transform.localScale * 10000f;
			}
			bool_0 = false;
		}
	}

	private void OnDisable()
	{
		method_0();
	}

	private void OnDestroy()
	{
		method_0();
	}

	private void method_0()
	{
		if (bool_0)
		{
			MeshCollider[] array = Resources.FindObjectsOfTypeAll<MeshCollider>();
			foreach (MeshCollider meshCollider in array)
			{
				Component component = meshCollider;
				Transform obj = component.transform;
				component = meshCollider;
				obj.localScale = component.transform.localScale * 10000f;
			}
			bool_0 = false;
		}
	}
}
