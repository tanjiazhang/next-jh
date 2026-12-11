using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DG.Tweening;
using LitJson;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.UI;

public class ScreenShotFaceParam : MonoBehaviour
{
	public GameObject target;

	public Transform head_root;

	public List<Transform> faceNodes = new List<Transform>();

	public List<FACENODETYPE> faceNodesType = new List<FACENODETYPE>();

	public List<string> range = new List<string>();

	public List<string> hintName = new List<string>();

	public List<string> boneGroup = new List<string>();

	public List<float> faceParams = new List<float>();

	public List<Vector3> initPostions = new List<Vector3>();

	public List<Vector3> initScales = new List<Vector3>();

	public List<Vector3> initRatations = new List<Vector3>();

	public GameObject m_ThePlayer;

	public List<FaceDataByPlayerPrototype> dataPlayer;

	public List<FaceDataByPlayerPrototype> dataPlayer_DM;

	private List<List<int>> boneGroupInt = new List<List<int>>();

	public Material faceMat;

	public Material eyeMat;

	public Material bodyMat;

	public List<Material> hairMat = new List<Material>();

	public RectTransform cameraRoot;

	public Camera camera;

	private bool isMouseDown;

	private Vector2 downPos;

	private Vector2 startAngle;

	public float angleSpeed = 2f;

	public bool isEnterScroll;

	private float touchDistance;

	public CustomFaceInfo curFaceInfo;

	public CustomFaceInfo enterInfo;

	[SerializeField]
	private XOtherTool _SliderPrefab;

	[SerializeField]
	private XOtherTool _TitleBtnPrefab;

	[SerializeField]
	private RectTransform tf_TitleBtn;

	[SerializeField]
	private RectTransform[] tf_Slider;

	[SerializeField]
	private ScrollRect[] _Scrolls;

	[SerializeField]
	private string[] titleDes;

	[SerializeField]
	private TextMeshProUGUI txt_Title;

	public FaceSetView setView;

	[SerializeField]
	private GameObject OneRoot;

	[SerializeField]
	private GameObject TwoRoot;

	[SerializeField]
	private Color[] Colors;

	[SerializeField]
	private Sprite[] Sprites;

	[SerializeField]
	private Button btn_JieTu;

	[SerializeField]
	private float moveSpeed = 1f;

	[HideInInspector]
	public RenderTexture m_RenderTexture;

	public int lerpSpeed = 100;

	private float fill = 1f;

	public Vector3 cameraPos;

	public bool isDirtyData;

	public static GameObject xscVolume2;

	public static GameObject xscVolume;

	public static GameObject DesertVolume;

	[SerializeField]
	private GameObject[] newBtnList;

	private int createIndex;

	public List<XOtherTool> sliderList = new List<XOtherTool>();

	public int eyebrowIndex = -1;

	private PlayerEntity m_PlayerEntity
	{
		get
		{
			if (AppGame.Instance.m_ScreenShot)
			{
				return PlayerController.Instance.m_PlayerEntity;
			}
			return WorldManager.Instance.m_PlayerEntity;
		}
	}

	public FaceDataByPlayerPrototype GetFaceData()
	{
		int groupId = PlayerController.Instance.m_PlayerEntity.m_PlayerPrototype.groupId;
		if (AppGame.Instance.IsDangMoJiangHu)
		{
			return dataPlayer[groupId - 25];
		}
		return dataPlayer[groupId - 1];
	}

	public void Awake()
	{
	}

	public void OnInit()
	{
		m_ThePlayer = PlayerController.Instance.gameObject;
		if (xscVolume2 == null)
		{
			xscVolume2 = GameObject.Find("xsc Volume 2");
		}
		if (xscVolume == null)
		{
			xscVolume = GameObject.Find("xsc Volume");
		}
		if (DesertVolume == null)
		{
			DesertVolume = GameObject.Find("Desert Volume");
		}
		xscVolume2?.SetActive(value: true);
		xscVolume?.SetActive(value: false);
		DesertVolume?.SetActive(value: true);
		enterInfo = WorldManager.Instance.m_PlayerEntity.GetCurFaceInfo()?.Clone();
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("paramInit前");
		}
		Init();
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("paramTest前");
		}
		Test();
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("paramTest后");
		}
		PlayerController.Instance.transform.localEulerAngles = new Vector3(0f, 30f, 0f);
		fill = 0.5f;
		OnLerpPos();
	}

	public static Transform FindChildRecursive(Transform t, string name)
	{
		Transform transform = t.Find(name);
		if (transform != null)
		{
			return transform;
		}
		for (int i = 0; i < t.childCount; i++)
		{
			transform = FindChildRecursive(t.GetChild(i), name);
			if (transform != null)
			{
				return transform;
			}
		}
		return transform;
	}

	public void OnRevertEnterFace()
	{
		float num = 1f / setView.transform.localScale.x;
		FaceDataByPlayerPrototype faceData = GetFaceData();
		for (int i = 0; i < faceData.modelPos.Length; i++)
		{
			faceData.modelPos[i] *= num;
		}
		Init();
		if (enterInfo != null)
		{
			curFaceInfo = enterInfo;
			Save();
			RefreshFace();
		}
		fill = 0.5f;
		OnLerpPos();
	}

	public void Init()
	{
		cameraRoot.position = PlayerController.Instance.transform.position;
		camera.fieldOfView = GetFaceData().cameraFiledOfView[0];
		head_root = Tools.FindChildRecursive(m_ThePlayer.gameObject.transform, "head_root");
		target = m_ThePlayer;
		SkinnedMeshRenderer[] componentsInChildren = target.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (skinnedMeshRenderer.sharedMaterial.shader.name.Contains("PBR_Face"))
			{
				faceMat = skinnedMeshRenderer.sharedMaterial;
				break;
			}
		}
		componentsInChildren = target.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer2 in componentsInChildren)
		{
			if (skinnedMeshRenderer2.sharedMaterial.shader.name.Contains("PBR_Eye"))
			{
				eyeMat = skinnedMeshRenderer2.sharedMaterial;
				break;
			}
		}
		componentsInChildren = target.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer3 in componentsInChildren)
		{
			if (skinnedMeshRenderer3.sharedMaterial.shader.name.Contains("PBR_Skin"))
			{
				bodyMat = skinnedMeshRenderer3.sharedMaterial;
				break;
			}
		}
		hairMat.Clear();
		componentsInChildren = target.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer4 in componentsInChildren)
		{
			if (skinnedMeshRenderer4.sharedMaterial.shader.name.Contains("PBR_Hair") && skinnedMeshRenderer4.sharedMaterial.name.Contains("hair"))
			{
				hairMat.Add(skinnedMeshRenderer4.material);
			}
		}
		FaceParamCollection asset = ResourceManager.Instance.GetAsset<FaceParamCollection>("MyAssets/myasset", "Assets/MyAssets", "FaceParamCollection");
		if (asset != null && head_root != null)
		{
			faceNodes.Clear();
			for (int j = 0; j < asset.faceNodes.Length; j++)
			{
				Transform item = FindChildRecursive(head_root, asset.faceNodes[j]);
				faceNodes.Add(item);
			}
			faceNodesType.Clear();
			faceNodesType = asset.faceNodesType.ToList();
			range.Clear();
			range = asset.range.ToList();
			hintName = asset.hintName.ToList();
			boneGroup.Clear();
			boneGroup = asset.boneGroup.ToList();
		}
		faceParams.Clear();
		if (PlayerController.Instance != null)
		{
			initPostions = PlayerController.Instance.initPostions;
			initScales = PlayerController.Instance.initScales;
			initRatations = PlayerController.Instance.initRatations;
		}
		else
		{
			for (int k = 0; k < faceNodes.Count; k++)
			{
				faceParams.Add(0f);
				initPostions.Add(faceNodes[k].localPosition);
				initScales.Add(faceNodes[k].localScale);
				initRatations.Add(faceNodes[k].localEulerAngles);
			}
		}
		if (PlayerController.Instance != null)
		{
			for (int l = 0; l < faceNodes.Count; l++)
			{
				faceParams.Add(PlayerController.Instance.faceParams[l]);
			}
		}
		for (int m = 0; m < boneGroup.Count; m++)
		{
			boneGroupInt.Add(String2IntList(boneGroup[m]));
		}
		if (m_PlayerEntity.GetCurFaceInfo() == null)
		{
			if (m_PlayerEntity.GetBaseFaceInfo() == null)
			{
				return;
			}
			curFaceInfo = m_PlayerEntity.GetBaseFaceInfo().Clone();
			Save();
			RefreshFace();
		}
		else
		{
			curFaceInfo = m_PlayerEntity.GetCurFaceInfo();
			Save();
			RefreshFace();
		}
		titleDes = LocalStringArray.faceTitleDes;
		hintName = LocalStringArray.faceSubTitleDes;
	}

	public static List<int> String2IntList(string src)
	{
		List<int> list = new List<int>();
		string[] array = src.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			int result = 0;
			if (int.TryParse(array[i], out result))
			{
				list.Add(result);
			}
		}
		return list;
	}

	public void UpdateKeyboard()
	{
		if (Input.GetKey(KeyCode.A))
		{
			Vector3 localEulerAngles = target.transform.localEulerAngles;
			localEulerAngles.y += 1f;
			target.transform.localEulerAngles = localEulerAngles;
		}
		if (Input.GetKey(KeyCode.D))
		{
			Vector3 localEulerAngles2 = target.transform.localEulerAngles;
			localEulerAngles2.y -= 1f;
			target.transform.localEulerAngles = localEulerAngles2;
		}
		if (WorldManager.Instance.useMouse)
		{
			if (Input.GetMouseButtonDown(1))
			{
				startAngle = target.transform.localEulerAngles;
				downPos = Input.mousePosition;
				isMouseDown = true;
			}
			if (Input.GetMouseButtonUp(1))
			{
				isMouseDown = false;
				downPos = Vector2.zero;
			}
			if (isMouseDown)
			{
				float num = downPos.x - Input.mousePosition.x;
				target.transform.localEulerAngles = startAngle + new Vector2(0f, num * moveSpeed);
			}
		}
		AppGame.ScreenPointToLocalPointInRectangle(setView.scrollRect, Input.mousePosition, out var localPoint);
		isEnterScroll = setView.scrollRect.rect.Contains(localPoint);
		float y = Input.mouseScrollDelta.y;
		if (y != 0f && !isEnterScroll)
		{
			fill += y / (float)lerpSpeed;
			fill = Math.Clamp(fill, 0f, 1f);
			OnLerpPos();
		}
	}

	public void MouseMove(Vector3 delta)
	{
	}

	private void OnLerpPos()
	{
		FaceDataByPlayerPrototype faceData = GetFaceData();
		camera.transform.DOLocalMove(Vector3.Lerp(faceData.modelPos[0], faceData.modelPos[1], fill), moveSpeed);
		camera.transform.DOLocalRotate(Vector3.Lerp(faceData.modelRotationPos[0], faceData.modelRotationPos[1], fill), moveSpeed);
	}

	private void Update()
	{
		if (!(ShangChengViewNew.Instance != null))
		{
			UpdateKeyboard();
			if (faceNodes.Count == 0 || faceNodes[0] == null)
			{
				Init();
			}
			else
			{
				UpdateFaceNodes();
			}
		}
	}

	private void UpdateFaceNodes(bool revert = false)
	{
		for (int i = 0; i < faceNodes.Count; i++)
		{
			Vector3 vector = initPostions[i];
			Vector3 vector2 = initScales[i];
			Vector3 vector3 = initRatations[i];
			if (faceParams[i] != 0f || revert)
			{
				if (faceNodesType[i] == FACENODETYPE.X)
				{
					vector.x += faceParams[i];
					faceNodes[i].localPosition = new Vector3(vector.x, faceNodes[i].localPosition.y, faceNodes[i].localPosition.z);
				}
				else if (faceNodesType[i] == FACENODETYPE.Y)
				{
					vector.y += faceParams[i];
					faceNodes[i].localPosition = new Vector3(faceNodes[i].localPosition.x, vector.y, faceNodes[i].localPosition.z);
				}
				else if (faceNodesType[i] == FACENODETYPE.Z)
				{
					vector.z += faceParams[i];
					faceNodes[i].localPosition = new Vector3(faceNodes[i].localPosition.x, faceNodes[i].localPosition.y, vector.z);
				}
				else if (faceNodesType[i] == FACENODETYPE.SCALE_X)
				{
					vector2.x += faceParams[i];
					faceNodes[i].localScale = new Vector3(vector2.x, faceNodes[i].localScale.y, faceNodes[i].localScale.z);
				}
				else if (faceNodesType[i] == FACENODETYPE.SCALE_Y)
				{
					vector2.y += faceParams[i];
					faceNodes[i].localScale = new Vector3(faceNodes[i].localScale.x, vector2.y, faceNodes[i].localScale.z);
				}
				else if (faceNodesType[i] == FACENODETYPE.SCALE_Z)
				{
					vector2.z += faceParams[i];
					faceNodes[i].localScale = new Vector3(faceNodes[i].localScale.x, faceNodes[i].localScale.y, vector2.z);
				}
				else if (faceNodesType[i] == FACENODETYPE.ROTATE_X)
				{
					vector3.x += faceParams[i];
					faceNodes[i].localEulerAngles = new Vector3(vector3.x, faceNodes[i].localEulerAngles.y, faceNodes[i].localEulerAngles.z);
				}
				else if (faceNodesType[i] == FACENODETYPE.ROTATE_Y)
				{
					vector3.y += faceParams[i];
					faceNodes[i].localEulerAngles = new Vector3(faceNodes[i].localEulerAngles.x, vector3.y, faceNodes[i].localEulerAngles.z);
				}
				else if (faceNodesType[i] == FACENODETYPE.ROTATE_Z)
				{
					vector3.z += faceParams[i];
					faceNodes[i].localEulerAngles = new Vector3(faceNodes[i].localEulerAngles.x, faceNodes[i].localEulerAngles.y, vector3.z);
				}
			}
		}
	}

	public void OnIndexChange(int index, float faceValue)
	{
		foreach (List<int> item in boneGroupInt)
		{
			if (!item.Contains(index))
			{
				continue;
			}
			string[] array = range[index].Split("_");
			if (array.Length != 2 || !float.TryParse(array[0], out var result) || !float.TryParse(array[1], out var result2))
			{
				continue;
			}
			float value = (faceValue - result) * 100f / (result2 - result);
			value = Mathf.Clamp(value, 0f, 100f);
			foreach (int item2 in item)
			{
				string[] array2 = range[item2].Split("_");
				if (array2.Length == 2 && float.TryParse(array2[0], out var result3) && float.TryParse(array2[1], out var result4))
				{
					faceParams[item2] = result3 + (result4 - result3) * value / 100f;
				}
			}
		}
	}

	public static string GetSavePath()
	{
		return Application.dataPath + "/Save/";
	}

	public void ReturnMainView()
	{
		xscVolume2?.SetActive(value: true);
		xscVolume?.SetActive(value: false);
		DesertVolume?.SetActive(value: true);
		fill = 0.5f;
		OnLerpPos();
		camera.fieldOfView = GetFaceData().cameraFiledOfView[0];
	}

	public void EnterTwoView(int index)
	{
		setView.EnterTwoView();
		xscVolume2?.SetActive(value: false);
		xscVolume?.SetActive(value: false);
		DesertVolume?.SetActive(value: false);
		OneRoot.SetActive(value: false);
		TwoRoot.SetActivate(active: true);
		HideAllScroll();
		_Scrolls[index].gameObject.SetActivate(active: true);
		txt_Title.SetLocalText(titleDes[index]);
		fill = 1f;
		OnLerpPos();
		camera.fieldOfView = GetFaceData().cameraFiledOfView[1];
	}

	private void CreateResource()
	{
		if (!(m_RenderTexture != null) || m_RenderTexture.width != Screen.width || m_RenderTexture.height != Screen.height)
		{
			DestroyResource();
			m_RenderTexture = new RenderTexture(Screen.width, Screen.height, GraphicsFormat.R8G8B8A8_SRGB, GraphicsFormat.D24_UNorm);
			m_RenderTexture.name = "FaceParamRT";
			if (Debuger.EnableLog)
			{
				Debuger.Log("Screen Size " + Screen.width + " " + Screen.height);
			}
			m_RenderTexture.antiAliasing = 1;
			m_RenderTexture.filterMode = FilterMode.Bilinear;
			m_RenderTexture.Create();
			camera.targetTexture = m_RenderTexture;
			camera.clearFlags = CameraClearFlags.Color;
		}
	}

	private void DestroyResource()
	{
		if (m_RenderTexture != null)
		{
			m_RenderTexture.Release();
			m_RenderTexture = null;
		}
	}

	public void Show()
	{
		CreateResource();
		RefreshFace();
		ReturnMainView();
		camera.SetActivate(active: true);
	}

	public void Hide()
	{
		DestroyResource();
		camera.SetActivate(active: false);
	}

	public void Close()
	{
	}

	private void HideAllScroll()
	{
		for (int i = 0; i < _Scrolls.Length; i++)
		{
			_Scrolls[i].gameObject.SetActivate(active: false);
		}
	}

	private void HideAllPrefab()
	{
		_SliderPrefab.gameObject.SetActivate(active: false);
		_TitleBtnPrefab.gameObject.SetActivate(active: false);
	}

	private void InitTitleBtn()
	{
		CreateTitle(titleDes.Length - 1);
		for (int i = 0; i < titleDes.Length - 1; i++)
		{
			CreateTitle(i);
		}
	}

	private void CreateTitle(int i)
	{
		GameObject go = newBtnList[i];
		go.SetActivate(active: true);
		XOtherTool data = go.GetComponent<XOtherTool>();
		data.index = i;
		data._Text.SetLocalText(titleDes[i]);
		data._button.onClick.AddListener(delegate
		{
			data._Text.color = Colors[0];
			data._button.image.sprite = Sprites[0];
			EnterTwoView(data.index);
		});
		PointerInOutClickComponnet orAddComponent = go.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = delegate
		{
			OnShowTip(go);
		};
		orAddComponent.On_MouseOut = delegate
		{
			OnHideTip(go);
		};
	}

	private void OnShowTip(GameObject obj)
	{
		if (!(obj == null))
		{
			XOtherTool component = obj.transform.GetComponent<XOtherTool>();
			component._Text.color = Colors[1];
			component._button.image.sprite = Sprites[1];
		}
	}

	private void OnHideTip(GameObject obj)
	{
		if (!(obj == null))
		{
			XOtherTool component = obj.transform.GetComponent<XOtherTool>();
			component._Text.color = Colors[0];
			component._button.image.sprite = Sprites[0];
		}
	}

	private void InitSliderPrefab(string title, float value, float min, float max, int id)
	{
		int index = GetIndex(id);
		int num = ((id >= 0) ? index : (tf_Slider.Length - 1));
		GameObject gameObject = UnityEngine.Object.Instantiate(_SliderPrefab.gameObject, tf_Slider[num]);
		gameObject.SetActivate(active: true);
		XOtherTool data = gameObject.GetComponent<XOtherTool>();
		data.index = id;
		data._Text.SetLocalText(title);
		bool flag = min > max;
		data._Slider.minValue = (flag ? max : min);
		data._Slider.maxValue = (flag ? min : max);
		float num2 = data._Slider.maxValue - data._Slider.minValue;
		data._Slider.normalizedValue = (value - data._Slider.minValue) / num2;
		switch (id)
		{
		case -1:
			data._TextOther.SetLocalText(value.ToString("0"));
			data._Slider.wholeNumbers = true;
			data._Slider.onValueChanged.AddListener(delegate(float num3)
			{
				data._TextOther.SetLocalText(num3.ToString("0"));
				curFaceInfo.eyelid = (int)num3;
				SetFaceTexture("_EyelidMap", "MakeUp/man_Eyelid/" + curFaceInfo.eyelid + "_man_man_Eyelid");
			});
			return;
		case -2:
			data._TextOther.SetLocalText(value.ToString(" 0"));
			data._Slider.wholeNumbers = true;
			data._Slider.onValueChanged.AddListener(delegate(float num3)
			{
				data._TextOther.SetLocalText(num3.ToString("0"));
				curFaceInfo.eyebrow = (int)num3;
				SetFaceTexture("_EyebrowMask", "MakeUp/woman_Eyebrow/" + curFaceInfo.eyebrow + "_woman_Eyebrow");
			});
			return;
		case -3:
			data._TextOther.SetLocalText(value.ToString("0"));
			data._Slider.wholeNumbers = true;
			data._Slider.onValueChanged.AddListener(delegate(float num3)
			{
				data._TextOther.SetLocalText(num3.ToString("0"));
				curFaceInfo.eyeliner = (int)num3;
				SetFaceTexture("_EyelinerMask", "MakeUp/woman_Eyeliner/" + curFaceInfo.eyeliner + "_woman_Eyeliner");
			});
			return;
		case -4:
			data._TextOther.SetLocalText(value.ToString("0"));
			data._Slider.wholeNumbers = true;
			data._Slider.onValueChanged.AddListener(delegate(float num3)
			{
				data._TextOther.SetLocalText(num3.ToString("0"));
				curFaceInfo.lips = (int)num3;
				SetFaceTexture("_LipsMask", "MakeUp/man_lips/" + curFaceInfo.lips + "_man_Lips");
			});
			return;
		case -5:
			data._TextOther.SetLocalText(value.ToString("0.00"));
			data._Slider.onValueChanged.AddListener(delegate(float color_R)
			{
				data._TextOther.SetLocalText(color_R.ToString("0.00"));
				curFaceInfo.color_R = color_R;
				SetColor();
			});
			return;
		case -6:
			data._TextOther.SetLocalText(value.ToString("0.00"));
			data._Slider.onValueChanged.AddListener(delegate(float color_G)
			{
				data._TextOther.SetLocalText(color_G.ToString("0.00"));
				curFaceInfo.color_G = color_G;
				SetColor();
			});
			return;
		case -7:
			data._TextOther.SetLocalText(value.ToString("0.00"));
			data._Slider.onValueChanged.AddListener(delegate(float color_B)
			{
				data._TextOther.SetLocalText(color_B.ToString("0.00"));
				curFaceInfo.color_B = color_B;
				SetColor();
			});
			return;
		}
		sliderList.Add(data);
		data._TextOther.SetLocalText(value.ToString("0.000"));
		data._Slider.onValueChanged.AddListener(delegate(float num3)
		{
			data._TextOther.SetLocalText(num3.ToString("0.000"));
			OnIndexChange(data.index, num3);
			if (faceParams[data.index] != num3)
			{
				isDirtyData = true;
			}
			faceParams[data.index] = num3;
		});
	}

	private void SetColor()
	{
		faceMat.SetColor("_EyebrowBottomColor", new Color(curFaceInfo.color_R, curFaceInfo.color_G, curFaceInfo.color_B));
	}

	public void SetFaceColor(string title, Color color)
	{
		faceMat.SetColor(title, color);
	}

	public void SetBodyColor(string title, Color color)
	{
		if (bodyMat != null)
		{
			bodyMat.SetColor(title, color);
		}
	}

	public void SetEyeTexture(string title, string texturePath)
	{
		GoPrefabAssetObjectRef objRef = null;
		PlayerController.ReplaceTexture(eyeMat, title, texturePath, objRef);
	}

	public void SetFaceTexture(string title, string texturePath)
	{
		GoPrefabAssetObjectRef objRef = null;
		PlayerController.ReplaceTexture(faceMat, title, texturePath, objRef);
	}

	public void SetFaceVector3(string title, Vector3 value)
	{
		faceMat.SetVector(title, value);
	}

	public void SetFaceVector2(string title, Vector2 value)
	{
		faceMat.SetVector(title, value);
	}

	public void SetFaceFloat(string title, float value)
	{
		faceMat.SetFloat(title, value);
	}

	public void SetBodyFloat(string title, float value)
	{
		if (bodyMat != null)
		{
			bodyMat.SetFloat(title, value);
		}
	}

	public void SetEyeFloat(string title, float value)
	{
		eyeMat.SetFloat(title, value);
	}

	public void SetFaceVector4(string title, Vector4 value)
	{
		faceMat.SetVector(title, value);
	}

	public void SetFaceByType(FaceType faceType, string title, float value = 0f, string path = "", Color color = default(Color), int index = 0)
	{
		FaceDataByPlayerPrototype faceData = GetFaceData();
		string text = "";
		if (m_PlayerEntity.m_PlayerPrototype.sex == 4)
		{
			text = "man";
		}
		else if (m_PlayerEntity.m_PlayerPrototype.sex == 8)
		{
			text = "woman";
		}
		switch (faceType)
		{
		case FaceType.眉毛_类型:
		{
			curFaceInfo.Eye_Brow = index + 1;
			string title10 = "_EyebrowSizeBias";
			Vector4 value11 = faceData.EyebrowSizeBias[index];
			curFaceInfo.EyebrowSizeBias_X = value11.x;
			curFaceInfo.EyebrowSizeBias_Y = value11.y;
			curFaceInfo.EyebrowSizeBias_Z = value11.z;
			curFaceInfo.EyebrowSizeBias_W = value11.w;
			SetFaceVector4(title10, value11);
			string title11 = "_EyebrowScaleRotator";
			Vector3 value12 = faceData.EyebrowScaleRotator[index];
			curFaceInfo.EyebrowScaleRotator_X = value12.x;
			curFaceInfo.EyebrowScaleRotator_Y = value12.y;
			curFaceInfo.EyebrowScaleRotator_Z = value12.z;
			SetFaceVector3(title11, value12);
			SetFaceTexture(title, path);
			break;
		}
		case FaceType.眉毛_颜色:
		{
			eyebrowIndex = index;
			curFaceInfo.color_R = color.r;
			curFaceInfo.color_G = color.g;
			curFaceInfo.color_B = color.b;
			SetFaceColor(title, color);
			Vector2 value13 = faceMat.GetVector("_EyebrowColorLevel");
			if (m_PlayerEntity.m_PlayerPrototype.sex == 4 && eyebrowIndex == 3)
			{
				if (value13.x == 1f)
				{
					value13.x = value13.y;
					value13.y = 0f;
				}
			}
			else
			{
				if (value13.x != 1f)
				{
					value13.y = value13.x;
					value13.x = 1f;
				}
				if (m_PlayerEntity.m_PlayerPrototype.sex == 4 && curFaceInfo.Face == 10)
				{
					value13.x = 2f;
					value13.y = 1.5f;
				}
			}
			curFaceInfo.EyebrowColorLevel_X = value13.x;
			curFaceInfo.EyebrowColorLevel_Y = value13.y;
			SetFaceVector2("_EyebrowColorLevel", value13);
			break;
		}
		case FaceType.眉毛_浓淡:
		{
			curFaceInfo.EyelidTopColorTint_W = value;
			Vector4 vector2 = faceMat.GetVector(title);
			vector2.w = value;
			SetFaceVector4(title, vector2);
			break;
		}
		case FaceType.眉毛_浓密:
		{
			Vector2 value2 = faceMat.GetVector(title);
			if (m_PlayerEntity.m_PlayerPrototype.sex == 4 && eyebrowIndex == 3)
			{
				curFaceInfo.EyebrowColorLevel_X = value;
				curFaceInfo.EyebrowColorLevel_Y = 0f;
			}
			else
			{
				curFaceInfo.EyebrowColorLevel_X = 1f;
				curFaceInfo.EyebrowColorLevel_Y = value;
			}
			value2.x = curFaceInfo.EyebrowColorLevel_X;
			value2.y = curFaceInfo.EyebrowColorLevel_Y;
			SetFaceVector2(title, value2);
			break;
		}
		case FaceType.眼睛_瞳孔类型:
			curFaceInfo.Eye_lris = index + 1;
			SetEyeTexture(title, path);
			break;
		case FaceType.眼睛_眼球:
			curFaceInfo.IrisUVRadius = value;
			SetEyeFloat(title, curFaceInfo.IrisUVRadius);
			break;
		case FaceType.眼睛_眼白:
			SetEyeFloat(title, value);
			break;
		case FaceType.眼睛_瞳孔大小:
			curFaceInfo.PupilScale = value;
			SetEyeFloat(title, curFaceInfo.PupilScale);
			break;
		case FaceType.眼睛_瞳孔亮度:
			curFaceInfo.IrisBrightness = value;
			SetEyeFloat(title, curFaceInfo.IrisBrightness);
			break;
		case FaceType.眼睛_眼线:
		{
			int num4 = 0;
			num4 = 1;
			Vector4 value16 = new Vector4(0f, 0f, 0f, num4);
			SetFaceVector4("_EyelinerColorTint", value16);
			curFaceInfo.Eyeliner = index + 1;
			string title14 = "_EyelinerSizeBias";
			Vector4 value17 = faceData.yanXianList[index];
			curFaceInfo.EyelinerSizeBias_X = value17.x;
			curFaceInfo.EyelinerSizeBias_Y = value17.y;
			curFaceInfo.EyelinerSizeBias_Z = value17.z;
			curFaceInfo.EyelinerSizeBias_W = value17.w;
			SetFaceVector4(title14, value17);
			SetFaceTexture(title, path);
			break;
		}
		case FaceType.眼睛_眼影:
		{
			curFaceInfo.Eyeshadow = index + 1;
			string title12 = "_EyeshadowSizeBias";
			Vector4 value14 = faceData.yanYingList[index];
			curFaceInfo.EyeshadowSizeBias_X = value14.x;
			curFaceInfo.EyeshadowSizeBias_Y = value14.y;
			curFaceInfo.EyeshadowSizeBias_Z = value14.z;
			curFaceInfo.EyeshadowSizeBias_W = value14.w;
			SetFaceVector4(title12, value14);
			string title13 = "_EyeshadowColorTint";
			Vector4 value15 = faceData.yanYing2List[index];
			curFaceInfo.EyeshadowColorTint_X = value15.x;
			curFaceInfo.EyeshadowColorTint_Y = value15.y;
			curFaceInfo.EyeshadowColorTint_Z = value15.z;
			curFaceInfo.EyeshadowColorTint_W = value15.w;
			SetFaceVector4(title13, value15);
			SetFaceTexture(title, path);
			break;
		}
		case FaceType.嘴唇_唇色:
		{
			curFaceInfo.Lips = index + 1;
			string title8 = "_LipsSizeBias";
			Vector4 value9 = faceData.chunseList[index];
			curFaceInfo.LipsSizeBias_X = value9.x;
			curFaceInfo.LipsSizeBias_Y = value9.y;
			curFaceInfo.LipsSizeBias_Z = value9.z;
			curFaceInfo.LipsSizeBias_W = value9.w;
			SetFaceVector4(title8, value9);
			string title9 = "_LipsColorTint";
			Vector4 vector = faceData.chunse2List[index];
			curFaceInfo.LipsColorTint_X = vector.x;
			curFaceInfo.LipsColorTint_Y = ((vector.y < 0f) ? 0f : vector.y);
			curFaceInfo.LipsColorTint_Z = vector.z;
			curFaceInfo.LipsColorTint_W = vector.w;
			Vector4 value10 = new Vector4(curFaceInfo.LipsColorTint_X, curFaceInfo.LipsColorTint_Y, curFaceInfo.LipsColorTint_Z, curFaceInfo.LipsColorTint_W);
			SetFaceVector4(title9, value10);
			SetFaceTexture(title, path);
			break;
		}
		case FaceType.脸部_纹身:
		{
			CustomFaceInfo baseFaceInfo = WorldManager.Instance.m_PlayerEntity.GetBaseFaceInfo();
			if (m_PlayerEntity.m_PlayerPrototype.sex == 4)
			{
				if (index == 0)
				{
					if (baseFaceInfo.Face == 8)
					{
						curFaceInfo.Face = 8;
					}
					else if (baseFaceInfo.Face == 10)
					{
						curFaceInfo.Face = 11;
					}
				}
				else if (baseFaceInfo.Face == 8)
				{
					curFaceInfo.Face = 9;
				}
				else if (baseFaceInfo.Face == 10)
				{
					curFaceInfo.Face = 10;
				}
				curFaceInfo.TattooMap = ((index == 0) ? 1 : index);
				string title2 = "_TattooScaleRotator";
				Vector3 value3 = faceData.wenshenList[index];
				curFaceInfo.TattooScaleRotator_X = value3.x;
				curFaceInfo.TattooScaleRotator_Y = value3.y;
				curFaceInfo.TattooScaleRotator_Z = value3.z;
				SetFaceVector3(title2, value3);
				string title3 = "_TattooSizeBias";
				Vector4 value4 = faceData.wenshen2List[index];
				curFaceInfo.TattooSizeBias_X = value4.x;
				curFaceInfo.TattooSizeBias_Y = value4.y;
				curFaceInfo.TattooSizeBias_Z = value4.z;
				curFaceInfo.TattooSizeBias_W = value4.w;
				SetFaceVector4(title3, value4);
				string title4 = "_TattooColorTint";
				Vector4 value5 = faceData.wenshen3List[index];
				curFaceInfo.TattooColorTint_X = value5.x;
				curFaceInfo.TattooColorTint_Y = value5.y;
				curFaceInfo.TattooColorTint_Z = value5.z;
				curFaceInfo.TattooColorTint_W = value5.w;
				SetFaceVector4(title4, value5);
				int num3 = ((index == 0) ? 1 : index);
				string texturePath = $"MakeUp/{text}_Tattoo/{num3}_{text}_Tattoo";
				SetFaceTexture("_TattooMap", texturePath);
				path = $"MakeUp/{text}_Tattoo/{curFaceInfo.Face}_{text}_Tattoo";
				SetFaceTexture(title, path);
			}
			else
			{
				curFaceInfo.TattooMap = index + 1;
				string title5 = "_TattooScaleRotator";
				Vector3 value6 = faceData.wenshenList[index];
				curFaceInfo.TattooScaleRotator_X = value6.x;
				curFaceInfo.TattooScaleRotator_Y = value6.y;
				curFaceInfo.TattooScaleRotator_Z = value6.z;
				SetFaceVector3(title5, value6);
				string title6 = "_TattooSizeBias";
				Vector4 value7 = faceData.wenshen2List[index];
				curFaceInfo.TattooSizeBias_X = value7.x;
				curFaceInfo.TattooSizeBias_Y = value7.y;
				curFaceInfo.TattooSizeBias_Z = value7.z;
				curFaceInfo.TattooSizeBias_W = value7.w;
				SetFaceVector4(title6, value7);
				string title7 = "_TattooColorTint";
				Vector4 value8 = faceData.wenshen3List[index];
				curFaceInfo.TattooColorTint_X = value8.x;
				curFaceInfo.TattooColorTint_Y = value8.y;
				curFaceInfo.TattooColorTint_Z = value8.z;
				curFaceInfo.TattooColorTint_W = value8.w;
				SetFaceVector4(title7, value8);
				string texturePath2 = $"MakeUp/{text}_Tattoo/{curFaceInfo.TattooMap}_{text}_Tattoo";
				SetFaceTexture("_TattooMap", texturePath2);
			}
			break;
		}
		case FaceType.皮肤_肤色:
			curFaceInfo.MainColor_R = color.r;
			curFaceInfo.MainColor_G = color.g;
			curFaceInfo.MainColor_B = color.b;
			SetFaceColor(title, color);
			SetBodyColor(title, color);
			break;
		case FaceType.皮肤_光泽:
			curFaceInfo.LobeMix = value;
			SetFaceFloat(title, value);
			SetBodyFloat(title, value);
			break;
		case FaceType.头发_颜色:
		{
			curFaceInfo.hairColor = index;
			path = $"MakeUp/zhujue_hair/{curFaceInfo.hairColor}_hair";
			hairMat.Clear();
			SkinnedMeshRenderer[] componentsInChildren = target.GetComponentsInChildren<SkinnedMeshRenderer>();
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
			{
				if (skinnedMeshRenderer.sharedMaterial.shader.name.Contains("PBR_Hair") && skinnedMeshRenderer.sharedMaterial.name.Contains("hair"))
				{
					hairMat.Add(skinnedMeshRenderer.material);
				}
			}
			PlayerController.Instance.m_MeshComponent.GetHairAssetName();
			GoPrefabAssetObjectRef objRef = null;
			for (int num2 = 0; num2 < hairMat.Count; num2++)
			{
				PlayerController.ReplaceTexture(hairMat[num2], "_BaseTex", path, objRef);
			}
			break;
		}
		case FaceType.头发_发型:
			curFaceInfo.hairId = index + 1;
			PlayerController.Instance.m_MeshComponent.LoadHairByPlayer(curFaceInfo.hairId);
			AppGame.Instance.WaitFrameDo(1, delegate
			{
				path = $"MakeUp/zhujue_hair/{curFaceInfo.hairColor}_hair";
				hairMat.Clear();
				SkinnedMeshRenderer[] componentsInChildren2 = target.GetComponentsInChildren<SkinnedMeshRenderer>();
				foreach (SkinnedMeshRenderer skinnedMeshRenderer2 in componentsInChildren2)
				{
					if (skinnedMeshRenderer2.sharedMaterial.shader.name.Contains("PBR_Hair") && skinnedMeshRenderer2.sharedMaterial.name.Contains("hair"))
					{
						hairMat.Add(skinnedMeshRenderer2.material);
					}
				}
				PlayerController.Instance.m_MeshComponent.GetHairAssetName();
				GoPrefabAssetObjectRef objRef2 = null;
				for (int j = 0; j < hairMat.Count; j++)
				{
					PlayerController.ReplaceTexture(hairMat[j], "_BaseTex", path, objRef2);
				}
			});
			break;
		}
		Save();
	}

	private int GetIndex(int id)
	{
		int result = 0;
		if (id <= 21)
		{
			result = 0;
		}
		else if (id <= 40)
		{
			result = 1;
		}
		else if (id <= 44)
		{
			result = 2;
		}
		else if (id <= 88)
		{
			result = 3;
		}
		else if (id <= 160)
		{
			result = 4;
		}
		else if (id <= 180)
		{
			result = 5;
		}
		else if (id <= 208)
		{
			result = 6;
		}
		else if (id <= 244)
		{
			result = 7;
		}
		else if (id <= 280)
		{
			result = 8;
		}
		else if (id <= 302)
		{
			result = 9;
		}
		else if (id <= 314)
		{
			result = 10;
		}
		return result;
	}

	private void JieTu()
	{
		string savePath = GetSavePath();
		if (!Directory.Exists(savePath))
		{
			Directory.CreateDirectory(savePath);
		}
		string text = Guid.NewGuid().ToString();
		ScreenCapture.CaptureScreenshot(savePath + text + ".png");
		JsonData jsonData = new JsonData();
		for (int i = 0; i < faceNodes.Count; i++)
		{
			string text2 = faceNodes[i].name.ToString();
			text2 = text2 + "|" + (int)faceNodesType[i];
			jsonData[text2] = faceParams[i];
		}
		jsonData["eyelid"] = curFaceInfo.eyelid;
		jsonData["eyebrow"] = curFaceInfo.eyebrow;
		jsonData["eyeliner"] = curFaceInfo.eyeliner;
		jsonData["lips"] = curFaceInfo.lips;
		using FileStream fileStream = new FileStream(savePath + text + ".txt", FileMode.Create);
		if (fileStream != null)
		{
			BinaryWriter binaryWriter = new BinaryWriter(fileStream);
			string value = jsonData.ToJson();
			binaryWriter.Write(value);
			binaryWriter.Close();
		}
		fileStream.Close();
	}

	public void SaveJson()
	{
		string savePath = GetSavePath();
		if (!Directory.Exists(savePath))
		{
			Directory.CreateDirectory(savePath);
		}
		JsonData jsonData = new JsonData();
		CustomFaceInfo customFaceInfo = m_PlayerEntity.GetCurFaceInfo().Clone();
		customFaceInfo.faceNodes.Clear();
		for (int i = 0; i < faceNodes.Count; i++)
		{
			if (faceNodes[i] == null)
			{
				return;
			}
			CustomFaceNode customFaceNode = new CustomFaceNode();
			customFaceNode.faceNodeName = faceNodes[i].name.ToString();
			customFaceNode.faceNodeType = faceNodesType[i];
			customFaceNode.faceParam = faceParams[i];
			customFaceInfo.faceNodes.Add(customFaceNode);
		}
		JsonWriterWrap jsonWriterWrap = new JsonWriterWrap();
		jsonWriterWrap.jsonData = jsonData;
		customFaceInfo.Save(jsonWriterWrap);
		using FileStream fileStream = new FileStream(savePath + "PlayerCustomFaceInfo.txt", FileMode.Create);
		if (fileStream != null)
		{
			BinaryWriter binaryWriter = new BinaryWriter(fileStream);
			string value = jsonData.ToJson();
			binaryWriter.Write(value);
			binaryWriter.Close();
		}
		fileStream.Close();
	}

	public void Save()
	{
		isDirtyData = false;
		m_PlayerEntity.SetCurFaceInfo(curFaceInfo.Clone());
		m_PlayerEntity.GetCurFaceInfo().faceNodes.Clear();
		if (faceNodes == null || faceNodes.Count == 0 || faceNodes[0] == null)
		{
			Init();
		}
		for (int i = 0; i < faceNodes.Count && !(faceNodes[i] == null); i++)
		{
			CustomFaceNode customFaceNode = new CustomFaceNode();
			customFaceNode.faceNodeName = faceNodes[i].name.ToString();
			customFaceNode.faceNodeType = faceNodesType[i];
			customFaceNode.faceParam = faceParams[i];
			m_PlayerEntity.GetCurFaceInfo().faceNodes.Add(customFaceNode);
		}
	}

	public void RefreshFace()
	{
		_ = PlayerController.Instance.m_PlayerEntity.m_PlayerPrototype.groupId;
		string text = "";
		if (m_PlayerEntity.m_PlayerPrototype.sex == 4)
		{
			text = "man";
		}
		else if (m_PlayerEntity.m_PlayerPrototype.sex == 8)
		{
			text = "woman";
		}
		PlayerController.Instance.m_MeshComponent.LoadHairByPlayer(curFaceInfo.hairId);
		SetFaceTexture("_EyebrowMask", $"MakeUp/{text}_Eyebrow/{curFaceInfo.Eye_Brow}_{text}_Eyebrow");
		faceMat.SetVector("_EyebrowSizeBias", new Vector4(curFaceInfo.EyebrowSizeBias_X, curFaceInfo.EyebrowSizeBias_Y, curFaceInfo.EyebrowSizeBias_Z, curFaceInfo.EyebrowSizeBias_W));
		faceMat.SetVector("_EyebrowScaleRotator", new Vector3(curFaceInfo.EyebrowScaleRotator_X, curFaceInfo.EyebrowScaleRotator_Y, curFaceInfo.EyebrowScaleRotator_Z));
		faceMat.SetVector("_EyelidTopColorTint", new Vector4(0f, 0f, 0f, curFaceInfo.EyelidTopColorTint_W));
		faceMat.SetVector("_EyebrowColorLevel", new Vector2(curFaceInfo.EyebrowColorLevel_X, curFaceInfo.EyebrowColorLevel_Y));
		faceMat.SetColor("_EyebrowBottomColor", new Color(curFaceInfo.color_R, curFaceInfo.color_G, curFaceInfo.color_B));
		SetEyeTexture("_IrisColor", $"MakeUp/Eye_lris/{curFaceInfo.Eye_lris}_Eye_lris");
		eyeMat.SetFloat("_IrisUVRadius", curFaceInfo.IrisUVRadius);
		eyeMat.SetFloat("_PupilScale", curFaceInfo.PupilScale);
		eyeMat.SetFloat("_IrisBrightness", curFaceInfo.IrisBrightness);
		SetFaceTexture("_EyelinerMask", $"MakeUp/{text}_Eyeliner/{curFaceInfo.Eyeliner}_{text}_Eyeliner");
		faceMat.SetVector("_EyelinerSizeBias", new Vector4(curFaceInfo.EyelinerSizeBias_X, curFaceInfo.EyelinerSizeBias_Y, curFaceInfo.EyelinerSizeBias_Z, curFaceInfo.EyelinerSizeBias_W));
		SetFaceTexture("_EyeshadowMap", $"MakeUp/{text}_Eyeshadow/{curFaceInfo.Eyeshadow}_{text}_Eyeshadow");
		faceMat.SetVector("_EyeshadowSizeBias", new Vector4(curFaceInfo.EyeshadowSizeBias_X, curFaceInfo.EyeshadowSizeBias_Y, curFaceInfo.EyeshadowSizeBias_Z, curFaceInfo.EyeshadowSizeBias_W));
		faceMat.SetVector("_EyeshadowColorTint", new Vector4(curFaceInfo.EyeshadowColorTint_X, curFaceInfo.EyeshadowColorTint_Y, curFaceInfo.EyeshadowColorTint_Z, curFaceInfo.EyeshadowColorTint_W));
		SetFaceTexture("_LipsMask", $"MakeUp/{text}_lips/{curFaceInfo.Lips}_{text}_Lips");
		faceMat.SetVector("_LipsSizeBias", new Vector4(curFaceInfo.LipsSizeBias_X, curFaceInfo.LipsSizeBias_Y, curFaceInfo.LipsSizeBias_Z, curFaceInfo.LipsSizeBias_W));
		faceMat.SetVector("_LipsColorTint", new Vector4(curFaceInfo.LipsColorTint_X, curFaceInfo.LipsColorTint_Y, curFaceInfo.LipsColorTint_Z, curFaceInfo.LipsColorTint_W));
		SetFaceTexture("_MainTex", $"MakeUp/{text}_Tattoo/{curFaceInfo.Face}_{text}_Tattoo");
		SetFaceTexture("_TattooMap", $"MakeUp/{text}_Tattoo/{curFaceInfo.TattooMap}_{text}_Tattoo");
		faceMat.SetVector("_TattooScaleRotator", new Vector3(curFaceInfo.TattooScaleRotator_X, curFaceInfo.TattooScaleRotator_Y, curFaceInfo.TattooScaleRotator_Z));
		faceMat.SetVector("_TattooSizeBias", new Vector4(curFaceInfo.TattooSizeBias_X, curFaceInfo.TattooSizeBias_Y, curFaceInfo.TattooSizeBias_Z, curFaceInfo.TattooSizeBias_W));
		faceMat.SetVector("_TattooColorTint", new Vector4(curFaceInfo.TattooColorTint_X, curFaceInfo.TattooColorTint_Y, curFaceInfo.TattooColorTint_Z, curFaceInfo.TattooColorTint_W));
		faceMat.SetColor("_MainColor", new Color(curFaceInfo.MainColor_R, curFaceInfo.MainColor_G, curFaceInfo.MainColor_B));
		faceMat.SetFloat("Vector1_7EF5CC46", curFaceInfo.LobeMix);
		if (bodyMat != null)
		{
			bodyMat.SetColor("_MainColor", new Color(curFaceInfo.MainColor_R, curFaceInfo.MainColor_G, curFaceInfo.MainColor_B));
			bodyMat.SetFloat("Vector1_7EF5CC46", curFaceInfo.LobeMix);
		}
		string texturePath = $"MakeUp/zhujue_hair/{curFaceInfo.hairColor}_hair";
		hairMat.Clear();
		SkinnedMeshRenderer[] componentsInChildren = target.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (skinnedMeshRenderer.sharedMaterial.shader.name.Contains("PBR_Hair") && skinnedMeshRenderer.sharedMaterial.name.Contains("hair"))
			{
				hairMat.Add(skinnedMeshRenderer.material);
			}
		}
		PlayerController.Instance.m_MeshComponent.GetHairAssetName();
		GoPrefabAssetObjectRef objRef = null;
		for (int j = 0; j < hairMat.Count; j++)
		{
			PlayerController.ReplaceTexture(hairMat[j], "_BaseTex", texturePath, objRef);
		}
	}

	public void RevertInfo()
	{
		curFaceInfo = PlayerController.Instance.m_PlayerEntity.GetBaseFaceInfo().Clone();
		curFaceInfo.faceNodes.Clear();
		for (int i = 0; i < faceParams.Count; i++)
		{
			faceParams[i] = 0f;
		}
		for (int j = 0; j < sliderList.Count; j++)
		{
			sliderList[j]._Slider.value = 0f;
		}
		UpdateFaceNodes(revert: true);
		RefreshFace();
		Save();
		MPEventArgs args = new MPEventArgs(MPETypes.FaceSetItemRefresh);
		MPEventManager.Instance.AddNewEvent(args);
	}

	private void Test()
	{
		_ = PlayerController.Instance.m_PlayerEntity.m_PlayerPrototype.groupId;
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("playerIndex后");
		}
		createIndex = 0;
		FaceDataByPlayerPrototype faceData = GetFaceData();
		for (int i = 0; i < faceData.faceSetItemList.Length; i++)
		{
			faceData.faceSetItemList[i].Init();
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("RefreshAllSetTitle前");
		}
		RefreshAllSetTitle();
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("RefreshAllSetTitle后");
		}
		btn_JieTu.onClick.AddListener(JieTu);
		TwoRoot.SetActivate(active: false);
		HideAllPrefab();
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("HideAllPrefab后");
		}
		InitTitleBtn();
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("InitTitleBtn后");
		}
		if (faceNodes.Count != faceNodesType.Count || faceNodesType.Count != range.Count)
		{
			return;
		}
		for (int j = 0; j < faceNodes.Count; j++)
		{
			string[] array = range[j].Split("_");
			if (array.Length == 2 && float.TryParse(array[0], out var result) && float.TryParse(array[1], out var result2))
			{
				string text = faceNodes[j].name + "_" + faceNodesType[j];
				if (j < hintName.Count)
				{
					text = hintName[j];
				}
				if (!text.Contains("（mirrored）"))
				{
					InitSliderPrefab(text, faceParams[j], result, result2, j);
				}
			}
		}
	}

	public void HideAllSetTitle()
	{
		FaceDataByPlayerPrototype faceData = GetFaceData();
		for (int i = 0; i < faceData.faceSetItemList.Length; i++)
		{
			faceData.faceSetItemList[i].Hide();
		}
	}

	public void RefreshAllSetTitle()
	{
		FaceDataByPlayerPrototype faceData = GetFaceData();
		for (int i = 0; i < faceData.faceSetItemList.Length; i++)
		{
			faceData.faceSetItemList[i].Show();
		}
		for (int j = 0; j < faceData.faceSetItemList.Length; j++)
		{
			faceData.faceSetItemList[j].Hide();
		}
	}
}
