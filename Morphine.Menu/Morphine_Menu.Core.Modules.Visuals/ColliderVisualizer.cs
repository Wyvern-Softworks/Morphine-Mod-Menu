using System.Collections.Generic;
using GorillaLocomotion;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Visuals;

internal class ColliderVisualizer : MonoBehaviour
{
	private float float_0 = 50f;

	private float float_1;

	private List<GameObject> list_0 = new List<GameObject>();

	private Material material_0;

	private Material material_1;

	private Material material_2;

	private Material material_3;

	private Material material_4;

	private bool bool_0 = true;

	private void Update()
	{
		float_1 -= Time.deltaTime;
		if (float_1 <= 0f)
		{
			float_1 = (bool_0 ? 0.1f : 3f);
			bool_0 = false;
			method_0();
		}
	}

	private void method_0()
	{
		ColliderVisualizer colliderVisualizer = this;
		Object obj;
		foreach (GameObject item in colliderVisualizer.list_0)
		{
			obj = item;
			if (obj != null)
			{
				obj = item;
				Object.Destroy(obj);
			}
		}
		colliderVisualizer = this;
		colliderVisualizer.list_0.Clear();
		colliderVisualizer = this;
		obj = colliderVisualizer.material_0;
		if (obj == null)
		{
			string text = "GUI/Text Shader";
			Shader shader = Shader.Find(text);
			Material material = new Material(shader)
			{
				color = new Color(1f, 0f, 0f, 0.25f)
			};
			ColliderVisualizer colliderVisualizer2 = this;
			colliderVisualizer2.material_0 = material;
			material = new Material(shader)
			{
				color = new Color(1f, 0f, 1f, 0.4f)
			};
			colliderVisualizer2 = this;
			colliderVisualizer2.material_1 = material;
			material = new Material(shader)
			{
				color = new Color(0f, 1f, 0f, 0.3f)
			};
			colliderVisualizer2 = this;
			colliderVisualizer2.material_2 = material;
			material = new Material(shader)
			{
				color = new Color(0f, 0.5f, 1f, 0.12f)
			};
			colliderVisualizer2 = this;
			colliderVisualizer2.material_3 = material;
			material = new Material(shader)
			{
				color = new Color(1f, 0.5f, 0f, 0.35f)
			};
			colliderVisualizer2 = this;
			colliderVisualizer2.material_4 = material;
		}
		Component component = GorillaTagger.Instance.headCollider;
		Vector3 position = component.transform.position;
		colliderVisualizer = this;
		Collider[] array = Physics.OverlapSphere(position, colliderVisualizer.float_0, -1, QueryTriggerInteraction.Collide);
		foreach (Collider collider in array)
		{
			obj = collider;
			if (obj == null)
			{
				continue;
			}
			component = collider;
			obj = component.GetComponentInParent<VRRig>();
			if (obj != null)
			{
				continue;
			}
			component = collider;
			obj = component.GetComponentInParent<GTPlayer>();
			if (obj != null)
			{
				continue;
			}
			component = collider;
			obj = component.GetComponentInParent<GorillaTagger>();
			if (obj != null)
			{
				continue;
			}
			component = collider;
			obj = component.GetComponent<GorillaTriggerBox>();
			int num;
			if (!(obj != null))
			{
				component = collider;
				obj = component.GetComponentInParent<GorillaTriggerBox>();
				num = ((obj != null) ? 1 : 0);
			}
			else
			{
				num = 1;
			}
			int num2 = num;
			component = collider;
			obj = component.GetComponent<GorillaQuitBox>();
			int num3;
			if (!(obj != null))
			{
				component = collider;
				obj = component.GetComponentInParent<GorillaQuitBox>();
				num3 = ((obj != null) ? 1 : 0);
			}
			else
			{
				num3 = 1;
			}
			int num4 = num3;
			component = collider;
			obj = component.GetComponent<GorillaFriendCollider>();
			int num5;
			if (!(obj != null))
			{
				component = collider;
				obj = component.GetComponentInParent<GorillaFriendCollider>();
				num5 = ((obj != null) ? 1 : 0);
			}
			else
			{
				num5 = 1;
			}
			int num6 = num5;
			component = collider;
			Renderer component2 = component.GetComponent<Renderer>();
			obj = component2;
			if (obj == null)
			{
				component = collider;
				component2 = component.GetComponentInParent<Renderer>();
			}
			Material material2;
			string text;
			if (num4 != 0)
			{
				colliderVisualizer = this;
				material2 = colliderVisualizer.material_1;
			}
			else if (num6 != 0)
			{
				colliderVisualizer = this;
				material2 = colliderVisualizer.material_4;
			}
			else if (num2 != 0)
			{
				colliderVisualizer = this;
				material2 = colliderVisualizer.material_2;
			}
			else if (collider.isTrigger)
			{
				colliderVisualizer = this;
				material2 = colliderVisualizer.material_2;
			}
			else
			{
				component = collider;
				string text2 = LayerMask.LayerToName(component.gameObject.layer);
				string value = "Boundary";
				text = text2;
				if (!text.Contains(value))
				{
					value = "boundary";
					text = text2;
					if (!text.Contains(value))
					{
						value = "Trigger";
						text = text2;
						if (!text.Contains(value))
						{
							value = "trigger";
							text = text2;
							if (!text.Contains(value))
							{
								colliderVisualizer = this;
								material2 = colliderVisualizer.material_3;
								goto IL_04ce;
							}
						}
					}
				}
				colliderVisualizer = this;
				material2 = colliderVisualizer.material_0;
			}
			goto IL_04ce;
			IL_04ce:
			GameObject gameObject = null;
			if (collider is BoxCollider boxCollider)
			{
				Material material_ = material2;
				BoxCollider boxCollider_ = boxCollider;
				colliderVisualizer = this;
				gameObject = colliderVisualizer.method_1(boxCollider_, material_);
			}
			else if (collider is MeshCollider meshCollider)
			{
				Material material_ = material2;
				MeshCollider meshCollider_ = meshCollider;
				colliderVisualizer = this;
				gameObject = colliderVisualizer.method_2(meshCollider_, material_);
			}
			else if (collider is SphereCollider sphereCollider)
			{
				Material material_ = material2;
				SphereCollider sphereCollider_ = sphereCollider;
				colliderVisualizer = this;
				gameObject = colliderVisualizer.method_3(sphereCollider_, material_);
			}
			else if (collider is CapsuleCollider capsuleCollider)
			{
				Material material_ = material2;
				CapsuleCollider capsuleCollider_ = capsuleCollider;
				colliderVisualizer = this;
				gameObject = colliderVisualizer.method_4(capsuleCollider_, material_);
			}
			obj = gameObject;
			if (!(obj != null) || (num4 | num2 | num6) == 0)
			{
				continue;
			}
			object obj2;
			if (num4 == 0)
			{
				if (num6 == 0)
				{
					component = collider;
					GorillaTriggerBox componentInParent = component.GetComponentInParent<GorillaTriggerBox>();
					obj2 = (((object)componentInParent == null) ? "TRIGGER" : (componentInParent.GetType().Name ?? "TRIGGER"));
				}
				else
				{
					obj2 = "ELEVATOR";
				}
			}
			else
			{
				obj2 = "QUIT";
			}
			object obj3 = obj2;
			object[] obj4 = new object[4] { obj3, null, null, null };
			component = collider;
			obj4[1] = component.transform.position;
			obj4[2] = collider.bounds.size;
			component = collider;
			obj = component.gameObject;
			obj4[3] = obj.name;
			object[] args = obj4;
			text = "[VIS] {0} at {1} size={2} obj={3}";
			Debug.LogError(string.Format(text, args));
		}
	}

	private GameObject method_1(BoxCollider boxCollider_0, Material material_5)
	{
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
		Object.Destroy(gameObject.GetComponent<Collider>());
		Transform obj = gameObject.transform;
		Component component = boxCollider_0;
		obj.position = component.transform.TransformPoint(boxCollider_0.center);
		Transform obj2 = gameObject.transform;
		component = boxCollider_0;
		obj2.rotation = component.transform.rotation;
		Transform obj3 = gameObject.transform;
		Vector3 size = boxCollider_0.size;
		component = boxCollider_0;
		obj3.localScale = Vector3.Scale(size, component.transform.lossyScale);
		gameObject.GetComponent<Renderer>().material = material_5;
		list_0.Add(gameObject);
		return gameObject;
	}

	private GameObject method_2(MeshCollider meshCollider_0, Material material_5)
	{
		if (meshCollider_0.sharedMesh == null)
		{
			return null;
		}
		GameObject gameObject = new GameObject("MeshVis");
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshFilter.mesh = meshCollider_0.sharedMesh;
		((Renderer)meshRenderer).material = material_5;
		Transform obj = gameObject.transform;
		Component component = meshCollider_0;
		obj.position = component.transform.position;
		Transform obj2 = gameObject.transform;
		component = meshCollider_0;
		obj2.rotation = component.transform.rotation;
		Transform obj3 = gameObject.transform;
		component = meshCollider_0;
		obj3.localScale = component.transform.lossyScale;
		list_0.Add(gameObject);
		return gameObject;
	}

	private GameObject method_3(SphereCollider sphereCollider_0, Material material_5)
	{
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
		Object.Destroy(gameObject.GetComponent<Collider>());
		Transform obj = gameObject.transform;
		Component component = sphereCollider_0;
		obj.position = component.transform.TransformPoint(sphereCollider_0.center);
		Transform obj2 = gameObject.transform;
		component = sphereCollider_0;
		obj2.rotation = component.transform.rotation;
		float radius = sphereCollider_0.radius;
		float[] array = new float[3];
		component = sphereCollider_0;
		array[0] = component.transform.lossyScale.x;
		component = sphereCollider_0;
		array[1] = component.transform.lossyScale.y;
		component = sphereCollider_0;
		array[2] = component.transform.lossyScale.z;
		float num = radius * Mathf.Max(array);
		gameObject.transform.localScale = Vector3.one * num * 2f;
		gameObject.GetComponent<Renderer>().material = material_5;
		list_0.Add(gameObject);
		return gameObject;
	}

	private GameObject method_4(CapsuleCollider capsuleCollider_0, Material material_5)
	{
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
		Object.Destroy(gameObject.GetComponent<Collider>());
		Transform obj = gameObject.transform;
		Component component = capsuleCollider_0;
		obj.position = component.transform.TransformPoint(capsuleCollider_0.center);
		Transform obj2 = gameObject.transform;
		component = capsuleCollider_0;
		obj2.rotation = component.transform.rotation;
		float num = capsuleCollider_0.radius * 2f;
		float height = capsuleCollider_0.height;
		gameObject.transform.localScale = new Vector3(num, height * 0.5f, num);
		gameObject.GetComponent<Renderer>().material = material_5;
		list_0.Add(gameObject);
		return gameObject;
	}

	private void OnDisable()
	{
		method_5();
	}

	private void OnDestroy()
	{
		method_5();
	}

	private void method_5()
	{
		ColliderVisualizer colliderVisualizer = this;
		foreach (GameObject item in colliderVisualizer.list_0)
		{
			Object obj = item;
			if (obj != null)
			{
				obj = item;
				Object.Destroy(obj);
			}
		}
		colliderVisualizer = this;
		colliderVisualizer.list_0.Clear();
	}
}
