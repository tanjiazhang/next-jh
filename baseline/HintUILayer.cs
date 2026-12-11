using System.Collections;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using Unity.Profiling;
using UnityEngine;

public class HintUILayer : UILayerStack
{
	private static HintUILayer mInstance = null;

	private const int QueueSize = 10;

	private Queue<BubblingBox> lstRefBox = new Queue<BubblingBox>();

	public ObjectPoolBase<BubblingBox> _ObjectBubblingBox = new ObjectPoolBase<BubblingBox>(CreatePoolFunc.CreateBubblingBox, CreatePoolFunc.EnterFunc, CreatePoolFunc.DeleteForm);

	public ObjectPoolBase<HeadTip> _ObjectHeadTip = new ObjectPoolBase<HeadTip>(CreatePoolFunc.CreateHeadTip, CreatePoolFunc.EnterFuncHeadTip, CreatePoolFunc.DeleteForm);

	public ObjectPoolBase<PickItemTip> _ObjectPickItemTip = new ObjectPoolBase<PickItemTip>(CreatePoolFunc.CreatePickItemTip, CreatePoolFunc.EnterFunc, CreatePoolFunc.DeleteForm);

	private BubblingBoxOnlyOne m_BubblingBoxOnlyOne;

	private QuestRewardView _rewardView;

	private static readonly ProfilerMarker sPopGetItemMsg = new ProfilerMarker("PopGetItemMsg");

	[HideInInspector]
	public string oldText = "";

	private List<MsgStruct> m_lstMsg = new List<MsgStruct>();

	private bool m_started;

	public static HintUILayer Instance => mInstance;

	private void Awake()
	{
		mInstance = this;
	}

	public void DeQueue()
	{
		if (lstRefBox.Count != 0)
		{
			BubblingBox bubblingBox = lstRefBox.Dequeue();
			_ = bubblingBox != null;
			_ObjectBubblingBox.FreeObj(bubblingBox);
		}
	}

	public void PopGetItemMsg(string msg, string title = "", ItemPrototype item = null)
	{
		using (sPopGetItemMsg.Auto())
		{
			if (!(MainView.instance != null) || !MainView.instance.hideLeftItemTip)
			{
				if (_rewardView == null && MonoSingleton<ObtainItemList>.InstanceInitialized() && !MonoSingleton<ObtainItemList>.Instance.PointerEntered)
				{
					_rewardView = Instance.FindOrElsePushForm("QuestRewardView") as QuestRewardView;
				}
				if (_rewardView != null && MonoSingleton<ObtainItemList>.InstanceInitialized() && !MonoSingleton<ObtainItemList>.Instance.PointerEntered)
				{
					QuestMsg questMsg = new QuestMsg();
					questMsg.msg = msg;
					questMsg.title = title;
					questMsg.item = item;
					_rewardView.Init(questMsg);
				}
				if (MonoSingleton<ObtainItemList>.InstanceInitialized())
				{
					MonoSingleton<ObtainItemList>.Instance.InitMsg(msg, title, item);
				}
			}
		}
	}

	public void Close()
	{
		while (lstRefBox.Count > 0)
		{
			DeQueue();
		}
		lstRefBox.Clear();
		while (HeadTip.headTipList.Count > 0)
		{
			_ObjectHeadTip.FreeObj(HeadTip.headTipList.Dequeue());
		}
		HeadTip.headTipList.Clear();
		_ObjectHeadTip.Release();
		_ObjectBubblingBox.Release();
		_ObjectPickItemTip.Release();
		if (m_BubblingBoxOnlyOne != null)
		{
			Object.DestroyImmediate(m_BubblingBoxOnlyOne.gameObject);
			m_BubblingBoxOnlyOne = null;
		}
	}

	public void PopMsgBox(string text, bool bquest = false, bool isPop = false)
	{
		Tools.ShowItemUsedPop(text);
	}

	public IEnumerator WaitExc(bool bquest = false)
	{
		m_started = true;
		MsgStruct msgStruct = m_lstMsg[0];
		if (!string.IsNullOrEmpty(msgStruct.text))
		{
			BubblingBox bubblingBox = _ObjectBubblingBox.CreateObj();
			lstRefBox.Enqueue(bubblingBox);
			bubblingBox.transform.parent = base.gameObject.transform;
			bubblingBox.Open();
			bubblingBox.ShowBox(msgStruct.text, msgStruct.isquest);
			bubblingBox.gameObject.GetComponent<Canvas>().sortingOrder = 1000;
			if (msgStruct.isquest)
			{
				yield return new WaitForSeconds(3f);
			}
			else
			{
				yield return new WaitForSeconds(0.4f);
			}
		}
		if (m_lstMsg.Count > 0)
		{
			m_lstMsg.RemoveAt(0);
		}
		if (m_lstMsg.Count > 0)
		{
			yield return WaitExc();
		}
		m_started = false;
	}

	public void CloseAllMsgBox()
	{
		m_lstMsg.Clear();
	}

	public void PopMsgBox(string text, Color color, float x = 0f, float y = 0f)
	{
		if (m_BubblingBoxOnlyOne == null)
		{
			m_BubblingBoxOnlyOne = CreatePoolFunc.CreateBubblingBoxOne();
		}
		m_BubblingBoxOnlyOne.gameObject.layer = FormManager.Instance.ActiveLayerMask;
		m_BubblingBoxOnlyOne.transform.localPosition = new Vector3(x, y, 0f);
		m_BubblingBoxOnlyOne.ShowBox(text, color, isShowTips1: false);
	}

	public void PopFightValueBox(int value)
	{
	}

	public void PopHeadTip(HeadTipType type, string des, Vector3 vFrom, Vector3 toPos, NUMColor color, bool isHero)
	{
		if (!IsTopmostFormInShowByType(FormType.FORM_TYPE_LOADING))
		{
			HeadTip headTip = _ObjectHeadTip.CreateObj();
			headTip.gameObject.transform.parent = null;
			headTip.NumColor = color;
			headTip.Description = des;
			headTip.Type = type;
			headTip.gameObject.SetActive(value: true);
			headTip.Begin(vFrom, toPos, isHero);
			HeadTip.headTipList.Enqueue(headTip);
			if (HeadTip.headTipList.Count > 15)
			{
				_ObjectHeadTip.FreeObj(HeadTip.headTipList.Dequeue());
			}
		}
	}

	public void PopItemTip(string des, Vector3 vFrom, float to, Color color, float posTime, float alphaTime)
	{
		PickItemTip pickItemTip = _ObjectPickItemTip.CreateObj();
		pickItemTip.m_color = color;
		pickItemTip.m_TextMesh.text = des;
		pickItemTip.gameObject.transform.position = vFrom;
		pickItemTip.Open();
		Vector3 to2 = new Vector3(vFrom.x, vFrom.y + to, vFrom.z);
		pickItemTip.Begin(to2, alphaTime, posTime);
	}

	public override void PushForm(Form f)
	{
		if (f.GetFormType() == FormType.FORM_TYPE_BAG_TIP_VIEW)
		{
			f.IsMainLayerForm = true;
		}
		base.PushForm(f);
	}
}
