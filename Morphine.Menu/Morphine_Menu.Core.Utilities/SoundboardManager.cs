using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using Photon.Voice.Unity;
using UnityEngine;
using UnityEngine.Networking;

namespace Morphine_Menu.Core.Utilities;

internal static class SoundboardManager
{
	private sealed class _003CLoadAndPlayAudio_003Ed__17 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int int_0;

		private UnityWebRequestAsyncOperation unityWebRequestAsyncOperation_0;

		public string string_0;

		public string string_1;

		private string string_2;

		private UnityWebRequest unityWebRequest_0;

		object IEnumerator<object>.Current => unityWebRequestAsyncOperation_0;

		object IEnumerator.Current => unityWebRequestAsyncOperation_0;

		public _003CLoadAndPlayAudio_003Ed__17(int _003C_003E1__state)
		{
			int_0 = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
			_003CLoadAndPlayAudio_003Ed__17 _003CLoadAndPlayAudio_003Ed__18 = this;
			_003CLoadAndPlayAudio_003Ed__18.string_2 = null;
			_003CLoadAndPlayAudio_003Ed__18 = this;
			_003CLoadAndPlayAudio_003Ed__18.unityWebRequest_0 = null;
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
				string_2 = Path.GetFileName(string_0);
				int num = -1;
				for (int i = 0; i < list_0.Count; i++)
				{
					if (list_0[i] == string_2)
					{
						num = i;
						break;
					}
				}
				if (num == -1)
				{
					unityWebRequest_0 = UnityWebRequestMultimedia.GetAudioClip("file://" + string_0, AudioType.UNKNOWN);
					unityWebRequestAsyncOperation_0 = unityWebRequest_0.SendWebRequest();
					int_0 = 1;
					return true;
				}
				if (SoundboardManager.string_1 == string_1 && num < list_1.Count)
				{
					ApplyClip(list_1[num]);
				}
				break;
			}
			case 1:
				int_0 = -1;
				if (unityWebRequest_0.result == UnityWebRequest.Result.Success)
				{
					AudioClip content = DownloadHandlerAudioClip.GetContent(unityWebRequest_0);
					list_0.Add(string_2);
					list_1.Add(content);
					if (SoundboardManager.string_1 == string_1)
					{
						ApplyClip(content);
					}
				}
				unityWebRequest_0 = null;
				break;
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

	private static List<string> list_0 = new List<string>();

	private static List<AudioClip> list_1 = new List<AudioClip>();

	private static string string_0 = null;

	private static string string_1 = null;

	internal static bool bool_0 = true;

	public static string CurrentlyPlaying => string_1;

	public static bool HearSelf
	{
		get
		{
			return bool_0;
		}
		set
		{
			bool debugEchoMode = (bool_0 = value);
			if (string_1 == null)
			{
				return;
			}
			UnityEngine.Object obj = GorillaTagger.Instance;
			if (obj != null)
			{
				Recorder myRecorder = GorillaTagger.Instance.myRecorder;
				obj = myRecorder;
				if (obj != null && myRecorder.SourceType == Recorder.InputSourceType.AudioClip)
				{
					myRecorder.DebugEchoMode = debugEchoMode;
				}
			}
		}
	}

	public static void InitializeAudioDirectory()
	{
		try
		{
			string_0 = Paths.PluginPath + Path.DirectorySeparatorChar + "MorphineAudios";
			if (!Directory.Exists(string_0))
			{
				Directory.CreateDirectory(string_0);
			}
		}
		catch
		{
		}
	}

	public static string[] GetAvailableClips()
	{
		if (string_0 == null || string_0.Length == 0)
		{
			InitializeAudioDirectory();
		}
		if (string_0 == null || !Directory.Exists(string_0))
		{
			return new string[0];
		}
		List<string> list = new List<string>();
		List<string> list2;
		try
		{
			string[] files = Directory.GetFiles(string_0);
			foreach (string text in files)
			{
				if (text == null)
				{
					continue;
				}
				string extension = Path.GetExtension(text);
				if (extension == null)
				{
					continue;
				}
				extension = extension.ToLower();
				bool flag = false;
				switch (extension)
				{
				case ".mp3":
					flag = true;
					break;
				case ".wav":
					flag = true;
					break;
				case ".ogg":
					flag = true;
					break;
				case ".m4a":
					flag = true;
					break;
				}
				if (flag)
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
					if (fileNameWithoutExtension != null && fileNameWithoutExtension.Length > 0)
					{
						list2 = list;
						list2.Add(fileNameWithoutExtension);
					}
				}
			}
		}
		catch
		{
		}
		list2 = list;
		return list2.ToArray();
	}

	public static bool IsPlaying(string string_2)
	{
		if (string_1 != null)
		{
			return string_1 == string_2;
		}
		return false;
	}

	public static bool HasActiveClip()
	{
		return string_1 != null;
	}

	public static void Play(string string_2)
	{
		if (string_1 != null && string_1 != string_2)
		{
			Stop();
		}
		string text = ResolveClipPath(string_2);
		if (text != null && File.Exists(text))
		{
			string_1 = string_2;
			GorillaTagger instance = GorillaTagger.Instance;
			IEnumerator routine = LoadAndPlay(text, string_2);
			((MonoBehaviour)instance).StartCoroutine(routine);
		}
	}

	public static void Stop()
	{
		string_1 = null;
		UnityEngine.Object obj = GorillaTagger.Instance;
		if (!(obj == null))
		{
			Recorder myRecorder = GorillaTagger.Instance.myRecorder;
			obj = myRecorder;
			if (!(obj == null) && myRecorder.SourceType == Recorder.InputSourceType.AudioClip)
			{
				myRecorder.SourceType = Recorder.InputSourceType.Microphone;
				myRecorder.DebugEchoMode = false;
				myRecorder.RestartRecording(force: true);
				myRecorder.TransmitEnabled = true;
				GameUtilities.FlushOutgoingCommands();
			}
		}
	}

	private static string ResolveClipPath(string string_2)
	{
		if (string_0 == null || string_0.Length == 0)
		{
			InitializeAudioDirectory();
		}
		if (string_0 == null)
		{
			return null;
		}
		string text = string_0 + Path.DirectorySeparatorChar + string_2 + ".mp3";
		if (File.Exists(text))
		{
			return text;
		}
		string text2 = string_0 + Path.DirectorySeparatorChar + string_2 + ".wav";
		if (File.Exists(text2))
		{
			return text2;
		}
		string text3 = string_0 + Path.DirectorySeparatorChar + string_2 + ".ogg";
		if (File.Exists(text3))
		{
			return text3;
		}
		string text4 = string_0 + Path.DirectorySeparatorChar + string_2 + ".m4a";
		if (File.Exists(text4))
		{
			return text4;
		}
		return text;
	}

	private static IEnumerator LoadAndPlay(string string_2, string string_3)
	{
		return new _003CLoadAndPlayAudio_003Ed__17(0)
		{
			string_0 = string_2,
			string_1 = string_3
		};
	}

	private static void ApplyClip(AudioClip audioClip_0)
	{
		UnityEngine.Object obj = audioClip_0;
		if (obj == null)
		{
			return;
		}
		obj = GorillaTagger.Instance;
		if (!(obj == null))
		{
			Recorder myRecorder = GorillaTagger.Instance.myRecorder;
			obj = myRecorder;
			if (!(obj == null))
			{
				myRecorder.SourceType = Recorder.InputSourceType.AudioClip;
				myRecorder.AudioClip = audioClip_0;
				myRecorder.LoopAudioClip = true;
				myRecorder.DebugEchoMode = bool_0;
				myRecorder.RestartRecording(force: true);
				GameUtilities.FlushOutgoingCommands();
			}
		}
	}

	public static void ClearCache()
	{
		list_0.Clear();
		list_1.Clear();
	}
}
