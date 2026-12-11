using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class FaceDataItem : MonoBehaviour
{
	public FaceDataView dataView;

	public Image select;

	public TextMeshProUGUI txt_Title;

	public TextMeshProUGUI txt_Description;

	public RectTransform usedTransform;

	public string uid;

	public bool used;

	public int index;

	private void Awake()
	{
		select.SetActivate(active: false);
		PointerInOutClickComponnet orAddComponent = this.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = delegate
		{
			select.SetActivate(active: true);
		};
		orAddComponent.On_MouseOut = delegate
		{
			select.SetActivate(active: false);
		};
		orAddComponent.On_MouseClick = delegate
		{
			OnClick();
		};
	}

	public void SetIndex(int _index)
	{
		index = _index;
	}

	public void Init(string str)
	{
		bool num = uid.Equals(str);
		uid = str;
		if (Tools.IsStrAvailable(str))
		{
			used = true;
		}
		else
		{
			used = false;
		}
		AppGame.Instance.faceDataList[index] = str;
		OnRefresh();
		if (!num)
		{
			GameSaving.Instance.SaveLocalFile();
		}
	}

	public void OnRefresh()
	{
		usedTransform.SetActivate(used);
		if (uid.Length > 10)
		{
			txt_Title.SetLocalText(AppGame.Instance.faceDataListBeiZhu[index]);
			txt_Description.SetLocalText(uid);
		}
	}

	public void SaveComplete(bool res, string uid)
	{
		if (res)
		{
			dataView.SetInput(LocalString.facetipinfo, delegate(string str)
			{
				SetTitle(str);
				Init(uid);
				dataView.HideInput();
				dataView.HideUpLoadFile();
			}, $"{LocalString.faceset}{index + 1}");
		}
		else
		{
			Init("");
		}
	}

	public void SetTitle(string str)
	{
		txt_Title.SetLocalText(str);
		AppGame.Instance.faceDataListBeiZhu[index] = str;
	}

	public void OnClick()
	{
		if (uid.Length <= 10)
		{
			UploadFile obj = MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile;
			List<UnityAction> actionList = new List<UnityAction>
			{
				delegate
				{
					dataView.SetInput(LocalString.facesetcode, delegate(string guid)
					{
						(MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile).GetFaceData(guid, MPETypes.FaceDataSave, index);
						dataView.HideInput();
					});
					dataView.saveFaceData = true;
				},
				delegate
				{
					(MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile).UpFaceData(index);
				}
			};
			obj.dataPanel.OnInit(LocalStringArray.facelist, actionList);
			return;
		}
		UploadFile obj2 = MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile;
		List<UnityAction> actionList2 = new List<UnityAction>
		{
			delegate
			{
				(MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile).GetFaceData(uid, MPETypes.FaceDownFinish, index);
			},
			delegate
			{
				dataView.SetInput(LocalString.facetipinfo, delegate(string str)
				{
					SetTitle(str);
					dataView.HideInput();
					dataView.HideUpLoadFile();
				}, $"{LocalString.faceset}{index + 1}");
			},
			delegate
			{
				Init("");
				dataView.HideUpLoadFile();
			}
		};
		obj2.dataPanel.OnInit(LocalStringArray.facelist2, actionList2);
	}
}
