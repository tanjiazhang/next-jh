using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EndCollectView : Form
{
	public GameObject enditem_content;

	public GameObject enditem;

	public ToggleEx togChapter1;

	public ToggleEx togChapter2;

	protected override void Awake()
	{
	}

	protected override void Update()
	{
		base.Update();
		if (Input.GetKeyDown(KeyCode.D) && !togChapter2.isOn)
		{
			togChapter2.isOn = true;
			RefreshGrid(2);
		}
		if (Input.GetKeyDown(KeyCode.A) && !togChapter1.isOn)
		{
			togChapter1.isOn = true;
			RefreshGrid(1);
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_ENDCOLLECTVIEW;
	}

	private void InitEnd(GameObject end, GameEnd endinfo)
	{
		end.transform.Find("img").GetComponent<RawImage>().texture = ResourceManager.Instance.GetTexture("Texture/endpic/End" + endinfo.bgPic1);
		if (!AchieveManager.Instance.achieve_progress.Contains(endinfo.id))
		{
			end.transform.Find("img").GetComponent<RawImage>().material = Resources.Load<Material>("Materials/Gray");
			end.transform.Find("juanzhou").GetComponent<Image>().material = Resources.Load<Material>("Materials/Gray");
			end.transform.Find("juanzhou1").GetComponent<Image>().material = Resources.Load<Material>("Materials/Gray");
			end.transform.Find("img2").GetComponent<RawImage>().material = Resources.Load<Material>("Materials/Gray");
		}
		else
		{
			end.transform.Find("name").GetComponent<Text>().text = DataManager.GetStringLangById(endinfo.nameId);
			end.transform.Find("img").GetComponent<Button>().onClick.AddListener(delegate
			{
				(MainUILayer.Instance.PushForm("GameEndView") as GameEndView).OnGameEnd(endinfo.id, BACK: false);
			});
			end.transform.Find("kuang").GetComponent<RawImage>().texture = ResourceManager.Instance.GetTexture("Texture/kuang_texture/" + endinfo.rarity);
		}
		end.transform.Find("tipsbtn").GetComponent<Button>().onClick.AddListener(delegate
		{
			end.transform.Find("tipspanel").gameObject.SetActive(!end.transform.Find("tipspanel").gameObject.activeSelf);
		});
		end.transform.Find("tipspanel/Text").GetComponent<Text>().text = DataManager.GetStringLangById(endinfo.tips);
		GameEndView.ShowRole(endinfo, end.transform.Find("img/role").GetComponent<RawImage>(), end.transform.Find("img2").GetComponent<RawImage>(), end.transform.Find("img"), isreflash: true);
	}

	public void OnClickClose()
	{
		Resources.UnloadUnusedAssets();
		SafeClose();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		togChapter1.group.SetAllToggleExsOff();
		togChapter1.isOn = true;
	}

	public void OnClickChapter1()
	{
		if (togChapter1.isOn)
		{
			RefreshGrid(1);
		}
	}

	public void OnClickChapete2()
	{
		if (togChapter2.isOn)
		{
			RefreshGrid(2);
		}
	}

	private void RefreshGrid(int chapterId)
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < enditem_content.transform.childCount; i++)
		{
			list.Add(enditem_content.transform.GetChild(i).gameObject);
		}
		foreach (GameObject item in list)
		{
			Object.DestroyImmediate(item);
		}
		foreach (GameEnd item2 in GameEnd.GetGameEndslist(chapterId))
		{
			GameObject gameObject = UnityHelper.AddChild(enditem_content, enditem);
			gameObject.SetActive(value: true);
			InitEnd(gameObject, item2);
		}
	}
}
