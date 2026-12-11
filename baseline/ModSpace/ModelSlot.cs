using Excalibur;
using Steamworks;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using rail;

namespace ModSpace;

public class ModelSlot : MonoBehaviour
{
	public bool isLocal;

	public RawImage icon;

	public Image platformImage;

	public TextMeshProUGUI nameText;

	public TextMeshProUGUI descriptionText;

	public Toggle useTog;

	public TextMeshProUGUI labelText;

	public TextMeshProUGUI subNumText;

	public TextMeshProUGUI scoreText;

	public Toggle starTog;

	public ModelData data;

	private void Awake()
	{
		if (!isLocal)
		{
			return;
		}
		useTog.onValueChanged.AddListener(delegate(bool isOn)
		{
			GameSaving.ModID modID = new GameSaving.ModID
			{
				platformModId = data.id,
				isNative = data.isNative
			};
			if (isOn)
			{
				GameSaving.Instance.useModels.Add(modID);
			}
			else
			{
				for (int num = GameSaving.Instance.useModels.Count - 1; num >= 0; num--)
				{
					if (GameSaving.Instance.useModels[num].platformModId == modID.platformModId)
					{
						GameSaving.Instance.useModels.RemoveAt(num);
					}
				}
			}
		});
	}

	public void SetData(ModelData data)
	{
		this.data = data;
		if (data != null)
		{
			Refresh();
		}
	}

	private void Refresh()
	{
		nameText.SetLocalText(data.modelName);
		if (isLocal)
		{
			GameSaving.ModID modId = new GameSaving.ModID();
			modId.platformModId = data.id;
			modId.isNative = data.isNative;
			descriptionText.SetLocalText(data.modelDesc);
			useTog.SetIsOnWithoutNotify(GameSaving.Instance.useModels.Exists((GameSaving.ModID p) => p.platformModId == modId.platformModId));
			if (data.isNative)
			{
				platformImage.SetActivate(active: false);
			}
			else
			{
				platformImage.SetActivate(active: true);
			}
			return;
		}
		string text = "";
		for (int num = 0; num < data.modelTags.Count; num++)
		{
			text += data.modelTags[num];
		}
		labelText.SetLocalText(text);
		if (data.subNum >= 1000)
		{
			subNumText.SetLocalText(((float)data.subNum * 1f / 1000f).ToString("f2") + "K");
		}
		else
		{
			subNumText.SetLocalText($"{data.subNum}");
		}
		uint num2 = data.voteUp + data.voteDown;
		if (num2 == 0)
		{
			scoreText.SetLocalText("0%(0K)");
		}
		else
		{
			string text2 = "";
			text2 = ((num2 < 1000) ? $"{num2}" : (((float)num2 * 1f / 1000f).ToString("f2") + "K"));
			scoreText.SetLocalText($"{data.voteUp * 100 / num2}%({text2})");
		}
		if (AppGame.Instance.m_IsSteamTest)
		{
			if ((SteamUGC.GetItemState(new PublishedFileId_t(data.id)) & 1) == 1)
			{
				starTog.SetIsOnWithoutNotify(value: true);
			}
			else
			{
				starTog.SetIsOnWithoutNotify(value: false);
			}
		}
		else if (AppGame.Instance.m_IsWegame)
		{
			if (Singleton<WorksShopManager>.Instance.helper.OpenSpaceWork(new SpaceWorkID(data.id)).GetState() == 1)
			{
				starTog.SetIsOnWithoutNotify(value: true);
			}
			else
			{
				starTog.SetIsOnWithoutNotify(value: false);
			}
		}
	}
}
