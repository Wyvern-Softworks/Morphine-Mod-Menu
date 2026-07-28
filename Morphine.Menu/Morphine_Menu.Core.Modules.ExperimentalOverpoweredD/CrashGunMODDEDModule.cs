using System.Linq;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.ExperimentalOverpoweredD;

[Mod("Crash Gun [MODDED]", "Experimental Overpowered [D?]", "Crashes target.", false, 3, ModType.Toggle, false)]
internal class CrashGunMODDEDModule : MonoBehaviour
{
	private static string string_0;

	private Player player_0;

	private GameObject gameObject_0;

	private float float_0;

	private float float_1;

	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			method_3();
			return;
		}
		if (!((RoomInfo)PhotonNetwork.CurrentRoom).CustomProperties["gameMode"].ToString().ToLower().Contains("modded"))
		{
			method_3();
			return;
		}
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("CrashGun", bool_7: true, 0f, bool_8: true);
		GunUtilities.GunResult gunResult2 = gunResult;
		if (!gunResult2.IsActive)
		{
			method_2();
			return;
		}
		gunResult2 = gunResult;
		if (gunResult2.IsShooting)
		{
			gunResult2 = gunResult;
			if (gunResult2.Target != null && !(Time.time <= float_1 + 1f))
			{
				float_1 = Time.time;
				Player player = player_0;
				gunResult2 = gunResult;
				if (player == gunResult2.Target)
				{
					CrashGunMODDEDModule crashGunMODDEDModule = this;
					crashGunMODDEDModule.player_0 = null;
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
				CrashGunMODDEDModule crashGunMODDEDModule = this;
				crashGunMODDEDModule.player_0 = null;
			}
		}
		GameUtilities.BroadcastSplashEffect();
		if (player_0 != null)
		{
			method_1();
			method_0();
		}
		else
		{
			method_2();
		}
	}

	private void method_0()
	{
		if (player_0 != null && !(Time.time <= float_0 + 0.0001f))
		{
			float_0 = Time.time;
			PhotonNetwork.CurrentRoom.SetMasterClient(player_0);
			PhotonNetwork.CurrentRoom.SetMasterClient(PhotonNetwork.LocalPlayer);
		}
	}

	private void method_1()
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

	private void method_2()
	{
		Object obj = gameObject_0;
		if (obj != null)
		{
			obj = gameObject_0;
			Object.Destroy(obj);
			gameObject_0 = null;
		}
	}

	private void method_3()
	{
		player_0 = null;
		method_2();
		GunUtilities.ReleaseGun("CrashGun");
	}

	private void OnDisable()
	{
		method_3();
	}

	private void OnDestroy()
	{
		method_3();
	}

	static CrashGunMODDEDModule()
	{
		char[] array;
		char[] value = (array = new char[8]);
		array[0] = 'C';
		array[1] = 'r';
		array[2] = 'a';
		array[3] = 's';
		array[4] = 'h';
		array[5] = 'G';
		array[6] = 'u';
		array[7] = 'n';
		string_0 = new string(value);
	}
}
