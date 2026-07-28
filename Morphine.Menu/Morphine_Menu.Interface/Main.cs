using System;
using System.Collections;
using System.Collections.Generic;
using BepInEx;
using GorillaLocomotion;
using Morphine_Menu.Core.Input;
using Morphine_Menu.Core.Modules.Safety;
using Morphine_Menu.Core.Modules.Settings;
using Morphine_Menu.Core.Modules.Visuals;
using Morphine_Menu.Core.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR;

namespace Morphine_Menu.Interface;

internal class Main : MonoBehaviour
{
	private sealed class _003CInitializeImmediate_003Ed__13 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int int_0;

		private object object_0;

		public Main main_0;

		object IEnumerator<object>.Current => object_0;

		object IEnumerator.Current => object_0;

		public _003CInitializeImmediate_003Ed__13(int _003C_003E1__state)
		{
			int_0 = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
			int_0 = -2;
		}

		private bool MoveNext()
		{
			_003CInitializeImmediate_003Ed__13 _003CInitializeImmediate_003Ed__14 = this;
			int num = _003CInitializeImmediate_003Ed__14.int_0;
			_003CInitializeImmediate_003Ed__14 = this;
			Main main = _003CInitializeImmediate_003Ed__14.main_0;
			UnityEngine.Object obj;
			int num2;
			_003CInitializeImmediate_003Ed__13 _003CInitializeImmediate_003Ed__15;
			switch (num)
			{
			default:
				return false;
			case 0:
				num2 = -1;
				_003CInitializeImmediate_003Ed__15 = this;
				_003CInitializeImmediate_003Ed__15.int_0 = num2;
				goto IL_0073;
			case 1:
				num2 = -1;
				_003CInitializeImmediate_003Ed__15 = this;
				_003CInitializeImmediate_003Ed__15.int_0 = num2;
				goto IL_0073;
			case 2:
				num2 = -1;
				_003CInitializeImmediate_003Ed__15 = this;
				_003CInitializeImmediate_003Ed__15.int_0 = num2;
				goto IL_00c1;
			case 3:
				num2 = -1;
				_003CInitializeImmediate_003Ed__15 = this;
				_003CInitializeImmediate_003Ed__15.int_0 = num2;
				goto IL_010f;
			case 4:
				{
					num2 = -1;
					_003CInitializeImmediate_003Ed__15 = this;
					_003CInitializeImmediate_003Ed__15.int_0 = num2;
					bool flag = !XRSettings.isDeviceActive;
					main.bool_0 = false;
					main.bool_1 = flag;
					BundleManager.SetVrMenuVisible(bool_49: false);
					BundleManager.SetDesktopMenuVisible(flag);
					main.bool_5 = true;
					try
					{
						Type typeFromHandle = typeof(AdminTags);
						obj = ModManager.Instance;
						if (obj != null)
						{
							Component component = ModManager.Instance;
							obj = component.gameObject.GetComponent(typeFromHandle);
							if (obj == null)
							{
								component = ModManager.Instance;
								component.gameObject.AddComponent(typeFromHandle);
							}
						}
					}
					catch
					{
					}
					try
					{
						Type typeFromHandle2 = typeof(AntiAdminModule);
						obj = ModManager.Instance;
						if (obj != null)
						{
							Component component = ModManager.Instance;
							obj = component.gameObject.GetComponent(typeFromHandle2);
							if (obj == null)
							{
								component = ModManager.Instance;
								component.gameObject.AddComponent(typeFromHandle2);
							}
						}
					}
					catch
					{
					}
					return false;
				}
				IL_00c1:
				obj = GTPlayer.Instance;
				if (obj == null)
				{
					_003CInitializeImmediate_003Ed__15 = this;
					_003CInitializeImmediate_003Ed__15.object_0 = null;
					num2 = 2;
					_003CInitializeImmediate_003Ed__15 = this;
					_003CInitializeImmediate_003Ed__15.int_0 = num2;
					return true;
				}
				goto IL_010f;
				IL_0073:
				obj = GorillaTagger.Instance;
				if (obj == null)
				{
					_003CInitializeImmediate_003Ed__15 = this;
					_003CInitializeImmediate_003Ed__15.object_0 = null;
					num2 = 1;
					_003CInitializeImmediate_003Ed__15 = this;
					_003CInitializeImmediate_003Ed__15.int_0 = num2;
					return true;
				}
				goto IL_00c1;
				IL_010f:
				obj = GorillaTagger.Instance.offlineVRRig;
				if (obj == null)
				{
					_003CInitializeImmediate_003Ed__15 = this;
					_003CInitializeImmediate_003Ed__15.object_0 = null;
					num2 = 3;
					_003CInitializeImmediate_003Ed__15 = this;
					_003CInitializeImmediate_003Ed__15.int_0 = num2;
					return true;
				}
				try
				{
					BundleManager.Initialize();
				}
				catch
				{
				}
				_003CInitializeImmediate_003Ed__15 = this;
				_003CInitializeImmediate_003Ed__15.object_0 = null;
				num2 = 4;
				_003CInitializeImmediate_003Ed__15 = this;
				_003CInitializeImmediate_003Ed__15.int_0 = num2;
				return true;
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

	private bool bool_0;

	private bool bool_1;

	private bool bool_3;

	private bool bool_4;

	private Vector2 vector2_0;

	private bool bool_5;

	internal static GameObject gameObject_0;

	private static float float_0;

	private static float float_1;

	private static Main main_0;

	private void UpdateDesktopDrag()
	{
		Vector2 vector = default(Vector2);
		RectTransform rectTransform_ = BundleManager.rectTransform_1;
		if (!(rectTransform_ == null))
		{
			vector = new Vector2(UnityInput.Current.mousePosition.x, UnityInput.Current.mousePosition.y);
			if (UnityInput.Current.GetMouseButtonDown(0) && ContainsScreenPoint(rectTransform_, vector) && !IsPointerOverButton(vector))
			{
				bool_4 = true;
				vector2_0 = vector;
			}
			if (UnityInput.Current.GetMouseButtonUp(0))
			{
				bool_4 = false;
			}
			if (bool_4 && UnityInput.Current.GetMouseButton(0))
			{
				Vector2 vector2 = vector - vector2_0;
				rectTransform_.anchoredPosition += vector2;
				vector2_0 = vector;
			}
		}
	}

	private void EnsureVrPointer()
	{
		UnityEngine.Object obj = gameObject_0;
		if (!(obj != null))
		{
			gameObject_0 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			obj = gameObject_0.GetComponent<Rigidbody>();
			UnityEngine.Object.Destroy(obj);
			((Collider)gameObject_0.GetComponent<SphereCollider>()).isTrigger = true;
			gameObject_0.GetComponent<Renderer>().material.color = Color.white;
			gameObject_0.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
			if (MenuHandRightModule.bool_0)
			{
				gameObject_0.transform.parent = GorillaTagger.Instance.rightHandTransform;
			}
			else
			{
				gameObject_0.transform.parent = GorillaTagger.Instance.leftHandTransform;
			}
			gameObject_0.transform.localPosition = new Vector3(0f, -0.1f, 0f);
		}
	}

	public static bool IsMenuOnRightHand()
	{
		return MenuHandRightModule.bool_0;
	}

	private void UpdateDesktopMenu()
	{
		if (!(BundleManager.gameObject_1 == null))
		{
			if (InputManager.Instance.IsPressed(LogicalInput.RightSecondaryButton) && !bool_3)
			{
				bool_1 = !bool_1;
				BundleManager.SetDesktopMenuVisible(bool_1);
			}
			bool flag = default(bool);
			bool_3 = flag;
			if (bool_1 && BundleManager.gameObject_1.activeSelf)
			{
				UpdateDesktopDrag();
			}
			else
			{
				bool_4 = false;
			}
		}
	}

	private void PositionVrMenu()
	{
		if (!(BundleManager.gameObject_0 == null))
		{
			if (MenuHandRightModule.bool_0)
			{
				Transform leftHandTransform = GorillaTagger.Instance.leftHandTransform;
				Vector3 vector = leftHandTransform.right * 0.08f + leftHandTransform.forward * 0.1f;
				Transform obj = BundleManager.gameObject_0.transform;
				Vector3 position = leftHandTransform.position;
				Vector3 vector2 = vector;
				Vector3 vector3 = position;
				obj.position = vector3 + vector2;
				BundleManager.gameObject_0.transform.rotation = leftHandTransform.rotation * Quaternion.Euler(0f, -90f, -90f);
			}
			else
			{
				Transform rightHandTransform = GorillaTagger.Instance.rightHandTransform;
				Vector3 vector4 = rightHandTransform.right * -0.08f + rightHandTransform.forward * 0.1f;
				Transform obj2 = BundleManager.gameObject_0.transform;
				Vector3 position2 = rightHandTransform.position;
				Vector3 vector2 = vector4;
				Vector3 vector3 = position2;
				obj2.position = vector3 + vector2;
				BundleManager.gameObject_0.transform.rotation = rightHandTransform.rotation * Quaternion.Euler(0f, 90f, 90f);
			}
		}
	}

	private bool IsPointerOverButton(Vector2 vector2_2)
	{
		UnityEngine.Object obj = EventSystem.current;
		if (obj == null)
		{
			return false;
		}
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = vector2_2;
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		for (int i = 0; i < list.Count; i++)
		{
			obj = list[i].gameObject.GetComponent<Button>();
			if (obj != null)
			{
				return true;
			}
		}
		return false;
	}

	private void Start()
	{
		main_0 = this;
		StartCoroutine(InitializeImmediate());
	}

	private IEnumerator InitializeImmediate()
	{
		return new _003CInitializeImmediate_003Ed__13(0)
		{
			main_0 = this
		};
	}

	private bool ContainsScreenPoint(RectTransform rectTransform_0, Vector2 vector2_2)
	{
		UnityEngine.Object obj = rectTransform_0;
		if (obj == null)
		{
			return false;
		}
		Canvas component = BundleManager.gameObject_1.GetComponent<Canvas>();
		Camera cam = null;
		obj = component;
		if (obj != null && component.renderMode != RenderMode.ScreenSpaceOverlay)
		{
			cam = component.worldCamera;
		}
		return RectTransformUtility.RectangleContainsScreenPoint(rectTransform_0, vector2_2, cam);
	}

	private void UpdateVrMenu()
	{
		if (BundleManager.gameObject_0 == null)
		{
			return;
		}
		bool flag;
		try
		{
			flag = (MenuHandRightModule.bool_0 ? ControllerInputPoller.instance.leftControllerPrimaryButton : ControllerInputPoller.instance.rightControllerPrimaryButton);
		}
		catch (Exception)
		{
			return;
		}
		if (flag)
		{
			if (!bool_0)
			{
				bool_0 = true;
				BundleManager.SetVrMenuVisible(bool_49: true);
				EnsureVrPointer();
				PositionVrMenu();
				BundleManager.PositionVrPointer();
			}
			else
			{
				PositionVrMenu();
				BundleManager.PositionVrPointer();
			}
		}
		else if (bool_0)
		{
			bool_0 = false;
			BundleManager.SetVrMenuVisible(bool_49: false);
			DestroyVrPointer();
		}
	}

	private void DestroyVrPointer()
	{
		UnityEngine.Object obj = gameObject_0;
		if (obj != null)
		{
			obj = gameObject_0;
			UnityEngine.Object.Destroy(obj);
			gameObject_0 = null;
		}
	}

	public static void HideVrMenu()
	{
		UnityEngine.Object obj = gameObject_0;
		if (obj != null)
		{
			obj = gameObject_0;
			UnityEngine.Object.Destroy(obj);
			gameObject_0 = null;
		}
		obj = main_0;
		if (obj != null)
		{
			main_0.bool_0 = false;
			BundleManager.SetVrMenuVisible(bool_49: false);
		}
	}

	private void OnDestroy()
	{
		DestroyVrPointer();
	}

	public void Update()
	{
		Main main = this;
		if (!main.bool_5)
		{
			return;
		}
		BundleManager.ResetLeaveButtonHighlight();
		BundleManager.UpdateRainbowTheme();
		BundleManager.UpdateRainbowPlatformColor();
		GunUtilities.UpdateRainbowColors();
		if (!(Time.time <= float_0 + 15f))
		{
			float_0 = Time.time;
		}
		if (!(Time.time <= float_1 + 45f))
		{
			float_1 = Time.time;
		}
		main = this;
		main.UpdateVrMenu();
		main = this;
		main.UpdateDesktopMenu();
	}

	public static GameObject GetVrPointer()
	{
		return gameObject_0;
	}
}
