using System;
using System.Collections.Generic;
using Excalibur;
using LitJson;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnermyTeamSlot : UIItemSlot
{
	public RectTransform have;

	public RectTransform noHave;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI win;

	public TextMeshProUGUI lose;

	public TextMeshProUGUI desc;

	public Image mate;

	public RectTransform board;

	public RectTransform likeRect;

	public RectTransform dislikeRect;

	public TextMeshProUGUI like;

	public TextMeshProUGUI dislike;

	public Button btnSelect;

	public Button btnCheck;

	public RectTransform selectImage;

	public RectTransform checkImage;

	public MainPanel mainPanel;

	public ZrData data;

	private NpcEntity npc;

	private float thumbUpTime;

	private float thumbdownTime;

	private int dianzanNum;

	private int caiNum;

	private bool isDianzan;

	private bool isCai;

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<ZrData>();
		if (data == null)
		{
			return;
		}
		btnSelect.SetActivate(active: false);
		btnCheck.SetActivate(active: false);
		btnSelect.onClick.RemoveAllListeners();
		btnCheck.onClick.RemoveAllListeners();
		btnSelect.onClick.AddListener(delegate
		{
			mainPanel.RefreshEnermy(data);
			Singleton<HuaShanLunJianManager>.Instance.enermyBattleZr = data;
			HideImage(hide1: true, hide2: false);
		});
		btnCheck.onClick.AddListener(delegate
		{
			if (npc != null)
			{
				Singleton<NpcInteractionSystem>.Instance.OpenNpcInteractionView(npc);
				HideImage(hide1: false, hide2: true);
			}
		});
		this.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			OnClickItem();
		};
		likeRect.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			if (string.IsNullOrEmpty(Singleton<HuaShanLunJianManager>.Instance.account))
			{
				Tools.ShowItemUsedPop(LocalString.xianlogin);
			}
			else
			{
				ThumbUp();
			}
		};
		dislikeRect.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			if (string.IsNullOrEmpty(Singleton<HuaShanLunJianManager>.Instance.account))
			{
				Tools.ShowItemUsedPop(LocalString.xianlogin);
			}
			else
			{
				ThumbDown();
			}
		};
		board.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			Tools.ShowItemUsedPop(LocalString.weikaifang);
			if (string.IsNullOrEmpty(Singleton<HuaShanLunJianManager>.Instance.account))
			{
				Tools.ShowItemUsedPop(LocalString.xianlogin);
			}
			else
			{
				LeaveMsg();
			}
		};
		Refresh();
	}

	private new void Update()
	{
		if (thumbdownTime > 0f)
		{
			thumbdownTime -= Time.unscaledDeltaTime;
		}
		if (thumbUpTime > 0f)
		{
			thumbUpTime -= Time.unscaledDeltaTime;
		}
	}

	private void LeaveMsg()
	{
		mainPanel.OpenMsg();
	}

	private void ThumbUp()
	{
		int zr_id = data.zr_id;
		string account = Singleton<HuaShanLunJianManager>.Instance.account;
		string text = "dianzan";
		long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		string text2 = Singleton<HuaShanLunJianManager>.Instance.Encrypt(account + zr_id + text + num + "digua");
		string[] array = new string[5]
		{
			"acc_uin=" + account,
			$"zr_id={zr_id}",
			"ac=" + text,
			$"time={num}",
			"code=" + text2
		};
		Singleton<HuaShanLunJianManager>.Instance.ThumbDownAndUp(array, delegate
		{
			if (isDianzan)
			{
				dianzanNum--;
				isDianzan = false;
			}
			else
			{
				dianzanNum++;
				isDianzan = true;
			}
			dianzanNum = Math.Max(dianzanNum, 0);
			like.SetLocalText(dianzanNum.ToString());
		});
		thumbUpTime = 2f;
	}

	private void ThumbDown()
	{
		int zr_id = data.zr_id;
		string account = Singleton<HuaShanLunJianManager>.Instance.account;
		string text = "cai";
		long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		string text2 = Singleton<HuaShanLunJianManager>.Instance.Encrypt(account + zr_id + text + num + "digua");
		string[] array = new string[5]
		{
			"acc_uin=" + account,
			$"zr_id={zr_id}",
			"ac=" + text,
			$"time={num}",
			"code=" + text2
		};
		Singleton<HuaShanLunJianManager>.Instance.ThumbDownAndUp(array, delegate
		{
			if (isCai)
			{
				caiNum--;
				isCai = false;
			}
			else
			{
				caiNum++;
				isCai = true;
			}
			caiNum = Math.Max(caiNum, 0);
			dislike.SetLocalText(caiNum.ToString());
		});
		thumbdownTime = 2f;
	}

	private void Refresh()
	{
		win.SetLocalText($"{LocalString.victory}{data.win}");
		lose.SetLocalText($"{LocalString.defeat}{data.lose}");
		like.SetLocalText($"{data.like}");
		dislike.SetLocalText($"{data.dislike}");
		JsonData jsonData = JsonMapper.ToObject(data.zhenrong_json);
		List<NpcEntity> list = HuaShanLunJianManager.FromJsonCombatTeamMembers(jsonData);
		npc = list[0];
		if (npc != null && mate != null)
		{
			if (npc.guid == 1)
			{
				mate.sprite = Tools.GetIconSprite(IconType.IT_HEAD, (npc as PlayerEntity).modelClothesId.ToString() ?? "");
			}
			else
			{
				mate.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npc.GetHeadIcon().ToString());
			}
		}
		if (string.IsNullOrEmpty(data.name_json))
		{
			nameText.SetLocalText("");
			desc.SetLocalText("");
		}
		else
		{
			JsonData jsonData2 = JsonMapper.ToObject(data.name_json);
			if (jsonData2.Keys.Contains("name"))
			{
				nameText.SetLocalText(jsonData2["name"].ToString());
			}
			else
			{
				nameText.SetLocalText("");
			}
			if (jsonData2.Keys.Contains("desc"))
			{
				desc.SetLocalText(jsonData2["desc"].ToString());
			}
			else
			{
				desc.SetLocalText("");
			}
		}
		if (string.IsNullOrEmpty(nameText.text))
		{
			nameText.SetLocalText(LocalString.unknown);
		}
		if (string.IsNullOrEmpty(desc.text))
		{
			desc.SetLocalText(LocalString.unknown);
		}
		if (jsonData.Keys.Contains("win"))
		{
			win.SetLocalText(LocalString.victory + jsonData["win"].ToString());
		}
		else
		{
			win.SetLocalText($"{LocalString.victory}{data.win}");
		}
		if (jsonData.Keys.Contains("lose"))
		{
			lose.SetLocalText(LocalString.defeat + jsonData["lose"].ToString());
		}
		else
		{
			lose.SetLocalText($"{LocalString.defeat}{data.lose}");
		}
		if (jsonData.Keys.Contains("dianzan_acc"))
		{
			dianzanNum = int.Parse(jsonData["dianzan_acc"].ToString());
		}
		like.SetLocalText(dianzanNum.ToString());
		if (jsonData.Keys.Contains("cai_acc"))
		{
			caiNum = int.Parse(jsonData["cai_acc"].ToString());
		}
		dislike.SetLocalText(caiNum.ToString());
		int result = 0;
		if (jsonData.Keys.Contains("is_dianzan"))
		{
			int.TryParse(jsonData["is_dianzan"].ToString(), out result);
		}
		isDianzan = result == 1;
		int result2 = 0;
		if (jsonData.Keys.Contains("is_cai"))
		{
			int.TryParse(jsonData["is_cai"].ToString(), out result2);
		}
		isCai = result2 == 1;
	}

	public void HideImage(bool hide1, bool hide2)
	{
		selectImage.SetActivate(hide1);
		checkImage.SetActivate(hide2);
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		btnSelect.SetActivate(!AppGame.Instance.m_MobileTest);
		btnCheck.SetActivate(active: false);
		HideImage(hide1: false, hide2: false);
		SetColor(isSelected: true);
		mainPanel.SelectRandom(isRandom: false);
		if (AppGame.Instance.m_MobileTest)
		{
			mainPanel.enermyTeamPart.RefreshEnermy(data);
		}
	}

	private void SetColor(bool isSelected)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			if (ColorUtility.TryParseHtmlString(isSelected ? "#141313" : "#DAAC69", out var color))
			{
				nameText.color = color;
			}
			if (ColorUtility.TryParseHtmlString(isSelected ? "#141313" : "#f0f0f0", out color))
			{
				win.color = color;
				lose.color = color;
			}
		}
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
		SetColor(isSelected: false);
		btnSelect.SetActivate(active: false);
		btnCheck.SetActivate(active: false);
	}
}
