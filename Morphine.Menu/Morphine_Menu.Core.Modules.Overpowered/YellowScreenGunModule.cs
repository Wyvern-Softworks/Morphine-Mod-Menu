using System.Linq;
using System.Reflection;
using ExitGames.Client.Photon;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Yellow Screen Gun", "Overpowered", "Gives target a yellow screen. [BE INFRONT OF THEM]", false, 13, ModType.Toggle, false)]
internal class YellowScreenGunModule : MonoBehaviour
{
	private static string string_0;

	private Player player_0;

	private GameObject gameObject_0;

	private float float_0;

	private float float_1;

	private static object[] object_0;

	private static object[] object_1;

	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			method_4();
			return;
		}
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("YellowScreenGun", bool_7: true, 1f, bool_8: true);
		GunUtilities.GunResult gunResult2 = gunResult;
		if (!gunResult2.IsActive)
		{
			method_3();
			return;
		}
		gunResult2 = gunResult;
		if (gunResult2.IsShooting)
		{
			gunResult2 = gunResult;
			if (gunResult2.Target != null && !(Time.time <= float_0 + 1f))
			{
				float_0 = Time.time;
				Player player = player_0;
				gunResult2 = gunResult;
				if (player == gunResult2.Target)
				{
					YellowScreenGunModule yellowScreenGunModule = this;
					yellowScreenGunModule.player_0 = null;
				}
				else
				{
					gunResult2 = gunResult;
					player_0 = gunResult2.Target;
				}
			}
		}
		if (player_0 != null)
		{
			Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
			if (!Enumerable.Contains<Player>(value: player_0, source: playerListOthers))
			{
				YellowScreenGunModule yellowScreenGunModule = this;
				yellowScreenGunModule.player_0 = null;
			}
		}
		if (player_0 != null)
		{
			method_2();
			method_0();
		}
		else
		{
			method_3();
		}
	}

	private void method_0()
	{
		Color32 dYNgetPercentNegativePattern = default(Color32);
		if (player_0 == null || !(Time.time >= float_1 + 0.8f))
		{
			return;
		}
		VRRig vRRigFor = MatBridge.GetVRRigFor(player_0);
		if (!(vRRigFor == null))
		{
			object obj = GorillaTagger.Instance.rightHandTransform.position;
			Vector3 position = ((Component)GorillaTagger.Instance.offlineVRRig).transform.position;
			Vector3 b = (Vector3)obj;
			Vector3 a = position;
			if (Vector3.Distance(a, b) <= 4f)
			{
				float_1 = Time.time;
				Vector3 vector = vRRigFor.headMesh.transform.position + new Vector3(0f, 0.1f, 0f);
				b = (Vector3)obj;
				a = vector;
				object obj2 = (a - b).normalized * 50f;
				dYNgetPercentNegativePattern = new Color32(byte.MaxValue, byte.MaxValue, 0, byte.MaxValue);
				GorillaTagger.Instance.offlineVRRig.RightThrowableProjectileIndex = 12;
				object_0[0] = (Vector3)obj;
				object_0[1] = (Vector3)obj2;
				object_0[2] = 2;
				object_0[3] = method_1();
				object_0[4] = true;
				object_0[5] = dYNgetPercentNegativePattern.r;
				object_0[6] = dYNgetPercentNegativePattern.g;
				object_0[7] = dYNgetPercentNegativePattern.b;
				object_0[8] = dYNgetPercentNegativePattern.a;
				object_1[0] = NetworkSystem.Instance.ServerTimestamp;
				object_1[1] = (byte)0;
				object_1[2] = object_0;
				RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
				raiseEventOptions.TargetActors = new int[1] { player_0.ActorNumber };
				object[] array = object_1;
				SendOptions sendUnreliable = SendOptions.SendUnreliable;
				RaiseEventOptions raiseEventOptions2 = raiseEventOptions;
				object eventContent = array;
				PhotonNetwork.RaiseEvent(3, eventContent, raiseEventOptions2, sendUnreliable);
				GameUtilities.FlushOutgoingCommands();
			}
		}
	}

	private int method_1()
	{
		try
		{
			FieldInfo field = typeof(VRRig).GetField("projectileCount", BindingFlags.Instance | BindingFlags.NonPublic);
			if (field != null)
			{
				int num = (int)field.GetValue(GorillaTagger.Instance.offlineVRRig);
				field.SetValue(GorillaTagger.Instance.offlineVRRig, num + 1);
				return num + 1;
			}
		}
		catch
		{
		}
		return Random.Range(1, 9999);
	}

	private void method_2()
	{
		if (player_0 == null)
		{
			return;
		}
		VRRig vRRigFor = MatBridge.GetVRRigFor(player_0);
		Object obj = vRRigFor;
		if (!(obj == null))
		{
			obj = gameObject_0;
			if (obj == null)
			{
				gameObject_0 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				gameObject_0.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
				obj = gameObject_0.GetComponent<Collider>();
				Object.Destroy(obj);
				gameObject_0.GetComponent<Renderer>().material = new Material(Shader.Find("GUI/Text Shader"));
				gameObject_0.GetComponent<Renderer>().material.color = Color.yellow;
			}
			gameObject_0.transform.position = ((Component)vRRigFor).transform.position + Vector3.up * 0.3f;
		}
	}

	private void method_3()
	{
		Object obj = gameObject_0;
		if (obj != null)
		{
			obj = gameObject_0;
			Object.Destroy(obj);
			gameObject_0 = null;
		}
	}

	private void method_4()
	{
		player_0 = null;
		method_3();
		GunUtilities.ReleaseGun("YellowScreenGun");
	}

	private void OnDisable()
	{
		method_4();
	}

	private void OnDestroy()
	{
		method_4();
	}

	static YellowScreenGunModule()
	{
		char[] array;
		char[] value = (array = new char[15]);
		array[0] = 'Y';
		array[1] = 'e';
		array[2] = 'l';
		array[3] = 'l';
		array[4] = 'o';
		array[5] = 'w';
		array[6] = 'S';
		array[7] = 'c';
		array[8] = 'r';
		array[9] = 'e';
		array[10] = 'e';
		array[11] = 'n';
		array[12] = 'G';
		array[13] = 'u';
		array[14] = 'n';
		string_0 = new string(value);
		object_0 = new object[9];
		object_1 = new object[3];
	}
}
