using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExperienceElementSlotUI : MonoBehaviour
{
	public ExperienceMapNew m_View;

	public Image portrait;

	public GameObject line;

	public Transform Des;

	public Transform root;

	private ExperienceElementData data;

	public int index;

	public ExperienceElementData Data
	{
		get
		{
			return data;
		}
		set
		{
			data = value;
			portrait.sprite = GetSpriteByExpType(data.experienceType);
			root.transform.localPosition = Vector3.up * (m_View.rootValue[index % 4] * m_View.sign * ((index % 2 == 0) ? 1 : (-1)));
			Des.gameObject.SetActive(value: true);
			Des.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(data.paraStr);
			line.SetActive(value: false);
		}
	}

	public void ThisIsTheLast()
	{
		line.SetActive(value: false);
	}

	private Sprite GetSpriteByExpType(EXPERIENCE_TYPE type)
	{
		string text = "Prefab/UISprite/UI_ExpSprite/";
		string text2 = string.Empty;
		switch (type)
		{
		case EXPERIENCE_TYPE.ET_BAISHI:
		case EXPERIENCE_TYPE.ET_SHOUTU:
			text2 = "shoutu";
			break;
		case EXPERIENCE_TYPE.RT_JIEYUAN:
		case EXPERIENCE_TYPE.RT_JIEYI:
			text2 = "jieyi";
			break;
		case EXPERIENCE_TYPE.ET_ZHANDOU:
			text2 = "zhandou";
			break;
		case EXPERIENCE_TYPE.ET_YOUXI:
			text2 = "youxi";
			break;
		case EXPERIENCE_TYPE.ET_HUODEWUPIN:
			text2 = "huodewupin";
			break;
		case EXPERIENCE_TYPE.ET_JIAOTAN:
			text2 = "haoyou";
			break;
		case EXPERIENCE_TYPE.ET_XIULIAN:
			text2 = "xiulian";
			break;
		case EXPERIENCE_TYPE.ET_ZENGLI:
			text2 = "zengli";
			break;
		case EXPERIENCE_TYPE.ET_QIECUO:
			text2 = "zhandou";
			break;
		case EXPERIENCE_TYPE.ET_JIECHOU:
			text2 = "zhandou";
			break;
		case EXPERIENCE_TYPE.ET_CANCELCHOUREN:
			text2 = "tongyong";
			break;
		case EXPERIENCE_TYPE.ET_XUANSHANG:
			text2 = "xuanshang";
			break;
		case EXPERIENCE_TYPE.ET_WEITUO:
			text2 = "tongyong";
			break;
		case EXPERIENCE_TYPE.ET_FRIEND:
			text2 = "jieyi";
			break;
		case EXPERIENCE_TYPE.ET_CANCELSHIFU:
			text2 = "tongyong";
			break;
		case EXPERIENCE_TYPE.ET_CANCELJIEYUAN:
			text2 = "tongyong";
			break;
		case EXPERIENCE_TYPE.ET_CAIJI:
			text2 = "caiji";
			break;
		case EXPERIENCE_TYPE.ET_KILLREDNPC:
			text2 = "zhandou";
			break;
		case EXPERIENCE_TYPE.ET_JINGLIMAX:
			text2 = "tongyong";
			break;
		case EXPERIENCE_TYPE.ET_SHENGHUOJINENG:
			text2 = "upskill";
			break;
		case EXPERIENCE_TYPE.ET_YUEDUSHUJI:
			text2 = "readbook";
			break;
		case EXPERIENCE_TYPE.ET_HELPNPCFINDITEM:
			text2 = "finditem";
			break;
		case EXPERIENCE_TYPE.ET_PINGJINGTUPO:
			text2 = "upskill";
			break;
		case EXPERIENCE_TYPE.ET_GROWJUEDOU:
			text2 = "zhandou";
			break;
		case EXPERIENCE_TYPE.ET_GROWQIECUO:
			text2 = "zhandou";
			break;
		case EXPERIENCE_TYPE.ET_JINGJIEPINGJINGTUPO:
			text2 = "upskill";
			break;
		case EXPERIENCE_TYPE.ET_UPSPELL:
			text2 = "upskill";
			break;
		case EXPERIENCE_TYPE.ET_GETSPELL:
			text2 = "upskill";
			break;
		case EXPERIENCE_TYPE.ET_GrowFish:
			text2 = "tongyong";
			break;
		case EXPERIENCE_TYPE.ET_GrowBianLun:
			text2 = "tongyong";
			break;
		case EXPERIENCE_TYPE.ET_GrowItemHuoDE:
			text2 = "tongyong";
			break;
		case EXPERIENCE_TYPE.ET_GrowItemShiQu:
			text2 = "tongyong";
			break;
		case EXPERIENCE_TYPE.ET_GrowBuyItem:
			text2 = "tongyong";
			break;
		}
		text += text2;
		return ResourceManager.Instance.GetSprite(text);
	}
}
