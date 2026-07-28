using System.Collections.Generic;
using GorillaLocomotion;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Settings;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Movement;

[Mod("Sticky Platforms", "Movement", "Stacked grip platforms", false, 2, ModType.Toggle, false)]
internal class StickyPlatformsModule : MonoBehaviour
{
	private static readonly Vector3 vector3_0 = new Vector3(0.00725f, 0.28f, 0.14f);

	private List<GameObject> list_0 = new List<GameObject>();

	private List<GameObject> list_1 = new List<GameObject>();

	private bool bool_0;

	private bool bool_1;

	private bool bool_2 = true;

	private bool bool_3 = true;

	private GameObject method_0(Vector3 vector3_1, Quaternion quaternion_0)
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

	private void method_1(List<GameObject> list_2)
	{
		List<GameObject> list = list_2;
		foreach (GameObject item in list)
		{
			Object obj = item;
			if (obj != null)
			{
				obj = item;
				Object.Destroy(obj);
			}
		}
		list = list_2;
		list.Clear();
	}

	private void method_2(bool bool_7, bool bool_8, ref bool bool_9, ref bool bool_10, List<GameObject> list_2)
	{
		(Vector3, Quaternion) tuple2;
		Transform transform;
		int num;
		if (bool_7 && !bool_9 && list_2.Count == 0)
		{
			if (!bool_8)
			{
				(Vector3, Quaternion) tuple = method_4();
				tuple2 = tuple;
				if (!bool_8)
				{
					goto IL_00b5;
				}
			}
			else
			{
				tuple2 = method_5();
				if (!bool_8)
				{
					goto IL_00b5;
				}
			}
			Transform leftHandTransform = GorillaTagger.Instance.leftHandTransform;
			transform = leftHandTransform;
			num = 0;
			goto IL_014d;
		}
		if (!bool_7 && !bool_10 && list_2.Count > 0)
		{
			method_1(list_2);
			bool_9 = false;
			bool_10 = true;
		}
		return;
		IL_00b5:
		Transform rightHandTransform = GorillaTagger.Instance.rightHandTransform;
		transform = rightHandTransform;
		num = 0;
		goto IL_014d;
		IL_014d:
		if (num < 20)
		{
			do
			{
				float y = -0.1f + (float)num * 0.01f;
				Vector3 vector3_ = tuple2.Item1 + new Vector3(0f, y, 0f);
				GameObject item = method_0(vector3_, transform.rotation);
				list_2.Add(item);
				num++;
			}
			while (num < 20);
		}
		bool_9 = true;
		bool_10 = false;
	}

	private void method_3()
	{
		method_1(list_0);
		method_1(list_1);
		bool_0 = false;
		bool_1 = false;
		bool_2 = true;
		bool_3 = true;
	}

	private void Update()
	{
		method_2(ControllerInputPoller.instance.leftGrab, bool_8: true, ref bool_0, ref bool_2, list_0);
		method_2(ControllerInputPoller.instance.rightGrab, bool_8: false, ref bool_1, ref bool_3, list_1);
		method_6();
	}

	private void OnDisable()
	{
		method_3();
	}

	private (Vector3 position, Quaternion rotation) method_4()
	{
		Transform rightHandTransform = GorillaTagger.Instance.rightHandTransform;
		GTPlayer instance = GTPlayer.Instance;
		Quaternion item = rightHandTransform.rotation * instance.RightHand.handRotOffset;
		return (position: rightHandTransform.position + rightHandTransform.rotation * (instance.RightHand.handOffset * instance.scale), rotation: item);
	}

	private (Vector3 position, Quaternion rotation) method_5()
	{
		Transform leftHandTransform = GorillaTagger.Instance.leftHandTransform;
		GTPlayer instance = GTPlayer.Instance;
		Quaternion item = leftHandTransform.rotation * instance.LeftHand.handRotOffset;
		return (position: leftHandTransform.position + leftHandTransform.rotation * (instance.LeftHand.handOffset * instance.scale), rotation: item);
	}

	private void OnDestroy()
	{
		method_3();
	}

	private void method_6()
	{
		StickyPlatformsModule stickyPlatformsModule = this;
		foreach (GameObject item in stickyPlatformsModule.list_0)
		{
			Object obj = item;
			if (obj != null)
			{
				item.GetComponent<Renderer>().material.color = PlatformColorPurpleModule.CurrentColor;
			}
		}
		stickyPlatformsModule = this;
		foreach (GameObject item2 in stickyPlatformsModule.list_1)
		{
			Object obj = item2;
			if (obj != null)
			{
				item2.GetComponent<Renderer>().material.color = PlatformColorPurpleModule.CurrentColor;
			}
		}
	}
}
