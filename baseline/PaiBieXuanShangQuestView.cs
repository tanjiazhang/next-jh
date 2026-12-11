using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;

public class PaiBieXuanShangQuestView : Form
{
	public PaiBieQuestItem[] mXuanShangQuestItems;

	private long _npcId;

	private int _menPaiId;

	public TextMeshProUGUI mRefreshTime;

	public TextMeshProUGUI mPaiBieOneName;

	public TextMeshProUGUI mPaiBieOneHaoGanDu;

	public TextMeshProUGUI mPaiBieTwoName;

	public TextMeshProUGUI mPaiBieTwoHaoGanDu;

	private bool _bUpdateRefreshTime;

	private Coroutine _refreshTimeCoroutine;

	protected override void Awake()
	{
	}

	private new void OnEnable()
	{
		_bUpdateRefreshTime = true;
		StartRefreshTime();
		base.OnOpen();
	}

	private new void OnDisable()
	{
		_bUpdateRefreshTime = false;
		if (_refreshTimeCoroutine != null)
		{
			StopCoroutine(_refreshTimeCoroutine);
		}
		base.OnClose();
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.REFRESH_XUANSHANGBANG)
		{
			SetPaiBieInfo();
		}
		return true;
	}

	public void SetData(long npcId, int menPaiId)
	{
		_npcId = npcId;
		_menPaiId = menPaiId;
		InitXuanShangQuestItems();
		SetPaiBieInfo();
	}

	private void InitXuanShangQuestItems()
	{
		if (mXuanShangQuestItems.Length == 0 || _npcId == 0L)
		{
			return;
		}
		Singleton<XuanShangManager>.Instance.CheckBangXuanShang(_npcId);
		List<XuanShangQuest> xuanShangQuests = Singleton<XuanShangManager>.Instance.GetXuanShangQuests(_npcId);
		int num = 0;
		for (int i = 0; i < xuanShangQuests.Count; i++)
		{
			if (num >= mXuanShangQuestItems.Length)
			{
				break;
			}
			PaiBieQuestItem obj = mXuanShangQuestItems[num];
			obj.gameObject.SetActive(value: true);
			obj.SetData(xuanShangQuests[i]);
			num++;
		}
		for (int j = num; j < mXuanShangQuestItems.Length; j++)
		{
			mXuanShangQuestItems[j].gameObject.SetActive(value: false);
		}
	}

	public void StartRefreshTime()
	{
		if (_refreshTimeCoroutine != null)
		{
			StopCoroutine(_refreshTimeCoroutine);
		}
		_refreshTimeCoroutine = StartCoroutine(SetRefreshTime());
	}

	private IEnumerator SetRefreshTime()
	{
		if (mRefreshTime == null)
		{
			StopCoroutine(SetRefreshTime());
			yield break;
		}
		mRefreshTime.SetLocalText(Singleton<XuanShangManager>.Instance.GetRefreshTime());
		yield return null;
		while (_bUpdateRefreshTime)
		{
			mRefreshTime.SetLocalText(Singleton<XuanShangManager>.Instance.GetRefreshTime());
			yield return new WaitForSeconds(60f);
		}
	}

	private void SetPaiBieInfo()
	{
		if (MenPaiPaiBie.m_MenPaiPaiBieDic.TryGetValue(_menPaiId, out var value))
		{
			MenPaiPaiBie[] array = value.ToArray();
			if (array.Length == 2)
			{
				mPaiBieOneName.SetLocalText(Stringlang.GetStr(array[0].name));
				int paiBieHaoGan = Singleton<MenPaiManager>.Instance.GetPaiBieHaoGan(_menPaiId, array[0].id);
				paiBieHaoGan = Mathf.Clamp(paiBieHaoGan, 0, 100);
				mPaiBieOneHaoGanDu.SetLocalText(paiBieHaoGan + "%");
				mPaiBieTwoName.SetLocalText(Stringlang.GetStr(array[1].name));
				mPaiBieTwoHaoGanDu.SetLocalText(100 - paiBieHaoGan + "%");
			}
		}
	}
}
