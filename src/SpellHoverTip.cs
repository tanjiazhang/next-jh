using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpellHoverTip : MonoBehaviour
{
	private int spellid;

	public Image icon;

	public Image spType;

	public Sprite[] sp_type;

	private TextMeshProUGUI nameText;

	private Image pianxiangIcon;

	private Image iconSpellType;

	private TextMeshProUGUI desc;

	private TextMeshProUGUI waigong;

	private TextMeshProUGUI neigong;

	private TextMeshProUGUI cooldown;

	private TextMeshProUGUI range;

	private TextMeshProUGUI beidongEffectText;

	private UIItemGrid gridCiTiao;

	private void Awake()
	{
		nameText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("SpellName");
		pianxiangIcon = base.transform.GetChildComponentRecursively<Image>("pianxiangIcon");
		iconSpellType = base.transform.GetChildComponentRecursively<Image>("iconSpellType");
		desc = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("desc");
		waigong = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("waigong");
		neigong = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("neigong");
		cooldown = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("cooldown");
		range = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("range");
		beidongEffectText = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("beidongEffectText");
		gridCiTiao = base.transform.GetChildComponentRecursively<UIItemGrid>("Content");
	}

	public void SpellOnHover(int spellid, int guid)
	{
		base.gameObject.SetActivate(active: true);
		if (spellid <= 0)
		{
			Close();
		}
		else
		{
			if (this.spellid == spellid)
			{
				return;
			}
			this.spellid = spellid;
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellid);
			if (spellProtype == null)
			{
				Close();
				return;
			}
			pianxiangIcon.SetActivate(active: true);
			switch ((PIANXIANG_STATE)spellProtype.pianxiang)
			{
			case PIANXIANG_STATE.PV_NULL:
				pianxiangIcon.SetActivate(active: false);
				break;
			case PIANXIANG_STATE.PV_YANG:
				pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "yang");
				break;
			case PIANXIANG_STATE.PV_YIN:
				pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "yin");
				break;
			case PIANXIANG_STATE.PV_ROU:
				pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "rou");
				break;
			case PIANXIANG_STATE.PV_GANG:
				pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "gang");
				break;
			case PIANXIANG_STATE.PV_DU:
				pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "du");
				break;
			}
			icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
			nameText.gameObject.SetActive(value: true);
			nameText.SetLocalText(SpellPrototype.GetNameStr(spellid, mbUseQualityColor: true, mbShowSpellJingJie: true));
			desc.gameObject.SetActive(value: true);
			desc.SetLocalText(SpellPrototype.GetDescStr(spellid));
			waigong.gameObject.SetActive(value: false);
			neigong.gameObject.SetActive(value: false);
			cooldown.gameObject.SetActive(value: false);
			range.gameObject.SetActive(value: false);
			beidongEffectText.gameObject.SetActive(value: false);
			iconSpellType.gameObject.SetActive(value: true);
			SpellType spellType = (SpellType)spellProtype.spellType;
			spType.sprite = sp_type[spellProtype.spellType];
			switch (spellType)
			{
			case SpellType.ST_ZHAOSHI:
			{
				iconSpellType.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "zhao");
				waigong.gameObject.SetActive(value: true);
				neigong.gameObject.SetActive(value: true);
				cooldown.gameObject.SetActive(value: true);
				range.gameObject.SetActive(value: true);
				int waiGongWeiLi = 0;
				int neiGongWeiLi = 0;
				SpellPrototype.GetNeiGongWaiGongWeiLi(spellid, ref waiGongWeiLi, ref neiGongWeiLi);
				waigong.SetLocalText(LocalString.waiattck, waiGongWeiLi.ToString());
				neigong.SetLocalText(LocalString.neiattck, neiGongWeiLi.ToString());
				cooldown.SetLocalText(LocalString.skillcd6, (spellProtype.coolDown / 1000).ToString());
				range.SetLocalText(LocalString.skillrange, SpellPrototype.GetRangeDescStr(spellid));
				break;
			}
			case SpellType.ST_AOYI:
			{
				iconSpellType.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "ao");
				beidongEffectText.gameObject.SetActive(value: true);
				long[] effectValue = spellProtype.effectValue;
				string text = string.Empty;
				for (int i = 0; i < effectValue.Length; i++)
				{
					if (effectValue[i] > 0)
					{
						text += $"{SpellEffect.GetNameStr(effectValue[i])}  {SpellEffect.GetDescStr(effectValue[i])}";
						if (i < effectValue.Length - 1)
						{
							text += "\n";
						}
					}
				}
				beidongEffectText.SetLocalText(text);
				break;
			}
			default:
				Close();
				return;
			}
			if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity { m_SpellManager: not null } npcEntity))
			{
				return;
			}
			VirtualSpell virtualSpell = null;
			foreach (VirtualSpell virtualSpell2 in npcEntity.m_SpellManager.virtualSpells)
			{
				if (virtualSpell2.spellId == spellid)
				{
					virtualSpell = virtualSpell2;
					break;
				}
			}
			if (virtualSpell != null)
			{
				gridCiTiao.DataProvider = GetItemAttrDatas(virtualSpell.m_WordEntryList_NOS);
			}
		}
	}

	private List<UIItemData> GetItemAttrDatas(List<WordEntryItem> JingMaiAttriItemDatas)
	{
		List<UIItemData> list = new List<UIItemData>();
		if (JingMaiAttriItemDatas == null)
		{
			return list;
		}
		foreach (WordEntryItem JingMaiAttriItemData in JingMaiAttriItemDatas)
		{
			list.Add(JingMaiAttriItemData);
		}
		return list;
	}

	public void Close()
	{
		if (spellid != 0)
		{
			spellid = 0;
		}
		if (base.gameObject != null)
		{
			base.gameObject.SetActivate(active: false);
			Object.Destroy(base.gameObject);
		}
	}

	public void SetPosition(Vector2 position)
	{
		GetComponent<RectTransform>().anchoredPosition = position;
	}
}
