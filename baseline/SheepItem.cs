using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SheepItem : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	public SheepItemState m_State;

	public Image img_unit;

	public Sprite[] sp_units;

	public int h;

	public int w;

	public SheepView mainView;

	public SheepDirection dir;

	public Image img_select;

	public void Init()
	{
		img_select.gameObject.SetActive(value: false);
		img_unit.sprite = sp_units[(int)m_State];
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (m_State == SheepItemState.Noaml && mainView.m_gameInfo)
		{
			mainView.m_gameInfo = false;
			SetState(SheepItemState.Wolf);
			mainView.SheepRun();
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (m_State == SheepItemState.Noaml && mainView.m_gameInfo)
		{
			img_select.gameObject.SetActive(value: true);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		img_select.gameObject.SetActive(value: false);
	}

	public void SetState(SheepItemState state)
	{
		m_State = state;
		Init();
	}
}
