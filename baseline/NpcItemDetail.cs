using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NpcItemDetail : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_Intensity;

	[SerializeField]
	private TextMeshProUGUI txt_Quality;

	[SerializeField]
	private TextMeshProUGUI txt_Level;

	[SerializeField]
	private TextMeshProUGUI txt_Request;

	[SerializeField]
	private TextMeshProUGUI txt_Des;

	[SerializeField]
	private TextMeshProUGUI[] txts_Attri;

	[SerializeField]
	private TextMeshProUGUI[] txts_TS;

	[SerializeField]
	private Image img_IconBG;

	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private Image img_AttriTitle;

	[SerializeField]
	private Image img_WordTitle;

	[SerializeField]
	private Image[] flls_TS;

	[SerializeField]
	private UIItemGrid grid_Word;

	[SerializeField]
	private GameObject go_NoWords;

	[SerializeField]
	private GameObject go_Attri;

	[SerializeField]
	private GameObject go_Word;

	[SerializeField]
	private GameObject[] gos_TS;

	[Header("标题")]
	[SerializeField]
	private Sprite[] sps_Title;

	public void OnRefresh(Item item)
	{
		if (item == null)
		{
			return;
		}
		img_IconBG.sprite = item.IconBGNotEquip_NOS();
		img_Icon.sprite = item.Icon_NOS();
		txt_Name.SetLocalText(item.Name_NOS);
		txt_Intensity.SetLocalText(item.IntensifyDes_NOS);
		txt_Intensity.gameObject.SetActive(!string.IsNullOrEmpty(item.IntensifyDes_NOS));
		txt_Quality.SetLocalText(LocalString.quality2, item.QualityDes_NOS);
		txt_Level.SetLocalText(LocalString.level6, item.LevelDes_NOS);
		string requestDes_NOS = item.RequestDes_NOS;
		txt_Request.SetLocalText(requestDes_NOS);
		txt_Request.gameObject.SetActive(string.IsNullOrEmpty(requestDes_NOS));
		txt_Des.SetLocalText(item.Description_NOS);
		List<UIItemData> list = new List<UIItemData>();
		for (int i = 0; i < item.m_WordEntryList.Count; i++)
		{
			list.Add(item.m_WordEntryList[i]);
		}
		grid_Word.DataProvider = list;
		go_NoWords.SetActive(list.Count <= 0);
		ItemPrototype itemPrototype = item.Proto_NOS();
		Sprite sprite = sps_Title[4];
		Sprite sprite2 = sps_Title[5];
		string[] baseAttriDes_NOS = item.BaseAttriDes_NOS;
		for (int j = 0; j < txts_Attri.Length; j++)
		{
			if (j < baseAttriDes_NOS.Length)
			{
				txts_Attri[j].SetLocalText(baseAttriDes_NOS[j]);
			}
			txts_Attri[j].gameObject.SetActive(j < baseAttriDes_NOS.Length);
		}
		gos_TS[0].SetActive(value: false);
		gos_TS[1].SetActive(value: false);
		go_Word.SetActive(value: false);
		if (itemPrototype == null)
		{
			return;
		}
		ItemPrototype._CLASS type = (ItemPrototype._CLASS)itemPrototype.type;
		ItemPrototype._SUB_CLASS subType = (ItemPrototype._SUB_CLASS)itemPrototype.subType;
		switch (type)
		{
		case ItemPrototype._CLASS.C_EQUIP:
			go_Word.SetActive(value: true);
			gos_TS[0].SetActive(value: true);
			gos_TS[1].SetActive(value: true);
			txts_TS[0].SetLocalText(item.TenacityDes_NOS);
			flls_TS[0].fillAmount = item.TenacityProportion_NOS;
			txts_TS[1].SetLocalText(item.SharpDes_NOS);
			flls_TS[1].fillAmount = item.SharpProportion_NOS;
			sprite = sps_Title[6];
			sprite2 = sps_Title[7];
			break;
		case ItemPrototype._CLASS.C_USEABLE:
			if (subType == ItemPrototype._SUB_CLASS.SC_RING)
			{
				sprite = sps_Title[2];
				sprite2 = sps_Title[3];
			}
			break;
		case ItemPrototype._CLASS.C_MATERIAL:
			sprite = sps_Title[0];
			sprite2 = sps_Title[1];
			if (subType == ItemPrototype._SUB_CLASS.SC_CHENGHAO)
			{
				gos_TS[0].SetActive(value: true);
				gos_TS[1].SetActive(value: true);
				txts_TS[0].SetLocalText(item.TenacityDes_NOS);
				flls_TS[0].fillAmount = item.TenacityProportion_NOS;
				txts_TS[1].SetLocalText(item.SharpDes_NOS);
				flls_TS[1].fillAmount = item.SharpProportion_NOS;
			}
			break;
		}
		img_AttriTitle.sprite = sprite;
		img_WordTitle.sprite = sprite2;
	}

	private IEnumerator SetFill(Image fll, float proportion)
	{
		float timer = 0f;
		float time = 0.35f;
		while (timer < time)
		{
			fll.fillAmount = Mathf.Lerp(fll.fillAmount, proportion, timer / time);
			timer += Time.deltaTime;
			yield return null;
		}
		fll.fillAmount = proportion;
	}
}
