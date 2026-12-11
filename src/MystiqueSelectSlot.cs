using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MystiqueSelectSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	public FabricationView.FabricateMaterialData itemData;

	public Image icon;

	public TextMeshProUGUI textName;

	public TextMeshProUGUI textDesc;

	public TextMeshProUGUI textNameHight;

	public TextMeshProUGUI textDescHight;

	public GameObject gbTween;

	public GameObject gbHightHover;

	[SerializeField]
	private Sprite[] sp_MishuOrMifa;

	private RectTransform gbTweenTras;

	private Mystique info;

	protected override void OnReset()
	{
		base.OnReset();
		if (GetComponent<Selectable>() == null)
		{
			base.gameObject.AddComponent<Selectable>();
		}
		gbTweenTras = gbTween.GetComponent<RectTransform>();
		gbTweenTras.anchoredPosition = Vector2.zero;
		itemData = GetItemData<FabricationView.FabricateMaterialData>();
		if (itemData != null)
		{
			info = Mystique.GetInfo(itemData.itemid);
			if (info != null)
			{
				textName.SetLocalText(Stringlang.GetStr(info.name));
				textNameHight.SetLocalText(Stringlang.GetStr(info.name));
				icon.sprite = sp_MishuOrMifa[(info.type != 1) ? 1u : 0u];
				textDesc.SetLocalText(Stringlang.GetStr(info.des));
				textDescHight.SetLocalText(Stringlang.GetStr(info.des));
				icon.gameObject.SetActive(value: true);
				gbHightHover.SetActive(value: false);
			}
			else
			{
				textDesc.SetLocalText(LocalString.citiao);
			}
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (info == null)
		{
			return;
		}
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Join(DOTween.To(() => 0f, delegate(float v)
		{
			gbTweenTras.anchoredPosition = Vector2.Lerp(new Vector2(0f, 0f), new Vector2(-20f, 0f), v);
		}, 1f, 0.15f));
		Mystique.MystiqueType type = (Mystique.MystiqueType)info.type;
		new List<UIItemData>();
		MystiquePanel.Instance.text.transform.parent.SetActivate(active: false);
		MystiquePanel.Instance.grid2.transform.parent.parent.SetActivate(active: false);
		switch (type)
		{
		case Mystique.MystiqueType.Mishu:
			MystiquePanel.Instance.title.SetLocalText(LocalString.mishutip);
			MystiquePanel.Instance.text.transform.parent.SetActivate(active: true);
			MystiquePanel.Instance.title2.SetLocalText(LocalString.mishueffect);
			break;
		case Mystique.MystiqueType.Mifa:
		{
			MystiquePanel.Instance.title2.SetLocalText("");
			MystiquePanel.Instance.title.SetLocalText(LocalString.mifatip);
			MystiquePanel.Instance.text.transform.parent.SetActivate(active: true);
			MystiquePanel.Instance.grid2.transform.parent.parent.SetActivate(active: true);
			int[] array = Mystique.ParseMifaEffect(info);
			List<WordEntryItem> list = new List<WordEntryItem>();
			if (array.Length != 0)
			{
				for (int num = 0; num < array.Length; num++)
				{
					WordEntry wordEntry = WordEntry.GetWordEntry(array[num]);
					if (wordEntry != null)
					{
						WordEntryItem item = new WordEntryItem(array[num], UnityEngine.Random.Range(wordEntry.min, wordEntry.max + 1));
						list.Add(item);
					}
				}
			}
			MystiquePanel.Instance.grid2.DataProvider = ((IEnumerable<WordEntryItem>)list).Select((Func<WordEntryItem, UIItemData>)((WordEntryItem e) => e)).ToList();
			break;
		}
		case Mystique.MystiqueType.TG_TeJi:
			MystiquePanel.Instance.title.SetLocalText(LocalString.tejitip);
			MystiquePanel.Instance.text.transform.parent.SetActivate(active: true);
			break;
		}
		switch (type)
		{
		case Mystique.MystiqueType.Mishu:
		case Mystique.MystiqueType.Mifa:
		{
			Mystique mystique = info;
			StringBuilder stringBuilder = new StringBuilder(128);
			stringBuilder.AppendFormat(LocalString.usedto, LocalStringArray.livingTypeDes[mystique.subtype.ToString()]);
			if (mystique.type == 1)
			{
				stringBuilder.Clear();
				stringBuilder.Append(Stringlang.GetStr(mystique.des));
				StringBuilder stringBuilder2 = new StringBuilder(128);
				Mystique effectInfo = Mystique.GetInfo(int.Parse(mystique.useEffect));
				Mystique.ParseMishuEffect(effectInfo);
				string mishuEffectResultString = Mystique.GetMishuEffectResultString(effectInfo);
				stringBuilder2.Append(mishuEffectResultString);
				MystiquePanel.Instance.text2.SetLocalText(stringBuilder2.ToString());
			}
			else if (mystique.type == 2)
			{
				MystiquePanel.Instance.text2.SetLocalText("");
				stringBuilder.Append("，" + Stringlang.GetStr(mystique.des));
				if (!string.IsNullOrEmpty(mystique.useEffect2) && int.TryParse(mystique.useEffect2, out var result))
				{
					string mishuEffectResultString2 = Mystique.GetMishuEffectResultString(Mystique.GetInfo(result));
					stringBuilder.Append(LocalString.andget + mishuEffectResultString2);
				}
			}
			string text = stringBuilder.ToString();
			if (FabricationView.Instance != null && WorldManager.Instance.m_PlayerEntity != null)
			{
				text = text.Replace("{curjidian}", WorldManager.Instance.m_PlayerEntity.GetMystiqueEffectPoint(mystique.id).ToString());
				text = text.Replace("{maxjidian}", 5.ToString());
			}
			MystiquePanel.Instance.text.SetLocalText(text);
			break;
		}
		case Mystique.MystiqueType.TG_TeJi:
			MystiquePanel.Instance.text.SetLocalText(Stringlang.GetStr(info.des));
			break;
		}
		MystiquePanel.Instance.bgGo.SetActivate(active: true);
		gbHightHover.SetActive(value: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (info != null)
		{
			DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Join(DOTween.To(() => 0f, delegate(float v)
			{
				gbTweenTras.anchoredPosition = Vector2.Lerp(new Vector2(-20f, 0f), new Vector2(0f, 0f), v);
			}, 1f, 0.15f));
			MystiquePanel.Instance.bgGo.SetActivate(active: false);
			gbHightHover.SetActive(value: false);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (itemData != null && info != null)
		{
			MystiquePanel.Instance.OnChooseItem(this);
		}
	}
}
