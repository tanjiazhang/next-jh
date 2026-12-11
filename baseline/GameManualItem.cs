using System;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameManualItem : MonoBehaviour
{
	public Image typeIcon;

	public Image finishedImage;

	public RectTransform lockObj;

	public TextMeshProUGUI defaultName;

	public TextMeshProUGUI selectedName;

	public Image hover;

	public RectTransform defaultLabel;

	public RectTransform selectedLabel;

	public RectTransform redPoint;

	private Toggle m_Toggle;

	private GameManualData m_GameManualData;

	private void Awake()
	{
		m_Toggle = GetComponent<Toggle>();
		m_Toggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			if (isOn)
			{
				if (hover != null)
				{
					hover.gameObject.SetActive(value: false);
				}
				redPoint.gameObject.SetActive(value: false);
				Singleton<GameManualManager>.Instance.AddUnlockNumber(m_GameManualData);
			}
		});
		PointerInOutComponnet component = GetComponent<PointerInOutComponnet>();
		if (!(component != null))
		{
			return;
		}
		component.On_MouseIn = (Action<PointerEventData>)Delegate.Combine(component.On_MouseIn, (Action<PointerEventData>)delegate
		{
			if (hover != null && m_Toggle.interactable && !m_Toggle.isOn)
			{
				defaultLabel.gameObject.SetActive(value: false);
				selectedLabel.gameObject.SetActive(value: true);
				hover.gameObject.SetActive(value: true);
				if (hover.material != null && hover.material.HasFloat("_StartTime"))
				{
					hover.material.SetFloat("_StartTime", Time.timeSinceLevelLoad);
				}
				else
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogError("没有材质!");
					}
					hover.color = Color.white;
				}
			}
		});
		component.On_MouseOut = (Action<PointerEventData>)Delegate.Combine(component.On_MouseOut, (Action<PointerEventData>)delegate
		{
			if (hover != null)
			{
				defaultLabel.gameObject.SetActive(!m_Toggle.isOn);
				selectedLabel.gameObject.SetActive(m_Toggle.isOn);
				hover.gameObject.SetActive(value: false);
			}
		});
	}

	public void SetData(GameManualData gameManualData, Sprite typeSprite)
	{
		redPoint.gameObject.SetActive(value: false);
		m_GameManualData = gameManualData;
		typeIcon.sprite = typeSprite;
		bool flag = gameManualData.unlockCondition == null || AnswerViewNew.IsMatchMultCondition(gameManualData.unlockCondition, null);
		if (flag)
		{
			redPoint.gameObject.SetActive(gameManualData.bNeedShowNew);
		}
		defaultName.SetLocalText(flag ? Stringlang.GetStr(gameManualData.name) : "???");
		selectedName.SetLocalText(flag ? Stringlang.GetStr(gameManualData.name) : "???");
		lockObj.gameObject.SetActive(!flag);
		bool flag2 = gameManualData.finishedCondition != null && AnswerViewNew.IsMatchMultCondition(gameManualData.finishedCondition, null);
		finishedImage.gameObject.SetActive(flag2);
		if (!flag && flag2 && Debuger.EnableLog)
		{
			Debuger.LogError("   ----[[  ]]----    江湖游记未解锁却已完成，请检查 game_manual 相关表数据，id: " + gameManualData.id);
		}
	}
}
