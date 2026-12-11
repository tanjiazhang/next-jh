using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FishAndPlantView : Form
{
	[Header("共有")]
	public Button btnCloseView;

	public ActionExecuter actionExecuter;

	public ShowResultView resultView;

	[Header("钓鱼")]
	public FishArtistry fish;

	[Header("种植")]
	public PlantActivity plant;

	public TextMeshProUGUI[] txts;

	private uint weaponId;

	protected override void OnEnable()
	{
		base.OnEnable();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Fish);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Fish);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_FISH_PLANT_VIEW;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		AudioController.PlayBtn("system_diaoyukai");
		WorldManager.Instance.m_TouchInput.moveEnable = false;
		fish.Show(isShow: false);
		plant.Show(isShow: false);
		_ = string.Empty;
		switch (Singleton<ArtistrySystem>.Instance.ArtType)
		{
		case ArtistryType.Fish:
			_ = LocalString.YuEr;
			fish.Show();
			break;
		case ArtistryType.Plant:
			_ = LocalString.ZhongZi;
			plant.Show();
			break;
		}
		AddEvent();
		OnActicityStartToReset();
		resultView.CloseView();
		btnCloseView.onClick.AddListener(delegate
		{
			Form.SafeClose(GetFormType());
		});
		weaponId = PlayerController.Instance.m_MeshComponent.GetWeapon();
	}

	public void RevertWeapon()
	{
		switch (PlayerController.Instance.m_PlayerEntity.m_SpellManager.curTaoluType)
		{
		case TAOLU_TYPE.TAOLU_QIANG:
			PlayerController.Instance.m_MeshComponent.LoadWeapon(weaponId, "ChangBingWuQi_bone001");
			break;
		case TAOLU_TYPE.TAOLU_JIAN:
		case TAOLU_TYPE.TAOLU_DAO:
			PlayerController.Instance.m_MeshComponent.LoadWeapon(weaponId, "DuanbingWuQi");
			break;
		case TAOLU_TYPE.TAOLU_QUAN:
			PlayerController.Instance.m_MeshComponent.LoadWeapon(weaponId, "root");
			break;
		default:
			PlayerController.Instance.m_MeshComponent.LoadWeapon(weaponId);
			break;
		}
	}

	protected override void OnClose()
	{
		RevertWeapon();
		base.OnClose();
		AudioController.PlayBtn("system_diaoyukai");
		AddEvent(add: false);
		WorldManager.Instance.m_TouchInput.moveEnable = true;
		CommonTipView.Instance?.CloseAllTips();
	}

	private void AddEvent(bool add = true)
	{
		if (add)
		{
			switch (Singleton<ArtistrySystem>.Instance.ArtType)
			{
			case ArtistryType.Fish:
			{
				FishArtistry fishArtistry = fish;
				fishArtistry.onFishStart = (Action)Delegate.Combine(fishArtistry.onFishStart, new Action(OnActicityStartToReset));
				FishArtistry fishArtistry2 = fish;
				fishArtistry2.onFishComplete = (Action<List<UIItemData>>)Delegate.Combine(fishArtistry2.onFishComplete, new Action<List<UIItemData>>(resultView.ShowResult));
				FishArtistry fishArtistry3 = fish;
				fishArtistry3.onFishComplete = (Action<List<UIItemData>>)Delegate.Combine(fishArtistry3.onFishComplete, new Action<List<UIItemData>>(ConsumeBaitOrSeed));
				FishArtistry fishArtistry4 = fish;
				fishArtistry4.onFishStateChangeToSlider = (Action<float>)Delegate.Combine(fishArtistry4.onFishStateChangeToSlider, new Action<float>(UpdateSliderState));
				FishArtistry fishArtistry5 = fish;
				fishArtistry5.onCloseView = (Action)Delegate.Combine(fishArtistry5.onCloseView, new Action(CloseView));
				actionExecuter.PrintStateContent(LocalString.fishing);
				break;
			}
			case ArtistryType.Plant:
				actionExecuter.PrintStateContent(LocalString.planting);
				break;
			}
		}
		else
		{
			ArtistryType artType = Singleton<ArtistrySystem>.Instance.ArtType;
			if (artType != ArtistryType.Fish)
			{
				_ = 65;
				return;
			}
			FishArtistry fishArtistry6 = fish;
			fishArtistry6.onFishStart = (Action)Delegate.Remove(fishArtistry6.onFishStart, new Action(OnActicityStartToReset));
			FishArtistry fishArtistry7 = fish;
			fishArtistry7.onFishComplete = (Action<List<UIItemData>>)Delegate.Remove(fishArtistry7.onFishComplete, new Action<List<UIItemData>>(resultView.ShowResult));
			FishArtistry fishArtistry8 = fish;
			fishArtistry8.onFishComplete = (Action<List<UIItemData>>)Delegate.Remove(fishArtistry8.onFishComplete, new Action<List<UIItemData>>(ConsumeBaitOrSeed));
			FishArtistry fishArtistry9 = fish;
			fishArtistry9.onFishStateChangeToSlider = (Action<float>)Delegate.Remove(fishArtistry9.onFishStateChangeToSlider, new Action<float>(UpdateSliderState));
			FishArtistry fishArtistry10 = fish;
			fishArtistry10.onCloseView = (Action)Delegate.Remove(fishArtistry10.onCloseView, new Action(CloseView));
		}
	}

	private void CloseView()
	{
		SafeClose();
	}

	protected override void Update()
	{
		base.Update();
		ShowKeyOrRein(!WorldManager.Instance.IsShouBing());
	}

	private void ShowKeyOrRein(bool isKey = true)
	{
		for (int i = 0; i < txts.Length; i++)
		{
			if (isKey)
			{
				txts[i].SetLocalText(txts[i].text.Replace(LocalString.x, LocalString.space));
			}
			else
			{
				txts[i].SetLocalText(txts[i].text.Replace(LocalString.space, LocalString.x));
			}
		}
	}

	private void UpdateSliderState(float tValue)
	{
		actionExecuter.UpdateSldValue(1f - tValue);
	}

	private void ConsumeBaitOrSeed(List<UIItemData> itemData)
	{
		MonoSingleton<PropSlotUIKit>.Instance.DeductItems(fish.baitsCount);
		UpdateSliderState(0f);
		actionExecuter.SetActive(fish.IsFishing);
	}

	private void OnActicityStartToReset()
	{
		UpdateSliderState(0f);
		ArtistryType artType = Singleton<ArtistrySystem>.Instance.ArtType;
		if (artType != ArtistryType.Fish)
		{
			_ = 65;
		}
		else
		{
			actionExecuter.SetActive(fish.IsFishing);
		}
	}

	public void SetDataOnOpen(ArtistryType type, long fishPoint)
	{
		fish.FishPoint = fishPoint;
		FishArtistry.Instance?.OnLootItemShow();
	}

	public void OnClickClose()
	{
		if (!SafeClose())
		{
			Close();
		}
	}
}
