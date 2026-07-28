using System;
using System.Reflection;
using BepInEx;
using HarmonyLib;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu.Interface;
using UnityEngine;
using MorphinePluginInfo = Morphine_Menu.Core.PluginInfo;

namespace Morphine_Menu;

[BepInPlugin(MorphinePluginInfo.Guid, MorphinePluginInfo.Name, MorphinePluginInfo.Version)]
public sealed class MorphinePlugin : BaseUnityPlugin
{
	private Harmony _harmony;

	private GameObject _runtimeRoot;

	private void Awake()
	{
		try
		{
			_runtimeRoot = new GameObject("Morphine Runtime");
			_runtimeRoot.AddComponent<ModManager>();

			_harmony = new Harmony(MorphinePluginInfo.Guid);
			ApplyHarmonyPatches();

			_runtimeRoot.AddComponent<Main>();
			Logger.LogInfo($"{MorphinePluginInfo.Name} {MorphinePluginInfo.Version} loaded.");
		}
		catch (Exception exception)
		{
			Logger.LogError($"Failed to start {MorphinePluginInfo.Name}: {exception}");
			StopRuntime();
		}
	}

	private void OnDestroy()
	{
		StopRuntime();
	}

	private void ApplyHarmonyPatches()
	{
		Type[] types;
		try
		{
			types = typeof(MorphinePlugin).Assembly.GetTypes();
		}
		catch (ReflectionTypeLoadException exception)
		{
			types = Array.FindAll(exception.Types, type => type != null);
			Logger.LogWarning(
				$"Some plugin types could not be inspected; continuing with {types.Length} loadable types.");
		}

		int applied = 0;
		int skipped = 0;
		foreach (Type type in types)
		{
			if (type == null ||
			    !type.IsDefined(typeof(HarmonyPatch), inherit: false))
			{
				continue;
			}

			try
			{
				_harmony.CreateClassProcessor(type).Patch();
				applied++;
			}
			catch (Exception exception)
			{
				skipped++;
				Logger.LogWarning(
					$"Skipped incompatible Harmony patch {type.FullName}: " +
					GetInnermostMessage(exception));
			}
		}

		Logger.LogInfo($"Harmony patches: {applied} applied, {skipped} skipped.");
	}

	private static string GetInnermostMessage(Exception exception)
	{
		while (exception.InnerException != null)
		{
			exception = exception.InnerException;
		}

		return exception.Message;
	}

	private void StopRuntime()
	{
		if (_harmony != null)
		{
			_harmony.UnpatchSelf();
			_harmony = null;
		}

		if (_runtimeRoot == null)
		{
			return;
		}

		if (ModManager.Instance != null &&
		    ModManager.Instance.gameObject == _runtimeRoot)
		{
			ModManager.Instance = null;
		}

		Destroy(_runtimeRoot);
		_runtimeRoot = null;
	}
}
