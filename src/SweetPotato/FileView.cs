using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DG.Tweening;
using LitJson;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class FileView : Form
{
	public struct MAGIC
	{
		public static byte[] MAGIC_STR = new byte[8] { 83, 80, 76, 73, 84, 74, 83, 78 };

		public int headLength;
	}

	public static FileView Instance;

	public Button m_uploadOrDownloadBtn;

	public Sprite m_UploadSprite;

	public Sprite m_DownloadSprite;

	private List<UIItemData> lstdata = new List<UIItemData>();

	private bool m_isLoad;

	private bool m_bShowAutoSavingFile;

	[SerializeField]
	public FileItemSlot[] fileSlots;

	[SerializeField]
	private FileItemSlot[] selfSlots;

	[SerializeField]
	private FileItemSlot[] yunSlots;

	[SerializeField]
	private FileItemSlot yunSlotItem;

	private List<Task> m_Tasks = new List<Task>();

	public bool m_IsYun;

	private Action m_UploadSuccessAction;

	public Button btn_YunOpen;

	public Button btn_YunClose;

	public GameObject[] go_Root;

	public Button btn_UpAll;

	public Button btn_DownAll;

	public Button btn_Upload;

	public Button btn_Download;

	public TextMeshProUGUI txt_Name;

	public Button btn_OnChange;

	public ScrollRect[] m_scrollRects;

	public Image img_Title;

	public TextMeshProUGUI title;

	public Sprite[] sp_titles;

	public RectTransform waitRect;

	public Image waitCircle;

	public GameObject go_wait;

	public Image img_yuan;

	public Image img_wait;

	public Sprite[] sp_waitTitles;

	public FileItemSlot fixedFile;

	private bool m_IsAuto;

	public Button btn_Auto;

	public Button btn_Back;

	public float testV;

	public ScrollDetector m_ScrollDetector;

	public float waitScrollTime;

	public float curWaitTime;

	public float distance;

	public float animTime;

	public int curYunSelectIndex;

	public GameObject[] selectList;

	public GameObject[] unSelectList;

	public UIItemGrid BenDiItemGrid;

	public UIItemGrid YuBenDiItemGrid;

	public UIItemGrid YuItemGrid;

	public Button btn_Close;

	public static int fixFileIndex = 8;

	public static Action OnCreateRoleEvent;

	private bool bCanClose = true;

	private bool isChecked;

	private bool autosave;

	private bool isWaitUP;

	private bool isWaitDOWN;

	private FileItemSlot curItemSlot;

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.File);
		WorldManager.Instance.FreezeTime();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.File);
		WorldManager.Instance.UnFreezeTime();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		go_wait.SetActivate(active: false);
		waitRect.SetActivate(active: false);
		go_Root[1].SetActivate(active: false);
		go_Root[0].SetActivate(active: true);
		fixedFile.slotIndex = fixFileIndex;
		fixedFile.SetActivate(!AppGame.Instance.m_MobileTest);
		if (YuItemGrid != null)
		{
			YuItemGrid.gameObject.SetActive(value: false);
		}
		for (int i = 0; i < fileSlots.Count(); i++)
		{
			fileSlots[i].slotIndex = ((i < fixFileIndex) ? i : (i + 1));
			fileSlots[i].SetActivate(active: true);
		}
		for (int j = 0; j < selfSlots.Count(); j++)
		{
			selfSlots[j].slotIndex = ((j < fixFileIndex) ? j : (j + 1));
			selfSlots[j].SetActivate(active: true);
		}
		for (int k = 0; k < yunSlots.Count(); k++)
		{
			yunSlots[k].slotIndex = ((k < fixFileIndex) ? k : (k + 1));
			yunSlots[k].SetActivate(active: true);
		}
		if (AppGame.Instance.m_IsLenovoLegionZoneGame)
		{
			btn_YunOpen.gameObject.SetActivate(active: false);
		}
		btn_YunOpen.onClick.AddListener(delegate
		{
			if (string.IsNullOrEmpty(UploadFile.Token))
			{
				HintUILayer.Instance.PopMsgBox(LocalString.xianlogin);
				UploadFile uploadFile = MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile;
				uploadFile.ShowRegisloginPart();
				uploadFile.m_Action = delegate
				{
					txt_Name.SetLocalText(uploadFile.loginName.text);
					m_IsYun = true;
					OnReset();
					go_Root[(!m_IsYun) ? 1u : 0u].SetActivate(active: false);
					go_Root[m_IsYun ? 1 : 0].SetActive(value: true);
				};
			}
			else
			{
				m_IsYun = true;
				UploadFile.GetUserInfo(delegate
				{
					OnReset();
				});
				go_Root[(!m_IsYun) ? 1u : 0u].SetActivate(active: false);
				go_Root[m_IsYun ? 1 : 0].SetActive(value: true);
				RefreshPosition();
			}
		});
		btn_YunClose.onClick.AddListener(delegate
		{
			OnYunClose();
		});
		btn_UpAll.onClick.AddListener(UploadAllFiles);
		btn_DownAll.onClick.AddListener(DownLoadAllFiles);
		btn_OnChange.onClick.AddListener(OnChange);
		m_scrollRects[1].onValueChanged.AddListener(Scroll1Change);
		m_scrollRects[2].onValueChanged.AddListener(Scroll2Change);
		btn_Auto.onClick.AddListener(OnClickAuto);
		btn_Back.onClick.AddListener(OnClickAutoBack);
		for (int num = 0; num < selectList.Length; num++)
		{
			selectList[num].SetActivate(active: false);
			unSelectList[num].SetActivate(active: true);
		}
		if (btn_Upload != null)
		{
			btn_Upload.onClick.AddListener(Upload);
		}
		if (btn_Download != null)
		{
			btn_Download.onClick.AddListener(Download);
		}
	}

	private void Upload()
	{
		FileItemSlot fileItemSlot = curItemSlot;
		if (!(fileItemSlot == null) && fileItemSlot.fileData != null && !fileItemSlot.fileData.bNull)
		{
			UploadOneFiles(curItemSlot.slotIndex);
		}
	}

	private void Download()
	{
		if (yunSlotItem.fileData != null && !yunSlotItem.fileData.bNull)
		{
			DownloadOneFiles(1);
		}
	}

	private void OnYunClose()
	{
		go_Root[m_IsYun ? 1 : 0].SetActivate(active: false);
		go_Root[(!m_IsYun) ? 1u : 0u].SetActive(value: true);
		m_IsYun = !m_IsYun;
		OnReset();
		RefreshPosition();
	}

	public override bool ProcessEscKey()
	{
		if (bCanClose)
		{
			OnClickClose();
			return true;
		}
		return false;
	}

	protected override void Update()
	{
		img_yuan.material = null;
		img_yuan.transform.Rotate(new Vector3(0f, 0f, 2f));
		if ((bool)waitCircle)
		{
			waitCircle.transform.Rotate(new Vector3(0f, 0f, 2f));
		}
		if (AppGame.Instance.m_MobileTest)
		{
			return;
		}
		testV = m_scrollRects[1].verticalNormalizedPosition;
		if (m_ScrollDetector.isDragging)
		{
			curWaitTime = 0f;
			for (int i = 0; i < selfSlots.Length; i++)
			{
				selfSlots[i].m_UpDownBtn.SetActivate(active: false);
			}
			yunSlotItem.m_UpDownBtn.SetActivate(active: false);
		}
		else
		{
			curWaitTime += Time.unscaledDeltaTime;
		}
		if (Input.mouseScrollDelta.y != 0f)
		{
			curWaitTime = 0f;
			for (int j = 0; j < selfSlots.Length; j++)
			{
				selfSlots[j].m_UpDownBtn.SetActivate(active: false);
			}
			yunSlotItem.m_UpDownBtn.SetActivate(active: false);
		}
		if (!(curWaitTime > waitScrollTime))
		{
			return;
		}
		float verticalNormalizedPosition = m_scrollRects[1].verticalNormalizedPosition;
		float num = 1f / (float)(selfSlots.Length - 1);
		bool flag = true;
		for (int num2 = selfSlots.Length - 1; num2 >= 0; num2--)
		{
			if (verticalNormalizedPosition > num * (float)num2 || Math.Abs(verticalNormalizedPosition - num * (float)num2) < distance)
			{
				if (Mathf.Abs(verticalNormalizedPosition - num * (float)num2) > distance)
				{
					flag = false;
					DOTween.To(() => m_scrollRects[1].verticalNormalizedPosition, delegate(float x)
					{
						m_scrollRects[1].verticalNormalizedPosition = x;
					}, num * (float)(num2 + 1), animTime).SetUpdate(isIndependentUpdate: true);
				}
				break;
			}
		}
		if (flag)
		{
			curYunSelectIndex = selfSlots.Length - 1 - (int)Math.Round(m_scrollRects[1].verticalNormalizedPosition / num);
			curYunSelectIndex = Math.Clamp(curYunSelectIndex, 0, selfSlots.Length - 1);
			selfSlots[curYunSelectIndex].m_UpDownBtn.SetActivate(active: true);
			for (int num3 = 0; num3 < selfSlots.Length; num3++)
			{
				if (num3 != curYunSelectIndex)
				{
					selfSlots[num3].m_UpDownBtn.SetActivate(active: false);
				}
			}
			yunSlotItem.m_UpDownBtn.SetActivate(active: true);
			if (curYunSelectIndex >= fixFileIndex)
			{
				curYunSelectIndex++;
			}
		}
		curWaitTime = 0f;
	}

	private void Scroll1Change(Vector2 arg0)
	{
		m_scrollRects[2].verticalNormalizedPosition = m_scrollRects[1].verticalNormalizedPosition;
	}

	private void Scroll2Change(Vector2 arg0)
	{
		m_scrollRects[1].verticalNormalizedPosition = m_scrollRects[2].verticalNormalizedPosition;
	}

	private void ScrollChange()
	{
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_FILE_VIEW;
	}

	protected override void OnOpen()
	{
		AudioController.PlayBtn("system_cundudang");
		m_bShowAutoSavingFile = false;
		base.OnOpen();
		CameraControllerNew.Instance.SceneHide(isHide: true);
	}

	protected override void OnClose()
	{
		base.OnClose();
		CameraControllerNew.Instance.SceneHide(isHide: false);
	}

	protected override void OnReset()
	{
		base.OnReset();
		ReadData();
	}

	public void HasChecked()
	{
		isChecked = true;
	}

	public void Show(bool isLoad, bool canClose = true)
	{
		m_isLoad = isLoad;
		isChecked = false;
		if (img_Title != null)
		{
			img_Title.sprite = sp_titles[(!m_isLoad) ? 1u : 0u];
		}
		if (title != null)
		{
			title.SetLocalText(isLoad ? LocalString.dudang : LocalString.cundang);
		}
		btn_Auto.SetActivate(m_isLoad);
		ReadData();
		ShowAutoManualUI();
		bCanClose = canClose;
		btn_Close.SetActivate(bCanClose);
		autosave = false;
	}

	public void OpenAutoSaveList()
	{
		if (!Directory.Exists(GameSaving.GetAutoSavePath()))
		{
			Directory.CreateDirectory(GameSaving.GetAutoSavePath());
		}
		autosave = true;
		lstdata.Clear();
		FileInfo[] files = new DirectoryInfo(GameSaving.GetAutoSavePath()).GetFiles();
		for (int num = files.Length - 1; num >= 0; num--)
		{
			if (files[num].Name.Contains(GameSaving.autosavefilename) && !files[num].Name.Contains("meta") && !files[num].Name.EndsWith("tmp"))
			{
				using FileStream fileStream = files[num].Open(FileMode.Open);
				using BinaryReader binaryReader = new BinaryReader(fileStream);
				if (fileStream != null)
				{
					JsonData jsonData = JsonMapper.ToObject(binaryReader.ReadString());
					FileInfoItemData fileInfoItemData = new FileInfoItemData();
					if (jsonData.Keys.Contains("saveTime"))
					{
						fileInfoItemData.saveTime = jsonData["saveTime"].ToString();
					}
					if (jsonData.Keys.Contains("gameTime"))
					{
						fileInfoItemData.gameTime = (long)jsonData["gameTime"];
					}
					fileInfoItemData.filename = files[num].Name;
					if (jsonData.Keys.Contains("gameVersion"))
					{
						fileInfoItemData.saveFileVersion = (int)jsonData["gameVersion"];
					}
					if (jsonData.Keys.Contains("m_GameDiff"))
					{
						fileInfoItemData.gameDiff = (GameSaving.GAME_DIFF)(int)jsonData["m_GameDiff"];
					}
					if (jsonData.Keys.Contains("m_ModelId"))
					{
						fileInfoItemData.modelId = (int)jsonData["m_ModelId"];
					}
					fileInfoItemData.bNull = false;
					fileInfoItemData.bAutoFile = true;
					lstdata.Add(fileInfoItemData);
					binaryReader.Close();
				}
				fileStream.Close();
			}
		}
	}

	private void ShowAutoManualUI()
	{
	}

	private void RefreshPosition()
	{
		for (int i = 0; i < m_scrollRects.Length; i++)
		{
			m_scrollRects[i].verticalNormalizedPosition = 1f;
		}
	}

	private void CheckSelectClick()
	{
		for (int i = 0; i < selectList.Length; i++)
		{
			selectList[i].SetActivate(active: false);
			unSelectList[i].SetActivate(active: true);
		}
		if (m_IsYun)
		{
			selectList[1].SetActivate(active: true);
			unSelectList[1].SetActivate(active: false);
		}
		else if (m_IsAuto)
		{
			selectList[2].SetActivate(active: true);
			unSelectList[2].SetActivate(active: false);
		}
		else
		{
			selectList[0].SetActivate(active: true);
			unSelectList[0].SetActivate(active: false);
		}
	}

	public void OnClickAuto()
	{
		if (m_IsYun)
		{
			OnYunClose();
		}
		m_IsAuto = true;
		btn_Back.SetActivate(active: true);
		ReadData();
	}

	private void OnClickAutoBack()
	{
		if (m_IsYun)
		{
			OnYunClose();
		}
		m_IsAuto = false;
		ReadData();
	}

	private void ReadData()
	{
		FileInfoItemData fileInfoItemData = new FileInfoItemData();
		fileInfoItemData.bNull = true;
		fixedFile.RefreshUI(fileInfoItemData, m_isLoad);
		fixedFile.SetCanUpload(isUpload: true);
		fixedFile.img_Add.SetActivate(active: false);
		fixedFile.SetActivate(!m_IsAuto && !AppGame.Instance.m_MobileTest);
		for (int i = 0; i < fileSlots.Length; i++)
		{
			FileInfoItemData fileInfoItemData2 = new FileInfoItemData();
			fileInfoItemData2.bNull = true;
			fileSlots[i].RefreshUI(fileInfoItemData2, m_isLoad);
			fileSlots[i].SetCanUpload(isUpload: true);
			fileSlots[i].img_Add.SetActivate(!m_isLoad);
			fileSlots[i].SetActivate(i < fixFileIndex || !m_IsAuto);
		}
		for (int j = 0; j < selfSlots.Length; j++)
		{
			FileInfoItemData fileInfoItemData3 = new FileInfoItemData();
			fileInfoItemData3.bNull = true;
			selfSlots[j].RefreshUI(fileInfoItemData3, m_isLoad);
			selfSlots[j].SetCanUpload(isUpload: true);
		}
		yunSlotItem.RefreshUI(null);
		for (int k = 0; k < yunSlots.Length; k++)
		{
			FileInfoItemData fileInfoItemData4 = new FileInfoItemData();
			fileInfoItemData4.bNull = true;
			yunSlots[k].RefreshUI(fileInfoItemData4, m_isLoad);
			yunSlots[k].SetCanUpload(isUpload: false);
		}
		btn_Download.SetActivate(active: true);
		if (!m_IsYun)
		{
			DirectoryInfo directoryInfo;
			if (m_IsAuto)
			{
				if (!Directory.Exists(GameSaving.GetAutoSavePath()))
				{
					Directory.CreateDirectory(GameSaving.GetAutoSavePath());
				}
				AppGame.Instance.DeleteOldAutoSave(fromFile: true);
				directoryInfo = new DirectoryInfo(GameSaving.GetAutoSavePath());
			}
			else
			{
				directoryInfo = new DirectoryInfo(GameSaving.GetSavePath());
			}
			FileInfo[] files = directoryInfo.GetFiles();
			if (m_IsAuto)
			{
				for (int l = 0; l < files.Length - 1; l++)
				{
					for (int m = l + 1; m < files.Length; m++)
					{
						if (files[l].LastWriteTime < files[m].LastWriteTime)
						{
							FileInfo fileInfo = files[l];
							files[l] = files[m];
							files[m] = fileInfo;
						}
					}
				}
			}
			int num = -1;
			foreach (FileInfo fileInfo2 in files)
			{
				string text = fileInfo2.Name;
				if (!text.Contains(GameSaving.savefilename) || text.EndsWith("meta") || text.EndsWith("json") || text.EndsWith("_Y") || text.EndsWith("tmp"))
				{
					continue;
				}
				using FileStream fileStream = fileInfo2.Open(FileMode.Open);
				using BinaryReader binaryReader = new BinaryReader(fileStream);
				try
				{
					FileInfoItemData fileInfoItemData5 = new FileInfoItemData();
					fileInfoItemData5.name = binaryReader.ReadString();
					fileInfoItemData5.saveTime = binaryReader.ReadString();
					fileInfoItemData5.gameTime = float.Parse(binaryReader.ReadString());
					fileInfoItemData5.posX = float.Parse(binaryReader.ReadString());
					fileInfoItemData5.posZ = float.Parse(binaryReader.ReadString());
					binaryReader.ReadString();
					fileInfoItemData5.filename = text;
					fileInfoItemData5.saveFileVersion = int.Parse(binaryReader.ReadString());
					string text2 = binaryReader.ReadString();
					int result = 0;
					if (int.TryParse(text2, out result))
					{
						fileInfoItemData5.gameDiff = (GameSaving.GAME_DIFF)result;
						int result2 = 0;
						string text3 = binaryReader.ReadString();
						if (int.TryParse(text3, out result2))
						{
							fileInfoItemData5.modelId = result2;
							fileInfoItemData5.maintaskName = binaryReader.ReadString();
						}
						else
						{
							fileInfoItemData5.maintaskName = text3;
						}
					}
					else
					{
						fileInfoItemData5.maintaskName = text2;
					}
					if (fileInfoItemData5.saveFileVersion >= 77)
					{
						string text4 = binaryReader.ReadString();
						int result3 = 0;
						if (int.TryParse(text4, out result3))
						{
							fileInfoItemData5.gameType = (GameSaving.GAME_TYPE)result3;
						}
						else if (Debuger.EnableLog)
						{
							Debuger.LogWarning("Could not parse gameType: '" + text4 + "'. Using default value.");
						}
					}
					fileInfoItemData5.bAutoFile = m_IsAuto;
					if (m_IsAuto)
					{
						num++;
						fileSlots[num].RefreshUI(fileInfoItemData5, m_isLoad);
						continue;
					}
					num = Convert.ToInt32(text.Substring(8));
					if (num == fixFileIndex)
					{
						fixedFile.RefreshUI(fileInfoItemData5, m_isLoad);
					}
					else
					{
						fileSlots[(num >= fixFileIndex) ? (num - 1) : num].RefreshUI(fileInfoItemData5, m_isLoad);
					}
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
				finally
				{
					binaryReader.Close();
					binaryReader.Dispose();
					fileStream.Close();
					fileStream.Dispose();
				}
			}
			BenDiItemGrid.SelectItemSlot(0);
			m_SelectablePanel.CurrentSelection(null);
			m_SelectablePanel.FirstSelectable = BenDiItemGrid;
			m_SelectablePanel.OnFocus();
		}
		if (m_IsYun)
		{
			for (int num2 = 0; num2 < yunSlots.Length; num2++)
			{
				string key = $"filecontent{num2}Info";
				if (!UploadFile.filecotentInfos.ContainsKey(key))
				{
					continue;
				}
				string text5 = UploadFile.filecotentInfos[key];
				if (!string.IsNullOrEmpty(text5))
				{
					Dictionary<string, object> dictionary = JsonMapper.ToObject<Dictionary<string, object>>(Encoding.UTF8.GetString(Convert.FromBase64String(text5)));
					FileInfoItemData fileInfoItemData6 = new FileInfoItemData();
					if (dictionary.ContainsKey("maintaskName"))
					{
						fileInfoItemData6.maintaskName = dictionary["maintaskName"].ToString();
					}
					if (dictionary.ContainsKey("name"))
					{
						fileInfoItemData6.name = dictionary["name"].ToString();
					}
					if (dictionary.ContainsKey("saveTime"))
					{
						fileInfoItemData6.saveTime = dictionary["saveTime"].ToString();
					}
					if (dictionary.ContainsKey("gameTime"))
					{
						fileInfoItemData6.gameTime = float.Parse(dictionary["gameTime"].ToString());
					}
					if (dictionary.ContainsKey("posX"))
					{
						fileInfoItemData6.posX = float.Parse(dictionary["posX"].ToString());
					}
					if (dictionary.ContainsKey("posZ"))
					{
						fileInfoItemData6.posZ = float.Parse(dictionary["posZ"].ToString());
					}
					fileInfoItemData6.filename = "savefile" + num2;
					if (dictionary.ContainsKey("saveFileVersion"))
					{
						fileInfoItemData6.saveFileVersion = int.Parse(dictionary["saveFileVersion"].ToString());
					}
					if (dictionary.ContainsKey("m_GameDiff"))
					{
						fileInfoItemData6.gameDiff = (GameSaving.GAME_DIFF)int.Parse(dictionary["m_GameDiff"].ToString());
					}
					if (dictionary.ContainsKey("m_ModelId"))
					{
						fileInfoItemData6.modelId = int.Parse(dictionary["m_ModelId"].ToString());
					}
					if (fileInfoItemData6.saveFileVersion >= 77 && dictionary.ContainsKey("m_GameType"))
					{
						fileInfoItemData6.gameType = (GameSaving.GAME_TYPE)int.Parse(dictionary["m_GameType"].ToString());
					}
					yunSlots[num2].RefreshUI(fileInfoItemData6, m_isLoad);
				}
			}
			if (AppGame.Instance.m_MobileTest)
			{
				YuBenDiItemGrid.AutoSelect = true;
				YuBenDiItemGrid.GetSlot(1).OnClickItem();
			}
			else
			{
				YuBenDiItemGrid.SelectItemSlot(0);
			}
			YuItemGrid.SelectItemSlot(0);
			RefreshNewYunData();
			m_SelectablePanel.CurrentSelection(null);
			m_SelectablePanel.FirstSelectable = YuItemGrid;
			m_SelectablePanel.OnFocus();
			FileInfo[] files2 = new DirectoryInfo(GameSaving.GetSavePath()).GetFiles();
			foreach (FileInfo fileInfo3 in files2)
			{
				string text6 = fileInfo3.Name;
				if (!text6.Contains(GameSaving.savefilename) || text6.EndsWith("meta") || text6.EndsWith("_Y") || text6.EndsWith("json") || text6.EndsWith("tmp"))
				{
					continue;
				}
				using FileStream fileStream2 = fileInfo3.Open(FileMode.Open);
				using BinaryReader binaryReader2 = new BinaryReader(fileStream2);
				try
				{
					FileInfoItemData fileInfoItemData7 = new FileInfoItemData();
					fileInfoItemData7.name = binaryReader2.ReadString();
					fileInfoItemData7.saveTime = binaryReader2.ReadString();
					fileInfoItemData7.gameTime = float.Parse(binaryReader2.ReadString());
					fileInfoItemData7.posX = float.Parse(binaryReader2.ReadString());
					fileInfoItemData7.posZ = float.Parse(binaryReader2.ReadString());
					binaryReader2.ReadString();
					fileInfoItemData7.filename = text6;
					fileInfoItemData7.saveFileVersion = int.Parse(binaryReader2.ReadString());
					string text7 = binaryReader2.ReadString();
					int result4 = 0;
					if (int.TryParse(text7, out result4))
					{
						fileInfoItemData7.gameDiff = (GameSaving.GAME_DIFF)result4;
						int result5 = 0;
						string text8 = binaryReader2.ReadString();
						if (int.TryParse(text8, out result5))
						{
							fileInfoItemData7.modelId = result5;
							fileInfoItemData7.maintaskName = binaryReader2.ReadString();
						}
						else
						{
							fileInfoItemData7.maintaskName = text8;
						}
					}
					else
					{
						fileInfoItemData7.maintaskName = text7;
					}
					if (fileInfoItemData7.saveFileVersion >= 77)
					{
						string text9 = binaryReader2.ReadString();
						int result6 = 0;
						if (int.TryParse(text9, out result6))
						{
							fileInfoItemData7.gameType = (GameSaving.GAME_TYPE)result6;
						}
						else if (Debuger.EnableLog)
						{
							Debuger.LogWarning("Could not parse gameType: '" + text9 + "'. Using default value.");
						}
					}
					int num4 = Convert.ToInt32(text6.Substring(8));
					if (num4 != fixFileIndex)
					{
						selfSlots[(num4 >= fixFileIndex) ? (num4 - 1) : num4].RefreshUI(fileInfoItemData7, m_isLoad);
					}
				}
				catch (Exception exception2)
				{
					Debug.LogException(exception2);
				}
				finally
				{
					binaryReader2.Close();
					binaryReader2.Dispose();
					fileStream2.Close();
					fileStream2.Dispose();
				}
			}
		}
		CheckSelectClick();
	}

	private IEnumerator OpenWaitMask()
	{
		go_wait.SetActivate(active: true);
		img_wait.sprite = sp_waitTitles[(!isWaitUP) ? 1u : 0u];
		TextMeshProUGUI componentInChildren = img_wait.GetComponentInChildren<TextMeshProUGUI>();
		if (componentInChildren != null)
		{
			componentInChildren.SetLocalText(isWaitUP ? LocalString.waitingUp : LocalString.waitingDown);
		}
		while (isWaitUP || isWaitDOWN)
		{
			yield return null;
		}
		go_wait.SetActivate(active: false);
	}

	private void RefreshNewYunData()
	{
		string key = $"filecontent{1}Info";
		if (!UploadFile.filecotentInfos.ContainsKey(key))
		{
			yunSlotItem.RefreshUI(null);
			btn_Download.SetActivate(active: false);
			return;
		}
		btn_Download.SetActivate(active: true);
		string text = UploadFile.filecotentInfos[key];
		if (!string.IsNullOrEmpty(text))
		{
			Dictionary<string, object> dictionary = JsonMapper.ToObject<Dictionary<string, object>>(Encoding.UTF8.GetString(Convert.FromBase64String(text)));
			FileInfoItemData fileInfoItemData = new FileInfoItemData();
			if (dictionary.ContainsKey("maintaskName"))
			{
				fileInfoItemData.maintaskName = dictionary["maintaskName"].ToString();
			}
			if (dictionary.ContainsKey("name"))
			{
				fileInfoItemData.name = dictionary["name"].ToString();
			}
			if (dictionary.ContainsKey("saveTime"))
			{
				fileInfoItemData.saveTime = dictionary["saveTime"].ToString();
			}
			if (dictionary.ContainsKey("gameTime"))
			{
				fileInfoItemData.gameTime = float.Parse(dictionary["gameTime"].ToString());
			}
			if (dictionary.ContainsKey("posX"))
			{
				fileInfoItemData.posX = float.Parse(dictionary["posX"].ToString());
			}
			if (dictionary.ContainsKey("posZ"))
			{
				fileInfoItemData.posZ = float.Parse(dictionary["posZ"].ToString());
			}
			if (dictionary.ContainsKey("filename"))
			{
				fileInfoItemData.filename = dictionary["filename"].ToString();
			}
			if (dictionary.ContainsKey("saveFileVersion"))
			{
				fileInfoItemData.saveFileVersion = int.Parse(dictionary["saveFileVersion"].ToString());
			}
			if (dictionary.ContainsKey("m_GameDiff"))
			{
				fileInfoItemData.gameDiff = (GameSaving.GAME_DIFF)int.Parse(dictionary["m_GameDiff"].ToString());
			}
			if (dictionary.ContainsKey("m_ModelId"))
			{
				fileInfoItemData.modelId = int.Parse(dictionary["m_ModelId"].ToString());
			}
			if (fileInfoItemData.saveFileVersion >= 77 && dictionary.ContainsKey("m_GameType"))
			{
				fileInfoItemData.gameType = (GameSaving.GAME_TYPE)int.Parse(dictionary["m_GameType"].ToString());
			}
			yunSlotItem.RefreshUI(fileInfoItemData, m_isLoad);
		}
	}

	private void UploadAllFiles()
	{
		if (string.IsNullOrEmpty(UploadFile.Token))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.xianlogin);
			UploadFile uploadFile = MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile;
			uploadFile.ShowRegisloginPart();
			uploadFile.m_Action = delegate
			{
				txt_Name.SetLocalText(uploadFile.loginName.text);
				isWaitUP = true;
				StartCoroutine(OpenWaitMask());
				UploadAllFiles();
			};
		}
		else
		{
			MessageBox.Instance.Show(LocalString.coveryundata, delegate
			{
				isWaitUP = true;
				StartCoroutine(OpenWaitMask());
				StartCoroutine(UploadFiles(isFull: true));
			});
		}
	}

	private void DownLoadAllFiles()
	{
		if (string.IsNullOrEmpty(UploadFile.Token))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.xianlogin);
			UploadFile uploadFile = MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile;
			uploadFile.ShowRegisloginPart();
			uploadFile.m_Action = delegate
			{
				txt_Name.SetLocalText(uploadFile.loginName.text);
				isWaitDOWN = true;
				StartCoroutine(OpenWaitMask());
				DownLoadAllFiles();
			};
		}
		else
		{
			MessageBox.Instance.Show(LocalString.coverlocaldata, delegate
			{
				isWaitDOWN = true;
				StartCoroutine(OpenWaitMask());
				StartCoroutine(DownloadFiles(isFull: true));
			});
		}
	}

	public void UploadOneFiles(int slotindex, bool isLocalYunFile = false, bool notTip = false)
	{
		if (string.IsNullOrEmpty(UploadFile.Token))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.xianlogin);
			UploadFile uploadFile = MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile;
			uploadFile.ShowRegisloginPart();
			uploadFile.m_Action = delegate
			{
				txt_Name.SetLocalText(uploadFile.loginName.text);
				isWaitUP = true;
				StartCoroutine(OpenWaitMask());
				UploadOneFiles(slotindex);
			};
		}
		else if (!notTip)
		{
			MessageBox.Instance.Show(LocalString.coveryundata2, delegate
			{
				isWaitUP = true;
				StartCoroutine(OpenWaitMask());
				StartCoroutine(UploadFiles(isFull: false, slotindex, isLocalYunFile));
			});
		}
		else
		{
			StartCoroutine(UploadFiles(isFull: false, slotindex, isLocalYunFile));
		}
	}

	public void DownloadOneFiles(int slotindex)
	{
		if (string.IsNullOrEmpty(UploadFile.Token))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.xianlogin);
			UploadFile uploadFile = MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile;
			uploadFile.ShowRegisloginPart();
			uploadFile.m_Action = delegate
			{
				txt_Name.SetLocalText(uploadFile.loginName.text);
				isWaitDOWN = true;
				StartCoroutine(OpenWaitMask());
				DownloadOneFiles(slotindex);
			};
		}
		else
		{
			MessageBox.Instance.Show(LocalString.coverlocaldata2, delegate
			{
				isWaitDOWN = true;
				StartCoroutine(OpenWaitMask());
				StartCoroutine(DownloadFiles(isFull: false, slotindex));
			});
		}
	}

	public void DeleteOneFile(int slotindex)
	{
		if (string.IsNullOrEmpty(UploadFile.Token))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.xianlogin);
			UploadFile uploadFile = MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile;
			uploadFile.ShowRegisloginPart();
			uploadFile.m_Action = delegate
			{
				txt_Name.SetLocalText(uploadFile.loginName.text);
				DownloadOneFiles(slotindex);
			};
		}
		else
		{
			StartCoroutine(DeleteFiles(slotindex));
		}
	}

	private IEnumerator UploadFiles(bool isFull, int index = 0, bool isLocalYunFile = false)
	{
		WorldManager.Instance.UnloadUnusedAssets();
		while (!MySceneManager.Instance.IsFinisedUnloadAssets())
		{
			yield return null;
		}
		if (go_wait != null)
		{
			go_wait.transform.FindChildCustom<TextMeshProUGUI>("jindujindu").SetLocalText(LocalString.waitfilecompress);
		}
		new List<Task>();
		List<int> list = new List<int>();
		Dictionary<int, FileInfoItemData> dictionary = new Dictionary<int, FileInfoItemData>();
		if (isFull)
		{
			for (int i = 0; i < 8; i++)
			{
				list.Add(i);
			}
		}
		else
		{
			list.Add(index);
		}
		try
		{
			foreach (int item in list)
			{
				int key = item;
				string text = GameSaving.GetSavePath() + GameSaving.savefilename + item;
				if (isLocalYunFile)
				{
					text = GameSaving.GetSavePath() + GameSaving.savefilename + item + "_Y";
				}
				if (!File.Exists(text))
				{
					continue;
				}
				FileInfoItemData fileInfoItemData = new FileInfoItemData();
				using (FileStream fileStream = File.OpenRead(text))
				{
					using BinaryReader binaryReader = new BinaryReader(fileStream);
					fileInfoItemData.name = binaryReader.ReadString();
					fileInfoItemData.saveTime = binaryReader.ReadString();
					fileInfoItemData.gameTime = float.Parse(binaryReader.ReadString());
					fileInfoItemData.posX = float.Parse(binaryReader.ReadString());
					fileInfoItemData.posZ = float.Parse(binaryReader.ReadString());
					binaryReader.ReadString();
					fileInfoItemData.filename = GameSaving.savefilename + item;
					fileInfoItemData.saveFileVersion = int.Parse(binaryReader.ReadString());
					string text2 = binaryReader.ReadString();
					int result = 0;
					if (int.TryParse(text2, out result))
					{
						fileInfoItemData.gameDiff = (GameSaving.GAME_DIFF)result;
						int result2 = 0;
						string text3 = binaryReader.ReadString();
						if (int.TryParse(text3, out result2))
						{
							fileInfoItemData.modelId = result2;
							fileInfoItemData.maintaskName = binaryReader.ReadString();
						}
						else
						{
							fileInfoItemData.maintaskName = text3;
						}
					}
					else
					{
						fileInfoItemData.maintaskName = text2;
					}
					if (fileInfoItemData.saveFileVersion >= 77)
					{
						string text4 = binaryReader.ReadString();
						int result3 = 0;
						if (int.TryParse(text4, out result3))
						{
							fileInfoItemData.gameType = (GameSaving.GAME_TYPE)result3;
						}
						else if (Debuger.EnableLog)
						{
							Debuger.LogWarning("Could not parse gameType: '" + text4 + "'. Using default value.");
						}
					}
					fileStream.Seek(0L, SeekOrigin.Begin);
				}
				byte[] data;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					string path = text + ".json";
					if (File.Exists(path))
					{
						byte[] array = new byte[12];
						Array.Copy(MAGIC.MAGIC_STR, 0, array, 0, 8);
						using (FileStream fileStream2 = File.OpenRead(text))
						{
							Buffer.BlockCopy(BitConverter.GetBytes((int)fileStream2.Length), 0, array, 8, 4);
							memoryStream.Write(array, 0, array.Length);
							fileStream2.CopyTo(memoryStream);
						}
						using FileStream fileStream3 = File.OpenRead(path);
						fileStream3.CopyTo(memoryStream);
					}
					else
					{
						using FileStream fileStream4 = File.OpenRead(text);
						fileStream4.CopyTo(memoryStream);
					}
					data = memoryStream.ToArray();
				}
				byte[] inArray = UploadFile.Compress(data);
				fileInfoItemData.uploadCompressedBase64 = Convert.ToBase64String(inArray);
				dictionary[key] = fileInfoItemData;
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			HintUILayer.Instance.PopMsgBox(LocalString.readdatafail);
			yield break;
		}
		string url = UploadFile.serverurl + "/upload";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("token", UploadFile.Token);
		foreach (KeyValuePair<int, FileInfoItemData> item2 in dictionary)
		{
			int num = 1;
			FileInfoItemData value = item2.Value;
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			dictionary2["maintaskName"] = value.maintaskName;
			dictionary2["name"] = value.name;
			dictionary2["saveTime"] = value.saveTime;
			dictionary2["gameTime"] = value.gameTime;
			dictionary2["posX"] = value.posX;
			dictionary2["posZ"] = value.posZ;
			dictionary2["filename"] = value.filename;
			dictionary2["saveFileVersion"] = value.saveFileVersion;
			dictionary2["m_GameDiff"] = (int)value.gameDiff;
			dictionary2["m_ModelId"] = value.modelId;
			if (value.saveFileVersion >= 77)
			{
				dictionary2["m_GameType"] = (int)value.gameType;
			}
			string value2 = Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonMapper.ToJson(dictionary2)));
			wWWForm.AddField("filecontent" + num, value.uploadCompressedBase64);
			wWWForm.AddField($"filecontent{num}Info", value2);
		}
		if (go_wait != null)
		{
			go_wait.transform.FindChildCustom<TextMeshProUGUI>("jindujindu").SetLocalText(LocalString.fileuploading);
		}
		WWW postData = new WWW(url, wWWForm);
		yield return postData;
		isWaitUP = false;
		if (postData.error != null)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.uploadfail);
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.error);
			}
		}
		else
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.text);
			}
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (jsonData.Keys.Contains("errcode"))
			{
				switch ((int)jsonData["errcode"])
				{
				case 0:
					HintUILayer.Instance.PopMsgBox(LocalString.uploadsuccess);
					m_UploadSuccessAction?.Invoke();
					m_UploadSuccessAction = null;
					UploadFile.GetUserInfo(delegate
					{
						OnReset();
					});
					if (isFull)
					{
						for (int num2 = 0; num2 < yunSlots.Length; num2++)
						{
							StartCoroutine(yunSlots[num2].AnimationStart());
						}
					}
					else
					{
						StartCoroutine(yunSlots[index].AnimationStart());
					}
					break;
				case 401:
					MessageBox.Instance.Show(LocalString.loginlose + postData.error, delegate
					{
						UploadFile obj = MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile;
						obj.ShowRegisloginPart();
						obj.m_Action = delegate
						{
							StartCoroutine(UploadFiles(isFull, index));
						};
					});
					break;
				default:
				{
					string text5 = LocalString.uploadfail;
					if (jsonData.Keys.Contains("errinfo"))
					{
						text5 = text5 + ":" + jsonData["errinfo"];
					}
					HintUILayer.Instance.PopMsgBox(text5);
					break;
				}
				}
			}
		}
		yield return null;
		postData.Dispose();
		GC.Collect();
	}

	public static bool ForCompare(byte[]? x, byte[]? y)
	{
		if (x == y)
		{
			return true;
		}
		if (x == null || y == null)
		{
			return false;
		}
		if (x.Length != y.Length)
		{
			return false;
		}
		for (int i = 0; i < x.Length; i++)
		{
			if (x[i] != y[i])
			{
				return false;
			}
		}
		return true;
	}

	private IEnumerator DownloadFiles(bool isFull, int index = 0)
	{
		List<int> fileIndesList = new List<int>();
		if (isFull)
		{
			for (int i = 0; i < fileSlots.Length; i++)
			{
				fileIndesList.Add(i);
			}
		}
		else
		{
			fileIndesList.Add(index);
		}
		string url = UploadFile.serverurl + "/download";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("indexList", JsonMapper.ToJson(fileIndesList));
		wWWForm.AddField("token", UploadFile.Token);
		WWW postData = new WWW(url, wWWForm);
		while (!postData.isDone)
		{
			float num = Mathf.Clamp01(postData.progress);
			if (Debuger.EnableLog)
			{
				Debuger.Log("Downloaded " + (num * 100f).ToString("F2") + "%");
			}
			if (go_wait != null)
			{
				TextMeshProUGUI textMeshProUGUI = go_wait.transform.FindChildCustom<TextMeshProUGUI>("jindujindu");
				textMeshProUGUI.SetActivate(active: true);
				if (textMeshProUGUI != null)
				{
					textMeshProUGUI.SetLocalText((num * 100f).ToString("F2") + "%");
				}
			}
			yield return null;
		}
		isWaitDOWN = false;
		if (postData.error != null)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.downloadfail);
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.error);
			}
		}
		else
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.text);
			}
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (jsonData.ContainsKey("errcode"))
			{
				switch ((int)jsonData["errcode"])
				{
				case 0:
					HintUILayer.Instance.PopMsgBox(LocalString.downloadsuccess2);
					foreach (int item in fileIndesList)
					{
						string text2 = $"filecontent{item}";
						if (jsonData.ContainsKey(text2))
						{
							string fileName = GameSaving.savefilename + item;
							FuGaiLocalChunDang(fileName, item, jsonData[text2].ToString());
						}
					}
					UploadFile.GetUserInfo(delegate
					{
						OnReset();
					});
					if (isFull)
					{
						for (int num2 = 0; num2 < selfSlots.Length; num2++)
						{
							StartCoroutine(selfSlots[num2].AnimationStart());
						}
					}
					else
					{
						StartCoroutine(selfSlots[index].AnimationStart());
					}
					break;
				case 401:
					MessageBox.Instance.Show(LocalString.loginlose + postData.error, delegate
					{
						UploadFile obj = MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile;
						obj.ShowRegisloginPart();
						obj.m_Action = delegate
						{
							StartCoroutine(DownloadFiles(isFull, index));
						};
					});
					break;
				default:
				{
					string text = LocalString.downloadfail;
					if (jsonData.Keys.Contains("errinfo"))
					{
						text = text + ":" + jsonData["errinfo"];
					}
					HintUILayer.Instance.PopMsgBox(text);
					break;
				}
				}
			}
		}
		postData.Dispose();
	}

	private void FuGaiLocalChunDang(string fileName, int index, string downloadData)
	{
		using MemoryStream stream = new MemoryStream(Convert.FromBase64String(downloadData));
		using GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
		byte[] array = new byte[12];
		int num = gZipStream.Read(array, 0, array.Length);
		bool flag = false;
		if (num == 12)
		{
			flag = true;
			for (int i = 0; i < 8; i++)
			{
				if (array[i] != MAGIC.MAGIC_STR[i])
				{
					flag = false;
					break;
				}
			}
		}
		string text = GameSaving.GetSavePath() + $"savefile{curYunSelectIndex}";
		if (File.Exists(text))
		{
			File.Delete(text);
		}
		if (File.Exists(text + ".json"))
		{
			File.Delete(text + ".json");
		}
		if (!flag)
		{
			using (FileStream fileStream = new FileStream(text, FileMode.Create))
			{
				fileStream.Write(array, 0, num);
				gZipStream.CopyTo(fileStream);
				return;
			}
		}
		int num2 = BitConverter.ToInt32(array, 8);
		using (FileStream fileStream2 = new FileStream(text, FileMode.Create))
		{
			byte[] array2 = new byte[81920];
			int num3;
			for (int j = 0; j < num2; j += num3)
			{
				int count = Math.Min(array2.Length, num2 - j);
				num3 = gZipStream.Read(array2, 0, count);
				if (num3 == 0)
				{
					break;
				}
				fileStream2.Write(array2, 0, num3);
			}
		}
		using FileStream destination = new FileStream(text + ".json", FileMode.Create);
		gZipStream.CopyTo(destination);
	}

	private IEnumerator DeleteFiles(int slotindex)
	{
		string url = UploadFile.serverurl + "/deleteCunDang";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("deleteIndex", slotindex);
		wWWForm.AddField("token", UploadFile.Token);
		WWW postData = new WWW(url, wWWForm);
		yield return postData;
		if (postData.error != null)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.deletefail);
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.error);
			}
		}
		else
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.text);
			}
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (jsonData.ContainsKey("errcode"))
			{
				switch ((int)jsonData["errcode"])
				{
				case 0:
					HintUILayer.Instance.PopMsgBox(LocalString.deletesuccess);
					UploadFile.GetUserInfo(delegate
					{
						OnReset();
					});
					break;
				case 401:
					MessageBox.Instance.Show(LocalString.loginlose + postData.error, delegate
					{
						UploadFile obj = MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile;
						obj.ShowRegisloginPart();
						obj.m_Action = delegate
						{
							StartCoroutine(DeleteFiles(slotindex));
						};
					});
					break;
				default:
				{
					string text = LocalString.deletefail;
					if (jsonData.Keys.Contains("errinfo"))
					{
						text = text + ":" + jsonData["errinfo"];
					}
					HintUILayer.Instance.PopMsgBox(text);
					break;
				}
				}
			}
		}
		postData.Dispose();
	}

	public void SaveData(FileItemSlot selected)
	{
		if (!isChecked && !AppGame.Instance.IsSaveableNow())
		{
			return;
		}
		FileInfoItemData fi = GameSaving.Instance.InitFileInfo(GameSaving.savefilename + selected.slotIndex);
		if (selected.m_IsYun)
		{
			if (UploadFile.filecotentInfos.ContainsKey($"filecontent{selected.slotIndex}Info"))
			{
				MessageBox.Instance.Show(LocalString.coveryundata3, delegate
				{
					StartCoroutine(WaitLoad(isLoad: false, delegate
					{
						GameSaving.Instance.Save(fi, isAuto: false, isYun: true);
						UploadOneFiles(selected.slotIndex, isLocalYunFile: true);
						m_UploadSuccessAction = delegate
						{
							UploadFile.GetUserInfo(delegate
							{
								OnReset();
							});
						};
					}));
				});
				return;
			}
			StartCoroutine(WaitLoad(isLoad: false, delegate
			{
				GameSaving.Instance.Save(fi, isAuto: false, isYun: true);
				UploadOneFiles(selected.slotIndex, isLocalYunFile: true);
				m_UploadSuccessAction = delegate
				{
					UploadFile.GetUserInfo(delegate
					{
						OnReset();
					});
				};
			}));
		}
		else
		{
			StartCoroutine(WaitLoad(isLoad: false, delegate
			{
				GameSaving.Instance.Save(fi);
				Dirty(isRightNow: true);
			}));
		}
	}

	private IEnumerator WaitLoad(bool isLoad, Action action)
	{
		waitRect.SetActivate(active: true);
		if (waitRect != null)
		{
			waitRect.FindChildCustom<TextMeshProUGUI>().SetLocalText(string.Format(LocalString.banquitgame, isLoad ? LocalString.dudang : LocalString.cundang));
		}
		float time = 1f;
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		action?.Invoke();
		waitRect.SetActivate(active: false);
	}

	public bool CheckBuyFlag(int dlcVersion, Action action)
	{
		if (UploadFile.username.Length > 0)
		{
			if (dlcVersion != 0 && (dlcVersion & (UploadFile.buyflag >> 16)) == 0)
			{
				massageitemslot.ShowTips(LocalString.nodlc, base.gameObject.transform, null, typeisconfirm: true);
				return false;
			}
			return true;
		}
		(MainUILayer.Instance.PushForm("UploadFile") as UploadFile).m_Action = action;
		return false;
	}

	public void ChangeSelect(FileItemSlot fileItemSlot)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			curItemSlot = fileItemSlot;
		}
		if (AppGame.Instance.m_MobileTest && fileItemSlot != null)
		{
			curYunSelectIndex = fileItemSlot.slotIndex;
		}
		if (fileItemSlot == null || m_IsYun)
		{
			return;
		}
		FileInfoItemData fileData = fileItemSlot.fileData;
		if (m_isLoad)
		{
			if (fileData.dlcVersion == 0 || CheckBuyFlag(fileData.dlcVersion, delegate
			{
				ChangeSelect(fileItemSlot);
			}))
			{
				OnBtnReadClick(fileItemSlot);
			}
		}
		else if (fileItemSlot.slotIndex == fixFileIndex && !AppGame.Instance.m_MobileTest)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.banmanelop);
		}
		else if (fileItemSlot.slotIndex == GameSaving.AutoSlotIndex && !AppGame.Instance.m_MobileTest)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(ComString.autoslotreserved);
		}
		else
		{
			if (m_bShowAutoSavingFile)
			{
				return;
			}
			if (fileItemSlot.m_IsYun)
			{
				SaveData(fileItemSlot);
			}
			else if (!fileData.bNull)
			{
				(MainUILayer.Instance.PushForm("MessageBox") as MessageBox).Show(LocalString.cover, delegate
				{
					SaveData(fileItemSlot);
				});
			}
			else
			{
				SaveData(fileItemSlot);
			}
		}
	}

	public void Read(FileItemSlot fs)
	{
		if (fs == null || fs.fileData == null || fs.fileData.bNull)
		{
			return;
		}
		if (AppGame.Instance.m_QuickLoadSave)
		{
			InitGame(fs, fs.fileData);
			return;
		}
		MessageBox.Instance.Show(LocalString.dudata, delegate
		{
			StartCoroutine(WaitLoad(isLoad: true, delegate
			{
				InitGame(fs, fs.fileData);
			}));
		});
	}

	private void InitGame(FileItemSlot fileItemSlot, FileInfoItemData fs)
	{
		string text = GameSaving.GetSavePath() + Path.GetFileName(fs.filename);
		if (autosave || m_IsAuto)
		{
			text = GameSaving.GetAutoSavePath() + Path.GetFileName(fs.filename);
		}
		if (fs.saveFileVersion > Tools.gameVersion)
		{
			MessageBox.Instance.Show(string.Format(LocalString.versiontoolow, Tools.gameVersion, fs.saveFileVersion), delegate
			{
			}, confirmBtnOnly: true, LocalString.ok, LocalString.cancel, delegate
			{
			});
			return;
		}
		if (fileItemSlot.m_IsYun)
		{
			MessageBox.Instance.Show(LocalString.downloaddata, delegate
			{
				Instance.DownloadOneFiles(fileItemSlot.slotIndex);
			});
			return;
		}
		TriggerCreateRoleEvent();
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("path" + text);
		}
		GameSaving.Instance.Load(text, fs.m_JsonData);
	}

	private void OnToggleClick(bool isOn, Toggle mToggle)
	{
		Color color;
		if (!isOn)
		{
			ColorUtility.TryParseHtmlString("#f0f0f0", out color);
			mToggle.transform.FindChildCustom<TextMeshProUGUI>().color = color;
			return;
		}
		ColorUtility.TryParseHtmlString("#141313", out color);
		mToggle.transform.FindChildCustom<TextMeshProUGUI>().color = color;
		string text = mToggle.transform.FindChildCustom<TextMeshProUGUI>("Label").text;
		if (text.Equals(LocalString.local))
		{
			if (m_IsYun)
			{
				m_IsYun = false;
				OnReset();
			}
		}
		else
		{
			if (!text.Equals(LocalString.yun) || m_IsYun)
			{
				return;
			}
			if (string.IsNullOrEmpty(UploadFile.Token))
			{
				HintUILayer.Instance.PopMsgBox(LocalString.yun);
				UploadFile uploadFile = MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile;
				uploadFile.ShowRegisloginPart();
				uploadFile.m_Action = delegate
				{
					txt_Name.SetLocalText(uploadFile.loginName.text);
					m_IsYun = true;
					OnReset();
					mToggle.isOn = true;
				};
			}
			else
			{
				m_IsYun = true;
				UploadFile.GetUserInfo(delegate
				{
					OnReset();
				});
			}
		}
	}

	public void OnClickAutoOrManualSvae()
	{
		if (!m_bShowAutoSavingFile)
		{
			OpenAutoSaveList();
			m_bShowAutoSavingFile = !m_bShowAutoSavingFile;
		}
		else
		{
			autosave = false;
			m_bShowAutoSavingFile = !m_bShowAutoSavingFile;
			Dirty(isRightNow: true);
		}
	}

	public void OnBtnReadClick(FileItemSlot itemSlot)
	{
		Read(itemSlot);
	}

	private void OnChange()
	{
		UploadFile uploadFile = MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile;
		uploadFile.ShowRegisloginPart();
		uploadFile.m_Action = delegate
		{
			m_IsYun = true;
			OnReset();
			txt_Name.SetLocalText(uploadFile.loginName.text);
			RefreshPosition();
		};
	}

	public void OnClickYunCunDang()
	{
		UploadFile.m_bInForum = false;
		UploadFile.m_bInDLCView = false;
		MainUILayer.Instance.PushForm("UploadFile");
	}

	public void OnClickClose()
	{
		if (bCanClose)
		{
			StartCoroutine(OnClickCloseRoutine());
		}
	}

	private IEnumerator OnClickCloseRoutine()
	{
		CommonTipView.Instance.ShowOrHideMusicToggle(show: true);
		CommonTipView.Instance.SwitchMusicToggle(isJingjianghu: true);
		Form.SafeClose(FormType.FORM_TYPE_FILE_VIEW);
		yield return null;
	}

	private bool OnMPEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.Delete_CloudAccount)
		{
			txt_Name.SetLocalText(string.Empty);
			yunSlotItem.RefreshUI(null);
		}
		return true;
	}

	public void TriggerCreateRoleEvent()
	{
		Debug.Log("触发读档事件");
		OnCreateRoleEvent?.Invoke();
	}
}
