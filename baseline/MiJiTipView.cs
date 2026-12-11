using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MiJiTipView : MonoBehaviour
{
	public TextMeshProUGUI text_mijiName;

	public TextMeshProUGUI text_bookName;

	public TextMeshProUGUI text_bookDes;

	public Image img_book;

	public Image img_light;

	public CanvasGroup Group;

	public CanvasGroup titleGroup;

	public RectTransform rect_book;

	public CanvasGroup lightGourp;

	private Action action;

	private Queue<Action> actionList = new Queue<Action>();

	public bool showing;

	private float waitTimer;

	private void Awake()
	{
		this.SetActivate(active: false);
	}

	public void OnShow(long itemid, string name, string des, Action _action)
	{
		this.SetActivate(active: true);
		if (!showing && actionList.Count == 0)
		{
			JoinShow(itemid, name, des, _action);
			return;
		}
		actionList.Enqueue(delegate
		{
			JoinShow(itemid, name, des, _action);
		});
	}

	private void JoinShow(long itemid, string name, string des, Action _action)
	{
		this.SetActivate(active: true);
		Group.alpha = 1f;
		titleGroup.alpha = 0f;
		lightGourp.alpha = 0f;
		rect_book.localScale = new Vector3(2f, 2f, 2f);
		action = _action;
		Refresh(itemid, name, des);
		StartCoroutine(Show());
	}

	private IEnumerator Show()
	{
		showing = true;
		waitTimer = 0f;
		WorldManager.Instance.FreezeTime();
		rect_book.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(0.6f);
		titleGroup.DOFade(1f, 0.3f).SetUpdate(isIndependentUpdate: true);
		lightGourp.DOFade(1f, 1f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(1f);
		lightGourp.DOFade(0f, 1f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(1f);
		lightGourp.DOFade(1f, 1f).SetUpdate(isIndependentUpdate: true);
		this.action?.Invoke();
		Action action = CheckWaitAction();
		if (action != null)
		{
			action();
			yield break;
		}
		Group.DOFade(0f, 0.5f).SetUpdate(isIndependentUpdate: true).OnComplete(delegate
		{
			this.SetActivate(active: false);
		});
		showing = false;
		if (LearnViewNew.Instance == null || !LearnViewNew.Instance.gameObject.activeInHierarchy)
		{
			MainViewSettings x_Instance = MainViewSettings.X_Instance;
			if ((object)x_Instance != null && !x_Instance.ActiveSelf)
			{
				WorldManager.Instance.UnFreezeTime();
			}
		}
	}

	private Action CheckWaitAction()
	{
		if (actionList.Count > 0)
		{
			return actionList.Dequeue();
		}
		return null;
	}

	private void Refresh(long itemid, string name, string des)
	{
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemid);
		Item item = new Item();
		item.Create(itemPrototype);
		text_mijiName.SetLocalText(Tools.GetQualityDesNew(item.m_Quality, "《" + item.Name_NOS + "》") ?? "");
		text_bookName.SetLocalText(name);
		if (des.Length <= 2)
		{
			des = "";
		}
		text_bookDes.SetLocalText("<rotate=90></align>" + DataManager.GetOrigStringLangByStr(des));
		img_book.sprite = ResourceManager.Instance.GetSprite($"Texture/MiJiTip/{item.m_Quality}");
		img_light.sprite = ResourceManager.Instance.GetSprite($"Texture/MiJiTip/{item.m_Quality}.1");
	}

	private void Update()
	{
		if (!showing)
		{
			waitTimer += Time.deltaTime;
			if (actionList.Count == 0 && waitTimer >= 5f)
			{
				this.SetActivate(active: false);
			}
		}
	}

	private void OnDisable()
	{
		if (img_book.sprite != null)
		{
			Resources.UnloadAsset(img_book.sprite);
			img_book.sprite = null;
		}
		if (img_light.sprite != null)
		{
			Resources.UnloadAsset(img_light.sprite);
			img_light.sprite = null;
		}
	}
}
