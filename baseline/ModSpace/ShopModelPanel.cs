using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using rail;

namespace ModSpace;

public class ShopModelPanel : MonoBehaviour
{
	public List<Toggle> toggles;

	public TextMeshProUGUI modelNumText;

	public ModelAdapter modelAdapter;

	public RectTransform noHaveRect;

	public Button btn_lastPage;

	public Button btn_nextPage;

	public Button btn_refresh;

	public TextMeshProUGUI pageText;

	public Toggle subedTog;

	public TMP_InputField findInput;

	public Button btn_find;

	public TMP_Dropdown sortDropdown;

	public RawImage icon;

	public Toggle tog_like;

	public Toggle tog_dislike;

	public Button btn_steam;

	public TextMeshProUGUI infoText;

	public Button btn_sub;

	private uint currectPage;

	private ModelSlot selectedSlot;

	private ModelType type;

	private List<ModelData> modelDatas = new List<ModelData>();

	private List<string> sorts;

	private List<string> tags;

	private int maxShowNum = 20;

	private int maxShowPage = 1;

	private void Awake()
	{
		sorts = new List<string>
		{
			LocalString.modsort_1,
			LocalString.modsort_2,
			LocalString.modsort_3,
			LocalString.modsort_4
		};
		tags = new List<string>
		{
			LocalString.modtag_2,
			LocalString.modtag_3,
			LocalString.modtag_4,
			LocalString.modtag_5,
			LocalString.modtag_6,
			LocalString.modtag_7,
			LocalString.modtag_8
		};
		for (int i = 0; i < toggles.Count; i++)
		{
			int j = i;
			toggles[i].onValueChanged.AddListener(delegate(bool isOn)
			{
				currectPage = 1u;
				OnToggleClick(j, isOn);
				if (isOn)
				{
					findInput.SetTextWithoutNotify("");
				}
			});
		}
		btn_lastPage.onClick.AddListener(delegate
		{
			if (currectPage > 1)
			{
				currectPage--;
				ShowNewPage(modelDatas);
			}
		});
		btn_nextPage.onClick.AddListener(delegate
		{
			if (currectPage < maxShowPage)
			{
				currectPage++;
				ShowNewPage(modelDatas);
			}
		});
		btn_refresh.onClick.AddListener(delegate
		{
			currectPage = 1u;
			toggles[0].SetIsOnWithoutNotify(value: true);
			type = ModelType.All;
			for (int k = 1; k < toggles.Count; k++)
			{
				toggles[k].SetIsOnWithoutNotify(value: false);
			}
			subedTog.SetIsOnWithoutNotify(value: false);
			findInput.SetTextWithoutNotify("");
			sortDropdown.SetValueWithoutNotify(0);
			Singleton<WorksShopManager>.Instance.QueryItem(currectPage);
			Query();
		});
		subedTog.onValueChanged.AddListener(delegate
		{
			currectPage = 1u;
			toggles[0].SetIsOnWithoutNotify(value: true);
			Query();
		});
		btn_find.onClick.AddListener(delegate
		{
			currectPage = 1u;
			Query();
		});
		sortDropdown.AddLocalOptions(sorts);
		sortDropdown.onValueChanged.AddListener(delegate
		{
			currectPage = 1u;
			Query();
		});
		tog_like.onValueChanged.AddListener(delegate(bool isOn)
		{
			if (!isOn)
			{
				tog_like.SetIsOnWithoutNotify(value: true);
			}
			else
			{
				Singleton<WorksShopManager>.Instance.Vote(selectedSlot.data.id, voteUp: true);
				tog_dislike.SetIsOnWithoutNotify(value: false);
			}
		});
		tog_dislike.onValueChanged.AddListener(delegate(bool isOn)
		{
			if (!isOn)
			{
				tog_dislike.SetIsOnWithoutNotify(value: true);
			}
			else
			{
				Singleton<WorksShopManager>.Instance.Vote(selectedSlot.data.id, voteUp: false);
				tog_like.SetIsOnWithoutNotify(value: false);
			}
		});
		btn_steam.onClick.AddListener(delegate
		{
			Application.OpenURL($"https://steamcommunity.com/sharedfiles/filedetails/?id={selectedSlot.data.id}");
		});
		btn_sub.onClick.AddListener(delegate
		{
			if (!(selectedSlot == null))
			{
				if (AppGame.Instance.m_IsSteamTest)
				{
					if ((SteamUGC.GetItemState(new PublishedFileId_t(selectedSlot.data.id)) & 1) == 1)
					{
						SteamUGC.UnsubscribeItem(new PublishedFileId_t(selectedSlot.data.id));
						selectedSlot.starTog.isOn = false;
					}
					else
					{
						SteamUGC.SubscribeItem(new PublishedFileId_t(selectedSlot.data.id));
						selectedSlot.starTog.isOn = true;
					}
				}
				else if (AppGame.Instance.m_IsWegame)
				{
					uint state = Singleton<WorksShopManager>.Instance.helper.OpenSpaceWork(new SpaceWorkID(selectedSlot.data.id)).GetState();
					if (state == 1)
					{
						selectedSlot.starTog.isOn = false;
					}
					else
					{
						selectedSlot.starTog.isOn = true;
					}
					Singleton<WorksShopManager>.Instance.helper.AsyncSubscribeSpaceWorks(new List<SpaceWorkID>
					{
						new SpaceWorkID(selectedSlot.data.id)
					}, state != 1, "xx");
				}
			}
		});
	}

	public void Open()
	{
		base.gameObject.SetActivate(active: true);
		currectPage = 1u;
		toggles[0].SetIsOnWithoutNotify(value: true);
		type = ModelType.All;
		for (int i = 1; i < toggles.Count; i++)
		{
			toggles[i].SetIsOnWithoutNotify(value: false);
		}
		subedTog.SetIsOnWithoutNotify(value: false);
		findInput.SetTextWithoutNotify("");
		sortDropdown.SetValueWithoutNotify(0);
		ShowOrHide(show: false);
		modelNumText.SetLocalText("");
		if (Singleton<WorksShopManager>.Instance.datas.Count == 0)
		{
			Singleton<WorksShopManager>.Instance.QueryItem();
		}
		Query();
	}

	private void OnToggleClick(int index, bool isOn)
	{
		if (index == 0)
		{
			if (!isOn)
			{
				toggles[0].SetIsOnWithoutNotify(value: true);
			}
			type = ModelType.All;
			for (int i = 1; i < toggles.Count; i++)
			{
				toggles[i].SetIsOnWithoutNotify(value: false);
			}
		}
		else if (isOn)
		{
			toggles[0].SetIsOnWithoutNotify(value: false);
			if (type == ModelType.All)
			{
				type = (ModelType)(1 << index);
			}
			else
			{
				type |= (ModelType)(1 << index);
			}
		}
		else
		{
			type ^= (ModelType)(1 << index);
			if (type == ModelType.None)
			{
				toggles[0].SetIsOnWithoutNotify(value: true);
				type = ModelType.All;
			}
		}
		Query();
	}

	private void ShowOrHide(bool show = true)
	{
		btn_lastPage.SetActivate(show);
		btn_nextPage.SetActivate(show);
		pageText.SetActivate(show);
	}

	private void Query()
	{
		List<ModelData> datas = Singleton<WorksShopManager>.Instance.datas;
		modelNumText.SetLocalText(string.Format(LocalString.modnum, datas.Count));
		List<ModelData> list = new List<ModelData>();
		for (int i = 0; i < datas.Count; i++)
		{
			ModelData modelData = datas[i];
			if ((!subedTog.isOn || Singleton<WorksShopManager>.Instance.CheckItemSubscribed(modelData.id)) && (string.IsNullOrEmpty(findInput.text) || modelData.modelName.Contains(findInput.text)) && CheckType(modelData))
			{
				list.Add(modelData);
			}
		}
		maxShowPage = Mathf.CeilToInt((float)list.Count * 1f / (float)maxShowNum);
		Sort(list);
		modelDatas = list;
		ShowNewPage(modelDatas);
	}

	private void ShowNewPage(List<ModelData> modelDatas)
	{
		pageText.SetLocalText($"{currectPage}/{maxShowPage}");
		ShowOrHide();
		List<ModelData> list = new List<ModelData>();
		list = modelDatas.GetRange((int)((currectPage - 1) * maxShowNum), Mathf.Min(maxShowNum, modelDatas.Count - (int)((currectPage - 1) * maxShowNum)));
		SetItems(list);
		modelAdapter.SetNormalizedPosition(1.0);
		if (list.Count == 0)
		{
			RefreshDetails(null);
		}
		else
		{
			modelAdapter.GetCellViewsHolderIfVisible(0)?.OnClickItem();
		}
	}

	public bool CheckType(ModelData data)
	{
		if (type == ModelType.All)
		{
			return true;
		}
		List<ModelType> list = Enum.GetValues(typeof(ModelType)).Cast<ModelType>().ToList();
		for (int i = 1; i < list.Count - 1; i++)
		{
			if ((type & list[i]) != ModelType.None && data.modelTags.Contains(tags[i - 1]))
			{
				return true;
			}
		}
		return false;
	}

	private void Sort(List<ModelData> datas)
	{
		switch (sortDropdown.value)
		{
		case 0:
			datas.Sort((ModelData a, ModelData b) => (a.hotNum <= b.hotNum) ? 1 : (-1));
			break;
		case 1:
			datas.Sort((ModelData a, ModelData b) => (a.subNum <= b.subNum) ? 1 : (-1));
			break;
		case 2:
			datas.Sort((ModelData a, ModelData b) => (a.createTime <= b.createTime) ? 1 : (-1));
			break;
		case 3:
			datas.Sort((ModelData a, ModelData b) => (a.lastUpdateTime <= b.lastUpdateTime) ? 1 : (-1));
			break;
		}
	}

	private void OnEnable()
	{
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		}
	}

	private void OnDisable()
	{
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		}
	}

	private bool OnEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.ShopModelQuerySuccess)
		{
			Query();
		}
		else if (args.Type == MPETypes.VoteQuerySuccess)
		{
			tog_like.SetActivate(active: true);
			tog_dislike.SetActivate(active: true);
			tog_like.SetIsOnWithoutNotify((bool)args.Params[0]);
			tog_dislike.SetIsOnWithoutNotify((bool)args.Params[1]);
		}
		else if (args.Type == MPETypes.VoteSetSuccess && (ulong)args.Params[0] == selectedSlot.data.id)
		{
			bool flag = (bool)args.Params[1];
			tog_like.SetIsOnWithoutNotify(flag);
			tog_dislike.SetIsOnWithoutNotify(!flag);
		}
		return true;
	}

	public void SetItems(List<ModelData> datas)
	{
		modelAdapter.SetItems(datas);
	}

	public void RefreshDetails(ModelSlot slot)
	{
		selectedSlot = slot;
		tog_like.SetActivate(active: false);
		tog_dislike.SetActivate(active: false);
		if (slot == null)
		{
			icon.texture = null;
			icon.color = Color.black;
			btn_sub.SetActivate(active: false);
			infoText.SetActivate(active: false);
			return;
		}
		TextMeshProUGUI text = btn_sub.transform.FindChildCustom<TextMeshProUGUI>();
		WorksShopManager.SetRawImage(selectedSlot.data.modelIcon, icon, 584, 346);
		icon.color = Color.white;
		infoText.SetActivate(active: true);
		infoText.SetLocalText(slot.data.otherDetails);
		LayoutRebuilder.ForceRebuildLayoutImmediate(infoText.transform.parent.GetComponent<RectTransform>());
		btn_sub.SetActivate(active: true);
		if (Singleton<WorksShopManager>.Instance.CheckItemSubscribed(selectedSlot.data.id))
		{
			text.SetLocalText(LocalString.unsubcribe);
		}
		else
		{
			text.SetLocalText(LocalString.subcribe);
		}
		if (AppGame.Instance.m_IsSteamTest)
		{
			Singleton<WorksShopManager>.Instance.GetVoteResult(new PublishedFileId_t(selectedSlot.data.id));
		}
	}

	public void Close()
	{
		base.gameObject.SetActivate(active: false);
	}
}
