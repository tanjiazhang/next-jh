using System.Collections;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class XinfaItemSlot : UIItemSlot
{
	public CharacterView m_CharacterView;

	public XinfaItemData itemData;

	public Image icon;

	public Text nameText;

	public Image mLock;

	public Image mMain;

	public Image imageEquiped;

	public Image imgaeAdd;

	public bool m_ClickShowTip = true;

	public Transform _XinfaDetailPos;

	public Transform _XinfaLockDetailPos;

	public Transform transEquip;

	public Text equipText;

	public Image pianxiangIcon;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<XinfaItemData>();
		if (pianxiangIcon != null)
		{
			pianxiangIcon.gameObject.SetActive(value: false);
		}
		if (itemData != null)
		{
			if (mLock != null)
			{
				mLock.gameObject.SetActive(itemData.mbLock);
			}
			if (mMain != null)
			{
				mMain.gameObject.SetActive(nIndex == 0 && WorldManager.Instance.IsPlayer(itemData.guid));
			}
			if (imgaeAdd != null)
			{
				imgaeAdd.gameObject.SetActive(itemData.isOnlyShowBg && !itemData.mbLock);
			}
			if (icon != null)
			{
				icon.gameObject.SetActive(!itemData.isOnlyShowBg);
				icon.sprite = itemData.icon;
			}
			if (nameText != null)
			{
				nameText.gameObject.SetActive(!itemData.isOnlyShowBg);
				nameText.text = itemData.nameText;
			}
			if (transEquip != null)
			{
				transEquip.gameObject.SetActive(!itemData.mbLock);
			}
			if (equipText != null)
			{
				equipText.SetLocalText(itemData.isOnlyShowBg ? LocalString.tags_zhuangbei : LocalString.replace);
			}
			if (imageEquiped != null)
			{
				imageEquiped.gameObject.SetActive(itemData.mbShowEquiped);
			}
		}
	}

	protected override void OnSelected()
	{
		if (itemData == null)
		{
			return;
		}
		base.OnSelected();
		if (!m_ClickShowTip || !base.gameObject.activeInHierarchy)
		{
			return;
		}
		if (!itemData.mbLock)
		{
			StartCoroutine(ShowXinfaDetailRoutine());
			return;
		}
		SpellTip spellTip = HintUILayer.Instance.PushForm("SpellTip") as SpellTip;
		if (!(spellTip == null) && !(_XinfaLockDetailPos == null))
		{
			spellTip.OnShowXinfaLockDetail(_XinfaLockDetailPos.position);
		}
	}

	private IEnumerator ShowXinfaDetailRoutine()
	{
		SpellTip tips = HintUILayer.Instance.PushForm("SpellTip") as SpellTip;
		if (tips == null)
		{
			yield break;
		}
		yield return null;
		if (!(_XinfaDetailPos == null))
		{
			if (m_CharacterView == null)
			{
				tips.OnShowXinfaDetail(itemData.guid, itemData.xinfaId, _XinfaDetailPos.position);
			}
			else
			{
				tips.OnShowXinfaDetailRole(itemData.guid, itemData.xinfaId, _XinfaDetailPos.position);
			}
		}
	}

	public void OnClickExchangeOrEquip()
	{
		base.OnClickItemWithoutSound();
	}
}
