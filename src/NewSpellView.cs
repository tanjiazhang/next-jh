using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NewSpellView : Form
{
	public class NewSpllInfo
	{
		public LearnNewType learnNewType;

		public string strIcon;

		public string strName;

		public bool mbFirst;

		public float waitingTime;

		public int talentId;

		public NewSpllInfo(LearnNewType _learnNewType, string _strIcon, string _strName, bool _mbFirst, int _talentId = 0)
		{
			learnNewType = _learnNewType;
			strIcon = _strIcon;
			strName = _strName;
			mbFirst = _mbFirst;
			waitingTime = 0f;
			talentId = _talentId;
		}
	}

	private static float timeTween = 2f;

	private static float timeInterval = 1f;

	private float timelastTipStartShow;

	private static float tweenYRange = 4f;

	private Vector3 _origLocPosAttriTipText;

	public Transform _templeteNewSpellInfo;

	private List<Transform> _newSpellInfoTotalList = new List<Transform>();

	private List<Transform> _newSpellInfoUsefulList = new List<Transform>();

	private List<NewSpllInfo> _waitingNewSpellInfo = new List<NewSpllInfo>();

	protected override void OnOpen()
	{
		base.OnOpen();
		_newSpellInfoTotalList = new List<Transform>();
		_newSpellInfoUsefulList = new List<Transform>();
		_waitingNewSpellInfo = new List<NewSpllInfo>();
		timelastTipStartShow = 0f;
		_templeteNewSpellInfo.gameObject.SetActive(value: false);
		_origLocPosAttriTipText = _templeteNewSpellInfo.GetComponent<RectTransform>().localPosition;
		base.gameObject.SetActive(value: true);
	}

	protected override void Update()
	{
		base.Update();
		if (_waitingNewSpellInfo.Count <= 0)
		{
			return;
		}
		if (_waitingNewSpellInfo[0].mbFirst)
		{
			OnShowInfo(_waitingNewSpellInfo[0]);
			return;
		}
		_waitingNewSpellInfo[0].waitingTime = Time.time - timelastTipStartShow;
		if (_waitingNewSpellInfo[0].waitingTime >= timeInterval)
		{
			OnShowInfo(_waitingNewSpellInfo[0]);
		}
	}

	public void AddToWaiting(LearnNewType _learnNewType, int _learnId)
	{
		NewSpllInfo newSpllInfo = null;
		switch (_learnNewType)
		{
		case LearnNewType.LNT_SPELL_UNDERSTANG:
		case LearnNewType.LNT_SPELL_LEARN:
		case LearnNewType.LNT_SPELL_JINGJIE:
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(_learnId);
			if (spellProtype == null)
			{
				return;
			}
			newSpllInfo = new NewSpllInfo(_learnNewType, spellProtype.icon, SpellPrototype.GetNameStr(_learnId), _newSpellInfoTotalList.Count == _newSpellInfoUsefulList.Count);
			break;
		}
		case LearnNewType.LNT_TALENT:
		{
			Talentprotype infoById = Talentprotype.GetInfoById(_learnId);
			if (infoById == null)
			{
				return;
			}
			newSpllInfo = new NewSpllInfo(_learnNewType, infoById.icon, Stringlang.GetStr(infoById.name), _newSpellInfoTotalList.Count == _newSpellInfoUsefulList.Count, _learnId);
			break;
		}
		}
		if (newSpllInfo != null)
		{
			_waitingNewSpellInfo.Add(newSpllInfo);
		}
	}

	private void OnShowInfo(NewSpllInfo _newSpellInfo)
	{
		_waitingNewSpellInfo.Remove(_newSpellInfo);
		if (_newSpellInfoUsefulList.Count == 0)
		{
			Transform item = CreateSingleTip(_templeteNewSpellInfo);
			_newSpellInfoTotalList.Add(item);
			_newSpellInfoUsefulList.Add(item);
		}
		Transform _tip = _newSpellInfoUsefulList[0];
		ShowObj(_tip, isShow: true);
		_newSpellInfoUsefulList.RemoveAt(0);
		Transform transform = _tip.Find("understandSpellBg");
		Transform transform2 = _tip.Find("learnSpellBg");
		Transform transform3 = _tip.Find("jingjieBg");
		Transform transform4 = _tip.Find("talentBg");
		Transform transform5 = _tip.Find("learnXinfaBg");
		Transform transform6 = _tip.Find("upXinfaBg");
		Image component = _tip.Find("icon").GetComponent<Image>();
		Transform transform7 = _tip.Find("iconbk");
		Text component2 = _tip.Find("name").GetComponent<Text>();
		Transform transform8 = _tip.Find("bk (1)");
		Text component3 = transform4.Find("talentDesc").GetComponent<Text>();
		Text component4 = transform4.Find("talentName").GetComponent<Text>();
		transform.gameObject.SetActive(value: false);
		transform2.gameObject.SetActive(value: false);
		transform3.gameObject.SetActive(value: false);
		transform4.gameObject.SetActive(value: false);
		transform5.gameObject.SetActive(value: false);
		transform6.gameObject.SetActive(value: false);
		component2.text = _newSpellInfo.strName;
		component.sprite = Tools.GetIconSprite(IconType.IT_SPELL, _newSpellInfo.strIcon);
		component.gameObject.SetActive(value: true);
		transform7.gameObject.SetActive(value: true);
		transform8.gameObject.SetActive(value: true);
		component2.gameObject.SetActive(value: true);
		switch (_newSpellInfo.learnNewType)
		{
		case LearnNewType.LNT_SPELL_UNDERSTANG:
			transform.gameObject.SetActive(value: true);
			break;
		case LearnNewType.LNT_SPELL_LEARN:
			transform2.gameObject.SetActive(value: true);
			break;
		case LearnNewType.LNT_SPELL_JINGJIE:
			transform3.gameObject.SetActive(value: true);
			break;
		case LearnNewType.LNT_TALENT:
			transform4.gameObject.SetActive(value: true);
			component3.text = Talentprotype.GetDesc(_newSpellInfo.talentId);
			component4.text = _newSpellInfo.strName;
			component2.gameObject.SetActive(value: false);
			transform8.gameObject.SetActive(value: false);
			component.gameObject.SetActive(value: false);
			transform7.gameObject.SetActive(value: false);
			break;
		case LearnNewType.LNT_XINFA:
			transform5.gameObject.SetActive(value: true);
			break;
		case LearnNewType.LNT_XINFA_UP:
			transform6.gameObject.SetActive(value: true);
			break;
		}
		timelastTipStartShow = Time.time;
		_tip.SetAsLastSibling();
		RectTransform component5 = _tip.GetComponent<RectTransform>();
		Sequence sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		Tweener t = component5.DOMoveY(component5.position.y + tweenYRange, timeTween);
		sequence.Append(t);
		sequence.OnComplete(delegate
		{
			ShowAttriTipComplete(_tip);
		});
	}

	private void ShowAttriTipComplete(Transform _tip)
	{
		_newSpellInfoUsefulList.Add(_tip);
		_tip.GetComponent<RectTransform>().localPosition = _origLocPosAttriTipText;
		ShowObj(_tip, isShow: false);
	}

	private Transform CreateSingleTip(Transform tipTemp)
	{
		Transform obj = Object.Instantiate(tipTemp);
		obj.transform.SetParent(base.transform, worldPositionStays: false);
		obj.gameObject.SetActive(value: true);
		return obj.transform;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_NEWSPELL_VIEW;
	}

	public void OnClickClose()
	{
		Close();
	}
}
