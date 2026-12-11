using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class ChuanWenItemSlot : UIItemSlot
{
	private TextMeshProUGUI title;

	private TextMeshProUGUI timer;

	public Button showBtn;

	private ChuanWenSlotData _data;

	private bool isCal;

	private ChuanWenProtoType protoType;

	private void Init()
	{
		title = base.transform.FindChildCustom<TextMeshProUGUI>("Title");
		timer = base.transform.FindChildCustom<TextMeshProUGUI>("Time");
		showBtn.onClick.RemoveListener(OnClickShowCall);
		showBtn.onClick.AddListener(OnClickShowCall);
	}

	private void OnEnable()
	{
		ChuanWenMgr.OnRemoveChuanWenMB += ChuanWenMgrOnOnRemoveChuanWenMB;
	}

	private void OnDisable()
	{
		ChuanWenMgr.OnRemoveChuanWenMB -= ChuanWenMgrOnOnRemoveChuanWenMB;
	}

	private void ChuanWenMgrOnOnRemoveChuanWenMB(ChuanWenSlotData data)
	{
		if (data.chuanwenPropId == _data.chuanwenPropId)
		{
			isCal = false;
			base.transform.DOScaleY(0f, 0.5f).SetEase(Ease.Linear).OnComplete(delegate
			{
				base.gameObject.SetActive(value: false);
				base.transform.SetAsLastSibling();
			});
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		base.gameObject.SetActive(value: true);
	}

	protected override void Update()
	{
		base.Update();
		if (_data != null && protoType != null && isCal && protoType.limittime > 0 && AppGame.Instance.GetRealGamePassTime() - (float)_data.showTime >= (float)protoType.limittime)
		{
			isCal = false;
			base.transform.DOScaleY(0f, 0.5f).SetEase(Ease.Linear).OnComplete(delegate
			{
				base.gameObject.SetActive(value: false);
				base.transform.SetAsLastSibling();
			});
		}
	}

	private void OnClickShowCall()
	{
		if (_data != null)
		{
			ChuanWenMgr.DispatchOnShowCW(_data);
			AudioController.PlayBtn("system_renwudian");
		}
	}

	public void SetItem(ChuanWenSlotData chuanWenSlotData)
	{
		Init();
		_data = chuanWenSlotData;
		protoType = ChuanWenProtoType.GetChuanwenById(_data.chuanwenPropId);
		if (protoType == null)
		{
			return;
		}
		int num = protoType.type % 100;
		string text = LocalStringArray.chuanwennameColor[num - 1];
		string text2 = "";
		switch (num)
		{
		case 1:
		{
			ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(_data.zcItemId);
			if (itemPrototype2 != null)
			{
				text2 = DataManager.GetStringLangById(itemPrototype2.nameId);
			}
			break;
		}
		case 2:
		{
			if (protoType.type == 102)
			{
				text2 = Stringlang.GetStr(protoType.title);
				break;
			}
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(_data.mbItemId);
			if (itemPrototype != null)
			{
				text2 = DataManager.GetStringLangById(itemPrototype.nameId);
			}
			break;
		}
		case 3:
		{
			ConditionPrototype infoById = ConditionPrototype.GetInfoById(protoType.conditionid);
			if (infoById.type == conditiontype.kill)
			{
				long num2 = ((infoById.conditionData.npcIdsData.npcIds.Count > 0) ? infoById.conditionData.npcIdsData.npcIds[0] : 0);
				if (NpcPrototype.GetInfoById(num2) != null)
				{
					text2 = NpcPrototype.GetNameStr(num2);
				}
			}
			else if (infoById.type != conditiontype.protect)
			{
			}
			break;
		}
		case 4:
			text2 = Stringlang.GetStr(protoType.title);
			break;
		}
		title.SetLocalText(text + "·" + text2);
		string gameTimeDate = Tools.GetGameTimeDate(chuanWenSlotData.showTime);
		timer.SetLocalText(gameTimeDate);
		base.transform.localScale = Vector3.one;
		base.gameObject.SetActive(value: true);
		isCal = true;
	}
}
