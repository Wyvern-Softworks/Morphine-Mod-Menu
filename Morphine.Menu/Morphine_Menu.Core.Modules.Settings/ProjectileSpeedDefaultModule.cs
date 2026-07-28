using System;
using System.Collections;
using System.Collections.Generic;
using Morphine_Menu.Core.Attributes;
using Morphine_Menu.Core.Utilities;
using Morphine_Menu.Interface;
using UnityEngine;

namespace Morphine_Menu.Core.Modules.Settings;

[Mod("Projectile Speed: Default", "Settings", "Change projectile speed.", true, 7, ModType.Action, false)]
internal class ProjectileSpeedDefaultModule : MonoBehaviour
{
	private sealed class _003CDelayedDestroy_003Ed__1 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int int_0;

		private WaitForSeconds waitForSeconds_0;

		public ProjectileSpeedDefaultModule class70_0;

		object IEnumerator<object>.Current => waitForSeconds_0;

		object IEnumerator.Current => waitForSeconds_0;

		public _003CDelayedDestroy_003Ed__1(int _003C_003E1__state)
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
			ProjectileSpeedDefaultModule projectileSpeedDefaultModule = class70_0;
			switch (num)
			{
			default:
				return false;
			case 0:
				int_0 = -1;
				waitForSeconds_0 = new WaitForSeconds(0.1f);
				int_0 = 1;
				return true;
			case 1:
				int_0 = -1;
				UnityEngine.Object.Destroy(projectileSpeedDefaultModule);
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

	private void OnEnable()
	{
		GameUtilities.int_2 = (GameUtilities.int_2 + 1) % GameUtilities.string_1.Length;
		BundleManager.SetProjectileSpeedLabel("Projectile Speed: " + GameUtilities.string_1[GameUtilities.int_2]);
		ModConfiguration.SaveIfEnabled();
		StartCoroutine(method_0());
	}

	private IEnumerator method_0()
	{
		return new _003CDelayedDestroy_003Ed__1(0)
		{
			class70_0 = this
		};
	}
}
