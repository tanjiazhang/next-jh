using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoleBagItemSlot : MonoBehaviour
{
	public GameObject newAddGO;

	public GameObject equipGO;

	public Image qualityImg;

	public Image iconImg;

	public Image typeImg;

	public RectTransform namebg;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI amountText;

	public TextMeshProUGUI price;

	public Image jiaoyidaoju;

	public Image gouxuan;

	public TextMeshProUGUI m_YiXueXiText;

	public Transform m_YiXueXiBg;

	public TextMeshProUGUI m_CDText;

	public Image bg_level;

	public TextMeshProUGUI txt_level;

	public Image cdbg;

	public Image cdmask;

	public List<Sprite> m_GouXuanSprite;

	private Selectable m_Selectable;

	private Item item;

	private float cd;

	private float totaltime;

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private bool OnMPEvent(MPEventArgs args)
	{
		Refresh();
		return true;
	}

	public void Init(RectTransform root)
	{
		qualityImg = root.GetChildComponentRecursively<Image>("quality");
		iconImg = root.GetChildComponentRecursively<Image>("icon");
		nameText = root.GetChildComponentRecursively<TextMeshProUGUI>("name");
		namebg = root.GetChildComponentRecursively<RectTransform>("nameBg");
		typeImg = root.GetChildComponentRecursively<Image>("type");
		amountText = root.GetChildComponentRecursively<TextMeshProUGUI>("amount");
		equipGO = root.FindChildGameObjectRecursively("equip");
		newAddGO = root.FindChildGameObjectRecursively("newadd");
		m_YiXueXiText = root.GetChildComponentRecursively<TextMeshProUGUI>("YiXueXiText");
		m_YiXueXiBg = root.GetChildComponentRecursively<Transform>("YiXueXiBg");
		m_CDText = root.GetChildComponentRecursively<TextMeshProUGUI>("CDText");
		bg_level = root.GetChildComponentRecursively<Image>("bg_level");
		txt_level = root.GetChildComponentRecursively<TextMeshProUGUI>("txt_level");
		cdbg = root.GetChildComponentRecursively<Image>("cdbg");
		cdmask = root.GetChildComponentRecursively<Image>("cdmask");
		gouxuan = root.GetChildComponentRecursively<Image>("gouxuan");
		m_Selectable = root.GetOrAddComponent<Selectable>();
		Navigation navigation = m_Selectable.navigation;
		navigation.mode = Navigation.Mode.None;
		m_Selectable.navigation = navigation;
	}

	public void UpdateFromModel(RoleBagItemListModel model)
	{
		Item item = (this.item = model.m_Item);
		if (item == null)
		{
			qualityImg.SetActivate(active: false);
			iconImg.SetActivate(active: false);
			nameText.SetActivate(active: false);
			typeImg.SetActivate(active: false);
			amountText.SetActivate(active: false);
			equipGO.SetActivate(active: false);
			newAddGO.SetActivate(active: false);
			m_YiXueXiText.SetActivate(active: false);
			m_YiXueXiBg.SetActivate(active: false);
			m_CDText.SetActivate(active: false);
			bg_level.SetActivate(active: false);
			txt_level.SetActivate(active: false);
			namebg.SetActivate(active: false);
			cdbg.SetActivate(active: false);
			m_Selectable.interactable = false;
			gouxuan.SetActivate(active: false);
			return;
		}
		qualityImg.SetActivate(active: true);
		iconImg.SetActivate(active: true);
		nameText.SetActivate(active: true);
		amountText.SetActivate(!item.isIllustratedHandbook);
		m_YiXueXiText.SetActivate(active: true);
		namebg.SetActivate(active: true);
		m_Selectable.interactable = true;
		newAddGO.SetActivate(model.m_Item.isNewAdd);
		gouxuan.SetActivate(model.m_PiLiang);
		if (m_GouXuanSprite != null && gouxuan != null && m_GouXuanSprite.Count > 1)
		{
			gouxuan.sprite = m_GouXuanSprite[model.Selected ? 1 : 0];
		}
		qualityImg.sprite = RoleBagItemListHolder.GetIconByQua(item.m_Quality);
		iconImg.sprite = item.Icon_NOS();
		typeImg.SetActivate(active: true);
		if (item.IsEquip_NOS)
		{
			typeImg.sprite = item.WeaponTypeIcon_NOS();
		}
		else
		{
			typeImg.sprite = item.ItemTypeIcon_NOS();
		}
		if (string.IsNullOrEmpty(item.LevelDes_NOSNew))
		{
			bg_level.SetActivate(active: false);
			txt_level.SetActivate(active: false);
		}
		else
		{
			bg_level.SetActivate(active: true);
			txt_level.SetActivate(active: true);
			txt_level.SetLocalText(item.LevelDes_NOSNew);
		}
		string name_NOS = item.Name_NOS;
		nameText.SetLocalText(name_NOS);
		LayoutRebuilder.ForceRebuildLayoutImmediate(namebg);
		amountText.SetLocalText(item.Amount_NOS.ToString());
		equipGO.SetActivate(item.IsEquiped_NOS || MonoSingleton<ShotcutExecuter>.Instance.CheckIsEquped(item.m_pProtoId));
		m_YiXueXiText.SetLocalText("");
		m_YiXueXiBg.SetActivate(active: false);
		if ((item.Proto_NOS().type == 4 && item.Proto_NOS().subType == 7) || (item.Proto_NOS().type == 4 && item.Proto_NOS().subType == 21) || (item.Proto_NOS().type == 4 && item.Proto_NOS().subType == 8))
		{
			if (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc && LearnViewNew.Instance.npcEntity != null)
			{
				if (LearnViewNew.Instance.npcEntity.GetNpcUsedItemCount() != null && LearnViewNew.Instance.npcEntity.GetNpcUsedItemCount().ContainsKey(item.m_pProtoId))
				{
					m_YiXueXiText.SetLocalText(LocalString.learnt5);
					m_YiXueXiBg.SetActivate(active: true);
				}
			}
			else if (WorldManager.Instance.m_PlayerEntity.m_PlayerUsedItemCount.ContainsKey(item.m_pProtoId))
			{
				m_YiXueXiText.SetLocalText(LocalString.learnt5);
				m_YiXueXiBg.SetActivate(active: true);
			}
		}
		else if (item.Proto_NOS().type == 4 && item.Proto_NOS().subType == 15)
		{
			if (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc && LearnViewNew.Instance.npcEntity != null && LearnViewNew.Instance.npcEntity.m_MiJiMgr != null)
			{
				if (LearnViewNew.Instance.npcEntity.m_MiJiMgr.HaveMiJi(item.m_pProtoId))
				{
					m_YiXueXiText.SetLocalText(LocalString.learnt5);
					m_YiXueXiBg.SetActivate(active: true);
				}
			}
			else if (WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.HaveMiJi(item.m_pProtoId))
			{
				m_YiXueXiText.SetLocalText(LocalString.learnt5);
				m_YiXueXiBg.SetActivate(active: true);
			}
		}
		else if (item.Proto_NOS().type == 4 && item.Proto_NOS().subType == 20)
		{
			int.TryParse(this.item.Proto_NOS().miscvalue1, out var result);
			if (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc && LearnViewNew.Instance.npcEntity != null && LearnViewNew.Instance.npcEntity.m_SpellManager != null)
			{
				if (LearnViewNew.Instance.npcEntity.m_SpellManager.IsLearntSpell(result))
				{
					m_YiXueXiText.SetLocalText(LocalString.learnt5);
					m_YiXueXiBg.SetActivate(active: true);
				}
			}
			else if (WorldManager.Instance.m_PlayerEntity.m_SpellManager.IsLearntSpell(result))
			{
				m_YiXueXiText.SetLocalText(LocalString.learnt5);
				m_YiXueXiBg.SetActivate(active: true);
			}
		}
		if (Tools.IsStrAvailable(item.Proto_NOS().miscvalue2) && (long)item.Proto_NOS().type == 4 && (long)item.Proto_NOS().subType == 17)
		{
			PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
			int num = int.Parse(item.Proto_NOS().miscvalue2);
			if (playerEntity.GetMystiques() != null && playerEntity.GetMystiques().Contains(num))
			{
				m_YiXueXiText.SetLocalText(LocalString.learnt5);
				m_YiXueXiBg.SetActivate(active: true);
			}
		}
		RefreshCd();
		Refresh();
	}

	private void Update()
	{
		RefreshCd();
	}

	private void RefreshCd()
	{
		if (item == null)
		{
			return;
		}
		AttriType useAttryType = item.GetUseAttryType();
		totaltime = item.GetItemUseCD();
		switch (useAttryType)
		{
		case AttriType.FieldHp:
			if (PlayerController.Instance.m_PlayerEntity.hpUseCD > 0f)
			{
				cd = PlayerController.Instance.m_PlayerEntity.hpUseCD;
				cdbg.SetActivate(active: true);
				m_CDText.SetActivate(active: true);
				m_YiXueXiBg.SetActivate(active: true);
				m_CDText.SetLocalText(LocalString.incd2, GetCdString(cd));
				if (cdmask != null)
				{
					cdmask.fillAmount = cd / totaltime;
				}
			}
			else
			{
				m_YiXueXiBg.SetActivate(active: false);
				m_CDText.SetActivate(active: false);
				cdbg.SetActivate(active: false);
			}
			return;
		case AttriType.FieldMp:
			if (PlayerController.Instance.m_PlayerEntity.mpUseCD > 0f)
			{
				cd = PlayerController.Instance.m_PlayerEntity.mpUseCD;
				cdbg.SetActivate(active: true);
				m_CDText.SetActivate(active: true);
				m_YiXueXiBg.SetActivate(active: true);
				m_CDText.SetLocalText(LocalString.incd2, GetCdString(cd));
				if (cdmask != null)
				{
					cdmask.fillAmount = cd / totaltime;
				}
			}
			else
			{
				m_YiXueXiBg.SetActivate(active: false);
				m_CDText.SetActivate(active: false);
				cdbg.SetActivate(active: false);
			}
			return;
		case AttriType.FieldQingGong:
			if (PlayerController.Instance.m_PlayerEntity.qinggongUseCD > 0f)
			{
				cd = PlayerController.Instance.m_PlayerEntity.qinggongUseCD;
				cdbg.SetActivate(active: true);
				m_CDText.SetActivate(active: true);
				m_YiXueXiBg.SetActivate(active: true);
				m_CDText.SetLocalText(LocalString.incd2, GetCdString(cd));
				if (cdmask != null)
				{
					cdmask.fillAmount = cd / totaltime;
				}
			}
			else
			{
				m_YiXueXiBg.SetActivate(active: false);
				m_CDText.SetActivate(active: false);
				cdbg.SetActivate(active: false);
			}
			return;
		}
		if (item.GetItemPro().subType == 11)
		{
			if (PlayerController.Instance.m_PlayerEntity.anqiUseCD > 0f)
			{
				cd = PlayerController.Instance.m_PlayerEntity.anqiUseCD;
				cdbg.SetActivate(active: true);
				m_CDText.SetActivate(active: true);
				m_YiXueXiBg.SetActivate(active: true);
				m_CDText.SetLocalText(LocalString.incd2, GetCdString(cd));
				if (cdmask != null)
				{
					cdmask.fillAmount = cd / totaltime;
				}
			}
			else
			{
				m_YiXueXiBg.SetActivate(active: false);
				m_CDText.SetActivate(active: false);
				cdbg.SetActivate(active: false);
			}
		}
		else
		{
			m_CDText.SetActivate(active: false);
			cdbg.SetActivate(active: false);
		}
	}

	private string GetCdString(float time)
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			return time.ToString("0.0");
		}
		return "<size=36>" + time.ToString("0.0") + "</size>";
	}

	private void Refresh()
	{
		if (BagView_mobile.Instance != null && item != null)
		{
			bool active = !BagView_mobile.Instance.IsHideDetails;
			txt_level.SetActivate(active);
			namebg.SetActivate(active);
		}
	}
}
