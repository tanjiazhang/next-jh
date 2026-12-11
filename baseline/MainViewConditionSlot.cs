using System.Collections;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainViewConditionSlot : UIItemSlot
{
	public MainViewConditionItemData itemData;

	public TextMeshProUGUI textDesc;

	public GameObject gbLine;

	private bool isDeleting;

	public bool IsDeleting => isDeleting;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<MainViewConditionItemData>();
		if (itemData != null && (itemData.condition != null || itemData.qiyuCondition != null || itemData.questJieMi != null) && mItemGrid.gameObject.activeSelf)
		{
			AppGame.Instance.StartCoroutine(OnResetRoutine());
		}
	}

	public void Reset()
	{
		this.SetActivate(active: true);
		if (itemData != null && (itemData.condition != null || itemData.qiyuCondition != null || itemData.questJieMi != null))
		{
			StartCoroutine(OnResetRoutine());
		}
	}

	private IEnumerator OnResetRoutine()
	{
		while (isDeleting)
		{
			yield return null;
		}
		gbLine.SetActive(value: false);
		isDeleting = false;
		if (!(textDesc != null))
		{
			yield break;
		}
		if (itemData.condition != null)
		{
			textDesc.SetLocalText(Stringlang.GetStr(itemData.condition.desc));
			if (itemData.condition.IsAchievedIngoreScript())
			{
				gbLine.SetActive(value: true);
			}
			if (itemData.questLog != null)
			{
				textDesc.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
				{
					itemData.questLog.m_ZhuiZhongCondId = itemData.condition.id;
					ConditionPrototype infoById = ConditionPrototype.GetInfoById(itemData.questLog.m_ZhuiZhongCondId);
					if (infoById.type == conditiontype.qiyuCondition || infoById.type == conditiontype.CheckUnitJingJie || infoById.type == conditiontype.CheckPlayerMakeItem)
					{
						(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.cantguide);
					}
					WorldManager.Instance.m_PlayerEntity.m_Quest.FollowMain = itemData.questLog.m_questPro.questType;
				};
			}
		}
		else if (itemData.questJieMi != null)
		{
			textDesc.SetLocalText(Stringlang.GetStr(itemData.questJieMi.nameId));
		}
		else if (itemData.qiyuCondition != null)
		{
			textDesc.SetLocalText(itemData.qiyuCondition.desc1);
		}
		textDesc.color = Color.white;
		float y = textDesc.GetPreferredValues(textDesc.text, 380f, 0f).y;
		RectTransform component = GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.sizeDelta.x, y);
	}

	public void Delete()
	{
		isDeleting = true;
		gbLine.gameObject.SetActive(value: true);
		textDesc.color = Color.grey;
		gbLine.GetComponent<Image>().DOFillAmount(1f, 1f).OnComplete(delegate
		{
			base.transform.DOScaleY(0f, 1f).OnComplete(delegate
			{
				base.gameObject.SetActive(value: false);
				base.transform.localScale = Vector3.one;
				isDeleting = false;
			});
		});
	}
}
