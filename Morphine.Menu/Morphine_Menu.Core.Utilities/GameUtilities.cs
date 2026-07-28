using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using ExitGames.Client.Photon;
using GorillaExtensions;
using GorillaGameModes;
using GorillaLocomotion;
using GorillaTagScripts;
using HarmonyLib;
using Ionic.Zlib;
using Morphine_Menu.Core.Networking;
using Morphine_Menu.Core.Patches;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.XR;

namespace Morphine_Menu.Core.Utilities;

internal static class GameUtilities
{
	public static class OutOfMapBlockHelper
	{
		public enum RenderMode
		{
			const_0,
			const_1,
			const_2
		}

		private sealed class _003CFreezeAllCoroutine_003Ed__46 : IEnumerator<object>, IDisposable, IEnumerator
		{
			private int int_0;

			private WaitForSeconds waitForSeconds_0;

			private int int_1;

			private Player[] player_0;

			private int int_2;

			private Player player_1;

			private VRRig vrrig_0;

			object IEnumerator<object>.Current => waitForSeconds_0;

			object IEnumerator.Current => waitForSeconds_0;

			public _003CFreezeAllCoroutine_003Ed__46(int _003C_003E1__state)
			{
				int_0 = _003C_003E1__state;
			}

			void IDisposable.Dispose()
			{
				_003CFreezeAllCoroutine_003Ed__46 _003CFreezeAllCoroutine_003Ed__47 = this;
				_003CFreezeAllCoroutine_003Ed__47.player_0 = null;
				_003CFreezeAllCoroutine_003Ed__47 = this;
				_003CFreezeAllCoroutine_003Ed__47.player_1 = null;
				_003CFreezeAllCoroutine_003Ed__47 = this;
				_003CFreezeAllCoroutine_003Ed__47.vrrig_0 = null;
				int_0 = -2;
			}

			private bool MoveNext()
			{
				byte[] array;
				_003CFreezeAllCoroutine_003Ed__46 _003CFreezeAllCoroutine_003Ed__47;
				switch (int_0)
				{
				default:
					return false;
				case 0:
					int_0 = -1;
					hashSet_0.Clear();
					int_1 = smethod_43();
					if (int_1 == -1)
					{
						int_1 = -566818631;
					}
					player_0 = PhotonNetwork.PlayerList;
					int_2 = 0;
					goto IL_01c8;
				case 1:
					int_0 = -1;
					goto IL_012b;
				case 2:
					{
						int_0 = -1;
						_003CFreezeAllCoroutine_003Ed__47 = this;
						_003CFreezeAllCoroutine_003Ed__47.vrrig_0 = null;
						_003CFreezeAllCoroutine_003Ed__47 = this;
						_003CFreezeAllCoroutine_003Ed__47.player_1 = null;
						goto IL_01ba;
					}
					IL_012b:
					array = smethod_8(vrrig_0.headMesh.transform.position, int_1, 400, 0.05f, 0.7f);
					if (array != null)
					{
						smethod_9(array, player_1);
						PhotonNetwork.SendAllOutgoingCommands();
						hashSet_0.Add(player_1.ActorNumber);
						waitForSeconds_0 = new WaitForSeconds(0.2f);
						int_0 = 2;
						return true;
					}
					goto IL_01ba;
					IL_01c8:
					if (int_2 < player_0.Length)
					{
						player_1 = player_0[int_2];
						if (player_1 != PhotonNetwork.LocalPlayer)
						{
							vrrig_0 = GorillaGameManager.StaticFindRigForPlayer(NetPlayer.Get(player_1));
							if (!(vrrig_0 == null))
							{
								if (builderTable_0.isTableMutable)
								{
									goto IL_012b;
								}
								((MonoBehaviourPun)builderTableNetworking_0).photonView.RPC("SharedTableEventRPC", player_1, (byte)0, "CFGH5678");
								PhotonNetwork.SendAllOutgoingCommands();
								waitForSeconds_0 = new WaitForSeconds(0.4f);
								int_0 = 1;
								return true;
							}
						}
						goto IL_01ba;
					}
					_003CFreezeAllCoroutine_003Ed__47 = this;
					_003CFreezeAllCoroutine_003Ed__47.player_0 = null;
					return false;
					IL_01ba:
					int_2++;
					goto IL_01c8;
				}
			}

			bool IEnumerator.MoveNext()
			{
				
				return this.MoveNext();
			}

			void IEnumerator.Reset()
			{
				throw new System.NotSupportedException();
			}
		}

		private sealed class _003CFreezeTargetCoroutine_003Ed__49 : IEnumerator<object>, IDisposable, IEnumerator
		{
			private int int_0;

			private WaitForSeconds waitForSeconds_0;

			public Player player_0;

			public VRRig vrrig_0;

			object IEnumerator<object>.Current => waitForSeconds_0;

			object IEnumerator.Current => waitForSeconds_0;

			public _003CFreezeTargetCoroutine_003Ed__49(int _003C_003E1__state)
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
					if (builderTable_0.isTableMutable)
					{
						break;
					}
					((MonoBehaviourPun)builderTableNetworking_0).photonView.RPC("SharedTableEventRPC", player_0, (byte)0, "CFGH5678");
					PhotonNetwork.SendAllOutgoingCommands();
					waitForSeconds_0 = new WaitForSeconds(0.4f);
					int_0 = 1;
					return true;
				case 1:
					int_0 = -1;
					break;
				}
				Vector3 position = vrrig_0.headMesh.transform.position;
				int num = smethod_43();
				if (num == -1)
				{
					num = -566818631;
				}
				byte[] array = smethod_8(position, num, 400, 0.05f, 0.7f);
				if (array == null)
				{
					return false;
				}
				smethod_9(array, player_0);
				PhotonNetwork.SendAllOutgoingCommands();
				return false;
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

		private sealed class _003CIcePitGroundCoroutine_003Ed__68 : IEnumerator<object>, IDisposable, IEnumerator
		{
			private int int_0;

			private WaitForSeconds waitForSeconds_0;

			object IEnumerator<object>.Current => waitForSeconds_0;

			object IEnumerator.Current => waitForSeconds_0;

			public _003CIcePitGroundCoroutine_003Ed__68(int _003C_003E1__state)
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
				{
					int num = -1;
					_003CIcePitGroundCoroutine_003Ed__68 _003CIcePitGroundCoroutine_003Ed__69 = this;
					_003CIcePitGroundCoroutine_003Ed__69.int_0 = num;
					if (builderTable_0.isTableMutable)
					{
						break;
					}
					PhotonView photonView = ((MonoBehaviourPun)builderTableNetworking_0).photonView;
					object[] parameters = new object[2]
					{
						(byte)0,
						"CFGH5678"
					};
					photonView.RPC("SharedTableEventRPC", RpcTarget.All, parameters);
					PhotonNetwork.SendAllOutgoingCommands();
					WaitForSeconds waitForSeconds = new WaitForSeconds(0.4f);
					_003CIcePitGroundCoroutine_003Ed__69 = this;
					_003CIcePitGroundCoroutine_003Ed__69.waitForSeconds_0 = waitForSeconds;
					num = 1;
					_003CIcePitGroundCoroutine_003Ed__69 = this;
					_003CIcePitGroundCoroutine_003Ed__69.int_0 = num;
					return true;
				}
				case 1:
				{
					int num = -1;
					_003CIcePitGroundCoroutine_003Ed__68 _003CIcePitGroundCoroutine_003Ed__69 = this;
					_003CIcePitGroundCoroutine_003Ed__69.int_0 = num;
					break;
				}
				}
				int num2 = vector3_0.Length;
				Vector3[] array = new Vector3[5]
				{
					Vector3.zero,
					new Vector3(0.03f, 0f, 0f),
					new Vector3(-0.03f, 0f, 0f),
					new Vector3(0f, 0f, 0.03f),
					new Vector3(0f, 0f, -0.03f)
				};
				int num3 = num2 * array.Length;
				List<int> list = new List<int>(num3);
				object obj = new MemoryStream(100 + num3 * 32);
				try
				{
					object obj2 = new BinaryWriter((Stream)obj);
					try
					{
						int value;
						BinaryWriter binaryWriter;
						if (builderTable_0.conveyors == null)
						{
							value = 0;
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value);
						}
						else
						{
							value = builderTable_0.conveyors.Count;
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value);
							foreach (BuilderConveyor conveyor in builderTable_0.conveyors)
							{
								value = conveyor.GetSelectedDisplayGroupID();
								binaryWriter = (BinaryWriter)obj2;
								binaryWriter.Write(value);
							}
						}
						if (builderTable_0.dispenserShelves == null)
						{
							value = 0;
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value);
						}
						else
						{
							value = builderTable_0.dispenserShelves.Count;
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value);
							foreach (BuilderDispenserShelf dispenserShelf in builderTable_0.dispenserShelves)
							{
								value = dispenserShelf.GetSelectedDisplayGroupID();
								binaryWriter = (BinaryWriter)obj2;
								binaryWriter.Write(value);
							}
						}
						value = num3;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
						for (int i = 0; i < num2; i++)
						{
							Vector3 vector = transform_0.TransformPoint(vector3_0[i]);
							vector.y -= 0.3f;
							int num4 = BitPackUtils.PackQuaternionForNetwork(transform_0.rotation * quaternion_0[i]);
							for (int j = 0; j < array.Length; j++)
							{
								long value2 = BitPackUtils.PackWorldPosForNetwork(vector + array[j]);
								int num5 = builderTable_0.CreatePieceId();
								list.Add(num5);
								value = -638499394;
								binaryWriter = (BinaryWriter)obj2;
								binaryWriter.Write(value);
								value = num5;
								binaryWriter = (BinaryWriter)obj2;
								binaryWriter.Write(value);
								byte value3 = 2;
								binaryWriter = (BinaryWriter)obj2;
								binaryWriter.Write(value3);
								value = 99999;
								binaryWriter = (BinaryWriter)obj2;
								binaryWriter.Write(value);
								value3 = 0;
								binaryWriter = (BinaryWriter)obj2;
								binaryWriter.Write(value3);
								value = 0;
								binaryWriter = (BinaryWriter)obj2;
								binaryWriter.Write(value);
								binaryWriter = (BinaryWriter)obj2;
								binaryWriter.Write(value2);
								value = num4;
								binaryWriter = (BinaryWriter)obj2;
								binaryWriter.Write(value);
							}
						}
						value = 0;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
						if (builderTable_0.isTableMutable)
						{
							value = 0;
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value);
						}
						else
						{
							char[] chars = "CFGH5678".ToCharArray();
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(chars);
						}
						value = 0;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
						byte[] array2 = ((MemoryStream)obj).ToArray();
						builderTable_0.DeserializeTableState(array2, array2.Length);
						smethod_10(array2, RpcTarget.All);
						PhotonNetwork.SendAllOutgoingCommands();
					}
					finally
					{
						if (obj2 != null)
						{
							IDisposable disposable = (IDisposable)obj2;
							disposable.Dispose();
						}
					}
				}
				finally
				{
					if (obj != null)
					{
						IDisposable disposable = (IDisposable)obj;
						disposable.Dispose();
					}
				}
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				
				return this.MoveNext();
			}

			void IEnumerator.Reset()
			{
				throw new System.NotSupportedException();
			}
		}

		private sealed class _003CSwimCoroutine_003Ed__51 : IEnumerator<object>, IDisposable, IEnumerator
		{
			private int int_0;

			private WaitForSeconds waitForSeconds_0;

			public Player player_0;

			object IEnumerator<object>.Current => waitForSeconds_0;

			object IEnumerator.Current => waitForSeconds_0;

			public _003CSwimCoroutine_003Ed__51(int _003C_003E1__state)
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
					if (builderTable_0.isTableMutable)
					{
						break;
					}
					((MonoBehaviourPun)builderTableNetworking_0).photonView.RPC("SharedTableEventRPC", player_0, (byte)0, "CFGH5678");
					PhotonNetwork.SendAllOutgoingCommands();
					waitForSeconds_0 = new WaitForSeconds(0.4f);
					int_0 = 1;
					return true;
				case 1:
					int_0 = -1;
					break;
				}
				VRRig vRRig = GorillaGameManager.StaticFindRigForPlayer(NetPlayer.Get(player_0));
				if (vRRig == null)
				{
					return false;
				}
				byte[] array = smethod_8(((Component)vRRig).transform.position - new Vector3(0f, 1.1f, 0f), -1377312781, 1, 0f, 0.01f);
				if (array == null)
				{
					return false;
				}
				smethod_9(array, player_0);
				PhotonNetwork.SendAllOutgoingCommands();
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				
				return this.MoveNext();
			}

			void IEnumerator.Reset()
			{
				throw new System.NotSupportedException();
			}
		}

		private static string string_0;

		private static List<Vector3> list_0;

		private static List<Quaternion> list_1;

		private static List<int> list_2;

		private static List<int> list_3;

		private static List<int> list_4;

		private static List<bool> list_5;

		private static List<RenderMode> list_6;

		private static float float_0;

		private static BuilderTable builderTable_0;

		private static BuilderTableNetworking builderTableNetworking_0;

		private static bool bool_0;

		public static bool bool_1;

		private static Dictionary<int, float> dictionary_0;

		public static HashSet<int> hashSet_0;

		private static Player player_0;

		private static Dictionary<VRRig, float> dictionary_1;

		private static Dictionary<VRRig, float> dictionary_2;

		private static int int_0;

		private static Vector3[] vector3_0;

		private static Quaternion[] quaternion_0;

		private static Transform transform_0;

		private static int int_1;

		public static bool IsMaster => PhotonNetwork.IsMasterClient;

		public static void QueueBlock(Vector3 vector3_1, Quaternion quaternion_1, int int_2, RenderMode renderMode_0, Player player_1 = null, bool bool_2 = false, bool bool_3 = false)
		{
			int num = (int)renderMode_0;
			if (!HasBuilderReferences())
			{
				return;
			}
			int num2 = builderTable_0.CreatePieceId();
			int num3 = (bool_2 ? builderTable_0.CreatePieceId() : (-1));
			if (!bool_1 && bool_3)
			{
				bool_1 = true;
				for (int i = 0; i < 5000; i++)
				{
					num2 = builderTable_0.CreatePieceId();
					num3 = (bool_2 ? builderTable_0.CreatePieceId() : (-1));
					List<Vector3> list = list_0;
					Vector3 item = vector3_1;
					List<Vector3> list2 = list;
					list2.Add(item);
					List<Quaternion> list3 = list_1;
					Quaternion item2 = quaternion_1;
					List<Quaternion> list4 = list3;
					list4.Add(item2);
					list_2.Add(int_2);
					list_3.Add(num2);
					list_4.Add(num3);
					list_5.Add(bool_2);
					List<RenderMode> list5 = list_6;
					RenderMode item3 = (RenderMode)num;
					List<RenderMode> list6 = list5;
					list6.Add(item3);
				}
			}
			else if (!bool_3)
			{
				List<Vector3> list7 = list_0;
				Vector3 item = vector3_1;
				List<Vector3> list2 = list7;
				list2.Add(item);
				List<Quaternion> list8 = list_1;
				Quaternion item2 = quaternion_1;
				List<Quaternion> list4 = list8;
				list4.Add(item2);
				list_2.Add(int_2);
				list_3.Add(num2);
				list_4.Add(num3);
				list_5.Add(bool_2);
				List<RenderMode> list9 = list_6;
				RenderMode item3 = (RenderMode)num;
				List<RenderMode> list6 = list9;
				list6.Add(item3);
			}
			if (num != 1)
			{
				Quaternion item2 = quaternion_1;
				byte[] array = smethod_16(vector3_1, item2, int_2, num2, num3, bool_2);
				builderTable_0.DeserializeTableState(array, array.Length);
			}
			switch (num)
			{
			case 0:
				smethod_14(num2);
				if (bool_2 && num3 != -1)
				{
					smethod_14(num3);
				}
				break;
			case 2:
				smethod_15(num2);
				if (bool_2 && num3 != -1)
				{
					smethod_15(num3);
				}
				break;
			}
			if (!(Time.time <= float_0 + 1f))
			{
				float_0 = Time.time;
				smethod_22(RpcTarget.Others, player_1);
			}
		}

		public static void ClearQueuedBlocks()
		{
			list_0.Clear();
			list_1.Clear();
			list_2.Clear();
			list_3.Clear();
			list_4.Clear();
			list_5.Clear();
			list_6.Clear();
			bool_1 = false;
			dictionary_0.Clear();
		}

		public static void FlushQueuedBlocksToPlayer(Player player_1 = null)
		{
			if (!((UnityEngine.Object)(object)player_1 == null) && list_0.Count != 0)
			{
				smethod_22(RpcTarget.Others, player_1);
				ClearQueuedBlocks();
				PhotonNetwork.SendAllOutgoingCommands();
			}
		}

		public static void smethod_4(Player player_1)
		{
			if (HasBuilderReferences() && !(builderTableNetworking_0 == null) && player_1 != null)
			{
				if (!builderTable_0.isTableMutable)
				{
					((MonoBehaviourPun)builderTableNetworking_0).photonView.RPC("SharedTableEventRPC", player_1, (byte)0, "CFGH5678");
				}
				byte[] array = smethod_7();
				if (array != null)
				{
					smethod_9(array, player_1);
				}
				PhotonNetwork.SendAllOutgoingCommands();
			}
		}

		public static void ResetBuilderState()
		{
			ClearQueuedBlocks();
			hashSet_0.Clear();
			HasBuilderReferences();
			UnityEngine.Object obj = builderTable_0;
			if (obj != null)
			{
				builderTable_0.ClearTable();
				builderTable_0.ClearQueuedCommands();
			}
			obj = builderTableNetworking_0;
			if (obj != null)
			{
				MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
				obj = monoBehaviourPun.photonView;
				if (obj != null)
				{
					obj = builderTable_0;
					if (obj != null && !builderTable_0.isTableMutable)
					{
						monoBehaviourPun = builderTableNetworking_0;
						PhotonView photonView = monoBehaviourPun.photonView;
						object[] parameters = new object[2]
						{
							(byte)0,
							"CFGH5678"
						};
						RpcTarget target = RpcTarget.Others;
						string methodName = "SharedTableEventRPC";
						PhotonView photonView2 = photonView;
						photonView2.RPC(methodName, target, parameters);
						byte[] array = smethod_7();
						if (array != null)
						{
							byte[] array2 = GZipStream.CompressBuffer(array);
							monoBehaviourPun = builderTableNetworking_0;
							PhotonView photonView3 = monoBehaviourPun.photonView;
							parameters = new object[1] { array2.Length };
							target = RpcTarget.Others;
							methodName = "StartBuildTableRPC";
							photonView2 = photonView3;
							photonView2.RPC(methodName, target, parameters);
							byte[] array3 = new byte[1000];
							int num = 0;
							while (num < array2.Length)
							{
								int num2 = Mathf.Min(1000, array2.Length - num);
								Array.Copy(array2, num, array3, 0, num2);
								num += num2;
								monoBehaviourPun = builderTableNetworking_0;
								PhotonView photonView4 = monoBehaviourPun.photonView;
								parameters = new object[2] { num2, array3 };
								target = RpcTarget.Others;
								methodName = "SendTableDataRPC";
								photonView2 = photonView4;
								photonView2.RPC(methodName, target, parameters);
							}
						}
					}
				}
			}
			PhotonNetwork.SendAllOutgoingCommands();
		}

		private static void smethod_6()
		{
			if (bool_0 || builderTable_0 == null)
			{
				return;
			}
			bool_0 = true;
			try
			{
				Traverse.Create((object)builderTable_0).Field("DROPPED_PIECE_LIMIT").SetValue((object)int.MaxValue);
			}
			catch
			{
			}
		}

		private static byte[] smethod_7()
		{
			if (builderTable_0 == null)
			{
				return null;
			}
			object obj = new MemoryStream(64);
			try
			{
				object obj2 = new BinaryWriter((Stream)obj);
				try
				{
					int value;
					BinaryWriter binaryWriter;
					if (builderTable_0.conveyors == null)
					{
						value = 0;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
					}
					else
					{
						value = builderTable_0.conveyors.Count;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
						foreach (BuilderConveyor conveyor in builderTable_0.conveyors)
						{
							value = conveyor.GetSelectedDisplayGroupID();
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value);
						}
					}
					if (builderTable_0.dispenserShelves == null)
					{
						value = 0;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
					}
					else
					{
						value = builderTable_0.dispenserShelves.Count;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
						foreach (BuilderDispenserShelf dispenserShelf in builderTable_0.dispenserShelves)
						{
							value = dispenserShelf.GetSelectedDisplayGroupID();
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value);
						}
					}
					value = 0;
					binaryWriter = (BinaryWriter)obj2;
					binaryWriter.Write(value);
					value = 0;
					binaryWriter = (BinaryWriter)obj2;
					binaryWriter.Write(value);
					if (builderTable_0.isTableMutable)
					{
						value = 0;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
					}
					else
					{
						char[] chars = "CFGH5678".ToCharArray();
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(chars);
					}
					value = 0;
					binaryWriter = (BinaryWriter)obj2;
					binaryWriter.Write(value);
					return ((MemoryStream)obj).ToArray();
				}
				finally
				{
					if (obj2 != null)
					{
						IDisposable disposable = (IDisposable)obj2;
						disposable.Dispose();
					}
				}
			}
			finally
			{
				if (obj != null)
				{
					IDisposable disposable = (IDisposable)obj;
					disposable.Dispose();
				}
			}
		}

		private static byte[] smethod_8(Vector3 vector3_1, int int_2, int int_3, float float_1, float float_2)
		{
			if (builderTable_0 == null)
			{
				return null;
			}
			object obj = new MemoryStream(100 + int_3 * 32);
			try
			{
				object obj2 = new BinaryWriter((Stream)obj);
				try
				{
					int value;
					BinaryWriter binaryWriter;
					if (builderTable_0.conveyors == null)
					{
						value = 0;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
					}
					else
					{
						value = builderTable_0.conveyors.Count;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
						foreach (BuilderConveyor conveyor in builderTable_0.conveyors)
						{
							value = conveyor.GetSelectedDisplayGroupID();
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value);
						}
					}
					if (builderTable_0.dispenserShelves == null)
					{
						value = 0;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
					}
					else
					{
						value = builderTable_0.dispenserShelves.Count;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
						foreach (BuilderDispenserShelf dispenserShelf in builderTable_0.dispenserShelves)
						{
							value = dispenserShelf.GetSelectedDisplayGroupID();
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value);
						}
					}
					value = int_3;
					binaryWriter = (BinaryWriter)obj2;
					binaryWriter.Write(value);
					for (int i = 0; i < int_3; i++)
					{
						Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
						float num = UnityEngine.Random.Range(float_1, float_2);
						Vector3 vector = onUnitSphere;
						Vector3 vector2 = vector * num;
						vector = vector3_1;
						long value2 = BitPackUtils.PackWorldPosForNetwork(vector + vector2);
						int num2 = BitPackUtils.PackQuaternionForNetwork(UnityEngine.Random.rotation);
						int num3 = builderTable_0.CreatePieceId();
						value = int_2;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
						value = num3;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
						byte value3 = 2;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value3);
						value = 99999;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
						value3 = 0;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value3);
						value = 0;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value2);
						value = num2;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
					}
					value = 0;
					binaryWriter = (BinaryWriter)obj2;
					binaryWriter.Write(value);
					if (builderTable_0.isTableMutable)
					{
						value = 0;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
					}
					else
					{
						char[] chars = "CFGH5678".ToCharArray();
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(chars);
					}
					value = 0;
					binaryWriter = (BinaryWriter)obj2;
					binaryWriter.Write(value);
					return ((MemoryStream)obj).ToArray();
				}
				finally
				{
					if (obj2 != null)
					{
						IDisposable disposable = (IDisposable)obj2;
						disposable.Dispose();
					}
				}
			}
			finally
			{
				if (obj != null)
				{
					IDisposable disposable = (IDisposable)obj;
					disposable.Dispose();
				}
			}
		}

		private static void smethod_9(byte[] byte_0, Player player_1)
		{
			byte[] array = GZipStream.CompressBuffer(byte_0);
			if (array != null)
			{
				MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
				monoBehaviourPun.photonView.RPC("StartBuildTableRPC", player_1, array.Length);
				byte[] array2 = new byte[1000];
				int num;
				for (int i = 0; i < array.Length; i += num)
				{
					num = Mathf.Min(1000, array.Length - i);
					Array.Copy(array, i, array2, 0, num);
					monoBehaviourPun = builderTableNetworking_0;
					monoBehaviourPun.photonView.RPC("SendTableDataRPC", player_1, num, array2);
				}
			}
		}

		private static void smethod_10(byte[] byte_0, RpcTarget rpcTarget_0)
		{
			int num = (int)rpcTarget_0;
			byte[] array = GZipStream.CompressBuffer(byte_0);
			if (array != null)
			{
				MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
				PhotonView photonView = monoBehaviourPun.photonView;
				object[] parameters = new object[1] { array.Length };
				RpcTarget target = (RpcTarget)num;
				string methodName = "StartBuildTableRPC";
				PhotonView photonView2 = photonView;
				photonView2.RPC(methodName, target, parameters);
				byte[] array2 = new byte[1000];
				int num2;
				for (int i = 0; i < array.Length; i += num2)
				{
					num2 = Mathf.Min(1000, array.Length - i);
					Array.Copy(array, i, array2, 0, num2);
					monoBehaviourPun = builderTableNetworking_0;
					PhotonView photonView3 = monoBehaviourPun.photonView;
					parameters = new object[2] { num2, array2 };
					target = (RpcTarget)num;
					methodName = "SendTableDataRPC";
					photonView2 = photonView3;
					photonView2.RPC(methodName, target, parameters);
				}
			}
		}

		public static byte[] smethod_11()
		{
			return SerializeBlockData();
		}

		public static void SendBlockDataToPlayers(byte[] byte_0, int[] int_2)
		{
			if (builderTableNetworking_0 == null || byte_0 == null || int_2 == null || int_2.Length == 0)
			{
				return;
			}
			if (!builderTable_0.isTableMutable)
			{
				MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
				monoBehaviourPun.photonView.SendRpc("SharedTableEventRPC", int_2, (byte)0, "CFGH5678");
			}
			byte[] array = GZipStream.CompressBuffer(byte_0);
			if (array != null)
			{
				MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
				monoBehaviourPun.photonView.SendRpc("StartBuildTableRPC", int_2, array.Length);
				byte[] array2 = new byte[1000];
				int num;
				for (int i = 0; i < array.Length; i += num)
				{
					num = Mathf.Min(1000, array.Length - i);
					Array.Copy(array, i, array2, 0, num);
					monoBehaviourPun = builderTableNetworking_0;
					monoBehaviourPun.photonView.SendRpc("SendTableDataRPC", int_2, num, array2);
				}
				PhotonNetwork.SendAllOutgoingCommands();
			}
		}

		private static void smethod_14(int int_2)
		{
			try
			{
				BuilderPiece piece = builderTable_0.GetPiece(int_2);
				if (!(piece == null))
				{
					builderTable_0.builderRenderer.RemovePiece(piece);
					MeshRenderer[] componentsInChildren = ((Component)piece).GetComponentsInChildren<MeshRenderer>(includeInactive: true);
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						((Renderer)componentsInChildren[i]).enabled = true;
					}
				}
			}
			catch
			{
			}
		}

		private static void smethod_15(int int_2)
		{
			try
			{
				BuilderPiece piece = builderTable_0.GetPiece(int_2);
				if (!(piece == null))
				{
					bool includeInactive = true;
					Component component = piece;
					MeshRenderer[] componentsInChildren = component.GetComponentsInChildren<MeshRenderer>(includeInactive);
					foreach (MeshRenderer obj in componentsInChildren)
					{
						includeInactive = false;
						((Renderer)obj).enabled = includeInactive;
					}
					includeInactive = true;
					component = piece;
					Collider[] componentsInChildren2 = component.GetComponentsInChildren<Collider>(includeInactive);
					for (int i = 0; i < componentsInChildren2.Length; i++)
					{
						componentsInChildren2[i].enabled = false;
					}
				}
			}
			catch
			{
			}
		}

		private static byte[] smethod_16(Vector3 vector3_1, Quaternion quaternion_1, int int_2, int int_3, int int_4, bool bool_2)
		{
			bool flag = bool_2;
			object obj = new MemoryStream(256);
			try
			{
				object obj2 = new BinaryWriter((Stream)obj);
				try
				{
					BinaryWriter binaryWriter_ = (BinaryWriter)obj2;
					smethod_18(binaryWriter_);
					int value = 1;
					binaryWriter_ = (BinaryWriter)obj2;
					binaryWriter_.Write(value);
					int num = (flag ? (-193027773) : int_2);
					int int_5 = num;
					Quaternion quaternion_2 = quaternion_1;
					Vector3 vector3_2 = vector3_1;
					binaryWriter_ = (BinaryWriter)obj2;
					smethod_19(binaryWriter_, vector3_2, quaternion_2, int_5, int_3);
					if (flag)
					{
						value = 1;
						binaryWriter_ = (BinaryWriter)obj2;
						binaryWriter_.Write(value);
						int_5 = int_3;
						int int_6 = int_4;
						value = int_2;
						binaryWriter_ = (BinaryWriter)obj2;
						smethod_20(binaryWriter_, value, int_6, int_5);
					}
					else
					{
						value = 0;
						binaryWriter_ = (BinaryWriter)obj2;
						binaryWriter_.Write(value);
					}
					binaryWriter_ = (BinaryWriter)obj2;
					smethod_21(binaryWriter_);
					value = 0;
					binaryWriter_ = (BinaryWriter)obj2;
					binaryWriter_.Write(value);
					return ((MemoryStream)obj).ToArray();
				}
				finally
				{
					if (obj2 != null)
					{
						IDisposable disposable = (IDisposable)obj2;
						disposable.Dispose();
					}
				}
			}
			finally
			{
				if (obj != null)
				{
					IDisposable disposable = (IDisposable)obj;
					disposable.Dispose();
				}
			}
		}

		internal static byte[] SerializeBlockData()
		{
			if (builderTable_0 == null || list_0.Count == 0)
			{
				return null;
			}
			int count = list_0.Count;
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				if (list_5[i])
				{
					num++;
				}
			}
			object obj = new MemoryStream(256 + count * 64);
			try
			{
				object obj2 = new BinaryWriter((Stream)obj);
				try
				{
					BinaryWriter binaryWriter_ = (BinaryWriter)obj2;
					smethod_18(binaryWriter_);
					int value = count;
					binaryWriter_ = (BinaryWriter)obj2;
					binaryWriter_.Write(value);
					for (int j = 0; j < count; j++)
					{
						int num2 = (list_5[j] ? (-193027773) : list_2[j]);
						Vector3 vector = list_0[j];
						Quaternion quaternion = list_1[j];
						int int_ = list_3[j];
						int int_2 = num2;
						Quaternion quaternion_ = quaternion;
						Vector3 vector3_ = vector;
						binaryWriter_ = (BinaryWriter)obj2;
						smethod_19(binaryWriter_, vector3_, quaternion_, int_2, int_);
					}
					value = num;
					binaryWriter_ = (BinaryWriter)obj2;
					binaryWriter_.Write(value);
					for (int k = 0; k < count; k++)
					{
						if (list_5[k])
						{
							int num3 = list_2[k];
							int num4 = list_4[k];
							int int_2 = list_3[k];
							int int_3 = num4;
							value = num3;
							binaryWriter_ = (BinaryWriter)obj2;
							smethod_20(binaryWriter_, value, int_3, int_2);
						}
					}
					binaryWriter_ = (BinaryWriter)obj2;
					smethod_21(binaryWriter_);
					value = 0;
					binaryWriter_ = (BinaryWriter)obj2;
					binaryWriter_.Write(value);
					return ((MemoryStream)obj).ToArray();
				}
				finally
				{
					if (obj2 != null)
					{
						IDisposable disposable = (IDisposable)obj2;
						disposable.Dispose();
					}
				}
			}
			finally
			{
				if (obj != null)
				{
					IDisposable disposable = (IDisposable)obj;
					disposable.Dispose();
				}
			}
		}

		private static void smethod_18(BinaryWriter binaryWriter_0)
		{
			int value;
			BinaryWriter binaryWriter;
			if (builderTable_0.conveyors == null)
			{
				value = 0;
				binaryWriter = binaryWriter_0;
				binaryWriter.Write(value);
			}
			else
			{
				value = builderTable_0.conveyors.Count;
				binaryWriter = binaryWriter_0;
				binaryWriter.Write(value);
				foreach (BuilderConveyor conveyor in builderTable_0.conveyors)
				{
					value = conveyor.GetSelectedDisplayGroupID();
					binaryWriter = binaryWriter_0;
					binaryWriter.Write(value);
				}
			}
			if (builderTable_0.dispenserShelves == null)
			{
				value = 0;
				binaryWriter = binaryWriter_0;
				binaryWriter.Write(value);
				return;
			}
			value = builderTable_0.dispenserShelves.Count;
			binaryWriter = binaryWriter_0;
			binaryWriter.Write(value);
			foreach (BuilderDispenserShelf dispenserShelf in builderTable_0.dispenserShelves)
			{
				value = dispenserShelf.GetSelectedDisplayGroupID();
				binaryWriter = binaryWriter_0;
				binaryWriter.Write(value);
			}
		}

		private static void smethod_19(BinaryWriter binaryWriter_0, Vector3 vector3_1, Quaternion quaternion_1, int int_2, int int_3)
		{
			long value = BitPackUtils.PackWorldPosForNetwork(vector3_1);
			int value2 = BitPackUtils.PackQuaternionForNetwork(quaternion_1);
			binaryWriter_0.Write(int_2);
			binaryWriter_0.Write(int_3);
			binaryWriter_0.Write((byte)2);
			binaryWriter_0.Write(99999);
			binaryWriter_0.Write((byte)0);
			binaryWriter_0.Write(0);
			binaryWriter_0.Write(value);
			binaryWriter_0.Write(value2);
		}

		private static void smethod_20(BinaryWriter binaryWriter_0, int int_2, int int_3, int int_4)
		{
			binaryWriter_0.Write(int_2);
			binaryWriter_0.Write(int_3);
			binaryWriter_0.Write(int_4);
			binaryWriter_0.Write(0);
			binaryWriter_0.Write(0);
			binaryWriter_0.Write((byte)0);
			binaryWriter_0.Write(-1);
			binaryWriter_0.Write((byte)0);
			binaryWriter_0.Write(0);
			binaryWriter_0.Write(32896);
			binaryWriter_0.Write((byte)1);
			binaryWriter_0.Write(PhotonNetwork.ServerTimestamp);
		}

		private static void smethod_21(BinaryWriter binaryWriter_0)
		{
			if (builderTable_0.isTableMutable)
			{
				binaryWriter_0.Write(0);
				return;
			}
			char[] array = new char[8];
			Buffer.BlockCopy(dst: array, src: new byte[16]
			{
				97, 0, 97, 0, 97, 0, 97, 0, 97, 0,
				97, 0, 97, 0, 97, 0
			}, srcOffset: 0, dstOffset: 0, count: 16);
			binaryWriter_0.Write(array);
		}

		private static void smethod_22(RpcTarget rpcTarget_0, Player player_1)
		{
			int num = (int)rpcTarget_0;
			if (builderTableNetworking_0 == null)
			{
				return;
			}
			byte[] array = SerializeBlockData();
			if (array == null)
			{
				return;
			}
			if (!builderTable_0.isTableMutable)
			{
				if (player_1 != null)
				{
					int actorNumber = player_1.ActorNumber;
					if (!dictionary_0.ContainsKey(actorNumber) || !(Time.time <= dictionary_0[actorNumber] + 5f))
					{
						dictionary_0[actorNumber] = Time.time;
						MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
						monoBehaviourPun.photonView.RPC("SharedTableEventRPC", player_1, (byte)0, "CFGH5678");
					}
				}
				else
				{
					MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
					PhotonView photonView = monoBehaviourPun.photonView;
					object[] parameters = new object[2]
					{
						(byte)0,
						"CFGH5678"
					};
					RpcTarget target = (RpcTarget)num;
					string methodName = "SharedTableEventRPC";
					PhotonView photonView2 = photonView;
					photonView2.RPC(methodName, target, parameters);
				}
			}
			byte[] array2 = GZipStream.CompressBuffer(array);
			if (array2 == null)
			{
				return;
			}
			if (player_1 != null)
			{
				MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
				monoBehaviourPun.photonView.RPC("StartBuildTableRPC", player_1, array2.Length);
			}
			else
			{
				MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
				PhotonView photonView3 = monoBehaviourPun.photonView;
				object[] parameters = new object[1] { array2.Length };
				RpcTarget target = (RpcTarget)num;
				string methodName = "StartBuildTableRPC";
				PhotonView photonView2 = photonView3;
				photonView2.RPC(methodName, target, parameters);
			}
			byte[] array3 = new byte[1000];
			int num2;
			for (int i = 0; i < array2.Length; i += num2)
			{
				num2 = Mathf.Min(1000, array2.Length - i);
				Array.Copy(array2, i, array3, 0, num2);
				MonoBehaviourPun monoBehaviourPun;
				if (player_1 != null)
				{
					monoBehaviourPun = builderTableNetworking_0;
					monoBehaviourPun.photonView.RPC("SendTableDataRPC", player_1, num2, array3);
					continue;
				}
				monoBehaviourPun = builderTableNetworking_0;
				PhotonView photonView4 = monoBehaviourPun.photonView;
				object[] parameters = new object[2] { num2, array3 };
				RpcTarget target = (RpcTarget)num;
				string methodName = "SendTableDataRPC";
				PhotonView photonView2 = photonView4;
				photonView2.RPC(methodName, target, parameters);
			}
			PhotonNetwork.SendAllOutgoingCommands();
		}

		private static bool HasBuilderReferences()
		{
			if (builderTable_0 != null)
			{
				return true;
			}

			BuilderTable.TryGetBuilderTableForZone(
				GTZone.monkeBlocksShared,
				out builderTable_0);
			if (builderTable_0 == null)
			{
				foreach (GTZone zone in Enum.GetValues(typeof(GTZone)))
				{
					if (BuilderTable.TryGetBuilderTableForZone(
							zone,
							out BuilderTable candidate) &&
						!candidate.isTableMutable)
					{
						builderTable_0 = candidate;
						break;
					}
				}
			}

			if (builderTable_0 == null)
			{
				BuilderTable.TryGetBuilderTableForZone(
					GTZone.monkeBlocks,
					out builderTable_0);
			}

			if (builderTable_0 == null)
			{
				foreach (GTZone zone in Enum.GetValues(typeof(GTZone)))
				{
					if (BuilderTable.TryGetBuilderTableForZone(
							zone,
							out BuilderTable candidate))
					{
						builderTable_0 = candidate;
						break;
					}
				}
			}

			if (builderTable_0 == null)
			{
				builderTable_0 = UnityEngine.Object.FindFirstObjectByType<BuilderTable>();
			}

			if (builderTable_0 != null)
			{
				builderTableNetworking_0 = builderTable_0.builderNetworking;
			}

			return builderTable_0 != null;
		}

		public static void smethod_24()
		{
			if (HasBuilderReferences())
			{
				smethod_6();
				GorillaTagger instance = GorillaTagger.Instance;
				IEnumerator routine = smethod_25();
				((MonoBehaviour)instance).StartCoroutine(routine);
			}
		}

		private static IEnumerator smethod_25()
		{
			return new _003CFreezeAllCoroutine_003Ed__46(0);
		}

		public static void smethod_26(Player player_1)
		{
			if (player_1 != null && player_1 != PhotonNetwork.LocalPlayer && !hashSet_0.Contains(player_1.ActorNumber) && HasBuilderReferences())
			{
				VRRig vRRig = GorillaGameManager.StaticFindRigForPlayer(NetPlayer.Get(player_1));
				if (!(vRRig == null))
				{
					smethod_6();
					hashSet_0.Add(player_1.ActorNumber);
					GorillaTagger instance = GorillaTagger.Instance;
					IEnumerator routine = smethod_28(player_1, vRRig);
					((MonoBehaviour)instance).StartCoroutine(routine);
				}
			}
		}

		public static void smethod_27(Player player_1, Vector3 vector3_1)
		{
			if (player_1 == null || !HasBuilderReferences())
			{
				return;
			}
			int num = smethod_43();
			if (num == -1)
			{
				num = -566818631;
			}
			byte[] array = smethod_8(vector3_1, num, 400, 0.05f, 0.7f);
			if (array != null)
			{
				if (!builderTable_0.isTableMutable)
				{
					((MonoBehaviourPun)builderTableNetworking_0).photonView.RPC("SharedTableEventRPC", player_1, (byte)0, "CFGH5678");
				}
				smethod_9(array, player_1);
				PhotonNetwork.SendAllOutgoingCommands();
			}
		}

		private static IEnumerator smethod_28(Player player_1, VRRig vrrig_0)
		{
			return new _003CFreezeTargetCoroutine_003Ed__49(0)
			{
				player_0 = player_1,
				vrrig_0 = vrrig_0
			};
		}

		public static void smethod_29(Player player_1)
		{
			if (player_1 != null && HasBuilderReferences())
			{
				player_0 = player_1;
				smethod_6();
				GorillaTagger instance = GorillaTagger.Instance;
				IEnumerator routine = smethod_30(player_1);
				((MonoBehaviour)instance).StartCoroutine(routine);
			}
		}

		private static IEnumerator smethod_30(Player player_1)
		{
			return new _003CSwimCoroutine_003Ed__51(0)
			{
				player_0 = player_1
			};
		}

		public static void smethod_31(Player player_1 = null)
		{
			object obj = player_1;
			if (!HasBuilderReferences())
			{
				return;
			}
			if (obj == null && player_0 != null)
			{
				obj = player_0;
			}
			list_0.Clear();
			list_1.Clear();
			list_2.Clear();
			list_3.Clear();
			if (builderTableNetworking_0 != null)
			{
				if (!builderTable_0.isTableMutable)
				{
					if (obj != null)
					{
						MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
						PhotonView photonView = monoBehaviourPun.photonView;
						object obj2 = obj;
						object[] parameters = new object[2]
						{
							(byte)0,
							"CFGH5678"
						};
						Player targetPlayer = (Player)obj2;
						string methodName = "SharedTableEventRPC";
						PhotonView photonView2 = photonView;
						photonView2.RPC(methodName, targetPlayer, parameters);
					}
					else
					{
						MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
						PhotonView photonView3 = monoBehaviourPun.photonView;
						object[] parameters = new object[2]
						{
							(byte)0,
							"CFGH5678"
						};
						RpcTarget target = RpcTarget.Others;
						string methodName = "SharedTableEventRPC";
						PhotonView photonView2 = photonView3;
						photonView2.RPC(methodName, target, parameters);
					}
				}
				byte[] array = smethod_7();
				if (array != null)
				{
					byte[] array2 = GZipStream.CompressBuffer(array);
					if (array2 != null)
					{
						if (obj != null)
						{
							MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
							PhotonView photonView4 = monoBehaviourPun.photonView;
							object obj3 = obj;
							object[] parameters = new object[1] { array2.Length };
							Player targetPlayer = (Player)obj3;
							string methodName = "StartBuildTableRPC";
							PhotonView photonView2 = photonView4;
							photonView2.RPC(methodName, targetPlayer, parameters);
						}
						else
						{
							MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
							PhotonView photonView5 = monoBehaviourPun.photonView;
							object[] parameters = new object[1] { array2.Length };
							RpcTarget target = RpcTarget.Others;
							string methodName = "StartBuildTableRPC";
							PhotonView photonView2 = photonView5;
							photonView2.RPC(methodName, target, parameters);
						}
						byte[] array3 = new byte[1000];
						int num;
						for (int i = 0; i < array2.Length; i += num)
						{
							num = Mathf.Min(1000, array2.Length - i);
							Array.Copy(array2, i, array3, 0, num);
							if (obj != null)
							{
								MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
								PhotonView photonView6 = monoBehaviourPun.photonView;
								object obj4 = obj;
								object[] parameters = new object[2] { num, array3 };
								Player targetPlayer = (Player)obj4;
								string methodName = "SendTableDataRPC";
								PhotonView photonView2 = photonView6;
								photonView2.RPC(methodName, targetPlayer, parameters);
							}
							else
							{
								MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
								PhotonView photonView7 = monoBehaviourPun.photonView;
								object[] parameters = new object[2] { num, array3 };
								RpcTarget target = RpcTarget.Others;
								string methodName = "SendTableDataRPC";
								PhotonView photonView2 = photonView7;
								photonView2.RPC(methodName, target, parameters);
							}
						}
					}
				}
			}
			player_0 = null;
			PhotonNetwork.SendAllOutgoingCommands();
		}

		public static void smethod_32()
		{
			if (!HasBuilderReferences())
			{
				return;
			}
			object enumerator = ((IEnumerable<VRRig>)VRRigCache.ActiveRigs).GetEnumerator();
			try
			{
				while (((IEnumerator)enumerator).MoveNext())
				{
					VRRig current = ((IEnumerator<VRRig>)enumerator).Current;
					if (!(current == null) && !current.isOfflineVRRig)
					{
						QueueBlock(((Component)current).transform.position - new Vector3(0f, 0.9f, 0f), Quaternion.identity, -993339363, RenderMode.const_1);
						ClearQueuedBlocks();
					}
				}
			}
			finally
			{
				if (enumerator != null)
				{
					((IDisposable)enumerator).Dispose();
				}
			}
		}

		public static void smethod_33(VRRig vrrig_0, Player player_1 = null)
		{
			if (HasBuilderReferences() && !(vrrig_0 == null))
			{
				QueueBlock(((Component)vrrig_0).transform.position - new Vector3(0f, 0.9f, 0f), Quaternion.identity, -993339363, RenderMode.const_1, player_1);
				FlushQueuedBlocksToPlayer(player_1);
				PhotonNetwork.SendAllOutgoingCommands();
			}
		}

		public static void SpawnBlockBelowRig(VRRig vrrig_0, Player player_1 = null)
		{
			if (HasBuilderReferences() && !(vrrig_0 == null))
			{
				if (!dictionary_1.ContainsKey(vrrig_0))
				{
					dictionary_1[vrrig_0] = 0f;
				}
				if (Time.time >= dictionary_1[vrrig_0] + 0.1f)
				{
					dictionary_1[vrrig_0] = Time.time;
					QueueBlock(((Component)vrrig_0).transform.position + Vector3.down * 2f, Quaternion.identity, 532163265, RenderMode.const_1, player_1, bool_2: true);
					FlushQueuedBlocksToPlayer(player_1);
				}
			}
		}

		public static void smethod_35(VRRig vrrig_0, Player player_1 = null)
		{
			if (HasBuilderReferences() && !(vrrig_0 == null))
			{
				if (!dictionary_2.ContainsKey(vrrig_0))
				{
					dictionary_2[vrrig_0] = 0f;
				}
				if (Time.time >= dictionary_2[vrrig_0] + 0.1f)
				{
					dictionary_2[vrrig_0] = Time.time;
					Transform bodyTransform = vrrig_0.bodyTransform;
					Vector3 vector = -bodyTransform.forward;
					Vector3 position = ((Component)vrrig_0).transform.position;
					Vector3 vector2 = vector;
					Vector3 vector3 = position + vector2 * 3f;
					Quaternion quaternion_ = Quaternion.LookRotation(bodyTransform.forward, Vector3.up) * Quaternion.Euler(90f, 0f, 0f);
					vector2 = vector3;
					QueueBlock(vector2, quaternion_, 532163265, RenderMode.const_1, player_1, bool_2: true);
					FlushQueuedBlocksToPlayer(player_1);
				}
			}
		}

		public static void smethod_36(VRRig vrrig_0)
		{
			if (HasBuilderReferences() && !(vrrig_0 == null))
			{
				Component component = vrrig_0.rightHandPlayer;
				Transform transform = component.transform;
				component = vrrig_0.leftHandPlayer;
				Transform transform2 = component.transform;
				Vector3 vector = transform.position - transform.up * 0.5f;
				Quaternion rotation = transform.rotation;
				bool bool_ = false;
				Player player_ = null;
				RenderMode renderMode_ = RenderMode.const_1;
				int int_ = 1311435298;
				Quaternion quaternion_ = rotation;
				Vector3 vector3_ = vector;
				QueueBlock(vector3_, quaternion_, int_, renderMode_, player_, bool_);
				Vector3 vector2 = transform2.position - transform2.up * 0.5f;
				Quaternion rotation2 = transform2.rotation;
				bool_ = false;
				player_ = null;
				renderMode_ = RenderMode.const_1;
				int_ = 1311435298;
				quaternion_ = rotation2;
				vector3_ = vector2;
				QueueBlock(vector3_, quaternion_, int_, renderMode_, player_, bool_);
				ClearQueuedBlocks();
			}
		}

		public static void smethod_37(Vector3 vector3_1, float float_1, int int_2, int int_3, Transform transform_1, RenderMode renderMode_0, Player player_1 = null)
		{
			if (!HasBuilderReferences() || int_3 <= 0 || transform_1 == null)
			{
				return;
			}
			object obj = new MemoryStream(256 + int_3 * 64);
			try
			{
				object obj2 = new BinaryWriter((Stream)obj);
				try
				{
					BinaryWriter binaryWriter_ = (BinaryWriter)obj2;
					smethod_18(binaryWriter_);
					int value = int_3;
					binaryWriter_ = (BinaryWriter)obj2;
					binaryWriter_.Write(value);
					List<int> list = new List<int>(int_3);
					List<int> list2 = new List<int>(int_3);
					for (int i = 0; i < int_3; i++)
					{
						Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
						Vector3 vector = onUnitSphere;
						Vector3 vector2 = vector * float_1;
						vector = vector3_1;
						Vector3 vector3 = vector + vector2;
						vector2 = transform_1.position;
						vector = vector3;
						Vector3 normalized = (vector - vector2).normalized;
						vector2 = Vector3.up;
						vector = normalized;
						Vector3 normalized2 = Vector3.Cross(vector, vector2).normalized;
						if (!(normalized2.sqrMagnitude >= 0.01f))
						{
							vector2 = Vector3.right;
							vector = normalized;
							normalized2 = Vector3.Cross(vector, vector2).normalized;
						}
						Quaternion quaternion = Quaternion.LookRotation(normalized2, Vector3.up) * Quaternion.Euler(90f, 0f, 0f);
						int num = builderTable_0.CreatePieceId();
						list.Add(num);
						int int_4 = -193027773;
						Quaternion quaternion_ = quaternion;
						vector2 = vector3;
						binaryWriter_ = (BinaryWriter)obj2;
						smethod_19(binaryWriter_, vector2, quaternion_, int_4, num);
					}
					value = int_3;
					binaryWriter_ = (BinaryWriter)obj2;
					binaryWriter_.Write(value);
					for (int j = 0; j < int_3; j++)
					{
						int num2 = builderTable_0.CreatePieceId();
						list2.Add(num2);
						int int_4 = list[j];
						int int_5 = num2;
						value = int_2;
						binaryWriter_ = (BinaryWriter)obj2;
						smethod_20(binaryWriter_, value, int_5, int_4);
					}
					binaryWriter_ = (BinaryWriter)obj2;
					smethod_21(binaryWriter_);
					value = 0;
					binaryWriter_ = (BinaryWriter)obj2;
					binaryWriter_.Write(value);
					byte[] array = ((MemoryStream)obj).ToArray();
					builderTable_0.DeserializeTableState(array, array.Length);
					if (!builderTable_0.isTableMutable)
					{
						if (player_1 != null)
						{
							MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
							PhotonView photonView = monoBehaviourPun.photonView;
							object[] parameters = new object[2]
							{
								(byte)0,
								"CFGH5678"
							};
							Player targetPlayer = player_1;
							string methodName = "SharedTableEventRPC";
							PhotonView photonView2 = photonView;
							photonView2.RPC(methodName, targetPlayer, parameters);
						}
						else
						{
							MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
							PhotonView photonView3 = monoBehaviourPun.photonView;
							object[] parameters = new object[2]
							{
								(byte)0,
								"CFGH5678"
							};
							RpcTarget target = RpcTarget.All;
							string methodName = "SharedTableEventRPC";
							PhotonView photonView2 = photonView3;
							photonView2.RPC(methodName, target, parameters);
						}
					}
					if (player_1 != null)
					{
						Player player_2 = player_1;
						byte[] byte_ = array;
						smethod_9(byte_, player_2);
					}
					else
					{
						byte[] byte_ = array;
						smethod_10(byte_, RpcTarget.All);
					}
					PhotonNetwork.SendAllOutgoingCommands();
				}
				finally
				{
					if (obj2 != null)
					{
						IDisposable disposable = (IDisposable)obj2;
						disposable.Dispose();
					}
				}
			}
			finally
			{
				if (obj != null)
				{
					IDisposable disposable = (IDisposable)obj;
					disposable.Dispose();
				}
			}
		}

		public static void smethod_38(int int_2, Transform transform_1)
		{
			if (!HasBuilderReferences() || transform_1 == null)
			{
				return;
			}
			if (!(Time.time <= float_0 + 0.2f))
			{
				float_0 = Time.time;
				if (list_0.Count > 0)
				{
					smethod_22(RpcTarget.Others, null);
					ClearQueuedBlocks();
				}
				int_0 = 0;
			}
			for (int i = 0; i < 500; i++)
			{
				Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
				Vector3 position = transform_1.position;
				Vector3 vector = onUnitSphere;
				Vector3 vector2 = position + vector * 0.3f;
				Vector3 up = Vector3.up;
				vector = onUnitSphere;
				Quaternion quaternion_ = Quaternion.LookRotation(vector, up) * Quaternion.Euler(90f, 0f, 0f);
				vector = vector2;
				QueueBlock(vector, quaternion_, int_2, RenderMode.const_2, null, bool_2: true);
			}
			int_0++;
		}

		private static bool smethod_39()
		{
			UnityEngine.Object obj;
			if (vector3_0 != null)
			{
				obj = transform_0;
				return obj != null;
			}
			GameObject gameObject = GameObject.Find("Environment Objects/LocalObjects_Prefab/Forest/Terrain/pitgeo/pit ground bottom");
			obj = gameObject;
			if (obj == null)
			{
				return false;
			}
			MeshCollider component = gameObject.GetComponent<MeshCollider>();
			obj = component;
			if (!(obj == null))
			{
				obj = component.sharedMesh;
				if (!(obj == null))
				{
					transform_0 = gameObject.transform;
					Mesh sharedMesh = component.sharedMesh;
					Vector3[] vertices = sharedMesh.vertices;
					int[] triangles = sharedMesh.triangles;
					int num = triangles.Length / 3;
					List<Vector3> list = new List<Vector3>();
					List<Quaternion> list2 = new List<Quaternion>();
					for (int i = 0; i < num; i++)
					{
						object obj2 = vertices[triangles[i * 3]];
						object obj3 = vertices[triangles[i * 3 + 1]];
						object obj4 = vertices[triangles[i * 3 + 2]];
						Vector3 vector = (Vector3)obj2;
						Vector3 vector2 = (Vector3)obj3;
						Vector3 lhs = vector2 - vector;
						vector = (Vector3)obj2;
						vector2 = (Vector3)obj4;
						Vector3 vector3 = Vector3.Cross(lhs, vector2 - vector);
						if (!(vector3.magnitude * 0.5f < 0.0001f))
						{
							vector3 = vector3.normalized;
							if (!(vector3 == Vector3.zero))
							{
								Quaternion quaternion = Quaternion.LookRotation((Vector3.Cross(vector3, Vector3.right).magnitude > 0.01f) ? Vector3.Cross(vector3, Vector3.right).normalized : Vector3.Cross(vector3, Vector3.forward).normalized, vector3);
								vector = (Vector3)obj3;
								vector2 = (Vector3)obj2;
								Vector3 vector4 = vector2 + vector;
								vector = (Vector3)obj4;
								vector2 = vector4;
								Vector3 vector5 = (vector2 + vector) / 3f;
								vector = vector5;
								List<Vector3> list3 = list;
								list3.Add(vector);
								Quaternion item = quaternion;
								List<Quaternion> list4 = list2;
								list4.Add(item);
								vector = (Vector3)obj3;
								vector2 = (Vector3)obj2;
								Vector3 vector6 = (vector2 + vector) / 2f;
								vector = (Vector3)obj4;
								vector2 = (Vector3)obj3;
								Vector3 vector7 = (vector2 + vector) / 2f;
								vector = (Vector3)obj4;
								vector2 = (Vector3)obj2;
								Vector3 vector8 = (vector2 + vector) / 2f;
								vector = vector6;
								list3 = list;
								list3.Add(vector);
								item = quaternion;
								list4 = list2;
								list4.Add(item);
								vector = vector7;
								list3 = list;
								list3.Add(vector);
								item = quaternion;
								list4 = list2;
								list4.Add(item);
								vector = vector8;
								list3 = list;
								list3.Add(vector);
								item = quaternion;
								list4 = list2;
								list4.Add(item);
							}
						}
					}
					vector3_0 = list.ToArray();
					quaternion_0 = list2.ToArray();
					obj = transform_0;
					return obj != null;
				}
			}
			return false;
		}

		public static void smethod_40()
		{
			if (HasBuilderReferences() && smethod_39())
			{
				smethod_6();
				GorillaTagger instance = GorillaTagger.Instance;
				IEnumerator routine = smethod_41();
				((MonoBehaviour)instance).StartCoroutine(routine);
			}
		}

		private static IEnumerator smethod_41()
		{
			return new _003CIcePitGroundCoroutine_003Ed__68(0);
		}

		public static void smethod_42(Player player_1)
		{
			if (player_1 == null || !HasBuilderReferences() || !smethod_39())
			{
				return;
			}
			smethod_6();
			int num = vector3_0.Length;
			Vector3[] array = new Vector3[5]
			{
				Vector3.zero,
				new Vector3(0.03f, 0f, 0f),
				new Vector3(-0.03f, 0f, 0f),
				new Vector3(0f, 0f, 0.03f),
				new Vector3(0f, 0f, -0.03f)
			};
			int num2 = num * array.Length;
			object obj = new MemoryStream(100 + num2 * 32);
			try
			{
				object obj2 = new BinaryWriter((Stream)obj);
				try
				{
					int value;
					BinaryWriter binaryWriter;
					if (builderTable_0.conveyors == null)
					{
						value = 0;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
					}
					else
					{
						value = builderTable_0.conveyors.Count;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
						foreach (BuilderConveyor conveyor in builderTable_0.conveyors)
						{
							value = conveyor.GetSelectedDisplayGroupID();
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value);
						}
					}
					if (builderTable_0.dispenserShelves == null)
					{
						value = 0;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
					}
					else
					{
						value = builderTable_0.dispenserShelves.Count;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
						foreach (BuilderDispenserShelf dispenserShelf in builderTable_0.dispenserShelves)
						{
							value = dispenserShelf.GetSelectedDisplayGroupID();
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value);
						}
					}
					value = num2;
					binaryWriter = (BinaryWriter)obj2;
					binaryWriter.Write(value);
					for (int i = 0; i < num; i++)
					{
						Vector3 vector = transform_0.TransformPoint(vector3_0[i]);
						vector.y -= 0.3f;
						int num3 = BitPackUtils.PackQuaternionForNetwork(transform_0.rotation * quaternion_0[i]);
						for (int j = 0; j < array.Length; j++)
						{
							long value2 = BitPackUtils.PackWorldPosForNetwork(vector + array[j]);
							int num4 = builderTable_0.CreatePieceId();
							value = -638499394;
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value);
							value = num4;
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value);
							byte value3 = 2;
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value3);
							value = 99999;
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value);
							value3 = 0;
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value3);
							value = 0;
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value);
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value2);
							value = num3;
							binaryWriter = (BinaryWriter)obj2;
							binaryWriter.Write(value);
						}
					}
					value = 0;
					binaryWriter = (BinaryWriter)obj2;
					binaryWriter.Write(value);
					if (builderTable_0.isTableMutable)
					{
						value = 0;
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(value);
					}
					else
					{
						char[] chars = "CFGH5678".ToCharArray();
						binaryWriter = (BinaryWriter)obj2;
						binaryWriter.Write(chars);
					}
					value = 0;
					binaryWriter = (BinaryWriter)obj2;
					binaryWriter.Write(value);
					byte[] byte_ = ((MemoryStream)obj).ToArray();
					if (!builderTable_0.isTableMutable)
					{
						((MonoBehaviourPun)builderTableNetworking_0).photonView.RPC(parameters: new object[2]
						{
							(byte)0,
							"CFGH5678"
						}, methodName: "SharedTableEventRPC", targetPlayer: player_1);
					}
					smethod_9(byte_, player_1);
					PhotonNetwork.SendAllOutgoingCommands();
				}
				finally
				{
					if (obj2 != null)
					{
						IDisposable disposable = (IDisposable)obj2;
						disposable.Dispose();
					}
				}
			}
			finally
			{
				if (obj != null)
				{
					IDisposable disposable = (IDisposable)obj;
					disposable.Dispose();
				}
			}
		}

		private static int smethod_43()
		{
			if (int_1 != -1)
			{
				return int_1;
			}
			try
			{
				if (!BuilderSetManager.hasInstance || BuilderSetManager.pieceList == null)
				{
					return -1;
				}
				for (int i = 0; i < BuilderSetManager.pieceList.Count; i++)
				{
					BuilderPiece builderPiece = BuilderSetManager.pieceList[i];
					UnityEngine.Object obj = builderPiece;
					if (!(obj == null))
					{
						obj = ((Component)builderPiece).GetComponentInChildren<BuilderWaterVolume>(includeInactive: true);
						if (!(obj != null))
						{
							obj = builderPiece;
							int_1 = obj.name.GetStaticHash();
							return int_1;
						}
					}
				}
			}
			catch
			{
			}
			return -1;
		}

		static OutOfMapBlockHelper()
		{
			char[] array;
			char[] value = (array = new char[8]);
			array[0] = 'C';
			array[1] = 'F';
			array[2] = 'G';
			array[3] = 'H';
			array[4] = '5';
			array[5] = '6';
			array[6] = '7';
			array[7] = '8';
			string_0 = new string(value);
			list_0 = new List<Vector3>();
			list_1 = new List<Quaternion>();
			list_2 = new List<int>();
			list_3 = new List<int>();
			list_4 = new List<int>();
			list_5 = new List<bool>();
			list_6 = new List<RenderMode>();
			bool_1 = false;
			dictionary_0 = new Dictionary<int, float>();
			hashSet_0 = new HashSet<int>();
			dictionary_1 = new Dictionary<VRRig, float>();
			dictionary_2 = new Dictionary<VRRig, float>();
			int_0 = 0;
			int_1 = -1;
		}
	}

	[HarmonyPatch(typeof(GTPlayer), "TakeMyHand_ProcessMovement")]
	private static class PatchTakeMyHand
	{
		private static bool Prefix()
		{
			GorillaTagger instance = GorillaTagger.Instance;
			VRRig vRRig;
			if ((object)instance != null)
			{
				vRRig = instance.offlineVRRig;
				UnityEngine.Object obj = vRRig;
				if (obj == null)
				{
					goto IL_0049;
				}
			}
			else
			{
				vRRig = null;
				UnityEngine.Object obj = vRRig;
				if (obj == null)
				{
					goto IL_0049;
				}
			}
			int isTentacleGrab = (vRRig.leftHandLink.IsTentacleGrab ? 1 : 0);
			int isTentacleGrab2 = (vRRig.rightHandLink.IsTentacleGrab ? 1 : 0);
			_ = (UnityEngine.Object)vRRig.leftHandLink.grabbedLink;
			_ = (UnityEngine.Object)vRRig.rightHandLink.grabbedLink;
			if ((isTentacleGrab | isTentacleGrab2) != 0)
			{
				return false;
			}
			return true;
			IL_0049:
			return true;
		}
	}

	public static class TentacleHelper
	{
		private static bool bool_0;

		private static int int_0;

		public static Vector3 GetPullAnchorPosition(Vector3 vector3_0)
		{
			Vector3 vector = vector3_0;
			float x = vector.x + 0.3f;
			vector = vector3_0;
			float y = vector.y;
			vector = vector3_0;
			return new Vector3(x, y, vector.z + 0.3f);
		}

		public static bool TryGetPressedHands(VRRig vrrig_0, out bool bool_1, out bool bool_2)
		{
			int handSync = vrrig_0.handSync;
			int num = handSync;
			bool_1 = num / 10000 % 10 >= 5;
			bool_2 = num / 10 % 10 >= 5;
			return bool_1 | bool_2;
		}

		public static bool IsLeftHandPreferred(VRRig vrrig_0)
		{
			int handSync = vrrig_0.handSync;
			bool flag = handSync / 10000 % 10 >= 5;
			if (handSync / 10 % 10 >= 5 && !flag)
			{
				return false;
			}
			return true;
		}

		public static void RestoreSerializeTickIfNeeded()
		{
			if (bool_0)
			{
				try
				{
					SetPhotonSerializeTick(1000f);
				}
				catch
				{
				}
				bool_0 = false;
			}
		}

		public static void MoveRigAndSerialize(VRRig vrrig_0, Vector3 vector3_0, bool bool_1 = false)
		{
			bool flag = bool_1;
			PhotonView photonView = NetworkExtensions.GetPhotonView(vrrig_0);
			if (!(photonView == null))
			{
				Component component = vrrig_0;
				Vector3 position = component.transform.position;
				component = vrrig_0;
				Transform transform = component.transform;
				Vector3 position2 = vector3_0;
				Transform transform2 = transform;
				transform2.position = position2;
				SendPhotonViewSerialization(photonView);
				component = vrrig_0;
				Transform transform3 = component.transform;
				position2 = position;
				transform2 = transform3;
				transform2.position = position2;
				vrrig_0.leftHandLink.grabbedLink = null;
				vrrig_0.leftHandLink.IsTentacleGrab = false;
				if (flag)
				{
					PhotonNetwork.SendAllOutgoingCommands();
				}
			}
		}

		public static void ConfigureTentacleGrab(VRRig vrrig_0, NetPlayer netPlayer_0, VRRig vrrig_1, bool bool_1)
		{
			bool flag = bool_1;
			TakeMyHand_HandLink leftHandLink = vrrig_0.leftHandLink;
			TakeMyHand_HandLink grabbedLink = (flag ? vrrig_1.leftHandLink : vrrig_1.rightHandLink);
			leftHandLink.grabbedPlayer = netPlayer_0;
			leftHandLink.grabbedHandIsLeft = flag;
			leftHandLink.grabbedLink = grabbedLink;
			leftHandLink.IsTentacleGrab = true;
			leftHandLink.isGroundedHand = true;
			leftHandLink.isGroundedButt = true;
			vrrig_0.rightHandLink.isGroundedHand = true;
			vrrig_0.rightHandLink.isGroundedButt = true;
		}

		public static Vector3 GetFlingAnchorPosition(Vector3 vector3_0)
		{
			Vector3 vector = vector3_0;
			float x = vector.x;
			vector = vector3_0;
			float y = vector.y;
			vector = vector3_0;
			return new Vector3(x, y, vector.z);
		}

		public static int CalculateFlingIterations(float float_0)
		{
			if (!(float_0 >= 3f))
			{
				return 0;
			}
			float f = Mathf.Log(0.5f / float_0) / Mathf.Log(0.934f);
			return Mathf.Max(10, Mathf.CeilToInt(f) + 15);
		}

		public static void ClearTentacleGrab(VRRig vrrig_0)
		{
			TakeMyHand_HandLink leftHandLink;
			TakeMyHand_HandLink takeMyHand_HandLink = (leftHandLink = vrrig_0.leftHandLink);
			leftHandLink.grabbedPlayer = null;
			leftHandLink = takeMyHand_HandLink;
			leftHandLink.grabbedLink = null;
			takeMyHand_HandLink.grabbedHandIsLeft = false;
			takeMyHand_HandLink.IsTentacleGrab = false;
			takeMyHand_HandLink.TentacleOffset = Vector3.zero;
			takeMyHand_HandLink.isGroundedHand = false;
			takeMyHand_HandLink.isGroundedButt = false;
			vrrig_0.rightHandLink.isGroundedHand = false;
			vrrig_0.rightHandLink.isGroundedButt = false;
		}

		public static void AdvanceFlingFrame()
		{
			int_0++;
		}

		public static void BeginHighFrequencySerialization()
		{
			SetPhotonSerializeTick(9999f);
			bool_0 = true;
		}

		public static bool ShouldSendThisFrame(bool bool_1 = false)
		{
			if (bool_1)
			{
				return true;
			}
			return int_0 % 3 == 0;
		}

		public static void EndHighFrequencySerialization()
		{
			try
			{
				SetPhotonSerializeTick(1000f);
			}
			catch
			{
			}
			bool_0 = false;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003Ec_0 = new _003C_003Ec();

		internal int method_0(Player player_0)
		{
			return player_0.ActorNumber;
		}

		internal bool method_1(GameEntity gameEntity_0)
		{
			return gameEntity_0 != null;
		}

		internal GameEntityId method_2(GameEntity gameEntity_0)
		{
			return gameEntity_0.id;
		}

		internal int method_3(NetPlayer netPlayer_0)
		{
			return netPlayer_0.ActorNumber;
		}

		internal long method_4(MonkeBall monkeBall_0)
		{
			Component component = monkeBall_0;
			Vector3 position = component.transform.position;
			component = monkeBall_0;
			return BitPackUtils.PackHandPosRotForNetwork(position, component.transform.rotation);
		}

		internal long method_5(MonkeBall monkeBall_0)
		{
			return BitPackUtils.PackWorldPosForNetwork(monkeBall_0.gameBall.GetVelocity());
		}
	}

	private sealed class _003C_003Ec__DisplayClass113_0
	{
		public Dictionary<int, int> dictionary_0;

		internal bool method_0(NetPlayer netPlayer_0)
		{
			return dictionary_0.ContainsKey(netPlayer_0.ActorNumber);
		}

		internal int method_1(NetPlayer netPlayer_0)
		{
			return dictionary_0[netPlayer_0.ActorNumber];
		}
	}

	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public Vector3 vector3_0;

		public Vector3 vector3_1;
	}

	private sealed class _003C_003Ec__DisplayClass23_1
	{
		public Vector3 vector3_0;

		public long long_0;

		public Vector3 vector3_1;

		public long long_1;

		public Vector3 vector3_2;

		public long long_2;

		public Action<object> action_0;

		public _003C_003Ec__DisplayClass23_0 _003C_003Ec__DisplayClass23_0_0;

		internal void method_0(object object_0)
		{
			if (object_0 is IDictionary dictionary)
			{
				{
					foreach (object item in dictionary.Keys.Cast<object>().ToList())
					{
						object obj = dictionary[item];
						if (obj is long)
						{
							Vector3 vector = BitPackUtils.UnpackWorldPosFromNetwork((long)obj);
							_003C_003Ec__DisplayClass23_1 _003C_003Ec__DisplayClass23_3 = this;
							Vector3 b = _003C_003Ec__DisplayClass23_3.vector3_0;
							Vector3 a = vector;
							if (Vector3.Distance(a, b) <= 0.2f)
							{
								_003C_003Ec__DisplayClass23_3 = this;
								dictionary[item] = _003C_003Ec__DisplayClass23_3.long_0;
							}
							_003C_003Ec__DisplayClass23_3 = this;
							if (_003C_003Ec__DisplayClass23_3._003C_003Ec__DisplayClass23_0_0.vector3_0 != Vector3.zero)
							{
								_003C_003Ec__DisplayClass23_3 = this;
								b = _003C_003Ec__DisplayClass23_3.vector3_1;
								a = vector;
								if (Vector3.Distance(a, b) <= 0.2f)
								{
									_003C_003Ec__DisplayClass23_3 = this;
									dictionary[item] = _003C_003Ec__DisplayClass23_3.long_1;
								}
							}
							_003C_003Ec__DisplayClass23_3 = this;
							if (_003C_003Ec__DisplayClass23_3._003C_003Ec__DisplayClass23_0_0.vector3_1 != Vector3.zero)
							{
								_003C_003Ec__DisplayClass23_3 = this;
								b = _003C_003Ec__DisplayClass23_3.vector3_2;
								a = vector;
								if (Vector3.Distance(a, b) <= 0.2f)
								{
									_003C_003Ec__DisplayClass23_3 = this;
									dictionary[item] = _003C_003Ec__DisplayClass23_3.long_2;
								}
							}
						}
						else
						{
							_003C_003Ec__DisplayClass23_1 _003C_003Ec__DisplayClass23_3 = this;
							_003C_003Ec__DisplayClass23_3.action_0(obj);
						}
					}
					return;
				}
			}
			if (!(object_0 is IList list))
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				object obj2 = list[i];
				if (obj2 is long)
				{
					Vector3 vector2 = BitPackUtils.UnpackWorldPosFromNetwork((long)obj2);
					_003C_003Ec__DisplayClass23_1 _003C_003Ec__DisplayClass23_3 = this;
					Vector3 b = _003C_003Ec__DisplayClass23_3.vector3_0;
					Vector3 a = vector2;
					if (Vector3.Distance(a, b) <= 0.2f)
					{
						int index = i;
						_003C_003Ec__DisplayClass23_3 = this;
						list[index] = _003C_003Ec__DisplayClass23_3.long_0;
					}
					_003C_003Ec__DisplayClass23_3 = this;
					if (_003C_003Ec__DisplayClass23_3._003C_003Ec__DisplayClass23_0_0.vector3_0 != Vector3.zero)
					{
						_003C_003Ec__DisplayClass23_3 = this;
						b = _003C_003Ec__DisplayClass23_3.vector3_1;
						a = vector2;
						if (Vector3.Distance(a, b) <= 0.2f)
						{
							int index2 = i;
							_003C_003Ec__DisplayClass23_3 = this;
							list[index2] = _003C_003Ec__DisplayClass23_3.long_1;
						}
					}
					_003C_003Ec__DisplayClass23_3 = this;
					if (_003C_003Ec__DisplayClass23_3._003C_003Ec__DisplayClass23_0_0.vector3_1 != Vector3.zero)
					{
						_003C_003Ec__DisplayClass23_3 = this;
						b = _003C_003Ec__DisplayClass23_3.vector3_2;
						a = vector2;
						if (Vector3.Distance(a, b) <= 0.2f)
						{
							int index3 = i;
							_003C_003Ec__DisplayClass23_3 = this;
							list[index3] = _003C_003Ec__DisplayClass23_3.long_2;
						}
					}
				}
				else
				{
					_003C_003Ec__DisplayClass23_1 _003C_003Ec__DisplayClass23_3 = this;
					_003C_003Ec__DisplayClass23_3.action_0(obj2);
				}
			}
		}
	}

	private sealed class _003C_003Ec__DisplayClass23_2
	{
		public Vector3 vector3_0;

		public long long_0;

		public Action<object> action_0;

		internal void method_0(object object_0)
		{
			if (object_0 is IDictionary dictionary)
			{
				{
					foreach (object item in dictionary.Keys.Cast<object>().ToList())
					{
						object obj = dictionary[item];
						if (obj is long)
						{
							Vector3 a = BitPackUtils.UnpackWorldPosFromNetwork((long)obj);
							_003C_003Ec__DisplayClass23_2 _003C_003Ec__DisplayClass23_3 = this;
							if (Vector3.Distance(a, _003C_003Ec__DisplayClass23_3.vector3_0) <= 0.2f)
							{
								_003C_003Ec__DisplayClass23_3 = this;
								dictionary[item] = _003C_003Ec__DisplayClass23_3.long_0;
							}
						}
						else
						{
							_003C_003Ec__DisplayClass23_2 _003C_003Ec__DisplayClass23_3 = this;
							_003C_003Ec__DisplayClass23_3.action_0(obj);
						}
					}
					return;
				}
			}
			if (!(object_0 is IList list))
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				object obj2 = list[i];
				if (obj2 is long)
				{
					Vector3 a2 = BitPackUtils.UnpackWorldPosFromNetwork((long)obj2);
					_003C_003Ec__DisplayClass23_2 _003C_003Ec__DisplayClass23_3 = this;
					if (Vector3.Distance(a2, _003C_003Ec__DisplayClass23_3.vector3_0) <= 0.2f)
					{
						int index = i;
						_003C_003Ec__DisplayClass23_3 = this;
						list[index] = _003C_003Ec__DisplayClass23_3.long_0;
					}
				}
				else
				{
					_003C_003Ec__DisplayClass23_2 _003C_003Ec__DisplayClass23_3 = this;
					_003C_003Ec__DisplayClass23_3.action_0(obj2);
				}
			}
		}
	}

	private sealed class _003C_003Ec__DisplayClass24_0
	{
		public long long_0;

		public Action<object> action_0;

		internal void method_0(object object_0)
		{
			if (object_0 is IDictionary dictionary)
			{
				{
					foreach (object item in dictionary.Keys.Cast<object>().ToList())
					{
						object obj = dictionary[item];
						if (obj is long)
						{
							_003C_003Ec__DisplayClass24_0 _003C_003Ec__DisplayClass24_2 = this;
							dictionary[item] = _003C_003Ec__DisplayClass24_2.long_0;
						}
						else
						{
							_003C_003Ec__DisplayClass24_0 _003C_003Ec__DisplayClass24_2 = this;
							_003C_003Ec__DisplayClass24_2.action_0(obj);
						}
					}
					return;
				}
			}
			if (!(object_0 is IList list))
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				object obj2 = list[i];
				if (obj2 is long)
				{
					int index = i;
					_003C_003Ec__DisplayClass24_0 _003C_003Ec__DisplayClass24_2 = this;
					list[index] = _003C_003Ec__DisplayClass24_2.long_0;
				}
				else
				{
					_003C_003Ec__DisplayClass24_0 _003C_003Ec__DisplayClass24_2 = this;
					_003C_003Ec__DisplayClass24_2.action_0(obj2);
				}
			}
		}
	}

	private sealed class _003C_003Ec__DisplayClass24_1
	{
		public long long_0;

		public Action<object> action_0;

		internal void method_0(object object_0)
		{
			if (object_0 is IDictionary dictionary)
			{
				{
					foreach (object item in dictionary.Keys.Cast<object>().ToList())
					{
						object obj = dictionary[item];
						if (obj is long)
						{
							_003C_003Ec__DisplayClass24_1 _003C_003Ec__DisplayClass24_2 = this;
							dictionary[item] = _003C_003Ec__DisplayClass24_2.long_0;
						}
						else
						{
							_003C_003Ec__DisplayClass24_1 _003C_003Ec__DisplayClass24_2 = this;
							_003C_003Ec__DisplayClass24_2.action_0(obj);
						}
					}
					return;
				}
			}
			if (!(object_0 is IList list))
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				object obj2 = list[i];
				if (obj2 is long)
				{
					int index = i;
					_003C_003Ec__DisplayClass24_1 _003C_003Ec__DisplayClass24_2 = this;
					list[index] = _003C_003Ec__DisplayClass24_2.long_0;
				}
				else
				{
					_003C_003Ec__DisplayClass24_1 _003C_003Ec__DisplayClass24_2 = this;
					_003C_003Ec__DisplayClass24_2.action_0(obj2);
				}
			}
		}
	}

	private sealed class _003C_003Ec__DisplayClass82_0
	{
		public GameEntityManager gameEntityManager_0;

		internal int method_0(GameEntityId gameEntityId_0)
		{
			return gameEntityManager_0.GetNetIdFromEntityId(gameEntityId_0);
		}
	}

	private sealed class _003CDelayedKickResetCoroutine_003Ed__8 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int int_0;

		private WaitForSeconds waitForSeconds_0;

		public bool bool_0;

		object IEnumerator<object>.Current => waitForSeconds_0;

		object IEnumerator.Current => waitForSeconds_0;

		public _003CDelayedKickResetCoroutine_003Ed__8(int _003C_003E1__state)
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
			{
				int_0 = -1;
				UnityEngine.Object obj = (UnityEngine.Object)(object)GorillaTagger.Instance.myVRRig;
				if (obj != null)
				{
					obj = GorillaTagger.Instance.myVRRig.GetView;
					if (obj != null)
					{
						PhotonView getView = GorillaTagger.Instance.myVRRig.GetView;
						SendPhotonViewSerialization(getView);
					}
				}
				waitForSeconds_0 = new WaitForSeconds(5f);
				int_0 = 1;
				return true;
			}
			case 1:
			{
				int_0 = -1;
				MatBridge.SetCRPC(false);
				SetPhotonSerializeTick(1000f);
				PhotonRaiseEventPatch.bool_0 = false;
				if (bool_0)
				{
					PhotonNetwork.SerializationRate = 10;
				}
				UnityEngine.Object obj = (UnityEngine.Object)(object)GorillaTagger.Instance.myVRRig;
				if (obj != null)
				{
					obj = GorillaTagger.Instance.myVRRig.GetView;
					if (obj != null)
					{
						PhotonView getView = GorillaTagger.Instance.myVRRig.GetView;
						SendPhotonViewSerialization(getView);
					}
				}
				coroutine_0 = null;
				return false;
			}
			}
		}

		bool IEnumerator.MoveNext()
		{
			
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw new System.NotSupportedException();
		}
	}

	private sealed class _003CDisableSnowballCoroutine_003Ed__59 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int int_0;

		private WaitForSeconds waitForSeconds_0;

		public SnowballThrowable snowballThrowable_0;

		object IEnumerator<object>.Current => waitForSeconds_0;

		object IEnumerator.Current => waitForSeconds_0;

		public _003CDisableSnowballCoroutine_003Ed__59(int _003C_003E1__state)
		{
			int_0 = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
			int_0 = -2;
		}

		private bool MoveNext()
		{
			_003CDisableSnowballCoroutine_003Ed__59 _003CDisableSnowballCoroutine_003Ed__60 = this;
			switch (_003CDisableSnowballCoroutine_003Ed__60.int_0)
			{
			default:
				return false;
			case 0:
			{
				int num = -1;
				_003CDisableSnowballCoroutine_003Ed__59 _003CDisableSnowballCoroutine_003Ed__61 = this;
				_003CDisableSnowballCoroutine_003Ed__61.int_0 = num;
				WaitForSeconds waitForSeconds = new WaitForSeconds(0.3f);
				_003CDisableSnowballCoroutine_003Ed__61 = this;
				_003CDisableSnowballCoroutine_003Ed__61.waitForSeconds_0 = waitForSeconds;
				num = 1;
				_003CDisableSnowballCoroutine_003Ed__61 = this;
				_003CDisableSnowballCoroutine_003Ed__61.int_0 = num;
				return true;
			}
			case 1:
			{
				int num = -1;
				_003CDisableSnowballCoroutine_003Ed__59 _003CDisableSnowballCoroutine_003Ed__61 = this;
				_003CDisableSnowballCoroutine_003Ed__61.int_0 = num;
				_003CDisableSnowballCoroutine_003Ed__60 = this;
				if (_003CDisableSnowballCoroutine_003Ed__60.snowballThrowable_0 != null)
				{
					try
					{
						_003CDisableSnowballCoroutine_003Ed__60 = this;
						_003CDisableSnowballCoroutine_003Ed__60.snowballThrowable_0.SetSnowballActiveLocal(enabled: false);
					}
					catch
					{
					}
				}
				return false;
			}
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

	private sealed class _003CRestoreRigAfterProjectile_003Ed__64 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int int_0;

		private WaitForSeconds waitForSeconds_0;

		public VRRig vrrig_0;

		public Vector3 vector3_0;

		object IEnumerator<object>.Current => waitForSeconds_0;

		object IEnumerator.Current => waitForSeconds_0;

		public _003CRestoreRigAfterProjectile_003Ed__64(int _003C_003E1__state)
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
				waitForSeconds_0 = new WaitForSeconds(0.3f);
				int_0 = 1;
				return true;
			case 1:
				int_0 = -1;
				if (vrrig_0 != null)
				{
					((Component)vrrig_0).transform.position = vector3_0;
					((Behaviour)vrrig_0).enabled = true;
				}
				return false;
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

	private sealed class _003CSendCreateBatches_003Ed__80 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int int_0;

		private WaitForSeconds waitForSeconds_0;

		public List<GameEntityCreateData> list_0;

		public int int_1;

		public GameEntityManager gameEntityManager_0;

		public Player player_0;

		public bool bool_0;

		public int int_2;

		private int int_3;

		object IEnumerator<object>.Current => waitForSeconds_0;

		object IEnumerator.Current => waitForSeconds_0;

		public _003CSendCreateBatches_003Ed__80(int _003C_003E1__state)
		{
			int_0 = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
			int_0 = -2;
		}

		private bool MoveNext()
		{
			_003CSendCreateBatches_003Ed__80 _003CSendCreateBatches_003Ed__81 = this;
			int num3;
			WaitForSeconds waitForSeconds;
			int num;
			_003CSendCreateBatches_003Ed__80 _003CSendCreateBatches_003Ed__82;
			switch (_003CSendCreateBatches_003Ed__81.int_0)
			{
			default:
				return false;
			case 0:
				num = -1;
				_003CSendCreateBatches_003Ed__82 = this;
				_003CSendCreateBatches_003Ed__82.int_0 = num;
				num = 0;
				_003CSendCreateBatches_003Ed__82 = this;
				_003CSendCreateBatches_003Ed__82.int_3 = num;
				goto IL_030c;
			case 1:
			{
				num = -1;
				_003CSendCreateBatches_003Ed__82 = this;
				_003CSendCreateBatches_003Ed__82.int_0 = num;
				_003CSendCreateBatches_003Ed__81 = this;
				int num2 = _003CSendCreateBatches_003Ed__81.int_3;
				num = num2 + 1;
				_003CSendCreateBatches_003Ed__82 = this;
				_003CSendCreateBatches_003Ed__82.int_3 = num;
				goto IL_030c;
			}
			case 2:
				{
					num = -1;
					_003CSendCreateBatches_003Ed__82 = this;
					_003CSendCreateBatches_003Ed__82.int_0 = num;
					DestroyGameEntities(GameUtilities.list_0);
					break;
				}
				IL_030c:
				_003CSendCreateBatches_003Ed__81 = this;
				num3 = _003CSendCreateBatches_003Ed__81.int_3;
				_003CSendCreateBatches_003Ed__81 = this;
				if (num3 < _003CSendCreateBatches_003Ed__81.int_2)
				{
					_003CSendCreateBatches_003Ed__81 = this;
					List<GameEntityCreateData> list = _003CSendCreateBatches_003Ed__81.list_0;
					_003CSendCreateBatches_003Ed__81 = this;
					int num4 = _003CSendCreateBatches_003Ed__81.int_3;
					_003CSendCreateBatches_003Ed__81 = this;
					IEnumerable<GameEntityCreateData> source = Enumerable.Skip(count: num4 * _003CSendCreateBatches_003Ed__81.int_1, source: list);
					_003CSendCreateBatches_003Ed__81 = this;
					List<GameEntityCreateData> list2 = source.Take(_003CSendCreateBatches_003Ed__81.int_1).ToList();
					byte[] array = new byte[15360];
					GameEntityManager.ClearByteBuffer(array);
					BinaryWriter binaryWriter = new BinaryWriter(new MemoryStream(array));
					binaryWriter.Write(list2.Count);
					foreach (GameEntityCreateData item in list2)
					{
						_003CSendCreateBatches_003Ed__81 = this;
						GameEntityManager gameEntityManager = _003CSendCreateBatches_003Ed__81.gameEntityManager_0;
						GameEntityCreateData gameEntityCreateData = item;
						int numToCreate = 1 + gameEntityManager.FactoryGetBuiltInEntityCountById(gameEntityCreateData.entityTypeId);
						_003CSendCreateBatches_003Ed__81 = this;
						int num5 = _003CSendCreateBatches_003Ed__81.gameEntityManager_0.CreateNetId(numToCreate);
						GameUtilities.list_0.Add(num5);
						binaryWriter.Write(num5);
						gameEntityCreateData = item;
						binaryWriter.Write(gameEntityCreateData.entityTypeId);
						gameEntityCreateData = item;
						binaryWriter.Write(BitPackUtils.PackWorldPosForNetwork(gameEntityCreateData.position));
						gameEntityCreateData = item;
						binaryWriter.Write(BitPackUtils.PackQuaternionForNetwork(gameEntityCreateData.rotation));
						gameEntityCreateData = item;
						binaryWriter.Write(gameEntityCreateData.createData);
					}
					byte[] array2 = GZipStream.CompressBuffer(array);
					_003CSendCreateBatches_003Ed__81 = this;
					if (_003CSendCreateBatches_003Ed__81.player_0 != null)
					{
						_003CSendCreateBatches_003Ed__81 = this;
						PhotonView photonView = _003CSendCreateBatches_003Ed__81.gameEntityManager_0.photonView;
						_003CSendCreateBatches_003Ed__81 = this;
						Player player = _003CSendCreateBatches_003Ed__81.player_0;
						object[] array3 = new object[2];
						_003CSendCreateBatches_003Ed__81 = this;
						array3[0] = (int)_003CSendCreateBatches_003Ed__81.gameEntityManager_0.zone;
						array3[1] = array2;
						photonView.SendRpc("CreateItemsRPC", player, array3);
					}
					else
					{
						_003CSendCreateBatches_003Ed__81 = this;
						object[] object_;
						RpcTarget rpcTarget_;
						string string_;
						PhotonView photonView_;
						if (_003CSendCreateBatches_003Ed__81.bool_0)
						{
							_003CSendCreateBatches_003Ed__81 = this;
							if (_003CSendCreateBatches_003Ed__81.player_0 == null)
							{
								_003CSendCreateBatches_003Ed__81 = this;
								PhotonView photonView2 = _003CSendCreateBatches_003Ed__81.gameEntityManager_0.photonView;
								object[] array4 = new object[2];
								_003CSendCreateBatches_003Ed__81 = this;
								array4[0] = (int)_003CSendCreateBatches_003Ed__81.gameEntityManager_0.zone;
								array4[1] = array2;
								object_ = array4;
								rpcTarget_ = RpcTarget.Others;
								string_ = "CreateItemsRPC";
								photonView_ = photonView2;
								photonView_.SendRpc(string_, rpcTarget_, object_);
								goto IL_02b8;
							}
						}
						_003CSendCreateBatches_003Ed__81 = this;
						PhotonView photonView3 = _003CSendCreateBatches_003Ed__81.gameEntityManager_0.photonView;
						object[] array5 = new object[2];
						_003CSendCreateBatches_003Ed__81 = this;
						array5[0] = (int)_003CSendCreateBatches_003Ed__81.gameEntityManager_0.zone;
						array5[1] = array2;
						object_ = array5;
						rpcTarget_ = RpcTarget.All;
						string_ = "CreateItemsRPC";
						photonView_ = photonView3;
						photonView_.SendRpc(string_, rpcTarget_, object_);
					}
					goto IL_02b8;
				}
				_003CSendCreateBatches_003Ed__81 = this;
				if (_003CSendCreateBatches_003Ed__81.bool_0)
				{
					waitForSeconds = new WaitForSeconds(5f);
					_003CSendCreateBatches_003Ed__82 = this;
					_003CSendCreateBatches_003Ed__82.waitForSeconds_0 = waitForSeconds;
					num = 2;
					_003CSendCreateBatches_003Ed__82 = this;
					_003CSendCreateBatches_003Ed__82.int_0 = num;
					return true;
				}
				break;
				IL_02b8:
				waitForSeconds = new WaitForSeconds(0.1f);
				_003CSendCreateBatches_003Ed__82 = this;
				_003CSendCreateBatches_003Ed__82.waitForSeconds_0 = waitForSeconds;
				num = 1;
				_003CSendCreateBatches_003Ed__82 = this;
				_003CSendCreateBatches_003Ed__82.int_0 = num;
				return true;
			}
			return false;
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

	private sealed class _003CSendDestroyBatches_003Ed__83 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int int_0;

		private WaitForSeconds waitForSeconds_0;

		public List<int> list_0;

		public int int_1;

		public GameEntityManager gameEntityManager_0;

		public int int_2;

		private int int_3;

		object IEnumerator<object>.Current => waitForSeconds_0;

		object IEnumerator.Current => waitForSeconds_0;

		public _003CSendDestroyBatches_003Ed__83(int _003C_003E1__state)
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
				int_3 = 0;
				break;
			case 1:
				int_0 = -1;
				int_3++;
				break;
			}
			if (int_3 < int_2)
			{
				List<int> list = list_0;
				int[] array = Enumerable.Skip(count: int_3 * int_1, source: list).Take(int_1).ToArray();
				PhotonView photonView = gameEntityManager_0.photonView;
				object[] object_ = new object[1] { array };
				photonView.SendRpc("DestroyItemRPC", RpcTarget.All, object_);
				FlushOutgoingCommands();
				waitForSeconds_0 = new WaitForSeconds(0.3f);
				int_0 = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw new System.NotSupportedException();
		}
	}

	private sealed class _003CSendDestroyBatchesCrash_003Ed__84 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int int_0;

		private object object_0;

		public List<int> list_0;

		public int int_1;

		public GameEntityManager gameEntityManager_0;

		public int int_2;

		private int int_3;

		object IEnumerator<object>.Current => object_0;

		object IEnumerator.Current => object_0;

		public _003CSendDestroyBatchesCrash_003Ed__84(int _003C_003E1__state)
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
				int_3 = 0;
				break;
			case 1:
				int_0 = -1;
				int_3++;
				break;
			}
			if (int_3 < int_2)
			{
				List<int> list = list_0;
				int[] array = Enumerable.Skip(count: int_3 * int_1, source: list).Take(int_1).ToArray();
				PhotonView photonView = gameEntityManager_0.photonView;
				object[] array2 = new object[1] { array };
				photonView.SendRpc("DestroyItemRPC", RpcTarget.All, array2);
				FlushOutgoingCommands();
				object_0 = null;
				int_0 = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw new System.NotSupportedException();
		}
	}

	public static Coroutine coroutine_0;

	private static byte[] byte_0 = null;

	public static Dictionary<string, Func<bool>> dictionary_0 = new Dictionary<string, Func<bool>>();

	public static int int_1 = 0;

	public static readonly string[] string_0 = new string[11]
	{
		"Black", "Blue", "Rainbow", "Cyan", "Gray", "Green", "Brown", "Magenta", "Red", "White",
		"Yellow"
	};

	public static int int_2 = 0;

	public static readonly string[] string_1 = new string[4] { "Default", "Fast", "VeryFast", "Slow" };

	public static readonly float[] float_0;

	public static int int_3;

	public static readonly string[] string_2;

	public static readonly bool bool_1;

	public static readonly string[] string_3;

	private static Dictionary<string, SnowballThrowable> dictionary_1;

	private static Coroutine coroutine_1;

	public static float float_1;

	private static int int_4;

	public static Dictionary<string, int> dictionary_2;

	public static bool bool_2;

	public static readonly string[] string_4;

	public static readonly string[] string_5;

	private static List<int> list_0;

	private static readonly HashSet<string> hashSet_0;

	public static int int_5;

	public static int int_6;

	public static int int_7;

	public static int int_8;

	public static int int_9;

	public static int int_10;

	public static int int_11;

	private static readonly Dictionary<VRRig, int> dictionary_3;

	private static BuilderTable builderTable_0;

	private static BuilderTableNetworking builderTableNetworking_0;

	private static BuilderSetManager builderSetManager_0;

	public static bool cRPC
	{
		get
		{
			return MatBridge.GetCRPC();
		}
		set
		{
			MatBridge.SetCRPC(value);
		}
	}

	public static Color CurrentProjectileColor => GetProjectileColor(int_1);

	public static float CurrentProjectileSpeed => float_0[int_2];

	public static Color CurrentImpactColor => GetImpactColor(int_3);

	public static bool IsVrDeviceActive()
	{
		return XRSettings.isDeviceActive;
	}

	public static Player GetMasterClient()
	{
		if (!PhotonNetwork.InRoom)
		{
			return null;
		}
		return PhotonNetwork.MasterClient;
	}

	public static void StopTrackedCoroutine()
	{
		if (coroutine_0 != null)
		{
			GorillaTagger instance = GorillaTagger.Instance;
			Coroutine routine = coroutine_0;
			((MonoBehaviour)instance).StopCoroutine(routine);
			coroutine_0 = null;
		}
	}

	public static VRRig GetLocalRig()
	{
		return MatBridge.GetLocalRigFor();
	}

	public static Vector3 GetRightHandPosition()
	{
		Transform rightHandTransform = GorillaTagger.Instance.rightHandTransform;
		GTPlayer instance = GTPlayer.Instance;
		return rightHandTransform.position + rightHandTransform.rotation * (instance.RightHand.handOffset * instance.scale);
	}

	public static (Vector3 position, Quaternion rotation) GetRightHandPose()
	{
		Transform rightHandTransform = GorillaTagger.Instance.rightHandTransform;
		GTPlayer instance = GTPlayer.Instance;
		Quaternion item = rightHandTransform.rotation * instance.RightHand.handRotOffset;
		return (position: rightHandTransform.position + rightHandTransform.rotation * (instance.RightHand.handOffset * instance.scale), rotation: item);
	}

	public static void RemovePlayerFromGameMode(NetPlayer netPlayer_0)
	{
		if (GorillaGameManager.instance == null)
		{
			return;
		}
		switch (GorillaGameManager.instance.GameType())
		{
		case GameModeType.Infection:
		case GameModeType.FreezeTag:
		case GameModeType.PropHunt:
		case GameModeType.InfectionCompetitive:
		case GameModeType.SuperInfect:
		{
			GorillaGameManager instance2 = GorillaGameManager.instance;
			GorillaTagManager gorillaTagManager2 = (GorillaTagManager)instance2;
			if (gorillaTagManager2.isCurrentlyTag)
			{
				gorillaTagManager2 = (GorillaTagManager)instance2;
				if (gorillaTagManager2.currentIt == netPlayer_0)
				{
					GorillaTagManager gorillaTagManager = (GorillaTagManager)instance2;
					gorillaTagManager.currentIt = null;
					break;
				}
			}
			gorillaTagManager2 = (GorillaTagManager)instance2;
			if (gorillaTagManager2.currentInfected.Contains(netPlayer_0))
			{
				gorillaTagManager2 = (GorillaTagManager)instance2;
				gorillaTagManager2.currentInfected.Remove(netPlayer_0);
			}
			break;
		}
		case GameModeType.Ambush:
		case GameModeType.Ghost:
		{
			GorillaGameManager instance = GorillaGameManager.instance;
			GorillaAmbushManager gorillaAmbushManager = (GorillaAmbushManager)instance;
			if (gorillaAmbushManager.isCurrentlyTag)
			{
				gorillaAmbushManager = (GorillaAmbushManager)instance;
				if (gorillaAmbushManager.currentIt == netPlayer_0)
				{
					GorillaTagManager gorillaTagManager = (GorillaTagManager)instance;
					gorillaTagManager.currentIt = null;
					break;
				}
			}
			gorillaAmbushManager = (GorillaAmbushManager)instance;
			if (!gorillaAmbushManager.isCurrentlyTag)
			{
				gorillaAmbushManager = (GorillaAmbushManager)instance;
				if (gorillaAmbushManager.currentInfected.Contains(netPlayer_0))
				{
					gorillaAmbushManager = (GorillaAmbushManager)instance;
					gorillaAmbushManager.currentInfected.Remove(netPlayer_0);
				}
			}
			break;
		}
		case GameModeType.Paintbrawl:
			((GorillaPaintbrawlManager)GorillaGameManager.instance).playerLives[netPlayer_0.ActorNumber] = 3;
			break;
		case GameModeType.HuntDown:
		case GameModeType.Custom:
		case GameModeType.Guardian:
			break;
		}
	}

	public static Rigidbody GetLocalPlayerRigidbody()
	{
		try
		{
			return ((Collider)GTPlayer.Instance.bodyCollider).attachedRigidbody;
		}
		catch
		{
			return null;
		}
	}

	static GameUtilities()
	{
		float[] array = new float[4];
		Buffer.BlockCopy(dst: array, src: new byte[16]
		{
			0, 0, 72, 66, 0, 0, 72, 67, 0, 64,
			28, 70, 0, 0, 112, 65
		}, srcOffset: 0, dstOffset: 0, count: 16);
		float_0 = array;
		int_3 = 0;
		string_2 = new string[11]
		{
			"Black", "Blue", "Rainbow", "Cyan", "Gray", "Green", "Brown", "Magenta", "Red", "White",
			"Yellow"
		};
		bool_1 = false;
		string_3 = new string[2] { "Default", "Fast" };
		dictionary_1 = null;
		coroutine_1 = null;
		float_1 = -1f;
		int_4 = 0;
		dictionary_2 = new Dictionary<string, int>();
		bool_2 = false;
		string_4 = new string[22]
		{
			"SIGadgetDashYoyo", "StiltGadget Fixed", "StiltGadget FixedScaledShort", "StiltGadget FixedScaledLong", "StiltGadget Extendo", "PlatformDeployerGadget", "PlatformDeployerGadget_Bouncy", "SI_Resource_WeirdGear", "SI_Resource_StrangeWood", "SI_Resource_BouncySand",
			"SI_Resource_FloppyMetal", "SI_Resource_VibratingSpring", "SIMonkeIdol", "StiltGadget Turkey", "WristJetGadgetPropellor", "StiltGadget Motorized2", "StiltGadget Motorized3", "WeakBlasterGadget", "ChargeBlasterGadget", "MegaChargeBlasterGadget",
			"BlastLobberGadget", "LongBlasterGadget"
		};
		string_5 = new string[4] { "SI_Resource_WeirdGear", "SI_Resource_BouncySand", "SI_Resource_FloppyMetal", "SI_Resource_VibratingSpring" };
		list_0 = new List<int>();
		hashSet_0 = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"genesis", "HP_Left", "GrateVersion", "void", "BANANAOS", "GC", "CarName", "6p72ly3j85pau2g9mda6ib8px", "FPS-Nametags for Zlothy", "cronos",
			"ORBIT", "Violet On Top", "MP25", "GorillaWatch", "InfoWatch", "BananaPhone", "Vivid", "RGBA", "cheese is gouda", "shirtversion",
			"gpronouns", "gfaces", "monkephone", "pmversion", "gtrials", "msp", "gorillastats", "using gorilladrift", "monkehavocversion", "tictactoe",
			"ccolor", "imposter", "spectapeversion", "cats", "made by biotest05 :3", "fys cool magic mod", "colour", "chainedtogether", "goofywalkversion", "void_menu_open",
			"violetpaiduser", "violetfree", "obsidianmc", "dark", "hidden menu", "oblivionuser", "hgrehngio889584739_hugb\n", "eyerock reborn", "asteroidlite", "elux",
			"cokecosmetics", "GFaces", "github.com/maroon-shadow/SimpleBoards", "ObsidianMC", "hgrehngio889584739_hugb", "GTrials", "github.com/ZlothY29IQ/GorillaMediaDisplay", "github.com/ZlothY29IQ/TooMuchInfo", "github.com/ZlothY29IQ/RoomUtils-IW", "github.com/ZlothY29IQ/MonkeClick",
			"github.com/ZlothY29IQ/MonkeClick-CI", "github.com/ZlothY29IQ/MonkeRealism", "MediaPad", "GorillaCinema", "ChainedTogetherActive", "GPronouns", "CSVersion", "github.com/ZlothY29IQ/Zloth-RecRoomRig", "ShirtProperties", "GorillaShirts",
			"GS", "6XpyykmrCthKhFeUfkYGxv7xnXpoe2", "Body Tracking", "Body Estimation", "Gorilla Track", "CustomMaterial", "I like cheese", "silliness", "emotewheel", "untitled"
		};
		int_5 = LayerMask.NameToLayer("TransparentFX");
		int_6 = LayerMask.NameToLayer("Ignore Raycast");
		int_7 = LayerMask.NameToLayer("Zone");
		int_8 = LayerMask.NameToLayer("Gorilla Trigger");
		int_9 = LayerMask.NameToLayer("Gorilla Boundary");
		int_10 = LayerMask.NameToLayer("GorillaCosmetics");
		int_11 = LayerMask.NameToLayer("GorillaParticle");
		dictionary_3 = new Dictionary<VRRig, int>();
	}

	private static Color GetProjectileColor(int int_12)
	{
		return int_12 switch
		{
			0 => Color.black, 
			1 => Color.blue, 
			2 => Color.HSVToRGB(Time.time * 0.5f % 1f, 1f, 1f), 
			3 => Color.cyan, 
			4 => Color.gray, 
			5 => Color.green, 
			6 => new Color(0.5f, 0.3f, 0.1f), 
			7 => Color.magenta, 
			8 => Color.red, 
			9 => Color.white, 
			10 => Color.yellow, 
			_ => Color.black, 
		};
	}

	public static GorillaTagManager GetTagManager()
	{
		try
		{
			return GorillaGameManager.instance as GorillaTagManager;
		}
		catch
		{
			return null;
		}
	}

	public static bool IsLocalPlayerModded()
	{
		return IsModdedPlayer(PhotonNetwork.LocalPlayer);
	}

	public static void smethod_14(Vector3 vector3_0, Color color_0)
	{
		object obj = vector3_0;
		try
		{
			object[] array = new object[6];
			object obj2 = (Vector3)obj;
			int num = 0;
			object[] array2 = array;
			array2[num] = obj2;
			Color color = color_0;
			obj2 = color.r;
			num = 1;
			array2 = array;
			array2[num] = obj2;
			color = color_0;
			obj2 = color.g;
			num = 2;
			array2 = array;
			array2[num] = obj2;
			color = color_0;
			obj2 = color.b;
			num = 3;
			array2 = array;
			array2[num] = obj2;
			obj2 = 1f;
			num = 4;
			array2 = array;
			array2[num] = obj2;
			obj2 = 1;
			num = 5;
			array2 = array;
			array2[num] = obj2;
			object obj3 = new object[3];
			obj2 = 0;
			num = 0;
			array2 = (object[])obj3;
			array2[num] = obj2;
			obj2 = (byte)1;
			num = 1;
			array2 = (object[])obj3;
			array2[num] = obj2;
			obj2 = array;
			num = 2;
			array2 = (object[])obj3;
			array2[num] = obj2;
			PhotonNetwork.RaiseEvent(3, obj3, new RaiseEventOptions
			{
				Receivers = ReceiverGroup.All
			}, SendOptions.SendUnreliable);
		}
		catch
		{
		}
	}

	public static bool IsInRoom()
	{
		return PhotonNetwork.InRoom;
	}

	public static bool CanPlayerTag(Player player_0, Player player_1)
	{
		try
		{
			GorillaGameManager instance = GorillaGameManager.instance;
			Player player = player_0;
			NetPlayer myPlayer = player;
			player = player_1;
			return instance.LocalCanTag(myPlayer, player);
		}
		catch
		{
			return false;
		}
	}

	public static bool IsModdedPlayer(Player player_0)
	{
		VRRig vRRig = NetworkExtensions.GetVRRig(player_0);
		if (vRRig == null)
		{
			return false;
		}
		if (vRRig._playerOwnedCosmetics.Contains("FIRST LOGIN"))
		{
			return true;
		}
		NetPlayer creator = vRRig.Creator;
		if (creator == null)
		{
			return false;
		}
		foreach (DictionaryEntry customProperty in creator.GetPlayerRef().CustomProperties)
		{
			if (!hashSet_0.Contains(customProperty.Key.ToString()))
			{
				continue;
			}
			goto IL_00b5;
		}
		return false;
		IL_00b5:
		return true;
	}

	private static IEnumerator smethod_18(SnowballThrowable snowballThrowable_0)
	{
		return new _003CDisableSnowballCoroutine_003Ed__59(0)
		{
			snowballThrowable_0 = snowballThrowable_0
		};
	}

	public static void SetCurrentTaggedPlayer(NetPlayer netPlayer_0)
	{
		if (GorillaGameManager.instance == null)
		{
			return;
		}
		switch (GorillaGameManager.instance.GameType())
		{
		case GameModeType.Infection:
		case GameModeType.FreezeTag:
		case GameModeType.PropHunt:
		case GameModeType.InfectionCompetitive:
		case GameModeType.SuperInfect:
		{
			GorillaGameManager instance2 = GorillaGameManager.instance;
			GorillaTagManager gorillaTagManager = (GorillaTagManager)instance2;
			if (gorillaTagManager.isCurrentlyTag)
			{
				NetPlayer newCurrentIt = netPlayer_0;
				gorillaTagManager = (GorillaTagManager)instance2;
				gorillaTagManager.ChangeCurrentIt(newCurrentIt, true);
				break;
			}
			gorillaTagManager = (GorillaTagManager)instance2;
			if (!gorillaTagManager.currentInfected.Contains(netPlayer_0))
			{
				NetPlayer newCurrentIt = netPlayer_0;
				gorillaTagManager = (GorillaTagManager)instance2;
				gorillaTagManager.AddInfectedPlayer(newCurrentIt);
			}
			break;
		}
		case GameModeType.Ambush:
		case GameModeType.Ghost:
		{
			GorillaGameManager instance = GorillaGameManager.instance;
			GorillaAmbushManager gorillaAmbushManager = (GorillaAmbushManager)instance;
			if (gorillaAmbushManager.isCurrentlyTag)
			{
				NetPlayer newCurrentIt = netPlayer_0;
				GorillaTagManager gorillaTagManager = (GorillaTagManager)instance;
				gorillaTagManager.ChangeCurrentIt(newCurrentIt, true);
				break;
			}
			gorillaAmbushManager = (GorillaAmbushManager)instance;
			if (!gorillaAmbushManager.currentInfected.Contains(netPlayer_0))
			{
				NetPlayer newCurrentIt = netPlayer_0;
				GorillaTagManager gorillaTagManager = (GorillaTagManager)instance;
				gorillaTagManager.AddInfectedPlayer(newCurrentIt);
			}
			break;
		}
		case GameModeType.Paintbrawl:
			((GorillaPaintbrawlManager)GorillaGameManager.instance).playerLives[netPlayer_0.ActorNumber] = 0;
			break;
		case GameModeType.HuntDown:
		case GameModeType.Custom:
		case GameModeType.Guardian:
			break;
		}
	}

	public static bool HasModdedPlayers()
	{
		object enumerator = ((IEnumerable<VRRig>)VRRigCache.ActiveRigs).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				VRRig current = ((IEnumerator<VRRig>)enumerator).Current;
				UnityEngine.Object obj = GorillaTagger.Instance.offlineVRRig;
				if (!(current != obj) || !IsModdedPlayer(current.Creator.GetPlayerRef()))
				{
					continue;
				}
				goto IL_008a;
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
		return false;
		IL_008a:
		return true;
	}

	public static byte[] SerializeBuilderTable()
	{
		try
		{
			if (builderTable_0 == null)
			{
				return null;
			}
			int value = builderTable_0.CreatePieceId();
			byte[] array = new byte[1048576];
			BinaryWriter binaryWriter = new BinaryWriter(new MemoryStream(array));
			if (builderTable_0.conveyors == null)
			{
				binaryWriter.Write(0);
			}
			else
			{
				binaryWriter.Write(builderTable_0.conveyors.Count);
				foreach (BuilderConveyor conveyor in builderTable_0.conveyors)
				{
					binaryWriter.Write(conveyor.GetSelectedDisplayGroupID());
				}
			}
			if (builderTable_0.dispenserShelves == null)
			{
				binaryWriter.Write(0);
			}
			else
			{
				binaryWriter.Write(builderTable_0.dispenserShelves.Count);
				foreach (BuilderDispenserShelf dispenserShelf in builderTable_0.dispenserShelves)
				{
					binaryWriter.Write(dispenserShelf.GetSelectedDisplayGroupID());
				}
			}
			binaryWriter.Write(1);
			binaryWriter.Write(0);
			binaryWriter.Write(value);
			binaryWriter.Write((byte)4);
			binaryWriter.Write(-1);
			binaryWriter.Write(0);
			binaryWriter.Write(0);
			long value2 = BitPackUtils.PackWorldPosForNetwork(Vector3.zero);
			binaryWriter.Write(value2);
			int value3 = BitPackUtils.PackQuaternionForNetwork(Quaternion.identity);
			binaryWriter.Write(value3);
			binaryWriter.Write(0);
			if (builderTable_0.isTableMutable)
			{
				binaryWriter.Write(0);
			}
			else
			{
				char[] array2 = new char[8];
				Buffer.BlockCopy(dst: array2, src: new byte[16]
				{
					67, 0, 70, 0, 71, 0, 72, 0, 53, 0,
					54, 0, 55, 0, 56, 0
				}, srcOffset: 0, dstOffset: 0, count: 16);
				char[] chars = array2;
				binaryWriter.Write(chars);
			}
			binaryWriter.Write(0);
			return GZipStream.CompressBuffer(array);
		}
		catch
		{
			return null;
		}
	}

	public static void smethod_24(int int_12, RaiseEventOptions raiseEventOptions_0)
	{
		try
		{
			object[] array = new object[1];
			object obj = int_12;
			int num = 0;
			object[] array2 = array;
			array2[num] = obj;
			object obj2 = new object[3];
			obj = NetworkSystem.Instance.ServerTimestamp;
			num = 0;
			array2 = (object[])obj2;
			array2[num] = obj;
			obj = (byte)2;
			num = 1;
			array2 = (object[])obj2;
			array2[num] = obj;
			obj = array;
			num = 2;
			array2 = (object[])obj2;
			array2[num] = obj;
			SendOptions sendUnreliable = SendOptions.SendUnreliable;
			RaiseEventOptions raiseEventOptions = raiseEventOptions_0;
			object eventContent = obj2;
			PhotonNetwork.RaiseEvent(3, eventContent, raiseEventOptions, sendUnreliable);
		}
		catch
		{
		}
	}

	public static bool smethod_26<T>() where T : Component
	{
		try
		{
			return MatBridge.IsModEnabledFor(((Component)ModManager.Instance).gameObject, typeof(T));
		}
		catch
		{
			return false;
		}
	}

	public static void TriggerHapticFeedback(bool bool_5, float float_7 = 0.5f, float float_8 = 0.05f)
	{
		try
		{
			GorillaTagger.Instance.StartVibration(bool_5, GorillaTagger.Instance.tagHapticStrength * float_7, GorillaTagger.Instance.tagHapticDuration * float_8);
		}
		catch
		{
		}
	}

	public static void FlushOutgoingCommands()
	{
		try
		{
			MonkeAgent.instance.rpcErrorMax = int.MaxValue;
			MonkeAgent.instance.rpcCallLimit = int.MaxValue;
			MonkeAgent.instance.logErrorMax = int.MaxValue;
			PhotonNetwork.MaxResendsBeforeDisconnect = int.MaxValue;
			PhotonNetwork.QuickResends = int.MaxValue;
		}
		catch (Exception)
		{
		}
		try
		{
			CaptureLastOutgoingPacket();
		}
		catch (Exception)
		{
		}
		PhotonNetwork.SendAllOutgoingCommands();
	}

	public static void EnsureBuilderReferences()
	{
		try
		{
			UnityEngine.Object obj = builderTable_0;
			if (obj == null)
			{
				BuilderTable.TryGetBuilderTableForZone(GTZone.monkeBlocksShared, out builderTable_0);
			}
			obj = builderTableNetworking_0;
			if (obj == null)
			{
				obj = builderTable_0;
				if (obj != null)
				{
					builderTableNetworking_0 = builderTable_0.builderNetworking;
				}
			}
			obj = builderSetManager_0;
			if (obj == null)
			{
				GameObject gameObject = GameObject.Find("Networking Scripts/BuilderSetManager");
				obj = gameObject;
				if (obj != null)
				{
					builderSetManager_0 = gameObject.GetComponent<BuilderSetManager>();
				}
			}
		}
		catch
		{
		}
	}

	public static void smethod_30(bool bool_5, Vector3 vector3_0, int[] int_12, Vector3 vector3_1, Vector3 vector3_2, int int_13 = -1)
	{
		bool flag = bool_5;
		PhotonNetwork.RaiseEventBatch areAccessRulesCanonicalArgRegSubKeyAbsent = default(PhotonNetwork.RaiseEventBatch);
		byte? serializeWinRTSynchronizationContextFactoryBase = default(byte?);
		PhotonNetwork.RaiseEventBatch raiseEventBatch = areAccessRulesCanonicalArgRegSubKeyAbsent;
		byte? b = serializeWinRTSynchronizationContextFactoryBase;
		_003C_003Ec__DisplayClass23_0 _003C_003Ec__DisplayClass23_3 = new _003C_003Ec__DisplayClass23_0();
		Vector3 vector3_3 = vector3_1;
		_003C_003Ec__DisplayClass23_0 _003C_003Ec__DisplayClass23_4 = _003C_003Ec__DisplayClass23_3;
		_003C_003Ec__DisplayClass23_4.vector3_0 = vector3_3;
		vector3_3 = vector3_2;
		_003C_003Ec__DisplayClass23_4 = _003C_003Ec__DisplayClass23_3;
		_003C_003Ec__DisplayClass23_4.vector3_1 = vector3_3;
		foreach (KeyValuePair<int, PhotonView> photonView in PhotonNetwork.photonViewList)
		{
			PhotonView value = photonView.Value;
			if (value.Synchronization == ViewSynchronization.Off || !value.IsMine || !((Behaviour)value).isActiveAndEnabled || PhotonNetwork.blockedSendingGroups.Contains(value.Group))
			{
				continue;
			}
			List<object> list = PhotonNetwork.OnSerializeWrite(value);
			if (list == null)
			{
				continue;
			}
			bool reliable = value.Synchronization == ViewSynchronization.ReliableDeltaCompressed || value.mixedModeIsReliable;
			raiseEventBatch.Reliable = reliable;
			byte b2 = value.Group;
			raiseEventBatch.Group = b2;
			PhotonNetwork.SerializeViewBatch value2 = null;
			if (!PhotonNetwork.serializeViewBatches.TryGetValue(raiseEventBatch, out value2))
			{
				value2 = new PhotonNetwork.SerializeViewBatch(raiseEventBatch, 2);
				PhotonNetwork.serializeViewBatches.Add(raiseEventBatch, value2);
			}
			value2.Add(list);
			if (value2.ObjectUpdates.Count != value2.ObjectUpdates.Capacity)
			{
				continue;
			}
			value2.ObjectUpdates[0] = ((int_13 == -1) ? PhotonNetwork.ServerTimestamp : int_13);
			value2.ObjectUpdates[1] = ((PhotonNetwork.currentLevelPrefix != 0) ? new byte?(PhotonNetwork.currentLevelPrefix) : b);
			try
			{
				if (flag)
				{
					_003C_003Ec__DisplayClass23_1 _003C_003Ec__DisplayClass23_5 = new _003C_003Ec__DisplayClass23_1();
					_003C_003Ec__DisplayClass23_1 _003C_003Ec__DisplayClass23_6 = _003C_003Ec__DisplayClass23_5;
					_003C_003Ec__DisplayClass23_6._003C_003Ec__DisplayClass23_0_0 = _003C_003Ec__DisplayClass23_3;
					List<object> objectUpdates = value2.ObjectUpdates;
					vector3_3 = vector3_0;
					_003C_003Ec__DisplayClass23_5.long_0 = BitPackUtils.PackWorldPosForNetwork(vector3_3);
					_003C_003Ec__DisplayClass23_5.long_1 = 0L;
					_003C_003Ec__DisplayClass23_5.long_2 = 0L;
					if (_003C_003Ec__DisplayClass23_5._003C_003Ec__DisplayClass23_0_0.vector3_0 != Vector3.zero)
					{
						_003C_003Ec__DisplayClass23_5.long_1 = BitPackUtils.PackWorldPosForNetwork(_003C_003Ec__DisplayClass23_5._003C_003Ec__DisplayClass23_0_0.vector3_0);
					}
					if (_003C_003Ec__DisplayClass23_5._003C_003Ec__DisplayClass23_0_0.vector3_1 != Vector3.zero)
					{
						_003C_003Ec__DisplayClass23_5.long_2 = BitPackUtils.PackWorldPosForNetwork(_003C_003Ec__DisplayClass23_5._003C_003Ec__DisplayClass23_0_0.vector3_1);
					}
					Component component = GorillaTagger.Instance.offlineVRRig;
					_003C_003Ec__DisplayClass23_5.vector3_0 = component.transform.position;
					_003C_003Ec__DisplayClass23_5.vector3_1 = GorillaTagger.Instance.offlineVRRig.rightHandTransform.position;
					_003C_003Ec__DisplayClass23_5.vector3_2 = GorillaTagger.Instance.offlineVRRig.leftHandTransform.position;
					_003C_003Ec__DisplayClass23_6 = _003C_003Ec__DisplayClass23_5;
					_003C_003Ec__DisplayClass23_6.action_0 = null;
					_003C_003Ec__DisplayClass23_5.action_0 = _003C_003Ec__DisplayClass23_5.method_0;
					_003C_003Ec__DisplayClass23_5.action_0(objectUpdates);
				}
			}
			catch
			{
			}
			RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
			int[] targetActors = int_12;
			RaiseEventOptions raiseEventOptions2 = raiseEventOptions;
			raiseEventOptions2.TargetActors = targetActors;
			RaiseEventOptions raiseEventOptions3 = raiseEventOptions;
			SendOptions sendOptions = (value2.Batch.Reliable ? SendOptions.SendReliable : SendOptions.SendUnreliable);
			int num = (value2.Batch.Reliable ? 206 : 201);
			List<object> objectUpdates2 = value2.ObjectUpdates;
			SendOptions sendOptions2 = sendOptions;
			RaiseEventOptions raiseEventOptions4 = raiseEventOptions3;
			object eventContent = objectUpdates2;
			b2 = (byte)num;
			PhotonNetwork.RaiseEventInternal(b2, eventContent, raiseEventOptions4, sendOptions2);
			value2.Clear();
		}
		foreach (KeyValuePair<PhotonNetwork.RaiseEventBatch, PhotonNetwork.SerializeViewBatch> serializeViewBatch in PhotonNetwork.serializeViewBatches)
		{
			PhotonNetwork.SerializeViewBatch value3 = serializeViewBatch.Value;
			value3.ObjectUpdates[0] = ((int_13 == -1) ? PhotonNetwork.ServerTimestamp : int_13);
			value3.ObjectUpdates[1] = ((PhotonNetwork.currentLevelPrefix != 0) ? new byte?(PhotonNetwork.currentLevelPrefix) : b);
			try
			{
				if (flag)
				{
					_003C_003Ec__DisplayClass23_2 obj2 = new _003C_003Ec__DisplayClass23_2();
					List<object> objectUpdates3 = value3.ObjectUpdates;
					vector3_3 = vector3_0;
					obj2.long_0 = BitPackUtils.PackWorldPosForNetwork(vector3_3);
					Component component = GorillaTagger.Instance.offlineVRRig;
					obj2.vector3_0 = component.transform.position;
					obj2.action_0 = null;
					obj2.action_0 = obj2.method_0;
					obj2.action_0(objectUpdates3);
				}
			}
			catch
			{
			}
			RaiseEventOptions raiseEventOptions5 = new RaiseEventOptions();
			int[] targetActors = int_12;
			RaiseEventOptions raiseEventOptions2 = raiseEventOptions5;
			raiseEventOptions2.TargetActors = targetActors;
			RaiseEventOptions raiseEventOptions6 = raiseEventOptions5;
			SendOptions sendOptions3 = (value3.Batch.Reliable ? SendOptions.SendReliable : SendOptions.SendUnreliable);
			int num2 = (value3.Batch.Reliable ? 206 : 201);
			List<object> objectUpdates4 = value3.ObjectUpdates;
			SendOptions sendOptions2 = sendOptions3;
			RaiseEventOptions raiseEventOptions4 = raiseEventOptions6;
			object eventContent = objectUpdates4;
			byte b2 = (byte)num2;
			PhotonNetwork.RaiseEventInternal(b2, eventContent, raiseEventOptions4, sendOptions2);
			value3.Clear();
		}
		PhotonNetwork.SendAllOutgoingCommands();
	}

	public static Vector3 GetHeadForward()
	{
		try
		{
			return ((Component)GorillaTagger.Instance.headCollider).transform.forward;
		}
		catch
		{
			return Vector3.forward;
		}
	}

	public static bool IsSuperCasualRoom()
	{
		string text = "";
		if (PhotonNetwork.InRoom)
		{
			Room currentRoom = PhotonNetwork.CurrentRoom;
			if (currentRoom != null)
			{
				RoomInfo roomInfo = currentRoom;
				if (roomInfo.CustomProperties != null)
				{
					roomInfo = PhotonNetwork.CurrentRoom;
					ExitGames.Client.Photon.Hashtable customProperties = roomInfo.CustomProperties;
					object key = "gameMode";
					if (((Dictionary<object, object>)customProperties).TryGetValue(key, out var value) && value != null)
					{
						text = value.ToString();
					}
				}
			}
		}
		if (PhotonNetwork.InRoom && text.Contains("SuperCasual"))
		{
			return true;
		}
		return false;
	}

	private static IEnumerator smethod_33(GameEntityManager gameEntityManager_0, List<int> list_1, int int_12, int int_13)
	{
		return new _003CSendDestroyBatchesCrash_003Ed__84(0)
		{
			gameEntityManager_0 = gameEntityManager_0,
			list_0 = list_1,
			int_1 = int_12,
			int_2 = int_13
		};
	}

	public static bool IsSuperInfectionOrCasualRoom()
	{
		if (!PhotonNetwork.InRoom)
		{
			return false;
		}
		if (PhotonNetwork.CurrentRoom == null)
		{
			return false;
		}
		RoomInfo roomInfo = PhotonNetwork.CurrentRoom;
		if (roomInfo.CustomProperties == null)
		{
			return false;
		}
		roomInfo = PhotonNetwork.CurrentRoom;
		ExitGames.Client.Photon.Hashtable customProperties = roomInfo.CustomProperties;
		object key = "gameMode";
		if (!((Dictionary<object, object>)customProperties).TryGetValue(key, out var value))
		{
			return false;
		}
		if (value == null)
		{
			return false;
		}
		string text = value.ToString();
		if (!text.Contains("SuperInfect"))
		{
			return text.Contains("SuperCasual");
		}
		return true;
	}

	public static void smethod_35(bool bool_5, Vector3 vector3_0, int[] int_12)
	{
		byte? argCountFinish = default(byte?);
		PhotonNetwork.RaiseEventBatch raiseEventBatch = default(PhotonNetwork.RaiseEventBatch);
		foreach (KeyValuePair<int, PhotonView> photonView in PhotonNetwork.photonViewList)
		{
			PhotonView value = photonView.Value;
			if (value.Synchronization == ViewSynchronization.Off || !value.IsMine || !((Behaviour)value).isActiveAndEnabled || PhotonNetwork.blockedSendingGroups.Contains(value.Group))
			{
				continue;
			}
			List<object> list = PhotonNetwork.OnSerializeWrite(value);
			if (list != null)
			{
				bool reliable = value.Synchronization == ViewSynchronization.ReliableDeltaCompressed || value.mixedModeIsReliable;
				raiseEventBatch.Reliable = reliable;
				byte b = value.Group;
				raiseEventBatch.Group = b;
				PhotonNetwork.SerializeViewBatch value2 = null;
				if (!PhotonNetwork.serializeViewBatches.TryGetValue(raiseEventBatch, out value2))
				{
					value2 = new PhotonNetwork.SerializeViewBatch(raiseEventBatch, 2);
					PhotonNetwork.serializeViewBatches.Add(raiseEventBatch, value2);
				}
				value2.Add(list);
				if (value2.ObjectUpdates.Count == value2.ObjectUpdates.Capacity)
				{
					value2.ObjectUpdates[0] = PhotonNetwork.ServerTimestamp;
					value2.ObjectUpdates[1] = ((PhotonNetwork.currentLevelPrefix != 0) ? new byte?(PhotonNetwork.currentLevelPrefix) : argCountFinish);
					RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
					int[] targetActors = int_12;
					RaiseEventOptions raiseEventOptions2 = raiseEventOptions;
					raiseEventOptions2.TargetActors = targetActors;
					RaiseEventOptions raiseEventOptions3 = raiseEventOptions;
					SendOptions sendOptions = (value2.Batch.Reliable ? SendOptions.SendReliable : SendOptions.SendUnreliable);
					int num = (value2.Batch.Reliable ? 206 : 201);
					List<object> objectUpdates = value2.ObjectUpdates;
					SendOptions sendOptions2 = sendOptions;
					RaiseEventOptions raiseEventOptions4 = raiseEventOptions3;
					object eventContent = objectUpdates;
					b = (byte)num;
					PhotonNetwork.RaiseEventInternal(b, eventContent, raiseEventOptions4, sendOptions2);
					value2.Clear();
				}
			}
		}
		foreach (KeyValuePair<PhotonNetwork.RaiseEventBatch, PhotonNetwork.SerializeViewBatch> serializeViewBatch in PhotonNetwork.serializeViewBatches)
		{
			PhotonNetwork.SerializeViewBatch value3 = serializeViewBatch.Value;
			value3.ObjectUpdates[0] = PhotonNetwork.ServerTimestamp;
			value3.ObjectUpdates[1] = ((PhotonNetwork.currentLevelPrefix != 0) ? new byte?(PhotonNetwork.currentLevelPrefix) : argCountFinish);
			RaiseEventOptions raiseEventOptions5 = new RaiseEventOptions();
			int[] targetActors = int_12;
			RaiseEventOptions raiseEventOptions2 = raiseEventOptions5;
			raiseEventOptions2.TargetActors = targetActors;
			RaiseEventOptions raiseEventOptions6 = raiseEventOptions5;
			SendOptions sendOptions3 = (value3.Batch.Reliable ? SendOptions.SendReliable : SendOptions.SendUnreliable);
			int num2 = (value3.Batch.Reliable ? 206 : 201);
			List<object> objectUpdates2 = value3.ObjectUpdates;
			SendOptions sendOptions2 = sendOptions3;
			RaiseEventOptions raiseEventOptions4 = raiseEventOptions6;
			object eventContent = objectUpdates2;
			byte b = (byte)num2;
			PhotonNetwork.RaiseEventInternal(b, eventContent, raiseEventOptions4, sendOptions2);
			value3.Clear();
		}
		PhotonNetwork.SendAllOutgoingCommands();
	}

	public static void CyclePlayerGameModeState(VRRig vrrig_0)
	{
		if (!PhotonNetwork.IsMasterClient)
		{
			return;
		}
		NetPlayer netPlayer = NetworkExtensions.GetPhotonPlayer(vrrig_0);
		if (netPlayer != null)
		{
			dictionary_3.TryGetValue(vrrig_0, out var value);
			value++;
			value %= 4;
			if (GorillaGameManager.instance != null && GorillaGameManager.instance.GameType() == GameModeType.Casual && value < 2)
			{
				value = 2;
			}
			dictionary_3[vrrig_0] = value;
			switch (value)
			{
			case 0:
				SetCurrentTaggedPlayer(netPlayer);
				break;
			case 1:
				RemovePlayerFromGameMode(netPlayer);
				break;
			case 2:
				SendMonkeBallGameState(new Dictionary<int, int> { { netPlayer.ActorNumber, 0 } });
				break;
			case 3:
				SendMonkeBallGameState(new Dictionary<int, int> { { netPlayer.ActorNumber, 1 } });
				break;
			}
		}
	}

	public static void BroadcastSplashEffect()
	{
		object obj = ((Component)GorillaTagger.Instance.offlineVRRig).transform.position;
		PhotonView getView = GorillaTagger.Instance.myVRRig.GetView;
		object[] object_ = new object[6]
		{
			(Vector3)obj,
			Quaternion.identity,
			float.NaN,
			0.5f,
			false,
			true
		};
		getView.SendRpc("RPC_PlaySplashEffect", RpcTarget.All, object_);
		PhotonNetwork.SendAllOutgoingCommands();
	}

	public static void SendMonkeBallGameState(Dictionary<int, int> dictionary_4)
	{
		_003C_003Ec__DisplayClass113_0 _003C_003Ec__DisplayClass113_1 = new _003C_003Ec__DisplayClass113_0();
		_003C_003Ec__DisplayClass113_1.dictionary_0 = dictionary_4;
		MonkeBallGame instance = MonkeBallGame.Instance;
		if (!((UnityEngine.Object)(object)instance == null))
		{
			NetPlayer[] allNetPlayers = NetworkSystem.Instance.AllNetPlayers;
			IEnumerable<NetPlayer> source = Enumerable.Where(predicate: _003C_003Ec__DisplayClass113_1.method_0, source: allNetPlayers);
			PhotonView photonView = instance.photonView;
			object[] obj = new object[7]
			{
				2,
				PhotonNetwork.Time + (double)(instance.gameDuration - 1f),
				source.Select(_003C_003Ec._003C_003Ec_0.method_3).ToArray(),
				source.Select(_003C_003Ec__DisplayClass113_1.method_1).ToArray(),
				new int[instance.team.Count],
				null,
				null
			};
			List<MonkeBall> startingBalls = instance.startingBalls;
			Func<MonkeBall, long> selector = _003C_003Ec._003C_003Ec_0.method_4;
			IEnumerable<MonkeBall> source2 = startingBalls;
			obj[5] = source2.Select(selector).ToArray();
			List<MonkeBall> startingBalls2 = instance.startingBalls;
			selector = _003C_003Ec._003C_003Ec_0.method_5;
			source2 = startingBalls2;
			obj[6] = source2.Select(selector).ToArray();
			object[] object_ = obj;
			photonView.SendRpc("RequestSetGameStateRPC", RpcTarget.All, object_);
		}
	}

	public static void smethod_39(Vector3 vector3_0, Vector3 vector3_1, Color color_0)
	{
		object obj = vector3_0;
		Vector3 vector = vector3_1;
		if (!PhotonNetwork.InRoom || float_1 == -1f || !(Time.time >= float_1 + 2f))
		{
			return;
		}
		try
		{
			Vector3 v = vector;
			vector = v.ClampMagnitudeSafe(50f);
			Color color = default(Color);
			color.a = 1f;
			Color32 color2 = color;
			VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
			Component component = offlineVRRig;
			Vector3 position = component.transform.position;
			component = GorillaTagger.Instance.bodyCollider;
			Vector3 position2 = component.transform.position;
			v = (Vector3)obj;
			bool num = Vector3.Distance(v, position2) > 3.9f;
			if (num)
			{
				((Behaviour)offlineVRRig).enabled = false;
				component = offlineVRRig;
				Transform transform = component.transform;
				v = vector;
				position2 = new Vector3(0f, (v.y > 0f) ? (-3f) : 3f, 0f);
				v = (Vector3)obj;
				transform.position = v + position2;
				SendPhotonViewSerialization(GorillaTagger.Instance.myVRRig.GetView);
				PhotonNetwork.SendAllOutgoingCommands();
			}
			int_4++;
			Vector3 vector2 = vector;
			int num2 = int_4;
			Color32 color3 = color2;
			byte r = color3.r;
			color3 = color2;
			byte g = color3.g;
			color3 = color2;
			byte b = color3.b;
			color3 = color2;
			byte a = color3.a;
			byte b2 = b;
			byte g2 = g;
			byte r2 = r;
			bool randomColour = true;
			int projectileCount = num2;
			global::RoomSystem.ProjectileSource projectileSource = global::RoomSystem.ProjectileSource.RightHand;
			position2 = vector2;
			v = (Vector3)obj;
			global::RoomSystem.SendLaunchProjectile(v, position2, projectileSource, projectileCount, randomColour, r2, g2, b2, a);
			PhotonNetwork.SendAllOutgoingCommands();
			if (num)
			{
				GorillaTagger instance = GorillaTagger.Instance;
				position2 = position;
				IEnumerator routine = smethod_64(offlineVRRig, position2);
				((MonoBehaviour)instance).StartCoroutine(routine);
			}
		}
		catch
		{
		}
	}

	public static void SetPhotonSerializeTick(float float_7)
	{
		try
		{
			GameObject gameObject = GameObject.Find("PhotonMono");
			UnityEngine.Object obj = gameObject;
			PhotonHandler photonHandler;
			if (obj != null)
			{
				photonHandler = gameObject.GetComponent<PhotonHandler>();
				obj = photonHandler;
				if (!(obj != null))
				{
					return;
				}
			}
			else
			{
				photonHandler = null;
				obj = photonHandler;
				if (!(obj != null))
				{
					return;
				}
			}
			Traverse.Create((object)photonHandler).Field("nextSendTickCountOnSerialize").SetValue((object)(int)(Time.realtimeSinceStartup * float_7));
		}
		catch
		{
		}
	}

	public static void SendSplashEffectToMaster()
	{
		object obj = ((Component)GorillaTagger.Instance.offlineVRRig).transform.position;
		PhotonView getView = GorillaTagger.Instance.myVRRig.GetView;
		object[] object_ = new object[6]
		{
			(Vector3)obj,
			Quaternion.identity,
			float.NaN,
			0.5f,
			false,
			true
		};
		getView.SendRpc("RPC_PlaySplashEffect", RpcTarget.MasterClient, object_);
		PhotonNetwork.SendAllOutgoingCommands();
	}

	public static void SendRigPositionToPlayers(Vector3 vector3_0, int[] int_12)
	{
		byte? muiResourceTypeIdIntEntryFieldIdSupportsDaylightSavingTime = default(byte?);
		PhotonNetwork.RaiseEventBatch raiseEventBatch = default(PhotonNetwork.RaiseEventBatch);
		foreach (KeyValuePair<int, PhotonView> photonView in PhotonNetwork.photonViewList)
		{
			PhotonView value = photonView.Value;
			if (value.Synchronization == ViewSynchronization.Off || !value.IsMine || !((Behaviour)value).isActiveAndEnabled || PhotonNetwork.blockedSendingGroups.Contains(value.Group))
			{
				continue;
			}
			List<object> list = PhotonNetwork.OnSerializeWrite(value);
			if (list == null)
			{
				continue;
			}
			bool reliable = value.Synchronization == ViewSynchronization.ReliableDeltaCompressed || value.mixedModeIsReliable;
			raiseEventBatch.Reliable = reliable;
			byte b = value.Group;
			raiseEventBatch.Group = b;
			PhotonNetwork.SerializeViewBatch value2 = null;
			if (!PhotonNetwork.serializeViewBatches.TryGetValue(raiseEventBatch, out value2))
			{
				value2 = new PhotonNetwork.SerializeViewBatch(raiseEventBatch, 2);
				PhotonNetwork.serializeViewBatches.Add(raiseEventBatch, value2);
			}
			value2.Add(list);
			if (value2.ObjectUpdates.Count == value2.ObjectUpdates.Capacity)
			{
				value2.ObjectUpdates[0] = PhotonNetwork.ServerTimestamp;
				value2.ObjectUpdates[1] = ((PhotonNetwork.currentLevelPrefix != 0) ? new byte?(PhotonNetwork.currentLevelPrefix) : muiResourceTypeIdIntEntryFieldIdSupportsDaylightSavingTime);
				try
				{
					_003C_003Ec__DisplayClass24_0 obj = new _003C_003Ec__DisplayClass24_0();
					List<object> objectUpdates = value2.ObjectUpdates;
					Vector3 worldPos = vector3_0;
					obj.long_0 = BitPackUtils.PackWorldPosForNetwork(worldPos);
					obj.action_0 = null;
					obj.action_0 = obj.method_0;
					obj.action_0(objectUpdates);
				}
				catch
				{
				}
				RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
				int[] targetActors = int_12;
				RaiseEventOptions raiseEventOptions2 = raiseEventOptions;
				raiseEventOptions2.TargetActors = targetActors;
				RaiseEventOptions raiseEventOptions3 = raiseEventOptions;
				SendOptions sendOptions = (value2.Batch.Reliable ? SendOptions.SendReliable : SendOptions.SendUnreliable);
				int num = (value2.Batch.Reliable ? 206 : 201);
				List<object> objectUpdates2 = value2.ObjectUpdates;
				SendOptions sendOptions2 = sendOptions;
				RaiseEventOptions raiseEventOptions4 = raiseEventOptions3;
				object eventContent = objectUpdates2;
				b = (byte)num;
				PhotonNetwork.RaiseEventInternal(b, eventContent, raiseEventOptions4, sendOptions2);
				value2.Clear();
			}
		}
		foreach (KeyValuePair<PhotonNetwork.RaiseEventBatch, PhotonNetwork.SerializeViewBatch> serializeViewBatch in PhotonNetwork.serializeViewBatches)
		{
			PhotonNetwork.SerializeViewBatch value3 = serializeViewBatch.Value;
			value3.ObjectUpdates[0] = PhotonNetwork.ServerTimestamp;
			value3.ObjectUpdates[1] = ((PhotonNetwork.currentLevelPrefix != 0) ? new byte?(PhotonNetwork.currentLevelPrefix) : muiResourceTypeIdIntEntryFieldIdSupportsDaylightSavingTime);
			try
			{
				_003C_003Ec__DisplayClass24_1 obj3 = new _003C_003Ec__DisplayClass24_1();
				List<object> objectUpdates3 = value3.ObjectUpdates;
				Vector3 worldPos = vector3_0;
				obj3.long_0 = BitPackUtils.PackWorldPosForNetwork(worldPos);
				obj3.action_0 = null;
				obj3.action_0 = obj3.method_0;
				obj3.action_0(objectUpdates3);
			}
			catch
			{
			}
			RaiseEventOptions raiseEventOptions5 = new RaiseEventOptions();
			int[] targetActors = int_12;
			RaiseEventOptions raiseEventOptions2 = raiseEventOptions5;
			raiseEventOptions2.TargetActors = targetActors;
			RaiseEventOptions raiseEventOptions6 = raiseEventOptions5;
			SendOptions sendOptions3 = (value3.Batch.Reliable ? SendOptions.SendReliable : SendOptions.SendUnreliable);
			int num2 = (value3.Batch.Reliable ? 206 : 201);
			List<object> objectUpdates4 = value3.ObjectUpdates;
			SendOptions sendOptions2 = sendOptions3;
			RaiseEventOptions raiseEventOptions4 = raiseEventOptions6;
			object eventContent = objectUpdates4;
			byte b = (byte)num2;
			PhotonNetwork.RaiseEventInternal(b, eventContent, raiseEventOptions4, sendOptions2);
			value3.Clear();
		}
		PhotonNetwork.SendAllOutgoingCommands();
	}

	public static Player GetPhotonPlayer(VRRig vrrig_0)
	{
		try
		{
			if (vrrig_0 == null)
			{
				return null;
			}
			VRRig vRRig = vrrig_0;
			if (vRRig.Creator != null)
			{
				vRRig = vrrig_0;
				return vRRig.Creator.GetPlayerRef();
			}
		}
		catch
		{
		}
		return null;
	}

	public static void RaiseNetworkLimitsAndFlush()
	{
		if (!PhotonNetwork.InRoom)
		{
			return;
		}
		try
		{
			MonkeAgent.instance.rpcErrorMax = int.MaxValue;
			MonkeAgent.instance.rpcCallLimit = int.MaxValue;
			MonkeAgent.instance.logErrorMax = int.MaxValue;
			PhotonNetwork.MaxResendsBeforeDisconnect = int.MaxValue;
			PhotonNetwork.QuickResends = int.MaxValue;
			PhotonNetwork.SendAllOutgoingCommands();
		}
		catch (Exception)
		{
		}
	}

	public static void SyncBuilderTableToPlayer(Player player_0)
	{
		try
		{
			if (!PhotonNetwork.IsMasterClient || builderTableNetworking_0 == null)
			{
				return;
			}
			MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
			PhotonView photonView = monoBehaviourPun.photonView;
			object[] parameters = new object[2]
			{
				(byte)0,
				"CFGH5678"
			};
			Player targetPlayer = player_0;
			string methodName = "SharedTableEventRPC";
			PhotonView photonView2 = photonView;
			photonView2.RPC(methodName, targetPlayer, parameters);
			PhotonNetwork.SendAllOutgoingCommands();
			byte[] array = SerializeBuilderTable();
			if (array != null)
			{
				monoBehaviourPun = builderTableNetworking_0;
				PhotonView photonView3 = monoBehaviourPun.photonView;
				parameters = new object[1] { array.Length };
				targetPlayer = player_0;
				methodName = "StartBuildTableRPC";
				photonView2 = photonView3;
				photonView2.RPC(methodName, targetPlayer, parameters);
				byte[] array2 = new byte[1000];
				int num = 0;
				while (num < array.Length)
				{
					int num2 = Mathf.Min(1000, array.Length - num);
					Array.Copy(array, num, array2, 0, num2);
					num += num2;
					monoBehaviourPun = builderTableNetworking_0;
					PhotonView photonView4 = monoBehaviourPun.photonView;
					parameters = new object[2] { num2, array2 };
					targetPlayer = player_0;
					methodName = "SendTableDataRPC";
					photonView2 = photonView4;
					photonView2.RPC(methodName, targetPlayer, parameters);
				}
				PhotonNetwork.SendAllOutgoingCommands();
			}
		}
		catch
		{
		}
	}

	public static void SendPhotonViewSerialization(PhotonView photonView_0, RaiseEventOptions raiseEventOptions_0 = null, int int_12 = 0)
	{
		if (!PhotonNetwork.InRoom || photonView_0 == null)
		{
			return;
		}
		try
		{
			PhotonView view = photonView_0;
			List<object> viewData = PhotonNetwork.OnSerializeWrite(view);
			view = photonView_0;
			int mixedModeIsReliable = (view.mixedModeIsReliable ? 1 : 0);
			view = photonView_0;
			bool reliable = (byte)(((view.Synchronization == ViewSynchronization.ReliableDeltaCompressed) ? 1u : 0u) | (uint)mixedModeIsReliable) != 0;
			PhotonNetwork.RaiseEventBatch raiseEventBatch = default(PhotonNetwork.RaiseEventBatch);
			raiseEventBatch.Reliable = reliable;
			view = photonView_0;
			byte b = view.Group;
			raiseEventBatch.Group = b;
			Dictionary<PhotonNetwork.RaiseEventBatch, PhotonNetwork.SerializeViewBatch> serializeViewBatches = PhotonNetwork.serializeViewBatches;
			PhotonNetwork.SerializeViewBatch serializeViewBatch = new PhotonNetwork.SerializeViewBatch(raiseEventBatch, 2);
			object key = raiseEventBatch;
			IDictionary dictionary = serializeViewBatches;
			object value;
			if (!dictionary.Contains(key))
			{
				object obj = raiseEventBatch;
				value = serializeViewBatch;
				key = obj;
				dictionary = serializeViewBatches;
				dictionary[key] = value;
			}
			serializeViewBatch.Add(viewData);
			RaiseEventOptions serializeRaiseEvOptions = PhotonNetwork.serializeRaiseEvOptions;
			object obj2;
			if (raiseEventOptions_0 == null)
			{
				obj2 = serializeRaiseEvOptions;
			}
			else
			{
				obj2 = new RaiseEventOptions
				{
					CachingOption = serializeRaiseEvOptions.CachingOption,
					Flags = serializeRaiseEvOptions.Flags,
					InterestGroup = serializeRaiseEvOptions.InterestGroup
				};
				object obj3 = obj2;
				RaiseEventOptions raiseEventOptions = raiseEventOptions_0;
				((RaiseEventOptions)obj3).TargetActors = raiseEventOptions.TargetActors;
				object obj4 = obj2;
				raiseEventOptions = raiseEventOptions_0;
				((RaiseEventOptions)obj4).Receivers = raiseEventOptions.Receivers;
			}
			object obj5 = obj2;
			bool reliable2 = serializeViewBatch.Batch.Reliable;
			List<object> objectUpdates = serializeViewBatch.ObjectUpdates;
			int currentLevelPrefix = PhotonNetwork.currentLevelPrefix;
			objectUpdates[0] = PhotonNetwork.ServerTimestamp + int_12;
			objectUpdates[1] = ((currentLevelPrefix != 0) ? ((object)(byte)currentLevelPrefix) : null);
			LoadBalancingClient networkingClient = PhotonNetwork.NetworkingClient;
			int num = (reliable2 ? 206 : 201);
			SendOptions sendOptions = (reliable2 ? SendOptions.SendReliable : SendOptions.SendUnreliable);
			RaiseEventOptions raiseEventOptions2 = (RaiseEventOptions)obj5;
			value = objectUpdates;
			networkingClient.OpRaiseEvent((byte)num, value, raiseEventOptions2, sendOptions);
			serializeViewBatch.Clear();
		}
		catch
		{
		}
	}

	public static GameEntityManager GetSuperInfectionEntityManager()
	{
		if ((UnityEngine.Object)(object)GameObject.Find("Networking Scripts/SuperInfectionManagers/SuperInfectionManager - Forest").GetComponent<GameEntityManager>() == null)
		{
			return null;
		}
		return GameObject.Find("Networking Scripts/SuperInfectionManagers/SuperInfectionManager - Forest").GetComponent<GameEntityManager>();
	}

	public static void SetLocalPlayerVelocity(Vector3 vector3_0)
	{
		try
		{
			((Component)GTPlayer.Instance).GetComponent<Rigidbody>().linearVelocity = vector3_0;
		}
		catch
		{
		}
	}

	public static void DestroyAllGameEntities()
	{
		_003C_003Ec__DisplayClass82_0 _003C_003Ec__DisplayClass82_1 = new _003C_003Ec__DisplayClass82_0();
		_003C_003Ec__DisplayClass82_1.gameEntityManager_0 = GetSuperInfectionEntityManager();
		if (!((UnityEngine.Object)(object)_003C_003Ec__DisplayClass82_1.gameEntityManager_0 == null) && _003C_003Ec__DisplayClass82_1.gameEntityManager_0.entities.Count != 0 && NetworkSystem.Instance.IsMasterClient)
		{
			List<GameEntity> entities = _003C_003Ec__DisplayClass82_1.gameEntityManager_0.entities;
			List<GameEntityId> list = Enumerable.Where(predicate: _003C_003Ec._003C_003Ec_0.method_1, source: entities).Select(_003C_003Ec._003C_003Ec_0.method_2).ToList();
			List<int> list2 = Enumerable.Select(selector: _003C_003Ec__DisplayClass82_1.method_0, source: list).ToList();
			int int_ = (list2.Count + 25 - 1) / 25;
			GorillaTagger instance = GorillaTagger.Instance;
			IEnumerator routine = smethod_55(_003C_003Ec__DisplayClass82_1.gameEntityManager_0, list2, 25, int_);
			((MonoBehaviour)instance).StartCoroutine(routine);
		}
	}

	public static bool HasBuilderReferences()
	{
		EnsureBuilderReferences();
		UnityEngine.Object obj = builderTable_0;
		if (obj != null)
		{
			obj = builderTableNetworking_0;
			return obj != null;
		}
		return false;
	}

	public static int GetButtonRaycastLayerMask()
	{
		return ~((1 << int_5) | (1 << int_6) | (1 << int_7) | (1 << int_8) | (1 << int_9) | (1 << int_10) | (1 << int_11));
	}

	private static IEnumerator smethod_55(GameEntityManager gameEntityManager_0, List<int> list_1, int int_12, int int_13)
	{
		return new _003CSendDestroyBatches_003Ed__83(0)
		{
			gameEntityManager_0 = gameEntityManager_0,
			list_0 = list_1,
			int_1 = int_12,
			int_2 = int_13
		};
	}

	public static void TeleportLocalPlayer(Vector3 vector3_0, bool bool_5 = true)
	{
		bool flag = bool_5;
		try
		{
			GTPlayer instance = GTPlayer.Instance;
			Component component = instance;
			component.transform.position = vector3_0;
			if (flag)
			{
				component = instance;
				component.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
			}
		}
		catch
		{
		}
	}

	public static void SyncBuilderTableToOthers()
	{
		try
		{
			if (!PhotonNetwork.IsMasterClient || builderTableNetworking_0 == null)
			{
				return;
			}
			MonoBehaviourPun monoBehaviourPun = builderTableNetworking_0;
			PhotonView photonView = monoBehaviourPun.photonView;
			object[] parameters = new object[2]
			{
				(byte)0,
				"CFGH5678"
			};
			RpcTarget target = RpcTarget.Others;
			string methodName = "SharedTableEventRPC";
			PhotonView photonView2 = photonView;
			photonView2.RPC(methodName, target, parameters);
			PhotonNetwork.SendAllOutgoingCommands();
			byte[] array = SerializeBuilderTable();
			if (array != null)
			{
				monoBehaviourPun = builderTableNetworking_0;
				PhotonView photonView3 = monoBehaviourPun.photonView;
				parameters = new object[1] { array.Length };
				target = RpcTarget.Others;
				methodName = "StartBuildTableRPC";
				photonView2 = photonView3;
				photonView2.RPC(methodName, target, parameters);
				byte[] array2 = new byte[1000];
				int num = 0;
				while (num < array.Length)
				{
					int num2 = Mathf.Min(1000, array.Length - num);
					Array.Copy(array, num, array2, 0, num2);
					num += num2;
					monoBehaviourPun = builderTableNetworking_0;
					PhotonView photonView4 = monoBehaviourPun.photonView;
					parameters = new object[2] { num2, array2 };
					target = RpcTarget.Others;
					methodName = "SendTableDataRPC";
					photonView2 = photonView4;
					photonView2.RPC(methodName, target, parameters);
				}
				PhotonNetwork.SendAllOutgoingCommands();
			}
		}
		catch
		{
		}
	}

	private static IEnumerator smethod_59(bool bool_5)
	{
		return new _003CDelayedKickResetCoroutine_003Ed__8(0)
		{
			bool_0 = bool_5
		};
	}

	public static bool CanLocalPlayerTag(Player player_0)
	{
		try
		{
			return GorillaGameManager.instance.LocalCanTag(PhotonNetwork.LocalPlayer, player_0);
		}
		catch
		{
			return false;
		}
	}

	public static bool IsMasterClient()
	{
		return PhotonNetwork.IsMasterClient;
	}

	private static IEnumerator smethod_64(VRRig vrrig_0, Vector3 vector3_0)
	{
		return new _003CRestoreRigAfterProjectile_003Ed__64(0)
		{
			vrrig_0 = vrrig_0,
			vector3_0 = vector3_0
		};
	}

	private static Color GetImpactColor(int int_12)
	{
		return int_12 switch
		{
			0 => Color.black, 
			1 => Color.blue, 
			2 => Color.HSVToRGB(Time.time * 0.5f % 1f, 1f, 1f), 
			3 => Color.cyan, 
			4 => Color.gray, 
			5 => Color.green, 
			6 => new Color(0.5f, 0.3f, 0.1f), 
			7 => Color.magenta, 
			8 => Color.red, 
			9 => Color.white, 
			10 => Color.yellow, 
			_ => Color.black, 
		};
	}

	public static void LaunchSnowballProjectile(Vector3 vector3_0, Vector3 vector3_1, Color color_0)
	{
		Vector3 vector = vector3_1;
		if (float_1 == -1f || !(Time.time >= float_1 + 2f))
		{
			return;
		}
		try
		{
			Vector3 v = vector;
			vector = v.ClampMagnitudeSafe(50f);
			Color color = default(Color);
			color.a = 1f;
			SnowballThrowable snowballThrowable = FindSnowballThrowable("SnowballRightAnchor");
			if (!(snowballThrowable == null))
			{
				snowballThrowable.SetSnowballActiveLocal(enabled: true);
				MonoBehaviour monoBehaviour;
				if (coroutine_1 != null)
				{
					GorillaTagger instance = GorillaTagger.Instance;
					Coroutine routine = coroutine_1;
					monoBehaviour = instance;
					monoBehaviour.StopCoroutine(routine);
				}
				GorillaTagger instance2 = GorillaTagger.Instance;
				IEnumerator routine2 = smethod_18(snowballThrowable);
				monoBehaviour = instance2;
				coroutine_1 = monoBehaviour.StartCoroutine(routine2);
				bool randomizeColor = snowballThrowable.randomizeColor;
				snowballThrowable.randomizeColor = true;
				VRRig.LocalRig.SetThrowableProjectileColor(isLeftHand: false, color);
				Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
				int[] int_ = Enumerable.Select(selector: _003C_003Ec._003C_003Ec_0.method_0, source: playerListOthers).ToArray();
				smethod_35(bool_5: false, Vector3.zero, int_);
				PhotonNetwork.SendAllOutgoingCommands();
				float x = ((Component)snowballThrowable).transform.lossyScale.x;
				Vector3 vector2 = vector;
				Color colour = color;
				bool randomColour = true;
				float scale = x;
				Vector3 velocity = vector2;
				Vector3 location = vector3_0;
				SlingshotProjectile slingshotProjectile = snowballThrowable.LaunchSnowballLocal(location, velocity, scale, randomColour, colour);
				if (PhotonNetwork.InRoom)
				{
					Color32 color2 = color;
					Vector3 vector3 = vector;
					int myProjectileCount = slingshotProjectile.myProjectileCount;
					Color32 color3 = color2;
					byte r = color3.r;
					color3 = color2;
					byte g = color3.g;
					color3 = color2;
					byte b = color3.b;
					color3 = color2;
					byte a = color3.a;
					byte b2 = b;
					byte g2 = g;
					byte r2 = r;
					randomColour = true;
					int projectileCount = myProjectileCount;
					global::RoomSystem.ProjectileSource projectileSource = global::RoomSystem.ProjectileSource.RightHand;
					location = vector3;
					v = vector3_0;
					global::RoomSystem.SendLaunchProjectile(v, location, projectileSource, projectileCount, randomColour, r2, g2, b2, a);
					PhotonNetwork.SendAllOutgoingCommands();
				}
				snowballThrowable.randomizeColor = randomizeColor;
				FlushOutgoingCommands();
			}
		}
		catch
		{
		}
	}

	public static void PlayHandTap(int int_12, bool bool_5 = false, float float_7 = 0.5f)
	{
		try
		{
			GorillaTagger.Instance.offlineVRRig.PlayHandTapLocal(int_12, bool_5, float_7);
		}
		catch
		{
		}
	}

	public static Transform GetHeadTransform()
	{
		try
		{
			return ((Component)GorillaTagger.Instance.headCollider).transform;
		}
		catch
		{
			return null;
		}
	}

	public static bool IsModEnabledByName(string string_6)
	{
		try
		{
			return MatBridge.IsModEnabledByName(((Component)ModManager.Instance).gameObject, string_6);
		}
		catch
		{
			return false;
		}
	}

	public static bool IsModEnabled(Type type_0)
	{
		try
		{
			return MatBridge.IsModEnabledFor(((Component)ModManager.Instance).gameObject, type_0);
		}
		catch
		{
			return false;
		}
	}

	public static void SetSerializationRate(int int_12)
	{
		MatBridge.SetSerializationRateFor(int_12);
	}

	public static void CreateGameEntities(List<GameEntityCreateData> list_1, Player player_0 = null, bool bool_5 = false)
	{
		bool flag = bool_5;
		if (!NetworkSystem.Instance.IsMasterClient)
		{
			return;
		}
		GameEntityManager gameEntityManager = GetSuperInfectionEntityManager();
		UnityEngine.Object obj = (UnityEngine.Object)(object)gameEntityManager;
		if (obj == null)
		{
			return;
		}
		SuperInfectionManager activeSuperInfectionManager = SuperInfectionManager.activeSuperInfectionManager;
		if ((object)activeSuperInfectionManager != null)
		{
			obj = activeSuperInfectionManager.zoneSuperInfection;
			if (obj != null)
			{
				goto IL_0077;
			}
		}
		else
		{
			obj = null;
			if (obj != null)
			{
				goto IL_0077;
			}
		}
		goto IL_0086;
		IL_0086:
		gameEntityManager.SetZoneState(GameEntityManager.ZoneState.Active);
		int num = 30;
		if (flag)
		{
			num = 20;
		}
		int int_ = (list_1.Count + num - 1) / num;
		GorillaTagger instance = GorillaTagger.Instance;
		IEnumerator routine = smethod_91(gameEntityManager, list_1, num, int_, player_0, flag);
		((MonoBehaviour)instance).StartCoroutine(routine);
		return;
		IL_0077:
		SuperInfectionManager.activeSuperInfectionManager.zoneSuperInfection.OnZoneInit();
		goto IL_0086;
	}

	public static BuilderTableNetworking GetBuilderTableNetworking()
	{
		EnsureBuilderReferences();
		return builderTableNetworking_0;
	}

	public static void smethod_75(bool bool_5 = false)
	{
		bool bool_6 = bool_5;
		MonoBehaviour monoBehaviour;
		if (coroutine_0 != null)
		{
			GorillaTagger instance = GorillaTagger.Instance;
			Coroutine routine = coroutine_0;
			monoBehaviour = instance;
			monoBehaviour.StopCoroutine(routine);
		}
		GorillaTagger instance2 = GorillaTagger.Instance;
		IEnumerator routine2 = smethod_59(bool_6);
		monoBehaviour = instance2;
		coroutine_0 = monoBehaviour.StartCoroutine(routine2);
	}

	public static Player FindPlayerByUserId(string string_6)
	{
		Player result = null;
		Player[] playerList = PhotonNetwork.PlayerList;
		foreach (Player player in playerList)
		{
			if (player.UserId == string_6)
			{
				result = player;
				break;
			}
		}
		return result;
	}

	public static SnowballThrowable FindSnowballThrowable(string string_6)
	{
		if (dictionary_1 == null)
		{
			dictionary_1 = new Dictionary<string, SnowballThrowable>();
			object obj = new SnowballMaker[2]
			{
				SnowballMaker.leftHandInstance,
				SnowballMaker.rightHandInstance
			};
			for (int i = 0; i < ((SnowballMaker[])obj).Length; i++)
			{
				int num = i;
				SnowballMaker snowballMaker = ((SnowballMaker[])obj)[num];
				UnityEngine.Object obj2 = snowballMaker;
				if (obj2 == null)
				{
					continue;
				}
				SnowballThrowable[] snowballs = snowballMaker.snowballs;
				for (int j = 0; j < snowballs.Length; j++)
				{
					num = j;
					SnowballThrowable snowballThrowable = snowballs[num];
					try
					{
						Component component = snowballThrowable;
						component = component.transform.parent;
						obj2 = component.gameObject;
						string name = obj2.name;
						if (!dictionary_1.ContainsKey(name))
						{
							dictionary_1.Add(name, snowballThrowable);
						}
					}
					catch
					{
					}
				}
			}
		}
		string key = string_6 + "(Clone)";
		if (dictionary_1 != null && dictionary_1.ContainsKey(key))
		{
			return dictionary_1[key];
		}
		return null;
	}

	public static BuilderTable GetBuilderTable()
	{
		EnsureBuilderReferences();
		return builderTable_0;
	}

	private static void CaptureLastOutgoingPacket()
	{
		try
		{
			LoadBalancingPeer loadBalancingPeer = PhotonNetwork.NetworkingClient.LoadBalancingPeer;
			FieldInfo field = loadBalancingPeer.GetType().GetField("outgoingStreamQueue", BindingFlags.Instance | BindingFlags.NonPublic);
			if (field != null && field.GetValue(loadBalancingPeer) is IList list)
			{
				ICollection collection = list;
				if (collection.Count > 0)
				{
					collection = list;
					byte_0 = list[collection.Count - 1] as byte[];
				}
			}
		}
		catch
		{
			byte_0 = null;
		}
	}

	public static Vector3 GetLeftHandPosition()
	{
		Transform leftHandTransform = GorillaTagger.Instance.leftHandTransform;
		GTPlayer instance = GTPlayer.Instance;
		return leftHandTransform.position + leftHandTransform.rotation * (instance.LeftHand.handOffset * instance.scale);
	}

	public static void CreateGameEntity(int int_12, Vector3 vector3_0, Quaternion quaternion_0)
	{
		if (!NetworkSystem.Instance.IsMasterClient)
		{
			return;
		}
		GameEntityManager gameEntityManager = GetSuperInfectionEntityManager();
		UnityEngine.Object obj = (UnityEngine.Object)(object)gameEntityManager;
		if (obj == null)
		{
			return;
		}
		SuperInfectionManager activeSuperInfectionManager = SuperInfectionManager.activeSuperInfectionManager;
		if ((object)activeSuperInfectionManager != null)
		{
			obj = activeSuperInfectionManager.zoneSuperInfection;
			if (obj != null)
			{
				goto IL_007e;
			}
		}
		else
		{
			obj = null;
			if (obj != null)
			{
				goto IL_007e;
			}
		}
		goto IL_008d;
		IL_008d:
		gameEntityManager.SetZoneState(GameEntityManager.ZoneState.Active);
		int numToCreate = 1 + gameEntityManager.FactoryGetBuiltInEntityCountById(int_12);
		int num = gameEntityManager.CreateNetId(numToCreate);
		PhotonView photonView = gameEntityManager.photonView;
		object[] object_ = new object[6]
		{
			new int[1] { num },
			new int[1] { int_12 },
			new long[1] { BitPackUtils.PackWorldPosForNetwork(vector3_0) },
			new int[1] { BitPackUtils.PackQuaternionForNetwork(quaternion_0) },
			new long[1],
			new int[1] { -1 }
		};
		photonView.SendRpc("CreateItemRPC", RpcTarget.All, object_);
		FlushOutgoingCommands();
		return;
		IL_007e:
		SuperInfectionManager.activeSuperInfectionManager.zoneSuperInfection.OnZoneInit();
		goto IL_008d;
	}

	public static void smethod_82()
	{
		try
		{
			GameObject gameObject = GameObject.Find("PhotonMono");
			PhotonHandler photonHandler;
			if ((object)gameObject != null)
			{
				photonHandler = gameObject.GetComponent<PhotonHandler>();
				UnityEngine.Object obj = photonHandler;
				if (!(obj != null))
				{
					return;
				}
			}
			else
			{
				photonHandler = null;
				UnityEngine.Object obj = photonHandler;
				if (!(obj != null))
				{
					return;
				}
			}
			Traverse.Create((object)photonHandler).Field("nextSendTickCountOnSerialize").SetValue((object)(int)(Time.realtimeSinceStartup * 1000f));
		}
		catch
		{
		}
	}

	public static void SetAllMonkeBallTeams(bool bool_5)
	{
		NetPlayer[] allNetPlayers = NetworkSystem.Instance.AllNetPlayers;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int value = (bool_5 ? 1 : 0);
		NetPlayer[] array = allNetPlayers;
		foreach (NetPlayer netPlayer in array)
		{
			dictionary[netPlayer.ActorNumber] = value;
		}
		SendMonkeBallGameState(dictionary);
	}

	public static void SendStatusEffect(int statusEffect, RaiseEventOptions raiseEventOptions_0)
	{
		object[] array = new object[1] { statusEffect };
		PhotonNetwork.RaiseEvent(3, new object[3]
		{
			NetworkSystem.Instance.ServerTimestamp,
			(byte)2,
			array
		}, raiseEventOptions_0, SendOptions.SendUnreliable);
		FlushOutgoingCommands();
	}

	public static Quaternion GetRandomRotation()
	{
		return UnityEngine.Random.rotation;
	}

	public static float GetLocalPlayerScale()
	{
		try
		{
			return GTPlayer.Instance.scale;
		}
		catch
		{
			return 1f;
		}
	}

	public static BuilderSetManager GetBuilderSetManager()
	{
		EnsureBuilderReferences();
		return builderSetManager_0;
	}

	public static PhotonView GetGameModePhotonView()
	{
		try
		{
			GameObject gameObject = GameObject.Find("Player Objects/RigCache/Network Parent/GameMode(Clone)");
			if (!(gameObject != null))
			{
				return null;
			}
			return gameObject.GetComponent<PhotonView>();
		}
		catch
		{
			return null;
		}
	}

	private static IEnumerator smethod_91(GameEntityManager gameEntityManager_0, List<GameEntityCreateData> list_1, int int_12, int int_13, Player player_0 = null, bool bool_5 = false)
	{
		return new _003CSendCreateBatches_003Ed__80(0)
		{
			gameEntityManager_0 = gameEntityManager_0,
			list_0 = list_1,
			int_1 = int_12,
			int_2 = int_13,
			player_0 = player_0,
			bool_0 = bool_5
		};
	}

	public static void ResetPlayerStateCycle()
	{
		dictionary_3.Clear();
	}

	public static void DestroyGameEntities(List<int> list_1)
	{
		GameEntityManager gameEntityManager = GetSuperInfectionEntityManager();
		if (!((UnityEngine.Object)(object)gameEntityManager == null) && NetworkSystem.Instance.IsMasterClient)
		{
			int int_ = (list_1.Count + 25 - 1) / 25;
			GorillaTagger instance = GorillaTagger.Instance;
			IEnumerator routine = smethod_33(gameEntityManager, list_1, 25, int_);
			((MonoBehaviour)instance).StartCoroutine(routine);
		}
	}

	public static VRRig GetRig(Player player_0)
	{
		return MatBridge.GetVRRigFor(player_0);
	}

	public static bool IsInfected(Player player_0)
	{
		return MatBridge.IsInfected(player_0);
	}

	public static void InitializeGameEntityPrefabMap()
	{
		if (bool_2)
		{
			return;
		}
		try
		{
			SuperInfectionManager activeSuperInfectionManager = SuperInfectionManager.activeSuperInfectionManager;
			GameEntityManager gameEntityManager;
			if ((object)activeSuperInfectionManager != null)
			{
				gameEntityManager = activeSuperInfectionManager.gameEntityManager;
				UnityEngine.Object obj = (UnityEngine.Object)(object)gameEntityManager;
				if (obj == null)
				{
					return;
				}
			}
			else
			{
				gameEntityManager = null;
				UnityEngine.Object obj = (UnityEngine.Object)(object)gameEntityManager;
				if (obj == null)
				{
					return;
				}
			}
			foreach (KeyValuePair<int, GameObject> item in gameEntityManager.itemPrefabFactory)
			{
				UnityEngine.Object obj = item.Value;
				if (obj != null)
				{
					Dictionary<string, int> dictionary = dictionary_2;
					obj = item.Value;
					if (!dictionary.ContainsKey(obj.name))
					{
						Dictionary<string, int> dictionary2 = dictionary_2;
						obj = item.Value;
						dictionary2[obj.name] = item.Key;
					}
				}
			}
			bool_2 = dictionary_2.Count > 0;
		}
		catch
		{
		}
	}

	public static void SendSplashEffectToPlayers(int[] int_12)
	{
		object obj = ((Component)GorillaTagger.Instance.offlineVRRig).transform.position;
		GorillaTagger.Instance.myVRRig.GetView.SendRpc("RPC_PlaySplashEffect", int_12, (Vector3)obj, Quaternion.identity, float.NaN, 0.5f, false, true);
		PhotonNetwork.SendAllOutgoingCommands();
	}

	public static (Vector3 position, Quaternion rotation) GetLeftHandPose()
	{
		Transform leftHandTransform = GorillaTagger.Instance.leftHandTransform;
		GTPlayer instance = GTPlayer.Instance;
		Quaternion item = leftHandTransform.rotation * instance.LeftHand.handRotOffset;
		return (position: leftHandTransform.position + leftHandTransform.rotation * (instance.LeftHand.handOffset * instance.scale), rotation: item);
	}
}
