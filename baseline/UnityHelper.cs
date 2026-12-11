using System;
using System.Collections.Generic;
using System.Diagnostics;
using SweetPotato;
using UnityEngine;

public class UnityHelper
{
	public enum DEVICE_LEVEL
	{
		DL_Very_Low,
		DL_Low,
		DL_Medium,
		DL_High,
		DL_Very_High
	}

	public static Color m_colorHui = new Color(14f / 51f, 27f / 85f, 0.34901962f);

	public static Color m_colorHuiTop = new Color(52f / 85f, 0.6392157f, 0.6392157f);

	public static Color m_colorHuiBot = new Color(1.0862745f, 0.9137255f, 0.9137255f);

	public static Color m_colorBtnOn = new Color(0.5019608f, 0.9098039f, 1f);

	public static Color m_colorBtnBlue = new Color(0.07450981f, 14f / 51f, 0.5019608f);

	public static int EnumFlagToIndex(int enumValue)
	{
		int num = 0;
		while (enumValue != 1)
		{
			num++;
			enumValue >>= 1;
		}
		return num;
	}

	public static void shuffle<T>(ref List<T> list)
	{
		System.Random random = new System.Random(Guid.NewGuid().GetHashCode());
		List<T> list2 = new List<T>();
		foreach (T item in list)
		{
			list2.Insert(random.Next(0, list2.Count), item);
		}
		list2.Remove(list[0]);
		list2.Insert(random.Next(0, list2.Count), list[0]);
		list = list2;
	}

	public static int[] GetRandom(int minValue, int maxValue, int count)
	{
		int[] array = new int[maxValue];
		for (int i = 0; i < maxValue; i++)
		{
			array[i] = i + minValue;
		}
		int[] array2 = new int[count];
		int num = maxValue;
		new System.Random();
		for (int j = 0; j < count; j++)
		{
			int num2 = UnityEngine.Random.Range(0, num);
			array2[j] = array[num2];
			array[num2] = array[--num];
		}
		return array2;
	}

	public static void SetActive(GameObject go, bool active)
	{
		go.SetActive(active);
		int i = 0;
		for (int childCount = go.transform.childCount; i < childCount; i++)
		{
			SetActive(go.transform.GetChild(i).gameObject, active);
		}
	}

	public static DateTime ConvertIntDatetime(uint utc)
	{
		return TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)).AddSeconds(utc);
	}

	public static long ConvertDateTimeInt(DateTime time)
	{
		DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1, 0, 0, 0, 0));
		return (long)(time - dateTime).TotalSeconds;
	}

	public static string GetNunWordFromNum(int num)
	{
		if (num >= 100 || num < 0)
		{
			return "...";
		}
		string text = "零一二三四五六七八九十";
		if (num <= 10)
		{
			return text[num].ToString();
		}
		int index = num / 10;
		string text2 = text[index].ToString();
		text2 += "十";
		if (num % 10 != 0)
		{
			text2 += text[num % 10];
		}
		return text2;
	}

	public static string GetRomWordFromNum(int num)
	{
		if (num >= 10 || num < 0)
		{
			return "...";
		}
		string[] array = new string[11]
		{
			"0", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX",
			"X"
		};
		if (num <= 10)
		{
			return array[num];
		}
		return "...";
	}

	public static void ShowChargeMsg()
	{
	}

	public static T GetComponentInParent<T>(GameObject go) where T : Component
	{
		while (go != null)
		{
			T component = go.GetComponent<T>();
			if (component != null)
			{
				return component;
			}
			if (go.transform.parent == null)
			{
				return null;
			}
			go = go.transform.parent.gameObject;
		}
		return null;
	}

	public static void CloneCameraFactors(Camera from, Camera to)
	{
		to.clearFlags = from.clearFlags;
		to.backgroundColor = from.backgroundColor;
		if (from.clearFlags == CameraClearFlags.Skybox)
		{
			Skybox skybox = from.GetComponent(typeof(Skybox)) as Skybox;
			Skybox skybox2 = to.GetComponent(typeof(Skybox)) as Skybox;
			if (!skybox || !skybox.material)
			{
				skybox2.enabled = false;
			}
			else
			{
				skybox2.enabled = true;
				skybox2.material = skybox.material;
			}
		}
		to.farClipPlane = from.farClipPlane;
		to.nearClipPlane = from.nearClipPlane;
		to.orthographic = from.orthographic;
		to.fieldOfView = from.fieldOfView;
		to.aspect = from.aspect;
		to.orthographicSize = from.orthographicSize;
	}

	public static ulong MAKE_UINT64(uint numA, uint numB)
	{
		return ((ulong)numA << 32) | numB;
	}

	public static uint GET_UINT64_HIGH(ulong number)
	{
		return (uint)(number >> 32);
	}

	public static uint GET_UINT64_LOW(ulong number)
	{
		return (uint)number;
	}

	public static bool IsChina(string CString)
	{
		bool result = false;
		for (int i = 0; i < CString.Length; i++)
		{
			result = ((Convert.ToInt32(Convert.ToChar(CString.Substring(i, 1))) >= Convert.ToInt32(Convert.ToChar(128))) ? true : false);
		}
		return result;
	}

	public static void SetGameObjectLayer(GameObject go, int layer, bool mbIncludeSfx = false)
	{
		if (!(go == null) && !(go.name == "Top") && !(go.name == "Shadow") && (mbIncludeSfx || !go.name.Contains("sfx")))
		{
			for (int i = 0; i < go.transform.childCount; i++)
			{
				SetGameObjectLayer(go.transform.GetChild(i).gameObject, layer, mbIncludeSfx);
			}
			go.layer = layer;
		}
	}

	public static void SetPlayerLayer(GameObject go)
	{
		if (!(go == null) && !(go.name == "Top") && !(go.name == "Shadow") && !go.name.Contains("sfx_juqing_yu") && (!MainUILayer.Instance.IsTopmostFormInShowByType(FormType.FaceSetView) || !go.name.Contains("sfx") || (go.name.Equals("sfx_main_hero_11_new") && go.transform.parent.name.Contains("3912_jian"))))
		{
			for (int i = 0; i < go.transform.childCount; i++)
			{
				SetPlayerLayer(go.transform.GetChild(i).gameObject);
			}
			go.layer = LayerManager.layerPlayer;
		}
	}

	public static void SetPlayerLayerSfx(GameObject go, int layer)
	{
		if (go == null)
		{
			return;
		}
		if (go.name.Contains("sfx") && !go.name.Contains("sfx_juqing_yu"))
		{
			if (!go.name.Equals("sfx_main_hero_11_new") || !go.transform.parent.name.Contains("3912_jian"))
			{
				SetGameObjectLayer(go, layer, mbIncludeSfx: true);
				go.layer = layer;
			}
		}
		else
		{
			for (int i = 0; i < go.transform.childCount; i++)
			{
				SetPlayerLayerSfx(go.transform.GetChild(i).gameObject, layer);
			}
		}
	}

	public static Bounds GetGameObjectBounds(GameObject go, string layerName)
	{
		int num = LayerMask.NameToLayer(layerName);
		Bounds result = new Bounds(go.transform.position, new Vector3(0f, 0f, 0f));
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].gameObject.GetComponent<ParticleSystem>() == null && componentsInChildren[i].gameObject.layer == num)
			{
				result.Encapsulate(componentsInChildren[i].bounds);
			}
		}
		return result;
	}

	public static void ScaleParticles(GameObject go, float scale)
	{
		ParticleSystem[] componentsInChildren = go.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		int num = componentsInChildren.Length;
		for (int i = 0; i < num; i++)
		{
			ParticleSystem particleSystem = componentsInChildren[i];
			if (!(particleSystem == null))
			{
				particleSystem.startSize *= scale;
				particleSystem.startSpeed *= scale;
			}
		}
	}

	public static DEVICE_LEVEL GetResolutionLevel()
	{
		int width = Screen.currentResolution.width;
		if (width < 1280)
		{
			return DEVICE_LEVEL.DL_Low;
		}
		if (width < 1920)
		{
			return DEVICE_LEVEL.DL_Medium;
		}
		return DEVICE_LEVEL.DL_High;
	}

	public static DEVICE_LEVEL GetGPUMemoryLevel()
	{
		int graphicsMemorySize = SystemInfo.graphicsMemorySize;
		if (graphicsMemorySize < 512)
		{
			return DEVICE_LEVEL.DL_Low;
		}
		if (graphicsMemorySize < 1024)
		{
			return DEVICE_LEVEL.DL_Medium;
		}
		return DEVICE_LEVEL.DL_High;
	}

	public static bool IsLowAdrenoDevice()
	{
		string graphicsDeviceName = SystemInfo.graphicsDeviceName;
		graphicsDeviceName = graphicsDeviceName.ToLower();
		if (graphicsDeviceName.Contains("adreno"))
		{
			int num = graphicsDeviceName.IndexOf("adreno");
			int num2 = GetNum(graphicsDeviceName.Substring(num, graphicsDeviceName.Length - num));
			if (num2 != -1 && num2 / 100 <= 4 && num2 % 100 < 10)
			{
				return true;
			}
		}
		return false;
	}

	public static int GetNum(string name)
	{
		string text = "";
		bool flag = false;
		for (int i = 0; i < name.Length; i++)
		{
			char c = name[i];
			if (char.IsNumber(c))
			{
				text += c;
				flag = true;
			}
			else if (flag)
			{
				break;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			int result = -1;
			int.TryParse(text, out result);
			return result;
		}
		return -1;
	}

	public static DEVICE_LEVEL GetGPUTypeLevel()
	{
		string graphicsDeviceName = SystemInfo.graphicsDeviceName;
		DebugManager.ExDebugLog("Graphics Device Name:" + graphicsDeviceName);
		graphicsDeviceName = graphicsDeviceName.ToLower();
		if (graphicsDeviceName.Contains("adreno"))
		{
			if (graphicsDeviceName.Contains("540"))
			{
				return DEVICE_LEVEL.DL_Very_High;
			}
			if (graphicsDeviceName.Contains("530") || graphicsDeviceName.Contains("430"))
			{
				return DEVICE_LEVEL.DL_High;
			}
			if (graphicsDeviceName.Contains("420") || graphicsDeviceName.Contains("418") || graphicsDeviceName.Contains("330") || graphicsDeviceName.Contains("506") || graphicsDeviceName.Contains("508") || graphicsDeviceName.Contains("510") || graphicsDeviceName.Contains("512"))
			{
				return DEVICE_LEVEL.DL_Medium;
			}
			return DEVICE_LEVEL.DL_Low;
		}
		if (graphicsDeviceName.Contains("mali"))
		{
			if (graphicsDeviceName.Contains("g72") || graphicsDeviceName.Contains("g71"))
			{
				return DEVICE_LEVEL.DL_Very_High;
			}
			if (graphicsDeviceName.Contains("g51") || graphicsDeviceName.Contains("t880") || graphicsDeviceName.Contains("t860"))
			{
				return DEVICE_LEVEL.DL_High;
			}
			if (graphicsDeviceName.Contains("t760") || graphicsDeviceName.Contains("t720") || graphicsDeviceName.Contains("t628") || graphicsDeviceName.Contains("t624"))
			{
				return DEVICE_LEVEL.DL_Medium;
			}
			return DEVICE_LEVEL.DL_Low;
		}
		if (graphicsDeviceName.Contains("powervr"))
		{
			if (graphicsDeviceName.Contains("gt8") || graphicsDeviceName.Contains("ge8"))
			{
				return DEVICE_LEVEL.DL_High;
			}
			if (graphicsDeviceName.Contains("gt7"))
			{
				return DEVICE_LEVEL.DL_Medium;
			}
			return DEVICE_LEVEL.DL_Low;
		}
		if (graphicsDeviceName.Contains("tegra"))
		{
			if (graphicsDeviceName.Contains("xavier"))
			{
				return DEVICE_LEVEL.DL_High;
			}
			return DEVICE_LEVEL.DL_Low;
		}
		if (graphicsDeviceName.Contains("nvidia"))
		{
			return DEVICE_LEVEL.DL_High;
		}
		return DEVICE_LEVEL.DL_Medium;
	}

	public static DEVICE_LEVEL GetGraphicsAPIVersion()
	{
		string text = SystemInfo.graphicsDeviceVersion.ToLower();
		if (text.Contains("3.") || text.Contains("metal") || text.Contains("direct3d"))
		{
			return DEVICE_LEVEL.DL_High;
		}
		return DEVICE_LEVEL.DL_Low;
	}

	public static DEVICE_LEVEL GetSupportTextureLevel()
	{
		return DEVICE_LEVEL.DL_High;
	}

	public static DEVICE_LEVEL GetSuggestGraphicsLevel()
	{
		DEVICE_LEVEL dEVICE_LEVEL = DEVICE_LEVEL.DL_High;
		if (GetSupportTextureLevel() <= DEVICE_LEVEL.DL_Low)
		{
			dEVICE_LEVEL = DEVICE_LEVEL.DL_Low;
			if (GetResolutionLevel() >= DEVICE_LEVEL.DL_High)
			{
				dEVICE_LEVEL = DEVICE_LEVEL.DL_Very_Low;
			}
			return dEVICE_LEVEL;
		}
		dEVICE_LEVEL = GetGPUTypeLevel();
		DEVICE_LEVEL gPUMemoryLevel = GetGPUMemoryLevel();
		if ((GetResolutionLevel() >= DEVICE_LEVEL.DL_High || gPUMemoryLevel <= DEVICE_LEVEL.DL_Low) && dEVICE_LEVEL >= DEVICE_LEVEL.DL_Low)
		{
			dEVICE_LEVEL--;
		}
		return dEVICE_LEVEL;
	}

	public static int GetSuggestGraphicsScreenWidth()
	{
		return Screen.width;
	}

	public static long GetTimeInMillSeconds()
	{
		return decimal.ToInt64(decimal.Divide(DateTime.UtcNow.Ticks - 621355968000000000L, 10000m));
	}

	public static Camera GetMainCamera()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("MainCamera");
		Camera result = null;
		if (gameObject != null)
		{
			result = gameObject.GetComponent<Camera>();
		}
		return result;
	}

	public static GameObject Find(GameObject root, string name, string filt)
	{
		GameObject result = null;
		GameObject gameObject = null;
		if (root == null)
		{
			return null;
		}
		for (int i = 0; i < root.transform.childCount; i++)
		{
			gameObject = root.transform.GetChild(i).gameObject;
			if (gameObject.name == name || gameObject.name == name + "(Clone)")
			{
				result = gameObject;
				break;
			}
			if (filt == null || !gameObject.name.Contains(filt))
			{
				gameObject = Find(gameObject, name, filt);
				if (gameObject != null)
				{
					result = gameObject;
					break;
				}
			}
		}
		return result;
	}

	private static GameObject Find(GameObject root, string name, bool isContainNotActive)
	{
		if (root == null)
		{
			return null;
		}
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		for (int i = 0; i < root.transform.childCount; i++)
		{
			gameObject2 = root.transform.GetChild(i).gameObject;
			if (gameObject2.activeSelf || isContainNotActive)
			{
				if (gameObject2.name == name || gameObject2.name == name + "(Clone)")
				{
					gameObject = gameObject2;
					break;
				}
				gameObject2 = Find(gameObject2, name, isContainNotActive);
				if (gameObject2 != null)
				{
					gameObject = gameObject2;
					break;
				}
			}
		}
		if (gameObject != null && !isContainNotActive && !gameObject.activeSelf)
		{
			gameObject = null;
		}
		return gameObject;
	}

	public static GameObject Find(GameObject root, string[] name, int index = 0, bool isContainNotActive = true)
	{
		string[] array = name[index].Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
		GameObject gameObject = null;
		gameObject = ((!name[index].Contains("/")) ? Find(root, name[index], isContainNotActive) : FindObj(root, array[0], isContainNotActive));
		index++;
		if (gameObject != null && index < name.Length)
		{
			return Find(gameObject, name, index, isContainNotActive);
		}
		return gameObject;
	}

	public static GameObject FindActiveInHierarchy(GameObject root, string name, bool activeInHierarchy)
	{
		if (root == null)
		{
			return null;
		}
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		for (int i = 0; i < root.transform.childCount; i++)
		{
			gameObject2 = root.transform.GetChild(i).gameObject;
			if (gameObject2.name == name || gameObject2.name == name + "(Clone)")
			{
				gameObject = gameObject2;
				break;
			}
			gameObject2 = FindActiveInHierarchy(gameObject2, name, activeInHierarchy);
			if (gameObject2 != null)
			{
				gameObject = gameObject2;
				break;
			}
		}
		if (gameObject != null && activeInHierarchy && !gameObject.activeInHierarchy)
		{
			gameObject = null;
		}
		return gameObject;
	}

	public static List<GameObject> FindAll(GameObject root, string name)
	{
		List<GameObject> list = new List<GameObject>();
		if (root == null)
		{
			return list;
		}
		List<Transform> list2 = new List<Transform>();
		list2.Add(root.transform);
		int i = 0;
		Transform transform = null;
		for (; i < list2.Count; i++)
		{
			transform = list2[i];
			if (transform.name == name || transform.name == name + "(Clone)")
			{
				list.Add(list2[i].gameObject);
			}
			for (int j = 0; j < transform.childCount; j++)
			{
				list2.Add(transform.GetChild(j));
			}
		}
		return list;
	}

	public static GameObject FindContain(GameObject root, string name, bool contain = false)
	{
		GameObject result = null;
		GameObject gameObject = null;
		for (int i = 0; i < root.transform.childCount; i++)
		{
			gameObject = root.transform.GetChild(i).gameObject;
			if (string.Equals(gameObject.name, name) || (contain && gameObject.name.Contains(name)))
			{
				result = gameObject;
				break;
			}
			gameObject = FindContain(gameObject, name);
			if (gameObject != null)
			{
				result = gameObject;
				break;
			}
		}
		return result;
	}

	public static GameObject FindObj(GameObject root, string name, bool isContainNotActive)
	{
		List<Transform> list = new List<Transform>();
		list.Add(root.transform);
		int num = 0;
		Transform transform = null;
		GameObject gameObject = null;
		while (num < list.Count)
		{
			transform = list[num];
			num++;
			if (transform.name == name || transform.name == name + "(Clone)")
			{
				gameObject = transform.gameObject;
				break;
			}
			for (int i = 0; i < transform.childCount; i++)
			{
				list.Add(transform.GetChild(i));
			}
		}
		if (gameObject != null && !isContainNotActive && !gameObject.activeSelf)
		{
			gameObject = null;
		}
		return gameObject;
	}

	public static GameObject FindObj(GameObject root, string[] names, bool isContainNotActive, int ind)
	{
		if (root == null)
		{
			return null;
		}
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		for (int i = 0; i < root.transform.childCount; i++)
		{
			gameObject2 = root.transform.GetChild(i).gameObject;
			if (gameObject2.name == names[ind] || gameObject2.name == names[ind] + "(Clone)")
			{
				ind++;
				if (names.Length > ind)
				{
					gameObject2 = FindObj(gameObject2, names, isContainNotActive, ind);
				}
				gameObject = gameObject2;
				break;
			}
		}
		if (gameObject != null && !isContainNotActive && !gameObject.activeSelf)
		{
			gameObject = null;
		}
		return gameObject;
	}

	public static GameObject AddChild(GameObject parent, GameObject prefab)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
		if (gameObject != null && parent != null)
		{
			Transform transform = gameObject.transform;
			transform.SetParent(parent.transform);
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = prefab.transform.localScale;
			gameObject.layer = parent.layer;
		}
		return gameObject;
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static int HexToDecimal(char ch)
	{
		switch (ch)
		{
		case '0':
			return 0;
		case '1':
			return 1;
		case '2':
			return 2;
		case '3':
			return 3;
		case '4':
			return 4;
		case '5':
			return 5;
		case '6':
			return 6;
		case '7':
			return 7;
		case '8':
			return 8;
		case '9':
			return 9;
		case 'A':
		case 'a':
			return 10;
		case 'B':
		case 'b':
			return 11;
		case 'C':
		case 'c':
			return 12;
		case 'D':
		case 'd':
			return 13;
		case 'E':
		case 'e':
			return 14;
		case 'F':
		case 'f':
			return 15;
		default:
			return 15;
		}
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static char DecimalToHexChar(int num)
	{
		if (num > 15)
		{
			return 'F';
		}
		if (num < 10)
		{
			return (char)(48 + num);
		}
		return (char)(65 + num - 10);
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static string DecimalToHex8(int num)
	{
		num &= 0xFF;
		return num.ToString("X2");
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static string DecimalToHex24(int num)
	{
		num &= 0xFFFFFF;
		return num.ToString("X6");
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static string DecimalToHex32(int num)
	{
		return num.ToString("X8");
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static int ColorToInt(Color c)
	{
		return 0 | (Mathf.RoundToInt(c.r * 255f) << 24) | (Mathf.RoundToInt(c.g * 255f) << 16) | (Mathf.RoundToInt(c.b * 255f) << 8) | Mathf.RoundToInt(c.a * 255f);
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static Color IntToColor(int val)
	{
		float num = 0.003921569f;
		Color black = Color.black;
		black.r = num * (float)((val >> 24) & 0xFF);
		black.g = num * (float)((val >> 16) & 0xFF);
		black.b = num * (float)((val >> 8) & 0xFF);
		black.a = num * (float)(val & 0xFF);
		return black;
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static string IntToBinary(int val, int bits)
	{
		string text = "";
		int num = bits;
		while (num > 0)
		{
			if (num == 8 || num == 16 || num == 24)
			{
				text += " ";
			}
			text += (((val & (1 << --num)) != 0) ? '1' : '0');
		}
		return text;
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	public static Color HexToColor(uint val)
	{
		return IntToColor((int)val);
	}
}
