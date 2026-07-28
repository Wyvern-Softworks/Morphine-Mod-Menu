using System.Collections.Generic;
using Morphine_Menu.Core.Attributes;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Visuals;

[Mod("Breadcrumbs", "Visuals", "Leaves visible trail markers.", false, 16, ModType.Toggle, false)]
internal class Breadcrumbs : MonoBehaviour
{
	private static List<GameObject> list_0 = new List<GameObject>();

	private Vector3 vector3_0;

	private void OnEnable()
	{
		if (GorillaTagger.Instance != null)
		{
			vector3_0 = ((Component)GorillaTagger.Instance.offlineVRRig).transform.position;
		}
	}

	private void Update()
	{
		Object obj = GorillaTagger.Instance;
		if (obj == null)
		{
			return;
		}
		Vector3 position = ((Component)GorillaTagger.Instance.offlineVRRig).transform.position;
		Vector3 b = vector3_0;
		Vector3 a = position;
		if (!(Vector3.Distance(a, b) >= 1f))
		{
			return;
		}
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
		Transform obj2 = gameObject.transform;
		b = position;
		obj2.position = b;
		gameObject.transform.localScale = Vector3.one * 0.05f;
		obj = gameObject.GetComponent<Collider>();
		Object.Destroy(obj);
		gameObject.GetComponent<Renderer>().material = new Material(Shader.Find("GUI/Text Shader"));
		gameObject.GetComponent<Renderer>().material.color = new Color(0.7f, 0.3f, 1f, 0.7f);
		list_0.Add(gameObject);
		a = position;
		vector3_0 = a;
		while (list_0.Count > 200)
		{
			obj = list_0[0];
			if (obj != null)
			{
				obj = list_0[0];
				Object.Destroy(obj);
			}
			list_0.RemoveAt(0);
		}
	}

	private void method_0()
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			Object obj = list_0[i];
			if (obj != null)
			{
				obj = list_0[i];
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
