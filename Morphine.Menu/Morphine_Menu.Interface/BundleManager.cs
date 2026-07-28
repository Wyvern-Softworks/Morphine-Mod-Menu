using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using GorillaLocomotion;
using GorillaNetworking;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Modules.Settings;
using Morphine_Menu.Core.Utilities;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Morphine_Menu.Interface;

public static class BundleManager
{
	public class OriginalColors : MonoBehaviour
	{
		public ColorBlock Colors;

		public void Capture(ColorBlock colors)
		{
			Colors = colors;
		}

		public ColorBlock Restore()
		{
			return Colors;
		}
	}

	internal readonly struct ModInfo(Type type, Mod attribute)
	{
		public readonly Type ComponentType = type;

		public readonly Mod Descriptor = attribute;
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003Ec_0 = new _003C_003Ec();

		internal bool method_0(Type ComponentType)
		{
			return ComponentType.GetCustomAttribute<Mod>() != null;
		}

		internal ModInfo method_1(Type ComponentType)
		{
			return new ModInfo(ComponentType, ComponentType.GetCustomAttribute<Mod>());
		}

		internal int method_2(ModInfo modInfo_0)
		{
			return modInfo_0.Descriptor.Order;
		}

		internal string method_3(ModInfo modInfo_0)
		{
			return modInfo_0.Descriptor.Category;
		}

		internal void method_4()
		{
			ChangePage(1);
		}

		internal void method_5()
		{
			ChangePage(-1);
		}

		internal bool method_6(ModInfo modInfo_0)
		{
			return modInfo_0.Descriptor.Category == string_22;
		}

		internal bool method_7(ModInfo modInfo_0)
		{
			return !modInfo_0.Descriptor.PCOnly;
		}

		internal bool method_8(ModInfo modInfo_0)
		{
			return modInfo_0.Descriptor.Category == string_22;
		}
	}

	private sealed class _003C_003Ec__DisplayClass345_0
	{
		public Button button_0;

		internal void method_0()
		{
			SoundboardManager.HearSelf = this == null;
			string_17 = ((this != null) ? "Hear Self: On" : "Hear Self: Off");
			SetButtonState(button_0, SoundboardManager.bool_0);
			ModConfiguration.SaveIfEnabled();
			RefreshMenu();
		}
	}

	private sealed class _003C_003Ec__DisplayClass345_1
	{
		public string string_0;

		internal void method_0()
		{
			if (SoundboardManager.IsPlaying(string_0))
			{
				SoundboardManager.Stop();
			}
			else
			{
				SoundboardManager.Play(string_0);
			}
			RefreshMenu();
		}
	}

	private sealed class _003C_003Ec__DisplayClass369_0
	{
		public string string_0;

		internal void method_0()
		{
			int_7 = int_1;
			string_22 = string_0;
			int_1 = 0;
			bool_0 = false;
			if (string_0 == "Enabled")
			{
				RefreshEnabledMods();
			}
			RefreshMenu();
		}
	}

	private sealed class _003C_003Ec__DisplayClass373_0
	{
		public int int_0;

		internal void method_0()
		{
			DisableModAtIndex(int_0);
		}
	}

	private sealed class _003C_003Ec__DisplayClass375_0
	{
		public bool bool_0;

		internal bool method_0(ModInfo modInfo_0)
		{
			ModInfo modInfo = modInfo_0;
			if (!bool_0)
			{
				return !modInfo.Descriptor.PCOnly;
			}
			return true;
		}
	}

	private sealed class _003C_003Ec__DisplayClass375_1
	{
		public int int_0;

		public Button button_0;

		internal void method_0()
		{
			ToggleModAtIndex(int_0, button_0, bool_49: false);
		}
	}

	private sealed class _003CFlashButtonCoroutine_003Ed__377 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int int_0;

		private WaitForSeconds waitForSeconds_0;

		public Button button_0;

		object IEnumerator<object>.Current => waitForSeconds_0;

		object IEnumerator.Current => waitForSeconds_0;

		public _003CFlashButtonCoroutine_003Ed__377(int _003C_003E1__state)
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
				waitForSeconds_0 = new WaitForSeconds(0.15f);
				int_0 = 1;
				return true;
			case 1:
				int_0 = -1;
				SetButtonState(button_0, bool_49: false);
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

	private sealed class _003CResetLeaveButtonColor_003Ed__367 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int int_0;

		private WaitForSeconds waitForSeconds_0;

		object IEnumerator<object>.Current => waitForSeconds_0;

		object IEnumerator.Current => waitForSeconds_0;

		public _003CResetLeaveButtonColor_003Ed__367(int _003C_003E1__state)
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
				waitForSeconds_0 = new WaitForSeconds(0.15f);
				int_0 = 1;
				return true;
			case 1:
			{
				int_0 = -1;
				UnityEngine.Object obj = image_0;
				if (obj != null)
				{
					Image image_ = image_0;
					Color color_ = color_0;
					Graphic graphic = image_;
					graphic.color = color_;
				}
				obj = image_1;
				if (obj != null)
				{
					Image image_2 = image_1;
					Color color_ = color_0;
					Graphic graphic = image_2;
					graphic.color = color_;
				}
				return false;
			}
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw new System.NotSupportedException();
		}
	}

	internal static GameObject gameObject_0;

	internal static GameObject gameObject_1;

	private static RectTransform rectTransform_0;

	internal static RectTransform rectTransform_1;

	private static string string_4;

	private static string string_5;

	private static string string_6;

	private static string string_7;

	private static string string_8;

	private static string string_9;

	private static string string_10;

	private static string string_11;

	private static string string_12;

	private static string string_13;

	private static string string_14;

	private static string string_15;

	private static string string_16;

	private static string string_17;

	private static string string_18;

	private static string string_19;

	private static string string_20;

	private static string string_21;

	private static int int_0;

	private static List<ModInfo> list_0;

	private static List<ModInfo> list_1;

	private static GameObject[] gameObject_2;

	private static GameObject[] gameObject_3;

	private static int int_1;

	private static List<string> list_2;

	private static string string_22;

	private static bool bool_0;

	private static Transform transform_0;

	private static Transform transform_1;

	private static float float_0;

	private static GameObject gameObject_4;

	private static Button button_0;

	private static Button button_1;

	private static Image image_0;

	private static Image image_1;

	private static bool bool_1;

	private static float float_1;

	private static readonly Color color_0;

	private static readonly Color color_1;

	private static readonly Color color_2;

	private static Image image_2;

	private static Image image_3;

	private static Color color_3;

	internal static bool bool_2;

	private static float float_2;

	private static string string_23;

	private static string string_24;

	private static float float_3;

	private static readonly string[] string_25;

	private static int int_7;

	private static string string_89;

	private static string string_90;

	public static GameObject UIPanelVR
	{
		get
		{
			return gameObject_0;
		}
		private set
		{
			gameObject_0 = value;
		}
	}

	public static GameObject UIPanelPC
	{
		get
		{
			return gameObject_1;
		}
		private set
		{
			gameObject_1 = value;
		}
	}

	public static RectTransform BackgroundRectVR
	{
		get
		{
			return rectTransform_0;
		}
		private set
		{
			rectTransform_0 = value;
		}
	}

	public static RectTransform BackgroundRectPC
	{
		get
		{
			return rectTransform_1;
		}
		private set
		{
			rectTransform_1 = value;
		}
	}

	public static bool IsClassicStyle => int_0 != 0;

	public static void DisableModAtIndex(int int_9)
	{
		if (int_9 < 0 || int_9 >= list_0.Count)
		{
			return;
		}
		ModInfo modInfo = list_0[int_9];
		Type type_ = modInfo.ComponentType;
		ModConfiguration.MarkModDisabled(modInfo.Descriptor.Name);
		Type type_2 = type_;
		object obj = FindActiveModComponent(type_2);
		UnityEngine.Object obj2 = (UnityEngine.Object)obj;
		if (obj2 != null)
		{
			Behaviour behaviour = obj as Behaviour;
			obj2 = behaviour;
			if (obj2 != null)
			{
				behaviour.enabled = false;
			}
			obj2 = (UnityEngine.Object)obj;
			UnityEngine.Object.Destroy(obj2);
		}
		for (int num = list_1.Count - 1; num >= 0; num--)
		{
			type_2 = list_1[num].ComponentType;
			if (type_2 == type_)
			{
				list_1.RemoveAt(num);
				break;
			}
		}
		ModConfiguration.SaveIfEnabled();
		RefreshMenu();
	}

	public static void SetProjectileSpeedLabel(string string_91)
	{
		string_11 = string_91;
		if (!bool_0 && string_22 == "Settings")
		{
			RefreshMenu();
		}
	}

	private static void smethod_3(GameObject[] gameObject_5, bool bool_49)
	{
		if (gameObject_5 == null || gameObject_5.Length == 0)
		{
			return;
		}
		SoundboardManager.InitializeAudioDirectory();
		string[] array = SoundboardManager.GetAvailableClips();
		int num = int_1 * 5;
		int num2 = array.Length + 1;
		for (int i = 0; i < gameObject_5.Length; i++)
		{
			GameObject gameObject = gameObject_5[i];
			int num3 = num + i;
			if (num3 >= num2)
			{
				gameObject.SetActive(value: false);
				continue;
			}
			gameObject.SetActive(value: true);
			Transform transform = gameObject.transform;
			string n = "ButtonText";
			Transform transform2 = transform;
			Transform transform3 = transform2.Find(n);
			TextMeshProUGUI textMeshProUGUI;
			Transform transform5;
			Component component;
			if ((object)transform3 != null)
			{
				component = transform3;
				textMeshProUGUI = component.GetComponent<TextMeshProUGUI>();
				Transform transform4 = gameObject.transform;
				n = "Tooltip";
				transform2 = transform4;
				transform5 = transform2.Find(n);
				if ((object)transform5 == null)
				{
					goto IL_00e0;
				}
			}
			else
			{
				textMeshProUGUI = null;
				Transform transform6 = gameObject.transform;
				n = "Tooltip";
				transform2 = transform6;
				transform5 = transform2.Find(n);
				if ((object)transform5 == null)
				{
					goto IL_00e0;
				}
			}
			component = transform5;
			TextMeshProUGUI textMeshProUGUI2 = component.GetComponent<TextMeshProUGUI>();
			Button component2 = gameObject.GetComponent<Button>();
			UnityEngine.Object obj = component2;
			if (obj == null)
			{
				continue;
			}
			goto IL_0141;
			IL_0141:
			MorphineButtonCollider component3 = gameObject.GetComponent<MorphineButtonCollider>();
			UnityEventBase unityEventBase;
			UnityAction call;
			UnityEvent unityEvent;
			if (num3 == 0)
			{
				_003C_003Ec__DisplayClass345_0 _003C_003Ec__DisplayClass345_2 = new _003C_003Ec__DisplayClass345_0();
				obj = textMeshProUGUI;
				if (obj != null)
				{
					TextMeshProUGUI textMeshProUGUI3 = textMeshProUGUI;
					n = string_17;
					TMP_Text tMP_Text = textMeshProUGUI3;
					tMP_Text.text = n;
					tMP_Text = textMeshProUGUI;
					tMP_Text.alignment = TextAlignmentOptions.Center;
					tMP_Text = textMeshProUGUI;
					tMP_Text.rectTransform.anchoredPosition = new Vector2(0f, 10f);
					tMP_Text = textMeshProUGUI;
					tMP_Text.textWrappingMode = TextWrappingModes.NoWrap;
					tMP_Text = textMeshProUGUI;
					tMP_Text.overflowMode = TextOverflowModes.Overflow;
					tMP_Text = textMeshProUGUI;
					RectTransform rectTransform = tMP_Text.rectTransform;
					tMP_Text = textMeshProUGUI;
					rectTransform.sizeDelta = new Vector2(400f, tMP_Text.rectTransform.sizeDelta.y);
				}
				obj = textMeshProUGUI2;
				if (obj != null)
				{
					TextMeshProUGUI textMeshProUGUI4 = textMeshProUGUI2;
					n = "Toggle hearing your own audio";
					TMP_Text tMP_Text = textMeshProUGUI4;
					tMP_Text.text = n;
					tMP_Text = textMeshProUGUI2;
					tMP_Text.alignment = TextAlignmentOptions.Center;
					tMP_Text = textMeshProUGUI2;
					tMP_Text.rectTransform.anchoredPosition = new Vector2(0f, -20f);
					tMP_Text = textMeshProUGUI2;
					tMP_Text.textWrappingMode = TextWrappingModes.NoWrap;
					tMP_Text = textMeshProUGUI2;
					tMP_Text.overflowMode = TextOverflowModes.Overflow;
					tMP_Text = textMeshProUGUI2;
					RectTransform rectTransform2 = tMP_Text.rectTransform;
					tMP_Text = textMeshProUGUI2;
					rectTransform2.sizeDelta = new Vector2(400f, tMP_Text.rectTransform.sizeDelta.y);
				}
				SetButtonState(component2, SoundboardManager.bool_0);
				obj = component3;
				if (obj != null)
				{
					component3.bool_0 = false;
					string text = null;
					MorphineButtonCollider morphineButtonCollider = component3;
					morphineButtonCollider.string_0 = text;
					component3.int_0 = -1;
					morphineButtonCollider = component3;
					morphineButtonCollider.modType_0 = ModType.Toggle;
					component3.bool_2 = false;
					component3.bool_3 = false;
					text = "";
					morphineButtonCollider = component3;
					morphineButtonCollider.string_2 = text;
					component3.bool_1 = false;
					text = "SoundboardHearSelf";
					morphineButtonCollider = component3;
					morphineButtonCollider.string_1 = text;
				}
				unityEventBase = component2.onClick;
				unityEventBase.RemoveAllListeners();
				_003C_003Ec__DisplayClass345_2.button_0 = component2;
				Button.ButtonClickedEvent onClick = component2.onClick;
				call = _003C_003Ec__DisplayClass345_2.method_0;
				unityEvent = onClick;
				unityEvent.AddListener(call);
				continue;
			}
			_003C_003Ec__DisplayClass345_1 _003C_003Ec__DisplayClass345_3 = new _003C_003Ec__DisplayClass345_1();
			int num4 = num3 - 1;
			string text2 = array[num4];
			obj = textMeshProUGUI;
			if (obj != null)
			{
				TextMeshProUGUI textMeshProUGUI5 = textMeshProUGUI;
				n = text2;
				TMP_Text tMP_Text = textMeshProUGUI5;
				tMP_Text.text = n;
				tMP_Text = textMeshProUGUI;
				tMP_Text.alignment = TextAlignmentOptions.Center;
				tMP_Text = textMeshProUGUI;
				tMP_Text.rectTransform.anchoredPosition = new Vector2(0f, 10f);
				tMP_Text = textMeshProUGUI;
				tMP_Text.textWrappingMode = TextWrappingModes.NoWrap;
				tMP_Text = textMeshProUGUI;
				tMP_Text.overflowMode = TextOverflowModes.Overflow;
				tMP_Text = textMeshProUGUI;
				RectTransform rectTransform3 = tMP_Text.rectTransform;
				tMP_Text = textMeshProUGUI;
				rectTransform3.sizeDelta = new Vector2(400f, tMP_Text.rectTransform.sizeDelta.y);
			}
			obj = textMeshProUGUI2;
			if (obj != null)
			{
				TextMeshProUGUI textMeshProUGUI6 = textMeshProUGUI2;
				n = "Click to play/stop";
				TMP_Text tMP_Text = textMeshProUGUI6;
				tMP_Text.text = n;
				tMP_Text = textMeshProUGUI2;
				tMP_Text.alignment = TextAlignmentOptions.Center;
				tMP_Text = textMeshProUGUI2;
				tMP_Text.rectTransform.anchoredPosition = new Vector2(0f, -20f);
				tMP_Text = textMeshProUGUI2;
				tMP_Text.textWrappingMode = TextWrappingModes.NoWrap;
				tMP_Text = textMeshProUGUI2;
				tMP_Text.overflowMode = TextOverflowModes.Overflow;
				tMP_Text = textMeshProUGUI2;
				RectTransform rectTransform4 = tMP_Text.rectTransform;
				tMP_Text = textMeshProUGUI2;
				rectTransform4.sizeDelta = new Vector2(400f, tMP_Text.rectTransform.sizeDelta.y);
			}
			bool bool_50 = SoundboardManager.IsPlaying(text2);
			SetButtonState(component2, bool_50);
			obj = component3;
			if (obj != null)
			{
				component3.bool_0 = false;
				string text = null;
				MorphineButtonCollider morphineButtonCollider = component3;
				morphineButtonCollider.string_0 = text;
				component3.int_0 = -1;
				morphineButtonCollider = component3;
				morphineButtonCollider.modType_0 = ModType.Toggle;
				component3.bool_2 = false;
				component3.bool_3 = true;
				component3.string_2 = text2;
				component3.bool_1 = false;
				text = null;
				morphineButtonCollider = component3;
				morphineButtonCollider.string_1 = text;
			}
			unityEventBase = component2.onClick;
			unityEventBase.RemoveAllListeners();
			_003C_003Ec__DisplayClass345_3.string_0 = text2;
			Button.ButtonClickedEvent onClick2 = component2.onClick;
			call = _003C_003Ec__DisplayClass345_3.method_0;
			unityEvent = onClick2;
			unityEvent.AddListener(call);
			continue;
			IL_00e0:
			textMeshProUGUI2 = null;
			component2 = gameObject.GetComponent<Button>();
			obj = component2;
			if (obj == null)
			{
				continue;
			}
			goto IL_0141;
		}
	}

	public static void SetGunTracerLabel(string string_91)
	{
		string_4 = string_91;
		if (!bool_0 && string_22 == "Settings")
		{
			RefreshMenu();
		}
	}

	private static Component FindActiveModComponent(Type ComponentType)
	{
		if (ComponentType == null)
		{
			return null;
		}
		Component[] components = ((Component)ModManager.Instance).gameObject.GetComponents<Component>();
		foreach (Component component in components)
		{
			UnityEngine.Object obj = component;
			if (obj != null && component.GetType() == ComponentType)
			{
				Behaviour behaviour = component as Behaviour;
				obj = behaviour;
				if (obj == null || behaviour.enabled)
				{
					return component;
				}
			}
		}
		return null;
	}

	public static void SetAutoLoadLabel(string string_91)
	{
		string_7 = string_91;
		if (!bool_0 && string_22 == "Settings")
		{
			RefreshMenu();
		}
	}

	public static void SetThemeColor(Color color_4)
	{
		bool_2 = false;
		smethod_42(color_4);
	}

	public static void PositionVrPointer()
	{
		UnityEngine.Object obj = gameObject_4;
		if (obj == null)
		{
			return;
		}
		obj = gameObject_0;
		if (!(obj == null))
		{
			Transform transform = gameObject_0.transform.Find("Background");
			obj = transform;
			if (!(obj == null))
			{
				gameObject_4.transform.position = transform.position + transform.forward * 0.001f;
				gameObject_4.transform.rotation = transform.rotation;
			}
		}
	}

	private static void smethod_24(Transform transform_2)
	{
		UnityEngine.Object obj = transform_2;
		if (obj == null)
		{
			return;
		}
		Transform transform = transform_2.Find("HomeButton");
		obj = transform;
		if (!(obj == null))
		{
			Component component = transform;
			Button button = component.GetComponent<Button>();
			obj = button;
			if (obj == null)
			{
				component = transform;
				button = component.gameObject.AddComponent<Button>();
			}
			((UnityEventBase)button.onClick).RemoveAllListeners();
			Button.ButtonClickedEvent onClick = button.onClick;
			UnityAction call = ReturnToRootMenu;
			((UnityEvent)onClick).AddListener(call);
		}
	}

	private static void smethod_26()
	{
		UnityEngine.Object obj = transform_0;
		Transform transform;
		if (obj != null)
		{
			transform = transform_0;
			Transform transform2 = transform.Find("LeaveButton");
			obj = transform2;
			if (obj != null)
			{
				Component component = transform2;
				button_0 = component.GetComponent<Button>();
				obj = button_0;
				if (obj == null)
				{
					component = transform2;
					button_0 = component.gameObject.AddComponent<Button>();
				}
				component = transform2;
				image_0 = component.GetComponent<Image>();
				obj = image_0;
				if (obj != null)
				{
					Image image = image_0;
					Color color = color_0;
					Graphic graphic = image;
					graphic.color = color;
				}
				UnityEventBase unityEventBase = button_0.onClick;
				unityEventBase.RemoveAllListeners();
				Button.ButtonClickedEvent onClick = button_0.onClick;
				UnityAction call = smethod_108;
				UnityEvent unityEvent = onClick;
				unityEvent.AddListener(call);
			}
		}
		obj = transform_1;
		if (!(obj != null))
		{
			return;
		}
		transform = transform_1;
		Transform transform3 = transform.Find("LeaveButton");
		obj = transform3;
		if (obj != null)
		{
			Component component = transform3;
			button_1 = component.GetComponent<Button>();
			obj = button_1;
			if (obj == null)
			{
				component = transform3;
				button_1 = component.gameObject.AddComponent<Button>();
			}
			component = transform3;
			image_1 = component.GetComponent<Image>();
			obj = image_1;
			if (obj != null)
			{
				Image image2 = image_1;
				Color color = color_0;
				Graphic graphic = image2;
				graphic.color = color;
			}
			UnityEventBase unityEventBase = button_1.onClick;
			unityEventBase.RemoveAllListeners();
			Button.ButtonClickedEvent onClick2 = button_1.onClick;
			UnityAction call = smethod_108;
			UnityEvent unityEvent = onClick2;
			unityEvent.AddListener(call);
		}
	}

	public static void SetSpeedBoostLabel(string string_91)
	{
		string_90 = string_91;
		if (!bool_0 && string_22 == "Settings")
		{
			RefreshMenu();
		}
	}

	public static void Initialize()
	{
		try
		{
			smethod_87();
			smethod_62(gameObject_0);
			smethod_62(gameObject_1);
			smethod_79();
			smethod_174();
			SoundboardManager.InitializeAudioDirectory();
		}
		catch
		{
		}
	}

	internal static void RefreshMenu()
	{
		if (bool_0)
		{
			UnityEngine.Object obj = gameObject_0;
			if (obj != null)
			{
				smethod_119(gameObject_2, transform_0, bool_49: false);
			}
			obj = gameObject_1;
			if (obj != null)
			{
				smethod_119(gameObject_3, transform_1, bool_49: true);
			}
			return;
		}
		string text = string_22;
		string text2 = "Enabled";
		string text3 = text;
		if (text3 == text2)
		{
			UnityEngine.Object obj = gameObject_0;
			if (obj != null)
			{
				smethod_85(gameObject_2, bool_49: false);
			}
			obj = gameObject_1;
			if (obj != null)
			{
				smethod_85(gameObject_3, bool_49: true);
			}
			return;
		}
		string text4 = string_22;
		text2 = "Soundboard";
		text3 = text4;
		if (text3 == text2)
		{
			UnityEngine.Object obj = gameObject_0;
			if (obj != null)
			{
				smethod_3(gameObject_2, bool_49: false);
			}
			obj = gameObject_1;
			if (obj != null)
			{
				smethod_3(gameObject_3, bool_49: true);
			}
		}
		else
		{
			UnityEngine.Object obj = gameObject_0;
			if (obj != null)
			{
				smethod_139(gameObject_2, bool_49: false);
			}
			obj = gameObject_1;
			if (obj != null)
			{
				smethod_139(gameObject_3, bool_49: true);
			}
		}
	}

	private static void smethod_42(Color color_4)
	{
		Color color = (color_3 = color_4);
		UnityEngine.Object obj = image_2;
		if (obj != null)
		{
			Image image = image_2;
			Color color2 = color;
			Graphic graphic = image;
			graphic.color = color2;
		}
		obj = image_3;
		if (obj != null)
		{
			Image image2 = image_3;
			Color color2 = color;
			Graphic graphic = image2;
			graphic.color = color2;
		}
		obj = gameObject_4;
		if (obj != null)
		{
			Renderer component = gameObject_4.GetComponent<Renderer>();
			obj = component;
			if (obj != null)
			{
				Material material = component.material;
				Color color2 = color;
				material.color = color2;
			}
		}
	}

	public static void UpdateRainbowTheme()
	{
		if (bool_2)
		{
			float_2 += Time.deltaTime * 0.2f;
			if (!(float_2 <= 1f))
			{
				float_2 = 0f;
			}
			smethod_42(Color.HSVToRGB(float_2, 0.8f, 0.5f));
		}
	}

	static BundleManager()
	{
		string_4 = "Gun Tracer: Straight";
		string_5 = "Gun Color: Purple";
		string_6 = "Gun Sound: Off";
		string_7 = "Auto Load: Off";
		string_8 = "Anti Report Type: Disconnect";
		string_9 = "Anti Report Distance: 0.5";
		string_10 = "Projectile Color: Black";
		string_11 = "Projectile Speed: Default";
		string_12 = "Impact Color: Black";
		string_13 = "Projectile RapidFire: False";
		string_14 = "Visual Theme: Original";
		string_15 = "Lag Power: 400";
		string_16 = "Steam Long Arms Length: 1.50";
		string_17 = "Hear Self: On";
		string_18 = "KnockBack Projectiles: False";
		string_19 = "Menu Hand: Right";
		string_20 = "Kick Type: <color=#f55>V1 (~10s)</color>";
		string_21 = "Menu Style: Current";
		string_23 = "Theme: Original";
		string_24 = "Platform Color: Purple";
		string_89 = "Fly Speed: 15";
		string_90 = "Speed Boost Power: 40";

		list_0 = new List<ModInfo>();
		list_1 = new List<ModInfo>();
		list_2 = new List<string>();
		gameObject_2 = Array.Empty<GameObject>();
		gameObject_3 = Array.Empty<GameObject>();
		bool_0 = true;

		color_0 = new Color(1f, 0f, 0f, 1f);
		color_1 = new Color(1f, 0.4f, 0.7f, 1f);
		color_2 = Color.white;
		color_3 = new Color(0.015f, 0.015f, 0.035f, 1f);

		string_25 = new[]
		{
			"Enabled",
			"Settings",
			"Rig",
			"Movement",
			"World",
			"Room",
			"Safety",
			"Visuals",
			"Tag",
			"Projectiles [MOUNTAINS]",
			"Super Infection/Casual [MASTERCLIENT]",
			"Overpowered",
			"Masterclient",
			"Experimental Overpowered [D?]",
			"Soundboard"
		};
	}

	private static void smethod_50(Transform transform_2, string string_91, string string_92, bool bool_49)
	{
		bool flag = bool_49;
		Transform transform = transform_2.Find(string_91);
		UnityEngine.Object obj = transform;
		if (obj == null)
		{
			return;
		}
		Transform transform2 = transform.Find(string_92);
		obj = transform2;
		if (obj == null)
		{
			return;
		}
		if (flag)
		{
			Component component = transform2;
			RectTransform component2 = component.GetComponent<RectTransform>();
			component2.anchorMin = Vector2.zero;
			component2.anchorMax = Vector2.one;
			component2.offsetMin = Vector2.zero;
			component2.offsetMax = Vector2.zero;
			transform2.localScale = Vector3.one;
			component = transform2;
			TextMeshProUGUI component3 = component.GetComponent<TextMeshProUGUI>();
			obj = component3;
			if (obj != null)
			{
				float fontSize = 26f;
				TMP_Text tMP_Text = component3;
				tMP_Text.fontSize = fontSize;
				Color color = new Color(0.6f, 0.65f, 0.75f, 1f);
				Graphic graphic = component3;
				graphic.color = color;
				TextAlignmentOptions alignment = TextAlignmentOptions.Center;
				tMP_Text = component3;
				tMP_Text.alignment = alignment;
			}
		}
		else
		{
			Component component = transform2;
			RectTransform component4 = component.GetComponent<RectTransform>();
			component4.anchorMin = new Vector2(0.5f, 0.5f);
			component4.anchorMax = new Vector2(0.5f, 0.5f);
			component4.anchoredPosition = ((string_91 == "Forward") ? new Vector2(75f, -3f) : new Vector2(62f, -7f));
			component4.sizeDelta = new Vector2(200f, 50f);
			transform2.localScale = Vector3.one;
			component = transform2;
			TextMeshProUGUI component5 = component.GetComponent<TextMeshProUGUI>();
			obj = component5;
			if (obj != null)
			{
				float fontSize = 40f;
				TMP_Text tMP_Text = component5;
				tMP_Text.fontSize = fontSize;
				Color color = Color.white;
				Graphic graphic = component5;
				graphic.color = color;
				TextAlignmentOptions alignment = TextAlignmentOptions.Left;
				tMP_Text = component5;
				tMP_Text.alignment = alignment;
			}
		}
	}

	public static void ResetLeaveButtonHighlight()
	{
		if (bool_1 && !(Time.time - float_1 <= 1f))
		{
			bool_1 = false;
			UnityEngine.Object obj = image_0;
			if (obj != null)
			{
				Image image = image_0;
				Color color = color_0;
				Graphic graphic = image;
				graphic.color = color;
			}
			obj = image_1;
			if (obj != null)
			{
				Image image2 = image_1;
				Color color = color_0;
				Graphic graphic = image2;
				graphic.color = color;
			}
		}
	}

	public static void SetVrMenuVisible(bool bool_49)
	{
		bool active = bool_49;
		UnityEngine.Object obj = gameObject_0;
		if (obj != null)
		{
			gameObject_0.SetActive(active);
		}
		obj = gameObject_4;
		if (obj != null)
		{
			gameObject_4.SetActive(active);
		}
	}

	public static void SetSoundboardHearSelfLabel(string string_91)
	{
		string_17 = string_91;
		if (!bool_0 && string_22 == "Soundboard")
		{
			RefreshMenu();
		}
	}

	private static void smethod_58(Transform transform_2)
	{
		UnityEngine.Object obj = transform_2;
		if (obj == null)
		{
			return;
		}
		string n = "Forward";
		Transform transform = transform_2;
		Transform transform2 = transform.Find(n);
		n = "Previous";
		transform = transform_2;
		Transform transform3 = transform.Find(n);
		obj = transform2;
		if (obj != null)
		{
			Component component = transform2;
			Button component2 = component.GetComponent<Button>();
			obj = component2;
			if (obj != null)
			{
				UnityEventBase unityEventBase = component2.onClick;
				unityEventBase.RemoveAllListeners();
				Button.ButtonClickedEvent onClick = component2.onClick;
				UnityAction call = _003C_003Ec._003C_003Ec_0.method_4;
				UnityEvent unityEvent = onClick;
				unityEvent.AddListener(call);
			}
		}
		obj = transform3;
		if (obj != null)
		{
			Component component = transform3;
			Button component3 = component.GetComponent<Button>();
			obj = component3;
			if (obj != null)
			{
				UnityEventBase unityEventBase = component3.onClick;
				unityEventBase.RemoveAllListeners();
				Button.ButtonClickedEvent onClick2 = component3.onClick;
				UnityAction call = _003C_003Ec._003C_003Ec_0.method_5;
				UnityEvent unityEvent = onClick2;
				unityEvent.AddListener(call);
			}
		}
	}

	private static void smethod_62(GameObject gameObject_5)
	{
		UnityEngine.Object obj = gameObject_5;
		if (obj == null)
		{
			return;
		}
		string name = "GorillaTag/UberShader";
		Shader shader = Shader.Find(name);
		name = "TextMeshPro/Distance Field";
		Shader shader2 = Shader.Find(name);
		MeshRenderer[] componentsInChildren = gameObject_5.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
		foreach (MeshRenderer meshRenderer in componentsInChildren)
		{
			Renderer renderer = meshRenderer;
			obj = renderer.material;
			if (obj != null)
			{
				renderer = meshRenderer;
				renderer.material.shader = shader;
			}
		}
		TextMeshProUGUI[] componentsInChildren2 = gameObject_5.GetComponentsInChildren<TextMeshProUGUI>(includeInactive: true);
		foreach (TextMeshProUGUI textMeshProUGUI in componentsInChildren2)
		{
			TMP_Text tMP_Text = textMeshProUGUI;
			obj = tMP_Text.fontMaterial;
			if (obj != null)
			{
				tMP_Text = textMeshProUGUI;
				tMP_Text.fontMaterial.shader = shader2;
			}
		}
	}

	public static void RefreshEnabledMods()
	{
		list_1.Clear();
		Component[] components = ((Component)ModManager.Instance).gameObject.GetComponents<Component>();
		foreach (ModInfo item in list_0)
		{
			bool flag = false;
			Component[] array = components;
			foreach (Component component in array)
			{
				if (component != null && component.GetType() == item.ComponentType)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				list_1.Add(item);
			}
		}
	}

	public static void SetRainbowThemeEnabled(bool bool_49)
	{
		bool_2 = bool_49;
	}

	public static void ChangePage(int int_9)
	{
		if (bool_0)
		{
			int max = Mathf.Max(0, Mathf.CeilToInt((float)list_2.Count / 5f) - 1);
			int_1 = Mathf.Clamp(int_1 + int_9, 0, max);
		}
		else
		{
			string text = string_22;
			string text2 = "Enabled";
			string text3 = text;
			if (text3 == text2)
			{
				RefreshEnabledMods();
				int max2 = Mathf.Max(0, Mathf.CeilToInt((float)list_1.Count / 5f) - 1);
				int_1 = Mathf.Clamp(int_1 + int_9, 0, max2);
			}
			else
			{
				string text4 = string_22;
				text2 = "Soundboard";
				text3 = text4;
				if (text3 == text2)
				{
					SoundboardManager.InitializeAudioDirectory();
					int num = SoundboardManager.GetAvailableClips().Length + 1;
					int max3 = Mathf.Max(0, Mathf.CeilToInt((float)num / 5f) - 1);
					int_1 = Mathf.Clamp(int_1 + int_9, 0, max3);
				}
				else
				{
					List<ModInfo> list = list_0;
					List<ModInfo> list2 = Enumerable.Where(predicate: _003C_003Ec._003C_003Ec_0.method_6, source: list).ToList();
					int max4 = Mathf.Max(0, Mathf.CeilToInt((float)list2.Count / 5f) - 1);
					int_1 = Mathf.Clamp(int_1 + int_9, 0, max4);
				}
			}
		}
		RefreshMenu();
	}

	private static IEnumerator smethod_75()
	{
		return new _003CResetLeaveButtonColor_003Ed__367(0);
	}

	private static void smethod_79()
	{
		UnityEngine.Object obj = gameObject_0;
		if (obj == null)
		{
			return;
		}
		Transform transform = gameObject_0.transform.Find("Background");
		obj = transform;
		if (!(obj == null))
		{
			RectTransform component = ((Component)transform).GetComponent<RectTransform>();
			obj = component;
			if (!(obj == null))
			{
				gameObject_4 = GameObject.CreatePrimitive(PrimitiveType.Cube);
				obj = gameObject_4.GetComponent<BoxCollider>();
				UnityEngine.Object.Destroy(obj);
				float x = component.rect.width * 0.0004f;
				float y = component.rect.height * 0.0004f;
				gameObject_4.transform.localScale = new Vector3(x, y, 0.001f);
				Renderer component2 = gameObject_4.GetComponent<Renderer>();
				component2.material = new Material(Shader.Find("GorillaTag/UberShader"));
				component2.material.color = color_3;
				gameObject_4.SetActive(value: false);
			}
		}
	}

	private static void smethod_82()
	{
		smethod_58(transform_0);
		smethod_58(transform_1);
	}

	public static void UpdateRainbowPlatformColor()
	{
		if (PlatformColorPurpleModule.IsRainbow)
		{
			float_3 += Time.deltaTime * 0.5f;
			if (!(float_3 <= 1f))
			{
				float_3 = 0f;
			}
			PlatformColorPurpleModule.CurrentColor = Color.HSVToRGB(float_3, 0.8f, 0.9f);
		}
	}

	private static void smethod_85(GameObject[] gameObject_5, bool bool_49)
	{
		bool flag = bool_49;
		if (gameObject_5 == null || gameObject_5.Length == 0)
		{
			return;
		}
		int num = int_1 * 5;
		List<ModInfo> list2;
		if (!flag)
		{
			List<ModInfo> list = list_1;
			list2 = Enumerable.Where(predicate: _003C_003Ec._003C_003Ec_0.method_7, source: list).ToList();
		}
		else
		{
			list2 = list_1;
		}
		List<ModInfo> list3 = list2;
		for (int i = 0; i < gameObject_5.Length; i++)
		{
			_003C_003Ec__DisplayClass373_0 _003C_003Ec__DisplayClass373_1 = new _003C_003Ec__DisplayClass373_0();
			GameObject gameObject = gameObject_5[i];
			int num2 = num + i;
			if (num2 >= list3.Count)
			{
				gameObject.SetActive(value: false);
				continue;
			}
			gameObject.SetActive(value: true);
			ModInfo modInfo = list3[num2];
			Transform transform = gameObject.transform;
			string n = "ButtonText";
			Transform transform2 = transform;
			Transform transform3 = transform2.Find(n);
			TextMeshProUGUI textMeshProUGUI;
			Transform transform5;
			Component component;
			if ((object)transform3 != null)
			{
				component = transform3;
				textMeshProUGUI = component.GetComponent<TextMeshProUGUI>();
				Transform transform4 = gameObject.transform;
				n = "Tooltip";
				transform2 = transform4;
				transform5 = transform2.Find(n);
				if ((object)transform5 == null)
				{
					goto IL_013c;
				}
			}
			else
			{
				textMeshProUGUI = null;
				Transform transform6 = gameObject.transform;
				n = "Tooltip";
				transform2 = transform6;
				transform5 = transform2.Find(n);
				if ((object)transform5 == null)
				{
					goto IL_013c;
				}
			}
			component = transform5;
			TextMeshProUGUI textMeshProUGUI2 = component.GetComponent<TextMeshProUGUI>();
			UnityEngine.Object obj = textMeshProUGUI;
			if (obj != null)
			{
				goto IL_017c;
			}
			goto IL_022a;
			IL_017c:
			TextMeshProUGUI textMeshProUGUI3 = textMeshProUGUI;
			ModInfo modInfo2 = modInfo;
			n = modInfo2.Descriptor.Name;
			TMP_Text tMP_Text = textMeshProUGUI3;
			tMP_Text.text = n;
			tMP_Text = textMeshProUGUI;
			tMP_Text.alignment = TextAlignmentOptions.Center;
			tMP_Text = textMeshProUGUI;
			tMP_Text.rectTransform.anchoredPosition = Vector2.zero;
			tMP_Text = textMeshProUGUI;
			tMP_Text.textWrappingMode = TextWrappingModes.NoWrap;
			tMP_Text = textMeshProUGUI;
			tMP_Text.overflowMode = TextOverflowModes.Overflow;
			tMP_Text = textMeshProUGUI;
			RectTransform rectTransform = tMP_Text.rectTransform;
			tMP_Text = textMeshProUGUI;
			rectTransform.sizeDelta = new Vector2(400f, tMP_Text.rectTransform.sizeDelta.y);
			goto IL_022a;
			IL_013c:
			textMeshProUGUI2 = null;
			obj = textMeshProUGUI;
			if (obj != null)
			{
				goto IL_017c;
			}
			goto IL_022a;
			IL_022a:
			obj = textMeshProUGUI2;
			if (obj != null)
			{
				TextMeshProUGUI textMeshProUGUI4 = textMeshProUGUI2;
				n = string.Empty;
				tMP_Text = textMeshProUGUI4;
				tMP_Text.text = n;
			}
			Button component2 = gameObject.GetComponent<Button>();
			obj = component2;
			if (!(obj == null))
			{
				SetButtonState(component2, bool_49: true);
				MorphineButtonCollider component3 = gameObject.GetComponent<MorphineButtonCollider>();
				obj = component3;
				if (obj != null)
				{
					component3.bool_0 = false;
					string text = null;
					MorphineButtonCollider morphineButtonCollider = component3;
					morphineButtonCollider.string_0 = text;
					modInfo2 = modInfo;
					component3.int_0 = FindModIndex(modInfo2.ComponentType);
					modInfo2 = modInfo;
					component3.modType_0 = modInfo2.Descriptor.Type;
					component3.bool_2 = false;
					component3.bool_3 = false;
					text = "";
					morphineButtonCollider = component3;
					morphineButtonCollider.string_2 = text;
					component3.bool_1 = false;
					text = "";
					morphineButtonCollider = component3;
					morphineButtonCollider.string_1 = text;
				}
				((UnityEventBase)component2.onClick).RemoveAllListeners();
				modInfo2 = modInfo;
				_003C_003Ec__DisplayClass373_1.int_0 = FindModIndex(modInfo2.ComponentType);
				Button.ButtonClickedEvent onClick = component2.onClick;
				UnityAction call = _003C_003Ec__DisplayClass373_1.method_0;
				((UnityEvent)onClick).AddListener(call);
			}
		}
	}

	private static void smethod_87()
	{
		Assembly.GetExecutingAssembly();
		try
		{
			string string_ = "Morphine_Menu.Resources.imguipc";
			gameObject_1 = smethod_177(string_);
		}
		catch
		{
		}
		try
		{
			string string_ = "Morphine_Menu.Resources.imgui";
			gameObject_0 = smethod_177(string_);
			if (gameObject_0 != null)
			{
				gameObject_0.transform.localScale = Vector3.one * 0.0004f;
			}
		}
		catch
		{
		}
	}

	private static void smethod_89()
	{
		UnityEngine.Object obj = transform_0;
		string n;
		Transform transform2;
		if (obj != null)
		{
			Transform transform = transform_0;
			n = "KickMasterButton";
			transform2 = transform;
			Transform transform3 = transform2.Find(n);
			Transform transform4 = transform_0;
			n = "LeaveButton";
			transform2 = transform4;
			Transform transform5 = transform2.Find(n);
			obj = transform3;
			if (obj != null)
			{
				obj = transform5;
				if (obj != null)
				{
					RectTransform rectTransform = transform5 as RectTransform;
					RectTransform rectTransform2 = transform3 as RectTransform;
					obj = rectTransform;
					if (obj != null)
					{
						obj = rectTransform2;
						if (obj != null)
						{
							rectTransform.anchoredPosition = rectTransform2.anchoredPosition;
						}
					}
				}
			}
			obj = transform3;
			if (obj != null)
			{
				Component component = transform3;
				component.gameObject.SetActive(value: false);
			}
		}
		obj = transform_1;
		if (!(obj != null))
		{
			return;
		}
		Transform transform6 = transform_1;
		n = "KickMasterButton";
		transform2 = transform6;
		Transform transform7 = transform2.Find(n);
		Transform transform8 = transform_1;
		n = "LeaveButton";
		transform2 = transform8;
		Transform transform9 = transform2.Find(n);
		obj = transform7;
		if (obj != null)
		{
			obj = transform9;
			if (obj != null)
			{
				RectTransform rectTransform3 = transform9 as RectTransform;
				RectTransform rectTransform4 = transform7 as RectTransform;
				obj = rectTransform3;
				if (obj != null)
				{
					obj = rectTransform4;
					if (obj != null)
					{
						rectTransform3.anchoredPosition = rectTransform4.anchoredPosition;
					}
				}
			}
		}
		obj = transform7;
		if (obj != null)
		{
			Component component = transform7;
			component.gameObject.SetActive(value: false);
		}
	}

	public static void SetAntiReportDistanceLabel(string string_91)
	{
		string_9 = string_91;
		if (!bool_0 && string_22 == "Safety")
		{
			RefreshMenu();
		}
	}

	private static void smethod_100()
	{
		gameObject_2 = smethod_173(transform_0);
		gameObject_3 = smethod_173(transform_1);
	}

	public static void SetButtonState(Button button_4, bool bool_49)
	{
		bool flag = bool_49;
		Selectable selectable = button_4;
		ColorBlock colors = selectable.colors;
		Component component = button_4;
		ColorBlock colorBlock_;
		if (component.GetComponent<OriginalColors>() == null)
		{
			selectable = button_4;
			ColorBlock colors2 = selectable.colors;
			component = button_4;
			OriginalColors originalColors = component.gameObject.AddComponent<OriginalColors>();
			colorBlock_ = colors2;
			originalColors.Capture(colorBlock_);
		}
		if (flag)
		{
			Color normalColor;
			if (int_0 == 0)
			{
				normalColor = new Color(2f, 6f, 10f);
				colors.normalColor = normalColor;
				normalColor = new Color(2.5f, 7f, 11f);
				colors.highlightedColor = normalColor;
				normalColor = new Color(1.5f, 5f, 8f);
				colors.pressedColor = normalColor;
				normalColor = new Color(2f, 6f, 10f);
				colors.selectedColor = normalColor;
			}
			else
			{
				normalColor = new Color(3f, 3f, 3f);
				colors.normalColor = normalColor;
				normalColor = new Color(3f, 3f, 3f);
				colors.highlightedColor = normalColor;
				normalColor = new Color(3f, 3f, 3f);
				colors.pressedColor = normalColor;
				normalColor = new Color(3f, 3f, 3f);
				colors.selectedColor = normalColor;
			}
			normalColor = new Color(0.5f, 0.5f, 0.5f);
			colors.disabledColor = normalColor;
		}
		else
		{
			component = button_4;
			ColorBlock colorBlock = component.GetComponent<OriginalColors>().Restore();
			Color normalColor = colorBlock.normalColor;
			colors.normalColor = normalColor;
			normalColor = colorBlock.highlightedColor;
			colors.highlightedColor = normalColor;
			normalColor = colorBlock.pressedColor;
			colors.pressedColor = normalColor;
			normalColor = colorBlock.selectedColor;
			colors.selectedColor = normalColor;
			normalColor = colorBlock.disabledColor;
			colors.disabledColor = normalColor;
		}
		colorBlock_ = colors;
		selectable = button_4;
		selectable.colors = colorBlock_;
	}

	public static bool TryConsumeButtonClick()
	{
		if (!(Time.time >= float_0 + 0.2f))
		{
			return false;
		}
		float_0 = Time.time;
		return true;
	}

	public static void SetAntiReportTypeLabel(string string_91)
	{
		string_8 = string_91;
		if (!bool_0 && string_22 == "Safety")
		{
			RefreshMenu();
		}
	}

	private static void smethod_108()
	{
		if (!bool_1)
		{
			bool_1 = true;
			float_1 = Time.time;
			UnityEngine.Object obj = image_0;
			if (obj != null)
			{
				Image image = image_0;
				Color color = color_1;
				Graphic graphic = image;
				graphic.color = color;
			}
			obj = image_1;
			if (obj != null)
			{
				Image image2 = image_1;
				Color color = color_1;
				Graphic graphic = image2;
				graphic.color = color;
			}
		}
		else
		{
			if (!(Time.time - float_1 <= 1f))
			{
				return;
			}
			UnityEngine.Object obj = image_0;
			if (obj != null)
			{
				Image image3 = image_0;
				Color color = color_2;
				Graphic graphic = image3;
				graphic.color = color;
			}
			obj = image_1;
			if (obj != null)
			{
				Image image4 = image_1;
				Color color = color_2;
				Graphic graphic = image4;
				graphic.color = color;
			}
			if (PhotonNetwork.InRoom)
			{
				NetworkSystem.Instance.ReturnToSinglePlayer();
			}
			bool_1 = false;
			obj = button_0;
			if (obj != null)
			{
				Button button = button_0;
				IEnumerator routine = smethod_75();
				MonoBehaviour monoBehaviour = button;
				monoBehaviour.StartCoroutine(routine);
				return;
			}
			obj = button_1;
			if (obj != null)
			{
				Button button2 = button_1;
				IEnumerator routine = smethod_75();
				MonoBehaviour monoBehaviour = button2;
				monoBehaviour.StartCoroutine(routine);
			}
		}
	}

	public static void SetThemeLabel(string string_91)
	{
		string_23 = string_91;
		if (!bool_0 && string_22 == "Settings")
		{
			RefreshMenu();
		}
	}

	public static void SetDesktopMenuVisible(bool bool_49)
	{
		bool active = bool_49;
		if (gameObject_1 != null)
		{
			gameObject_1.SetActive(active);
		}
	}

	public static void ToggleModAtIndex(int int_9, Button button_4, bool bool_49)
	{
		bool flag = bool_49;
		if (int_9 < 0 || int_9 >= list_0.Count)
		{
			return;
		}
		ModInfo modInfo = list_0[int_9];
		ModInfo modInfo2 = modInfo;
		Type type_ = modInfo2.ComponentType;
		modInfo2 = modInfo;
		UnityEngine.Object obj;
		if (modInfo2.Descriptor.Type == ModType.Action)
		{
			Component component = ModManager.Instance;
			Component component2 = component.gameObject.AddComponent(type_);
			obj = component2;
			if (obj != null)
			{
				obj = component2;
				UnityEngine.Object.Destroy(obj, 0.1f);
			}
			obj = button_4;
			if (obj != null)
			{
				bool bool_50 = true;
				Button button_5 = button_4;
				SetButtonState(button_5, bool_50);
			}
			obj = button_4;
			if (obj != null)
			{
				Button button_5 = button_4;
				IEnumerator routine = FlashButton(button_5);
				((MonoBehaviour)button_4).StartCoroutine(routine);
			}
			return;
		}
		object obj2 = FindActiveModComponent(type_);
		obj = (UnityEngine.Object)obj2;
		if (obj == null)
		{
			Component component = ModManager.Instance;
			component.gameObject.AddComponent(type_);
			bool bool_50 = true;
			Button button_5 = button_4;
			SetButtonState(button_5, bool_50);
		}
		else
		{
			if (flag)
			{
				DisableModAtIndex(int_9);
				return;
			}
			modInfo2 = modInfo;
			ModConfiguration.MarkModDisabled(modInfo2.Descriptor.Name);
			Behaviour behaviour = obj2 as Behaviour;
			obj = behaviour;
			if (obj != null)
			{
				behaviour.enabled = false;
			}
			obj = (UnityEngine.Object)obj2;
			UnityEngine.Object.Destroy(obj);
			bool bool_50 = false;
			Button button_5 = button_4;
			SetButtonState(button_5, bool_50);
		}
		ModConfiguration.SaveIfEnabled();
	}

	public static void SetGunColorLabel(string string_91)
	{
		string_5 = string_91;
		if (!bool_0 && string_22 == "Settings")
		{
			RefreshMenu();
		}
	}

	private static void smethod_119(GameObject[] gameObject_5, Transform transform_2, bool bool_49)
	{
		if (gameObject_5 == null || gameObject_5.Length == 0)
		{
			return;
		}
		int num = int_1 * 5;
		for (int i = 0; i < gameObject_5.Length; i++)
		{
			_003C_003Ec__DisplayClass369_0 _003C_003Ec__DisplayClass369_1 = new _003C_003Ec__DisplayClass369_0();
			GameObject gameObject = gameObject_5[i];
			int num2 = num + i;
			if (num2 >= list_2.Count)
			{
				gameObject.SetActive(value: false);
				continue;
			}
			gameObject.SetActive(value: true);
			string text = list_2[num2];
			Transform transform = gameObject.transform;
			string n = "ButtonText";
			Transform transform2 = transform;
			Transform transform3 = transform2.Find(n);
			TextMeshProUGUI textMeshProUGUI;
			Transform transform5;
			Component component;
			if ((object)transform3 != null)
			{
				component = transform3;
				textMeshProUGUI = component.GetComponent<TextMeshProUGUI>();
				Transform transform4 = gameObject.transform;
				n = "Tooltip";
				transform2 = transform4;
				transform5 = transform2.Find(n);
				if ((object)transform5 == null)
				{
					goto IL_00e9;
				}
			}
			else
			{
				textMeshProUGUI = null;
				Transform transform6 = gameObject.transform;
				n = "Tooltip";
				transform2 = transform6;
				transform5 = transform2.Find(n);
				if ((object)transform5 == null)
				{
					goto IL_00e9;
				}
			}
			component = transform5;
			TextMeshProUGUI textMeshProUGUI2 = component.GetComponent<TextMeshProUGUI>();
			UnityEngine.Object obj = textMeshProUGUI;
			if (obj != null)
			{
				goto IL_0129;
			}
			goto IL_01c9;
			IL_0129:
			TextMeshProUGUI textMeshProUGUI3 = textMeshProUGUI;
			n = text;
			TMP_Text tMP_Text = textMeshProUGUI3;
			tMP_Text.text = n;
			tMP_Text = textMeshProUGUI;
			tMP_Text.alignment = TextAlignmentOptions.Center;
			tMP_Text = textMeshProUGUI;
			tMP_Text.rectTransform.anchoredPosition = Vector2.zero;
			tMP_Text = textMeshProUGUI;
			tMP_Text.textWrappingMode = TextWrappingModes.NoWrap;
			tMP_Text = textMeshProUGUI;
			tMP_Text.overflowMode = TextOverflowModes.Overflow;
			tMP_Text = textMeshProUGUI;
			RectTransform rectTransform = tMP_Text.rectTransform;
			tMP_Text = textMeshProUGUI;
			rectTransform.sizeDelta = new Vector2(400f, tMP_Text.rectTransform.sizeDelta.y);
			goto IL_01c9;
			IL_00e9:
			textMeshProUGUI2 = null;
			obj = textMeshProUGUI;
			if (obj != null)
			{
				goto IL_0129;
			}
			goto IL_01c9;
			IL_01c9:
			obj = textMeshProUGUI2;
			if (obj != null)
			{
				TextMeshProUGUI textMeshProUGUI4 = textMeshProUGUI2;
				n = string.Empty;
				tMP_Text = textMeshProUGUI4;
				tMP_Text.text = n;
			}
			Button component2 = gameObject.GetComponent<Button>();
			obj = component2;
			if (!(obj == null))
			{
				smethod_203(component2);
				MorphineButtonCollider component3 = gameObject.GetComponent<MorphineButtonCollider>();
				obj = component3;
				if (obj != null)
				{
					component3.bool_0 = true;
					component3.string_0 = text;
					component3.int_0 = -1;
					MorphineButtonCollider morphineButtonCollider = component3;
					morphineButtonCollider.modType_0 = ModType.Toggle;
					component3.bool_2 = false;
					component3.bool_3 = false;
					morphineButtonCollider = component3;
					morphineButtonCollider.string_2 = "";
					component3.bool_1 = false;
					morphineButtonCollider = component3;
					morphineButtonCollider.string_1 = "";
				}
				((UnityEventBase)component2.onClick).RemoveAllListeners();
				_003C_003Ec__DisplayClass369_1.string_0 = text;
				Button.ButtonClickedEvent onClick = component2.onClick;
				UnityAction call = _003C_003Ec__DisplayClass369_1.method_0;
				((UnityEvent)onClick).AddListener(call);
			}
		}
	}

	private static void smethod_123()
	{
		List<string> list = ModConfiguration.LoadEnabledMods();
		if (list.Count == 0)
		{
			return;
		}
		foreach (string item in list)
		{
			foreach (ModInfo item2 in list_0)
			{
				ModInfo modInfo = item2;
				if (modInfo.Descriptor.Name == item)
				{
					modInfo = item2;
					if (FindActiveModComponent(modInfo.ComponentType) == null)
					{
						GameObject gameObject = ((Component)ModManager.Instance).gameObject;
						modInfo = item2;
						gameObject.AddComponent(modInfo.ComponentType);
					}
					break;
				}
			}
		}
		if (ModConfiguration.AutoLoadEnabled)
		{
			string_7 = "Auto Load: On";
		}
	}

	private static void smethod_124(GameObject gameObject_5, bool bool_49, string string_91, string string_92)
	{
		bool flag = bool_49;
		BoxCollider component = gameObject_5.GetComponent<BoxCollider>();
		UnityEngine.Object obj = component;
		if (obj != null)
		{
			obj = component;
			UnityEngine.Object.Destroy(obj);
		}
		BoxCollider boxCollider = gameObject_5.AddComponent<BoxCollider>();
		((Collider)boxCollider).isTrigger = true;
		RectTransform component2 = gameObject_5.GetComponent<RectTransform>();
		obj = component2;
		if (obj != null)
		{
			boxCollider.size = new Vector3(component2.rect.width, component2.rect.height, 50f);
			boxCollider.center = Vector3.zero;
		}
		else
		{
			boxCollider.size = new Vector3(100f, 100f, 50f);
		}
		MorphineButtonCollider morphineButtonCollider = gameObject_5.GetComponent<MorphineButtonCollider>();
		obj = morphineButtonCollider;
		if (obj == null)
		{
			morphineButtonCollider = gameObject_5.AddComponent<MorphineButtonCollider>();
		}
		morphineButtonCollider.bool_1 = flag;
		morphineButtonCollider.string_1 = string_92;
	}

	public static void SetProjectileColorLabel(string string_91)
	{
		string_10 = string_91;
		if (!bool_0 && string_22 == "Settings")
		{
			RefreshMenu();
		}
	}

	public static int FindModIndex(Type ComponentType)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			if (list_0[i].ComponentType == ComponentType)
			{
				return i;
			}
		}
		return -1;
	}

	public static void SetLagPowerLabel(string string_91)
	{
		string_15 = string_91;
		if (!bool_0 && string_22 == "Settings")
		{
			RefreshMenu();
		}
	}

	private static void smethod_139(GameObject[] gameObject_5, bool bool_49)
	{
		_003C_003Ec__DisplayClass375_0 _003C_003Ec__DisplayClass375_2 = new _003C_003Ec__DisplayClass375_0();
		_003C_003Ec__DisplayClass375_2.bool_0 = bool_49;
		if (gameObject_5 == null || gameObject_5.Length == 0)
		{
			return;
		}
		int num = int_1 * 5;
		List<ModInfo> list = list_0;
		List<ModInfo> list2 = Enumerable.Where(predicate: _003C_003Ec._003C_003Ec_0.method_8, source: list).Where(_003C_003Ec__DisplayClass375_2.method_0).ToList();
		for (int i = 0; i < gameObject_5.Length; i++)
		{
			_003C_003Ec__DisplayClass375_1 _003C_003Ec__DisplayClass375_3 = new _003C_003Ec__DisplayClass375_1();
			GameObject gameObject = gameObject_5[i];
			int num2 = num + i;
			if (num2 >= list2.Count)
			{
				gameObject.SetActive(value: false);
				continue;
			}
			gameObject.SetActive(value: true);
			ModInfo modInfo = list2[num2];
			Transform transform = gameObject.transform;
			string n = "ButtonText";
			Transform transform2 = transform;
			Transform transform3 = transform2.Find(n);
			TextMeshProUGUI textMeshProUGUI;
			Transform transform5;
			Component component;
			if ((object)transform3 != null)
			{
				component = transform3;
				textMeshProUGUI = component.GetComponent<TextMeshProUGUI>();
				Transform transform4 = gameObject.transform;
				n = "Tooltip";
				transform2 = transform4;
				transform5 = transform2.Find(n);
				if ((object)transform5 == null)
				{
					goto IL_0146;
				}
			}
			else
			{
				textMeshProUGUI = null;
				Transform transform6 = gameObject.transform;
				n = "Tooltip";
				transform2 = transform6;
				transform5 = transform2.Find(n);
				if ((object)transform5 == null)
				{
					goto IL_0146;
				}
			}
			component = transform5;
			TextMeshProUGUI textMeshProUGUI2 = component.GetComponent<TextMeshProUGUI>();
			ModInfo modInfo2 = modInfo;
			string name = modInfo2.Descriptor.Name;
			n = "Theme:";
			string text = name;
			bool flag = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name2 = modInfo2.Descriptor.Name;
			n = "Platform Color:";
			text = name2;
			bool flag2 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name3 = modInfo2.Descriptor.Name;
			n = "Gun Tracer:";
			text = name3;
			bool flag3 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name4 = modInfo2.Descriptor.Name;
			n = "Gun Color:";
			text = name4;
			bool flag4 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name5 = modInfo2.Descriptor.Name;
			n = "Gun Sound:";
			text = name5;
			bool flag5 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name6 = modInfo2.Descriptor.Name;
			n = "Auto Load:";
			text = name6;
			bool flag6 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name7 = modInfo2.Descriptor.Name;
			n = "Anti Report Type";
			text = name7;
			bool flag7 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name8 = modInfo2.Descriptor.Name;
			n = "Anti Report Distance";
			text = name8;
			bool flag8 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name9 = modInfo2.Descriptor.Name;
			n = "Projectile Color:";
			text = name9;
			bool flag9 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name10 = modInfo2.Descriptor.Name;
			n = "Projectile Speed:";
			text = name10;
			bool flag10 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name11 = modInfo2.Descriptor.Name;
			n = "Impact Color:";
			text = name11;
			bool flag11 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name12 = modInfo2.Descriptor.Name;
			n = "Visual Theme:";
			text = name12;
			bool num3 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name13 = modInfo2.Descriptor.Name;
			n = "Projectile RapidFire:";
			text = name13;
			bool flag12 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name14 = modInfo2.Descriptor.Name;
			n = "Lag Power";
			text = name14;
			bool flag13 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name15 = modInfo2.Descriptor.Name;
			n = "Fly Speed:";
			text = name15;
			bool flag14 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name16 = modInfo2.Descriptor.Name;
			n = "Speed Boost Power:";
			text = name16;
			bool flag15 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name17 = modInfo2.Descriptor.Name;
			n = "Steam Long Arms Length";
			text = name17;
			bool flag16 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name18 = modInfo2.Descriptor.Name;
			n = "KnockBack Projectiles";
			text = name18;
			bool flag17 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name19 = modInfo2.Descriptor.Name;
			n = "Menu Hand";
			text = name19;
			bool flag18 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name20 = modInfo2.Descriptor.Name;
			n = "Kick Type:";
			text = name20;
			bool flag19 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name21 = modInfo2.Descriptor.Name;
			n = "Menu Style:";
			text = name21;
			bool flag20 = text.IndexOf(n) != -1;
			if (num3)
			{
				goto IL_084c;
			}
			goto IL_0858;
			IL_0858:
			string name22;
			if (flag)
			{
				name22 = string_23;
			}
			else if (flag2)
			{
				name22 = string_24;
			}
			else if (flag3)
			{
				name22 = string_4;
			}
			else if (flag4)
			{
				name22 = string_5;
			}
			else if (flag5)
			{
				name22 = string_6;
			}
			else if (flag6)
			{
				name22 = string_7;
			}
			else if (flag7)
			{
				name22 = string_8;
			}
			else if (flag8)
			{
				name22 = string_9;
			}
			else if (flag9)
			{
				name22 = string_10;
			}
			else if (flag10)
			{
				name22 = string_11;
			}
			else if (flag11)
			{
				name22 = string_12;
			}
			else if (flag12)
			{
				name22 = string_13;
			}
			else if (flag13)
			{
				name22 = string_15;
			}
			else if (flag14)
			{
				name22 = string_89;
			}
			else if (flag15)
			{
				name22 = string_90;
			}
			else if (flag16)
			{
				name22 = string_16;
			}
			else if (flag17)
			{
				name22 = string_18;
			}
			else if (flag18)
			{
				name22 = string_19;
			}
			else if (flag19)
			{
				name22 = string_20;
			}
			else if (flag20)
			{
				name22 = string_21;
			}
			else
			{
				modInfo2 = modInfo;
				name22 = modInfo2.Descriptor.Name;
			}
			goto IL_09e5;
			IL_0146:
			textMeshProUGUI2 = null;
			modInfo2 = modInfo;
			string name23 = modInfo2.Descriptor.Name;
			n = "Theme:";
			text = name23;
			flag = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name24 = modInfo2.Descriptor.Name;
			n = "Platform Color:";
			text = name24;
			flag2 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name25 = modInfo2.Descriptor.Name;
			n = "Gun Tracer:";
			text = name25;
			flag3 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name26 = modInfo2.Descriptor.Name;
			n = "Gun Color:";
			text = name26;
			flag4 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name27 = modInfo2.Descriptor.Name;
			n = "Gun Sound:";
			text = name27;
			flag5 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name28 = modInfo2.Descriptor.Name;
			n = "Auto Load:";
			text = name28;
			flag6 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name29 = modInfo2.Descriptor.Name;
			n = "Anti Report Type";
			text = name29;
			flag7 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name30 = modInfo2.Descriptor.Name;
			n = "Anti Report Distance";
			text = name30;
			flag8 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name31 = modInfo2.Descriptor.Name;
			n = "Projectile Color:";
			text = name31;
			flag9 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name32 = modInfo2.Descriptor.Name;
			n = "Projectile Speed:";
			text = name32;
			flag10 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name33 = modInfo2.Descriptor.Name;
			n = "Impact Color:";
			text = name33;
			flag11 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name34 = modInfo2.Descriptor.Name;
			n = "Visual Theme:";
			text = name34;
			bool num4 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name35 = modInfo2.Descriptor.Name;
			n = "Projectile RapidFire:";
			text = name35;
			flag12 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name36 = modInfo2.Descriptor.Name;
			n = "Lag Power";
			text = name36;
			flag13 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name37 = modInfo2.Descriptor.Name;
			n = "Fly Speed:";
			text = name37;
			flag14 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name38 = modInfo2.Descriptor.Name;
			n = "Speed Boost Power:";
			text = name38;
			flag15 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name39 = modInfo2.Descriptor.Name;
			n = "Steam Long Arms Length";
			text = name39;
			flag16 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name40 = modInfo2.Descriptor.Name;
			n = "KnockBack Projectiles";
			text = name40;
			flag17 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name41 = modInfo2.Descriptor.Name;
			n = "Menu Hand";
			text = name41;
			flag18 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name42 = modInfo2.Descriptor.Name;
			n = "Kick Type:";
			text = name42;
			flag19 = text.IndexOf(n) != -1;
			modInfo2 = modInfo;
			string name43 = modInfo2.Descriptor.Name;
			n = "Menu Style:";
			text = name43;
			flag20 = text.IndexOf(n) != -1;
			if (num4)
			{
				goto IL_084c;
			}
			goto IL_0858;
			IL_084c:
			name22 = string_14;
			goto IL_09e5;
			IL_09e5:
			modInfo2 = modInfo;
			bool flag21 = !string.IsNullOrEmpty(modInfo2.Descriptor.Description);
			TextMeshProUGUI textMeshProUGUI3 = textMeshProUGUI;
			n = name22;
			TMP_Text tMP_Text = textMeshProUGUI3;
			tMP_Text.text = n;
			tMP_Text = textMeshProUGUI;
			tMP_Text.alignment = TextAlignmentOptions.Center;
			tMP_Text = textMeshProUGUI;
			tMP_Text.textWrappingMode = TextWrappingModes.NoWrap;
			tMP_Text = textMeshProUGUI;
			tMP_Text.overflowMode = TextOverflowModes.Overflow;
			tMP_Text = textMeshProUGUI;
			RectTransform rectTransform = tMP_Text.rectTransform;
			tMP_Text = textMeshProUGUI;
			rectTransform.sizeDelta = new Vector2(400f, tMP_Text.rectTransform.sizeDelta.y);
			if (flag21)
			{
				tMP_Text = textMeshProUGUI;
				tMP_Text.rectTransform.anchoredPosition = new Vector2(0f, 10f);
			}
			else
			{
				tMP_Text = textMeshProUGUI;
				tMP_Text.rectTransform.anchoredPosition = Vector2.zero;
			}
			UnityEngine.Object obj = textMeshProUGUI2;
			if (obj != null)
			{
				if (flag21)
				{
					TextMeshProUGUI textMeshProUGUI4 = textMeshProUGUI2;
					modInfo2 = modInfo;
					n = modInfo2.Descriptor.Description;
					tMP_Text = textMeshProUGUI4;
					tMP_Text.text = n;
					tMP_Text = textMeshProUGUI2;
					tMP_Text.alignment = TextAlignmentOptions.Center;
					tMP_Text = textMeshProUGUI2;
					tMP_Text.rectTransform.anchoredPosition = new Vector2(0f, -20f);
					tMP_Text = textMeshProUGUI2;
					tMP_Text.textWrappingMode = TextWrappingModes.NoWrap;
					tMP_Text = textMeshProUGUI2;
					tMP_Text.overflowMode = TextOverflowModes.Overflow;
					tMP_Text = textMeshProUGUI2;
					RectTransform rectTransform2 = tMP_Text.rectTransform;
					tMP_Text = textMeshProUGUI2;
					rectTransform2.sizeDelta = new Vector2(400f, tMP_Text.rectTransform.sizeDelta.y);
				}
				else
				{
					TextMeshProUGUI textMeshProUGUI5 = textMeshProUGUI2;
					n = string.Empty;
					tMP_Text = textMeshProUGUI5;
					tMP_Text.text = n;
				}
			}
			Button component2 = gameObject.GetComponent<Button>();
			obj = component2;
			if (!(obj == null))
			{
				modInfo2 = modInfo;
				_ = modInfo2.ComponentType.FullName;
				modInfo2 = modInfo;
				_ = modInfo2.Descriptor.Type;
				modInfo2 = modInfo;
				obj = FindActiveModComponent(modInfo2.ComponentType);
				bool bool_50 = obj != null;
				SetButtonState(component2, bool_50);
				MorphineButtonCollider component3 = gameObject.GetComponent<MorphineButtonCollider>();
				obj = component3;
				if (obj != null)
				{
					component3.bool_0 = false;
					text = null;
					component3.string_0 = text;
					modInfo2 = modInfo;
					component3.int_0 = FindModIndex(modInfo2.ComponentType);
					modInfo2 = modInfo;
					component3.modType_0 = modInfo2.Descriptor.Type;
					component3.bool_2 = false;
				}
				((UnityEventBase)component2.onClick).RemoveAllListeners();
				modInfo2 = modInfo;
				_003C_003Ec__DisplayClass375_3.int_0 = FindModIndex(modInfo2.ComponentType);
				_003C_003Ec__DisplayClass375_3.button_0 = component2;
				Button.ButtonClickedEvent onClick = component2.onClick;
				UnityAction call = _003C_003Ec__DisplayClass375_3.method_0;
				((UnityEvent)onClick).AddListener(call);
			}
		}
	}

	public static IEnumerator FlashButton(Button button_4)
	{
		return new _003CFlashButtonCoroutine_003Ed__377(0)
		{
			button_0 = button_4
		};
	}

	public static void SetMenuHandLabel(string string_91)
	{
		string_19 = string_91;
		if (!bool_0 && string_22 == "Settings")
		{
			RefreshMenu();
		}
	}

	public static void SetVisualThemeLabel(string label)
	{
		string_14 = label;
		if (!bool_0 && string_22 == "Settings")
		{
			RefreshMenu();
		}
	}

	private static void smethod_152()
	{
		list_0.Clear();
		List<ModInfo> list = list_0;
		Type[] types = Assembly.GetExecutingAssembly().GetTypes();
		list.AddRange(Enumerable.Where(predicate: _003C_003Ec._003C_003Ec_0.method_0, source: types).Select(_003C_003Ec._003C_003Ec_0.method_1).OrderBy(_003C_003Ec._003C_003Ec_0.method_2));
	}

	public static void NavigateToCategory(string category)
	{
		int_7 = int_1;
		string_22 = category;
		int_1 = 0;
		bool_0 = false;
		if (category == "Enabled")
		{
			RefreshEnabledMods();
		}
		RefreshMenu();
	}

	public static void SetMenuStyleLabel(string string_91)
	{
		string_21 = string_91;
		if (!bool_0 && string_22 == "Settings")
		{
			RefreshMenu();
		}
	}

	private static void smethod_169()
	{
		smethod_24(transform_0);
		smethod_24(transform_1);
	}

	private static GameObject[] smethod_173(Transform transform_2)
	{
		UnityEngine.Object obj = transform_2;
		if (obj == null)
		{
			return Array.Empty<GameObject>();
		}
		List<GameObject> list = new List<GameObject>();
		for (int i = 1; i <= 5; i++)
		{
			Transform transform = transform_2.Find($"Button{i}");
			obj = transform;
			if (obj != null)
			{
				list.Add(((Component)transform).gameObject);
			}
		}
		return list.ToArray();
	}

	private static void smethod_174()
	{
		GameObject gameObject = gameObject_0;
		GameObject gameObject2;
		Transform transform;
		if ((object)gameObject != null)
		{
			transform = gameObject.transform;
			transform_0 = transform.Find("Background");
			gameObject2 = gameObject_1;
			if ((object)gameObject2 == null)
			{
				goto IL_0054;
			}
		}
		else
		{
			transform = null;
			transform_0 = transform;
			gameObject2 = gameObject_1;
			if ((object)gameObject2 == null)
			{
				goto IL_0054;
			}
		}
		transform = gameObject2.transform;
		transform_1 = transform.Find("Background");
		UnityEngine.Object obj = transform_0;
		if (obj != null)
		{
			goto IL_00ab;
		}
		goto IL_00d7;
		IL_00d7:
		obj = transform_1;
		Component component;
		if (obj != null)
		{
			component = transform_1;
			rectTransform_1 = component.GetComponent<RectTransform>();
			component = transform_1;
			image_3 = component.GetComponent<Image>();
		}
		smethod_152();
		smethod_178();
		smethod_100();
		smethod_194();
		smethod_82();
		smethod_169();
		smethod_26();
		smethod_89();
		ModConfiguration.LoadSettings();
		smethod_123();
		RefreshMenu();
		return;
		IL_00ab:
		component = transform_0;
		rectTransform_0 = component.GetComponent<RectTransform>();
		component = transform_0;
		image_2 = component.GetComponent<Image>();
		goto IL_00d7;
		IL_0054:
		transform = null;
		transform_1 = transform;
		obj = transform_0;
		if (obj != null)
		{
			goto IL_00ab;
		}
		goto IL_00d7;
	}

	private static GameObject smethod_177(string string_91)
	{
		try
		{
			object manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(string_91);
			try
			{
				if (manifestResourceStream == null)
				{
					return null;
				}
				object obj = new MemoryStream();
				try
				{
					Stream destination = (Stream)obj;
					((Stream)manifestResourceStream).CopyTo(destination);
					object obj2 = AssetBundle.LoadFromMemory(((MemoryStream)obj).ToArray());
					UnityEngine.Object obj3 = (UnityEngine.Object)obj2;
					if (obj3 == null)
					{
						return null;
					}
					try
					{
						AssetBundle assetBundle = (AssetBundle)obj2;
						GameObject gameObject = assetBundle.LoadAllAssets<GameObject>().FirstOrDefault();
						obj3 = gameObject;
						if (obj3 != null)
						{
							return UnityEngine.Object.Instantiate(gameObject);
						}
					}
					finally
					{
						AssetBundle assetBundle = (AssetBundle)obj2;
						assetBundle.Unload(unloadAllLoadedObjects: false);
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
			finally
			{
				if (manifestResourceStream != null)
				{
					IDisposable disposable = (IDisposable)manifestResourceStream;
					disposable.Dispose();
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static void smethod_178()
	{
		List<ModInfo> list = list_0;
		List<string> list2 = Enumerable.Select(selector: _003C_003Ec._003C_003Ec_0.method_3, source: list).Distinct().ToList();
		List<string> list3 = new List<string>();
		string item = "Enabled";
		list3.Add(item);
		list_2 = list3;
		string[] array = string_25;
		foreach (string text in array)
		{
			item = "Enabled";
			string text2 = text;
			if (!(text2 == item))
			{
				item = "Soundboard";
				text2 = text;
				if (text2 == item || list2.Contains(text))
				{
					list_2.Add(text);
				}
			}
		}
		foreach (string item2 in list2)
		{
			if (!list_2.Contains(item2))
			{
				list_2.Add(item2);
			}
		}
		string_22 = list_2.FirstOrDefault();
	}

	public static void SetFlySpeedLabel(string string_91)
	{
		string_89 = string_91;
		if (!bool_0 && string_22 == "Settings")
		{
			RefreshMenu();
		}
	}

	public static void SetGunSoundLabel(string string_91)
	{
		string_6 = string_91;
		if (!bool_0 && string_22 == "Settings")
		{
			RefreshMenu();
		}
	}

	public static void SetArmLengthLabel(string string_91)
	{
		string_16 = string_91;
		if (!bool_0 && string_22 == "Rig")
		{
			RefreshMenu();
		}
	}

	public static void ReturnToRootMenu()
	{
		bool_0 = true;
		int_1 = int_7;
		string_22 = null;
		RefreshEnabledMods();
		RefreshMenu();
	}

	private static void smethod_194()
	{
		UnityEngine.Object obj = transform_0;
		if (!(obj == null))
		{
			GameObject[] array = gameObject_2;
			foreach (GameObject obj2 in array)
			{
				string string_ = "";
				string string_2 = null;
				bool bool_ = false;
				GameObject gameObject_ = obj2;
				smethod_124(gameObject_, bool_, string_2, string_);
			}
			Transform transform = transform_0;
			string n = "Forward";
			Transform transform2 = transform;
			Transform transform3 = transform2.Find(n);
			Transform transform4 = transform_0;
			n = "Previous";
			transform2 = transform4;
			Transform transform5 = transform2.Find(n);
			Transform transform6 = transform_0;
			n = "HomeButton";
			transform2 = transform6;
			Transform transform7 = transform2.Find(n);
			Transform transform8 = transform_0;
			n = "LeaveButton";
			transform2 = transform8;
			Transform transform9 = transform2.Find(n);
			Transform transform10 = transform_0;
			n = "KickMasterButton";
			transform2 = transform10;
			Transform transform11 = transform2.Find(n);
			obj = transform3;
			if (obj != null)
			{
				Component component = transform3;
				GameObject gameObject = component.gameObject;
				string string_ = "Forward";
				string string_2 = null;
				bool bool_ = true;
				GameObject gameObject_ = gameObject;
				smethod_124(gameObject_, bool_, string_2, string_);
			}
			obj = transform5;
			if (obj != null)
			{
				Component component = transform5;
				GameObject gameObject2 = component.gameObject;
				string string_ = "Previous";
				string string_2 = null;
				bool bool_ = true;
				GameObject gameObject_ = gameObject2;
				smethod_124(gameObject_, bool_, string_2, string_);
			}
			obj = transform7;
			if (obj != null)
			{
				Component component = transform7;
				GameObject gameObject3 = component.gameObject;
				string string_ = "Home";
				string string_2 = null;
				bool bool_ = true;
				GameObject gameObject_ = gameObject3;
				smethod_124(gameObject_, bool_, string_2, string_);
			}
			obj = transform9;
			if (obj != null)
			{
				Component component = transform9;
				GameObject gameObject4 = component.gameObject;
				string string_ = "Leave";
				string string_2 = null;
				bool bool_ = true;
				GameObject gameObject_ = gameObject4;
				smethod_124(gameObject_, bool_, string_2, string_);
			}
			obj = transform11;
			if (obj != null)
			{
				Component component = transform11;
				GameObject gameObject5 = component.gameObject;
				string string_ = "KickMaster";
				string string_2 = null;
				bool bool_ = true;
				GameObject gameObject_ = gameObject5;
				smethod_124(gameObject_, bool_, string_2, string_);
			}
		}
	}

	public static void SetMenuStyle(int int_9)
	{
		color_3 = (((int_0 = int_9) == 0) ? new Color(0.015f, 0.015f, 0.035f, 1f) : new Color(0.033f, 0.033f, 0.034f, 1f));
		GameObject[] array = new GameObject[2] { gameObject_0, gameObject_1 };
		bool flag = default(bool);
		UnityEngine.Object obj;
		foreach (GameObject gameObject in array)
		{
			obj = gameObject;
			if (obj == null)
			{
				continue;
			}
			Transform transform = gameObject.transform;
			string n = "Background";
			Transform transform2 = transform;
			Transform transform3 = transform2.Find(n);
			obj = transform3;
			if (obj == null)
			{
				continue;
			}
			Component component = transform3;
			Image component2 = component.GetComponent<Image>();
			obj = component2;
			if (obj != null)
			{
				Color color = (flag ? new Color(0.012f, 0.014f, 0.028f, 1f) : new Color(0f, 0f, 0f, 1f));
				Graphic graphic = component2;
				graphic.color = color;
			}
			string text;
			for (int j = 1; j <= 5; j++)
			{
				n = j.ToString();
				text = "Button";
				Transform transform4 = transform3.Find(text + n);
				obj = transform4;
				if (obj == null)
				{
					continue;
				}
				component = transform4;
				Image component3 = component.GetComponent<Image>();
				obj = component3;
				if (obj != null)
				{
					Color color = (flag ? new Color(0.035f, 0.04f, 0.058f, 1f) : new Color(0.02641511f, 0.026265591f, 0.026265591f, 1f));
					Graphic graphic = component3;
					graphic.color = color;
				}
				n = "AccentStripe";
				transform2 = transform4;
				Transform transform5 = transform2.Find(n);
				obj = transform5;
				if (obj != null)
				{
					component = transform5;
					component.gameObject.SetActive(flag);
				}
				n = "ButtonText";
				transform2 = transform4;
				Transform transform6 = transform2.Find(n);
				obj = transform6;
				if (obj != null)
				{
					transform6.localScale = (flag ? Vector3.one : new Vector3(0.68f, 0.68f, 0.68f));
					component = transform6;
					TextMeshProUGUI component4 = component.GetComponent<TextMeshProUGUI>();
					obj = component4;
					if (obj != null)
					{
						float fontSize = (flag ? 30 : 36);
						TMP_Text tMP_Text = component4;
						tMP_Text.fontSize = fontSize;
						Color color = (flag ? new Color(0.88f, 0.9f, 0.94f, 1f) : Color.white);
						Graphic graphic = component4;
						graphic.color = color;
					}
					component = transform6;
					RectTransform component5 = component.GetComponent<RectTransform>();
					if (flag)
					{
						component5.anchorMin = new Vector2(0f, 0f);
						component5.anchorMax = new Vector2(1f, 1f);
						component5.offsetMin = new Vector2(18f, 22f);
						component5.offsetMax = new Vector2(-14f, -4f);
					}
					else
					{
						component5.anchorMin = new Vector2(0.5f, 0.5f);
						component5.anchorMax = new Vector2(0.5f, 0.5f);
						component5.anchoredPosition = new Vector2(46.1f, 14.2f);
						component5.sizeDelta = new Vector2(400f, 50f);
					}
				}
				n = "Tooltip";
				transform2 = transform4;
				Transform transform7 = transform2.Find(n);
				obj = transform7;
				if (obj != null)
				{
					transform7.localScale = (flag ? Vector3.one : new Vector3(0.475f, 0.475f, 0.475f));
					component = transform7;
					TextMeshProUGUI component6 = component.GetComponent<TextMeshProUGUI>();
					obj = component6;
					if (obj != null)
					{
						float fontSize = (flag ? 18 : 36);
						TMP_Text tMP_Text = component6;
						tMP_Text.fontSize = fontSize;
						Color color = (flag ? new Color(0.42f, 0.48f, 0.58f, 0.85f) : Color.white);
						Graphic graphic = component6;
						graphic.color = color;
					}
					component = transform7;
					RectTransform component7 = component.GetComponent<RectTransform>();
					if (flag)
					{
						component7.anchorMin = new Vector2(0f, 0f);
						component7.anchorMax = new Vector2(1f, 1f);
						component7.offsetMin = new Vector2(18f, 4f);
						component7.offsetMax = new Vector2(-14f, -44f);
					}
					else
					{
						component7.anchorMin = new Vector2(0.5f, 0.5f);
						component7.anchorMax = new Vector2(0.5f, 0.5f);
						component7.anchoredPosition = new Vector2(30.6f, -21.9f);
						component7.sizeDelta = new Vector2(500f, 50f);
					}
				}
			}
			string[] array2 = new string[2];
			text = "Forward";
			int num = 0;
			string[] array3 = array2;
			array3[num] = text;
			text = "Previous";
			num = 1;
			array3 = array2;
			array3[num] = text;
			string[] array4 = array2;
			foreach (string n2 in array4)
			{
				Transform transform8 = transform3.Find(n2);
				obj = transform8;
				if (obj != null)
				{
					component = transform8;
					Image component8 = component.GetComponent<Image>();
					obj = component8;
					if (obj != null)
					{
						Color color = (flag ? new Color(0.035f, 0.04f, 0.058f, 1f) : new Color(0.02641511f, 0.026265591f, 0.026265591f, 1f));
						Graphic graphic = component8;
						graphic.color = color;
					}
				}
			}
			bool bool_ = flag;
			string string_ = "ForwardText";
			n = "Forward";
			transform2 = transform3;
			smethod_50(transform2, n, string_, bool_);
			bool_ = flag;
			string_ = "PreviousText";
			n = "Previous";
			transform2 = transform3;
			smethod_50(transform2, n, string_, bool_);
			string[] array5 = new string[2];
			text = "TopSeperator";
			num = 0;
			array3 = array5;
			array3[num] = text;
			text = "BottomSeperator";
			num = 1;
			array3 = array5;
			array3[num] = text;
			array4 = array5;
			foreach (string n3 in array4)
			{
				Transform transform9 = transform3.Find(n3);
				obj = transform9;
				if (obj != null)
				{
					component = transform9;
					Image component9 = component.GetComponent<Image>();
					obj = component9;
					if (obj != null)
					{
						Color color = (flag ? new Color(0.15f, 0.4f, 0.65f, 0.2f) : new Color(0.10943389f, 0.106336705f, 0.106336705f, 1f));
						Graphic graphic = component9;
						graphic.color = color;
					}
				}
			}
			n = "Title";
			transform2 = transform3;
			Transform transform10 = transform2.Find(n);
			obj = transform10;
			if (obj != null)
			{
				component = transform10;
				RectTransform component10 = component.GetComponent<RectTransform>();
				component10.anchoredPosition = (flag ? new Vector2(0f, 306f) : new Vector2(-243.3f, 297f));
				component10.sizeDelta = (flag ? new Vector2(400f, 40f) : new Vector2(200f, 50f));
				transform10.localScale = (flag ? Vector3.one : new Vector3(0.87f, 0.87f, 0.87f));
				component = transform10;
				TextMeshProUGUI component11 = component.GetComponent<TextMeshProUGUI>();
				n = (flag ? "MORPHINE" : "Morphine Official\n\n");
				TMP_Text tMP_Text = component11;
				tMP_Text.text = n;
				float fontSize = (flag ? 32 : 36);
				tMP_Text = component11;
				tMP_Text.fontSize = fontSize;
				FontStyles fontStyle = (flag ? FontStyles.Bold : FontStyles.Normal);
				tMP_Text = component11;
				tMP_Text.fontStyle = fontStyle;
				Color color = (flag ? new Color(0.25f, 0.72f, 1f, 1f) : Color.white);
				Graphic graphic = component11;
				graphic.color = color;
				TextAlignmentOptions alignment = (flag ? TextAlignmentOptions.Center : TextAlignmentOptions.Left);
				tMP_Text = component11;
				tMP_Text.alignment = alignment;
			}
			n = "BottomTitle";
			transform2 = transform3;
			Transform transform11 = transform2.Find(n);
			obj = transform11;
			if (obj != null)
			{
				component = transform11;
				RectTransform component12 = component.GetComponent<RectTransform>();
				component12.anchoredPosition = (flag ? new Vector2(0f, 283f) : new Vector2(-289f, 290.3f));
				component12.sizeDelta = (flag ? new Vector2(500f, 20f) : new Vector2(200f, 20f));
				transform11.localScale = (flag ? Vector3.one : new Vector3(0.4f, 0.4f, 0.4f));
				component = transform11;
				TextMeshProUGUI component13 = component.GetComponent<TextMeshProUGUI>();
				obj = component13;
				if (obj != null)
				{
					float fontSize = (flag ? 14 : 36);
					TMP_Text tMP_Text = component13;
					tMP_Text.fontSize = fontSize;
					Color color = (flag ? new Color(0.45f, 0.55f, 0.68f, 0.85f) : Color.white);
					Graphic graphic = component13;
					graphic.color = color;
					TextAlignmentOptions alignment = (flag ? TextAlignmentOptions.Center : TextAlignmentOptions.Left);
					tMP_Text = component13;
					tMP_Text.alignment = alignment;
				}
			}
			n = "HomeButton";
			transform2 = transform3;
			Transform transform12 = transform2.Find(n);
			obj = transform12;
			if (obj != null)
			{
				component = transform12;
				Image component14 = component.GetComponent<Image>();
				obj = component14;
				if (obj != null)
				{
					Color color = (flag ? new Color(0.5f, 0.55f, 0.65f, 0.85f) : Color.white);
					Graphic graphic = component14;
					graphic.color = color;
				}
			}
			n = "KickMasterButton";
			transform2 = transform3;
			Transform transform13 = transform2.Find(n);
			obj = transform13;
			if (obj != null)
			{
				component = transform13;
				Image component15 = component.GetComponent<Image>();
				obj = component15;
				if (obj != null)
				{
					Color color = (flag ? new Color(0.5f, 0.55f, 0.65f, 0.85f) : Color.white);
					Graphic graphic = component15;
					graphic.color = color;
				}
			}
			n = "LeaveButton";
			transform2 = transform3;
			Transform transform14 = transform2.Find(n);
			obj = transform14;
			if (obj != null)
			{
				component = transform14;
				Image component16 = component.GetComponent<Image>();
				obj = component16;
				if (obj != null)
				{
					Color color = (flag ? new Color(0.82f, 0.18f, 0.18f, 1f) : Color.red);
					Graphic graphic = component16;
					graphic.color = color;
				}
			}
			n = "TopGlow";
			transform2 = transform3;
			Transform transform15 = transform2.Find(n);
			obj = transform15;
			if (obj != null)
			{
				component = transform15;
				component.gameObject.SetActive(flag);
			}
		}
		obj = gameObject_4;
		if (obj != null)
		{
			Renderer component17 = gameObject_4.GetComponent<Renderer>();
			obj = component17;
			if (obj != null)
			{
				component17.material.color = color_3;
			}
		}
		RefreshMenu();
	}

	public static void SetImpactColorLabel(string string_91)
	{
		string_12 = string_91;
		if (!bool_0 && string_22 == "Settings")
		{
			RefreshMenu();
		}
	}

	private static void smethod_203(Button button_4)
	{
		OriginalColors component = ((Component)button_4).GetComponent<OriginalColors>();
		if (component != null)
		{
			ColorBlock colors = component.Restore();
			((Selectable)button_4).colors = colors;
		}
	}

	public static void SetPlatformColorLabel(string string_91)
	{
		string_24 = string_91;
		if (!bool_0 && string_22 == "Settings")
		{
			RefreshMenu();
		}
	}
}
