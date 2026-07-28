using System;
using System.Collections;
using System.Collections.Generic;
using Morphine_Menu.Core.Attributes;
using Photon.Pun;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Room;

[Mod("Anti AFK", "Room", "Prevents AFK kick.", false, 5, ModType.Toggle, false)]
internal class AntiAFKModule : MonoBehaviour
{
	private sealed class _003CNudge_003Ed__3 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int int_0;

		private WaitForSeconds waitForSeconds_0;

		public AntiAFKModule class80_0;

		private Transform transform_0;

		private Vector3 vector3_0;

		object IEnumerator<object>.Current => waitForSeconds_0;

		object IEnumerator.Current => waitForSeconds_0;

		public _003CNudge_003Ed__3(int _003C_003E1__state)
		{
			int_0 = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
			transform_0 = null;
			int_0 = -2;
		}

		private bool MoveNext()
		{
			int num = int_0;
			AntiAFKModule antiAFKModule = class80_0;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				int_0 = -1;
				transform_0 = ((Component)GorillaTagger.Instance.offlineVRRig).transform;
				vector3_0 = transform_0.position;
				VRRig offlineVRRig2 = GorillaTagger.Instance.offlineVRRig;
				bool enabled = false;
				Behaviour behaviour = offlineVRRig2;
				behaviour.enabled = enabled;
				transform_0.position = vector3_0 + new Vector3(0f, -0.05f, 0f);
				waitForSeconds_0 = new WaitForSeconds(0.2f);
				int_0 = 1;
				return true;
			}
			case 1:
			{
				int_0 = -1;
				transform_0.position = vector3_0;
				VRRig offlineVRRig = GorillaTagger.Instance.offlineVRRig;
				bool enabled = true;
				Behaviour behaviour = offlineVRRig;
				behaviour.enabled = enabled;
				antiAFKModule.coroutine_0 = null;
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
			throw new NotSupportedException();
		}
	}

	private float float_0;

	private Coroutine coroutine_0;

	private void Update()
	{
		if (!PhotonNetwork.InRoom || Time.time <= float_0 + 30f || coroutine_0 != null)
		{
			return;
		}
		float_0 = Time.time;
		UnityEngine.Object obj = GorillaTagger.Instance;
		if (obj != null)
		{
			obj = GorillaTagger.Instance.offlineVRRig;
			if (obj != null)
			{
				GorillaTagger instance = GorillaTagger.Instance;
				IEnumerator routine = method_0();
				coroutine_0 = ((MonoBehaviour)instance).StartCoroutine(routine);
			}
		}
	}

	private IEnumerator method_0()
	{
		return new _003CNudge_003Ed__3(0)
		{
			class80_0 = this
		};
	}

	private void OnDisable()
	{
		if (coroutine_0 != null)
		{
			GorillaTagger instance = GorillaTagger.Instance;
			Coroutine routine = coroutine_0;
			((MonoBehaviour)instance).StopCoroutine(routine);
			coroutine_0 = null;
		}
	}

	private void OnDestroy()
	{
		if (coroutine_0 != null)
		{
			GorillaTagger instance = GorillaTagger.Instance;
			Coroutine routine = coroutine_0;
			((MonoBehaviour)instance).StopCoroutine(routine);
			coroutine_0 = null;
		}
	}
}
