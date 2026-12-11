using System.Collections;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ObtainItemList : MonoSingleton<ObtainItemList>, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	private CanvasGroup cgp_List;

	private ScrollRect sr_Scroll;

	public RectTransform rtf_Content;

	public VerticalLayoutGroup vlg_Content;

	public ObtainItem prefab_Obtain;

	private List<ObtainItem> msgs = new List<ObtainItem>();

	private float height;

	private float top;

	private float bottom;

	private float spacingY;

	private float time = 0.5f;

	private bool pointerEnter;

	private static readonly ProfilerMarker sInitMsg = new ProfilerMarker("ObtainItemList.InitMsg");

	private Coroutine _FadeIn;

	private Coroutine _FadeOut;

	public bool PointerEntered => pointerEnter;

	protected override void Awake()
	{
		base.Awake();
		cgp_List = base.transform.parent.GetOrAddComponent<CanvasGroup>();
		sr_Scroll = GetComponent<ScrollRect>();
	}

	private void Start()
	{
		prefab_Obtain.gameObject.SetActive(value: false);
		height = prefab_Obtain.GetComponent<RectTransform>().rect.height;
		top = vlg_Content.padding.top;
		bottom = vlg_Content.padding.bottom;
		spacingY = vlg_Content.spacing;
		cgp_List.alpha = 0f;
	}

	public void InitMsg(string msg, string title = "", ItemPrototype createItem = null)
	{
		using (sInitMsg.Auto())
		{
			ObtainItem obtainItem = null;
			bool flag = false;
			if (msgs.Count >= 10 && msgs[0] != null)
			{
				flag = true;
				obtainItem = msgs[0];
				msgs.Remove(obtainItem);
				obtainItem.transform.SetAsLastSibling();
			}
			if (!flag)
			{
				for (int i = 0; i < msgs.Count; i++)
				{
					obtainItem = msgs[i];
					if (!obtainItem.gameObject.activeSelf)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				obtainItem = Object.Instantiate(prefab_Obtain, rtf_Content);
			}
			obtainItem.SetContent(msg, title, createItem);
			obtainItem.SetActivate(active: true);
			msgs.Add(obtainItem);
			LayoutRebuilder.ForceRebuildLayoutImmediate(rtf_Content);
			sr_Scroll.verticalNormalizedPosition = 0f;
		}
	}

	private void OnDestroy()
	{
		ClearMsgs();
	}

	private void ClearMsgs()
	{
		for (int i = 0; i < msgs.Count; i++)
		{
			if (msgs[i].gameObject != null)
			{
				Object.Destroy(msgs[i].gameObject);
			}
		}
		msgs.Clear();
	}

	public void PlayerBattling(bool battling)
	{
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		QuestRewardView questRewardView = FormManager.Instance.GetForm(FormType.FORM_TYPE_QUESTREWARDVIEW) as QuestRewardView;
		if (questRewardView != null)
		{
			questRewardView.OnPointerEnter();
		}
		pointerEnter = true;
		if (_FadeOut != null)
		{
			StopCoroutine(_FadeOut);
		}
		_FadeIn = StartCoroutine(FadeIn());
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		QuestRewardView questRewardView = FormManager.Instance.GetForm(FormType.FORM_TYPE_QUESTREWARDVIEW) as QuestRewardView;
		if (questRewardView != null)
		{
			questRewardView.OnPointerExit();
		}
		pointerEnter = false;
		if (_FadeIn != null)
		{
			StopCoroutine(_FadeIn);
		}
		_FadeOut = StartCoroutine(FadeOut());
	}

	private IEnumerator FadeIn()
	{
		if (pointerEnter)
		{
			sr_Scroll.enabled = true;
			sr_Scroll.transform.GetChild(0).SetActivate(active: true);
			float timer = 0f;
			while (timer <= time)
			{
				timer += Time.deltaTime;
				cgp_List.alpha = Mathf.Lerp(0f, 1f, timer / time);
				yield return null;
			}
			cgp_List.alpha = 1f;
		}
	}

	private IEnumerator FadeOut()
	{
		if (!pointerEnter)
		{
			float timer = 0f;
			while (timer <= time)
			{
				timer += Time.deltaTime;
				cgp_List.alpha = Mathf.Lerp(1f, 0f, timer / time);
				yield return null;
			}
			cgp_List.alpha = 0f;
			sr_Scroll.enabled = false;
			sr_Scroll.transform.GetChild(0).SetActivate(active: false);
		}
	}
}
