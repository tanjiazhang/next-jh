using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FabricationResult : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI titleText;

	[SerializeField]
	private Button closeBtn;

	[SerializeField]
	private Button maskBtn;

	[SerializeField]
	private VirtualGrid grid;

	[SerializeField]
	private GameObject singleItemShow;

	[SerializeField]
	private Image iconBGImg;

	[SerializeField]
	private Image iconImg;

	[SerializeField]
	private TextMeshProUGUI nameText;

	[SerializeField]
	private TextMeshProUGUI attriText;

	[SerializeField]
	private Transform attriTextsParent;

	[SerializeField]
	private List<TextMeshProUGUI> attriTexts;

	private void Start()
	{
		closeBtn.onClick.AddListener(OnCloseResult);
		maskBtn.onClick.AddListener(OnCloseResult);
	}

	private void OnEnable()
	{
		FabricationView.m_Instance.m_DisableEscClose = true;
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Message);
	}

	private void OnDisable()
	{
		FabricationView.m_Instance.m_DisableEscClose = false;
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
	}

	public void ShowResult()
	{
		base.gameObject.SetActivate(active: true);
		titleText.SetLocalText(LocalStringArray.FabricationDes[(int)(FabricationView.Instance.LivingType - 1)] + LocalString.complete);
		switch (FabricationView.Instance.LivingType)
		{
		case LivingType.L_ELIXIR:
		case LivingType.L_SMELT:
		case LivingType.L_DAB:
		case LivingType.L_SEW:
			grid.SetActivate(active: true);
			singleItemShow.SetActivate(active: false);
			grid.ProvideDatas(FabricationView.Instance.CreateItems);
			break;
		case LivingType.L_WINE:
		case LivingType.L_COOK:
		{
			grid.SetActivate(active: false);
			singleItemShow.SetActivate(active: true);
			Item item = FabricationView.Instance.CreateItems[0];
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < FabricationView.Instance.CreateItemsRet.Count; i++)
			{
				if (FabricationView.Instance.CreateItemsRet[i])
				{
					if (FabricationView.Instance.CreateItems[i].m_pProtoId == item.m_pProtoId)
					{
						num++;
					}
				}
				else
				{
					num2++;
				}
			}
			item.SetOverlap(num);
			iconBGImg.sprite = item.IconBGNotEquip_NOS();
			iconImg.sprite = item.Icon_NOS();
			attriTextsParent.SetActivate(active: false);
			attriText.SetLocalText(item.GetItemMiscvaluePurpose());
			nameText.SetLocalText($"{item.NameDes_NOS} <color={Tools.QualityColor[1]}>x{item.GetOverlap()}</color>" + $" <color={Tools.QualityColor[0]}>{LocalString.fail}x{num2}</color>");
			break;
		}
		}
	}

	public void Close()
	{
		base.gameObject.SetActivate(active: false);
	}

	private void ShowItemTip(Item createItem)
	{
		if (createItem.Proto_NOS().notShowTip == 0)
		{
			string text = "";
			if (createItem.m_Quality > 0 && (ItemEquip.mTemplateList.ContainsKey(createItem.m_pProtoId) || (createItem.Proto_NOS().type == 3 && (createItem.Proto_NOS().subType == 12 || createItem.Proto_NOS().subType == 13))) && createItem.Proto_NOS().wordentrygroup > 0)
			{
				text = LocalString.weibo;
			}
			string qualityDesNew = Tools.GetQualityDesNew(createItem.m_Quality, $"{text + createItem.Name_NOS} x {createItem.Amount_NOS}");
			HintUILayer.Instance.PopGetItemMsg(qualityDesNew, LocalString.get, createItem.Proto_NOS());
		}
	}

	public void OnCloseResult()
	{
		base.gameObject.SetActivate(active: false);
		switch (FabricationView.Instance.LivingType)
		{
		case LivingType.L_ELIXIR:
		case LivingType.L_SMELT:
		case LivingType.L_DAB:
		case LivingType.L_SEW:
		{
			for (int j = 0; j < FabricationView.Instance.CreateItemsRet.Count; j++)
			{
				if (!FabricationView.Instance.CreateItemsRet[j])
				{
					continue;
				}
				Item item2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(FabricationView.Instance.CreateItems[j].m_pProtoId, 1, mbPopMsgBox: false);
				item2.CreateData(FabricationView.Instance.CreateItems[j]);
				ShowItemTip(FabricationView.Instance.CreateItems[j]);
				if (item2 != null && item2.m_pProtoId >= 50500 && item2.m_pProtoId < 51000 && WorldManager.Instance?.m_PlayerEntity != null)
				{
					if (!WorldManager.Instance.m_PlayerEntity.livingCreatedShenBinItems.ContainsKey(item2.m_pProtoId))
					{
						WorldManager.Instance.m_PlayerEntity.livingCreatedShenBinItems[item2.m_pProtoId] = 1;
					}
					else
					{
						WorldManager.Instance.m_PlayerEntity.livingCreatedShenBinItems[item2.m_pProtoId]++;
					}
					FabricationView.Instance.OnClickClose();
				}
			}
			break;
		}
		case LivingType.L_WINE:
		case LivingType.L_COOK:
		{
			Dictionary<Item, int> dictionary = new Dictionary<Item, int>();
			Dictionary<long, Item> dictionary2 = new Dictionary<long, Item>();
			for (int i = 0; i < FabricationView.Instance.CreateItemsRet.Count; i++)
			{
				if (FabricationView.Instance.CreateItemsRet[i])
				{
					Item item = FabricationView.Instance.CreateItems[i];
					if (dictionary2.TryGetValue(item.m_pProtoId, out var value))
					{
						dictionary[value]++;
						continue;
					}
					dictionary2.Add(item.m_pProtoId, item);
					dictionary.Add(item, 1);
				}
			}
			if (dictionary.Count <= 0)
			{
				break;
			}
			foreach (KeyValuePair<Item, int> item3 in dictionary)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(item3.Key.m_pProtoId, item3.Value).CreateData(item3.Key);
			}
			break;
		}
		}
		FabricationView.m_Instance.Refresh();
		MPEventArgs args = new MPEventArgs(MPETypes.DaZaoFinish);
		MPEventManager.Instance.AddNewEvent(args);
	}

	public bool GetResult(Item item)
	{
		int index = 0;
		for (int i = 0; i < FabricationView.Instance.CreateItems.Count; i++)
		{
			if (item == FabricationView.Instance.CreateItems[i])
			{
				index = i;
				break;
			}
		}
		return FabricationView.Instance.CreateItemsRet[index];
	}
}
