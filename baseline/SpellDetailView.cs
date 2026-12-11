using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class SpellDetailView : MonoBehaviour
{
	public ScrollRect scrollView;

	protected bool mbOpen;

	public Text[] cur_sameText = new Text[5];

	public Text cur_name;

	public Text cur_jingjie;

	public Image[] cur_neiDamageIcon;

	public Text[] cur_neiDamage;

	public Image cur_iconTaolu;

	public Image cur_iconPianxiang;

	public GameObject cur_gbDmgPart;

	public Transform cur_spellEffect;

	public UIItemGrid cur_gridEffect;

	public Transform cur_noEffectTip;

	public Transform cur_spellEffect_guantong;

	public UIItemGrid cur_gridEffect_guantong;

	public Transform cur_noEffectTip_guantong;

	public Image spellIcon;

	private float origContentHeight;

	private float cur_origSpellEffectHeight;

	private float cur_origSpellEffectGuantongHeight;

	protected bool mbSpellUpJingJie;

	public void OnOpen(int guid, int _spellId)
	{
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(_spellId);
		if (spellProtype != null)
		{
			if (!mbOpen)
			{
				origContentHeight = scrollView.content.GetComponent<RectTransform>().sizeDelta.y;
				cur_origSpellEffectHeight = cur_spellEffect.GetComponent<RectTransform>().sizeDelta.y;
				cur_origSpellEffectGuantongHeight = cur_spellEffect_guantong.GetComponent<RectTransform>().sizeDelta.y;
				mbOpen = true;
			}
			mbSpellUpJingJie = false;
			base.gameObject.SetActive(value: true);
			if (scrollView != null && scrollView.content != null)
			{
				scrollView.gameObject.SetActive(value: true);
				Vector2 anchoredPosition = scrollView.content.GetComponent<RectTransform>().anchoredPosition;
				scrollView.content.GetComponent<RectTransform>().anchoredPosition = new Vector2(anchoredPosition.x, 0f);
			}
			ShowCurLevelDetail(guid, _spellId);
			if (spellIcon != null)
			{
				spellIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
			}
		}
	}

	public void OnClose()
	{
		if (mbOpen)
		{
			mbOpen = false;
			Vector2 sizeDelta = scrollView.content.GetComponent<RectTransform>().sizeDelta;
			scrollView.content.GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta.x, origContentHeight);
			Vector2 sizeDelta2 = cur_spellEffect.GetComponent<RectTransform>().sizeDelta;
			cur_spellEffect.GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta2.x, cur_origSpellEffectHeight);
			Vector2 sizeDelta3 = cur_spellEffect_guantong.GetComponent<RectTransform>().sizeDelta;
			cur_spellEffect_guantong.GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta3.x, cur_origSpellEffectGuantongHeight);
		}
		base.gameObject.SetActive(value: false);
		if (scrollView != null)
		{
			scrollView.gameObject.SetActive(value: false);
		}
		mbSpellUpJingJie = false;
		mbOpen = false;
	}

	protected void ShowSameText(Text[] _textArray, int spellid, int guid)
	{
	}

	private void ShowCurLevelDetail(int guid, int _spellId)
	{
		if (SpellPrototype.GetSpellProtype(_spellId) != null && WorldManager.Instance.GetEntity(guid) != null)
		{
			cur_name.text = SpellPrototype.GetNameStr(_spellId);
			ShowSameText(cur_sameText, _spellId, guid);
			bool mbShowDmgPart = OnShowDmgPart(guid, cur_sameText, _spellId);
			StartCoroutine(OnShowSpellDetailRoutine(guid, _spellId, mbShowDmgPart));
		}
	}

	private bool OnShowDmgPart(int guid, Text[] _textArray, int spellId)
	{
		if (SpellPrototype.GetSpellProtype(spellId) == null)
		{
			return false;
		}
		WorldManager.Instance.GetEntity(guid);
		return false;
	}

	private IEnumerator OnShowSpellDetailRoutine(int guid, int spellId, bool mbShowDmgPart)
	{
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellId);
		if (spellProtype == null || WorldManager.Instance.GetEntity(guid) == null)
		{
			yield break;
		}
		Transform spellEffect = cur_spellEffect;
		UIItemGrid gridEffect = cur_gridEffect;
		Transform noEffectTip = cur_noEffectTip;
		Transform spellEffect_guantong = cur_spellEffect_guantong;
		UIItemGrid gridEffect_guantong = cur_gridEffect_guantong;
		Transform noEffectTip_guantong = cur_noEffectTip_guantong;
		GameObject gbDmgPart = cur_gbDmgPart;
		spellEffect.gameObject.SetActive(value: true);
		spellEffect_guantong.gameObject.SetActive(value: true);
		yield return null;
		List<UIItemData> effectItemDataList = new List<UIItemData>();
		List<UIItemData> effectItemDataList_guantong = new List<UIItemData>();
		List<int> sM_EffectIdList = Tools.GetSM_EffectIdList(guid, spellId, mbIncoudZero: true);
		for (int i = 0; i < sM_EffectIdList.Count; i++)
		{
			_ = sM_EffectIdList[i];
		}
		gridEffect.DataProvider = effectItemDataList;
		gridEffect_guantong.DataProvider = effectItemDataList_guantong;
		yield return null;
		float num = 0f;
		float num2 = 0f;
		if (effectItemDataList.Count > 0)
		{
			EffectItemSlot[] componentsInChildren = gridEffect.transform.GetComponentsInChildren<EffectItemSlot>();
			for (int j = 0; j < effectItemDataList.Count; j++)
			{
				num += componentsInChildren[j].GetComponent<RectTransform>().sizeDelta.y;
			}
			gridEffect.GetComponent<RectTransform>().sizeDelta = new Vector2(gridEffect.GetComponent<RectTransform>().sizeDelta.x, num);
			num2 = gridEffect.GetComponent<RectTransform>().anchoredPosition.y;
			spellEffect.GetComponent<RectTransform>().sizeDelta = new Vector2(gridEffect.GetComponent<RectTransform>().sizeDelta.x, num - num2);
			spellEffect.gameObject.SetActive(value: false);
			spellEffect.gameObject.SetActive(value: true);
			noEffectTip.gameObject.SetActive(value: false);
		}
		else
		{
			spellEffect.GetComponent<RectTransform>().sizeDelta = new Vector2(gridEffect.GetComponent<RectTransform>().sizeDelta.x, cur_origSpellEffectHeight);
			spellEffect.gameObject.SetActive(value: false);
			spellEffect.gameObject.SetActive(value: true);
			noEffectTip.gameObject.SetActive(value: true);
		}
		float num3 = 0f;
		float num4 = 0f;
		if (effectItemDataList_guantong.Count > 0)
		{
			EffectItemSlot[] componentsInChildren2 = gridEffect_guantong.transform.GetComponentsInChildren<EffectItemSlot>();
			for (int k = 0; k < effectItemDataList_guantong.Count; k++)
			{
				num3 += componentsInChildren2[k].GetComponent<RectTransform>().sizeDelta.y;
			}
			gridEffect_guantong.GetComponent<RectTransform>().sizeDelta = new Vector2(gridEffect_guantong.GetComponent<RectTransform>().sizeDelta.x, num3);
			num4 = gridEffect_guantong.GetComponent<RectTransform>().anchoredPosition.y;
			spellEffect_guantong.GetComponent<RectTransform>().sizeDelta = new Vector2(gridEffect_guantong.GetComponent<RectTransform>().sizeDelta.x, num3 - num4);
			spellEffect_guantong.gameObject.SetActive(value: false);
			spellEffect_guantong.gameObject.SetActive(value: true);
			noEffectTip_guantong.gameObject.SetActive(value: false);
		}
		else
		{
			spellEffect_guantong.GetComponent<RectTransform>().sizeDelta = new Vector2(gridEffect_guantong.GetComponent<RectTransform>().sizeDelta.x, cur_origSpellEffectGuantongHeight);
			spellEffect_guantong.gameObject.SetActive(value: false);
			spellEffect_guantong.gameObject.SetActive(value: true);
			noEffectTip_guantong.gameObject.SetActive(value: true);
		}
		Vector2 sizeDelta = scrollView.content.GetComponent<RectTransform>().sizeDelta;
		float num5 = origContentHeight + num - num2 + num3 - num4;
		if (!mbShowDmgPart)
		{
			num5 -= gbDmgPart.GetComponent<RectTransform>().sizeDelta.y;
		}
		num5 = Mathf.Max(sizeDelta.y, num5);
		scrollView.content.GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta.x, num5);
	}
}
