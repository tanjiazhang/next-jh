using System;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapMark : Form
{
	public Sprite[] customTargetSprites;

	public TextMeshProUGUI txt_CustomTargetNum;

	public Button btn_ClearOne;

	public Button btn_ClearAll;

	public GameObject m_content;

	public RectTransform m_markPrefab;

	public RectTransform img_Select;

	private Action<bool> onClearButtonClickedEvent;

	private Action onCloseEvent;

	private Vector3 custumTargetVec;

	private int selectedIndex;

	private Vector2 sizeDelta;

	private GameObject selectedMarkIcon;

	public static MapMark Instance => HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MapMark, "mapMark") as MapMark;

	protected override void Awake()
	{
		base.Awake();
		btn_ClearOne.onClick.AddListener(delegate
		{
			Clear(isClearAll: false);
		});
		btn_ClearAll.onClick.AddListener(delegate
		{
			Clear(isClearAll: true);
		});
		if (WorldManager.Instance.m_PlayerEntity.m_customTargetInfos == null)
		{
			txt_CustomTargetNum.SetLocalText(string.Format(LocalString.marknum, 0));
		}
		else
		{
			txt_CustomTargetNum.SetLocalText(string.Format(LocalString.marknum, WorldManager.Instance.m_PlayerEntity.m_customTargetInfos.Count));
		}
		for (int num = 0; num < customTargetSprites.Length; num++)
		{
			RectTransform rect = m_content.transform.GetChild(num).GetComponent<RectTransform>();
			rect.SetActivate(active: true);
			rect.GetOrAddComponent<Image>().sprite = customTargetSprites[num];
			PointerInOutClickComponnet orAddComponent = rect.GetOrAddComponent<PointerInOutClickComponnet>();
			sizeDelta = rect.sizeDelta;
			orAddComponent.On_MouseIn = delegate
			{
				OnPointerEnter(rect.gameObject);
			};
			orAddComponent.On_MouseOut = delegate
			{
				OnPointerExit(rect.gameObject);
			};
			orAddComponent.On_MouseClickLeft = delegate
			{
				OnPointerClick(rect.gameObject);
			};
		}
		img_Select?.SetActivate(active: false);
		m_content.GetComponent<GridLayoutGroup>().enabled = false;
		selectedIndex = 0;
	}

	public void ChangeClearOneButtonState(bool isInteractable)
	{
		btn_ClearOne.interactable = isInteractable;
		btn_ClearOne.GetComponent<Image>().raycastTarget = isInteractable;
		if (isInteractable)
		{
			selectedMarkIcon = null;
			img_Select?.SetActivate(active: false);
		}
		btn_ClearOne.GetComponent<XBtn>().SetButtonInteractable(isInteractable);
	}

	public void SetCloseEvent(Action callback)
	{
		onCloseEvent = callback;
	}

	public void SetClearButtonCallback(Vector3 vector, Action<bool> callback)
	{
		onClearButtonClickedEvent = callback;
		custumTargetVec = vector;
	}

	public bool OnMark(Vector3 markPos)
	{
		if (selectedMarkIcon == null)
		{
			return false;
		}
		custumTargetVec = markPos;
		AlterPlayerData(selectedMarkIcon);
		OnClickClose();
		return true;
	}

	public void Clear(bool isClearAll)
	{
		if (WorldManager.Instance.m_PlayerEntity.m_customTargetInfos != null)
		{
			if (isClearAll)
			{
				MessageBox.Instance.Show(LocalString.deleteMark, delegate
				{
					if (MainView.instance != null)
					{
						foreach (CustomTargetInfoData customTargetInfo in WorldManager.Instance.m_PlayerEntity.m_customTargetInfos)
						{
							MainView.instance.m_MapPart.PoolRect(customTargetInfo.rectTransform);
						}
					}
					WorldManager.Instance.m_PlayerEntity.m_customTargetInfos.Clear();
					onClearButtonClickedEvent?.Invoke(isClearAll);
				});
			}
			else
			{
				CustomTargetInfoData customTargetInfoData = WorldManager.Instance.m_PlayerEntity.m_customTargetInfos.Find((CustomTargetInfoData p) => p.data.posX == custumTargetVec.x && p.data.posY == custumTargetVec.y && p.data.posZ == custumTargetVec.z);
				if (customTargetInfoData != null)
				{
					if (MainView.instance != null)
					{
						MainView.instance.m_MapPart.PoolRect(customTargetInfoData.rectTransform);
					}
					WorldManager.Instance.m_PlayerEntity.m_customTargetInfos.Remove(customTargetInfoData);
				}
				onClearButtonClickedEvent?.Invoke(isClearAll);
			}
		}
		OnClickClose();
	}

	protected void OnPointerEnter(GameObject go)
	{
		RectTransform rect = go.GetComponent<RectTransform>();
		Sequence sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		sequence.Append(DOTween.To(() => 0f, delegate(float v)
		{
			rect.sizeDelta = Vector2.Lerp(rect.sizeDelta, sizeDelta * 1.2f, v);
		}, 1f, 0.25f)).AppendCallback(delegate
		{
			sequence = null;
		});
	}

	private void OnPointerExit(GameObject go)
	{
		RectTransform component = go.GetComponent<RectTransform>();
		Sequence sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		sequence.Append(component.DOSizeDelta(sizeDelta, 0.4f)).AppendCallback(delegate
		{
			sequence = null;
		});
	}

	private void OnPointerClick(GameObject go)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			selectedMarkIcon = go;
			img_Select?.SetActivate(active: true);
			img_Select.SetParent(selectedMarkIcon.transform);
			img_Select.localPosition = Vector3.zero;
			img_Select.localScale = Vector3.one;
			MapViewNew.Instance.InvokeMapTipAction();
		}
		else
		{
			AlterPlayerData(go);
			OnClickClose();
		}
	}

	private void AlterPlayerData(GameObject go)
	{
		if (WorldManager.Instance.m_PlayerEntity.m_customTargetInfos == null)
		{
			return;
		}
		for (int i = 0; i < m_content.transform.childCount; i++)
		{
			if (m_content.transform.GetChild(i).gameObject == go)
			{
				selectedIndex = i;
				break;
			}
		}
		_ = custumTargetVec;
		CustomTargetInfoData customTargetInfoData = WorldManager.Instance.m_PlayerEntity.m_customTargetInfos.Find((CustomTargetInfoData p) => p.data.posX == custumTargetVec.x && p.data.posY == custumTargetVec.y && p.data.posZ == custumTargetVec.z);
		if (customTargetInfoData != null)
		{
			customTargetInfoData.data.index = selectedIndex + 1;
			return;
		}
		CustomTargetInfoData customTargetInfoData2 = new CustomTargetInfoData();
		customTargetInfoData2.data = new CustomTargetInfo
		{
			posX = custumTargetVec.x,
			posY = custumTargetVec.y,
			posZ = custumTargetVec.z,
			index = selectedIndex + 1
		};
		WorldManager.Instance.m_PlayerEntity.m_customTargetInfos.Add(customTargetInfoData2);
	}

	public void OnClickClose()
	{
		m_DisableEscClose = false;
		if (!SafeClose())
		{
			Close();
		}
	}

	public override void Close()
	{
		base.Close();
		onCloseEvent?.Invoke();
	}
}
