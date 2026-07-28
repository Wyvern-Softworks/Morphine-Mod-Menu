using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Settings;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Movement;

[Mod("Platforms", "Movement", "Grip to spawn platforms", false, 1, ModType.Toggle, false)]
internal class PlatformsModule : MonoBehaviour
{
	private static readonly Vector3 vector3_0 = new Vector3(0.0125f, 0.28f, 0.19f);

	private GameObject gameObject_0;

	private GameObject gameObject_1;

	private bool bool_0;

	private bool bool_1;

	private bool bool_2 = true;

	private bool bool_3 = true;

	private void method_0(bool bool_4, Transform transform_0, ref GameObject gameObject_2, ref bool bool_5, ref bool bool_6)
	{
		if (bool_4 && !bool_5 && gameObject_2 == null)
		{
			gameObject_2 = method_2(transform_0.position, transform_0.rotation);
			bool_5 = true;
			bool_6 = false;
		}
		else if (!bool_4 && !bool_6 && gameObject_2 != null)
		{
			Object.Destroy(gameObject_2);
			gameObject_2 = null;
			bool_5 = false;
			bool_6 = true;
		}
	}

	private void Update()
	{
		method_0(ControllerInputPoller.instance.leftGrab, GorillaTagger.Instance.leftHandTransform, ref gameObject_0, ref bool_0, ref bool_2);
		method_0(ControllerInputPoller.instance.rightGrab, GorillaTagger.Instance.rightHandTransform, ref gameObject_1, ref bool_1, ref bool_3);
		method_3();
	}

	private void method_1()
	{
		Object obj = gameObject_0;
		if (obj != null)
		{
			obj = gameObject_0;
			Object.Destroy(obj);
			PlatformsModule platformsModule = this;
			platformsModule.gameObject_0 = null;
		}
		obj = gameObject_1;
		if (obj != null)
		{
			obj = gameObject_1;
			Object.Destroy(obj);
			PlatformsModule platformsModule = this;
			platformsModule.gameObject_1 = null;
		}
		bool_0 = false;
		bool_1 = false;
		bool_2 = true;
		bool_3 = true;
	}

	private void OnDestroy()
	{
		method_1();
	}

	private void OnDisable()
	{
		method_1();
	}

	private GameObject method_2(Vector3 vector3_1, Quaternion quaternion_0)
	{
		GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
		Transform transform = obj.transform;
		transform.position = vector3_1;
		transform = obj.transform;
		transform.rotation = quaternion_0;
		obj.transform.localScale = vector3_0;
		obj.GetComponent<Renderer>().material.color = PlatformColorPurpleModule.CurrentColor;
		return obj;
	}

	private void method_3()
	{
		Object obj = gameObject_0;
		if (obj != null)
		{
			gameObject_0.GetComponent<Renderer>().material.color = PlatformColorPurpleModule.CurrentColor;
		}
		obj = gameObject_1;
		if (obj != null)
		{
			gameObject_1.GetComponent<Renderer>().material.color = PlatformColorPurpleModule.CurrentColor;
		}
	}
}
