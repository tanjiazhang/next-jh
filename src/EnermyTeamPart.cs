using System;
using System.Collections.Generic;
using Excalibur;
using LitJson;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnermyTeamPart : MonoBehaviour
{
	public MainPanel mainPanel;

	public TextMeshProUGUI teamName;

	public TextMeshProUGUI score;

	public TextMeshProUGUI desc;

	public List<RectTransform> teamMates;

	public RectTransform randomMate;

	public Button likeBtn;

	public Button dislikeBtn;

	public TextMeshProUGUI like;

	public TextMeshProUGUI dislike;

	public Button selectBtn;

	private ZrData selectZr;

	private float thumbUpTime;

	private float thumbdownTime;

	private int dianzanNum;

	private int caiNum;

	private bool isDianzan;

	private bool isCai;

	private void Awake()
	{
		likeBtn.onClick.AddListener(delegate
		{
			if (string.IsNullOrEmpty(Singleton<HuaShanLunJianManager>.Instance.account))
			{
				Tools.ShowItemUsedPop(LocalString.xianlogin);
			}
			else
			{
				ThumbUp();
			}
		});
		dislikeBtn.onClick.AddListener(delegate
		{
			if (string.IsNullOrEmpty(Singleton<HuaShanLunJianManager>.Instance.account))
			{
				Tools.ShowItemUsedPop(LocalString.xianlogin);
			}
			else
			{
				ThumbDown();
			}
		});
		selectBtn.onClick.AddListener(delegate
		{
			mainPanel.RefreshEnermy(selectZr);
			Singleton<HuaShanLunJianManager>.Instance.enermyBattleZr = selectZr;
			mainPanel.ShowLeft(1);
		});
	}

	public void Open()
	{
		selectZr = Singleton<HuaShanLunJianManager>.Instance.enermyBattleZr;
		base.gameObject.SetActivate(active: true);
		ShowEnermy(isSingle: true);
		SelectRandom();
	}

	private void ThumbUp()
	{
		if (selectZr == null)
		{
			return;
		}
		int zr_id = selectZr.zr_id;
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
		if (selectZr == null)
		{
			return;
		}
		int zr_id = selectZr.zr_id;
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

	public void RefreshEnermy(ZrData data = null)
	{
		teamName.SetLocalText("");
		desc.SetLocalText("");
		selectZr = data;
		if (data == null)
		{
			ShowEnermy(isSingle: true);
			SelectRandom();
			return;
		}
		ShowEnermy(isSingle: false);
		SelectRandom(isRandom: false);
		JsonData jsonData = new JsonData();
		jsonData = JsonMapper.ToObject(data.zhenrong_json);
		List<NpcEntity> list = HuaShanLunJianManager.FromJsonCombatTeamMembers(jsonData);
		for (int i = 0; i < teamMates.Count; i++)
		{
			Image image = teamMates[i].FindChildCustom<Image>("Icon");
			image.SetActivate(i < list.Count);
			if (i >= list.Count)
			{
				continue;
			}
			NpcEntity npcEntity = list[i];
			if (npcEntity != null && image != null)
			{
				if (npcEntity.guid == 1)
				{
					image.sprite = Tools.GetIconSprite(IconType.IT_HEAD, (npcEntity as PlayerEntity).modelClothesId.ToString() ?? "");
				}
				else
				{
					image.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
				}
			}
		}
		if (string.IsNullOrEmpty(data.name_json))
		{
			teamName.SetLocalText("");
			desc.SetLocalText("");
		}
		else
		{
			new JsonData();
			jsonData = JsonMapper.ToObject(data.name_json);
			if (jsonData.Keys.Contains("name"))
			{
				teamName.SetLocalText(jsonData["name"].ToString());
			}
			if (jsonData.Keys.Contains("desc"))
			{
				desc.SetLocalText(jsonData["desc"].ToString());
			}
		}
		if (string.IsNullOrEmpty(teamName.text))
		{
			teamName.SetLocalText(LocalString.unknown);
		}
		if (string.IsNullOrEmpty(desc.text))
		{
			desc.SetLocalText(LocalString.unknown);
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

	public void ShowEnermy(bool isSingle)
	{
		randomMate.SetActivate(isSingle);
		likeBtn.SetActivate(!isSingle);
		dislikeBtn.SetActivate(!isSingle);
		for (int i = 0; i < teamMates.Count; i++)
		{
			teamMates[i].SetActivate(!isSingle);
		}
		score.SetLocalText(string.Format("{0}<color=#{1}>{2}</color>", LocalString.score, (!isSingle) ? "b46049" : "6ba27b", (!isSingle) ? LocalString.cantget : LocalString.canget));
		if (AppGame.Instance.m_MobileTest && isSingle)
		{
			teamName.SetLocalText("???");
			desc.SetLocalText(LocalString.scoretip);
		}
	}

	private void SelectRandom(bool isRandom = true)
	{
		if (isRandom)
		{
			for (int i = 0; i < teamMates.Count; i++)
			{
				teamMates[i].FindChildCustom<Image>("Icon").SetActivate(active: false);
			}
		}
	}
}
