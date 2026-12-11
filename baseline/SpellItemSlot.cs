using System;
using System.Collections;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class SpellItemSlot : UIItemSlot
{
	public HeadInfoView m_HeadInfoView;

	public CharacterView m_CharacterView;

	public SpellItemData itemData;

	public Transform icon;

	public Text nameText;

	public Transform CDmenghei;

	public Transform CDmengquan;

	public Transform CDleftround;

	public bool m_ClickShowTip;

	public Transform spellDetailPos;

	public Transform spellDetailPos2;

	public Image highlightLeft;

	public Image highlightMiddle;

	public Image highlightRight;

	public Image pianxiangIcon;

	public Image bg;

	private bool isCanSpell = true;

	private float fUseSpellTime;

	private Image cdBG;

	private Text txt_Counter;

	private float startTime;

	protected override void Awake()
	{
		base.Awake();
		if (CDmenghei != null)
		{
			cdBG = CDmenghei.GetComponent<Image>();
			txt_Counter = CDmenghei.GetComponentInChildren<Text>();
			CDmenghei.gameObject.SetActive(value: false);
		}
		if (CDmengquan != null)
		{
			CDmengquan.gameObject.SetActive(value: false);
		}
		if (CDleftround != null)
		{
			CDleftround.gameObject.SetActive(value: false);
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		if (pianxiangIcon != null)
		{
			pianxiangIcon.gameObject.SetActive(value: false);
		}
		itemData = GetItemData<SpellItemData>();
		if (highlightLeft != null && highlightMiddle != null && highlightRight != null)
		{
			switch (nIndex % 3)
			{
			case 0:
				mSelectSprite = highlightLeft;
				break;
			case 1:
				mSelectSprite = highlightMiddle;
				break;
			case 2:
				mSelectSprite = highlightRight;
				break;
			}
		}
		if (itemData == null || itemData.icon == null)
		{
			icon.gameObject.SetActive(value: false);
			Image component = GetComponent<Image>();
			if (component != null)
			{
				Color color = component.color;
				component.color = new Color(color.a, color.b, color.g, 40f / 51f);
			}
		}
		else
		{
			icon.gameObject.SetActive(value: true);
			icon.GetComponent<Image>().sprite = itemData.icon;
			_ = pianxiangIcon != null;
			if (bg != null && itemData.mbSteal)
			{
				bg.sprite = Tools.GetIconSprite(IconType.IT_FIGHT_NEW, "spell_stealbg");
			}
		}
		if (nameText != null && itemData != null)
		{
			nameText.text = itemData.nameText;
		}
	}

	protected override void Update()
	{
		if (!isCanSpell)
		{
			startTime += Time.deltaTime;
			cdBG.fillAmount = 1f - startTime / ((float)itemData.mTotalTime / 1000f);
			float num = fUseSpellTime - Time.realtimeSinceStartup;
			if (num > 0f)
			{
				txt_Counter.text = num.ToString("#0.0");
			}
			else
			{
				txt_Counter.text = "";
			}
			if (Time.realtimeSinceStartup >= fUseSpellTime)
			{
				isCanSpell = true;
				cdBG.fillAmount = 0f;
				startTime = 0f;
				CDmenghei.gameObject.SetActive(value: false);
			}
		}
	}

	protected override void OnSelected()
	{
		if (itemData != null)
		{
			base.OnSelected();
			_ = m_ClickShowTip;
		}
	}

	public void ClickSkill()
	{
		StartCoroutine(ShowSpellDetailRoutine());
		if (isCanSpell)
		{
			isCanSpell = false;
			fUseSpellTime = Time.realtimeSinceStartup + (float)itemData.mTotalTime / 1000f;
			CDmenghei.gameObject.SetActive(value: true);
			cdBG.fillAmount = 1f;
			txt_Counter.text = ((float)itemData.mTotalTime / 1000f).ToString("#0.0");
			if ((bool)PlayerController.Instance)
			{
				PlayerController.Instance.CastSpell(itemData.spellId, 0L, doEffect: false, checkIsActive: true, changePianXiang: true);
			}
		}
	}

	[Obsolete]
	public void LongPressSkill()
	{
		if ((bool)PlayerController.Instance)
		{
			PlayerController.Instance.CastSpell(itemData.spellId, 0L);
		}
	}

	private IEnumerator ShowSpellDetailRoutine()
	{
		SpellTip tips = HintUILayer.Instance.PushForm("SpellTip") as SpellTip;
		yield return null;
		Transform transform = null;
		if (spellDetailPos2 != null && AppGame.Instance.uiCamera.WorldToScreenPoint(base.gameObject.transform.position).x > (float)Screen.width * 0.5f)
		{
			transform = spellDetailPos2;
		}
		if (transform == null && spellDetailPos != null)
		{
			transform = spellDetailPos;
		}
		if (!(transform == null))
		{
			if (m_HeadInfoView != null)
			{
				tips.OnShowSpellDetailCombattle(itemData.guid, itemData.spellId, transform.position);
			}
			else if (m_CharacterView != null)
			{
				tips.OnShowSpellDetailRole(itemData.guid, itemData.spellId, transform.position);
			}
			else
			{
				tips.OnShowSpellDetail(itemData.guid, itemData.spellId, transform.position);
			}
		}
	}
}
