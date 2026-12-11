using System.Collections;
using System.Collections.Generic;
using System.IO;
using DG.Tweening;
using Steamworks;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FileItemSlot : UIItemSlot
{
	public FileView m_FileView;

	public new TextMeshProUGUI name;

	public TextMeshProUGUI posStr;

	public Image icon;

	public TextMeshProUGUI saveTime;

	public TextMeshProUGUI gameTime;

	public GameObject gbnull;

	public GameObject gbHave;

	public TextMeshProUGUI versionName;

	public TextMeshProUGUI nanduText;

	public GameObject gbDelete;

	public Sprite m_UploadSpHui;

	public Sprite m_UploadSp;

	public Sprite m_DonwloadSp;

	private Button btn_Slot;

	public Button m_UpDownBtn;

	private Button m_btnDelete;

	public Button m_btnRead;

	private bool m_IsUpload;

	[HideInInspector]
	public bool m_IsYun;

	public Image img_select;

	public int slotIndex;

	public FileInfoItemData fileData;

	public Image img_Add;

	public TextMeshProUGUI maintaskText;

	public TextMeshProUGUI txt_index;

	public Image img_Quick;

	public List<GameObject> fixitemBGs;

	private Image bg;

	protected override void Awake()
	{
		base.Awake();
		m_UpDownBtn = base.transform.FindChildCustom<Button>("UpDownBtn");
		m_UpDownBtn.onClick.RemoveAllListeners();
		m_UpDownBtn.onClick.AddListener(OnUpDownBtnClick);
		m_btnDelete = base.transform.FindChildCustom<Button>("btnDelete");
		m_btnDelete.onClick.RemoveAllListeners();
		m_btnDelete.onClick.AddListener(ClickDelete);
		btn_Slot = GetComponent<Button>();
		btn_Slot.onClick.RemoveAllListeners();
		bg = gbnull.GetComponent<Image>();
		if (img_select != null)
		{
			img_select.SetActivate(active: false);
		}
		if (AppGame.Instance.m_MobileTest)
		{
			if (m_btnRead != null)
			{
				m_btnRead.onClick.AddListener(OnBtnReadClick);
			}
		}
		else
		{
			PointerInOutClickComponnet orAddComponent = this.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseIn = delegate
			{
				OnSelected();
			};
			orAddComponent.On_MouseOut = delegate
			{
				OnDeselected();
			};
		}
		btn_Slot.onClick.AddListener(delegate
		{
			OnClickItem();
		});
		if (img_Quick != null)
		{
			img_Quick.SetActivate(active: false);
		}
	}

	public void OnBtnReadClick()
	{
		m_FileView.OnBtnReadClick(this);
		mItemGrid?.SelectItemSlot(this);
	}

	public IEnumerator AnimationStart()
	{
		gbHave.transform.DOLocalMoveX(525f, 0.15f);
		yield return new WaitForSeconds(0.15f);
		gbHave.transform.DOLocalMoveX(450f, 0.15f);
	}

	protected override void Update()
	{
		if (slotIndex == FileView.fixFileIndex && fixitemBGs != null && fixitemBGs.Count >= 2 && bg != null)
		{
			if (AppGame.Instance.m_IsSteamTest && SteamManager.Initialized && SteamUtils.IsSteamRunningOnSteamDeck())
			{
				fixitemBGs[1].SetActivate(active: true);
				fixitemBGs[0].SetActivate(active: false);
			}
			else if (WorldManager.Instance.IsShouBing())
			{
				fixitemBGs[1].SetActivate(active: true);
				fixitemBGs[0].SetActivate(active: false);
			}
			else
			{
				fixitemBGs[0].SetActivate(active: true);
				fixitemBGs[1].SetActivate(active: false);
			}
		}
	}

	protected override void OnSelected()
	{
		if (img_select != null)
		{
			img_select.SetActivate(active: true);
		}
	}

	protected override void OnDeselected()
	{
		if (img_select != null)
		{
			img_select.SetActivate(active: false);
		}
	}

	public void ClickDelete()
	{
		if (slotIndex == GameSaving.AutoSlotIndex && !AppGame.Instance.m_MobileTest)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(ComString.autoslotreserved);
			return;
		}
		string path = GameSaving.GetSavePath() + GameSaving.savefilename + slotIndex;
		if (m_IsYun)
		{
			path = GameSaving.GetSavePath() + GameSaving.savefilename + slotIndex + "_Y";
			MessageBox.Instance.Show(LocalString.deleteyundata, delegate
			{
				FileView.Instance.DeleteOneFile(slotIndex);
				if (File.Exists(path))
				{
					DeleteData(path);
				}
			});
		}
		else if (File.Exists(path))
		{
			MessageBox.Instance.Show(LocalString.deletedata, delegate
			{
				DeleteData(path);
			});
		}
		if (AppGame.Instance.m_MobileTest)
		{
			mItemGrid?.SelectItemSlot(this);
		}
	}

	private void DeleteData(string path)
	{
		File.Delete(path);
		if (File.Exists(path + ".json"))
		{
			File.Delete(path + ".json");
		}
		m_FileView.Dirty(isRightNow: true);
	}

	public void RefreshUI(FileInfoItemData fileData, bool isLoad = true)
	{
		if (fileData == null)
		{
			gbnull.SetActive(value: true);
			gbHave.SetActive(value: false);
			gbDelete.SetActive(value: false);
			m_btnRead.SetActivate(active: false);
			return;
		}
		this.fileData = fileData;
		if (fileData.bNull)
		{
			gbnull.SetActive(value: true);
			gbHave.SetActive(value: false);
			gbDelete.SetActive(value: false);
			m_btnRead.SetActivate(active: false);
		}
		else
		{
			if (m_FileView.m_IsYun)
			{
				if (m_UpDownBtn == null)
				{
					m_UpDownBtn = base.transform.FindChildCustom<Button>("UpDownBtn");
				}
				m_UpDownBtn.SetActivate(active: false);
			}
			gbnull.SetActive(value: false);
			gbHave.SetActive(value: true);
			gbDelete.SetActive(value: true);
			m_btnRead.SetActivate(isLoad);
			name.SetLocalText(fileData.name);
			if (fileData.modelId != 0)
			{
				icon.sprite = Tools.GetIconSprite(IconType.IT_FileIcon, $"{fileData.modelId}");
			}
			if (fileData.maintaskName != null && fileData.maintaskName.Length <= 300)
			{
				if (long.TryParse(fileData.maintaskName, out var result))
				{
					QuestPrototype infoById = QuestPrototype.GetInfoById(result);
					if (infoById != null)
					{
						maintaskText.SetLocalText(QuestPrototype.GetNameStr(infoById));
					}
					else
					{
						maintaskText.SetLocalText("");
					}
				}
				else
				{
					maintaskText.SetLocalText(fileData.maintaskName);
				}
			}
			else
			{
				maintaskText.SetLocalText("");
			}
			if (slotIndex == FileView.fixFileIndex)
			{
				img_Quick.SetActivate(active: true);
				txt_index.SetActivate(active: false);
			}
			else
			{
				txt_index.SetLocalText(((slotIndex >= FileView.fixFileIndex) ? slotIndex : (slotIndex + 1)).ToString());
			}
			saveTime.SetLocalText(fileData.saveTime);
			int num = (int)fileData.gameTime / 60;
			int num2 = num / 60;
			int num3 = num % 60;
			versionName.SetLocalText(fileData.saveFileVersion.ToString());
			if (nanduText != null)
			{
				string text = "";
				text = ((fileData.gameType == GameSaving.GAME_TYPE.GT_ZHENSHI) ? (LocalString.gameMode_3 + "·") : ((fileData.gameType == GameSaving.GAME_TYPE.GT_XIANE) ? (LocalString.gameMode_2 + "·") : ((fileData.gameType == GameSaving.GAME_TYPE.GT_SHUANGWEN) ? (LocalString.gameMode_1 + "·") : ((fileData.gameType != GameSaving.GAME_TYPE.GT_DANGMO) ? "" : (LocalString.gameMode_4 + "·")))));
				switch (fileData.gameDiff)
				{
				case GameSaving.GAME_DIFF.GD_JIANGHUXIAOZU:
					text = text + "<color=#72a664>" + LocalString.jianghuxiaozu + "(" + LocalString.easy + ")</color> ";
					break;
				case GameSaving.GAME_DIFF.GD_WULINXINXIU:
					text = text + "<color=#6ca2b4>" + LocalString.wulinxinxiu + "(" + LocalString.standard + ")</color> ";
					break;
				case GameSaving.GAME_DIFF.GD_WUDAOZONGSHI:
					text = text + "<color=#b58750>" + LocalString.wudaozongshi + "(" + LocalString.difficult + ")</color> ";
					break;
				case GameSaving.GAME_DIFF.GD_GAISHIBAZHU:
					text = text + "<color=#936acc>" + LocalString.gaishibazhu + "(" + LocalString.hard + ")</color> ";
					break;
				case GameSaving.GAME_DIFF.GD_DUBUTIANXIA:
					text = text + "<color=#ae5446>" + LocalString.dubutianxia + "(" + LocalString.hell + ")</color> ";
					break;
				}
				nanduText.SetLocalText(text);
			}
			gameTime.SetLocalText($"{num2:D2}:{num3:D2}");
		}
		if (fileData.bAutoFile)
		{
			gbDelete.SetActive(value: false);
		}
	}

	public void SetCanUpload(bool isUpload)
	{
		m_IsUpload = isUpload;
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		m_FileView.ChangeSelect(this);
	}

	private void OnUpDownBtnClick()
	{
		if (fileData != null && !fileData.bNull)
		{
			if (m_IsUpload)
			{
				FileView.Instance.UploadOneFiles(slotIndex);
			}
			else
			{
				FileView.Instance.DownloadOneFiles(1);
			}
		}
	}
}
