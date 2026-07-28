using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx;
using GorillaLocomotion;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

namespace Morphine_Menu.Core.Utilities;

internal static class GunUtilities
{
	public enum TracerStyle
	{
		Straight,
		Wavy,
		Wiggle,
		Tether,
		Zigzag,
		Off
	}

	public struct GunResult(GameObject pointer, RaycastHit hit, bool shooting, bool canFire, Player target, bool active, Player lockedTarget, Player[] lockedTargets)
	{
		public GameObject Pointer = pointer;

		public RaycastHit Hit = hit;

		public bool IsShooting = shooting;

		public bool CanFire = canFire;

		public Player Target = target;

		public bool IsActive = active;

		public Player LockedTarget = lockedTarget;

		public Player[] LockedTargets = lockedTargets;
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003Ec_0 = new _003C_003Ec();

		internal bool method_0(Player player_0)
		{
			return !((IEnumerable<Player>)player_0).Contains<Player>(player_0);
		}

		internal bool method_1(Player player_0)
		{
			return !PhotonNetwork.PlayerListOthers.Contains<Player>(player_0);
		}
	}

	private static GameObject gameObject_0;

	private static GameObject gameObject_1;

	private static LineRenderer lineRenderer_0;

	private static GameObject gameObject_2;

	private static Vector3[] vector3_0;

	private static Vector3[] vector3_1;

	private static float float_0 = 0f;

	private static bool bool_0 = false;

	private static Dictionary<string, float> dictionary_0 = new Dictionary<string, float>();

	private static Dictionary<string, float> dictionary_1 = new Dictionary<string, float>();

	private static Dictionary<string, Player> dictionary_2 = new Dictionary<string, Player>();

	private static Dictionary<string, HashSet<Player>> dictionary_3 = new Dictionary<string, HashSet<Player>>();

	private static Dictionary<string, List<GameObject>> dictionary_4 = new Dictionary<string, List<GameObject>>();

	private static bool bool_1 = false;

	private static HashSet<string> hashSet_0 = new HashSet<string>();

	private static TracerStyle tracerStyle_0 = TracerStyle.Straight;

	internal static Color color_0 = new Color(0.35f, 0.01f, 0.41f, 1f);

	internal static Color color_1 = new Color(0.7f, 0.01f, 0.82f, 1f);

	private static Color color_2 = new Color(0.6f, 0f, 1f, 1f);

	private static bool bool_2 = true;

	private static bool bool_3 = true;

	internal static bool bool_4 = false;

	internal static bool bool_5 = false;

	private static float float_1 = 0f;

	public static int int_0 = LayerMask.NameToLayer("TransparentFX");

	public static int int_1 = LayerMask.NameToLayer("Ignore Raycast");

	public static int int_2 = LayerMask.NameToLayer("Zone");

	public static int int_3 = LayerMask.NameToLayer("Gorilla Trigger");

	public static int int_4 = LayerMask.NameToLayer("Gorilla Boundary");

	public static int int_5 = LayerMask.NameToLayer("GorillaCosmetics");

	public static int int_6 = LayerMask.NameToLayer("GorillaParticle");

	public static TracerStyle CurrentTracer
	{
		get
		{
			return tracerStyle_0;
		}
		set
		{
			tracerStyle_0 = value;
		}
	}

	public static Color ColorIdle
	{
		get
		{
			return color_0;
		}
		set
		{
			color_0 = value;
		}
	}

	public static Color ColorShooting
	{
		get
		{
			return color_1;
		}
		set
		{
			color_1 = value;
		}
	}

	public static Color ColorLocked
	{
		get
		{
			return color_2;
		}
		set
		{
			color_2 = value;
		}
	}

	public static bool TracerEnabled
	{
		get
		{
			return bool_2;
		}
		set
		{
			bool_2 = value;
		}
	}

	public static bool PointerEnabled
	{
		get
		{
			return bool_3;
		}
		set
		{
			bool_3 = value;
		}
	}

	public static bool SoundEnabled
	{
		get
		{
			return bool_4;
		}
		set
		{
			bool_4 = value;
		}
	}

	public static bool IsRainbow
	{
		get
		{
			return bool_5;
		}
		set
		{
			bool_5 = value;
		}
	}

	private static void smethod_0()
	{
		UnityEngine.Object obj = gameObject_0;
		if (!(obj != null))
		{
			gameObject_0 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			gameObject_0.transform.localScale = Vector3.one * 0.1f;
			obj = gameObject_0.GetComponent<SphereCollider>();
			UnityEngine.Object.Destroy(obj);
			Renderer component = gameObject_0.GetComponent<Renderer>();
			component.material = new Material(Shader.Find("GUI/Text Shader"));
			component.material.color = color_0;
		}
	}

	private static void smethod_1()
	{
		UnityEngine.Object obj = gameObject_0;
		if (obj != null)
		{
			gameObject_0.SetActive(value: false);
		}
		obj = gameObject_1;
		if (obj != null)
		{
			gameObject_1.SetActive(value: false);
		}
	}

	private static Player GetPlayerFromCollider(Collider collider_0)
	{
		try
		{
			VRRig componentInParent = ((Component)collider_0).GetComponentInParent<VRRig>();
			UnityEngine.Object obj = null;
			UnityEngine.Object obj2 = componentInParent;
			if (obj2 == obj)
			{
				return null;
			}
			FieldInfo field = typeof(VRRig).GetField("photonView", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				PhotonView photonView = field.GetValue(componentInParent) as PhotonView;
				obj = null;
				obj2 = photonView;
				if (obj2 != obj && photonView.Owner != null && photonView.Owner != PhotonNetwork.LocalPlayer)
				{
					return photonView.Owner;
				}
			}
			Player[] playerList = PhotonNetwork.PlayerList;
			foreach (Player player in playerList)
			{
				if (player != PhotonNetwork.LocalPlayer)
				{
					VRRig vRRig = GetRig(player);
					obj = componentInParent;
					obj2 = vRRig;
					if (obj2 == obj)
					{
						return player;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static void DrawZigzagTracer(Vector3 vector3_2, Vector3 vector3_3)
	{
		lineRenderer_0.positionCount = 11;
		Vector3 vector = vector3_2;
		Vector3 vector2 = vector3_3;
		Vector3 normalized = (vector2 - vector).normalized;
		vector = Vector3.up;
		vector2 = normalized;
		Vector3 normalized2 = Vector3.Cross(vector2, vector).normalized;
		if (!(normalized2.magnitude >= 0.1f))
		{
			vector = Vector3.right;
			vector2 = normalized;
			normalized2 = Vector3.Cross(vector2, vector).normalized;
		}
		LineRenderer lineRenderer = lineRenderer_0;
		Vector3 position = vector3_2;
		int index = 0;
		LineRenderer lineRenderer2 = lineRenderer;
		lineRenderer2.SetPosition(index, position);
		for (int i = 1; i < 10; i++)
		{
			float num = (float)i / 10f;
			vector = vector3_3;
			vector2 = vector3_2;
			Vector3 vector3 = Vector3.Lerp(vector2, vector, num);
			float num2 = ((i % 2 == 0) ? 0.04f : (-0.04f));
			float num3 = Mathf.Sin(num * Mathf.PI);
			Vector3 vector4 = vector3 + normalized2 * num2 * num3;
			LineRenderer lineRenderer3 = lineRenderer_0;
			int num4 = i;
			position = vector4;
			index = num4;
			lineRenderer2 = lineRenderer3;
			lineRenderer2.SetPosition(index, position);
		}
		LineRenderer lineRenderer4 = lineRenderer_0;
		position = vector3_3;
		index = 10;
		lineRenderer2 = lineRenderer4;
		lineRenderer2.SetPosition(index, position);
	}

	private static void DestroyVisuals()
	{
		UnityEngine.Object obj = gameObject_0;
		if (obj != null)
		{
			obj = gameObject_0;
			UnityEngine.Object.Destroy(obj);
			gameObject_0 = null;
		}
		obj = lineRenderer_0;
		if (obj != null)
		{
			obj = lineRenderer_0;
			UnityEngine.Object.Destroy(obj);
			lineRenderer_0 = null;
		}
		obj = gameObject_1;
		if (obj != null)
		{
			obj = gameObject_1;
			UnityEngine.Object.Destroy(obj);
			gameObject_1 = null;
		}
		obj = gameObject_2;
		if (obj != null)
		{
			obj = gameObject_2;
			UnityEngine.Object.Destroy(obj);
			gameObject_2 = null;
		}
		foreach (List<GameObject> value in dictionary_4.Values)
		{
			foreach (GameObject item in value)
			{
				obj = item;
				if (obj != null)
				{
					obj = item;
					UnityEngine.Object.Destroy(obj);
				}
			}
			value.Clear();
		}
		dictionary_4.Clear();
		bool_0 = false;
		bool_1 = false;
	}

	private static void UpdateTracer(Vector3 vector3_2, Vector3 vector3_3, bool bool_7)
	{
		bool flag = bool_7;
		if (lineRenderer_0 == null)
		{
			return;
		}
		bool flag2 = bool_2 && tracerStyle_0 != TracerStyle.Off;
		gameObject_1.SetActive(flag2);
		if (flag2)
		{
			Color color = (flag ? color_1 : color_0);
			LineRenderer lineRenderer = lineRenderer_0;
			Color startColor = color;
			LineRenderer lineRenderer2 = lineRenderer;
			lineRenderer2.startColor = startColor;
			LineRenderer lineRenderer3 = lineRenderer_0;
			startColor = color;
			lineRenderer2 = lineRenderer3;
			lineRenderer2.endColor = startColor;
			switch (tracerStyle_0)
			{
			case TracerStyle.Straight:
			{
				Vector3 vector3_4 = vector3_3;
				Vector3 vector3_5 = vector3_2;
				DrawStraightTracer(vector3_5, vector3_4);
				break;
			}
			case TracerStyle.Wavy:
			{
				Vector3 vector3_4 = vector3_3;
				Vector3 vector3_5 = vector3_2;
				DrawWavyTracer(vector3_5, vector3_4);
				break;
			}
			case TracerStyle.Wiggle:
			{
				Vector3 vector3_4 = vector3_3;
				Vector3 vector3_5 = vector3_2;
				DrawWiggleTracer(vector3_5, vector3_4);
				break;
			}
			case TracerStyle.Tether:
			{
				Vector3 vector3_4 = vector3_3;
				Vector3 vector3_5 = vector3_2;
				DrawTetherTracer(vector3_5, vector3_4);
				break;
			}
			case TracerStyle.Zigzag:
			{
				Vector3 vector3_4 = vector3_3;
				Vector3 vector3_5 = vector3_2;
				DrawZigzagTracer(vector3_5, vector3_4);
				break;
			}
			}
		}
	}

	public static void RecordShot(string string_0)
	{
		dictionary_0[string_0] = Time.time;
	}

	private static Vector3 GetGunOrigin()
	{
		Transform rightHandTransform = GorillaTagger.Instance.rightHandTransform;
		GTPlayer instance = GTPlayer.Instance;
		return rightHandTransform.position + rightHandTransform.rotation * (instance.RightHand.handOffset * instance.scale);
	}

	public static bool HasActiveGuns()
	{
		return hashSet_0.Count > 0;
	}

	private static void EnsureTracer()
	{
		if (!(gameObject_1 != null))
		{
			gameObject_1 = new GameObject("GunTracer");
			lineRenderer_0 = gameObject_1.AddComponent<LineRenderer>();
			lineRenderer_0.startWidth = 0.01f;
			lineRenderer_0.endWidth = 0.01f;
			lineRenderer_0.useWorldSpace = true;
			LineRenderer lineRenderer = lineRenderer_0;
			Material material = new Material(Shader.Find("GUI/Text Shader"));
			((Renderer)lineRenderer).material = material;
			vector3_0 = new Vector3[20];
			vector3_1 = new Vector3[20];
			bool_1 = false;
		}
	}

	private static void UpdateLockedTargetMarkers(string string_0)
	{
		if (!dictionary_3.ContainsKey(string_0) || !dictionary_4.ContainsKey(string_0))
		{
			return;
		}
		HashSet<Player> hashSet = dictionary_3[string_0];
		List<GameObject> list = dictionary_4[string_0];
		while (list.Count < hashSet.Count)
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			gameObject.transform.localScale = Vector3.one * 0.15f;
			UnityEngine.Object obj = gameObject.GetComponent<SphereCollider>();
			UnityEngine.Object.Destroy(obj);
			Renderer component = gameObject.GetComponent<Renderer>();
			component.material = new Material(Shader.Find("GUI/Text Shader"));
			component.material.color = color_2;
			list.Add(gameObject);
		}
		for (int i = 0; i < list.Count; i++)
		{
			UnityEngine.Object obj = list[i];
			if (obj == null)
			{
				continue;
			}
			if (i < hashSet.Count)
			{
				VRRig vRRig = GetRig(hashSet.ElementAt(i));
				obj = vRRig;
				if (obj != null)
				{
					list[i].SetActive(value: true);
					list[i].transform.position = ((Component)vRRig).transform.position + Vector3.up * 0.3f;
					list[i].GetComponent<Renderer>().material.color = color_2;
				}
				else
				{
					list[i].SetActive(value: false);
				}
			}
			else
			{
				list[i].SetActive(value: false);
			}
		}
	}

	private static void UpdateLockedTargetMarker(Player player_0)
	{
		if (player_0 == null)
		{
			HideLockedTargetMarker();
			return;
		}
		VRRig vRRig = GetRig(player_0);
		UnityEngine.Object obj = vRRig;
		if (obj == null)
		{
			HideLockedTargetMarker();
			return;
		}
		obj = gameObject_2;
		if (obj == null)
		{
			gameObject_2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			gameObject_2.transform.localScale = Vector3.one * 0.15f;
			obj = gameObject_2.GetComponent<SphereCollider>();
			UnityEngine.Object.Destroy(obj);
			Renderer component = gameObject_2.GetComponent<Renderer>();
			component.material = new Material(Shader.Find("GUI/Text Shader"));
			component.material.color = color_2;
		}
		gameObject_2.SetActive(value: true);
		gameObject_2.transform.position = ((Component)vRRig).transform.position + Vector3.up * 0.3f;
		gameObject_2.GetComponent<Renderer>().material.color = color_2;
	}

	private static bool IsCooldownReady(string string_0, float float_5)
	{
		if (float_5 <= 0f)
		{
			return true;
		}
		float num = (dictionary_0.ContainsKey(string_0) ? dictionary_0[string_0] : 0f);
		return Time.time - num >= float_5;
	}

	public static void ReleaseGun(string string_0)
	{
		HashSet<string> hashSet = hashSet_0;
		string item = string_0;
		hashSet.Remove(item);
		Dictionary<string, float> dictionary = dictionary_0;
		item = string_0;
		Dictionary<string, float> dictionary2 = dictionary;
		dictionary2.Remove(item);
		Dictionary<string, float> dictionary3 = dictionary_1;
		item = string_0;
		dictionary2 = dictionary3;
		dictionary2.Remove(item);
		Dictionary<string, Player> dictionary4 = dictionary_2;
		item = string_0;
		dictionary4.Remove(item);
		Dictionary<string, List<GameObject>> dictionary5 = dictionary_4;
		item = string_0;
		Dictionary<string, List<GameObject>> dictionary6 = dictionary5;
		if (dictionary6.ContainsKey(item))
		{
			Dictionary<string, List<GameObject>> dictionary7 = dictionary_4;
			item = string_0;
			dictionary6 = dictionary7;
			foreach (GameObject item2 in dictionary6[item])
			{
				UnityEngine.Object obj = item2;
				if (obj != null)
				{
					obj = item2;
					UnityEngine.Object.Destroy(obj);
				}
			}
			Dictionary<string, List<GameObject>> dictionary8 = dictionary_4;
			item = string_0;
			dictionary6 = dictionary8;
			dictionary6[item].Clear();
			Dictionary<string, List<GameObject>> dictionary9 = dictionary_4;
			item = string_0;
			dictionary6 = dictionary9;
			dictionary6.Remove(item);
		}
		Dictionary<string, HashSet<Player>> dictionary10 = dictionary_3;
		item = string_0;
		dictionary10.Remove(item);
		if (hashSet_0.Count == 0)
		{
			DestroyVisuals();
		}
	}

	private static GunResult ProcessVrGun(string string_0, bool bool_7, float float_5, bool bool_8, bool bool_9)
	{
		Player[] array2;
		if (!dictionary_3.ContainsKey(string_0))
		{
			Player[] array = new Player[0];
			array2 = array;
			if (!dictionary_2.ContainsKey(string_0))
			{
				goto IL_00b1;
			}
		}
		else
		{
			Player[] array3 = dictionary_3[string_0].ToArray();
			array2 = array3;
			if (!dictionary_2.ContainsKey(string_0))
			{
				goto IL_00b1;
			}
		}
		Player player = dictionary_2[string_0];
		Player player2 = player;
		if (!ControllerInputPoller.instance.rightGrab)
		{
			goto IL_0103;
		}
		goto IL_01d6;
		IL_0175:
		bool canFire;
		if (array2.Length != 0)
		{
			canFire = IsCooldownReady(string_0, float_5);
			return new GunResult(null, default(RaycastHit), shooting: false, canFire, null, active: false, player2, array2);
		}
		canFire = false;
		return new GunResult(null, default(RaycastHit), shooting: false, canFire, null, active: false, player2, array2);
		IL_0103:
		smethod_1();
		if (bool_9)
		{
			UpdateLockedTargetMarkers(string_0);
		}
		else
		{
			if (!(player2 != null && bool_8))
			{
				HideLockedTargetMarker();
				if (!bool_9)
				{
					goto IL_0155;
				}
				goto IL_0175;
			}
			UpdateLockedTargetMarker(player2);
		}
		if (!bool_9)
		{
			goto IL_0155;
		}
		goto IL_0175;
		IL_0155:
		canFire = false;
		return new GunResult(null, default(RaycastHit), shooting: false, canFire, null, active: false, player2, array2);
		IL_00b1:
		player2 = null;
		if (!ControllerInputPoller.instance.rightGrab)
		{
			goto IL_0103;
		}
		goto IL_01d6;
		IL_01d6:
		smethod_0();
		EnsureTracer();
		Vector3 vector = GetGunOrigin();
		Transform rightHandTransform = GorillaTagger.Instance.rightHandTransform;
		Vector3 a = -rightHandTransform.up;
		Vector3 forward = rightHandTransform.forward;
		Vector3 direction = Vector3.Lerp(a, forward, 0.5f);
		Physics.Raycast(vector, direction, out var hitInfo, 512f, GetGunRaycastLayerMask());
		bool flag = ControllerInputPoller.TriggerFloat(XRNode.RightHand) > 0.5f;
		Player player3 = null;
		Player player4 = player3;
		if (bool_7 && hitInfo.collider != null)
		{
			player3 = GetPlayerFromCollider(hitInfo.collider);
			player4 = player3;
		}
		if (!bool_9)
		{
			if (!bool_8)
			{
				HideLockedTargetMarker();
			}
			else
			{
				if (flag && !bool_0 && player4 != null && CanToggleLock(string_0))
				{
					if (player2 != null && player2 == player4)
					{
						dictionary_2[string_0] = null;
						Player player5 = null;
						player2 = player5;
					}
					else
					{
						dictionary_2[string_0] = player4;
						Player player5 = player4;
						player2 = player5;
					}
				}
				if (player2 != null && !PhotonNetwork.PlayerListOthers.Contains(player2))
				{
					dictionary_2[string_0] = null;
					Player player5 = null;
					player2 = player5;
				}
				UpdateLockedTargetMarker(player2);
			}
		}
		else
		{
			if (flag && !bool_0 && player4 != null && CanToggleLock(string_0))
			{
				HashSet<Player> hashSet = dictionary_3[string_0];
				if (hashSet.Contains(player4))
				{
					hashSet.Remove(player4);
				}
				else
				{
					hashSet.Add(player4);
				}
			}
			dictionary_3[string_0].RemoveWhere(_003C_003Ec._003C_003Ec_0.method_0);
			array2 = dictionary_3[string_0].ToArray();
			UpdateLockedTargetMarkers(string_0);
			HideLockedTargetMarker();
		}
		Vector3 point = hitInfo.point;
		Vector3 vector2 = point;
		if (player4 != null)
		{
			VRRig vRRig = GetRig(player4);
			if (vRRig != null)
			{
				point = vRRig.transform.position;
				vector2 = point;
			}
		}
		smethod_27(vector2, flag);
		UpdateTracer(vector, vector2, flag);
		smethod_26(flag);
		bool canFire2;
		if (!bool_9)
		{
			bool flag2 = IsCooldownReady(string_0, float_5);
			canFire2 = flag2;
			bool_0 = flag;
			return new GunResult(gameObject_0, hitInfo, flag, canFire2, player4, active: true, player2, array2);
		}
		if (array2.Length != 0)
		{
			bool flag3 = IsCooldownReady(string_0, float_5);
			canFire2 = flag3;
			bool_0 = flag;
			return new GunResult(gameObject_0, hitInfo, flag, canFire2, player4, active: true, player2, array2);
		}
		canFire2 = false;
		bool_0 = flag;
		return new GunResult(gameObject_0, hitInfo, flag, canFire2, player4, active: true, player2, array2);
	}

	private static void DrawTetherTracer(Vector3 vector3_2, Vector3 vector3_3)
	{
		object obj = vector3_3;
		object obj2 = vector3_2;
		lineRenderer_0.positionCount = 20;
		if (!bool_1)
		{
			for (int i = 0; i < 20; i++)
			{
				float num = (float)i / 19f;
				Vector3[] array = vector3_0;
				int num2 = i;
				float t = num;
				Vector3 b = (Vector3)obj;
				Vector3 a = (Vector3)obj2;
				array[num2] = Vector3.Lerp(a, b, t);
				vector3_1[i] = Vector3.zero;
			}
			bool_1 = true;
		}
		Vector3[] array2 = vector3_0;
		Vector3 vector = (Vector3)obj2;
		int num3 = 0;
		Vector3[] array3 = array2;
		array3[num3] = vector;
		Vector3[] array4 = vector3_0;
		vector = (Vector3)obj;
		num3 = 19;
		array3 = array4;
		array3[num3] = vector;
		vector3_1[0] = Vector3.zero;
		vector3_1[19] = Vector3.zero;
		for (int j = 1; j < 19; j++)
		{
			float num4 = (float)j / 19f;
			float t = num4;
			Vector3 b = (Vector3)obj;
			Vector3 a = (Vector3)obj2;
			Vector3 vector2 = Vector3.Lerp(a, b, t);
			Vector3 vector3 = vector3_0[j - 1] - vector3_0[j];
			Vector3 vector4 = vector3_0[j + 1] - vector3_0[j];
			Vector3 vector5 = vector2 - vector3_0[j];
			vector3_1[j] += vector3.normalized * vector3.magnitude * 20f * Time.deltaTime;
			vector3_1[j] += vector4.normalized * vector4.magnitude * 20f * Time.deltaTime;
			ref Vector3 reference = ref vector3_1[j];
			Vector3 vector6 = reference;
			a = vector5;
			reference = vector6 + a * 8f * Time.deltaTime;
			vector3_1[j] *= 1f - 5f * Time.deltaTime;
			if (!(vector3_1[j].magnitude <= 12f))
			{
				vector3_1[j] = vector3_1[j].normalized * 12f;
			}
			vector3_0[j] += vector3_1[j] * Time.deltaTime;
		}
		for (int k = 0; k < 20; k++)
		{
			lineRenderer_0.SetPosition(k, vector3_0[k]);
		}
	}

	private static void HideLockedTargetMarker()
	{
		if (gameObject_2 != null)
		{
			gameObject_2.SetActive(value: false);
		}
	}

	private static void smethod_26(bool bool_7)
	{
		bool flag = bool_7;
		if (bool_4 && flag && !bool_0)
		{
			try
			{
				GorillaTagger.Instance.offlineVRRig.PlayHandTapLocal(66, isLeftHand: false, 0.5f);
			}
			catch
			{
			}
		}
	}

	private static void smethod_27(Vector3 vector3_2, bool bool_7)
	{
		bool flag = bool_7;
		if (!(gameObject_0 == null))
		{
			gameObject_0.SetActive(bool_3);
			if (bool_3)
			{
				gameObject_0.transform.position = vector3_2;
				gameObject_0.GetComponent<Renderer>().material.color = (flag ? color_1 : color_0);
			}
		}
	}

	private static void DrawWavyTracer(Vector3 vector3_2, Vector3 vector3_3)
	{
		float_0 += Time.deltaTime * 8f;
		lineRenderer_0.positionCount = 20;
		Vector3 vector = vector3_2;
		Vector3 vector2 = vector3_3;
		Vector3 vector3 = vector2 - vector;
		Vector3 normalized = Vector3.Cross(vector3.normalized, Vector3.up).normalized;
		if (!(normalized.magnitude >= 0.1f))
		{
			normalized = Vector3.Cross(vector3.normalized, Vector3.right).normalized;
		}
		for (int i = 0; i < 20; i++)
		{
			float num = (float)i / 19f;
			vector = vector3_3;
			vector2 = vector3_2;
			Vector3 vector4 = Vector3.Lerp(vector2, vector, num);
			float num2 = Mathf.Sin(float_0 + num * 12f) * 0.03f;
			num2 *= Mathf.Sin(num * Mathf.PI);
			Vector3 vector5 = normalized * num2;
			LineRenderer lineRenderer = lineRenderer_0;
			int index = i;
			vector = vector5;
			vector2 = vector4;
			lineRenderer.SetPosition(index, vector2 + vector);
		}
	}

	private static void DrawStraightTracer(Vector3 vector3_2, Vector3 vector3_3)
	{
		lineRenderer_0.positionCount = 2;
		LineRenderer lineRenderer = lineRenderer_0;
		Vector3 position = vector3_2;
		int index = 0;
		LineRenderer lineRenderer2 = lineRenderer;
		lineRenderer2.SetPosition(index, position);
		LineRenderer lineRenderer3 = lineRenderer_0;
		position = vector3_3;
		index = 1;
		lineRenderer2 = lineRenderer3;
		lineRenderer2.SetPosition(index, position);
	}

	private static VRRig GetRig(Player player_0)
	{
		try
		{
			return GorillaGameManager.StaticFindRigForPlayer(player_0);
		}
		catch
		{
			return null;
		}
	}

	public static int GetGunRaycastLayerMask()
	{
		return ~((1 << int_0) | (1 << int_1) | (1 << int_2) | (1 << int_3) | (1 << int_4) | (1 << int_5) | (1 << int_6));
	}

	private static GunResult ProcessDesktopGun(string string_0, bool bool_7, float float_5, bool bool_8, bool bool_9)
	{
		bool flag = bool_9;
		bool flag2 = bool_8;
		bool flag3 = bool_7;
		RaycastHit categoryMembershipEntryFieldIdCMSSCHEMAVERSION = default(RaycastHit);
		RaycastHit categoryMembershipEntryFieldIdCMSSCHEMAVERSION2 = default(RaycastHit);
		RaycastHit raycastHit = categoryMembershipEntryFieldIdCMSSCHEMAVERSION;
		RaycastHit hitInfo = categoryMembershipEntryFieldIdCMSSCHEMAVERSION2;
		Player[] array;
		if (!dictionary_3.ContainsKey(string_0))
		{
			array = new Player[0];
		}
		else
		{
			IEnumerable<Player> source = dictionary_3[string_0];
			array = source.ToArray();
		}
		Player[] array2 = array;
		object obj;
		Camera camera;
		GameObject gameObject;
		UnityEngine.Object obj2;
		if (dictionary_2.ContainsKey(string_0))
		{
			obj = dictionary_2[string_0];
			smethod_0();
			EnsureTracer();
			camera = Camera.main;
			gameObject = GameObject.Find("Shoulder Camera");
			obj2 = gameObject;
			if (obj2 != null)
			{
				goto IL_00ef;
			}
		}
		else
		{
			obj = null;
			smethod_0();
			EnsureTracer();
			camera = Camera.main;
			gameObject = GameObject.Find("Shoulder Camera");
			obj2 = gameObject;
			if (obj2 != null)
			{
				goto IL_00ef;
			}
		}
		goto IL_00f8;
		IL_00ef:
		camera = gameObject.GetComponent<Camera>();
		goto IL_00f8;
		IL_00f8:
		obj2 = camera;
		Player[] lockedTargets;
		Player lockedTarget;
		bool active;
		Player target;
		bool canFire;
		bool shooting;
		RaycastHit hit;
		GameObject pointer;
		if (obj2 == null)
		{
			smethod_1();
			if (flag)
			{
				UpdateLockedTargetMarkers(string_0);
			}
			int num = ((flag && array2.Length != 0 && IsCooldownReady(string_0, float_5)) ? 1 : 0);
			object obj3 = obj;
			lockedTargets = array2;
			lockedTarget = (Player)obj3;
			active = false;
			target = null;
			canFire = (byte)num != 0;
			shooting = false;
			hit = raycastHit;
			pointer = null;
			return new GunResult(pointer, hit, shooting, canFire, target, active, lockedTarget, lockedTargets);
		}
		Physics.Raycast(camera.ScreenPointToRay(UnityInput.Current.mousePosition), out hitInfo, 512f, GetGunRaycastLayerMask());
		int isPressed = (Mouse.current.leftButton.isPressed ? 1 : 0);
		Player player = null;
		if (flag3)
		{
			obj2 = hitInfo.collider;
			if (obj2 != null)
			{
				player = GetPlayerFromCollider(hitInfo.collider);
			}
		}
		if (flag)
		{
			if (isPressed != 0 && !bool_0 && player != null && CanToggleLock(string_0))
			{
				HashSet<Player> hashSet = dictionary_3[string_0];
				if (hashSet.Contains(player))
				{
					hashSet.Remove(player);
				}
				else
				{
					hashSet.Add(player);
				}
			}
			dictionary_3[string_0].RemoveWhere(_003C_003Ec._003C_003Ec_0.method_1);
			IEnumerable<Player> source = dictionary_3[string_0];
			array2 = source.ToArray();
			UpdateLockedTargetMarkers(string_0);
			HideLockedTargetMarker();
		}
		else if (flag2)
		{
			if (isPressed != 0 && !bool_0 && player != null && CanToggleLock(string_0))
			{
				if (obj != null && obj == player)
				{
					Dictionary<string, Player> dictionary = dictionary_2;
					string key = string_0;
					Dictionary<string, Player> dictionary2 = dictionary;
					dictionary2[key] = null;
					obj = null;
				}
				else
				{
					dictionary_2[string_0] = player;
					obj = player;
				}
			}
			if (obj != null)
			{
				Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
				Player value = (Player)obj;
				IEnumerable<Player> source = playerListOthers;
				if (!source.Contains(value))
				{
					Dictionary<string, Player> dictionary3 = dictionary_2;
					string key = string_0;
					Dictionary<string, Player> dictionary2 = dictionary3;
					dictionary2[key] = null;
					obj = null;
				}
			}
			UpdateLockedTargetMarker((Player)obj);
		}
		else
		{
			HideLockedTargetMarker();
		}
		Vector3 vector = GetGunOrigin();
		Vector3 vector2 = hitInfo.point;
		if (player != null)
		{
			VRRig vRRig = GetRig(player);
			obj2 = vRRig;
			if (obj2 != null)
			{
				vector2 = ((Component)vRRig).transform.position;
			}
		}
		Vector3 vector3_ = vector2;
		smethod_27(vector3_, (byte)isPressed != 0);
		Vector3 vector3 = vector2;
		shooting = (byte)isPressed != 0;
		Vector3 vector3_2 = vector3;
		vector3_ = vector;
		UpdateTracer(vector3_, vector3_2, shooting);
		smethod_26((byte)isPressed != 0);
		int num2 = ((flag ? (array2.Length != 0 && IsCooldownReady(string_0, float_5)) : IsCooldownReady(string_0, float_5)) ? 1 : 0);
		bool_0 = (byte)isPressed != 0;
		GameObject gameObject2 = gameObject_0;
		RaycastHit raycastHit2 = hitInfo;
		Player player2 = player;
		object obj4 = obj;
		lockedTargets = array2;
		lockedTarget = (Player)obj4;
		active = true;
		target = player2;
		canFire = (byte)num2 != 0;
		shooting = (byte)isPressed != 0;
		hit = raycastHit2;
		pointer = gameObject2;
		return new GunResult(pointer, hit, shooting, canFire, target, active, lockedTarget, lockedTargets);
	}

	public static void ClearLockedTarget(string string_0)
	{
		if (dictionary_2.ContainsKey(string_0))
		{
			dictionary_2[string_0] = null;
		}
	}

	private static bool CanToggleLock(string string_0)
	{
		float num = (dictionary_1.ContainsKey(string_0) ? dictionary_1[string_0] : 0f);
		if (Time.time - num >= 0.5f)
		{
			dictionary_1[string_0] = Time.time;
			return true;
		}
		return false;
	}

	public static void UpdateRainbowColors()
	{
		if (bool_5)
		{
			float_1 += Time.deltaTime * 0.5f;
			if (!(float_1 <= 1f))
			{
				float_1 = 0f;
			}
			color_0 = Color.HSVToRGB(float_1, 0.6f, 0.5f);
			color_1 = Color.HSVToRGB(float_1, 0.8f, 0.9f);
			color_2 = Color.HSVToRGB(float_1, 0.9f, 1f);
		}
	}

	private static void DrawWiggleTracer(Vector3 vector3_2, Vector3 vector3_3)
	{
		object obj = vector3_2;
		lineRenderer_0.positionCount = 20;
		if (!bool_1)
		{
			for (int i = 0; i < 20; i++)
			{
				float num = (float)i / 19f;
				Vector3[] array = vector3_0;
				int num2 = i;
				float t = num;
				Vector3 b = vector3_3;
				Vector3 a = (Vector3)obj;
				array[num2] = Vector3.Lerp(a, b, t);
				vector3_1[i] = Vector3.zero;
			}
			bool_1 = true;
		}
		vector3_0[0] = (Vector3)obj;
		vector3_1[0] = Vector3.zero;
		for (int j = 1; j < 20; j++)
		{
			float num3 = (float)j / 19f;
			float t = num3;
			Vector3 b = vector3_3;
			Vector3 a = (Vector3)obj;
			Vector3 vector = Vector3.Lerp(a, b, t);
			Vector3 vector2 = vector3_0[j - 1] - vector3_0[j];
			Vector3 vector3 = vector - vector3_0[j];
			float num4 = 10f * (1f + num3);
			vector3_1[j] += vector2.normalized * vector2.magnitude * 25f * Time.deltaTime;
			ref Vector3 reference = ref vector3_1[j];
			Vector3 vector4 = reference;
			a = vector3;
			reference = vector4 + a * num4 * Time.deltaTime;
			vector3_1[j] *= 1f - 6f * Time.deltaTime;
			if (!(vector3_1[j].magnitude <= 15f))
			{
				vector3_1[j] = vector3_1[j].normalized * 15f;
			}
			vector3_0[j] += vector3_1[j] * Time.deltaTime;
		}
		for (int k = 0; k < 20; k++)
		{
			lineRenderer_0.SetPosition(k, vector3_0[k]);
		}
	}

	public static void ClearLockedTargets(string string_0)
	{
		Dictionary<string, HashSet<Player>> dictionary = dictionary_3;
		string key = string_0;
		Dictionary<string, HashSet<Player>> dictionary2 = dictionary;
		if (dictionary2.ContainsKey(key))
		{
			Dictionary<string, HashSet<Player>> dictionary3 = dictionary_3;
			key = string_0;
			dictionary2 = dictionary3;
			dictionary2[key].Clear();
		}
		Dictionary<string, List<GameObject>> dictionary4 = dictionary_4;
		key = string_0;
		Dictionary<string, List<GameObject>> dictionary5 = dictionary4;
		if (!dictionary5.ContainsKey(key))
		{
			return;
		}
		Dictionary<string, List<GameObject>> dictionary6 = dictionary_4;
		key = string_0;
		dictionary5 = dictionary6;
		foreach (GameObject item in dictionary5[key])
		{
			UnityEngine.Object obj = item;
			if (obj != null)
			{
				obj = item;
				UnityEngine.Object.Destroy(obj);
			}
		}
		Dictionary<string, List<GameObject>> dictionary7 = dictionary_4;
		key = string_0;
		dictionary5 = dictionary7;
		dictionary5[key].Clear();
	}

	public static GunResult ProcessGunInput(string string_0, bool bool_7 = true, float float_5 = 0f, bool bool_8 = false, bool bool_9 = false)
	{
		bool bool_10 = bool_9;
		if (!hashSet_0.Contains(string_0))
		{
			hashSet_0.Add(string_0);
		}
		if (!dictionary_0.ContainsKey(string_0))
		{
			dictionary_0[string_0] = 0f;
		}
		if (!dictionary_1.ContainsKey(string_0))
		{
			dictionary_1[string_0] = 0f;
		}
		if (!dictionary_2.ContainsKey(string_0))
		{
			dictionary_2[string_0] = null;
		}
		if (!dictionary_3.ContainsKey(string_0))
		{
			dictionary_3[string_0] = new HashSet<Player>();
		}
		if (!dictionary_4.ContainsKey(string_0))
		{
			dictionary_4[string_0] = new List<GameObject>();
		}
		if (XRSettings.isDeviceActive)
		{
			return ProcessVrGun(string_0, bool_7, float_5, bool_8, bool_10);
		}
		return ProcessDesktopGun(string_0, bool_7, float_5, bool_8, bool_10);
	}

	public static Player GetLockedTarget(string string_0)
	{
		if (dictionary_2.ContainsKey(string_0))
		{
			return dictionary_2[string_0];
		}
		return null;
	}
}
