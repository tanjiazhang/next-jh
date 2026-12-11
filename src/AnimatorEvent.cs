using System.Collections;
using SweetPotato;
using UnityEngine;

public class AnimatorEvent : MonoBehaviour
{
	public UnitController m_UnitController;

	public bool isRepeart;

	private void PraseEvent(string eventName)
	{
	}

	public void Foot_left()
	{
		if (!isRepeart)
		{
			EffectManager.Instance.PlayEffect(m_UnitController, "sfx_main_hero_lingbo_san_lianyi", base.transform.Find("Root/Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 L Thigh/Bip001 L Calf/Bip001 L Foot/Bip001 L Toe0/Foot_Left").gameObject, follow: true);
		}
	}

	public void Foot_right()
	{
		if (!isRepeart)
		{
			EffectManager.Instance.PlayEffect(m_UnitController, "sfx_main_hero_lingbo_san_lianyi", base.transform.Find("Root/Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 R Thigh/Bip001 R Calf/Bip001 R Foot/Bip001 R Toe0/Foot_Right").gameObject, follow: true);
		}
	}

	public void OnAudioPlayEvent(string stringParam)
	{
		if (isRepeart || m_UnitController == null || string.IsNullOrEmpty(stringParam))
		{
			return;
		}
		string[] array = stringParam.Split("|");
		if (array.Length < 2)
		{
			return;
		}
		switch (array[0])
		{
		case "random":
			AudioController.PlayBtn(array[Random.Range(1, array.Length)], mbOverlap: true);
			break;
		case "play":
			AudioController.PlayBtn(array[1]);
			break;
		case "stop":
			AudioController.Stop(array[1]);
			break;
		case "effect":
		{
			string text = array[1];
			if ((!(m_UnitController.m_AnimationComponent.GetCurAnim() != "idle") || !(text == "sfx_main_hero_shanzi_1")) && !EffectManager.Instance.FindEffect(text) && base.gameObject.name.Contains("body"))
			{
				EffectManager.Instance.PlayEffect(m_UnitController, text, m_UnitController.gameObject, follow: true);
			}
			break;
		}
		}
	}

	public void EnableCombo()
	{
		if (!isRepeart && m_UnitController is PlayerController playerController)
		{
			playerController.m_CanCombo = true;
		}
	}

	public void DisableCombo()
	{
		if (!isRepeart && m_UnitController is PlayerController playerController)
		{
			playerController.m_CanCombo = false;
		}
	}

	public void NotifyImpulseSource()
	{
		_ = isRepeart;
	}

	public void ChangeAfterImageMat(string matPath)
	{
		if (!isRepeart)
		{
			m_UnitController.m_AfterImageEffectsComponent.SetNpcLoadMat(matPath);
		}
	}

	public void OpenAfterImage()
	{
		if (!isRepeart && m_UnitController != null && m_UnitController.m_AfterImageEffectsComponent != null)
		{
			m_UnitController.m_AfterImageEffectsComponent.OpenAfterImage = true;
		}
	}

	public void CloseAfterImage()
	{
		if (!isRepeart && m_UnitController != null && m_UnitController.m_AfterImageEffectsComponent != null)
		{
			m_UnitController.m_AfterImageEffectsComponent.OpenAfterImage = false;
		}
	}

	public void OnceAfterImage()
	{
		if (!isRepeart)
		{
			StartCoroutine(OnceAfterImageIE());
		}
	}

	private IEnumerator OnceAfterImageIE()
	{
		if (m_UnitController != null && m_UnitController.m_AfterImageEffectsComponent != null)
		{
			m_UnitController.m_AfterImageEffectsComponent.CreateAfterImage(force: true, 0.5f);
		}
		yield return null;
	}
}
