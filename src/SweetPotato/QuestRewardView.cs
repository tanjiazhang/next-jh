using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace SweetPotato;

public class QuestRewardView : Form
{
	private Transform rewardShowContent;

	private Queue<QuestMsg> msglist = new Queue<QuestMsg>();

	private bool isShow;

	private float timer = 0.5f;

	private float maxTimer = 0.5f;

	private const int maxCount = 5;

	private CanvasGroup _canvasGroup;

	protected override void Awake()
	{
		base.Awake();
		rewardShowContent = base.transform.FindChildCustom("Content");
		_canvasGroup = base.transform.GetOrAddComponent<CanvasGroup>();
	}

	protected override void Update()
	{
		base.Update();
		if (msglist.Count > 0)
		{
			timer -= Time.unscaledDeltaTime;
			if (!(timer > 0f))
			{
				timer = maxTimer;
				QuestMsg questMsg = msglist.Dequeue();
				string msg = questMsg.msg;
				string title = questMsg.title;
				ItemPrototype item = questMsg.item;
				ShowMsg(msg, title, item);
			}
		}
	}

	private void ShowMsg(string msg, string title = "", ItemPrototype createItem = null)
	{
		GameObject child = FindUseObj(rewardShowContent);
		CanvasGroup component = child.GetComponent<CanvasGroup>();
		component.alpha = 0f;
		child.SetActive(value: true);
		child.transform.SetAsLastSibling();
		child.transform.GetComponent<ObtainItem>().SetContent(msg, title, createItem);
		component.alpha = 1f;
		component.DOFade(0f, 2f).SetUpdate(isIndependentUpdate: true).SetEase(Ease.InBack)
			.OnComplete(delegate
			{
				child.SetActive(value: false);
			});
		if (rewardShowContent.childCount >= 5)
		{
			rewardShowContent.GetChild(0).DOKill();
			rewardShowContent.GetChild(0).GetComponent<CanvasGroup>().DOKill();
			rewardShowContent.GetChild(0).gameObject.SetActive(value: false);
		}
	}

	private GameObject FindUseObj(Transform parent)
	{
		if (parent == null)
		{
			return null;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			if (!parent.GetChild(i).gameObject.activeSelf)
			{
				return parent.GetChild(i).gameObject;
			}
		}
		GameObject obj = Object.Instantiate(parent.GetChild(0).gameObject);
		obj.name = "Item";
		obj.transform.SetParent(parent);
		obj.transform.localPosition = Vector3.zero;
		obj.transform.localScale = Vector3.one;
		obj.transform.localRotation = Quaternion.identity;
		return obj;
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	public void OnPointerEnter()
	{
		_canvasGroup.alpha = 0f;
	}

	public void OnPointerExit()
	{
		_canvasGroup.alpha = 1f;
	}

	public void Init(QuestMsg questMsg)
	{
		if (!HintUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_LOADING))
		{
			msglist.Enqueue(questMsg);
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_QUESTREWARDVIEW;
	}
}
