using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu_Mat;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Morphine_Menu.Core.Modules.Visuals;

[Mod("Admin/Mod Tags", "Visuals", "Shows Admin/Mod tag above authorized users.", false, 7, ModType.Toggle, false)]
internal class AdminTags : MonoBehaviour
{
	private static class MiniJsonParser
	{
		private class Parser
		{
			private string string_0;

			private int int_0;

			public Parser(string jsonString)
			{
				string_0 = jsonString;
				int_0 = 0;
			}

			public object method_0()
			{
				method_5();
				if (int_0 >= string_0.Length)
				{
					return null;
				}
				return string_0[int_0] switch
				{
					'"' => method_3(), 
					'[' => method_2(), 
					'{' => method_1(), 
					_ => method_4(), 
				};
			}

			private Dictionary<string, object> method_1()
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				int_0++;
				method_5();
				while (int_0 < string_0.Length && string_0[int_0] != '}')
				{
					if (string_0[int_0] == ',')
					{
						int_0++;
						method_5();
					}
					string key = method_3();
					method_5();
					int_0++;
					method_5();
					object value = method_0();
					dictionary[key] = value;
					method_5();
				}
				int_0++;
				return dictionary;
			}

			private List<object> method_2()
			{
				List<object> list = new List<object>();
				int_0++;
				method_5();
				while (int_0 < string_0.Length && string_0[int_0] != ']')
				{
					if (string_0[int_0] == ',')
					{
						int_0++;
						method_5();
					}
					list.Add(method_0());
					method_5();
				}
				int_0++;
				return list;
			}

			private string method_3()
			{
				int_0++;
				int num = int_0;
				while (int_0 < string_0.Length && string_0[int_0] != '"')
				{
					int_0++;
				}
				string result = string_0.Substring(num, int_0 - num);
				int_0++;
				return result;
			}

			private object method_4()
			{
				int num = int_0;
				while (int_0 < string_0.Length && (char.IsDigit(string_0[int_0]) || string_0[int_0] == '-' || string_0[int_0] == '.'))
				{
					int_0++;
				}
				string text = string_0.Substring(num, int_0 - num);
				if (text.Contains("."))
				{
					return double.Parse(text);
				}
				return long.Parse(text);
			}

			private void method_5()
			{
				while (int_0 < string_0.Length && char.IsWhiteSpace(string_0[int_0]))
				{
					int_0++;
				}
			}
		}

		public static object smethod_0(string string_0)
		{
			if (string.IsNullOrEmpty(string_0))
			{
				return null;
			}
			return new Parser(string_0).method_0();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct _003CFetchAdminList_003Ed__6 : IAsyncStateMachine
	{
		public int int_0;

		public AsyncVoidMethodBuilder asyncVoidMethodBuilder_0;

		public AdminTags adminTags_0;

		private TaskAwaiter<string> taskAwaiter_0;

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			asyncVoidMethodBuilder_0.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		private void MoveNext()
		{
			int num = int_0;
			AdminTags adminTags = adminTags_0;
			try
			{
				try
				{
					object obj2;
					if (num != 0)
					{
						TaskAwaiter<string> awaiter = httpClient_0.GetStringAsync("https://rexon.space/1234q5wretasfd").GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							int_0 = 0;
							taskAwaiter_0 = awaiter;
							asyncVoidMethodBuilder_0.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						string result = awaiter.GetResult();
						string string_ = result;
						object obj = adminTags.method_3(string_);
						obj2 = obj;
						if (obj2 != null)
						{
							goto IL_0139;
						}
					}
					else
					{
						TaskAwaiter<string> taskAwaiter = taskAwaiter_0;
						TaskAwaiter<string> awaiter = taskAwaiter;
						taskAwaiter_0 = default(TaskAwaiter<string>);
						num = -1;
						int_0 = -1;
						string result2 = awaiter.GetResult();
						string string_ = result2;
						obj2 = adminTags.method_3(string_);
						if (obj2 != null)
						{
							goto IL_0139;
						}
					}
					goto end_IL_0010;
					IL_0139:
					Dictionary<string, object> dictionary = obj2 as Dictionary<string, object>;
					Dictionary<string, object> dictionary2 = dictionary;
					if (dictionary2 != null && dictionary2.ContainsKey("data"))
					{
						string text = dictionary2["data"].ToString();
						string string_2 = text;
						string text2 = adminTags.method_1(string_2);
						string string_3 = text2;
						Dictionary<string, object> dictionary3 = adminTags.method_3(string_3) as Dictionary<string, object>;
						Dictionary<string, object> dictionary4 = dictionary3;
						if (dictionary4 != null && dictionary4.ContainsKey("userids") && dictionary4["userids"] is List<object> list)
						{
							dictionary_1.Clear();
							List<object>.Enumerator enumerator = list.GetEnumerator();
							List<object>.Enumerator enumerator2 = enumerator;
							try
							{
								while (enumerator2.MoveNext())
								{
									while (true)
									{
										object current = enumerator2.Current;
										string text3;
										string value;
										if (current is Dictionary<string, object> dictionary5)
										{
											if (!dictionary5.ContainsKey("id"))
											{
												text3 = null;
												if (!dictionary5.ContainsKey("role"))
												{
													goto IL_02c9;
												}
											}
											else
											{
												string text4 = dictionary5["id"].ToString();
												text3 = text4;
												if (!dictionary5.ContainsKey("role"))
												{
													goto IL_02c9;
												}
											}
											value = dictionary5["role"].ToString();
											if (text3 == null)
											{
												break;
											}
											goto IL_02fb;
										}
										if (current == null)
										{
											break;
										}
										dictionary_1[current.ToString()] = "Admin";
										if (enumerator2.MoveNext())
										{
											continue;
										}
										goto end_IL_0341;
										IL_02c9:
										value = "Admin";
										if (text3 == null)
										{
											break;
										}
										goto IL_02fb;
										IL_02fb:
										dictionary_1[text3] = value;
										break;
									}
									continue;
									end_IL_0341:
									break;
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								}
							}
							bool_0 = true;
						}
					}
					end_IL_0010:;
				}
				catch (Exception)
				{
				}
			}
			catch (Exception ex2)
			{
				Exception ex3 = ex2;
				Exception exception = ex3;
				int_0 = -2;
				asyncVoidMethodBuilder_0.SetException(exception);
				return;
			}
			int_0 = -2;
			asyncVoidMethodBuilder_0.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}
	}

	private static Dictionary<VRRig, GameObject> dictionary_0 = new Dictionary<VRRig, GameObject>();

	private static Dictionary<string, string> dictionary_1 = new Dictionary<string, string>();

	private static bool bool_0 = false;

	private static HttpClient httpClient_0 = new HttpClient
	{
		Timeout = TimeSpan.FromSeconds(10.0)
	};

	private void OnEnable()
	{
		if (!bool_0)
		{
			method_0();
		}
	}

	private void Update()
	{
		if (!PhotonNetwork.InRoom)
		{
			method_4();
			return;
		}
		List<VRRig> list = new List<VRRig>();
		foreach (KeyValuePair<VRRig, GameObject> item in dictionary_0)
		{
			UnityEngine.Object obj = item.Key;
			if (!(obj == null))
			{
				Component component = item.Key;
				obj = component.gameObject;
				if (!(obj == null))
				{
					component = item.Key;
					if (component.gameObject.activeInHierarchy)
					{
						continue;
					}
				}
			}
			obj = item.Value;
			if (obj != null)
			{
				obj = item.Value;
				UnityEngine.Object.Destroy(obj);
			}
			list.Add(item.Key);
		}
		foreach (VRRig item2 in list)
		{
			dictionary_0.Remove(item2);
		}
		Player[] playerListOthers = PhotonNetwork.PlayerListOthers;
		foreach (Player player in playerListOthers)
		{
			VRRig vRRigFor = MatBridge.GetVRRigFor(player);
			UnityEngine.Object obj = vRRigFor;
			if (obj == null || vRRigFor.isOfflineVRRig || !dictionary_1.ContainsKey(player.UserId))
			{
				continue;
			}
			string text = dictionary_1[player.UserId];
			if (dictionary_0.ContainsKey(vRRigFor))
			{
				obj = dictionary_0[vRRigFor];
				if (!(obj == null))
				{
					goto IL_034b;
				}
			}
			TextMeshPro playerText = vRRigFor.playerText1;
			obj = playerText;
			if (obj == null)
			{
				continue;
			}
			Component component = playerText;
			GameObject gameObject = UnityEngine.Object.Instantiate(component.gameObject);
			TextMeshPro component2 = gameObject.GetComponent<TextMeshPro>();
			obj = component2;
			if (obj != null)
			{
				string text2 = text;
				TMP_Text tMP_Text = component2;
				tMP_Text.text = text2;
				text2 = "Mod";
				Color color = ((text == text2) ? new Color(1f, 0.5f, 0f) : new Color(1f, 0.843f, 0f));
				((Graphic)component2).color = color;
				float fontSize = 3f;
				tMP_Text = component2;
				tMP_Text.fontSize = fontSize;
				fontSize = 10f;
				tMP_Text = component2;
				tMP_Text.fontSizeMax = fontSize;
				gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
			}
			dictionary_0[vRRigFor] = gameObject;
			goto IL_034b;
			IL_034b:
			if (dictionary_0.ContainsKey(vRRigFor))
			{
				obj = dictionary_0[vRRigFor];
				if (obj != null)
				{
					GameObject obj2 = dictionary_0[vRRigFor];
					Transform obj3 = obj2.transform;
					component = vRRigFor;
					obj3.position = component.transform.position + new Vector3(0f, 0.5f, 0f);
					Transform obj4 = obj2.transform;
					component = Camera.main;
					obj4.LookAt(component.transform);
					obj2.transform.Rotate(0f, 180f, 0f);
				}
			}
		}
	}

	private void method_0()
	{
		_003CFetchAdminList_003Ed__6 stateMachine = default(_003CFetchAdminList_003Ed__6);
		stateMachine.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		stateMachine.adminTags_0 = this;
		stateMachine.int_0 = -1;
		stateMachine.asyncVoidMethodBuilder_0.Start(ref stateMachine);
	}

	private string method_1(string string_0)
	{
		byte[] array = method_2();
		int num = string_0.Length / 2;
		byte[] array2 = new byte[num];
		for (int i = 0; i < num; i++)
		{
			array2[i] = Convert.ToByte(string_0.Substring(i * 2, 2), 16);
		}
		byte[] array3 = new byte[16];
		byte[] array4 = new byte[8];
		byte[] array5 = new byte[array2.Length - 24];
		int length = 16;
		int destinationIndex = 0;
		Array destinationArray = array3;
		int sourceIndex = 0;
		Array sourceArray = array2;
		Array.Copy(sourceArray, sourceIndex, destinationArray, destinationIndex, length);
		length = 8;
		destinationIndex = 0;
		destinationArray = array4;
		sourceIndex = 16;
		sourceArray = array2;
		Array.Copy(sourceArray, sourceIndex, destinationArray, destinationIndex, length);
		length = array5.Length;
		destinationIndex = 0;
		destinationArray = array5;
		sourceIndex = 24;
		sourceArray = array2;
		Array.Copy(sourceArray, sourceIndex, destinationArray, destinationIndex, length);
		int num2 = 0;
		for (int j = 0; j < array3.Length; j++)
		{
			num2 += array3[j];
		}
		num2 %= array.Length;
		byte[] array6 = new byte[array5.Length];
		for (int k = 0; k < array5.Length; k++)
		{
			int num3 = (num2 + k) % array.Length;
			array6[k] = (byte)(array5[k] ^ array[num3] ^ array3[k % 16]);
		}
		return Encoding.UTF8.GetString(array6);
	}

	private byte[] method_2()
	{
		byte[] array = new byte[512];
		Buffer.BlockCopy(dst: array, src: new byte[512]
		{
			95, 6, 48, 19, 140, 139, 83, 7, 77, 238,
			70, 102, 122, 102, 148, 89, 75, 182, 201, 102,
			0, 123, 12, 172, 86, 133, 34, 204, 181, 44,
			195, 195, 148, 232, 68, 59, 36, 42, 128, 117,
			134, 55, 94, 233, 128, 252, 212, 150, 114, 158,
			44, 93, 239, 169, 91, 32, 164, 207, 229, 180,
			84, 137, 119, 142, 86, 48, 70, 32, 130, 2,
			110, 12, 49, 146, 252, 93, 163, 26, 144, 130,
			235, 180, 2, 33, 224, 55, 156, 60, 151, 39,
			238, 247, 88, 252, 53, 77, 247, 153, 36, 227,
			225, 179, 206, 83, 214, 210, 118, 98, 189, 92,
			12, 227, 187, 42, 84, 154, 13, 215, 29, 204,
			213, 104, 62, 42, 26, 44, 160, 128, 38, 58,
			223, 123, 84, 107, 164, 156, 70, 26, 226, 21,
			198, 216, 222, 232, 195, 133, 23, 159, 219, 167,
			105, 19, 193, 25, 136, 196, 162, 42, 138, 147,
			25, 178, 175, 151, 241, 155, 255, 135, 230, 136,
			143, 128, 209, 37, 99, 173, 177, 155, 92, 13,
			235, 149, 255, 246, 31, 213, 117, 15, 28, 218,
			56, 165, 106, 33, 84, 166, 213, 75, 82, 186,
			225, 141, 59, 39, 66, 102, 116, 251, 64, 54,
			56, 129, 164, 173, 174, 113, 209, 92, 247, 167,
			88, 114, 172, 61, 249, 1, 138, 115, 233, 240,
			120, 16, 214, 47, 143, 13, 136, 161, 56, 2,
			168, 87, 47, 97, 122, 203, 60, 114, 67, 147,
			155, 0, 150, 118, 164, 112, 111, 54, 141, 97,
			134, 11, 67, 82, 40, 54, 205, 173, 155, 214,
			157, 73, 246, 24, 28, 48, 119, 227, 200, 77,
			189, 63, 191, 55, 116, 241, 190, 180, 42, 108,
			55, 201, 81, 158, 173, 242, 145, 5, 3, 243,
			18, 191, 49, 89, 101, 86, 66, 6, 205, 63,
			182, 42, 87, 7, 192, 213, 34, 71, 1, 177,
			239, 85, 165, 98, 77, 40, 161, 23, 107, 239,
			86, 12, 185, 106, 230, 241, 15, 73, 0, 136,
			15, 153, 211, 155, 162, 89, 230, 21, 21, 214,
			175, 100, 232, 9, 137, 139, 184, 14, 152, 132,
			129, 185, 236, 219, 64, 59, 28, 241, 201, 94,
			88, 91, 16, 217, 202, 154, 206, 37, 182, 63,
			203, 67, 171, 153, 218, 77, 164, 152, 158, 239,
			122, 246, 83, 10, 131, 71, 185, 192, 163, 244,
			234, 24, 200, 207, 161, 34, 221, 94, 13, 41,
			74, 26, 126, 14, 125, 186, 131, 129, 192, 240,
			182, 102, 170, 57, 20, 150, 223, 0, 7, 185,
			34, 141, 116, 183, 119, 160, 24, 235, 165, 86,
			239, 106, 36, 28, 24, 111, 186, 237, 74, 174,
			158, 133, 48, 227, 59, 48, 255, 61, 200, 226,
			131, 148, 61, 152, 107, 72, 209, 28, 195, 106,
			152, 156, 72, 67, 130, 9, 178, 201, 6, 220,
			166, 32, 95, 106, 159, 109, 59, 174, 179, 114,
			195, 121, 48, 131, 254, 32, 53, 119, 47, 63,
			215, 7, 229, 245, 25, 130, 0, 60, 20, 66,
			246, 164
		}, srcOffset: 0, dstOffset: 0, count: 512);
		return array;
	}

	private object method_3(string string_0)
	{
		if (string_0 == null)
		{
			return null;
		}
		return MiniJsonParser.smethod_0(string_0);
	}

	private void method_4()
	{
		foreach (KeyValuePair<VRRig, GameObject> item in dictionary_0)
		{
			UnityEngine.Object obj = item.Value;
			if (obj != null)
			{
				obj = item.Value;
				UnityEngine.Object.Destroy(obj);
			}
		}
		dictionary_0.Clear();
	}

	private void OnDisable()
	{
		method_4();
	}

	private void OnDestroy()
	{
		method_4();
	}
}
