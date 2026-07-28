using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Rig;
using Morphine_Menu.Core.Modules.Safety;
using Morphine_Menu.Core.Modules.Settings;
using Morphine_Menu.Interface;
using UnityEngine;

namespace Morphine_Menu.Core.Utilities;

internal static class ModConfiguration
{
	private static string string_0 = null;

	private static bool bool_0 = false;

	private static bool bool_1 = false;

	private static HashSet<string> hashSet_0 = new HashSet<string>();

	public static bool AutoLoadEnabled
	{
		get
		{
			EnsureLoaded();
			return bool_0;
		}
		set
		{
			bool_0 = value;
		}
	}

	private static string GetConfigPath()
	{
		if (string_0 == null)
		{
			string_0 = Path.Combine(Paths.ConfigPath, "MorphineSave.txt");
		}
		return string_0;
	}

	private static void EnsureLoaded()
	{
		if (bool_1)
		{
			return;
		}
		bool_1 = true;
		try
		{
			string path = GetConfigPath();
			if (File.Exists(path))
			{
				string[] array = File.ReadAllLines(path);
				if (array.Length != 0 && bool.TryParse(array[0], out var result))
				{
					bool_0 = result;
				}
			}
		}
		catch
		{
		}
	}

	public static void ToggleAutoLoad()
	{
		EnsureLoaded();
		bool_0 = !bool_0;
		Save();
	}

	public static void MarkModDisabled(string string_1)
	{
		hashSet_0.Add(string_1);
	}

	public static void MarkModEnabled(string string_1)
	{
		hashSet_0.Remove(string_1);
	}

	private static void Save()
	{
		try
		{
			object obj = new StreamWriter(GetConfigPath(), append: false);
			try
			{
				string value = bool_0.ToString();
				TextWriter textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				value = "[SETTINGS]";
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				value = "F2";
				value = "AntiReportDistance=" + AntiReportModule.float_0.ToString(value);
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				value = "AntiReportTypeIndex=" + AntiReportModule.int_0;
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				int int_ = ThemeOriginalModule.CurrentIndex;
				value = "ThemeIndex=" + int_;
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				int_ = PlatformColorPurpleModule.CurrentIndex;
				value = "PlatformColorIndex=" + int_;
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				int_ = GunTracerStraightModule.CurrentIndex;
				value = "GunTracerIndex=" + int_;
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				int_ = GunColorPurpleModule.CurrentIndex;
				value = "GunColorIndex=" + int_;
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				bool flag = GunSoundOffModule.SoundEnabled;
				value = "GunSoundEnabled=" + flag;
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				int_ = VisualThemeOriginalModule.CurrentIndex;
				value = "VisualThemeIndex=" + int_;
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				value = "ProjectileColorIndex=" + GameUtilities.int_1;
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				value = "ProjectileSpeedIndex=" + GameUtilities.int_2;
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				value = "ImpactColorIndex=" + GameUtilities.int_3;
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				value = "LagPower=" + LagPowerModule.int_0;
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				value = "F1";
				value = "FlySpeed=" + FlySpeed.float_0.ToString(value);
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				value = "F0";
				value = "SpeedBoostPower=" + SpeedBoostAmount.float_0.ToString(value);
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				value = "F2";
				value = "SteamArmsLength=" + SteamLongArmsModule.float_0.ToString(value);
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				value = (SoundboardManager.bool_0 ? "1" : "0");
				string text = "SoundboardHearSelf=";
				value = text + value;
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				value = (MenuHandRightModule.bool_0 ? "1" : "0");
				text = "MenuHandIsLeft=";
				value = text + value;
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				value = "[MODS]";
				textWriter = (TextWriter)obj;
				textWriter.WriteLine(value);
				if (bool_0)
				{
					UnityEngine.Object obj2 = ModManager.Instance;
					if (obj2 != null)
					{
						Component[] components = ((Component)ModManager.Instance).gameObject.GetComponents<Component>();
						foreach (Component component in components)
						{
							obj2 = component;
							if (!(obj2 == null))
							{
								Mod customAttribute = component.GetType().GetCustomAttribute<Mod>();
								if (customAttribute != null && customAttribute.Name.IndexOf("Auto Load") == -1 && !hashSet_0.Contains(customAttribute.Name))
								{
									value = customAttribute.Name;
									textWriter = (TextWriter)obj;
									textWriter.WriteLine(value);
								}
							}
						}
					}
				}
				textWriter = (TextWriter)obj;
				textWriter.Flush();
			}
			finally
			{
				if (obj != null)
				{
					((IDisposable)obj).Dispose();
				}
			}
			hashSet_0.Clear();
		}
		catch
		{
		}
	}

	public static void SaveIfEnabled()
	{
		EnsureLoaded();
		if (bool_0)
		{
			Save();
		}
	}

	public static List<string> LoadEnabledMods()
	{
		EnsureLoaded();
		List<string> list = new List<string>();
		if (!bool_0)
		{
			return list;
		}
		try
		{
			string path = GetConfigPath();
			if (!File.Exists(path))
			{
				return list;
			}
			string[] array = File.ReadAllLines(path);
			bool flag = false;
			for (int i = 1; i < array.Length; i++)
			{
				string text = array[i];
				if (text != null && text.Length != 0)
				{
					text = text.Trim();
					if (text == "[MODS]")
					{
						flag = true;
					}
					else if (text == "[SETTINGS]")
					{
						flag = false;
					}
					else if (flag)
					{
						list.Add(text);
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public static void LoadSettings()
	{
		EnsureLoaded();
		if (!bool_0)
		{
			return;
		}
		try
		{
			string path = GetConfigPath();
			if (!File.Exists(path))
			{
				return;
			}
			string[] array = File.ReadAllLines(path);
			bool flag = false;
			float float_ = default(float);
			int value4 = default(int);
			int currentIndex2 = default(int);
			int currentIndex3 = default(int);
			int currentIndex = default(int);
			int currentIndex4 = default(int);
			int int_2 = default(int);
			int int_3 = default(int);
			int int_ = default(int);
			int int_4 = default(int);
			int value5 = default(int);
			float value3 = default(float);
			float value2 = default(float);
			float value = default(float);
			for (int i = 1; i < array.Length; i++)
			{
				string text = array[i];
				if (text == null || text.Length == 0)
				{
					continue;
				}
				text = text.Trim();
				if (text == "[SETTINGS]")
				{
					flag = true;
				}
				else if (text == "[MODS]")
				{
					flag = false;
				}
				else
				{
					if (!flag)
					{
						continue;
					}
					int num = text.IndexOf('=');
					if (num == -1)
					{
						continue;
					}
					string text2 = text.Substring(0, num);
					string text3 = text.Substring(num + 1);
					switch (text2)
					{
					case "AntiReportDistance":
					{
						ref float result2 = ref float_;
						string text4 = text3;
						if (float.TryParse(text4, out result2))
						{
							AntiReportModule.float_0 = float_;
						}
						break;
					}
					case "AntiReportTypeIndex":
					{
						ref int result = ref value4;
						string text4 = text3;
						if (int.TryParse(text4, out result))
						{
							AntiReportModule.int_0 = Mathf.Clamp(value4, 0, AntiReportModule.string_0.Length - 1);
						}
						break;
					}
					case "ThemeIndex":
					{
						ref int result = ref currentIndex2;
						string text4 = text3;
						if (int.TryParse(text4, out result))
						{
							ThemeOriginalModule.CurrentIndex = currentIndex2;
						}
						break;
					}
					case "PlatformColorIndex":
					{
						ref int result = ref currentIndex3;
						string text4 = text3;
						if (int.TryParse(text4, out result))
						{
							PlatformColorPurpleModule.CurrentIndex = currentIndex3;
						}
						break;
					}
					case "GunTracerIndex":
					{
						ref int result = ref currentIndex;
						string text4 = text3;
						if (int.TryParse(text4, out result))
						{
							GunTracerStraightModule.CurrentIndex = currentIndex;
						}
						break;
					}
					case "GunColorIndex":
					{
						ref int result = ref currentIndex4;
						string text4 = text3;
						if (int.TryParse(text4, out result))
						{
							GunColorPurpleModule.CurrentIndex = currentIndex4;
						}
						break;
					}
					case "GunSoundEnabled":
					{
						string text4 = text3;
						if (bool.TryParse(text4, out var result3))
						{
							GunSoundOffModule.SoundEnabled = result3;
						}
						break;
					}
					case "VisualThemeIndex":
					{
						ref int result = ref int_2;
						string text4 = text3;
						if (int.TryParse(text4, out result))
						{
							VisualThemeOriginalModule.CurrentIndex = int_2;
						}
						break;
					}
					case "ProjectileColorIndex":
					{
						ref int result = ref int_3;
						string text4 = text3;
						if (int.TryParse(text4, out result))
						{
							GameUtilities.int_1 = int_3;
						}
						break;
					}
					case "ProjectileSpeedIndex":
					{
						ref int result = ref int_;
						string text4 = text3;
						if (int.TryParse(text4, out result))
						{
							GameUtilities.int_2 = int_;
						}
						break;
					}
					case "ImpactColorIndex":
					{
						ref int result = ref int_4;
						string text4 = text3;
						if (int.TryParse(text4, out result))
						{
							GameUtilities.int_3 = int_4;
						}
						break;
					}
					case "LagPower":
					{
						ref int result = ref value5;
						string text4 = text3;
						if (int.TryParse(text4, out result))
						{
							LagPowerModule.int_0 = Mathf.Clamp(value5, 200, 1000);
						}
						break;
					}
					case "FlySpeed":
					{
						ref float result2 = ref value3;
						string text4 = text3;
						if (float.TryParse(text4, out result2))
						{
							FlySpeed.float_0 = Mathf.Clamp(value3, 5f, 50f);
						}
						break;
					}
					case "SpeedBoostPower":
					{
						ref float result2 = ref value2;
						string text4 = text3;
						if (float.TryParse(text4, out result2))
						{
							SpeedBoostAmount.float_0 = Mathf.Clamp(value2, 10f, 80f);
						}
						break;
					}
					case "SteamArmsLength":
					{
						ref float result2 = ref value;
						string text4 = text3;
						if (float.TryParse(text4, out result2))
						{
							SteamLongArmsModule.float_0 = Mathf.Clamp(value, 0.5f, 3f);
						}
						break;
					}
					case "SoundboardHearSelf":
					{
						string text4 = text3;
						SoundboardManager.HearSelf = text4 == "1";
						BundleManager.SetSoundboardHearSelfLabel(SoundboardManager.bool_0 ? "Hear Self: On" : "Hear Self: Off");
						break;
					}
					case "MenuHandIsLeft":
					{
						string text4 = text3;
						MenuHandRightModule.bool_0 = text4 == "1";
						BundleManager.SetMenuHandLabel("Menu Hand: " + (MenuHandRightModule.bool_0 ? "Left" : "Right"));
						break;
					}
					}
				}
			}
			RefreshSettingLabels();
		}
		catch
		{
		}
	}

	private static void RefreshSettingLabels()
	{
		ThemeOriginalModule.ApplyCurrentTheme();
		PlatformColorPurpleModule.ApplyCurrentColor();
		GunTracerStraightModule.ApplyCurrentTracer();
		GunColorPurpleModule.ApplyCurrentColor();
		GunSoundOffModule.ApplyCurrentSetting();
		VisualThemeOriginalModule.RefreshLabel();
		BundleManager.SetProjectileColorLabel("Projectile Color: " + GameUtilities.string_0[GameUtilities.int_1]);
		BundleManager.SetProjectileSpeedLabel("Projectile Speed: " + GameUtilities.string_1[GameUtilities.int_2]);
		BundleManager.SetImpactColorLabel("Impact Color: " + GameUtilities.string_2[GameUtilities.int_3]);
		BundleManager.SetLagPowerLabel("Lag Power: " + LagPowerModule.int_0);
		BundleManager.SetFlySpeedLabel($"Fly Speed: {FlySpeed.float_0:F0}");
		BundleManager.SetSpeedBoostLabel($"Speed Boost Power: {SpeedBoostAmount.float_0:F0}");
		BundleManager.SetArmLengthLabel($"Steam Long Arms Length: {SteamLongArmsModule.float_0:F2}");
	}
}
