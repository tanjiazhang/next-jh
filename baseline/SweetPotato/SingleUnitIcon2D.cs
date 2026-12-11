using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class SingleUnitIcon2D : MonoBehaviour
{
	public Image nameBk;

	private static Vector2 offsetTopBar = new Vector2(0f, -2f);

	private static Vector2 offsetTopBar1 = new Vector2(0f, -1.7f);

	private static Vector2 offsetHpSlider = new Vector2(0f, -2f);

	private static Vector2 offsetHpSlider2 = new Vector2(0f, -2f);

	private static Vector2 offsetStoreDamageSlider = new Vector2(0f, -2.2f);

	private static Vector2 offsetPaoPao = new Vector2(0f, -1f);

	private static Color colorStoreDamage = new Color(0.8901961f, 13f / 15f, 0.007843138f, 1f);

	private static Color colorQiDun = new Color(0.8901961f, 13f / 15f, 0.007843138f, 1f);

	private float timePaoPaoTween = 0.2f;

	public Slider _HpSlider;

	public Image _hpSliderFillImage;

	public Slider _StoreDamageSlider;

	public Image _storeDamageFillImage;

	public TextMeshProUGUI _storeDamageText;

	public Slider _QiDunSlider;

	public Image _qiDunSliderFillImage;

	public GameObject _TopBar;

	public Image _chatPaoPaoImage;

	public TextMeshProUGUI _chatPaoPaoText;

	private Vector4 paopaoOrigColor;

	private int unitGuid;

	private Dialoguelist m_lstDlg;

	private bool isStopPaoPao = true;

	private bool isClosePaoPao = true;

	private int qiDunSliderFullValue;

	public TextMeshProUGUI m_gangName;

	private bool hasSetHpSprite;

	private bool hasSetStoreDamageSprite;

	private bool hasSetQiDunSprite;

	private long sourcePaoPaoDlgId;

	public GameObject toggle;

	public UnitController m_unitController;

	private GameObject TitleAndName;

	private GameObject TitleAndNameSpawnPoint;

	private GameObject TitleAndName_Monster;

	public List<Image> mHPImages = new List<Image>();

	private float mCDTime;

	private float mStartTime;

	private float mEndTime;

	public GameObject _DamgeTip;

	private Queue<int> damgeList = new Queue<int>();

	private bool bIsFade;

	private float updateTime = 1f;

	private float ftime;

	public float m_checkCD;

	public bool noztest;

	public int Guid
	{
		get
		{
			return unitGuid;
		}
		set
		{
			if (WorldManager.Instance != null)
			{
				if (WorldManager.Instance.GetUnit(value) != null)
				{
					unitGuid = value;
				}
				else
				{
					unitGuid = 0;
				}
			}
			else
			{
				unitGuid = 0;
			}
		}
	}

	public bool IsStopPaoPao
	{
		get
		{
			return isStopPaoPao;
		}
		set
		{
			isStopPaoPao = value;
		}
	}

	public bool IsClosePaoPao
	{
		get
		{
			return isClosePaoPao;
		}
		set
		{
			isClosePaoPao = value;
			if (value)
			{
				sourcePaoPaoDlgId = 0L;
				m_lstDlg = null;
			}
		}
	}

	private void Awake()
	{
		RestData();
		_HpSlider.gameObject.SetActive(value: false);
		_StoreDamageSlider.gameObject.SetActive(value: false);
		_QiDunSlider.gameObject.SetActive(value: false);
		_TopBar.SetActive(value: false);
		_chatPaoPaoImage.gameObject.SetActive(value: false);
		base.gameObject.SetActive(value: true);
		paopaoOrigColor = _chatPaoPaoText.color;
		m_gangName.gameObject.SetActive(value: true);
		m_gangName.text = "";
		TitleAndName = Tools.GetGameobjectByName(_TopBar.transform, "TitleAndName");
		TitleAndName_Monster = Tools.GetGameobjectByName(_TopBar.transform, "TitleAndName_Monster");
		TitleAndName.SetActive(value: false);
		TitleAndName_Monster.SetActive(value: false);
		TitleAndName_Monster.GetComponent<Text>().text = "";
	}

	public void Update()
	{
		if (bIsFade)
		{
			mStartTime += Time.deltaTime;
			for (int i = 0; i < mHPImages.Count; i++)
			{
				mHPImages[i].color = new Color(1f, 1f, 1f, 1f - mStartTime / mCDTime);
			}
			if (mStartTime > mCDTime)
			{
				_HpSlider.gameObject.SetActive(value: false);
				bIsFade = false;
				mStartTime = 0f;
				for (int j = 0; j < mHPImages.Count; j++)
				{
					mHPImages[j].color = new Color(1f, 1f, 1f, 1f);
				}
			}
		}
		UpdatePlayHp();
	}

	public void UpdateShowByDistence()
	{
		updateTime -= Time.deltaTime;
		if (!(updateTime <= 0f))
		{
			return;
		}
		updateTime = 1f;
		if (!(PlayerController.Instance != null) || Guid == 1)
		{
			return;
		}
		UnitController unit = WorldManager.Instance.GetUnit(Guid);
		if (unit != null)
		{
			float magnitude = (unit.transform.position - CameraController.Instance.transform.position).magnitude;
			float magnitude2 = (unit.transform.position - PlayerController.Instance.transform.position).magnitude;
			if (magnitude < 30f || magnitude2 < 30f)
			{
				toggle.SetActive(value: true);
			}
			else
			{
				toggle.SetActive(value: false);
			}
		}
	}

	public void OnShowHeadBar(bool mbShow)
	{
		UnitController unit = WorldManager.Instance.GetUnit(Guid);
		if (unit == null)
		{
			return;
		}
		if (mbShow && unit.m_MeshComponent.m_isShowName)
		{
			if (string.IsNullOrEmpty(m_gangName.text))
			{
				Tools.SetUIPosWithUnitTop3d(_TopBar.GetComponent<RectTransform>(), Guid, UnitPosType.UNIT_TOP, offsetTopBar);
			}
			else
			{
				Tools.SetUIPosWithUnitTop3d(_TopBar.GetComponent<RectTransform>(), Guid, UnitPosType.UNIT_TOP, offsetTopBar1);
			}
			NpcController npcController = unit as NpcController;
			if (npcController != null)
			{
				_ = npcController.m_NpcEntity.m_NpcPrototype;
			}
			_TopBar.SetActive(value: true);
		}
		else
		{
			_TopBar.SetActive(value: false);
		}
	}

	public void SetCustomGangName()
	{
		if (WorldManager.Instance != null && GangMgr.Instance.IsCustomGangMember(Guid) && WorldManager.Instance.m_PlayerEntity.m_gang == GangType.GT_CUSTOM)
		{
			m_gangName.text = "<" + GangMgr.Instance.GetCustomGangName() + ">";
		}
		if (WorldManager.Instance.IsShangRen(Guid))
		{
			m_gangName.text = LocalString.shopper;
		}
	}

	public void OnShowName(bool mbShow, int type = 0)
	{
		UnitController unit = WorldManager.Instance.GetUnit(Guid);
		GameObject gameObject = null;
		switch (type)
		{
		case 0:
			gameObject = TitleAndName;
			TitleAndName_Monster.gameObject.SetActive(value: false);
			break;
		case 1:
			gameObject = TitleAndName_Monster;
			TitleAndName.gameObject.SetActive(value: false);
			break;
		case 2:
			gameObject = TitleAndName_Monster;
			TitleAndName.gameObject.SetActive(value: false);
			break;
		}
		if (mbShow)
		{
			if (!(unit == null) && unit.m_MeshComponent.IsLoadComplete())
			{
				if ((bool)gameObject)
				{
					gameObject.gameObject.SetActive(value: true);
					Tools.SetUIPosWithUnitTop3d(gameObject.transform.parent.GetComponent<RectTransform>(), unit.m_Entity.guid, UnitPosType.UNIT_BOTTOM, offsetHpSlider);
				}
				RefreshName();
			}
		}
		else
		{
			gameObject.gameObject.SetActive(value: false);
		}
	}

	public void UpdatePlayHp()
	{
		if (damgeList.Count > 0 && Time.realtimeSinceStartup - ftime > 0.2f)
		{
			ftime = Time.realtimeSinceStartup;
			int num = damgeList.Dequeue();
			GameObject gameObject = UnityEngine.Object.Instantiate(_DamgeTip, _TopBar.transform);
			gameObject.transform.localPosition = new Vector3(215f, 80f, 0f);
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.SetActive(value: true);
			gameObject.GetComponentInChildren<Text>().text = $" <color=#F75353>{num}</color>";
			DOTweenAnimation componentInChildren = gameObject.GetComponentInChildren<DOTweenAnimation>();
			componentInChildren.animationType = DOTweenAnimationType.Move;
			componentInChildren.endValueV3 = new Vector3(0f, 150f, 0f);
			componentInChildren.DORestart();
			StartCoroutine(OnDestroyHp(gameObject));
			if (damgeList.Count == 0)
			{
				ftime = 0f;
			}
		}
	}

	private IEnumerator OnDestroyHp(GameObject obj)
	{
		yield return new WaitForSeconds(2f);
		UnityEngine.Object.Destroy(obj);
	}

	public void OnShowDamage(int hpChange, float time = 3f)
	{
		damgeList.Enqueue(hpChange);
	}

	[Obsolete]
	public void OnShowHpSlider(bool mbShow, int type = 0, float time = 0f)
	{
		UnitController unit = WorldManager.Instance.GetUnit(Guid);
		if (!hasSetHpSprite)
		{
			hasSetHpSprite = true;
			_HpSlider.GetComponent<Slider>().value = 0f;
		}
		if (mbShow)
		{
			if (!(unit == null) && unit.m_MeshComponent.IsLoadComplete())
			{
				Tools.SetUIPosWithUnitTop3d(_HpSlider.transform.parent.GetComponent<RectTransform>(), unit.m_Entity.guid, UnitPosType.UNIT_BOTTOM, offsetHpSlider);
				if (unit != null && unit.m_Entity != null && unit.m_Entity.m_AttriManager.GetAttriResult(AttriType.HpMax) != 0)
				{
					_HpSlider.GetComponent<Slider>().value = (float)unit.m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldHp) / (float)unit.m_Entity.m_AttriManager.GetAttriResult(AttriType.HpMax);
				}
				else
				{
					_HpSlider.GetComponent<Slider>().value = 0f;
				}
				_HpSlider.gameObject.SetActive(value: true);
			}
			return;
		}
		_HpSlider.gameObject.SetActive(value: true);
		if (time > 0f)
		{
			mCDTime = time;
			bIsFade = true;
			mStartTime = 0f;
			mEndTime = Time.realtimeSinceStartup + mCDTime;
			if (!_HpSlider.gameObject.active)
			{
				_HpSlider.gameObject.SetActive(value: true);
			}
		}
		else
		{
			_HpSlider.gameObject.SetActive(value: false);
		}
	}

	private void ActiveZTest(bool active)
	{
		if (active)
		{
			Material material = Resources.Load("Materials/Billboard") as Material;
			_chatPaoPaoImage.material = material;
			_chatPaoPaoText.material = material;
		}
		else
		{
			_chatPaoPaoImage.material = null;
			_chatPaoPaoText.material = null;
		}
	}

	public void OnShowTalkPaoPao(bool mbShow)
	{
	}

	public void OnShowStoreDamageSlider(bool mbShow)
	{
		UnitController unit = WorldManager.Instance.GetUnit(Guid);
		if (!hasSetStoreDamageSprite)
		{
			hasSetStoreDamageSprite = true;
			_storeDamageFillImage.color = colorStoreDamage;
			_StoreDamageSlider.GetComponent<Slider>().value = 0f;
			_storeDamageText.color = colorStoreDamage;
		}
		if (mbShow)
		{
			if (!(unit == null))
			{
				unit.m_MeshComponent.IsLoadComplete();
			}
		}
		else
		{
			_StoreDamageSlider.gameObject.SetActive(value: false);
		}
	}

	public void OnShowStoreDamageSlider(int nowValue, int maxValue, bool mbShow)
	{
		if (!(WorldManager.Instance.GetUnit(Guid) == null))
		{
			if (mbShow)
			{
				_StoreDamageSlider.GetComponent<Slider>().value = (float)nowValue / (float)maxValue;
				_storeDamageText.text = LocalString.xushang + nowValue + "/" + maxValue;
			}
			OnShowStoreDamageSlider(mbShow);
		}
	}

	public void OnShowQiDunSlider(int changeValue, int effectMaxValue, int maxAddValue, bool mbShow)
	{
		if (!(m_unitController == null) && mbShow)
		{
			float b = (float)qiDunSliderFullValue * _QiDunSlider.GetComponent<Slider>().value + (float)changeValue;
			qiDunSliderFullValue += maxAddValue;
			if (effectMaxValue != 0)
			{
				b = Mathf.Min(Mathf.Max(0f, b), effectMaxValue);
				qiDunSliderFullValue = Mathf.Min(Mathf.Max(0, qiDunSliderFullValue), effectMaxValue);
			}
			else
			{
				b = Mathf.Max(0f, b);
				qiDunSliderFullValue = Mathf.Max(0, qiDunSliderFullValue);
			}
			_QiDunSlider.GetComponent<Slider>().value = b / (float)qiDunSliderFullValue;
			if (_QiDunSlider.GetComponent<Slider>().value == 0f)
			{
				mbShow = false;
			}
		}
	}

	public void OnShowTalkPaoPao(Dialoguelist _dlg, int _sourceDlgId = 0, UnitController unitController = null)
	{
		if (unitController != null)
		{
			m_unitController = unitController;
		}
		if (m_unitController == null || IsStopPaoPao)
		{
			return;
		}
		sourcePaoPaoDlgId = ((_sourceDlgId == 0) ? _dlg.id : _sourceDlgId);
		m_lstDlg = _dlg;
		Vector2 sizeDelta = _chatPaoPaoImage.GetComponent<RectTransform>().sizeDelta;
		if (DataManager.GetStringLangById(m_lstDlg.chatlangid).Length <= 5)
		{
			_chatPaoPaoImage.GetComponent<RectTransform>().sizeDelta = new Vector2(135f, sizeDelta.y);
		}
		else
		{
			_chatPaoPaoImage.GetComponent<RectTransform>().sizeDelta = new Vector2(270f, sizeDelta.y);
		}
		if (_dlg != null)
		{
			IsStopPaoPao = false;
			if (unitController != null && unitController.gameObject.activeSelf && unitController.m_MeshComponent.IsLoadComplete())
			{
				_chatPaoPaoText.text = DataManager.ParseString(null, m_lstDlg.chatlangid);
				DoPaoPaoTween();
			}
		}
		else
		{
			IsStopPaoPao = true;
		}
	}

	private void DoPaoPaoTween()
	{
		_chatPaoPaoImage.gameObject.SetActive(value: true);
		_chatPaoPaoText.DOFade(1f, (float)_chatPaoPaoText.text.Length * timePaoPaoTween).OnComplete(delegate
		{
			CompleteShowPaoPaoTween();
		});
	}

	private void CompleteShowPaoPaoTween()
	{
	}

	private void SetClosePaoPao()
	{
	}

	public void ShowGangName()
	{
		if (string.IsNullOrEmpty(Singleton<SectSystem>.Instance.GetEntitySectName(WorldManager.Instance.m_PlayerEntity.guid)))
		{
			m_gangName.text = "";
		}
		else
		{
			m_gangName.text = "<" + Singleton<SectSystem>.Instance.GetEntitySectName(WorldManager.Instance.m_PlayerEntity.guid) + ">";
		}
	}

	public void SetZTestOn()
	{
		(CanBeAttack(Guid) ? TitleAndNameSpawnPoint : TitleAndName).GetComponent<Text>().material = null;
	}

	private bool CanBeAttack(int _guid)
	{
		UnitController unit = WorldManager.Instance.GetUnit(_guid);
		if (unit != null && PlayerController.Instance.CanAttack(unit))
		{
			return true;
		}
		return false;
	}

	public void RefreshName()
	{
		Init(unitGuid);
	}

	public void Init(int _guid)
	{
		Guid = _guid;
		UnitController unit = WorldManager.Instance.GetUnit(Guid);
		if (unit == null)
		{
			return;
		}
		nameBk.gameObject.SetActive(value: false);
		base.name = "UnitIcon2D_" + unit.m_Entity.guid;
		TitleAndName = Tools.GetGameobjectByName(_TopBar.transform, "TitleAndName");
		TitleAndNameSpawnPoint = Tools.GetGameobjectByName(_TopBar.transform, "TitleAndNameSpawnPoint");
		TitleAndName.gameObject.SetActive(!CanBeAttack(Guid));
		TitleAndNameSpawnPoint.gameObject.SetActive(CanBeAttack(Guid));
		GameObject gameObject = (CanBeAttack(Guid) ? TitleAndNameSpawnPoint : TitleAndName);
		if (WorldManager.Instance.IsPlayer(unit.m_Entity.guid))
		{
			string text = null;
			if (GameSaving.Instance.m_DLC_version != 0)
			{
				text = DataManager.GetStringLangById(GameSaving.Instance.m_playerTitleId);
			}
			text = (string.IsNullOrEmpty(text) ? WorldManager.Instance.m_PlayerEntity.m_name : (text + "·" + WorldManager.Instance.m_PlayerEntity.m_name));
			Tools.GetGameobjectByName(_TopBar.transform, "TitleAndName").GetComponent<Text>().text = text;
			return;
		}
		NpcController npcController = unit as NpcController;
		if (!(npcController != null))
		{
			return;
		}
		NpcPrototype npcPrototype = npcController.m_NpcEntity.m_NpcPrototype;
		if (npcPrototype == null)
		{
			return;
		}
		if (npcPrototype.titleId != -1)
		{
			if (_TopBar == null)
			{
				DebugManager.ExDebugLogError("_TopBar == null");
				return;
			}
			if (gameObject == null)
			{
				DebugManager.ExDebugLogError("TitleAndName == null");
				return;
			}
			string nameStr = NpcPrototype.GetNameStr(npcController.m_NpcEntity.m_NpcPrototype.id);
			nameStr = (CanBeAttack(Guid) ? $" <color=#E24444>{nameStr}</color>" : $" <color=#FFFC98>{nameStr}</color>");
			if (NpcPrototype.GetTitleStr(npcController.m_NpcEntity.m_NpcPrototype) != "")
			{
				if (string.IsNullOrEmpty(nameStr) || nameStr == "")
				{
					gameObject.GetComponent<Text>().text = "";
				}
				else
				{
					gameObject.GetComponent<Text>().text = NpcPrototype.GetTitleStr(npcController.m_NpcEntity.m_NpcPrototype) + "·" + nameStr;
				}
			}
			else
			{
				gameObject.GetComponent<Text>().text = nameStr;
			}
		}
		SetCustomGangName();
	}

	private void RestData()
	{
		Guid = 0;
		hasSetHpSprite = false;
		IsStopPaoPao = true;
		IsClosePaoPao = true;
		qiDunSliderFullValue = 0;
	}
}
