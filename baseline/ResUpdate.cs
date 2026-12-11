using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResUpdate : MonoBehaviour
{
	public static string AppVersion = "AND_101";

	public TextMeshProUGUI content;

	public TextMeshProUGUI detailContent;

	public Slider slider;

	public Slider totalProgress;

	public Image showBg;

	public List<Sprite> sprites;

	public TextMeshProUGUI speedText;

	public TextMeshProUGUI sizeText;

	public GameObject messageBoxGO;

	public TextMeshProUGUI txt_content;

	public Button btn_sure;

	public Button btn_cancel;

	public RectTransform circleParent;

	public RectTransform circle;

	public TextMeshProUGUI totalPercentText;

	private Task m_Task;

	private float m_progress;

	private float m_Allprogress;

	private float allCurSize;

	private float allSumSize;

	private string m_errorstr = "";

	private int index;

	private float waitingTime;

	private float maxWaitingTime = 7f;

	private double speedDownLoad;

	private double curSize;

	private double sumSize;

	private static int mainThreadId;

	public bool isapply;

	private bool patchFinished;

	public static ResUpdate Instance { get; set; }

	public static bool IsMainThread => Thread.CurrentThread.ManagedThreadId == mainThreadId;

	public void Awake()
	{
		mainThreadId = Thread.CurrentThread.ManagedThreadId;
		isapply = false;
	}

	public void Start()
	{
		slider.value = 0f;
		content.text = "";
		detailContent.text = "";
		if (circleParent != null)
		{
			circleParent.gameObject.SetActive(value: false);
		}
		totalProgress.gameObject.SetActive(value: false);
		totalPercentText.text = "";
		showBg.sprite = sprites[index];
	}

	public void Update()
	{
		if (m_Task == null)
		{
			string streamDir = ResourcePath.GetPersistentPath();
			string streamDirPatch = ResourcePath.GetPersistentPath() + "Patch";
			string streamDirPatchAssetBundle = ResourcePath.GetPersistentPath() + "PatchAssetBundle";
			m_Task = Task.Run(delegate
			{
				PatchManager.Instance.patchDirectory(streamDir, streamDirPatch, streamDirPatchAssetBundle, onPatchDownloadProgress);
			});
		}
		slider.value = m_progress;
		if (string.IsNullOrEmpty(m_errorstr))
		{
			detailContent.SetText("正在应用补丁");
		}
		else
		{
			detailContent.SetText(m_errorstr);
		}
		if (m_progress >= 1f)
		{
			patchFinish();
		}
		waitingTime += Time.deltaTime;
		if (waitingTime > maxWaitingTime)
		{
			waitingTime -= maxWaitingTime;
			index = (index + 1) % sprites.Count;
			showBg.sprite = sprites[index];
		}
		if (circle != null)
		{
			circle.transform.Rotate(new Vector3(0f, 0f, 2f));
		}
	}

	public void onPatchDownloadProgress(float percent, string errstr)
	{
		m_progress = percent;
		m_errorstr = errstr;
	}

	public void patchFinish()
	{
		if (!patchFinished)
		{
			patchFinished = true;
			Debug.Log("patchFinish");
			sizeText.text = "";
			speedText.text = "";
			detailContent.text = "";
			if (circleParent != null && allSumSize > 0f)
			{
				circleParent.gameObject.SetActive(value: true);
			}
			SceneManager.LoadScene(1);
		}
	}

	public void ShowMessageBox(string message, string okText, UnityAction confirmAction, string cancelText, UnityAction cancelAction = null)
	{
		messageBoxGO.SetActive(value: true);
		txt_content.text = message;
		btn_cancel.onClick.RemoveAllListeners();
		btn_sure.onClick.RemoveAllListeners();
		btn_sure.GetComponentInChildren<TextMeshProUGUI>().text = okText;
		btn_sure.onClick.AddListener(delegate
		{
			messageBoxGO.SetActive(value: false);
			confirmAction();
		});
		btn_cancel.GetComponentInChildren<TextMeshProUGUI>().text = cancelText;
		btn_cancel.onClick.AddListener(delegate
		{
			messageBoxGO.SetActive(value: false);
			cancelAction();
		});
	}
}
