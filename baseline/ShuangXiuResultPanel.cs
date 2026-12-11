using System;
using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShuangXiuResultPanel : MonoBehaviour
{
	[Header("Anim")]
	[SerializeField]
	private List<CanvasGroup> anim_1 = new List<CanvasGroup>();

	[SerializeField]
	private List<CanvasGroup> anim_2 = new List<CanvasGroup>();

	[SerializeField]
	private List<CanvasGroup> anim_3 = new List<CanvasGroup>();

	[Header("AttriGrid")]
	[SerializeField]
	private GameObject itemPre;

	[SerializeField]
	private TextMeshProUGUI txt_Name1;

	[SerializeField]
	private LayoutGroup grid_1;

	[SerializeField]
	private TextMeshProUGUI txt_Name2;

	[SerializeField]
	private LayoutGroup grid_2;

	[SerializeField]
	private Color[] color_AttriFont;

	private float animStepTime = 1.2f;

	private float insertOffsetTime = 0.6f;

	private Sequence tween_Sequence;

	public void OpenPanel(List<ShuangXiuView.AttriCaculateResult> resultList, Action callBack = null)
	{
		txt_Name1.SetLocalText(ShuangXiuView.Instance.playerEntity.GetNpcName());
		txt_Name2.SetLocalText(ShuangXiuView.Instance.npcEntity.GetNpcName());
		for (int i = 0; i < anim_1.Count; i++)
		{
			anim_1[i].alpha = 0f;
		}
		for (int j = 0; j < anim_2.Count; j++)
		{
			anim_2[j].alpha = 0f;
		}
		for (int k = 0; k < anim_3.Count; k++)
		{
			anim_3[k].alpha = 0f;
		}
		SetAttriItem(resultList);
		base.gameObject.SetActive(value: true);
		StartTweenAnim(callBack);
	}

	private void StartTweenAnim(Action callBack)
	{
		tween_Sequence = DOTween.Sequence();
		tween_Sequence.Append(anim_1[0].DOFade(1f, animStepTime));
		for (int i = 1; i < anim_1.Count; i++)
		{
			tween_Sequence.Insert(0f, anim_1[i].DOFade(1f, animStepTime));
		}
		for (int j = 0; j < anim_2.Count; j++)
		{
			tween_Sequence.Insert(animStepTime - insertOffsetTime, anim_2[j].DOFade(1f, animStepTime));
		}
		for (int k = 0; k < anim_3.Count; k++)
		{
			tween_Sequence.Insert((animStepTime - insertOffsetTime) * 2f, anim_3[k].DOFade(1f, animStepTime));
		}
		if (callBack != null)
		{
			tween_Sequence.AppendCallback(delegate
			{
				callBack();
			});
		}
	}

	public void ClosePanel()
	{
		if (tween_Sequence != null)
		{
			tween_Sequence.Kill();
		}
		base.gameObject.SetActive(value: false);
	}

	private void SetAttriItem(List<ShuangXiuView.AttriCaculateResult> resultList)
	{
		int num = resultList.Count - grid_1.transform.childCount;
		for (int i = 0; i < num; i++)
		{
			UnityEngine.Object.Instantiate(itemPre, grid_1.transform);
			UnityEngine.Object.Instantiate(itemPre, grid_2.transform);
		}
		Transform transform = null;
		for (int j = 0; j < grid_1.transform.childCount; j++)
		{
			transform = grid_1.transform.GetChild(j);
			if (j < resultList.Count)
			{
				TextMeshProUGUI component = transform.Find("Txt_Attri").GetComponent<TextMeshProUGUI>();
				component.SetLocalText($"{LocalStringArray.m_AttrName[resultList[j].attriType]}+{resultList[j].attri_add_1}");
				component.color = color_AttriFont[resultList[j].isMedicine ? 1 : 0];
				transform.SetActivate(active: true);
			}
			else
			{
				transform.SetActivate(active: false);
			}
			transform = grid_2.transform.GetChild(j);
			if (j < resultList.Count)
			{
				TextMeshProUGUI component2 = transform.Find("Txt_Attri").GetComponent<TextMeshProUGUI>();
				component2.SetLocalText($"{LocalStringArray.m_AttrName[resultList[j].attriType]}+{resultList[j].attri_add_2}");
				component2.color = color_AttriFont[resultList[j].isMedicine ? 1 : 0];
				transform.SetActivate(active: true);
			}
			else
			{
				transform.SetActivate(active: false);
			}
		}
	}
}
