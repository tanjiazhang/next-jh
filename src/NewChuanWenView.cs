using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NewChuanWenView : TableForm
{
	private static int rttCount = 10;

	private static float contentTweenOffset = 0f;

	private static float contentMoveSpeed = 200f;

	private static float contentTweenCompleteDelay = 1f;

	public DOTweenAnimation m_tweenCenter;

	public DOTweenAnimation m_tweenText;

	public Text title;

	public Text nameText;

	public Text content;

	public Image imageBg;

	public RawImage icon;

	private Vector2 tweenCenterOrigAnchorPos;

	private Vector2 tweenTextOrigAnchorPos;

	private List<int> waitingChuanWenList = new List<int>();

	protected override void Awake()
	{
		base.Awake();
		SetRTTParamCount(rttCount);
		tweenCenterOrigAnchorPos = m_tweenCenter.GetComponent<RectTransform>().anchoredPosition;
		tweenTextOrigAnchorPos = m_tweenText.GetComponent<RectTransform>().anchoredPosition;
		waitingChuanWenList.Clear();
		ResetData();
	}

	private void ResetData()
	{
		m_tweenCenter.gameObject.SetActive(value: false);
		m_tweenText.gameObject.SetActive(value: false);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_ChuanWenNew;
	}

	public void OnAddChuanWen(int chuanWenId)
	{
	}

	private IEnumerator OnShowChuanWen(int chuanWenId)
	{
		ChuanWen chuanWenById = ChuanWen.GetChuanWenById(chuanWenId);
		if (chuanWenById == null)
		{
			yield break;
		}
		base.gameObject.SetActive(value: true);
		m_tweenCenter.GetComponent<RectTransform>().anchoredPosition = tweenCenterOrigAnchorPos;
		m_tweenText.GetComponent<RectTransform>().anchoredPosition = tweenTextOrigAnchorPos;
		m_tweenCenter.gameObject.SetActive(value: true);
		m_tweenText.gameObject.SetActive(value: true);
		title.text = DataManager.ParseString(null, chuanWenById.content);
		content.text = DataManager.ParseString(null, chuanWenById.contentevent);
		if (chuanWenById.name != "tongyong")
		{
			nameText.text = DataManager.ParseString(null, chuanWenById.name);
		}
		else
		{
			nameText.text = NpcPrototype.GetNameStr(chuanWenById.roleId);
		}
		int modelId = 0;
		if (WorldManager.Instance.IsPlayer(chuanWenById.roleId))
		{
			modelId = 0;
		}
		else
		{
			NpcPrototype infoById = NpcPrototype.GetInfoById(chuanWenById.roleId);
			if (infoById != null)
			{
				modelId = NpcPrototypeBase.GetNpcBaseByGuid(chuanWenById.roleId)?.modelid ?? NpcPrototypeBase.mTemplateList[infoById.baseId].modelid;
			}
			else
			{
				DebugManager.ExDebugLogErrorFormat("传闻中的Npc角色在NpcPrototype表中找不到，chuanwenId:{0},roleId:{1}", chuanWenId, chuanWenById.roleId);
			}
		}
		RTTManager.Instance.DrawImage(this, icon, modelId);
		yield return new WaitForSeconds(0.5f);
		RectTransform component = m_tweenText.GetComponent<RectTransform>();
		float num = title.rectTransform.rect.width + imageBg.rectTransform.rect.width + contentTweenOffset;
		m_tweenText.duration = num / contentMoveSpeed;
		m_tweenText.endValueV3 = new Vector3(component.anchoredPosition.x - num, component.anchoredPosition.y, 0f);
		m_tweenText.CreateTween();
		m_tweenText.DORestart();
		m_tweenCenter.DORestart();
		Invoke("OnAllTweenComplete", Mathf.Max(m_tweenText.duration + m_tweenText.delay, m_tweenCenter.duration + m_tweenCenter.delay) + contentTweenCompleteDelay);
	}

	private void OnAllTweenComplete()
	{
		ResetData();
		waitingChuanWenList.RemoveAt(0);
		if (waitingChuanWenList.Count == 0)
		{
			Close();
		}
		else
		{
			StartCoroutine(OnShowChuanWen(waitingChuanWenList[0]));
		}
	}
}
