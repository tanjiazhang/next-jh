using System;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenPaiQuestInfo : MonoBehaviour
{
	public MenPaiView mainView;

	public TextMeshProUGUI txt_Title;

	public TextMeshProUGUI txt_Description;

	public Button btn_OK;

	public Image icon;

	public TextMeshProUGUI txt_Name;

	public Sprite sp_Null;

	public GameObject nameGO;

	public TextMeshProUGUI txt_Time;

	public TextMeshProUGUI txt_OK;

	public TextMeshProUGUI txt_ItemName;

	public TextMeshProUGUI txt_ItemDes;

	public Image itemIcon;

	public MenPaiViewType type;

	public MenPaiQuestState state;

	public MenPaiQuest data;

	public int count;

	public long npcId;

	private void Awake()
	{
		btn_OK.onClick.AddListener(OnOKClick);
	}

	private void UpdateShopRefreshTime()
	{
		if (state == MenPaiQuestState.进行中)
		{
			float refreshRemainTime = data.GetRefreshRemainTime();
			TimeSpan timeSpan = TimeSpan.FromSeconds(refreshRemainTime);
			_ = timeSpan.Minutes;
			_ = timeSpan.Seconds;
			_ = timeSpan.Hours;
			txt_Time.SetLocalText(Tools.GetGameTimeDate(PlayerQuest.mainQuestTimeSecond + (double)refreshRemainTime));
			if (timeSpan.Seconds <= 0)
			{
				OnStateFresh();
			}
		}
	}

	private void Update()
	{
		UpdateShopRefreshTime();
	}

	public void RefreshItemDes()
	{
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(data.rewards2[1]);
		itemIcon.sprite = ItemPrototype.GetIcon(itemPrototype);
		txt_ItemName.SetLocalText(Stringlang.GetStr(itemPrototype.nameId));
		txt_ItemDes.SetLocalText(Stringlang.GetStr(itemPrototype.baseDescId));
	}

	public void OnRefreshDesc(MenPaiQuestItem item)
	{
		data = item.quest;
		txt_Title.SetLocalText(Stringlang.GetStr(data.GetProtype().name));
		txt_Description.SetLocalText(Stringlang.GetStr(data.GetProtype().description));
		OnStateFresh();
		RefreshJoinNpc(data.npcId);
		RefreshInput();
		if (type == MenPaiViewType.坊堂界面)
		{
			MenPaiView.Instance.HideAllFangTangItem();
			RefreshItemDes();
		}
		item.OnSelect();
	}

	public void RefreshInput()
	{
		if (state != MenPaiQuestState.待派遣)
		{
			count = data.curNumber;
		}
		count = Mathf.Clamp(count, data.GetProtype().min, data.GetProtype().max);
		CheckHaveMinCount();
		count = Mathf.Clamp(count, data.GetProtype().min, MenPaiView.Instance.GetCurAttri(MenPaiAttriType.人数));
	}

	public void RefreshJoinNpc(long _npcId)
	{
		npcId = _npcId;
		if (npcId == 0L)
		{
			icon.sprite = sp_Null;
			nameGO.SetActivate(active: false);
			return;
		}
		nameGO.SetActivate(active: true);
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcId, mbFromUI: true) as NpcEntity;
		icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
		txt_Name.SetLocalText(npcEntity.GetNpcName());
	}

	public void OnStateFresh()
	{
		data.CheckFinishCount();
		state = data.GetCurState();
		btn_OK.interactable = true;
		string text;
		if (state == MenPaiQuestState.待派遣)
		{
			text = LocalString.paiqian;
		}
		else if (state == MenPaiQuestState.进行中)
		{
			btn_OK.interactable = false;
			text = LocalString.doing2;
		}
		else
		{
			text = LocalString.complete;
		}
		txt_OK.SetLocalText(text);
		if (type == MenPaiViewType.坊堂界面)
		{
			MenPaiView.Instance.RefreshFangTangItem();
		}
		CheckHaveMinCount();
	}

	public void OnOKClick()
	{
		if (state == MenPaiQuestState.待派遣)
		{
			data.npcId = npcId;
			data.curNumber = count;
			data.StartQuest();
		}
		else if (state == MenPaiQuestState.已完成)
		{
			data.Finish();
		}
		if (type == MenPaiViewType.坊堂界面)
		{
			MenPaiView.Instance.EnterFangTangQuest();
		}
		else
		{
			OnStateFresh();
		}
	}

	private void CheckHaveMinCount()
	{
		if (state == MenPaiQuestState.待派遣)
		{
			if (MenPaiView.Instance.GetCurAttri(MenPaiAttriType.人数) < data.GetProtype().min)
			{
				SetInput(res: false);
			}
			else
			{
				SetInput(res: true);
			}
		}
	}

	private void SetInput(bool res)
	{
		btn_OK.interactable = res;
	}
}
