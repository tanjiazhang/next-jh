using System.Collections;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NpcRoleNodeNew : NpcBaseNode
{
	[SerializeField]
	private TextMeshProUGUI[] txts_Attr0;

	[SerializeField]
	private TextMeshProUGUI[] txts_Attr1;

	[SerializeField]
	private TextMeshProUGUI[] txts_Attr2;

	[SerializeField]
	private TextMeshProUGUI[] txts_Attr3;

	[SerializeField]
	private Image[] flls_Attr3;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_Title;

	[SerializeField]
	private TextMeshProUGUI txt_Sect;

	[SerializeField]
	private Image img_Weapon;

	[SerializeField]
	private TextMeshProUGUI txt_Property;

	[SerializeField]
	private Image[] imgs_Equip;

	[SerializeField]
	private PointerEnterToShowDetail[] pe_Show;

	[SerializeField]
	private TextMeshProUGUI[] txts_Talent;

	[SerializeField]
	private RawImage rawImage;

	[SerializeField]
	private TextMeshProUGUI txt_HaoganQingfen;

	[SerializeField]
	private GameObject go_AddData;

	[SerializeField]
	private GameObject go_AddDef;

	public int m_NpcOldLayer = -1;

	public int m_NpcWeaponOldLayer = -1;

	private AttriManager _npcAttriManager;

	private ItemStorage _npcStorage;

	private static readonly int[] ARR_ATTR0 = new int[8] { 4, 5, 6, 7, 8, 9, 10, 11 };

	private static readonly int[] ARR_ATTR1 = new int[8] { 2, 3, 73, 88, 20, 21, 22, 23 };

	private static readonly int[] ARR_ATTR2 = new int[8] { 12, 13, 14, 15, 16, 17, 18, 19 };

	private static readonly int[] ARR_ATTR3 = new int[5] { 29, 30, 28, 31, 32 };

	private NpcController npc;

	[Header("调整摄像机")]
	[Range(-1.5f, 1.5f)]
	private float xDelta;

	[Range(-1.5f, 1.5f)]
	private float yDelta = 0.64f;

	[Range(-1.5f, 1.5f)]
	private float zDelta = 0.83f;

	private Camera renderCamera { get; set; }

	protected override void Show()
	{
		base.Show();
		if (_npcAttriManager == null)
		{
			_npcAttriManager = base._NpcEntity.m_AttriManager;
		}
		if (_npcStorage == null)
		{
			_npcStorage = base._NpcEntity.m_itemStorage;
		}
		ShowNpcAttribute();
		ShowNpcEquip();
		ShowNpcTalent();
		SetCameraPosition();
	}

	public override void OnViewClosed()
	{
		base.OnViewClosed();
		_npcAttriManager = null;
		_npcStorage = null;
		Tools.SetLayer(npc.gameObject, m_NpcOldLayer);
		GameObject partGameObject = npc.m_FashionComponent.GetPartGameObject(FashionPartType.FashionPartType_Weapon);
		if (partGameObject != null)
		{
			Tools.SetLayer(partGameObject, m_NpcWeaponOldLayer);
		}
		if (renderCamera != null)
		{
			Object.Destroy(renderCamera.gameObject);
		}
	}

	private void ShowNpcAttribute()
	{
		txt_Name.SetLocalText(base._NpcEntity.GetNpcName());
		txt_Property.SetLocalText(base._NpcEntity.NpcIntroduce_NOS);
		txt_Title.SetLocalText(string.Empty);
		txt_HaoganQingfen.SetLocalText(string.Format(LocalString.qingfen, RelationShipManager.Instance.GetHaoGanDescription(base._NpcEntity.guid), RelationShipManager.Instance.GetQingFenValue(base._NpcEntity.guid)));
		img_Weapon.sprite = Tools.GetWeaponTypeIcon(base._NpcEntity.guid);
		long titleId = base._NpcEntity.m_NpcPrototype.titleId;
		string text = ((titleId > 0) ? $"{Stringlang.GetStr(titleId)}\n{base._NpcEntity.SectPostName_NOS}" : $"{base._NpcEntity.SectPostName_NOS}");
		if (Tools.IsStrAvailable(text))
		{
			txt_Title.SetLocalText(text);
		}
		for (int i = 0; i < ARR_ATTR0.Length; i++)
		{
			int num = i * 2;
			txts_Attr0[num].SetLocalText(LocalStringArray.m_AttrName[ARR_ATTR0[i]]);
			txts_Attr0[num + 1].SetLocalText(_npcAttriManager.GetAttriResult((AttriType)ARR_ATTR0[i]).ToString());
			txts_Attr1[num].SetLocalText(LocalStringArray.m_AttrName[ARR_ATTR1[i]]);
			if (txts_Attr1[num].text.Contains(LocalString.current2))
			{
				txts_Attr1[num].SetLocalText(txts_Attr1[num].text.Replace(LocalString.current2, ""));
			}
			txts_Attr1[num + 1].SetLocalText(_npcAttriManager.GetAttriResult((AttriType)ARR_ATTR1[i]).ToString());
			txts_Attr2[num].SetLocalText(LocalStringArray.m_AttrName[ARR_ATTR2[i]]);
			txts_Attr2[num + 1].SetLocalText(_npcAttriManager.GetAttriResult((AttriType)ARR_ATTR2[i]).ToString());
			if (i < ARR_ATTR3.Length)
			{
				int attriResult = _npcAttriManager.GetAttriResult((AttriType)ARR_ATTR3[i]);
				txts_Attr3[i].SetLocalText(attriResult.ToString());
				StartCoroutine(SetFill(flls_Attr3[i], (float)attriResult / (float)Tools.LVL_GRADE[Tools.LVL_GRADE.Length - 1]));
			}
		}
	}

	private IEnumerator SetFill(Image fll, float p)
	{
		float timer = 0f;
		while (timer < 0.35f)
		{
			fll.fillAmount = Mathf.Lerp(fll.fillAmount, p, timer / 0.35f);
			timer += Time.deltaTime;
			yield return null;
		}
		fll.fillAmount = p;
	}

	private void ShowNpcEquip()
	{
		int num = 0;
		while (num <= 7)
		{
			Item item = _npcStorage.GetItem(num);
			int num2 = num * 2;
			if (item == null)
			{
				pe_Show[num].SetData(null);
				imgs_Equip[num2].gameObject.SetActive(value: false);
				num++;
			}
			else
			{
				imgs_Equip[num2].gameObject.SetActive(value: true);
				pe_Show[num].SetData(item);
				imgs_Equip[num2].sprite = item.IconBGNotEquip_NOS();
				imgs_Equip[num2 + 1].sprite = item.Icon_NOS();
				num++;
			}
		}
	}

	private void ShowNpcTalent()
	{
		List<int> npcTalents = base._NpcEntity.GetNpcTalents();
		for (int i = 0; i < txts_Talent.Length / 2; i++)
		{
			int num = i * 2;
			txts_Talent[num].gameObject.transform.parent.gameObject.SetActive(value: false);
			if (i < npcTalents?.Count && Talentprotype.mTemplateList.TryGetValue(npcTalents[i], out var value))
			{
				txts_Talent[num].gameObject.transform.parent.gameObject.SetActive(value: true);
				txts_Talent[num].SetLocalText(Stringlang.GetStr(value.name));
				txts_Talent[num + 1].SetLocalText(Stringlang.GetStr(value.desc));
			}
		}
	}

	private void SetCameraPosition()
	{
		npc = NpcInteractionViewNew.Instance.npcContro;
		m_NpcOldLayer = npc.gameObject.layer;
		GameObject partGameObject = npc.m_FashionComponent.GetPartGameObject(FashionPartType.FashionPartType_Weapon);
		if (partGameObject != null)
		{
			m_NpcWeaponOldLayer = partGameObject.layer;
		}
		Tools.SetLayer(npc.gameObject.gameObject, 16);
		if (partGameObject != null)
		{
			Tools.SetLayer(partGameObject.gameObject, 25);
		}
		if (renderCamera == null)
		{
			renderCamera = AppGame.Instance.InitRenderCamera();
		}
		RenderTexture renderTexture = new RenderTexture((int)rawImage.rectTransform.rect.width, (int)rawImage.rectTransform.rect.height, 1);
		rawImage.texture = renderTexture;
		renderCamera.targetTexture = renderTexture;
		Vector3 vector = npc.transform.position + new Vector3(0f, yDelta, 0f);
		renderCamera.transform.position = vector + npc.transform.forward * zDelta;
		renderCamera.transform.LookAt(vector);
		renderCamera.transform.SetParent(npc.transform);
		RTTCamData camData = RTTCamData.GetCamData(npc.m_NpcEntity.m_NpcPrototypeBase.modelid);
		if (camData != null)
		{
			renderCamera.transform.localPosition = new Vector3(camData.x, camData.y, camData.z);
			renderCamera.transform.localEulerAngles = new Vector3(camData.rx, camData.ry, camData.rz);
			renderCamera.fieldOfView = camData.filedView;
		}
	}

	public void AddData(bool adddef)
	{
		using MySqlConnection mySqlConnection = new MySqlConnection("Server=192.168.1.7; port=3306; Database=db_jianxia2; Uid=code; Pwd=code123; Connection Timeout = 60000;charset=utf8");
		if (mySqlConnection == null)
		{
			Tools.MsgBox("数据库连接失败", null, confirmBtnOnly: true);
			return;
		}
		mySqlConnection.Open();
		string cmdText = "select * from rttcamdata where id = '" + npc.m_NpcEntity.m_NpcPrototypeBase.modelid + "'";
		if (adddef)
		{
			cmdText = "select * from rttcamdata where id = '" + 0 + "'";
		}
		MySqlCommand mySqlCommand = new MySqlCommand(cmdText, mySqlConnection);
		MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader();
		Transform obj = renderCamera.transform;
		float x = obj.localPosition.x;
		float y = obj.localPosition.y;
		float z = obj.localPosition.z;
		float x2 = obj.localEulerAngles.x;
		float y2 = obj.localEulerAngles.y;
		float z2 = obj.localEulerAngles.z;
		mySqlDataReader.Read();
		int num = ((!adddef) ? npc.m_NpcEntity.m_NpcPrototypeBase.modelid : 0);
		StringBuilder stringBuilder = new StringBuilder();
		if (mySqlDataReader.HasRows)
		{
			stringBuilder.AppendFormat("replace into rttcamdata Values({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7})", num, x, y, z, x2, y2, z2, renderCamera.fieldOfView);
		}
		else
		{
			stringBuilder.AppendFormat("insert into rttcamdata Values({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7})", num, x, y, z, x2, y2, z2, renderCamera.fieldOfView);
		}
		mySqlDataReader.Close();
		mySqlCommand.Dispose();
		mySqlCommand = new MySqlCommand(stringBuilder.ToString(), mySqlConnection);
		mySqlCommand.ExecuteNonQuery();
		mySqlCommand.Dispose();
		mySqlConnection.Close();
		mySqlConnection.Dispose();
		Tools.MsgBox("添加相机数据成功", null, confirmBtnOnly: true);
	}

	public void AddToSql()
	{
		AddData(adddef: false);
	}

	public void AddDefault()
	{
		AddData(adddef: true);
	}
}
