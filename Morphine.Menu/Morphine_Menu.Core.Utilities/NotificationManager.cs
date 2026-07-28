using System;
using System.Collections;
using System.Collections.Generic;
using GorillaLocomotion;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

namespace Morphine_Menu.Core.Utilities;

public class NotificationManager : MonoBehaviour
{
	private sealed class _003CClearAfterDelay_003Ed__26 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int int_0;

		private WaitForSeconds waitForSeconds_0;

		public float float_0;

		public NotificationManager notificationManager_0;

		object IEnumerator<object>.Current => waitForSeconds_0;

		object IEnumerator.Current => waitForSeconds_0;

		public _003CClearAfterDelay_003Ed__26(int _003C_003E1__state)
		{
			int_0 = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
			int_0 = -2;
		}

		private bool MoveNext()
		{
			int num = int_0;
			NotificationManager notificationManager = notificationManager_0;
			switch (num)
			{
			default:
				return false;
			case 0:
				int_0 = -1;
				waitForSeconds_0 = new WaitForSeconds(float_0);
				int_0 = 1;
				return true;
			case 1:
				int_0 = -1;
				notificationManager.method_2();
				return false;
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

	private static NotificationManager notificationManager_0;

	private GameObject gameObject_0;

	private GameObject gameObject_1;

	private Transform transform_0;

	private TextMeshProUGUI textMeshProUGUI_0;

	private bool bool_0;

	private bool bool_1;

	private static string string_0;

	private static int int_0;

	private static readonly List<Coroutine> list_0 = new List<Coroutine>();

	private static bool bool_2;

	public static float float_0 = 3f;

	public static bool bool_3 = true;

	public static NotificationManager Instance
	{
		get
		{
			return notificationManager_0;
		}
		private set
		{
			notificationManager_0 = value;
		}
	}

	private void Awake()
	{
		NotificationManager notificationManager = notificationManager_0;
		UnityEngine.Object obj = null;
		UnityEngine.Object obj2 = notificationManager;
		Component component;
		if (obj2 != obj)
		{
			NotificationManager notificationManager2 = notificationManager_0;
			obj = this;
			obj2 = notificationManager2;
			if (obj2 != obj)
			{
				component = this;
				obj2 = component.gameObject;
				UnityEngine.Object.Destroy(obj2);
				return;
			}
		}
		notificationManager_0 = this;
		component = this;
		obj2 = component.gameObject;
		UnityEngine.Object.DontDestroyOnLoad(obj2);
	}

	private void Update()
	{
		UnityEngine.Object obj;
		if (!bool_0)
		{
			obj = Camera.main;
			if (obj != null)
			{
				bool_1 = XRSettings.isDeviceActive;
				method_0();
				bool_0 = true;
			}
		}
		if (!bool_0)
		{
			return;
		}
		obj = gameObject_0;
		if (obj == null || !bool_1)
		{
			return;
		}
		obj = gameObject_1;
		if (!(obj != null))
		{
			return;
		}
		gameObject_1.transform.position = transform_0.TransformPoint(0f, 0f, 1.6f);
		gameObject_1.transform.rotation = transform_0.rotation * Quaternion.Euler(0f, 90f, 0f);
		float num = 1f;
		if (bool_3)
		{
			GTPlayer instance = GTPlayer.Instance;
			obj = instance;
			if (obj != null)
			{
				num = instance.scale;
			}
		}
		gameObject_1.transform.localScale = Vector3.one * num;
	}

	private void method_0()
	{
		transform_0 = ((Component)Camera.main).transform;
		GameObject gameObject = (gameObject_0 = new GameObject("Morphine_NotifCanvas"));
		Canvas canvas = gameObject.AddComponent<Canvas>();
		CanvasScaler canvasScaler = gameObject.AddComponent<CanvasScaler>();
		if (bool_1)
		{
			gameObject_1 = new GameObject("Morphine_NotifFollower");
			RenderMode renderMode = RenderMode.WorldSpace;
			Canvas canvas2 = canvas;
			canvas2.renderMode = renderMode;
			canvas.worldCamera = Camera.main;
			gameObject.transform.SetParent(gameObject_1.transform, worldPositionStays: false);
			RectTransform component = gameObject.GetComponent<RectTransform>();
			component.sizeDelta = new Vector2(5f, 5f);
			Vector3 zero = Vector3.zero;
			Transform transform = component;
			transform.localPosition = zero;
			gameObject.transform.localScale = Vector3.one;
			GameObject gameObject2 = new GameObject("NotifText");
			gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
			textMeshProUGUI_0 = gameObject2.AddComponent<TextMeshProUGUI>();
			TextMeshProUGUI textMeshProUGUI = textMeshProUGUI_0;
			float fontSize = 30f;
			TMP_Text tMP_Text = textMeshProUGUI;
			tMP_Text.fontSize = fontSize;
			TextMeshProUGUI textMeshProUGUI2 = textMeshProUGUI_0;
			fontSize = -9f;
			tMP_Text = textMeshProUGUI2;
			tMP_Text.characterSpacing = fontSize;
			tMP_Text = textMeshProUGUI_0;
			tMP_Text.alignment = TextAlignmentOptions.BottomLeft;
			tMP_Text = textMeshProUGUI_0;
			tMP_Text.overflowMode = TextOverflowModes.Overflow;
			tMP_Text = textMeshProUGUI_0;
			tMP_Text.richText = true;
			tMP_Text = textMeshProUGUI_0;
			RectTransform rectTransform = tMP_Text.rectTransform;
			rectTransform.sizeDelta = new Vector2(450f, 210f);
			zero = new Vector3(0.00333f, 0.00333f, 0.333f);
			transform = rectTransform;
			transform.localScale = zero;
			zero = new Vector3(-1f, -1f, -0.5f);
			transform = rectTransform;
			transform.localPosition = zero;
		}
		else
		{
			RenderMode renderMode = RenderMode.ScreenSpaceOverlay;
			Canvas canvas2 = canvas;
			canvas2.renderMode = renderMode;
			canvas.sortingOrder = 9999;
			canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			canvasScaler.referenceResolution = new Vector2(1920f, 1080f);
			canvasScaler.matchWidthOrHeight = 0.5f;
			GameObject gameObject3 = new GameObject("NotifText");
			gameObject3.transform.SetParent(gameObject.transform, worldPositionStays: false);
			textMeshProUGUI_0 = gameObject3.AddComponent<TextMeshProUGUI>();
			TextMeshProUGUI textMeshProUGUI3 = textMeshProUGUI_0;
			float fontSize = 24f;
			TMP_Text tMP_Text = textMeshProUGUI3;
			tMP_Text.fontSize = fontSize;
			tMP_Text = textMeshProUGUI_0;
			tMP_Text.alignment = TextAlignmentOptions.BottomLeft;
			tMP_Text = textMeshProUGUI_0;
			tMP_Text.overflowMode = TextOverflowModes.Overflow;
			tMP_Text = textMeshProUGUI_0;
			tMP_Text.richText = true;
			tMP_Text = textMeshProUGUI_0;
			RectTransform rectTransform2 = tMP_Text.rectTransform;
			rectTransform2.anchorMin = new Vector2(0f, 0f);
			rectTransform2.anchorMax = new Vector2(0f, 0f);
			rectTransform2.pivot = new Vector2(0f, 0f);
			rectTransform2.sizeDelta = new Vector2(600f, 300f);
			rectTransform2.anchoredPosition = new Vector2(20f, 20f);
		}
	}

	public static void Show(string string_1, float float_2 = -1f)
	{
		float num = float_2;
		string text = string_1;
		UnityEngine.Object obj = notificationManager_0;
		if (obj == null)
		{
			return;
		}
		obj = notificationManager_0.textMeshProUGUI_0;
		if (obj == null)
		{
			return;
		}
		if (!(num >= 0f))
		{
			num = float_0;
		}
		string text2 = text;
		char[] trimChars = new char[2] { '\n', '\r' };
		string text3 = text2;
		text = text3.TrimEnd(trimChars);
		string text4 = string_0;
		string text5 = text;
		text3 = text4;
		MonoBehaviour monoBehaviour;
		if (text3 == text5)
		{
			int_0++;
			TMP_Text tMP_Text = notificationManager_0.textMeshProUGUI_0;
			string text6 = tMP_Text.text;
			string[] separator = new string[1] { Environment.NewLine };
			text3 = text6;
			string[] array = text3.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 0)
			{
				string text7 = array[array.Length - 1];
				string text8 = text7;
				text5 = " <color=#888>(x";
				text3 = text8;
				int num2 = text3.IndexOf(text5, StringComparison.Ordinal);
				if (num2 > 0)
				{
					text7 = text7.Substring(0, num2);
				}
				array[array.Length - 1] =
					$"{text7} <color=#888>(x{int_0 + 1})</color>";
				TextMeshProUGUI textMeshProUGUI = notificationManager_0.textMeshProUGUI_0;
				text5 = string.Join(Environment.NewLine, array);
				tMP_Text = textMeshProUGUI;
				tMP_Text.text = text5;
			}
			if (list_0.Count > 0)
			{
				NotificationManager notificationManager = notificationManager_0;
				Coroutine routine = list_0[0];
				monoBehaviour = notificationManager;
				monoBehaviour.StopCoroutine(routine);
				list_0.RemoveAt(0);
			}
		}
		else
		{
			int_0 = 0;
			text3 = text;
			string_0 = text3;
			TMP_Text tMP_Text = notificationManager_0.textMeshProUGUI_0;
			if (!string.IsNullOrEmpty(tMP_Text.text))
			{
				TextMeshProUGUI textMeshProUGUI2 = notificationManager_0.textMeshProUGUI_0;
				tMP_Text = notificationManager_0.textMeshProUGUI_0;
				string text9 = tMP_Text.text.TrimEnd('\n', '\r');
				text5 = Environment.NewLine;
				text3 = text9;
				text5 = text3 + text5 + text;
				tMP_Text = textMeshProUGUI2;
				tMP_Text.text = text5;
			}
			else
			{
				TextMeshProUGUI textMeshProUGUI3 = notificationManager_0.textMeshProUGUI_0;
				text5 = text;
				tMP_Text = textMeshProUGUI3;
				tMP_Text.text = text5;
			}
		}
		NotificationManager notificationManager2 = notificationManager_0;
		IEnumerator routine2 = notificationManager_0.method_1(num);
		monoBehaviour = notificationManager2;
		Coroutine item = monoBehaviour.StartCoroutine(routine2);
		list_0.Add(item);
	}

	public static void ShowTagged(string string_1, string string_2, float float_2 = -1f)
	{
		Show("<color=#666>[</color><color=#b266ff>" + string_1 + "</color><color=#666>]</color> " + string_2, float_2);
	}

	public static void ShowSuccess(string string_1, float float_2 = -1f)
	{
		Show("<color=#666>[</color><color=#5f5>OK</color><color=#666>]</color> " + string_1, float_2);
	}

	public static void ShowError(string string_1, float float_2 = -1f)
	{
		Show("<color=#666>[</color><color=#f55>ERR</color><color=#666>]</color> " + string_1, float_2);
	}

	public static void ShowPersistent(string string_1, string string_2)
	{
		UnityEngine.Object obj = notificationManager_0;
		if (obj == null)
		{
			return;
		}
		obj = notificationManager_0.textMeshProUGUI_0;
		if (!(obj == null))
		{
			if (!bool_2)
			{
				bool_2 = true;
				ClearAll();
			}
			TextMeshProUGUI textMeshProUGUI = notificationManager_0.textMeshProUGUI_0;
			string text = "<color=#666>[</color><color=#b266ff>" + string_1 + "</color><color=#666>]</color> " + string_2;
			((TMP_Text)textMeshProUGUI).text = text;
		}
	}

	public static void ClearPersistent()
	{
		bool_2 = false;
		UnityEngine.Object obj = notificationManager_0;
		if (obj != null)
		{
			obj = notificationManager_0.textMeshProUGUI_0;
			if (obj != null)
			{
				((TMP_Text)notificationManager_0.textMeshProUGUI_0).text = "";
			}
		}
	}

	public static void ClearAll()
	{
		UnityEngine.Object obj = notificationManager_0;
		if (obj == null)
		{
			return;
		}
		obj = notificationManager_0.textMeshProUGUI_0;
		if (obj == null)
		{
			return;
		}
		((TMP_Text)notificationManager_0.textMeshProUGUI_0).text = "";
		foreach (Coroutine item in list_0)
		{
			if (item != null)
			{
				notificationManager_0.StopCoroutine(item);
			}
		}
		list_0.Clear();
		string_0 = null;
		int_0 = 0;
	}

	private IEnumerator method_1(float float_2)
	{
		return new _003CClearAfterDelay_003Ed__26(0)
		{
			notificationManager_0 = this,
			float_0 = float_2
		};
	}

	private void method_2()
	{
		if (textMeshProUGUI_0 == null)
		{
			return;
		}
		TMP_Text tMP_Text = textMeshProUGUI_0;
		if (string.IsNullOrEmpty(tMP_Text.text))
		{
			return;
		}
		tMP_Text = textMeshProUGUI_0;
		string[] array = tMP_Text.text.Split(new string[1] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
		string text;
		if (array.Length <= 1)
		{
			TextMeshProUGUI textMeshProUGUI = textMeshProUGUI_0;
			text = "";
			tMP_Text = textMeshProUGUI;
			tMP_Text.text = text;
			return;
		}
		string[] array2 = new string[array.Length - 1];
		Array.Copy(array, 1, array2, 0, array.Length - 1);
		TextMeshProUGUI textMeshProUGUI2 = textMeshProUGUI_0;
		text = string.Join(Environment.NewLine, array2);
		tMP_Text = textMeshProUGUI2;
		tMP_Text.text = text;
		if (list_0.Count > 0)
		{
			list_0.RemoveAt(0);
		}
	}

	private void OnDestroy()
	{
		UnityEngine.Object obj = gameObject_1;
		if (obj != null)
		{
			obj = gameObject_1;
			UnityEngine.Object.Destroy(obj);
			return;
		}
		obj = gameObject_0;
		if (obj != null)
		{
			obj = gameObject_0;
			UnityEngine.Object.Destroy(obj);
		}
	}
}
