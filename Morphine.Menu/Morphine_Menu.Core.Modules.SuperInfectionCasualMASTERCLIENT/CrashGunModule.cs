using System.Collections.Generic;
using System.Linq;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.SuperInfectionCasualMASTERCLIENT;

[Mod("Crash Gun", "Super Infection/Casual [MASTERCLIENT]", "Crashes target player.", false, 31, ModType.Toggle, false)]
internal class CrashGunModule : MonoBehaviour
{
	private Player player_0;

	private GameObject gameObject_0;

	private float float_0;

	private HashSet<Player> hashSet_0 = new HashSet<Player>();

	private void Update()
	{
		if (!PhotonNetwork.InRoom || !GameUtilities.IsSuperInfectionOrCasualRoom() || !PhotonNetwork.IsMasterClient)
		{
			method_3();
			return;
		}
		GameUtilities.InitializeGameEntityPrefabMap();
		GunUtilities.GunResult gunResult = GunUtilities.ProcessGunInput("CrashGun", bool_7: true, 1f, bool_8: true);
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
			if (gunResult2.Target != null && !(Time.time <= float_0 + 1f))
			{
				float_0 = Time.time;
				Player player = player_0;
				gunResult2 = gunResult;
				if (player == gunResult2.Target)
				{
					CrashGunModule crashGunModule = this;
					crashGunModule.player_0 = null;
				}
				else
				{
					HashSet<Player> hashSet = hashSet_0;
					gunResult2 = gunResult;
					if (!hashSet.Contains(gunResult2.Target))
					{
						gunResult2 = gunResult;
						player_0 = gunResult2.Target;
					}
				}
			}
		}
		if (player_0 != null)
		{
			Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
			if (!Enumerable.Contains<Player>(value: player_0, source: playerListOthers))
			{
				CrashGunModule crashGunModule = this;
				crashGunModule.player_0 = null;
			}
		}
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
		GameEntityCreateData gameEntityCreateData = default(GameEntityCreateData);
		Vector3 inlineVarCreateQualifiedName = default(Vector3);
		GameEntityCreateData item = gameEntityCreateData;
		if (player_0 == null)
		{
			return;
		}
		inlineVarCreateQualifiedName = new Vector3(-61.9586f, 230.2118f, -61.7674f);
		List<GameEntityCreateData> list = new List<GameEntityCreateData>();
		string[] string_ = GameUtilities.string_4;
		foreach (string key in string_)
		{
			if (GameUtilities.dictionary_2.ContainsKey(key))
			{
				int entityTypeId = GameUtilities.dictionary_2[key];
				for (int j = 0; j < 100; j++)
				{
					item.entityTypeId = entityTypeId;
					Vector3 position = inlineVarCreateQualifiedName;
					item.position = position;
					Quaternion rotation = Quaternion.LookRotation(Vector3.down);
					item.rotation = rotation;
					long createData = 0L;
					item.createData = createData;
					list.Add(item);
				}
			}
		}
		GameUtilities.CreateGameEntities(list, player_0, bool_5: true);
		hashSet_0.Add(player_0);
		player_0 = null;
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
		hashSet_0.Clear();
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
}
