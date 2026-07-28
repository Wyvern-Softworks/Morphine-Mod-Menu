using System;
using System.Collections.Generic;
using GorillaTagScripts;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Settings;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Safety;

[Mod("Anti Report", "Safety", "Disconnects if someone tries to report.", false, 1, ModType.Toggle, false)]
internal class AntiReportModule : MonoBehaviour
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003Ec_0 = new _003C_003Ec();

		internal bool method_0(Player player_0)
		{
			return Array.IndexOf<Player>((Player[])(object)player_0, player_0) < 0;
		}
	}

	public static float float_0 = 0.5f;

	public static bool bool_0 = false;

	public static int int_0 = 0;

	public static readonly string[] string_0 = new string[3] { "Disconnect", "Fling [GUARDIAN]", "Stutter" };

	private static readonly List<GameObject> list_0 = new List<GameObject>();

	private static readonly Dictionary<Vector3, GameObject> dictionary_0 = new Dictionary<Vector3, GameObject>();

	private static readonly HashSet<Vector3> hashSet_0 = new HashSet<Vector3>();

	private static GorillaScoreBoard[] gorillaScoreBoard_0 = null;

	private static bool bool_1 = false;

	private static Color color_0 = new Color(0f, 1f, 0f, 0.5f);

	private float float_1;

	private float float_2;

	private bool bool_2;

	private static float float_3 = -1f;

	public static HashSet<Player> hashSet_1 = new HashSet<Player>();

	private void Update()
	{
		AntiReportModule antiReportModule;
		if (!PhotonNetwork.InRoom)
		{
			antiReportModule = this;
			antiReportModule.method_2();
			bool_1 = false;
			gorillaScoreBoard_0 = null;
			return;
		}
		float time = Time.time;
		antiReportModule = this;
		if (!(time >= antiReportModule.float_1 + 0.05f))
		{
			return;
		}
		float time2 = Time.time;
		AntiReportModule antiReportModule2 = this;
		antiReportModule2.float_1 = time2;
		if (!bool_1)
		{
			gorillaScoreBoard_0 = UnityEngine.Object.FindObjectsByType<GorillaScoreBoard>(FindObjectsSortMode.None);
			bool_1 = true;
		}
		hashSet_0.Clear();
		List<Vector3> list = new List<Vector3>();
		List<GorillaPlayerScoreboardLine> allScoreboardLines = GorillaScoreboardTotalUpdater.allScoreboardLines;
		for (int i = 0; i < allScoreboardLines.Count; i++)
		{
			GorillaPlayerScoreboardLine gorillaPlayerScoreboardLine = allScoreboardLines[i];
			UnityEngine.Object obj = gorillaPlayerScoreboardLine;
			if (!(obj == null) && gorillaPlayerScoreboardLine.linePlayer != null && gorillaPlayerScoreboardLine.linePlayer.ActorNumber == PhotonNetwork.LocalPlayer.ActorNumber)
			{
				obj = gorillaPlayerScoreboardLine.reportButton;
				if (!(obj == null))
				{
					Vector3 position = ((Component)gorillaPlayerScoreboardLine.reportButton).transform.position;
					Vector3 vector3_ = position;
					antiReportModule = this;
					Vector3 vector = antiReportModule.method_0(vector3_);
					HashSet<Vector3> hashSet = hashSet_0;
					vector3_ = vector;
					hashSet.Add(vector3_);
					vector3_ = position;
					list.Add(vector3_);
				}
			}
		}
		if (string_0[int_0] == "Block [MASTER]" && PhotonNetwork.IsMasterClient)
		{
			float time3 = Time.time;
			antiReportModule = this;
			if (!(time3 <= antiReportModule.float_2 + 2f))
			{
				time2 = Time.time;
				antiReportModule2 = this;
				antiReportModule2.float_2 = time2;
				GameUtilities.BroadcastSplashEffect();
				for (int j = 0; j < list.Count; j++)
				{
					Vector3 vector2 = list[j];
					for (int k = -20; k <= 20; k++)
					{
						Vector3 vector3_ = new Vector3(0f, (float)k * 0.05f, 0f);
						Vector3 vector3 = vector2;
						Vector3 vector4 = vector3 + vector3_;
						Quaternion identity = Quaternion.identity;
						vector3 = vector4;
						GameUtilities.OutOfMapBlockHelper.QueueBlock(vector3, identity, -566818631, GameUtilities.OutOfMapBlockHelper.RenderMode.const_0);
					}
				}
				if (list.Count > 0)
				{
					GameUtilities.OutOfMapBlockHelper.FlushQueuedBlocksToPlayer();
				}
				bool flag = true;
				antiReportModule2 = this;
				antiReportModule2.bool_2 = flag;
			}
		}
		else
		{
			antiReportModule = this;
			if (antiReportModule.bool_2)
			{
				GameUtilities.OutOfMapBlockHelper.ResetBuilderState();
				bool flag = false;
				antiReportModule2 = this;
				antiReportModule2.bool_2 = flag;
			}
		}
		List<Vector3> list2 = new List<Vector3>();
		foreach (KeyValuePair<Vector3, GameObject> item in dictionary_0)
		{
			if (!hashSet_0.Contains(item.Key))
			{
				UnityEngine.Object obj = item.Value;
				if (obj != null)
				{
					obj = item.Value;
					UnityEngine.Object.Destroy(obj);
				}
				list2.Add(item.Key);
			}
		}
		for (int l = 0; l < list2.Count; l++)
		{
			List<GameObject> list3;
			while (true)
			{
				dictionary_0.Remove(list2[l]);
				list3 = list_0;
				if (dictionary_0.ContainsKey(list2[l]))
				{
					break;
				}
				list3.Remove(null);
				l++;
				if (l >= list2.Count)
				{
					goto end_IL_03aa;
				}
			}
			list3.Remove(dictionary_0[list2[l]]);
			continue;
			end_IL_03aa:
			break;
		}
		if (bool_0)
		{
			for (int m = 0; m < list.Count; m++)
			{
				Vector3 vector5 = list[m];
				Vector3 vector3_ = vector5;
				antiReportModule = this;
				Vector3 vector6 = antiReportModule.method_0(vector3_);
				Dictionary<Vector3, GameObject> dictionary = dictionary_0;
				vector3_ = vector6;
				Dictionary<Vector3, GameObject> dictionary2 = dictionary;
				if (!dictionary2.ContainsKey(vector3_))
				{
					antiReportModule = this;
					GameObject gameObject = antiReportModule.method_1();
					Dictionary<Vector3, GameObject> dictionary3 = dictionary_0;
					vector3_ = vector6;
					dictionary2 = dictionary3;
					dictionary2[vector3_] = gameObject;
					list_0.Add(gameObject);
				}
				Dictionary<Vector3, GameObject> dictionary4 = dictionary_0;
				vector3_ = vector6;
				dictionary2 = dictionary4;
				GameObject gameObject2 = dictionary2[vector3_];
				UnityEngine.Object obj = gameObject2;
				if (obj != null)
				{
					Transform obj2 = gameObject2.transform;
					vector3_ = vector5;
					obj2.position = vector3_;
					gameObject2.transform.localScale = Vector3.one * float_0 * 2f;
				}
			}
		}
		else
		{
			antiReportModule = this;
			antiReportModule.method_2();
		}
		IReadOnlyList<VRRig> activeRigs = VRRigCache.ActiveRigs;
		float num = 999999f;
		List<VRRig> list4 = new List<VRRig>();
		for (int n = 0; n < list.Count; n++)
		{
			Vector3 vector7 = list[n];
			for (int num2 = 0; num2 < ((IReadOnlyCollection<VRRig>)activeRigs).Count; num2++)
			{
				VRRig vRRig = activeRigs[num2];
				UnityEngine.Object obj = vRRig;
				if (!(obj == null) && !vRRig.isOfflineVRRig)
				{
					Vector3 position2 = vRRig.rightHandTransform.position;
					Vector3 vector3_ = vector7;
					Vector3 vector3 = position2;
					float num3 = Vector3.Distance(vector3, vector3_);
					Vector3 position3 = vRRig.leftHandTransform.position;
					vector3_ = vector7;
					vector3 = position3;
					float num4 = Vector3.Distance(vector3, vector3_);
					float num5 = ((num3 < num4) ? num3 : num4);
					if (!(num5 >= num))
					{
						num = num5;
					}
					if (!(num5 >= float_0) && !list4.Contains(vRRig))
					{
						list4.Add(vRRig);
					}
				}
			}
		}
		hashSet_1.RemoveWhere(_003C_003Ec._003C_003Ec_0.method_0);
		if (bool_0)
		{
			float num6 = 1f - (num - float_0) / 2f;
			if (!(num6 >= 0f))
			{
				num6 = 0f;
			}
			if (!(num6 <= 1f))
			{
				num6 = 1f;
			}
			color_0 = new Color(num6, 1f - num6, 0f, 0.4f);
			foreach (KeyValuePair<Vector3, GameObject> item2 in dictionary_0)
			{
				UnityEngine.Object obj = item2.Value;
				if (obj == null)
				{
					continue;
				}
				Renderer component = item2.Value.GetComponent<Renderer>();
				obj = component;
				if (obj != null)
				{
					obj = component.material;
					if (obj != null)
					{
						component.material.color = color_0;
					}
				}
			}
		}
		if (list4.Count > 0)
		{
			antiReportModule = this;
			antiReportModule.method_3(list4);
		}
	}

	private Vector3 method_0(Vector3 vector3_0)
	{
		Vector3 vector = vector3_0;
		float x = Mathf.Round(vector.x / 0.15f) * 0.15f;
		vector = vector3_0;
		float y = Mathf.Round(vector.y / 0.15f) * 0.15f;
		vector = vector3_0;
		float z = Mathf.Round(vector.z / 0.15f) * 0.15f;
		return new Vector3(x, y, z);
	}

	private GameObject method_1()
	{
		GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
		Collider component = obj.GetComponent<Collider>();
		UnityEngine.Object obj2 = component;
		if (obj2 != null)
		{
			obj2 = component;
			UnityEngine.Object.Destroy(obj2);
		}
		Material material = new Material(Shader.Find("GUI/Text Shader"))
		{
			color = color_0
		};
		Renderer component2 = obj.GetComponent<Renderer>();
		obj2 = component2;
		if (obj2 != null)
		{
			component2.material = material;
		}
		return obj;
	}

	private void method_2()
	{
		foreach (KeyValuePair<Vector3, GameObject> item in dictionary_0)
		{
			UnityEngine.Object obj = item.Value;
			if (obj != null)
			{
				obj = item.Value;
				UnityEngine.Object.Destroy(obj);
			}
		}
		dictionary_0.Clear();
		for (int i = 0; i < list_0.Count; i++)
		{
			UnityEngine.Object obj = list_0[i];
			if (obj != null)
			{
				obj = list_0[i];
				UnityEngine.Object.Destroy(obj);
			}
		}
		list_0.Clear();
	}

	private void method_3(List<VRRig> list_1)
	{
		Vector3 interfaceMethodsIsSerializable = default(Vector3);
		string text = string_0[int_0];
		if (text == "Disconnect")
		{
			PhotonNetwork.Disconnect();
			return;
		}
		List<int> list = new List<int>();
		List<VRRig> list2 = new List<VRRig>();
		for (int i = 0; i < list_1.Count; i++)
		{
			UnityEngine.Object obj = list_1[i];
			if (!(obj == null) && list_1[i].Creator != null)
			{
				Player playerRef = list_1[i].Creator.GetPlayerRef();
				if (playerRef != null)
				{
					list.Add(playerRef.ActorNumber);
					list2.Add(list_1[i]);
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		int[] array = list.ToArray();
		switch (text)
		{
		case "Fling [GUARDIAN]":
		{
			GameObject gameObject = GameObject.Find("GT Systems/GameModeSystem/Gorilla Guardian Manager");
			UnityEngine.Object obj = gameObject;
			if (obj == null)
			{
				PhotonNetwork.Disconnect();
				break;
			}
			GorillaGuardianManager component = gameObject.GetComponent<GorillaGuardianManager>();
			obj = component;
			if (obj == null)
			{
				PhotonNetwork.Disconnect();
				break;
			}
			if (!component.IsPlayerGuardian(NetworkSystem.Instance.LocalPlayer))
			{
				PhotonNetwork.Disconnect();
				break;
			}
			PhotonView getView = GorillaTagger.Instance.myVRRig.GetView;
			getView.SendRpc("GrabbedByPlayer", array, true, false, false);
			float x = UnityEngine.Random.Range(-5f, 5f);
			float z = UnityEngine.Random.Range(-5f, 5f);
			interfaceMethodsIsSerializable = new Vector3(x, 10f, z);
			getView.SendRpc("DroppedByPlayer", array, interfaceMethodsIsSerializable);
			PhotonNetwork.SendAllOutgoingCommands();
			break;
		}
		case "Stutter":
		{
			FriendshipGroupDetection instance = FriendshipGroupDetection.Instance;
			UnityEngine.Object obj = (UnityEngine.Object)(object)instance;
			if (obj == null)
			{
				PhotonNetwork.Disconnect();
				break;
			}
			for (int k = 0; k < LagPowerModule.int_0; k++)
			{
				instance.photonView.SendRpc("AddPartyMembers", array, "Infection", (short)12, null);
			}
			PhotonNetwork.SendAllOutgoingCommands();
			break;
		}
		case "Crash [MASTER]":
			if (!PhotonNetwork.IsMasterClient)
			{
				PhotonNetwork.Disconnect();
			}
			else
			{
				if (!(Time.time >= float_3 + 1f))
				{
					break;
				}
				float_3 = Time.time;
				List<int> list3 = new List<int>();
				for (int l = 0; l < list2.Count; l++)
				{
					Player playerRef3 = list2[l].Creator.GetPlayerRef();
					if (!hashSet_1.Contains(playerRef3))
					{
						list3.Add(playerRef3.ActorNumber);
						hashSet_1.Add(playerRef3);
					}
				}
				if (list3.Count != 0)
				{
					GameUtilities.BroadcastSplashEffect();
					GameUtilities.OutOfMapBlockHelper.bool_1 = false;
					GameUtilities.OutOfMapBlockHelper.QueueBlock(((Component)list2[0]).transform.position, Quaternion.Euler(UnityEngine.Random.Range(0f, 360f), UnityEngine.Random.Range(0f, 360f), UnityEngine.Random.Range(0f, 360f)), -1310012383, GameUtilities.OutOfMapBlockHelper.RenderMode.const_1, null, bool_2: false, bool_3: true);
					byte[] array2 = GameUtilities.OutOfMapBlockHelper.SerializeBlockData();
					if (array2 != null)
					{
						GameUtilities.OutOfMapBlockHelper.SendBlockDataToPlayers(array2, list3.ToArray());
						PhotonNetwork.SendAllOutgoingCommands();
					}
					GameUtilities.OutOfMapBlockHelper.ClearQueuedBlocks();
				}
			}
			break;
		case "Block [MASTER]":
			if (!PhotonNetwork.IsMasterClient)
			{
				PhotonNetwork.Disconnect();
			}
			break;
		case "Fling [MASTER]":
		{
			if (!PhotonNetwork.IsMasterClient)
			{
				PhotonNetwork.Disconnect();
				break;
			}
			GameUtilities.BroadcastSplashEffect();
			for (int j = 0; j < list2.Count; j++)
			{
				Player playerRef2 = list2[j].Creator.GetPlayerRef();
				GameUtilities.OutOfMapBlockHelper.SpawnBlockBelowRig(list2[j], playerRef2);
			}
			break;
		}
		}
	}

	private void OnDisable()
	{
		method_2();
		if (bool_2)
		{
			GameUtilities.OutOfMapBlockHelper.ResetBuilderState();
			bool_2 = false;
		}
		bool_1 = false;
		gorillaScoreBoard_0 = null;
		hashSet_1.Clear();
	}

	private void OnDestroy()
	{
		method_2();
		if (bool_2)
		{
			GameUtilities.OutOfMapBlockHelper.ResetBuilderState();
			bool_2 = false;
		}
		bool_1 = false;
		gorillaScoreBoard_0 = null;
		hashSet_1.Clear();
	}
}
