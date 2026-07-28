using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using ExitGames.Client.Photon;
using GorillaGameModes;
using GorillaNetworking;
using GorillaTagScripts;
using Morphine_Menu.Core.Attributes;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Overpowered;

[Mod("Create Public Room", "Overpowered", "Creates a public room.", true, 0, ModType.Action, false)]
internal class CreatePublicRoomModule : MonoBehaviour
{
	[StructLayout(LayoutKind.Auto)]
	private struct _003CForceCreateRoom_003Ed__3 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

		public string string_0;

		public RoomConfig roomConfig_0;

		private TaskAwaiter taskAwaiter_0;

		private TaskAwaiter<NetJoinResult> taskAwaiter_1;

		private void MoveNext()
		{
			int num = int_0;
			int num2 = num;
			try
			{
				TaskAwaiter<NetJoinResult> awaiter;
				if (num2 == 0)
				{
					TaskAwaiter taskAwaiter = taskAwaiter_0;
					TaskAwaiter taskAwaiter2 = taskAwaiter;
					taskAwaiter_0 = default(TaskAwaiter);
					int_0 = -1;
					taskAwaiter2.GetResult();
					awaiter = (NetworkSystem.Instance as NetworkSystemPUN).TryCreateRoom(string_0, roomConfig_0).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						goto IL_01d6;
					}
					goto IL_022b;
				}
				if (num2 != 1)
				{
					if (NetworkSystem.Instance.InRoom)
					{
						TaskAwaiter awaiter2 = NetworkSystem.Instance.ReturnToSinglePlayer().GetAwaiter();
						TaskAwaiter taskAwaiter2 = awaiter2;
						if (!taskAwaiter2.IsCompleted)
						{
							int_0 = 0;
							taskAwaiter_0 = taskAwaiter2;
							asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref taskAwaiter2, ref this);
							return;
						}
						taskAwaiter2.GetResult();
						TaskAwaiter<NetJoinResult> awaiter3 = (NetworkSystem.Instance as NetworkSystemPUN).TryCreateRoom(string_0, roomConfig_0).GetAwaiter();
						awaiter = awaiter3;
						if (!awaiter.IsCompleted)
						{
							goto IL_01d6;
						}
					}
					else
					{
						TaskAwaiter<NetJoinResult> awaiter4 = (NetworkSystem.Instance as NetworkSystemPUN).TryCreateRoom(string_0, roomConfig_0).GetAwaiter();
						awaiter = awaiter4;
						if (!awaiter.IsCompleted)
						{
							goto IL_01d6;
						}
					}
					goto IL_022b;
				}
				TaskAwaiter<NetJoinResult> taskAwaiter3 = taskAwaiter_1;
				awaiter = taskAwaiter3;
				taskAwaiter_1 = default(TaskAwaiter<NetJoinResult>);
				int_0 = -1;
				awaiter.GetResult();
				goto end_IL_001b;
				IL_01d6:
				int_0 = 1;
				taskAwaiter_1 = awaiter;
				asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
				return;
				IL_022b:
				awaiter.GetResult();
				end_IL_001b:;
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception exception = ex2;
				int_0 = -2;
				asyncTaskMethodBuilder_0.SetException(exception);
				return;
			}
			int_0 = -2;
			asyncTaskMethodBuilder_0.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			
			this.MoveNext();
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			
			this.SetStateMachine(stateMachine);
		}
	}

	private sealed class _003CMakeRoomVisibleCoroutine_003Ed__5 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int int_0;

		private WaitForSeconds waitForSeconds_0;

		private float float_0;

		private float float_1;

		object IEnumerator<object>.Current => waitForSeconds_0;

		object IEnumerator.Current => waitForSeconds_0;

		public _003CMakeRoomVisibleCoroutine_003Ed__5(int _003C_003E1__state)
		{
			int_0 = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
			int_0 = -2;
		}

		private bool MoveNext()
		{
			switch (int_0)
			{
			default:
				return false;
			case 0:
				int_0 = -1;
				float_0 = 20f;
				float_1 = 0f;
				goto IL_006d;
			case 1:
				int_0 = -1;
				float_1 += 1f;
				goto IL_006d;
			case 2:
				{
					int_0 = -1;
					if (PhotonNetwork.InRoom && PhotonNetwork.IsMasterClient)
					{
						PhotonNetwork.CurrentRoom.IsVisible = true;
						PhotonNetwork.CurrentRoom.IsOpen = true;
					}
					return false;
				}
				IL_006d:
				if (!PhotonNetwork.InRoom && float_1 < float_0)
				{
					waitForSeconds_0 = new WaitForSeconds(1f);
					int_0 = 1;
					return true;
				}
				if (!PhotonNetwork.InRoom)
				{
					return false;
				}
				waitForSeconds_0 = new WaitForSeconds(4f);
				int_0 = 2;
				return true;
			}
		}

		bool IEnumerator.MoveNext()
		{
			
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private static bool bool_0;

	private void OnEnable()
	{
		bool_0 = false;
		smethod_13();
		UnityEngine.Object.Destroy(this);
	}

	private static string smethod_4()
	{
		string text = "";
		int num = 0;
		if (num < 4)
		{
			do
			{
				string text2 = text + "ABCDEFGHIJKLMNPQRSTUVWXYZ123456789".Substring(UnityEngine.Random.Range(0, "ABCDEFGHIJKLMNPQRSTUVWXYZ123456789".Length), 1);
				text = text2;
				int num2 = num + 1;
				num = num2;
			}
			while (num < 4);
		}
		if (GorillaComputer.instance.CheckAutoBanListForName(text))
		{
			return text;
		}
		return smethod_4();
	}

	public static Task ForceCreateRoomAsync(string roomCode, RoomConfig roomConfig)
	{
		_003CForceCreateRoom_003Ed__3 stateMachine = default(_003CForceCreateRoom_003Ed__3);
		stateMachine.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		stateMachine.string_0 = roomCode;
		stateMachine.roomConfig_0 = roomConfig;
		stateMachine.int_0 = -1;
		stateMachine.asyncTaskMethodBuilder_0.Start(ref stateMachine);
		return stateMachine.asyncTaskMethodBuilder_0.Task;
	}

	private static IEnumerator smethod_11()
	{
		return new _003CMakeRoomVisibleCoroutine_003Ed__5(0);
	}

	private static void smethod_13()
	{
		try
		{
			if (bool_0)
			{
				return;
			}
			bool_0 = true;
			string[] obj = new string[12]
			{
				"Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Forest, Tree Exit", "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - City Front", "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Mountain For Computer", "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Cave", "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Canyon", "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Beach from Forest", "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Metropolis from City", "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Clouds", "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Rotating Map", "Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Basement For Computer",
				"Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab/JoinPublicRoom - Bayou", "Environment Objects/LocalObjects_Prefab/MallToMonkeBlocks/JoinPublicRoom - MonkeBlocks From Mall"
			};
			float num = float.MaxValue;
			string text = "";
			Vector3 position = GorillaTagger.Instance.transform.position;
			string[] array = obj;
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string text2;
				float num3;
				while (true)
				{
					text2 = array2[i];
					GameObject gameObject = GameObject.Find(text2);
					if (gameObject != null)
					{
						float num2 = Vector3.Distance(position, gameObject.transform.position);
						num3 = num2;
						if (!(num3 >= num))
						{
							break;
						}
					}
					int num4 = i + 1;
					i = num4;
					if (i >= array2.Length)
					{
						goto end_IL_03f1;
					}
				}
				float num5 = num3;
				num = num5;
				text = text2;
				continue;
				end_IL_03f1:
				break;
			}
			if (!string.IsNullOrEmpty(text))
			{
				string zone = text.ToLower().Replace("environment objects/triggerzones_prefab/joinroomtriggers_prefab/", "").Replace("environment objects/localobjects_prefab/malltomonkeblocks/", "")
					.Replace("joinpublicroom - ", "")
					.Replace(",", "")
					.Split(' ')[0].Trim();
				PhotonNetworkController.Instance.currentJoinTrigger = GorillaComputer.instance.GetJoinTriggerForZone(zone);
				ExitGames.Client.Photon.Hashtable customProps = new ExitGames.Client.Photon.Hashtable
				{
					{
						"gameMode",
						PhotonNetworkController.Instance.currentJoinTrigger.GetFullDesiredGameModeString()
					},
					{
						"platform",
						PhotonNetworkController.Instance.platformTag
					},
					{
						"queueName",
						GorillaComputer.instance.currentQueue
					},
					{
						"language",
						LocalisationManager.CurrentLanguage.ToString()
					},
					{
						"fan_club",
						(!SubscriptionManager.IsLocalSubscribed()) ? "false" : "true"
					}
				};
				RoomConfig roomConfig_ = new RoomConfig
				{
					isPublic = true,
					isJoinable = true,
					createIfMissing = true,
					MaxPlayers = global::RoomSystem.GetRoomSizeForCreate((PhotonNetworkController.Instance.currentJoinTrigger ?? GorillaComputer.instance.GetJoinTriggerForZone("forest")).zone, (GameModeType)Enum.Parse(typeof(GameModeType), GorillaComputer.instance.currentGameMode.Value, ignoreCase: true), privateRoom: false, SubscriptionManager.IsLocalSubscribed()),
					CustomProps = customProps
				};
				(NetworkSystem.Instance as NetworkSystemPUN).internalState = NetworkSystemPUN.InternalState.Searching_Creating;
				ForceCreateRoomAsync(smethod_4(), roomConfig_);
				GorillaTagger.Instance.StartCoroutine(smethod_11());
			}
			else
			{
				ExitGames.Client.Photon.Hashtable hashtable = new ExitGames.Client.Photon.Hashtable
				{
					{
						"gameMode",
						PhotonNetworkController.Instance.currentJoinTrigger.GetFullDesiredGameModeString()
					},
					{
						"platform",
						PhotonNetworkController.Instance.platformTag
					},
					{
						"queueName",
						GorillaComputer.instance.currentQueue
					},
					{
						"language",
						LocalisationManager.CurrentLanguage.ToString()
					},
					{
						"fan_club",
						SubscriptionManager.IsLocalSubscribed() ? "true" : "false"
					}
				};
				ExitGames.Client.Photon.Hashtable customProps = hashtable;
				RoomConfig roomConfig = new RoomConfig
				{
					isPublic = true,
					isJoinable = true,
					createIfMissing = true,
					MaxPlayers = global::RoomSystem.GetRoomSizeForCreate((PhotonNetworkController.Instance.currentJoinTrigger ?? GorillaComputer.instance.GetJoinTriggerForZone("forest")).zone, (GameModeType)Enum.Parse(typeof(GameModeType), GorillaComputer.instance.currentGameMode.Value, ignoreCase: true), privateRoom: false, SubscriptionManager.IsLocalSubscribed()),
					CustomProps = customProps
				};
				RoomConfig roomConfig_ = roomConfig;
				(NetworkSystem.Instance as NetworkSystemPUN).internalState = NetworkSystemPUN.InternalState.Searching_Creating;
				ForceCreateRoomAsync(smethod_4(), roomConfig_);
				GorillaTagger.Instance.StartCoroutine(smethod_11());
			}
		}
		catch (Exception)
		{
		}
	}
}
