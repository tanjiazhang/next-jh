using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class YingDaoView : Form
{
	public static YingDaoView Instance;

	public Image m_TipImg;

	public TextMeshProUGUI m_TipText;

	public TextMeshProUGUI m_TipText2;

	private CanvasGroup m_CanvasGroup;

	private Sequence m_Sequence;

	private Coroutine m_Coroutine;

	private int currentPlayYingDaoId;

	protected override void Awake()
	{
		Instance = this;
		base.Awake();
	}

	public new void Update()
	{
		if (Tools.HasOtherViewOpen())
		{
			if (m_Coroutine != null)
			{
				StopCoroutine(m_Coroutine);
				m_Coroutine = null;
			}
			if (m_CanvasGroup != null)
			{
				m_CanvasGroup.alpha = 0f;
			}
		}
		else if (m_Coroutine == null && currentPlayYingDaoId > 0)
		{
			ShowYingDaoTip(currentPlayYingDaoId);
		}
	}

	public void ShowYingDaoTip(int yingdaoId)
	{
		if ((m_Sequence != null && m_Sequence.IsPlaying()) || m_Coroutine != null)
		{
			return;
		}
		YingDaoPrototype.mTemplateList.TryGetValue(yingdaoId, out var value);
		if (value == null)
		{
			OnClickClose();
			return;
		}
		m_TipImg.sprite = Tools.GetIconSprite(IconType.IT_YingDao, value.spritePath);
		m_TipImg.SetNativeSize();
		m_TipText.SetLocalText(value.GetDesStr());
		m_TipText2.SetLocalText(Stringlang.GetStr(value.des2));
		m_Coroutine = StartCoroutine(WaitToChangeNextTip(value));
		currentPlayYingDaoId = yingdaoId;
		if (WorldManager.Instance != null && WorldManager.Instance.m_PlayerEntity != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_ShowedYingDaoIds.Add(value.id);
		}
	}

	private IEnumerator WaitToChangeNextTip(YingDaoPrototype yingDaoPrototype)
	{
		m_CanvasGroup = m_TipImg.GetOrAddComponent<CanvasGroup>();
		m_CanvasGroup.alpha = 0f;
		while (Tools.HasOtherViewOpen() || FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_CHAT) != null)
		{
			yield return null;
		}
		m_Sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => m_CanvasGroup.alpha, delegate(float v)
		{
			m_CanvasGroup.alpha = v;
		}, 1f, 0.5f));
		while (m_Sequence != null && m_Sequence.IsPlaying())
		{
			yield return null;
		}
		float maxShowTimer = 0f;
		if (yingDaoPrototype.m_KeyCodes.Count > 0)
		{
			while (true)
			{
				bool flag = false;
				foreach (KeyCode keyCode in yingDaoPrototype.m_KeyCodes)
				{
					if (Input.GetKey(keyCode))
					{
						flag = true;
					}
				}
				if (flag)
				{
					break;
				}
				maxShowTimer += Time.deltaTime;
				yield return null;
				if (!(yingDaoPrototype.showTime1 > 0f) || !(maxShowTimer > yingDaoPrototype.showTime1))
				{
					continue;
				}
				goto IL_01f9;
			}
		}
		float showTimer = 0f;
		while (showTimer < yingDaoPrototype.showTime)
		{
			showTimer += Time.deltaTime;
			yield return null;
		}
		goto IL_01f9;
		IL_01f9:
		m_Sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => m_CanvasGroup.alpha, delegate(float v)
		{
			m_CanvasGroup.alpha = v;
		}, 0f, 1f));
		while (m_Sequence.IsPlaying())
		{
			yield return null;
		}
		m_Sequence = null;
		if (yingDaoPrototype.nextId != 0)
		{
			bool flag2 = true;
			if (yingDaoPrototype.showCondition != null && !AnswerViewNew.IsMatchMultCondition(yingDaoPrototype.showCondition, null))
			{
				flag2 = false;
			}
			if (flag2)
			{
				m_Coroutine = null;
				ShowYingDaoTip(yingDaoPrototype.nextId);
				yield break;
			}
		}
		yield return null;
		m_Coroutine = null;
		currentPlayYingDaoId = 0;
		OnClickClose();
	}

	public void OnClickClose()
	{
		if (!SafeClose())
		{
			Close();
		}
	}

	public override FormType GetFormType()
	{
		return FormType.YingDaoView;
	}
}
