using System;
using System.Collections;
using System.Collections.Generic;
using LitJson;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class DLCMobileView : Form
{
	public DLCMobileItemAdapter adapter;

	public Image dlcIcon;

	public Button btnPurchase;

	public TextMeshProUGUI priceText;

	public GameObject saleLine;

	public Button btnClose;

	public Button btnRestore;

	private DLCMobileHolder selectHolder;

	private DLCPrice[] dLCPrices;

	private Coroutine coroutine;

	protected override void Awake()
	{
		base.Awake();
		btnClose.onClick.AddListener(OnClickClose);
		btnPurchase.onClick.AddListener(OnClickPurchase);
		btnRestore.onClick.AddListener(OnClickRestore);
		priceText.SetLocalText("");
		saleLine.SetActivate(active: false);
		GetPriceFromSever();
	}

	protected override void Start()
	{
		base.Start();
		btnPurchase.SetActivate(active: false);
		SetDlcData();
	}

	private void SetDlcData()
	{
		List<DLCMobileModel> list = new List<DLCMobileModel>();
		foreach (KeyValuePair<int, DLC_Data> mTemplate in DLC_Data.mTemplateList)
		{
			if (mTemplate.Value.dlctype == 7)
			{
				bool isPurchased = false;
				list.Add(new DLCMobileModel
				{
					id = mTemplate.Key,
					dlcId = mTemplate.Value.dlcId,
					isPurchased = isPurchased
				});
			}
		}
		list.Add(new DLCMobileModel());
		adapter.SetItems(list);
		adapter.AutoSelectFirst();
	}

	public void RefreshDetals(DLCMobileHolder holder)
	{
		selectHolder = holder;
		if (holder == null)
		{
			return;
		}
		DLCMobileModel dLCMobileModel = holder.ItemData as DLCMobileModel;
		btnPurchase.SetActivate(!dLCMobileModel.isPurchased);
		priceText.SetActivate(!dLCMobileModel.isPurchased);
		if (dLCMobileModel.isPurchased)
		{
			priceText.SetLocalText(LocalString.bought);
			saleLine.SetActivate(active: false);
		}
		else if (dLCPrices != null)
		{
			bool flag = false;
			DLCPrice[] array = dLCPrices;
			foreach (DLCPrice dLCPrice in array)
			{
				if (dLCPrice.id.ToString() == dLCMobileModel.dlcId)
				{
					flag = true;
					if (dLCPrice.price != dLCPrice.d_price)
					{
						priceText.SetLocalText($"{LocalString.buy}￥  <color=#666666>{dLCPrice.price}</color>  {dLCPrice.d_price}");
						saleLine.SetActivate(active: true);
					}
					else
					{
						priceText.SetLocalText($"{LocalString.buy}￥ {dLCPrice.d_price}");
						saleLine.SetActivate(active: false);
					}
					break;
				}
			}
			if (!flag)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"dlcid={dLCMobileModel.id}不存在！");
				}
				priceText.SetLocalText("");
				saleLine.SetActivate(active: false);
			}
		}
		else
		{
			priceText.SetLocalText("");
			saleLine.SetActivate(active: false);
		}
		dlcIcon.sprite = Tools.GetIconSprite(IconType.IT_DLC, DLC_Data.mTemplateList[dLCMobileModel.id].desc);
		dlcIcon.SetActivate(active: true);
	}

	private void GetPriceFromSever()
	{
		if (coroutine != null)
		{
			StopCoroutine(coroutine);
		}
		coroutine = StartCoroutine(SendWebRwquest("http://jh.inmotiongame.com/portal/index/get_dlc_price", delegate
		{
			RefreshDetals(selectHolder);
		}));
	}

	private IEnumerator SendWebRwquest(string _url, Action success, bool usePost = false)
	{
		UnityWebRequest connectRequest = UnityWebRequest.Get(_url);
		connectRequest.timeout = 5000;
		yield return connectRequest.SendWebRequest();
		if (connectRequest.result == UnityWebRequest.Result.ConnectionError || connectRequest.result == UnityWebRequest.Result.ProtocolError)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("Send failed:" + connectRequest.error);
			}
			Tools.ShowItemUsedPop(LocalString.neterror2);
			priceText.SetLocalText("");
			saleLine.SetActivate(active: false);
		}
		else
		{
			try
			{
				dLCPrices = JsonMapper.ToObject<DLCPrice[]>(connectRequest.downloadHandler.text);
				success?.Invoke();
			}
			catch (Exception)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError(connectRequest.downloadHandler.text ?? "");
				}
				connectRequest.Dispose();
				throw;
			}
		}
		connectRequest.Dispose();
	}

	private void ShowDLcItems(List<Item> items)
	{
		dlcIcon.sprite = null;
	}

	private bool OnEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.DLC_Purchase_Result)
		{
			string text = args.Params[0] as string;
			if (selectHolder != null)
			{
				DLCMobileModel dLCMobileModel = selectHolder.ItemData as DLCMobileModel;
				if (dLCMobileModel.dlcId == text)
				{
					selectHolder.UpdateFromModel(dLCMobileModel);
					RefreshDetals(selectHolder);
				}
			}
		}
		return true;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
		if (dlcIcon.sprite != null)
		{
			Resources.UnloadAsset(dlcIcon.sprite);
			dlcIcon.sprite = null;
		}
		if (coroutine != null)
		{
			StopCoroutine(coroutine);
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private void ShowDLcChildItems(List<Item> items, Transform parent, Transform prefab)
	{
		for (int i = parent.childCount; i < items.Count; i++)
		{
			_ = UnityEngine.Object.Instantiate(prefab, parent).gameObject;
		}
		int j;
		for (j = 0; j < parent.childCount; j++)
		{
			if (j >= items.Count)
			{
				parent.GetChild(j).SetActivate(active: false);
				continue;
			}
			parent.GetChild(j).SetActivate(active: true);
			parent.GetChild(j).GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
			{
				CommonTipView.Instance.ShowItemDetail(items[j], Input.mousePosition, mbFromDaTing: false, showButton: false);
			};
		}
	}

	private void OnClickPurchase()
	{
		StartCoroutine(StartPurchase());
	}

	private void OnClickRestore()
	{
	}

	private IEnumerator StartPurchase()
	{
		yield return null;
		_ = selectHolder.ItemData;
	}

	private void OnClickClose()
	{
		if (!SafeClose())
		{
			Close();
		}
	}
}
