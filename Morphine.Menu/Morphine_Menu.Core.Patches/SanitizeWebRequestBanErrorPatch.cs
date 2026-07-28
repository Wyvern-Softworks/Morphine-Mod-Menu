using System;
using System.Collections.Generic;
using HarmonyLib;
using PlayFab;
using PlayFab.Internal;

namespace Morphine_Menu.Core.Patches;

[HarmonyPatch(typeof(PlayFabWebRequest), "MakeApiCall")]
public class SanitizeWebRequestBanErrorPatch
{
	private sealed class _003C_003Ec__DisplayClass0_0
	{
		public Action<PlayFabError> action_0;

		internal void method_0(PlayFabError playFabError_0)
		{
			try
			{
				_003C_003Ec__DisplayClass0_0 _003C_003Ec__DisplayClass0_1;
				if (playFabError_0 != null)
				{
					PlayFabError playFabError = playFabError_0;
					if (playFabError.ErrorMessage != null)
					{
						playFabError = playFabError_0;
						string text = playFabError.ErrorMessage.ToLower();
						string value = "ban";
						string text2 = text;
						if (!text2.Contains(value))
						{
							playFabError = playFabError_0;
							string text3 = playFabError.ErrorMessage.ToLower();
							value = "banned";
							text2 = text3;
							if (!text2.Contains(value))
							{
								playFabError = playFabError_0;
								string text4 = playFabError.ErrorMessage.ToLower();
								value = "suspended";
								text2 = text4;
								if (!text2.Contains(value))
								{
									playFabError = playFabError_0;
									string text5 = playFabError.ErrorMessage.ToLower();
									value = "suspension";
									text2 = text5;
									if (!text2.Contains(value))
									{
										goto IL_0128;
									}
								}
							}
						}
						PlayFabError playFabError3;
						PlayFabError playFabError2 = (playFabError3 = new PlayFabError());
						playFabError3.Error = PlayFabErrorCode.UnknownError;
						text2 = "An unknown error occurred.";
						playFabError3 = playFabError2;
						playFabError3.ErrorMessage = text2;
						playFabError2.ErrorDetails = new Dictionary<string, List<string>>();
						PlayFabError obj = playFabError2;
						_003C_003Ec__DisplayClass0_1 = this;
						_003C_003Ec__DisplayClass0_1.action_0?.Invoke(obj);
						return;
					}
				}
				goto IL_0128;
				IL_0128:
				_003C_003Ec__DisplayClass0_1 = this;
				Action<PlayFabError> action = _003C_003Ec__DisplayClass0_1.action_0;
				if (action != null)
				{
					PlayFabError playFabError3 = playFabError_0;
					action(playFabError3);
				}
			}
			catch
			{
			}
		}
	}

	private static bool Prefix(object reqContainerObj)
	{
		try
		{
			if (reqContainerObj != null)
			{
				object obj = reqContainerObj;
				CallRequestContainer callRequestContainer = (CallRequestContainer)obj;
				if (callRequestContainer.ErrorCallback != null)
				{
					_003C_003Ec__DisplayClass0_0 _003C_003Ec__DisplayClass0_1 = new _003C_003Ec__DisplayClass0_0();
					callRequestContainer = (CallRequestContainer)obj;
					_003C_003Ec__DisplayClass0_1.action_0 = callRequestContainer.ErrorCallback;
					Action<PlayFabError> errorCallback = _003C_003Ec__DisplayClass0_1.method_0;
					((CallRequestContainer)obj).ErrorCallback = errorCallback;
				}
				goto IL_0065;
			}
		}
		catch
		{
			goto IL_0065;
		}
		return true;
		IL_0065:
		return true;
	}
}
