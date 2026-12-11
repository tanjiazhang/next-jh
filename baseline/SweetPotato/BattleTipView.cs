using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class BattleTipView : Form
{
	private class AttriChangeInfo
	{
		public bool mbFirst;

		public float waitingTime;

		public long targetGuid;

		public long attackerGuid;

		public MPEventArgs args;

		public AttriChangeType attriChangeType;

		public Transform tip;

		public long tipGuid;

		public Vector2 randomOffset;
	}

	private class TipInfo
	{
		public bool mbFirst;

		public float waitingTime;

		public long tipGuid;

		public int strUniqueId;

		public string strTipInfo;

		public AttriChangeType attriChangeType;

		public int num;

		public Transform tip;

		public Vector2 randomOffset;
	}

	public static BattleTipView m_Instance = null;

	private static float normalTweenTime = 0.9f;

	private static float tweenTime = 0.36f;

	private static float tweenYRange = 4f;

	private static float tweenXRange = 1.3f;

	private static Vector3 tweenScaleStart = new Vector3(0.5f, 0.5f, 0.5f);

	private static Vector2 offsetAttriTip = new Vector2(0f, 0f);

	private Transform _templeteAttriTip;

	private List<Transform> _attriTipTotalList;

	private List<Transform> _attriTipUsefulList;

	private List<AttriChangeInfo> _usingAttriTipInfo;

	private Vector3 _origLocPosAttriTipText;

	private Dictionary<long, List<AttriChangeInfo>> _waitingAttriTipInfoCache;

	private static Vector2 offsetAttriTipImage = new Vector2(90f, 0f);

	private Transform _templeteAttriTipImage;

	private List<Transform> _attriTipImageTotalList;

	private List<Transform> _attriTipImageUsefulList;

	private List<TipInfo> _usingAttriTipImageInfo;

	private Vector3 _origLocPosAttriTipImageText;

	private Dictionary<long, List<TipInfo>> _totalAttriTipImageInfoCache;

	private Dictionary<long, List<TipInfo>> _waitingAttriTipImageInfoCache;

	private static Color colorCenterTip = new Color(0.88235295f, 0.7921569f, 57f / 85f, 1f);

	private Transform _templeteCenterTip;

	private List<Transform> _centerTipTotalList;

	private List<Transform> _centerTipUsefulList;

	private List<TipInfo> _waitingCenterTipCache;

	private static Vector2 offsetBuffTip = new Vector2(0f, 0f);

	private static Color colorBuffTip0 = new Color(82f / 85f, 19f / 51f, 1f, 1f);

	private static Color colorBuffTip1 = new Color(0.015686275f, 0.95686275f, 37f / 51f, 1f);

	private static Color colorBuffTip2 = new Color(1f, 0.7019608f, 0.1254902f, 1f);

	private Transform _templeteBuffTip;

	private List<Transform> _buffTipTotalList;

	private List<Transform> _buffTipUsefulList;

	private List<TipInfo> _usingBuffTipInfo;

	private Vector3 _origLocPosBuffTipText;

	private Dictionary<long, List<TipInfo>> _totalBuffTipInfoCache;

	private Dictionary<long, List<TipInfo>> _waitingBuffTipInfoCache;

	private Transform _CastSureInfo;

	private Transform _ZengYi;

	private Transform _JianYi;

	private Transform _CastSureTile;

	private Transform _SpellTip;

	private Vector3 _origLocPosSpellTipText;

	private int _spellTipGuid;

	private static Vector2 offsetSpellTip = new Vector2(0f, 0f);

	private Vector2 tweenImageOrigAnchorPos;

	[Space]
	[SerializeField]
	private int imageTextRange = 50;

	[SerializeField]
	private float imageTextTotalShowTime = 1f;

	[SerializeField]
	private float imageTextMoveTime = 0.6f;

	[SerializeField]
	private float imageTextExpandScale = 1.2f;

	[SerializeField]
	private float imageTextExpandScaleTime = 0.2f;

	[SerializeField]
	private float imageTextNormalScale = 1f;

	[SerializeField]
	private float imageTextNormalScaleTime = 0.2f;

	[Space]
	[Space]
	[SerializeField]
	private int normalTextRange = 30;

	[SerializeField]
	private float normalTextTotalShowTime = 1f;

	[SerializeField]
	private float normalTextMoveTime = 0.6f;

	[SerializeField]
	private float normalTextExpandScale = 3.5f;

	[SerializeField]
	private float normalTextExpandScaleTime = 0.2f;

	[SerializeField]
	private float normalTextNormalScale = 1f;

	[SerializeField]
	private float normalTextNormalScaleTime = 0.2f;

	public static bool forceShowTips = false;

	public float GetTimeIntervalByCount(int waitingCount)
	{
		if (waitingCount <= 5)
		{
			return 0.2f;
		}
		return 1f / (float)waitingCount;
	}

	protected override void Awake()
	{
		base.Awake();
		m_Instance = this;
		imageTextRange = 40;
		imageTextTotalShowTime = 0.3f;
		imageTextMoveTime = 0.8f;
		imageTextExpandScale = 1.5f;
		imageTextExpandScaleTime = 0.3f;
		imageTextNormalScale = 1.2f;
		imageTextNormalScaleTime = 0.4f;
		normalTextRange = 30;
		normalTextTotalShowTime = 0.2f;
		normalTextMoveTime = 0.6f;
		normalTextExpandScale = 3.5f;
		normalTextExpandScaleTime = 0.2f;
		normalTextNormalScale = 1f;
		normalTextNormalScaleTime = 0.2f;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		_attriTipTotalList = new List<Transform>();
		_attriTipUsefulList = new List<Transform>();
		_usingAttriTipInfo = new List<AttriChangeInfo>();
		_waitingAttriTipInfoCache = new Dictionary<long, List<AttriChangeInfo>>();
		_templeteAttriTip = base.transform.Find("attriTip");
		_origLocPosAttriTipText = _templeteAttriTip.Find("grid").GetComponent<RectTransform>().localPosition;
		_attriTipTotalList.Clear();
		_attriTipUsefulList.Clear();
		_waitingAttriTipInfoCache.Clear();
		ShowObj(_templeteAttriTip, isShow: false);
		_attriTipImageTotalList = new List<Transform>();
		_attriTipImageUsefulList = new List<Transform>();
		_usingAttriTipImageInfo = new List<TipInfo>();
		_totalAttriTipImageInfoCache = new Dictionary<long, List<TipInfo>>();
		_waitingAttriTipImageInfoCache = new Dictionary<long, List<TipInfo>>();
		_templeteAttriTipImage = base.transform.Find("attriTipImage");
		_origLocPosAttriTipImageText = _templeteAttriTipImage.Find("image").GetComponent<RectTransform>().localPosition;
		_attriTipImageTotalList.Clear();
		_attriTipImageUsefulList.Clear();
		_totalAttriTipImageInfoCache.Clear();
		_waitingAttriTipImageInfoCache.Clear();
		ShowObj(_templeteAttriTipImage, isShow: false);
		_centerTipTotalList = new List<Transform>();
		_centerTipUsefulList = new List<Transform>();
		_waitingCenterTipCache = new List<TipInfo>();
		_templeteCenterTip = base.transform.Find("centerTip");
		_centerTipTotalList.Clear();
		_centerTipUsefulList.Clear();
		_waitingCenterTipCache.Clear();
		ShowObj(_templeteCenterTip, isShow: false);
		_buffTipTotalList = new List<Transform>();
		_buffTipUsefulList = new List<Transform>();
		_usingBuffTipInfo = new List<TipInfo>();
		_totalBuffTipInfoCache = new Dictionary<long, List<TipInfo>>();
		_waitingBuffTipInfoCache = new Dictionary<long, List<TipInfo>>();
		_templeteBuffTip = base.transform.Find("buffTip");
		_origLocPosBuffTipText = _templeteBuffTip.Find("text").GetComponent<RectTransform>().localPosition;
		_buffTipTotalList.Clear();
		_buffTipUsefulList.Clear();
		_totalBuffTipInfoCache.Clear();
		_waitingBuffTipInfoCache.Clear();
		_templeteBuffTip.Find("text").GetComponent<RectTransform>().localScale = tweenScaleStart;
		ShowObj(_templeteBuffTip, isShow: false);
		_CastSureInfo = base.transform.Find("castSureInfo");
		_ZengYi = _CastSureInfo.transform.Find("zengyi");
		_JianYi = _CastSureInfo.transform.Find("jianyi");
		ShowObj(_CastSureInfo, isShow: false);
		_CastSureTile = base.transform.Find("castSureTile");
		ShowObj(_CastSureTile, isShow: false);
		_SpellTip = base.transform.Find("spellTip");
		_origLocPosSpellTipText = _SpellTip.Find("text").GetComponent<RectTransform>().localPosition;
		tweenImageOrigAnchorPos = _SpellTip.Find("Image").GetComponent<RectTransform>().anchoredPosition;
		ShowObj(_SpellTip, isShow: false);
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	public void ShowImageOnly(FlagAttackResult flagAttackResult, UnitController target)
	{
		if (!GameSaving.Instance.hideAttriTip && !(target == null))
		{
			int num = 0;
			if (HasFlagDamageResult((uint)flagAttackResult, 16u))
			{
				string strTip = "dianxue";
				OnAddAttriTipImageEvent(target.guid, 16, strTip, num, AttriChangeType.ReduceHp);
			}
			if (HasFlagDamageResult((uint)flagAttackResult, 32u))
			{
				string strTip2 = "fengmai";
				OnAddAttriTipImageEvent(target.guid, 32, strTip2, num, AttriChangeType.ReduceHp);
			}
			if (HasFlagDamageResult((uint)flagAttackResult, 64u))
			{
				string strTip3 = "hunluan";
				OnAddAttriTipImageEvent(target.guid, 64, strTip3, num, AttriChangeType.ReduceHp);
			}
			if (HasFlagDamageResult((uint)flagAttackResult, 128u))
			{
				string strTip4 = "xuanyun";
				OnAddAttriTipImageEvent(target.guid, 128, strTip4, num, AttriChangeType.ReduceHp);
			}
			if (HasFlagDamageResult((uint)flagAttackResult, 256u))
			{
				string strTip5 = "zhixing";
				OnAddAttriTipImageEvent(target.guid, 256, strTip5, num, AttriChangeType.ReduceHp);
			}
			if (HasFlagDamageResult((uint)flagAttackResult, 512u))
			{
				string strTip6 = "chenmo";
				OnAddAttriTipImageEvent(target.guid, 512, strTip6, num, AttriChangeType.ReduceHp);
			}
			if (HasFlagDamageResult((uint)flagAttackResult, 1024u))
			{
				string strTip7 = "zouhuorumo";
				OnAddAttriTipImageEvent(target.guid, 1024, strTip7, num, AttriChangeType.ReduceHp);
			}
			if (HasFlagDamageResult((uint)flagAttackResult, 2048u))
			{
				string strTip8 = "qusan";
				OnAddAttriTipImageEvent(target.guid, 2048, strTip8, num, AttriChangeType.ReduceHp);
			}
		}
	}

	protected override void Update()
	{
		base.Update();
		if (_usingAttriTipInfo != null)
		{
			foreach (AttriChangeInfo item in _usingAttriTipInfo)
			{
				if (item != null && item.tip != null && item.tipGuid != 0L)
				{
					Tools.SetUIPosWithUnitTop2d(item.tip.GetComponent<RectTransform>(), item.tipGuid, UnitPosType.UNIT_TOP, offsetAttriTip + item.randomOffset);
				}
			}
		}
		if (_usingAttriTipImageInfo != null)
		{
			foreach (TipInfo item2 in _usingAttriTipImageInfo)
			{
				if (item2 != null && item2.tip != null && item2.tipGuid != 0L)
				{
					Tools.SetUIPosWithUnitTop2d(item2.tip.GetComponent<RectTransform>(), item2.tipGuid, UnitPosType.UNIT_TOP, offsetAttriTipImage + item2.randomOffset);
				}
			}
		}
		if (CameraController.Instance != null && !CameraController.Instance.IsCameraActivityFinish(mbIncludeShake: false))
		{
			return;
		}
		if (_waitingAttriTipInfoCache != null)
		{
			foreach (KeyValuePair<long, List<AttriChangeInfo>> item3 in _waitingAttriTipInfoCache)
			{
				if (item3.Value == null || item3.Value.Count == 0)
				{
					continue;
				}
				if (item3.Value[0].mbFirst)
				{
					ChangeAttri(item3.Value[0]);
					continue;
				}
				item3.Value[0].waitingTime += Time.deltaTime;
				if (item3.Value[0].waitingTime >= GetTimeIntervalByCount(item3.Value.Count))
				{
					ChangeAttri(item3.Value[0]);
				}
			}
		}
		if (_waitingAttriTipImageInfoCache != null)
		{
			foreach (KeyValuePair<long, List<TipInfo>> item4 in _waitingAttriTipImageInfoCache)
			{
				if (item4.Value == null || item4.Value.Count == 0)
				{
					continue;
				}
				if (item4.Value[0].mbFirst)
				{
					OnShowAttriTipImage(item4.Value[0]);
					continue;
				}
				item4.Value[0].waitingTime += Time.deltaTime;
				if (item4.Value[0].waitingTime >= GetTimeIntervalByCount(item4.Value.Count))
				{
					OnShowAttriTipImage(item4.Value[0]);
				}
			}
		}
		if (_waitingBuffTipInfoCache != null)
		{
			foreach (KeyValuePair<long, List<TipInfo>> item5 in _waitingBuffTipInfoCache)
			{
				if (item5.Value == null || item5.Value.Count == 0)
				{
					continue;
				}
				if (item5.Value[0].mbFirst)
				{
					OnShowBuffTip(item5.Value[0]);
					continue;
				}
				item5.Value[0].waitingTime += Time.deltaTime;
				if (item5.Value[0].waitingTime >= GetTimeIntervalByCount(item5.Value.Count))
				{
					OnShowBuffTip(item5.Value[0]);
				}
			}
		}
		if (_waitingCenterTipCache == null || _waitingCenterTipCache.Count == 0 || _waitingCenterTipCache[0] == null)
		{
			return;
		}
		if (_waitingCenterTipCache[0].mbFirst)
		{
			OnShowCenterTip(_waitingCenterTipCache[0]);
			return;
		}
		_waitingCenterTipCache[0].waitingTime += Time.deltaTime;
		if (_waitingCenterTipCache[0].waitingTime >= GetTimeIntervalByCount(_waitingCenterTipCache.Count))
		{
			OnShowCenterTip(_waitingCenterTipCache[0]);
		}
	}

	public bool IsAllAttriChangeTipFinish()
	{
		if (MPEventManager.Instance.HasTypeInEventsQueue(MPETypes.SHOW_HP_CHANGE))
		{
			return false;
		}
		if (MPEventManager.Instance.HasTypeInEventsQueue(MPETypes.SHOW_MP_CHANGE))
		{
			return false;
		}
		bool flag = false;
		if (_attriTipTotalList.Count == _attriTipUsefulList.Count)
		{
			foreach (KeyValuePair<long, List<AttriChangeInfo>> item in _waitingAttriTipInfoCache)
			{
				if (item.Value.Count != 0)
				{
					return false;
				}
			}
			flag = true;
		}
		bool flag2 = false;
		if (_attriTipImageTotalList.Count == _attriTipImageUsefulList.Count)
		{
			foreach (KeyValuePair<long, List<TipInfo>> item2 in _waitingAttriTipImageInfoCache)
			{
				if (item2.Value.Count != 0)
				{
					return false;
				}
			}
			flag2 = true;
		}
		bool flag3 = false;
		if (_buffTipTotalList.Count == _buffTipUsefulList.Count)
		{
			foreach (KeyValuePair<long, List<TipInfo>> item3 in _waitingBuffTipInfoCache)
			{
				if (item3.Value.Count != 0)
				{
					return false;
				}
			}
			flag3 = true;
		}
		if (flag && flag2 && flag3)
		{
			return true;
		}
		return false;
	}

	public void ClearAllTipFinish()
	{
		_waitingAttriTipInfoCache.Clear();
		_totalAttriTipImageInfoCache.Clear();
		_waitingAttriTipImageInfoCache.Clear();
		_totalBuffTipInfoCache.Clear();
		_waitingBuffTipInfoCache.Clear();
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (WorldManager.Instance.m_IsInJuQing && !forceShowTips)
		{
			return false;
		}
		if (base.OnMPEventHandler(args))
		{
			switch (args.Type)
			{
			case MPETypes.SHOW_HP_CHANGE:
			case MPETypes.SHOW_MP_CHANGE:
				OnAddAttriChangeEvent(args);
				break;
			case MPETypes.SHOW_CAST_SUREINFO:
				OnShowCastSureInfo(args);
				break;
			case MPETypes.CLOSE_CAST_SUREINFO:
				OnCloseCastSureInfo();
				break;
			case MPETypes.CANCEL_CLOSE_CAST_SUREINFO:
				OnCancelCloseCastSureInfo();
				break;
			case MPETypes.SHOW_CENTERTIP:
				OnAddCenterTipEvent(args);
				break;
			case MPETypes.SHOW_BUFFTIP:
				OnAddBuffTipEvent(args);
				break;
			case MPETypes.SHOW_SPELLTIP:
				OnShowSpellTip(args);
				break;
			}
			return true;
		}
		return false;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_BATTLETIP;
	}

	private Transform CreateSingleTip(Transform tipTemp)
	{
		Transform obj = Object.Instantiate(tipTemp);
		obj.transform.SetParent(base.transform, worldPositionStays: false);
		obj.gameObject.SetActive(value: true);
		return obj.transform;
	}

	private void OnAddAttriChangeEvent(MPEventArgs args)
	{
		long uID = (long)args.UID;
		long.TryParse(args.Params[1].ToString(), out var result);
		UnitController unit = WorldManager.Instance.GetUnit(uID);
		if (unit == null || !unit.IsInSightCombat())
		{
			return;
		}
		AttriChangeInfo attriChangeInfo = new AttriChangeInfo();
		attriChangeInfo.waitingTime = 0f;
		attriChangeInfo.targetGuid = uID;
		attriChangeInfo.attackerGuid = result;
		attriChangeInfo.args = args;
		if (!_waitingAttriTipInfoCache.ContainsKey(uID))
		{
			_waitingAttriTipInfoCache.Add(uID, new List<AttriChangeInfo>());
		}
		attriChangeInfo.mbFirst = _waitingAttriTipInfoCache[uID].Count == 0;
		int num = (int)args.Params[0];
		switch (args.Type)
		{
		case MPETypes.SHOW_HP_CHANGE:
			if (num <= 0)
			{
				attriChangeInfo.attriChangeType = AttriChangeType.ReduceHp;
			}
			else
			{
				attriChangeInfo.attriChangeType = AttriChangeType.AddHp;
			}
			break;
		case MPETypes.SHOW_MP_CHANGE:
			if (num <= 0)
			{
				attriChangeInfo.attriChangeType = AttriChangeType.ReduceMP;
			}
			else
			{
				attriChangeInfo.attriChangeType = AttriChangeType.AddMp;
			}
			break;
		}
		_waitingAttriTipInfoCache[uID].Add(attriChangeInfo);
	}

	private void ChangeAttri(AttriChangeInfo attriChangeInfo)
	{
		_waitingAttriTipInfoCache[attriChangeInfo.targetGuid].Remove(attriChangeInfo);
		if (_attriTipUsefulList.Count == 0)
		{
			Transform item = CreateSingleTip(_templeteAttriTip);
			_attriTipTotalList.Add(item);
			_attriTipUsefulList.Add(item);
		}
		Transform tip = _attriTipUsefulList[0];
		switch (attriChangeInfo.attriChangeType)
		{
		case AttriChangeType.ReduceHp:
			OnShowHpReduceTip(tip, attriChangeInfo);
			break;
		case AttriChangeType.AddHp:
		case AttriChangeType.ReduceMP:
		case AttriChangeType.AddMp:
			OnShowAttriTip(tip, attriChangeInfo);
			break;
		}
	}

	private bool HasFlagDamageResult(uint m_nFlags, uint E1)
	{
		return (m_nFlags & E1) == E1;
	}

	private void OnShowHpReduceTip(Transform tip, AttriChangeInfo attriChangeInfo)
	{
		if (attriChangeInfo.args.Params.Count != 4)
		{
			return;
		}
		int num = (int)attriChangeInfo.args.Params[0];
		uint nFlags = (uint)attriChangeInfo.args.Params[2];
		switch ((TipType)attriChangeInfo.args.Params[3])
		{
		case TipType.WITH_IMAGE:
		{
			bool flag = false;
			string text = null;
			if (HasFlagDamageResult(nFlags, 4u))
			{
				text = "shanbi";
				if (flag)
				{
					num = 0;
				}
				flag = true;
				OnAddAttriTipImageEvent(attriChangeInfo.targetGuid, 4, text, num, attriChangeInfo.attriChangeType);
			}
			if (HasFlagDamageResult(nFlags, 8u))
			{
				text = "critical";
				if (flag)
				{
					num = 0;
				}
				flag = true;
				OnAddAttriTipImageEvent(attriChangeInfo.targetGuid, 8, text, num, attriChangeInfo.attriChangeType);
			}
			if (text != null)
			{
				_attriTipUsefulList.RemoveAt(0);
				ShowAttriTipComplete(tip, attriChangeInfo);
			}
			else if (text == null)
			{
				OnShowAttriTip(tip, attriChangeInfo);
			}
			break;
		}
		case TipType.ONLY_NUM:
			if (num != 0)
			{
				OnShowAttriTip(tip, attriChangeInfo);
				break;
			}
			_attriTipUsefulList.RemoveAt(0);
			ShowAttriTipComplete(tip, attriChangeInfo);
			break;
		case TipType.NO_TIP:
			_attriTipUsefulList.RemoveAt(0);
			ShowAttriTipComplete(tip, attriChangeInfo);
			break;
		}
	}

	private void OnShowAttriTip(Transform tip, AttriChangeInfo attriChangeInfo)
	{
		if (!(WorldManager.Instance.GetUnit(attriChangeInfo.targetGuid) == null))
		{
			_attriTipUsefulList.RemoveAt(0);
			attriChangeInfo.tip = tip;
			attriChangeInfo.tipGuid = attriChangeInfo.targetGuid;
			attriChangeInfo.randomOffset = GetRandomLocalPos(isImage: false);
			_usingAttriTipInfo.Add(attriChangeInfo);
			int num = (int)attriChangeInfo.args.Params[0];
			Tools.SetUIPosWithUnitTop2d(tip.GetComponent<RectTransform>(), attriChangeInfo.targetGuid, UnitPosType.UNIT_TOP, offsetAttriTip + attriChangeInfo.randomOffset);
			Transform transform = tip.Find("grid");
			RectTransform component = transform.GetComponent<RectTransform>();
			component.localScale = Vector3.one;
			ShowNumImage(attriChangeInfo.targetGuid, num, transform, attriChangeInfo.attriChangeType);
			ShowObj(tip, isShow: true);
			Sequence sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
			switch (attriChangeInfo.attriChangeType)
			{
			case AttriChangeType.ReduceHp:
			case AttriChangeType.ReduceMP:
			{
				Tweener t2 = component.DOMoveY(component.position.y + tweenYRange, normalTextMoveTime);
				Tweener t3 = component.DOScale(normalTextExpandScale, normalTextExpandScaleTime);
				Tweener t4 = component.DOScale(normalTextNormalScale, normalTextNormalScaleTime);
				sequence.Append(t2);
				sequence.Join(t3);
				sequence.Join(t4);
				sequence.AppendInterval(Mathf.Clamp(normalTextTotalShowTime - normalTextMoveTime, 0f, normalTextTotalShowTime));
				break;
			}
			case AttriChangeType.AddHp:
			case AttriChangeType.AddMp:
			{
				Tweener t = component.DOMoveY(component.position.y + tweenYRange, 0.54f);
				sequence.Append(t);
				break;
			}
			}
			sequence.OnComplete(delegate
			{
				ShowAttriTipComplete(tip, attriChangeInfo);
			});
		}
	}

	private void ShowAttriTipComplete(Transform _tip, AttriChangeInfo _attriChangeInfo)
	{
		_attriTipUsefulList.Add(_tip);
		_usingAttriTipInfo.Remove(_attriChangeInfo);
		_attriChangeInfo.tip = null;
		_attriChangeInfo.tipGuid = 0L;
		_tip.Find("grid").GetComponent<RectTransform>().localPosition = _origLocPosAttriTipText;
		ShowObj(_tip, isShow: false);
	}

	private void OnAddAttriTipImageEvent(long guid, int uniqueId, string strTip, int num, AttriChangeType attriChangeType)
	{
		if (!(WorldManager.Instance.GetUnit(guid) == null))
		{
			TipInfo tipInfo = new TipInfo();
			tipInfo.waitingTime = 0f;
			tipInfo.tipGuid = guid;
			tipInfo.strUniqueId = uniqueId;
			tipInfo.strTipInfo = strTip;
			tipInfo.num = num;
			tipInfo.attriChangeType = attriChangeType;
			if (!_totalAttriTipImageInfoCache.ContainsKey(tipInfo.tipGuid))
			{
				_totalAttriTipImageInfoCache.Add(tipInfo.tipGuid, new List<TipInfo>());
			}
			_totalAttriTipImageInfoCache[tipInfo.tipGuid].Add(tipInfo);
			if (!_waitingAttriTipImageInfoCache.ContainsKey(tipInfo.tipGuid))
			{
				_waitingAttriTipImageInfoCache.Add(tipInfo.tipGuid, new List<TipInfo>());
			}
			if (_waitingAttriTipImageInfoCache[tipInfo.tipGuid].Count == 0)
			{
				tipInfo.mbFirst = true;
			}
			else
			{
				tipInfo.mbFirst = false;
			}
			_waitingAttriTipImageInfoCache[tipInfo.tipGuid].Add(tipInfo);
		}
	}

	private void OnShowAttriTipImage(TipInfo tipInfo)
	{
		_waitingAttriTipImageInfoCache[tipInfo.tipGuid].Remove(tipInfo);
		if (WorldManager.Instance.GetUnit(tipInfo.tipGuid) == null)
		{
			return;
		}
		if (_attriTipImageUsefulList.Count == 0)
		{
			Transform item = CreateSingleTip(_templeteAttriTipImage);
			_attriTipImageTotalList.Add(item);
			_attriTipImageUsefulList.Add(item);
		}
		Transform _tip = _attriTipImageUsefulList[0];
		_attriTipImageUsefulList.RemoveAt(0);
		tipInfo.tip = _tip;
		tipInfo.randomOffset = GetRandomLocalPos(isImage: true);
		_usingAttriTipImageInfo.Add(tipInfo);
		Tools.SetUIPosWithUnitTop2d(_tip.GetComponent<RectTransform>(), tipInfo.tipGuid, UnitPosType.UNIT_TOP, offsetAttriTipImage + tipInfo.randomOffset);
		if (tipInfo.strTipInfo != null)
		{
			ShowObj(_tip, isShow: true);
			TextMeshProUGUI textMeshProUGUI = _tip.FindChildCustom<TextMeshProUGUI>("name");
			if (textMeshProUGUI != null)
			{
				switch ((FlagAttackResult)tipInfo.strUniqueId)
				{
				case FlagAttackResult.FLAG_RESULT_SHANBI:
					if (WorldManager.Instance.IsPlayer(tipInfo.tipGuid))
					{
						textMeshProUGUI.SetLocalText(LocalString.battleTip_1);
					}
					else
					{
						textMeshProUGUI.SetLocalText(LocalString.battleTip_2);
					}
					break;
				case FlagAttackResult.FLAG_RESULT_CRITICAL:
					if (WorldManager.Instance.IsPlayer(tipInfo.tipGuid))
					{
						textMeshProUGUI.SetLocalText(LocalString.battleTip_3);
					}
					else
					{
						textMeshProUGUI.SetLocalText(LocalString.battleTip_4);
					}
					break;
				case FlagAttackResult.FLAG_RESULT_DIANXUE:
					textMeshProUGUI.SetLocalText(LocalString.battleTip_5);
					break;
				case FlagAttackResult.FLAG_RESULT_FENGMAI:
					textMeshProUGUI.SetLocalText(LocalString.battleTip_6);
					break;
				case FlagAttackResult.FLAG_RESULT_HUNLUAN:
					textMeshProUGUI.SetLocalText(LocalString.battleTip_7);
					break;
				case FlagAttackResult.FLAG_RESULT_XUANYUN:
					textMeshProUGUI.SetLocalText(LocalString.battleTip_8);
					break;
				case FlagAttackResult.FLAG_RESULT_ZHIXING:
					textMeshProUGUI.SetLocalText(LocalString.battleTip_9);
					break;
				case FlagAttackResult.FLAG_RESULT_CHENMO:
					textMeshProUGUI.SetLocalText(LocalString.battleTip_10);
					break;
				case FlagAttackResult.FLAG_RESULT_ZOUHUORUMO:
					textMeshProUGUI.SetLocalText(LocalString.battleTip_11);
					break;
				case FlagAttackResult.FLAG_RESULT_QUSHAN:
					textMeshProUGUI.SetLocalText(LocalString.battleTip_12);
					break;
				default:
					textMeshProUGUI.SetLocalText("");
					break;
				}
			}
			Transform transform = _tip.Find("image");
			string strTipInfo = tipInfo.strTipInfo;
			if (strTipInfo == "critical" || strTipInfo == "shanbi")
			{
				if (WorldManager.Instance.IsPlayer(tipInfo.tipGuid))
				{
					transform.GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_FIGHT, tipInfo.strTipInfo + "_player");
				}
				else
				{
					transform.GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_FIGHT, tipInfo.strTipInfo);
				}
			}
			else
			{
				transform.GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_FIGHT, tipInfo.strTipInfo);
			}
			string text = "";
			switch (tipInfo.strTipInfo)
			{
			case "backhit":
			case "lianji":
			case "zhuiji":
			case "lianzhan":
				text = "sfx_tongyong_jueduishili";
				break;
			case "mianshang":
				text = "sfx_tongyong_jueduifangyu";
				break;
			}
			if (!string.IsNullOrEmpty(text))
			{
				Tools.PlayEffect(tipInfo.tipGuid, text + "|self|true");
			}
			Transform transform2 = transform.Find("grid");
			transform2.gameObject.SetActive(tipInfo.num != 0);
			if (tipInfo.num != 0)
			{
				ShowNumImage(tipInfo.tipGuid, tipInfo.num, transform2, tipInfo.attriChangeType, tipInfo.strUniqueId == 8);
				RectTransform component = transform2.GetComponent<RectTransform>();
				Sequence s = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
				switch (tipInfo.attriChangeType)
				{
				case AttriChangeType.ReduceHp:
				case AttriChangeType.ReduceMP:
				{
					Tweener t = component.DOScale(imageTextExpandScale, imageTextExpandScaleTime);
					Tweener t2 = component.DOScale(imageTextNormalScale, imageTextNormalScaleTime);
					s.Join(t);
					s.Join(t2);
					break;
				}
				}
			}
			RectTransform rectTransform = transform.GetComponent<Image>().rectTransform;
			Sequence sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
			Tweener t3 = rectTransform.DOMoveY(rectTransform.position.y + tweenYRange, imageTextMoveTime);
			sequence.Append(t3);
			sequence.AppendInterval(Mathf.Clamp(imageTextTotalShowTime - imageTextMoveTime, 0f, imageTextTotalShowTime));
			sequence.OnComplete(delegate
			{
				ShowAttriTipImageComplete(_tip, tipInfo);
			});
		}
		else
		{
			ShowAttriTipImageComplete(_tip, tipInfo);
		}
	}

	private void ShowAttriTipImageComplete(Transform _tip, TipInfo tipInfo)
	{
		_tip.Find("image").GetComponent<RectTransform>().localPosition = _origLocPosAttriTipImageText;
		_attriTipImageUsefulList.Add(_tip);
		_usingAttriTipImageInfo.Remove(tipInfo);
		tipInfo.tip = null;
		ShowObj(_tip, isShow: false);
	}

	private Vector3 GetRandomLocalPos(bool isImage)
	{
		int maxExclusive = (isImage ? imageTextRange : normalTextRange);
		int num = Random.Range(0, maxExclusive);
		return Random.insideUnitCircle.normalized * num;
	}

	private void OnAddCenterTipEvent(MPEventArgs args)
	{
		TipInfo tipInfo = new TipInfo();
		tipInfo.waitingTime = 0f;
		tipInfo.strTipInfo = (string)args.Params[0];
		if (_waitingCenterTipCache.Count == 0)
		{
			tipInfo.mbFirst = true;
		}
		else
		{
			tipInfo.mbFirst = false;
		}
		_waitingCenterTipCache.Add(tipInfo);
	}

	private void OnShowCenterTip(TipInfo tipInfo)
	{
		_waitingCenterTipCache.Remove(tipInfo);
		if (_centerTipUsefulList.Count == 0)
		{
			Transform item = CreateSingleTip(_templeteCenterTip);
			_centerTipTotalList.Add(item);
			_centerTipUsefulList.Add(item);
		}
		Transform _tip = _centerTipUsefulList[0];
		_tip.localPosition = Vector3.zero;
		_tip.Find("Text").GetComponent<Text>().color = colorCenterTip;
		_tip.Find("Text").GetComponent<Text>().text = tipInfo.strTipInfo;
		ShowObj(_tip, isShow: true);
		_centerTipUsefulList.RemoveAt(0);
		RectTransform component = _tip.GetComponent<RectTransform>();
		Sequence sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		Tweener t = component.DOMoveY(component.position.y + tweenYRange, normalTweenTime);
		sequence.Append(t);
		sequence.OnComplete(delegate
		{
			ShowCenterTipComplete(_tip);
		});
	}

	private void ShowCenterTipComplete(Transform _tip)
	{
		ShowObj(_tip, isShow: false);
		_centerTipUsefulList.Add(_tip);
	}

	private void OnAddBuffTipEvent(MPEventArgs args)
	{
		if (!(WorldManager.Instance.GetUnit((int)args.UID) == null))
		{
			TipInfo tipInfo = new TipInfo();
			tipInfo.waitingTime = 0f;
			tipInfo.tipGuid = (int)args.UID;
			tipInfo.strTipInfo = (string)args.Params[0];
			tipInfo.attriChangeType = (AttriChangeType)args.Params[1];
			tipInfo.num = (int)args.Params[2];
			int.TryParse(args.Params[3].ToString(), out tipInfo.strUniqueId);
			if (!_totalBuffTipInfoCache.ContainsKey(tipInfo.tipGuid))
			{
				_totalBuffTipInfoCache.Add(tipInfo.tipGuid, new List<TipInfo>());
			}
			_totalBuffTipInfoCache[tipInfo.tipGuid].Add(tipInfo);
			if (!_waitingBuffTipInfoCache.ContainsKey(tipInfo.tipGuid))
			{
				_waitingBuffTipInfoCache.Add(tipInfo.tipGuid, new List<TipInfo>());
			}
			if (_waitingBuffTipInfoCache[tipInfo.tipGuid].Count == 0)
			{
				tipInfo.mbFirst = true;
			}
			else
			{
				tipInfo.mbFirst = false;
			}
			_waitingBuffTipInfoCache[tipInfo.tipGuid].Add(tipInfo);
		}
	}

	private void OnShowBuffTip(TipInfo tipInfo)
	{
	}

	private void ShowBuffTipComplete(Transform _tip, TipInfo _tipInfo)
	{
		Transform obj = _tip.Find("text");
		obj.GetComponent<RectTransform>().localScale = tweenScaleStart;
		obj.GetComponent<RectTransform>().localPosition = _origLocPosBuffTipText;
		_buffTipUsefulList.Add(_tip);
		_usingBuffTipInfo.Remove(_tipInfo);
		_tipInfo.tip = null;
		ShowObj(_tip, isShow: false);
	}

	private void OnShowSpellTip(MPEventArgs args)
	{
	}

	private void DissolveSpellTip()
	{
		Transform transform = _SpellTip.Find("text");
		Transform transform2 = _SpellTip.Find("Image");
		StartCoroutine(DissolveSpellTipRoutine(transform.GetComponent<Text>(), transform2.GetComponent<Image>()));
	}

	private IEnumerator DissolveSpellTipRoutine(Text _text, Image _image)
	{
		float factor = 1f;
		while (true)
		{
			factor -= Time.deltaTime * 0.8f;
			if (!(factor > 0f))
			{
				break;
			}
			_text.material.SetFloat("_DissolveFactor", factor);
			_image.material.SetFloat("_DissolveFactor", factor);
			yield return new WaitForEndOfFrame();
		}
		_text.material.SetFloat("_DissolveFactor", 0f);
		_image.material.SetFloat("_DissolveFactor", 0f);
	}

	private void ShowSpellTipCompelte()
	{
		Transform obj = _SpellTip.Find("text");
		Color color = obj.GetComponent<Text>().color;
		obj.GetComponent<Text>().color = new Color(color.r, color.g, color.b, 1f);
		_spellTipGuid = 0;
		obj.GetComponent<RectTransform>().localPosition = _origLocPosSpellTipText;
		ShowObj(_SpellTip, isShow: false);
	}

	private void ShowNumImage(long guid, int num, Transform numGrid, AttriChangeType attriChangeType, bool mbCritical = false)
	{
		numGrid.gameObject.SetActive(num != 0);
		if (num == 0)
		{
			return;
		}
		GameObject original = numGrid.Find("numImage").gameObject;
		List<GameObject> list = new List<GameObject>();
		Image[] componentsInChildren = numGrid.GetComponentsInChildren<Image>();
		foreach (Image image in componentsInChildren)
		{
			list.Add(image.gameObject);
		}
		num = ((num <= int.MinValue) ? int.MaxValue : num);
		char[] array = Mathf.Abs(num).ToString().ToCharArray();
		List<char> list2 = new List<char>();
		char[] array2 = array;
		foreach (char item in array2)
		{
			list2.Add(item);
		}
		if (attriChangeType == AttriChangeType.ReduceMP)
		{
			list2.Insert(0, '0');
		}
		if (list2.Count > list.Count)
		{
			int count = list.Count;
			for (int j = 0; j < list2.Count - count; j++)
			{
				GameObject gameObject = Object.Instantiate(original);
				gameObject.transform.SetParent(numGrid, worldPositionStays: false);
				list.Add(gameObject);
			}
		}
		else if (list2.Count < list.Count)
		{
			for (int k = list2.Count; k < list.Count; k++)
			{
				list[k].gameObject.SetActive(value: false);
			}
		}
		for (int l = 0; l < list2.Count; l++)
		{
			string iconName = "";
			switch (attriChangeType)
			{
			case AttriChangeType.AddHp:
				iconName = "hp_add_" + list2[l];
				break;
			case AttriChangeType.ReduceHp:
				iconName = ((!WorldManager.Instance.IsPlayer(guid)) ? (mbCritical ? ("hp_reduce_" + list2[l] + "_critical") : ("hp_reduce_" + list2[l])) : (mbCritical ? ("hp_reduce_player_" + list2[l] + "_critical") : ("hp_reduce_player_" + list2[l])));
				break;
			case AttriChangeType.AddMp:
				iconName = "mp_" + list2[l];
				break;
			case AttriChangeType.ReduceMP:
				iconName = ((l == 0) ? "mp_reduce" : ("mp_" + list2[l]));
				break;
			}
			list[l].GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_FIGHT, iconName);
			list[l].GetComponent<Image>().SetNativeSize();
		}
	}

	private void OnShowCastSureInfo(MPEventArgs args)
	{
	}

	private void OnCancelCloseCastSureInfo()
	{
	}

	private void OnCloseCastSureInfo()
	{
		WorldManager.Instance.m_TouchInput.Enable = true;
		ShowObj(_CastSureInfo, isShow: false);
	}

	public void OnCastSure()
	{
	}

	public void OnCastCancel()
	{
		OnCancelCloseCastSureInfo();
	}
}
