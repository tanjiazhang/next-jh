using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class GameEndView : Form
{
	public RawImage bgOld;

	public RawImage bg1;

	public RawImage bgNew;

	public RawImage role0;

	public RawImage role1;

	public RawImage role2;

	public RawImage role3;

	public RawImage role4;

	public RawImage role5;

	public RawImage role6;

	public RawImage front;

	public Text endName;

	public Text desc;

	public Transform btnSpellUp;

	public RawImage roleimg;

	private END_TYPE curEndType;

	private TypeWriterEffect effect;

	protected override void Awake()
	{
		base.Awake();
		bgOld.gameObject.SetActive(value: false);
		bgNew.gameObject.SetActive(value: false);
		endName.gameObject.SetActive(value: false);
		desc.gameObject.SetActive(value: false);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		effect = null;
	}

	public void OnGameEnd(int endId, bool BACK = true)
	{
		if (BACK)
		{
			AutomatScriptManager.Instance.ClearScript();
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, GirlsGroup> mTemplate in GirlsGroup.mTemplateList)
			{
				if (mTemplate.Value.groupid == GameEnd.mTemplateList[endId].girlsgroupid)
				{
					bool value = false;
					if (WorldManager.Instance.m_PlayerEntity.m_SocialManager.m_talkedUnitId.Contains(mTemplate.Value.npctalked) || WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(mTemplate.Value.npctalked) || WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(mTemplate.Value.questcondition) || (WorldManager.Instance.m_PlayerEntity.m_battleResult.TryGetValue(mTemplate.Value.battlecondition, out value) && value))
					{
						list.Add(mTemplate.Value.id);
					}
				}
			}
			if (AchieveManager.Instance.achieve_progresswithgirls.ContainsKey(endId))
			{
				AchieveManager.Instance.achieve_progresswithgirls[endId] = list;
			}
			else
			{
				AchieveManager.Instance.achieve_progresswithgirls.Add(endId, list);
			}
			if (!AchieveManager.Instance.achieve_progress.Contains(endId))
			{
				AchieveManager.Instance.achieve_progress.Add(endId);
				GameSaving.Instance.SaveLocalFile();
			}
		}
		GameEnd gameEndById = GameEnd.GetGameEndById(endId);
		if (gameEndById != null)
		{
			AudioController.PlayMusic(gameEndById.bgm);
			endName.gameObject.SetActive(value: true);
			desc.gameObject.SetActive(value: true);
			curEndType = (END_TYPE)gameEndById.type;
			bgOld.gameObject.SetActive(value: false);
			bgNew.gameObject.SetActive(value: false);
			btnSpellUp.gameObject.SetActive(endId == 1);
			if (!BACK)
			{
				btnSpellUp.gameObject.SetActive(value: true);
			}
			bgOld.gameObject.SetActive(value: true);
			LoadTexture(bgOld, "End" + gameEndById.bgPic1);
			if (BACK)
			{
				ShowRole(gameEndById, roleimg, bg1, bgOld.transform);
			}
			else
			{
				ShowRole(gameEndById, roleimg, bg1, bgOld.transform, isreflash: true);
			}
			endName.text = DataManager.ParseString(null, gameEndById.nameId);
			if (desc.GetComponent<VerticalText>() != null)
			{
				string text = DataManager.ParseString(null, gameEndById.descId);
				desc.text = text;
			}
			effect = Tools.ExtAddComp<TypeWriterEffect>(desc.gameObject);
			effect.StartEffect();
			effect.charsPerSecond = 0.3f;
			effect._OnFinishEvent = null;
			if (!BACK)
			{
				TypeWriterEffect typeWriterEffect = effect;
				typeWriterEffect._OnFinishEvent = (TypeWriterEffect.OnFinishEvent)Delegate.Combine(typeWriterEffect._OnFinishEvent, new TypeWriterEffect.OnFinishEvent(OnShowDescFinishWithOutBack));
			}
			else
			{
				TypeWriterEffect typeWriterEffect2 = effect;
				typeWriterEffect2._OnFinishEvent = (TypeWriterEffect.OnFinishEvent)Delegate.Combine(typeWriterEffect2._OnFinishEvent, new TypeWriterEffect.OnFinishEvent(OnShowDescFinish));
			}
		}
	}

	public static void ShowRole(GameEnd gameEnd, RawImage roleimg, RawImage BG1, Transform parent, bool isreflash = false)
	{
		List<end_img> list = new List<end_img>();
		foreach (KeyValuePair<int, end_img> mTemplate in end_img.mTemplateList)
		{
			if (mTemplate.Value.groupid == gameEnd.imggroupid)
			{
				list.Add(mTemplate.Value);
			}
		}
		List<GirlsGroup> list2 = new List<GirlsGroup>();
		foreach (KeyValuePair<int, GirlsGroup> mTemplate2 in GirlsGroup.mTemplateList)
		{
			if (mTemplate2.Value.groupid == gameEnd.girlsgroupid)
			{
				list2.Add(mTemplate2.Value);
			}
		}
		int num = 0;
		do
		{
			int num2 = 0;
			num++;
			bool value = false;
			bool flag = false;
			GirlsGroup girlsGroup = new GirlsGroup();
			girlsGroup.sort = 100;
			foreach (GirlsGroup item in list2)
			{
				if (isreflash)
				{
					if (AchieveManager.Instance.achieve_progresswithgirls.ContainsKey(gameEnd.id) && AchieveManager.Instance.achieve_progresswithgirls[gameEnd.id].Contains(item.id))
					{
						num2++;
						flag = true;
						if (item.sort < girlsGroup.sort)
						{
							girlsGroup = item;
						}
					}
				}
				else if (WorldManager.Instance.m_PlayerEntity.m_SocialManager.m_talkedUnitId.Contains(item.npctalked) || WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(item.npctalked) || WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(item.questcondition) || (WorldManager.Instance.m_PlayerEntity.m_battleResult.TryGetValue(item.battlecondition, out value) && value))
				{
					num2++;
					flag = true;
					if (item.sort < girlsGroup.sort)
					{
						girlsGroup = item;
					}
				}
			}
			list2.Remove(girlsGroup);
			end_img end_img2 = new end_img();
			foreach (end_img item2 in list)
			{
				if (item2.sort > end_img2.sort)
				{
					end_img2 = item2;
				}
			}
			foreach (end_img item3 in list)
			{
				if (item3.sort == end_img2.sort - num2 + 1)
				{
					end_img2 = item3;
					break;
				}
			}
			list.Remove(end_img2);
			if (girlsGroup == null || end_img2 == null)
			{
				break;
			}
			if (flag)
			{
				GameObject obj = UnityEngine.Object.Instantiate(roleimg.gameObject, parent);
				obj.SetActive(value: true);
				float num3 = 1f;
				float num4 = 1f;
				float num5 = 1f;
				num4 = 1080f / parent.GetComponent<RectTransform>().rect.height;
				num5 = 1920f / parent.GetComponent<RectTransform>().rect.width;
				if (num4 < 1f)
				{
					num5 /= num4;
					num4 = 1f;
				}
				if (num5 < 1f)
				{
					num4 /= num5;
					num5 = 1f;
				}
				float num6 = 1f;
				float num7 = 1f;
				num6 = 1f - parent.GetComponent<RectTransform>().sizeDelta.x / parent.GetComponent<RectTransform>().rect.width;
				num7 = 1f - parent.GetComponent<RectTransform>().sizeDelta.y / parent.GetComponent<RectTransform>().rect.height;
				num4 = (num4 - 1f) * num6 + 1f;
				num5 = (num5 - 1f) * num7 + 1f;
				num3 = ((num4 > num5) ? num4 : num5);
				obj.GetComponent<RectTransform>().anchoredPosition = new Vector2((float)end_img2.x * parent.GetComponent<RectTransform>().rect.width / 1920f * num3, (float)end_img2.y * parent.GetComponent<RectTransform>().rect.height / 1080f * num3);
				obj.GetComponent<RectTransform>().sizeDelta *= new Vector2(num4, num5);
				LoadTexture(obj.GetComponent<RawImage>(), "End" + girlsGroup.pic);
			}
		}
		while (list.Count != 0 && list2.Count != 0 && num < 50);
		if (num > 49)
		{
			throw new Exception("错误");
		}
		if (gameEnd.bgPic2 > 0)
		{
			LoadTexture(BG1, "End" + gameEnd.bgPic2);
			BG1.gameObject.SetActive(value: true);
		}
	}

	public static void LoadTexture(RawImage rawImage, string str)
	{
		Texture texture = Resources.Load("Texture/endpic/" + str, typeof(Texture)) as Texture;
		if (rawImage != null)
		{
			rawImage.texture = texture;
		}
	}

	public void OnSpellUp()
	{
		effect.charsPerSecond = 0.02f;
	}

	private void OnShowDescFinish()
	{
		Invoke("OnClickClose", 3f);
	}

	private void OnShowDescFinishWithOutBack()
	{
		Invoke("DelayOnShowDescFinishWithOutBack", 3f);
	}

	private void DelayOnShowDescFinishWithOutBack()
	{
		btnSpellUp.gameObject.SetActive(value: false);
		effect = null;
		Form.SafeClose(FormType.FORM_TYPE_GAMEEND);
	}

	public void OnClickClose()
	{
		effect = null;
		Form.SafeClose(FormType.FORM_TYPE_GAMEEND);
		AppGame.Instance.BeginGame();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_GAMEEND;
	}
}
