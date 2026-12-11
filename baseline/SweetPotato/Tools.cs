using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using CTS;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SweetPotato;

public static class Tools
{
	private struct SortKey
	{
		public int type;

		public int weight;

		public int subType;

		public long itemId;

		public int quality;
	}

	public static readonly float mYear = 31104000f;

	public static readonly float mMouth = 2592000f;

	public static readonly float mDay = 86400f;

	public static readonly float mHour = 3600f;

	public static readonly float mMin = 24f;

	public const float TEN_THOUSAND = 10000f;

	public const float HUNDRED = 100f;

	public static int gameVersion = 95;

	public static string[] QualityColor = new string[7] { "#E4F5E8", "#3AD67C", "#5DBCF3", "#BA7EFE", "#FFDA5A", "#FF0000", "#FF0000" };

	public static List<string> RealmColorStr = new List<string> { "#dbcaa8", "#5ec67b", "#61b2e5", "#b678f5", "#e1c066", "#eb5d71", "#db58a7" };

	private static Dictionary<int, List<ItemType>> FilterWeaponDic = new Dictionary<int, List<ItemType>>
	{
		{
			0,
			new List<ItemType>
			{
				new ItemType(1, 1)
			}
		},
		{
			1,
			new List<ItemType>
			{
				new ItemType(ItemPrototype._CLASS.C_EQUIP, ItemPrototype._SUB_CLASS.SC_ARMOR),
				new ItemType(1, 3),
				new ItemType(1, 4)
			}
		},
		{
			2,
			new List<ItemType>
			{
				new ItemType(ItemPrototype._CLASS.C_EQUIP, ItemPrototype._SUB_CLASS.SC_RING),
				new ItemType(1, 6),
				new ItemType(1, 8),
				new ItemType(1, 7)
			}
		}
	};

	private static Dictionary<int, List<ItemType>> FilterUseablelDic = new Dictionary<int, List<ItemType>>
	{
		{
			0,
			new List<ItemType>
			{
				new ItemType(ItemPrototype._CLASS.C_USEABLE, ItemPrototype._SUB_CLASS.SC_RING),
				new ItemType(ItemPrototype._CLASS.C_USEABLE, ItemPrototype._SUB_CLASS.SC_CHUILIAN)
			}
		},
		{
			1,
			new List<ItemType>
			{
				new ItemType(4, 4)
			}
		},
		{
			2,
			new List<ItemType>
			{
				new ItemType(4, 6)
			}
		},
		{
			3,
			new List<ItemType>
			{
				new ItemType(4, 11)
			}
		}
	};

	private static Dictionary<int, List<ItemType>> FilterMaterialDic = new Dictionary<int, List<ItemType>>
	{
		{
			0,
			new List<ItemType>
			{
				new ItemType(3, 2),
				new ItemType(3, 3)
			}
		},
		{
			1,
			new List<ItemType>
			{
				new ItemType(3, 1),
				new ItemType(3, 5),
				new ItemType(4, 9),
				new ItemType(4, 12),
				new ItemType(4, 13),
				new ItemType(4, 14),
				new ItemType(4, 18),
				new ItemType(4, 22),
				new ItemType(4, 23),
				new ItemType(4, 27),
				new ItemType(4, 28),
				new ItemType(4, 30)
			}
		},
		{
			2,
			new List<ItemType>
			{
				new ItemType(3, 8),
				new ItemType(3, 9),
				new ItemType(3, 10),
				new ItemType(3, 14),
				new ItemType(3, 17),
				new ItemType(3, 21),
				new ItemType(3, 22),
				new ItemType(3, 23),
				new ItemType(3, 24)
			}
		},
		{
			3,
			new List<ItemType>
			{
				new ItemType(4, 3),
				new ItemType(4, 29)
			}
		}
	};

	private static Dictionary<int, List<ItemType>> FilterDianJiDic = new Dictionary<int, List<ItemType>>
	{
		{
			0,
			new List<ItemType>
			{
				new ItemType(4, 15),
				new ItemType(4, 20)
			}
		},
		{
			1,
			new List<ItemType>
			{
				new ItemType(4, 17)
			}
		},
		{
			2,
			new List<ItemType>
			{
				new ItemType(4, 8),
				new ItemType(4, 16)
			}
		},
		{
			3,
			new List<ItemType>
			{
				new ItemType(4, 21)
			}
		},
		{
			4,
			new List<ItemType>
			{
				new ItemType(4, 7)
			}
		}
	};

	private static Dictionary<int, List<ItemType>> FilterZhongYaoDic = new Dictionary<int, List<ItemType>>
	{
		{
			0,
			new List<ItemType>
			{
				new ItemType(2, 1),
				new ItemType(2, 2),
				new ItemType(2, 3),
				new ItemType(2, 4),
				new ItemType(2, 5)
			}
		},
		{
			1,
			new List<ItemType>
			{
				new ItemType(2, 6)
			}
		},
		{
			2,
			new List<ItemType>
			{
				new ItemType(4, 28),
				new ItemType(4, 30),
				new ItemType(3, 4),
				new ItemType(3, 10),
				new ItemType(4, 26),
				new ItemType(2, 7),
				new ItemType(4, 10)
			}
		},
		{
			3,
			new List<ItemType>
			{
				new ItemType(1, 9),
				new ItemType(1, 11),
				new ItemType(1, 10)
			}
		}
	};

	private static Dictionary<int, List<ItemType>> FilterXiuLianDic = new Dictionary<int, List<ItemType>>
	{
		{
			0,
			new List<ItemType>
			{
				new ItemType(3, 13)
			}
		},
		{
			1,
			new List<ItemType>
			{
				new ItemType(3, 12)
			}
		},
		{
			2,
			new List<ItemType>
			{
				new ItemType(4, 19)
			}
		},
		{
			3,
			new List<ItemType>
			{
				new ItemType(4, 25),
				new ItemType(3, 11),
				new ItemType(3, 15),
				new ItemType(3, 18),
				new ItemType(3, 19),
				new ItemType(3, 20),
				new ItemType(3, 6),
				new ItemType(3, 16)
			}
		}
	};

	public static Dictionary<int, List<ItemType>>[] FilterList = new Dictionary<int, List<ItemType>>[7] { null, FilterDianJiDic, FilterXiuLianDic, FilterWeaponDic, FilterUseablelDic, FilterMaterialDic, FilterZhongYaoDic };

	public static readonly int[] LVL_GRADE = new int[5] { 100, 250, 450, 700, 1000 };

	public static readonly int[] JINGJIE_GRADE = new int[7] { 3, 6, 9, 10, 11, 12, 13 };

	public static readonly int INIT_SRIPT = 990;

	public static readonly float sucRate = 0.0005f;

	private static readonly int BASE_TENACITY = 300;

	private static readonly int BASE_SHARP = 20;

	private static readonly int BASE_INTERVAL = 5;

	private static readonly int BASE_FISHRODDURABILITY = 25;

	public static readonly float NPC_INTERACT_RATE = 0.6f;

	public static readonly float[] INTENSIFY_RATE = new float[10] { 1f, 1.05f, 1.1f, 1.15f, 1.2f, 1.25f, 1.3f, 1.35f, 1.4f, 1.45f };

	public const int MIN_SUC_POINT = 3;

	public const int MAX_SUC_POINT = 5;

	public static readonly string[] WODIAN_NAMES = new string[1] { "Prefab/Scene/qiyushijian_tufeiwo_09" };

	public static readonly int[] WORD_NENGLI = new int[5] { 100, 220, 400, 640, 1000 };

	private static readonly ProfilerMarker m_PreSceneAwake = new ProfilerMarker("TraverseAllGameObjects");

	private static readonly List<RaycastResult> _raycastResults = new List<RaycastResult>();

	private static PointerEventData _pointerEventData;

	private static System.Random rand = new System.Random();

	private static readonly ProfilerMarker sRandomMuti = new ProfilerMarker("RandomMuti");

	private static System.Random m_random = new System.Random();

	public static double BeginYearMouthDay = 12f * mHour + 3f * mDay + 5f * mMouth + 40f * mYear;

	private static readonly ProfilerMarker sTransfromAttriDic = new ProfilerMarker("TransfromAttriDic");

	public static void PrintCallStack()
	{
	}

	public static bool IsStrAvailable(string str)
	{
		if (!string.IsNullOrEmpty(str) && !string.IsNullOrWhiteSpace(str))
		{
			return str != "0";
		}
		return false;
	}

	public static string GetPlayerBaseName(PlayerPrototype _PlayerPrototype = null)
	{
		if (_PlayerPrototype == null)
		{
			_PlayerPrototype = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype;
		}
		if (!AppGame.Instance.IsDangMoJiangHu)
		{
			return LocalStringArray.playerNames[_PlayerPrototype.groupId - 1];
		}
		return LocalStringArray.playerNames_DangMo[_PlayerPrototype.groupId - 25];
	}

	public static string GetQualityColor(int quality)
	{
		quality = Mathf.Clamp(quality, 0, 4);
		return QualityColor[quality];
	}

	public static string GetWordItemValueColor(long wordid, int wordvalue, bool mbHideValue = false)
	{
		WordEntry wordEntry = WordEntry.GetWordEntry(wordid);
		float f = wordEntry.max;
		float f2 = wordEntry.min;
		float f3 = Mathf.Max(Mathf.Abs(f), Mathf.Abs(f2));
		float num = (float)Mathf.Abs(wordvalue) / Mathf.Abs(f3);
		int num2 = ((!(num < 0.4f || mbHideValue)) ? ((num < 0.6f) ? 1 : ((num < 0.8f) ? 2 : ((!(num < 0.9f)) ? 4 : 3))) : 0);
		return QualityColor[num2];
	}

	private static float GetCOT(float delta)
	{
		return Mathf.Cos(delta) / Mathf.Sin(delta);
	}

	public static bool IsInView(Vector3 rawpoint)
	{
		Camera main = Camera.main;
		Vector4 vector = main.worldToCameraMatrix * new Vector4(rawpoint.x, rawpoint.y, rawpoint.z, 1f);
		Vector4 vector2 = new Matrix4x4(new Vector4(GetCOT(main.fieldOfView / 2f * (MathF.PI / 180f)) / main.aspect, 0f, 0f, 0f), new Vector4(0f, GetCOT(main.fieldOfView / 2f * (MathF.PI / 180f)), 0f, 0f), new Vector4(0f, 0f, (main.farClipPlane + main.nearClipPlane) / (main.farClipPlane - main.nearClipPlane) * -1f, -1f), new Vector4(0f, 0f, 2f * main.nearClipPlane * main.farClipPlane / (main.farClipPlane - main.nearClipPlane) * -1f, 0f)) * new Vector4(vector.x, vector.y, vector.z, 1f);
		if (vector2.x <= vector2.w && vector2.x >= vector2.w * -1f && vector2.y <= vector2.w && vector2.y >= vector2.w * -1f && vector2.z <= vector2.w)
		{
			return vector2.z >= vector2.w * -1f;
		}
		return false;
	}

	public static int GetDefaultAOByQuality(GameSaving.PIC_QUALITY quality)
	{
		return quality switch
		{
			GameSaving.PIC_QUALITY.PQ_ULTRA => 3, 
			GameSaving.PIC_QUALITY.PQ_HIGH => 2, 
			GameSaving.PIC_QUALITY.PQ_MIDDLE => 1, 
			_ => 0, 
		};
	}

	public static int GetDefaultCantactShadowByQuality(GameSaving.PIC_QUALITY quality)
	{
		return quality switch
		{
			GameSaving.PIC_QUALITY.PQ_ULTRA => 2, 
			GameSaving.PIC_QUALITY.PQ_HIGH => 2, 
			GameSaving.PIC_QUALITY.PQ_MIDDLE => 1, 
			_ => 0, 
		};
	}

	public static int GetDefaultGIByQuality(GameSaving.PIC_QUALITY quality)
	{
		if (quality == GameSaving.PIC_QUALITY.PQ_ULTRA)
		{
			return 1;
		}
		return 0;
	}

	public static int GetDefaultShadowQualityByQuality(GameSaving.PIC_QUALITY quality)
	{
		return quality switch
		{
			GameSaving.PIC_QUALITY.PQ_ULTRA => 0, 
			GameSaving.PIC_QUALITY.PQ_HIGH => 1, 
			GameSaving.PIC_QUALITY.PQ_MIDDLE => 2, 
			_ => 3, 
		};
	}

	public static int GetDefaultDynamicResByQuality(GameSaving.PIC_QUALITY quality)
	{
		if (quality == GameSaving.PIC_QUALITY.PQ_ULTRA)
		{
			return 0;
		}
		return 1;
	}

	public static int GetDefaultOpenMagicClothByQuality(GameSaving.PIC_QUALITY quality)
	{
		if (quality == GameSaving.PIC_QUALITY.PQ_ULTRA)
		{
			return 1;
		}
		return 0;
	}

	public static int GetDefaultLockFrameRate(GameSaving.PIC_QUALITY quality)
	{
		return 1;
	}

	public static int GetDefaultLodDistance(GameSaving.PIC_QUALITY quality)
	{
		return quality switch
		{
			GameSaving.PIC_QUALITY.PQ_ULTRA => 0, 
			GameSaving.PIC_QUALITY.PQ_HIGH => 1, 
			GameSaving.PIC_QUALITY.PQ_MIDDLE => 2, 
			_ => 3, 
		};
	}

	public static int GetDefaultVolumetricLight(GameSaving.PIC_QUALITY quality)
	{
		switch (quality)
		{
		case GameSaving.PIC_QUALITY.PQ_ULTRA:
			return 0;
		case GameSaving.PIC_QUALITY.PQ_HIGH:
			return 0;
		default:
			_ = 2;
			return 1;
		}
	}

	public static int GetDefaultLoadMoreMap(GameSaving.PIC_QUALITY quality)
	{
		return 1;
	}

	public static int GetDefaultSSS(GameSaving.PIC_QUALITY quality)
	{
		switch (quality)
		{
		case GameSaving.PIC_QUALITY.PQ_ULTRA:
			return 0;
		case GameSaving.PIC_QUALITY.PQ_HIGH:
			return 0;
		default:
			_ = 2;
			return 1;
		}
	}

	public static int GetDefaultTextureFilter(GameSaving.PIC_QUALITY quality)
	{
		switch (quality)
		{
		case GameSaving.PIC_QUALITY.PQ_ULTRA:
			return 0;
		case GameSaving.PIC_QUALITY.PQ_HIGH:
			return 0;
		default:
			_ = 2;
			return 1;
		}
	}

	public static int GetDefaultMeshQuality(GameSaving.PIC_QUALITY quality)
	{
		return quality switch
		{
			GameSaving.PIC_QUALITY.PQ_ULTRA => 0, 
			GameSaving.PIC_QUALITY.PQ_HIGH => 1, 
			GameSaving.PIC_QUALITY.PQ_MIDDLE => 2, 
			_ => 3, 
		};
	}

	public static int GetDefaultSSR(GameSaving.PIC_QUALITY quality)
	{
		switch (quality)
		{
		case GameSaving.PIC_QUALITY.PQ_ULTRA:
			return 0;
		case GameSaving.PIC_QUALITY.PQ_HIGH:
			return 0;
		default:
			_ = 2;
			return 1;
		}
	}

	public static int GetDefaultAutoSave(GameSaving.PIC_QUALITY quality)
	{
		return 1;
	}

	public static int GetDefaultShuBiaoLingMingDu()
	{
		return 50;
	}

	public static int GetDefaultFenBianLv(GameSaving.PIC_QUALITY quality)
	{
		return quality switch
		{
			GameSaving.PIC_QUALITY.PQ_ULTRA => 100, 
			GameSaving.PIC_QUALITY.PQ_HIGH => 85, 
			GameSaving.PIC_QUALITY.PQ_MIDDLE => 70, 
			_ => 50, 
		};
	}

	public static int GetDefaultShadowEnable(GameSaving.PIC_QUALITY quality)
	{
		return 1;
	}

	public static bool GetDefault2DHpBarEnable(GameSaving.PIC_QUALITY quality)
	{
		return false;
	}

	public static int GetDefaultGrassDensity(GameSaving.PIC_QUALITY quality)
	{
		return quality switch
		{
			GameSaving.PIC_QUALITY.PQ_ULTRA => 100, 
			GameSaving.PIC_QUALITY.PQ_HIGH => 70, 
			GameSaving.PIC_QUALITY.PQ_MIDDLE => 40, 
			_ => 10, 
		};
	}

	public static int GetDefaultFogQuality(GameSaving.PIC_QUALITY quality)
	{
		return quality switch
		{
			GameSaving.PIC_QUALITY.PQ_ULTRA => 0, 
			GameSaving.PIC_QUALITY.PQ_HIGH => 1, 
			GameSaving.PIC_QUALITY.PQ_MIDDLE => 2, 
			_ => 3, 
		};
	}

	public static int GetDefaultDLSSByQuality(GameSaving.PIC_QUALITY quality)
	{
		return 0;
	}

	public static int GetDefaultVSyncByQuality(GameSaving.PIC_QUALITY quality)
	{
		return 0;
	}

	public static int GetDefaultAntialiasingByQuality(GameSaving.PIC_QUALITY quality)
	{
		return quality switch
		{
			GameSaving.PIC_QUALITY.PQ_ULTRA => 1, 
			GameSaving.PIC_QUALITY.PQ_HIGH => 1, 
			GameSaving.PIC_QUALITY.PQ_MIDDLE => 1, 
			_ => 0, 
		};
	}

	public static int GetDefaultAntialiasingNew()
	{
		return 0;
	}

	public static int GetDefaultFXAA()
	{
		return 0;
	}

	public static string GetGraphicDeviceName()
	{
		return SystemInfo.graphicsDeviceName;
	}

	public static bool GetCanOpenLoadMoreMapByDevice()
	{
		return IsSupportedGPU(GetGraphicDeviceName().ToUpper());
	}

	private static bool IsSupportedGPU(string gpuName)
	{
		string pattern = "\r\n        (RTX\\s3050\\s(8|6)GB)|\r\n        (GTX\\s(1660|1650)(\\s(Ti|Super|GDDR6))?)|\r\n        (GTX\\s(10[56]0)(\\s(Ti|3GB|6GB))?)|\r\n        (GTX\\s9[678]0(\\sTi)?)|\r\n        (RX\\s(6500\\s?XT|6400|5600\\s?XT|5500\\s?XT?|590|580|570|560|550))|\r\n        (RX\\sVega\\s(56|64))|\r\n        (R9\\s?(Fury\\s?X|390X?))\r\n    ";
		return !Regex.IsMatch(gpuName, pattern, RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace);
	}

	public static GameSaving.PIC_QUALITY GetPictureQualityByDevice()
	{
		GameSaving.PIC_QUALITY pIC_QUALITY = GameSaving.PIC_QUALITY.PQ_HIGH;
		string graphicDeviceName = GetGraphicDeviceName();
		graphicDeviceName = graphicDeviceName.ToUpper();
		if (graphicDeviceName.Contains("AMD"))
		{
			if (graphicDeviceName.Contains("RX"))
			{
				if (graphicDeviceName.Contains("7900 XT") || graphicDeviceName.Contains("7850"))
				{
					return GameSaving.PIC_QUALITY.PQ_ULTRA;
				}
				if (graphicDeviceName.Contains("7800") || graphicDeviceName.Contains("6950") || graphicDeviceName.Contains("6900") || graphicDeviceName.Contains("6850") || graphicDeviceName.Contains("6800") || graphicDeviceName.Contains("6750") || graphicDeviceName.Contains("6700"))
				{
					return GameSaving.PIC_QUALITY.PQ_HIGH;
				}
				if (graphicDeviceName.Contains("6650") || graphicDeviceName.Contains("6600") || graphicDeviceName.Contains("5700") || graphicDeviceName.Contains("5600"))
				{
					return GameSaving.PIC_QUALITY.PQ_MIDDLE;
				}
				return GameSaving.PIC_QUALITY.PQ_LOW;
			}
			return GameSaving.PIC_QUALITY.PQ_LOW;
		}
		if (graphicDeviceName.Contains("NVIDIA"))
		{
			if (graphicDeviceName.Contains("4090") || graphicDeviceName.Contains("4080") || graphicDeviceName.Contains("3090") || (graphicDeviceName.Contains("3090") && graphicDeviceName.Contains("TI")) || (graphicDeviceName.Contains("4070") && graphicDeviceName.Contains("TI")) || graphicDeviceName.Contains("3080"))
			{
				return GameSaving.PIC_QUALITY.PQ_ULTRA;
			}
			if (graphicDeviceName.Contains("4070") || graphicDeviceName.Contains("4060") || graphicDeviceName.Contains("3070") || (graphicDeviceName.Contains("3060") && graphicDeviceName.Contains("TI")) || graphicDeviceName.Contains("2080") || (graphicDeviceName.Contains("2070") && graphicDeviceName.Contains("SUPER")) || (graphicDeviceName.Contains("1080") && graphicDeviceName.Contains("TI")) || graphicDeviceName.Contains("3060"))
			{
				return GameSaving.PIC_QUALITY.PQ_HIGH;
			}
			if (graphicDeviceName.Contains("2070") || graphicDeviceName.Contains("2060") || graphicDeviceName.Contains("2050") || graphicDeviceName.Contains("1080") || (graphicDeviceName.Contains("1070") && graphicDeviceName.Contains("TI")) || graphicDeviceName.Contains("TITAN X"))
			{
				return GameSaving.PIC_QUALITY.PQ_MIDDLE;
			}
			return GameSaving.PIC_QUALITY.PQ_LOW;
		}
		return GameSaving.PIC_QUALITY.PQ_LOW;
	}

	public static void SetFog(GameSaving.CustomSetting customSetting, HDAdditionalCameraData additionalCameraData, VolumeProfile profile, GameSaving.PIC_QUALITY quality)
	{
		if (profile.TryGet<Fog>(out var component))
		{
			component.quality.value = 0;
			component.fogControlMode = FogControl.Manual;
			component.screenResolutionPercentage.value = 12.5f;
			switch (quality)
			{
			case GameSaving.PIC_QUALITY.PQ_ULTRA:
				component.volumeSliceCount.value = 64;
				break;
			case GameSaving.PIC_QUALITY.PQ_HIGH:
				component.volumeSliceCount.value = 32;
				break;
			case GameSaving.PIC_QUALITY.PQ_MIDDLE:
				component.volumeSliceCount.value = 16;
				break;
			default:
				component.active = false;
				break;
			}
		}
	}

	public static void SetGIAndAO(GameSaving.CustomSetting customSetting, HDAdditionalCameraData additionalCameraData, VolumeProfile profile)
	{
	}

	public static void SetCantactShadow(GameSaving.CustomSetting customSetting, HDAdditionalCameraData additionalCameraData, VolumeProfile profile)
	{
		if (!(profile == null) && profile.TryGet<ContactShadows>(out var component))
		{
			if (customSetting.m_JieChuYinYing == 0)
			{
				component.active = false;
				additionalCameraData.renderingPathCustomFrameSettingsOverrideMask.mask[21u] = true;
				additionalCameraData.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.ContactShadows, value: false);
			}
			else if (customSetting.m_JieChuYinYing == 1)
			{
				component.active = true;
				component.quality.value = 0;
				component.sampleCount = 4;
				additionalCameraData.renderingPathCustomFrameSettingsOverrideMask.mask[21u] = true;
				additionalCameraData.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.ContactShadows, value: true);
			}
			else if (customSetting.m_JieChuYinYing == 2)
			{
				component.active = true;
				component.quality.value = 0;
				component.sampleCount = 6;
				additionalCameraData.renderingPathCustomFrameSettingsOverrideMask.mask[21u] = true;
				additionalCameraData.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.ContactShadows, value: true);
			}
		}
	}

	public static void SetLodDistance(int setting, HDAdditionalCameraData additionalCameraData)
	{
		switch (setting)
		{
		case 0:
			additionalCameraData.renderingPathCustomFrameSettings.lodBias = 2.2f;
			break;
		case 1:
			additionalCameraData.renderingPathCustomFrameSettings.lodBias = 2f;
			break;
		case 2:
			additionalCameraData.renderingPathCustomFrameSettings.lodBias = 2f;
			break;
		case 3:
			additionalCameraData.renderingPathCustomFrameSettings.lodBias = 1.8f;
			break;
		}
		additionalCameraData.renderingPathCustomFrameSettings.lodBiasMode = LODBiasMode.OverrideQualitySettings;
		additionalCameraData.renderingPathCustomFrameSettingsOverrideMask.mask[60u] = true;
		additionalCameraData.renderingPathCustomFrameSettingsOverrideMask.mask[61u] = true;
	}

	public static void SetVolumetricLight(int setting, HDAdditionalCameraData additionalCameraData)
	{
		GameObject gameObject = GameObject.Find("Sky and Fog Volume");
		if (gameObject != null && gameObject.TryGetComponent<Volume>(out var component) && component.sharedProfile.TryGet<Fog>(out var component2))
		{
			if (setting == 0)
			{
				component2.enableVolumetricFog.value = true;
			}
			else
			{
				component2.enableVolumetricFog.value = false;
			}
		}
	}

	public static void SetLoadMoreMap(int setting, HDAdditionalCameraData additionalCameraData)
	{
		if (AppGame.Instance.m_DefaultConstPic == GameSaving.PIC_QUALITY.PQ_ULTRA && WorldManager.Instance.m_SceneHourChangeStarted)
		{
			if (GameSaving.Instance.m_LoadMoreMap == 0)
			{
				MySceneManager.Instance.loadRangeBigExtra = 1;
			}
			else
			{
				MySceneManager.Instance.loadRangeBigExtra = 0;
			}
		}
	}

	public static void SetSSS(int setting, HDAdditionalCameraData additionalCameraData)
	{
		if (setting == 0)
		{
			additionalCameraData.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.SubsurfaceScattering, value: true);
		}
		else
		{
			additionalCameraData.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.SubsurfaceScattering, value: false);
		}
		additionalCameraData.renderingPathCustomFrameSettingsOverrideMask.mask[46u] = true;
	}

	public static void SetTextureFilter(int setting, HDAdditionalCameraData additionalCameraData)
	{
		if (setting == 0)
		{
			QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
		}
		else
		{
			QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
		}
	}

	public static void SetMeshQuality(int setting, HDAdditionalCameraData additionalCameraData)
	{
	}

	public static void SetSSR(int setting, HDAdditionalCameraData additionalCameraData)
	{
		if (setting == 0)
		{
			foreach (TodStruct todStruct in WorldManager.Instance.m_TodStructList)
			{
				if (todStruct.tod != null)
				{
					todStruct.tod.TimeOfDayProfile.TimeOfDayData.m_useSSR = true;
					if (todStruct.todVolumeProfile != null && todStruct.todVolumeProfile.TryGet<ScreenSpaceReflection>(out var component))
					{
						component.active = true;
						component.rayMaxIterations = 16;
					}
				}
			}
			additionalCameraData.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.SSR, value: true);
		}
		else
		{
			foreach (TodStruct todStruct2 in WorldManager.Instance.m_TodStructList)
			{
				if (todStruct2.tod != null)
				{
					todStruct2.tod.TimeOfDayProfile.TimeOfDayData.m_useSSR = false;
					if (todStruct2.todVolumeProfile != null && todStruct2.todVolumeProfile.TryGet<ScreenSpaceReflection>(out var component2))
					{
						component2.active = false;
						component2.rayMaxIterations = 16;
					}
				}
			}
			additionalCameraData.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.SSR, value: false);
		}
		additionalCameraData.renderingPathCustomFrameSettingsOverrideMask.mask[23u] = true;
	}

	public static void SetSSGI(int setting, HDAdditionalCameraData additionalCameraData)
	{
		bool flag = ((setting != 0) ? true : false);
		flag = false;
		foreach (TodStruct todStruct in WorldManager.Instance.m_TodStructList)
		{
			if (todStruct.tod != null)
			{
				todStruct.tod.TimeOfDayProfile.TimeOfDayData.m_useSSGI = flag;
				if (todStruct.todVolumeProfile != null && todStruct.todVolumeProfile.TryGet<GlobalIllumination>(out var component) && (bool)component)
				{
					component.active = flag;
					component.quality.value = 0;
				}
			}
		}
		additionalCameraData.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.SSGI, flag);
		additionalCameraData.renderingPathCustomFrameSettingsOverrideMask.mask[95u] = true;
	}

	public static void SetFogQuality(int setting, HDAdditionalCameraData additionalCameraData)
	{
		if (WorldManager.Instance == null || WorldManager.Instance.m_LocalVolume == null)
		{
			return;
		}
		Volume[] componentsInChildren;
		foreach (TodStruct todStruct in WorldManager.Instance.m_TodStructList)
		{
			GameObject todObject = todStruct.todObject;
			if (!(todObject != null))
			{
				continue;
			}
			componentsInChildren = todObject.GetComponentsInChildren<Volume>();
			foreach (Volume volume in componentsInChildren)
			{
				if (!(volume != null))
				{
					continue;
				}
				VolumeProfile sharedProfile = volume.sharedProfile;
				if (sharedProfile != null && sharedProfile.TryGet<Fog>(out var component))
				{
					component.enableVolumetricFog.value = false;
					if (setting == 0)
					{
						component.quality.value = 1;
					}
					else
					{
						component.quality.value = 0;
					}
				}
			}
		}
		componentsInChildren = WorldManager.Instance.m_LocalVolume;
		foreach (Volume volume2 in componentsInChildren)
		{
			if (volume2 != null && volume2.sharedProfile.TryGet<Fog>(out var component2))
			{
				switch (setting)
				{
				case 0:
					component2.quality.value = 2;
					break;
				case 1:
					component2.quality.value = 1;
					break;
				case 2:
					component2.quality.value = 0;
					break;
				case 3:
					component2.quality.value = 0;
					break;
				}
			}
		}
	}

	public static void SetAntialiasing(GameSaving.CustomSetting customSetting, HDAdditionalCameraData additionalCameraData, VolumeProfile profile)
	{
		if (customSetting.m_KangJuChi == 0)
		{
			additionalCameraData.antialiasing = HDAdditionalCameraData.AntialiasingMode.None;
			return;
		}
		additionalCameraData.antialiasing = HDAdditionalCameraData.AntialiasingMode.SubpixelMorphologicalAntiAliasing;
		additionalCameraData.SMAAQuality = HDAdditionalCameraData.SMAAQualityLevel.Low;
	}

	public static void SetVSync(GameSaving.CustomSetting customSetting, HDAdditionalCameraData additionalCameraData, VolumeProfile profile)
	{
		QualitySettings.vSyncCount = customSetting.m_VSync;
	}

	public static void SetDLSS(GameSaving.CustomSetting customSetting, HDAdditionalCameraData additionalCameraData, GameSaving.PIC_QUALITY quality)
	{
		if (!HDDynamicResolutionPlatformCapabilities.DLSSDetected)
		{
			return;
		}
		foreach (TodStruct todStruct in WorldManager.Instance.m_TodStructList)
		{
			todStruct.tod.m_cameraSettings.m_dlss = customSetting.m_DLSS != 0;
		}
		HDAdditionalCameraData component = Camera.main.GetComponent<HDAdditionalCameraData>();
		if (customSetting.m_DLSS == 0)
		{
			component.allowDynamicResolution = false;
			component.allowDeepLearningSuperSampling = false;
			return;
		}
		component.allowDynamicResolution = true;
		component.allowDeepLearningSuperSampling = true;
		component.deepLearningSuperSamplingUseCustomQualitySettings = true;
		component.deepLearningSuperSamplingQuality = 0u;
		AppGame.Instance.percentValue = 75f;
		component.renderingPathCustomFrameSettingsOverrideMask.mask[13u] = true;
		component.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.Refraction, value: true);
	}

	public static void SetDynamicRes(GameSaving.CustomSetting customSetting, HDAdditionalCameraData additionalCameraData, GameSaving.PIC_QUALITY quality)
	{
		if (HDDynamicResolutionPlatformCapabilities.DLSSDetected)
		{
			return;
		}
		foreach (TodStruct todStruct in WorldManager.Instance.m_TodStructList)
		{
			todStruct.tod.m_cameraSettings.m_dynamicResolution = customSetting.m_DynamicRes != 0;
		}
		HDAdditionalCameraData component = Camera.main.GetComponent<HDAdditionalCameraData>();
		if (customSetting.m_DynamicRes == 0)
		{
			component.allowDynamicResolution = false;
			return;
		}
		component.allowDynamicResolution = true;
		component.allowDeepLearningSuperSampling = false;
		switch (quality)
		{
		case GameSaving.PIC_QUALITY.PQ_LOW:
			AppGame.Instance.percentValue = 75f;
			break;
		case GameSaving.PIC_QUALITY.PQ_MIDDLE:
			AppGame.Instance.percentValue = 83f;
			break;
		default:
			AppGame.Instance.percentValue = 90f;
			break;
		}
	}

	public static void SetTerrainQuality(Terrain terrain, GameSaving.PIC_QUALITY quality)
	{
		if (AppGame.Instance.m_DefaultConstPic == GameSaving.PIC_QUALITY.PQ_LOW || AppGame.Instance.m_DefaultConstPic == GameSaving.PIC_QUALITY.PQ_MIDDLE)
		{
			if (quality < GameSaving.PIC_QUALITY.PQ_MIDDLE)
			{
				quality = GameSaving.PIC_QUALITY.PQ_MIDDLE;
			}
		}
		else if (AppGame.Instance.m_DefaultConstPic == GameSaving.PIC_QUALITY.PQ_HIGH && quality < GameSaving.PIC_QUALITY.PQ_HIGH)
		{
			quality = GameSaving.PIC_QUALITY.PQ_HIGH;
		}
		CompleteTerrainShader component = terrain.gameObject.GetComponent<CompleteTerrainShader>();
		if (component.Profile == null)
		{
			return;
		}
		switch (quality)
		{
		case GameSaving.PIC_QUALITY.PQ_ULTRA:
			terrain.materialTemplate.shader = Shader.Find("CTS/HDRP/CTS Terrain Shader Advanced");
			if (component != null)
			{
				component.Profile.m_globalBasemapDistance = 45f;
			}
			terrain.basemapDistance = 45f;
			break;
		case GameSaving.PIC_QUALITY.PQ_HIGH:
			terrain.materialTemplate.shader = Shader.Find("CTS/HDRP/CTS Terrain Shader Basic");
			if (component != null)
			{
				component.Profile.m_globalBasemapDistance = 30f;
			}
			terrain.basemapDistance = 30f;
			break;
		case GameSaving.PIC_QUALITY.PQ_MIDDLE:
			terrain.materialTemplate.shader = Shader.Find("CTS/HDRP/CTS Terrain Shader Basic");
			if (component != null)
			{
				component.Profile.m_globalBasemapDistance = 0f;
			}
			terrain.basemapDistance = 0f;
			break;
		case GameSaving.PIC_QUALITY.PQ_LOW:
			terrain.materialTemplate.shader = Shader.Find("CTS/HDRP/CTS Terrain Shader Lite");
			if (component != null)
			{
				component.Profile.m_globalBasemapDistance = 0f;
			}
			terrain.basemapDistance = 0f;
			break;
		}
	}

	public static void SetPictureQuality(GameSaving.PIC_QUALITY quality, bool isCustom = false, GameSaving.CustomSetting customSetting = default(GameSaving.CustomSetting))
	{
		if (!isCustom)
		{
			customSetting.m_HuanJingGuangZheBi = GetDefaultAOByQuality(quality);
			customSetting.m_JieChuYinYing = GetDefaultCantactShadowByQuality(quality);
			customSetting.m_PingMuQuanJuGuangZhao = GetDefaultGIByQuality(quality);
			customSetting.m_YinYingZhiLiang = GetDefaultShadowQualityByQuality(quality);
			customSetting.m_KangJuChi = GetDefaultAntialiasingByQuality(quality);
			customSetting.m_VSync = GetDefaultVSyncByQuality(quality);
			customSetting.m_DLSS = GetDefaultDLSSByQuality(quality);
			customSetting.m_DynamicRes = GetDefaultDynamicResByQuality(quality);
		}
		PlayerController.Instance?.SetMagicaCloth(GameSaving.Instance.m_OpenMagicCloth == 1);
		GameObject gameObject = GameObject.Find("Directional Light");
		if (gameObject != null)
		{
			HDAdditionalLightData component = gameObject.GetComponent<HDAdditionalLightData>();
			if (component != null)
			{
				if (customSetting.m_YinYingZhiLiang == 0)
				{
					component.SetShadowResolutionLevel(3);
				}
				else if (customSetting.m_YinYingZhiLiang == 1)
				{
					component.SetShadowResolutionLevel(2);
				}
				else if (customSetting.m_YinYingZhiLiang == 2)
				{
					component.SetShadowResolutionLevel(1);
				}
				else if (customSetting.m_YinYingZhiLiang == 3)
				{
					component.SetShadowResolutionLevel(0);
				}
			}
		}
		Terrain[] array = Resources.FindObjectsOfTypeAll<Terrain>();
		for (int i = 0; i < array.Length; i++)
		{
			SetTerrainQuality(array[i], quality);
		}
		if (!(Camera.main != null))
		{
			return;
		}
		HDAdditionalCameraData component2 = Camera.main.GetComponent<HDAdditionalCameraData>();
		GameObject gameObject2 = GameObject.Find("Sky and Fog Volume");
		GameObject gameObject3 = GameObject.Find("HDRP");
		if (gameObject3 != null)
		{
			Volume[] componentsInChildren = gameObject3.GetComponentsInChildren<Volume>();
			foreach (Volume volume in componentsInChildren)
			{
				if (volume != null)
				{
					VolumeProfile sharedProfile = volume.sharedProfile;
					SetGIAndAO(customSetting, component2, sharedProfile);
					if (sharedProfile.TryGet<UnityEngine.Rendering.HighDefinition.Bloom>(out var component3))
					{
						component3.active = false;
					}
				}
			}
		}
		foreach (TodStruct todStruct in WorldManager.Instance.m_TodStructList)
		{
			if (todStruct.tod != null && todStruct.todVolumeProfile != null && todStruct.todVolumeProfile.TryGet<UnityEngine.Rendering.HighDefinition.Bloom>(out var component4))
			{
				component4.quality.value = 0;
			}
		}
		if (gameObject2 != null && gameObject2.TryGetComponent<Volume>(out var component5) && component5.sharedProfile.TryGet<UnityEngine.Rendering.HighDefinition.Bloom>(out var component6))
		{
			component6.active = false;
		}
		GameObject gameObject4 = GameObject.Find("Scene PostProcess");
		SetDLSS(customSetting, component2, quality);
		SetDynamicRes(customSetting, component2, quality);
		foreach (TodStruct todStruct2 in WorldManager.Instance.m_TodStructList)
		{
			VolumeProfile todVolumeProfile = todStruct2.todVolumeProfile;
			if (todVolumeProfile == null)
			{
				continue;
			}
			switch (quality)
			{
			case GameSaving.PIC_QUALITY.PQ_ULTRA:
			{
				SetAntialiasing(customSetting, component2, todVolumeProfile);
				component2.SMAAQuality = HDAdditionalCameraData.SMAAQualityLevel.High;
				SetGIAndAO(customSetting, component2, todVolumeProfile);
				SetCantactShadow(customSetting, component2, todVolumeProfile);
				SetVSync(customSetting, component2, todVolumeProfile);
				if (todVolumeProfile.TryGet<HDShadowSettings>(out var component22))
				{
					component22.active = true;
					component22.maxShadowDistance.value = 100f;
					component22.cascadeShadowSplit2.value = 0.3f;
					component22.cascadeShadowSplit1.value = 0.2f;
					component22.cascadeShadowSplit0.value = 0.1f;
				}
				if (todVolumeProfile.TryGet<ScreenSpaceReflection>(out var component23))
				{
					component23.active = true;
				}
				if (todVolumeProfile.TryGet<ScreenSpaceRefraction>(out var component24))
				{
					component24.active = true;
				}
				if (todVolumeProfile.TryGet<ShadowsMidtonesHighlights>(out var component25))
				{
					component25.active = true;
				}
				if (todVolumeProfile.TryGet<LiftGammaGain>(out var component26))
				{
					component26.active = true;
				}
				if (todVolumeProfile.TryGet<UnityEngine.Rendering.HighDefinition.DepthOfField>(out var component27))
				{
					component27.active = false;
				}
				if (todVolumeProfile.TryGet<ChromaticAberration>(out var component28))
				{
					component28.active = false;
				}
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[34u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.ScreenSpaceShadows, value: true);
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[94u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.TransparentSSR, value: false);
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[28u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.Volumetrics, value: true);
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[95u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.SSGI, value: false);
				SetDLSS(customSetting, component2, quality);
				SetDynamicRes(customSetting, component2, quality);
				break;
			}
			case GameSaving.PIC_QUALITY.PQ_HIGH:
			{
				SetAntialiasing(customSetting, component2, todVolumeProfile);
				component2.SMAAQuality = HDAdditionalCameraData.SMAAQualityLevel.Medium;
				SetGIAndAO(customSetting, component2, todVolumeProfile);
				SetCantactShadow(customSetting, component2, todVolumeProfile);
				SetVSync(customSetting, component2, todVolumeProfile);
				if (todVolumeProfile.TryGet<HDShadowSettings>(out var component29))
				{
					component29.active = true;
					component29.maxShadowDistance.value = 100f;
					component29.cascadeShadowSplit2.value = 0.3f;
					component29.cascadeShadowSplit1.value = 0.2f;
					component29.cascadeShadowSplit0.value = 0.1f;
				}
				if (todVolumeProfile.TryGet<ScreenSpaceReflection>(out var component30))
				{
					component30.active = false;
				}
				if (todVolumeProfile.TryGet<ScreenSpaceRefraction>(out var component31))
				{
					component31.active = false;
				}
				if (todVolumeProfile.TryGet<ShadowsMidtonesHighlights>(out var component32))
				{
					component32.active = true;
				}
				if (todVolumeProfile.TryGet<LiftGammaGain>(out var component33))
				{
					component33.active = true;
				}
				if (todVolumeProfile.TryGet<UnityEngine.Rendering.HighDefinition.DepthOfField>(out var component34))
				{
					component34.active = false;
				}
				if (todVolumeProfile.TryGet<ChromaticAberration>(out var component35))
				{
					component35.active = false;
				}
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[34u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.ScreenSpaceShadows, value: false);
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[94u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.TransparentSSR, value: false);
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[28u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.Volumetrics, value: true);
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[95u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.SSGI, value: false);
				SetDLSS(customSetting, component2, quality);
				SetDynamicRes(customSetting, component2, quality);
				break;
			}
			case GameSaving.PIC_QUALITY.PQ_MIDDLE:
			{
				SetAntialiasing(customSetting, component2, todVolumeProfile);
				component2.SMAAQuality = HDAdditionalCameraData.SMAAQualityLevel.Low;
				SetGIAndAO(customSetting, component2, todVolumeProfile);
				if (todVolumeProfile.TryGet<HDShadowSettings>(out var component15))
				{
					component15.active = true;
					component15.maxShadowDistance.value = 70f;
					component15.cascadeShadowSplit2.value = 0.42857143f;
					component15.cascadeShadowSplit1.value = 0.2857143f;
					component15.cascadeShadowSplit0.value = 1f / 7f;
				}
				SetCantactShadow(customSetting, component2, todVolumeProfile);
				SetVSync(customSetting, component2, todVolumeProfile);
				if (todVolumeProfile.TryGet<ScreenSpaceReflection>(out var component16))
				{
					component16.active = false;
				}
				if (todVolumeProfile.TryGet<ScreenSpaceRefraction>(out var component17))
				{
					component17.active = false;
				}
				if (todVolumeProfile.TryGet<ShadowsMidtonesHighlights>(out var component18))
				{
					component18.active = true;
				}
				if (todVolumeProfile.TryGet<LiftGammaGain>(out var component19))
				{
					component19.active = true;
				}
				if (todVolumeProfile.TryGet<UnityEngine.Rendering.HighDefinition.DepthOfField>(out var component20))
				{
					component20.active = false;
				}
				if (todVolumeProfile.TryGet<ChromaticAberration>(out var component21))
				{
					component21.active = false;
				}
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[34u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.ScreenSpaceShadows, value: false);
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[94u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.TransparentSSR, value: false);
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[28u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.Volumetrics, value: true);
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[95u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.SSGI, value: false);
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[46u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.SubsurfaceScattering, value: false);
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[79u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.VolumetricClouds, value: false);
				SetDLSS(customSetting, component2, quality);
				SetDynamicRes(customSetting, component2, quality);
				break;
			}
			case GameSaving.PIC_QUALITY.PQ_LOW:
			{
				SetAntialiasing(customSetting, component2, todVolumeProfile);
				component2.SMAAQuality = HDAdditionalCameraData.SMAAQualityLevel.Low;
				SetGIAndAO(customSetting, component2, todVolumeProfile);
				SetCantactShadow(customSetting, component2, todVolumeProfile);
				SetVSync(customSetting, component2, todVolumeProfile);
				if (todVolumeProfile.TryGet<HDShadowSettings>(out var component7))
				{
					component7.active = true;
					component7.maxShadowDistance.value = 70f;
					component7.cascadeShadowSplit2.value = 0.42857143f;
					component7.cascadeShadowSplit1.value = 0.2857143f;
					component7.cascadeShadowSplit0.value = 0.1f;
				}
				if (todVolumeProfile.TryGet<ContactShadows>(out var component8))
				{
					component8.active = false;
				}
				if (todVolumeProfile.TryGet<ScreenSpaceReflection>(out var component9))
				{
					component9.active = false;
				}
				if (todVolumeProfile.TryGet<ScreenSpaceRefraction>(out var component10))
				{
					component10.active = false;
				}
				if (todVolumeProfile.TryGet<ShadowsMidtonesHighlights>(out var component11))
				{
					component11.active = false;
				}
				if (todVolumeProfile.TryGet<LiftGammaGain>(out var component12))
				{
					component12.active = false;
				}
				if (todVolumeProfile.TryGet<UnityEngine.Rendering.HighDefinition.DepthOfField>(out var component13))
				{
					component13.active = false;
				}
				if (todVolumeProfile.TryGet<ChromaticAberration>(out var component14))
				{
					component14.active = false;
				}
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[34u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.ScreenSpaceShadows, value: false);
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[94u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.TransparentSSR, value: false);
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[28u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.Volumetrics, value: true);
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[95u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.SSGI, value: false);
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[46u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.SubsurfaceScattering, value: false);
				component2.renderingPathCustomFrameSettingsOverrideMask.mask[79u] = true;
				component2.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.VolumetricClouds, value: false);
				SetDLSS(customSetting, component2, quality);
				SetDynamicRes(customSetting, component2, quality);
				break;
			}
			}
		}
		if (gameObject4 != null && gameObject4.TryGetComponent<Volume>(out var component36))
		{
			_ = component36.sharedProfile;
		}
	}

	public static Vector3 PolarCoordinates(Vector3 point, float angle, float length)
	{
		float x = point.x + length * Mathf.Cos(angle * MathF.PI / 180f);
		float z = point.z + length * Mathf.Sin(angle * MathF.PI / 180f);
		float y = point.y;
		return new Vector3(x, y, z);
	}

	public static List<Vector3> GetLinePosByPoint(Vector3 _basePos, float _angle, float _baseDistance, float _distance, float _maxcount, float _count)
	{
		List<Vector3> list = new List<Vector3>();
		float num = _baseDistance;
		float num2 = _angle + 90f;
		float num3 = 0f;
		Vector3 point = PolarCoordinates(_basePos, _angle, num);
		int num4 = 0;
		bool flag = false;
		for (int i = 0; (float)i < _count; i++)
		{
			if ((float)num4 >= _maxcount)
			{
				num += _distance;
				point = PolarCoordinates(_basePos, _angle, num);
				num4 = 0;
				num3 = 0f;
			}
			if (flag)
			{
				num3 += 1f;
			}
			flag = !flag;
			float angle = num2 + (float)(flag ? 180 : 0);
			Vector3 item = PolarCoordinates(point, angle, num3);
			list.Add(item);
			num4++;
		}
		return list;
	}

	public static int GetBlockIndexByPos(Vector3 pos)
	{
		return (int)pos.x / 50 * 100 + (int)pos.z / 50;
	}

	public static int GetColorQualityByAttriType(AttriType attriType)
	{
		int result = 0;
		switch (attriType)
		{
		case AttriType.YuanQi:
		case AttriType.GenGu:
		case AttriType.JinGu:
		case AttriType.NeiXi:
		case AttriType.TiPo:
		case AttriType.JingShen:
		case AttriType.ShenFa:
		case AttriType.ZhuanZhu:
			result = 1;
			break;
		case AttriType.ZhuXin:
		case AttriType.YuXin:
		case AttriType.YaoHai:
		case AttriType.HuaJie:
		case AttriType.Yin:
		case AttriType.Yang:
		case AttriType.Gang:
		case AttriType.Rou:
		case AttriType.Du:
		case AttriType.Hit:
		case AttriType.Dodge:
			result = 2;
			break;
		}
		return result;
	}

	public static string GetQualityColorStr(int quality, ColorType colorType = ColorType.CZX)
	{
		string result = "<color=#E4F5E8>{0}</color>";
		switch (colorType)
		{
		case ColorType.CZX:
			switch (quality)
			{
			case 0:
				result = "<color=#E4F5E8>{0}</color>";
				break;
			case 1:
				result = "<color=#3AD67C>{0}</color>";
				break;
			case 2:
				result = "<color=#5DBCF3>{0}</color>";
				break;
			case 3:
				result = "<color=#BA7EFE>{0}</color>";
				break;
			case 4:
				result = "<color=#FFDA5A>{0}</color>";
				break;
			case 5:
				result = "<color=#FF0000>{0}</color>";
				break;
			case 6:
				result = "<color=#FF0000>{0}</color>";
				break;
			}
			break;
		case ColorType.XJ:
			switch (quality)
			{
			case 0:
				result = "<color=#E4F5E8>{0}</color>";
				break;
			case 1:
				result = "<color=#3AD67C>{0}</color>";
				break;
			case 2:
				result = "<color=#5DBCF3>{0}</color>";
				break;
			case 3:
				result = "<color=#BA7EFE>{0}</color>";
				break;
			case 4:
				result = "<color=#FFDA5A>{0}</color>";
				break;
			case 5:
				result = "<color=#E4F5E8>{0}</color>";
				break;
			case 6:
				result = "<color=#FF0000>{0}</color>";
				break;
			}
			break;
		}
		return result;
	}

	public static GameObject GetGameobjectByName(Transform transform, string name)
	{
		Transform transform2 = FindChildRecursive(transform, name);
		if (transform2 == null)
		{
			return null;
		}
		return transform2.gameObject;
	}

	public static void TraverseAllGameObjects(Scene scene, Func<GameObject, bool> callBack)
	{
		using (m_PreSceneAwake.Auto())
		{
			if (scene.IsValid())
			{
				GameObject[] rootGameObjects = scene.GetRootGameObjects();
				for (int i = 0; i < rootGameObjects.Length; i++)
				{
					TraverseGameObjectRecursive(rootGameObjects[i], callBack);
				}
			}
		}
	}

	public static void TraverseGameObjectRecursive(GameObject obj, Func<GameObject, bool> action)
	{
		if (obj == null || (action != null && action(obj)))
		{
			return;
		}
		Transform transform = obj.transform;
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child != null)
			{
				TraverseGameObjectRecursive(child.gameObject, action);
			}
		}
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

	public static Transform FindChild(Transform t, string name)
	{
		return t.Find(name);
	}

	public static Vector3 RotatePointAroundPivot(Vector3 point, Vector3 pivot, float angle)
	{
		Vector3 vector = point - pivot;
		return Quaternion.AngleAxis(angle, Vector3.up) * vector + pivot;
	}

	public static void HDRPLightToURPLight(GameObject gameObject, uint lightLayer)
	{
	}

	public static void HDRPLightToURPLight(Light light, uint lightLayer)
	{
	}

	public static float GetPointToLineDistance(Vector3 point, Vector3 start, Vector3 end)
	{
		Vector3 vector = point - start;
		Vector3 onNormal = end - start;
		Vector3 vector2 = Vector3.Project(vector, onNormal);
		return (vector - vector2).magnitude;
	}

	public static T FindChildrecursive<T>(Transform t) where T : MonoBehaviour
	{
		if (t.GetComponent<T>() != null)
		{
			return t.GetComponent<T>();
		}
		T val = null;
		foreach (Transform item in t)
		{
			val = FindChildrecursive<T>(item);
			if (val != null)
			{
				return val;
			}
		}
		return null;
	}

	public static int GetNumCounter(int num)
	{
		return num.ToString().Length;
	}

	public static string GetEntityName(NpcEntity npcEntity)
	{
		if (npcEntity is PlayerEntity)
		{
			return (npcEntity as PlayerEntity).m_name;
		}
		return npcEntity.GetNpcName();
	}

	public static void InitGameObject(GameObject g)
	{
		g.transform.localPosition = Vector3.zero;
		g.transform.localRotation = Quaternion.identity;
		g.transform.localScale = Vector3.one;
	}

	public static float GetObjDistence(Vector3 go1, Vector3 go2)
	{
		float num = (go1.x - go2.x) * (go1.x - go2.x);
		float num2 = (go1.y - go2.y) * (go1.y - go2.y);
		float num3 = (go1.z - go2.z) * (go1.z - go2.z);
		return num + num2 + num3;
	}

	public static int GetIntFromStr(string _str)
	{
		if (int.TryParse(_str, out var result))
		{
			return result;
		}
		return 0;
	}

	public static float Angle(Vector3 v)
	{
		v.y = 0f;
		v.Normalize();
		float num = Mathf.Asin(v.z) * 57.29578f;
		if (v.x < 0f)
		{
			num = 180f - num;
		}
		if (num < 0f)
		{
			num += 360f;
		}
		return num;
	}

	public static int QuadToSlot(Vector3 direction)
	{
		return (int)(Angle(direction) / 90f) % 4;
	}

	public static int DirectionToSlot(Vector3 direction)
	{
		return (int)(Angle(direction) / 45f) % 8;
	}

	public static void ShuffleList<T>(ref List<T> list)
	{
		System.Random random = new System.Random();
		int num = list.Count;
		while (num > 1)
		{
			num--;
			int index = random.Next(num + 1);
			T value = list[index];
			list[index] = list[num];
			list[num] = value;
		}
	}

	public static string compileStr(string code)
	{
		string text = "";
		text += (char)(code[0] + code.Length);
		for (int i = 1; i < code.Length; i++)
		{
			text += (char)(code[i] + code[i - 1]);
		}
		return text;
	}

	public static string uncompileStr(string code)
	{
		string text = "";
		text += (char)(code[0] - code.Length);
		for (int i = 1; i < code.Length; i++)
		{
			text += (char)(code[i] - text[i - 1]);
		}
		return text;
	}

	public static Sprite GetIconByQua(int quality)
	{
		string text = "Prefab/UISprite/UI_ItemBG_mobile/背包品质";
		text += quality;
		return ResourceManager.Instance.GetSprite(text);
	}

	public static Sprite GetIconByQuaNew(int quality)
	{
		string text = "Prefab/UISprite/UI_ItemBG" + (AppGame.Instance.m_MobileTest ? "_mobile" : "") + "/";
		text = text + "tips_" + quality;
		return ResourceManager.Instance.GetSprite(text);
	}

	public static Sprite GetItemBgByQua(int quality)
	{
		string text = "Prefab/UISprite/UI-ItemDetailNew/";
		text += quality;
		return ResourceManager.Instance.GetSprite(text);
	}

	public static Sprite GetEquipBGByQua(int equipType, int quality = -1)
	{
		string text = "Prefab/UISprite/UI_EquipBGSprite/";
		string text2 = ((quality == -1) ? $"equip_bg_{equipType}" : $"equip_bg_{equipType}_{quality}");
		text += text2;
		return ResourceManager.Instance.GetSprite(text);
	}

	public static Sprite GetDefaultEquipSprite(int equipPart)
	{
		string text = (AppGame.Instance.m_MobileTest ? "_mobile" : "");
		string text2 = "Prefab/UISprite/UI_EquipBGSprite" + text + "/";
		string text3 = $"equip_{equipPart}";
		text2 += text3;
		return ResourceManager.Instance.GetSprite(text2);
	}

	public static Sprite GetIconSprite(IconType iconType, string iconName)
	{
		string text = null;
		Sprite sprite = null;
		if (iconName != null && iconName != "")
		{
			switch (iconType)
			{
			case IconType.IT_ITEM:
				text = "Prefab/UISprite/UI_Item/" + iconName;
				break;
			case IconType.IT_SPELL:
				text = "Prefab/UISprite/UI_Spell_Replace/" + iconName;
				break;
			case IconType.IT_FIGHT:
				text = "Prefab/UISprite/UI_Fight/" + iconName;
				break;
			case IconType.IT_XINFA:
				text = "Prefab/UISprite/UI_Xinfa/" + iconName;
				break;
			case IconType.IT_TAOLU:
				text = "Prefab/UISprite/UI_Taolu/" + iconName;
				break;
			case IconType.IT_TALENT:
				text = "Prefab/UISprite/UI_Talent/" + iconName;
				break;
			case IconType.IT_QUEST:
				text = "Prefab/UISprite/UI_Quest/" + iconName;
				break;
			case IconType.IT_LERAN:
				text = "Prefab/UISprite/UI_Form_Learn/" + iconName;
				break;
			case IconType.IT_LERAN_NEW:
				text = "Prefab/UISprite/UI_Form_Learn_New/" + iconName;
				break;
			case IconType.IT_END:
				text = "Prefab/UISprite/UI_End/" + iconName;
				break;
			case IconType.IT_FONT:
				text = "Prefab/UISprite/UI_Font/" + iconName;
				break;
			case IconType.IT_MAP:
				text = "Prefab/UISprite/UI_Map/" + iconName;
				break;
			case IconType.IT_HEAD:
				if (WorldManager.Instance.m_PlayerEntity != null)
				{
					int.TryParse(iconName, out var result4);
					if (result4 == WorldManager.Instance.m_PlayerEntity.guid)
					{
						iconName = $"{WorldManager.Instance.m_PlayerEntity.modelClothesId}";
					}
				}
				text = "Prefab/UISprite/UI_Head/" + iconName;
				break;
			case IconType.IT_HEAD_MAIL:
				if (WorldManager.Instance.m_PlayerEntity != null)
				{
					int.TryParse(iconName, out var result3);
					if (result3 == WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.clothesId)
					{
						iconName = WorldManager.Instance.m_PlayerEntity.modelClothesId.ToString();
					}
				}
				text = "Prefab/UISprite/UI_Head_Mail/" + iconName;
				break;
			case IconType.IT_GANG_NEW:
				text = "Prefab/UISprite/UI_Gang_New/" + iconName;
				break;
			case IconType.IT_QUESTNEW:
				text = "Prefab/UISprite/UI_QuestNew/" + iconName;
				break;
			case IconType.IT_ROLE_NEW:
				text = "Prefab/UISprite/UI_Form_Role_New/" + iconName;
				break;
			case IconType.IT_FIGHT_NEW:
				text = "Prefab/UISprite/UI_Form_Fight_New/" + iconName;
				break;
			case IconType.IT_GAME_NEW:
				text = "Prefab/UISprite/UI_Form_Game_New/" + iconName;
				break;
			case IconType.IT_JING_MAI:
				text = "Prefab/UISprite/UI_JingMai/" + iconName;
				break;
			case IconType.IT_JING_JIE:
				text = "Prefab/UISprite/UI_JingJie/" + iconName;
				break;
			case IconType.IT_CHATPORTRAIT:
				if (WorldManager.Instance.m_PlayerEntity != null)
				{
					int.TryParse(iconName, out var result2);
					if (result2 == WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.clothesId)
					{
						iconName = WorldManager.Instance.m_PlayerEntity.modelClothesId.ToString();
					}
				}
				text = "Prefab/UISprite/UI_ChatPortrait/" + iconName;
				break;
			case IconType.IT_ARTISTRY:
				text = "Prefab/UISprite/UI_ArtistrySprite/" + iconName;
				break;
			case IconType.IT_AUTOMAT:
				text = "Prefab/UISprite/UI_AutomatSprite/" + iconName;
				break;
			case IconType.IT_LIANZHAO:
				text = "Prefab/UISprite/UI_LianZhao/" + iconName;
				break;
			case IconType.IT_QINGGONG:
				text = "Prefab/UISprite/UI_QingGong/" + iconName;
				break;
			case IconType.IT_WEAPONTYPE:
				text = "Prefab/UISprite/UI_WeaponType/" + iconName;
				break;
			case IconType.IT_QUALITY:
				text = "Prefab/UISprite/UI_Quality/" + iconName;
				break;
			case IconType.IT_QUALITYWROD:
				text = "Prefab/UISprite/UI_QualityWord/" + iconName;
				break;
			case IconType.IT_TEJI:
				text = "Prefab/UISprite/UI_Teji/" + iconName;
				break;
			case IconType.IT_SHOP:
				text = "Prefab/UISprite/UI_ShopType/" + iconName;
				break;
			case IconType.IT_NPCPortrait:
				if (WorldManager.Instance.m_PlayerEntity != null)
				{
					int.TryParse(iconName, out var result);
					if (result == WorldManager.Instance.m_PlayerEntity.guid)
					{
						iconName = $"{result}_{WorldManager.Instance.m_PlayerEntity.modelClothesId}";
					}
				}
				text = "Prefab/UISprite/UI_NPCPortrait/" + iconName;
				break;
			case IconType.IT_NPCDes:
				text = "Prefab/UISprite/UI_NPCDes/" + iconName;
				break;
			case IconType.IT_MI_JI:
				text = "Prefab/UISprite/UI_MiJi/" + iconName;
				break;
			case IconType.IT_INTERACT:
				text = "Prefab/UISprite/UI_Interact/" + iconName;
				break;
			case IconType.IT_JING_MAI_NEW:
				text = "Prefab/UISprite/UI_JingMaiNew/" + iconName;
				break;
			case IconType.IT_MYSTIQUE:
				text = "Prefab/UISprite/UI_Mystique/" + iconName;
				break;
			case IconType.IT_COMMONTIP:
				text = "Prefab/UISprite/UI_CommonTip/" + iconName;
				break;
			case IconType.IT_TELEPORT:
				text = "Prefab/UISprite/UI_Teleport/" + iconName;
				break;
			case IconType.IT_HEAD_QUEST_ICON:
				text = "Prefab/UISprite/UI_HeadQuestIcon/" + iconName;
				break;
			case IconType.IT_XIAYUNLU:
				text = "Prefab/UISprite/UI_XiaYunLu/" + iconName;
				break;
			case IconType.IT_CHARACTER:
				text = "Prefab/UISprite/UI_Character/" + iconName;
				break;
			case IconType.IT_ITEMOTHER:
				text = "Prefab/UISprite/UI_WeaponType/" + iconName;
				break;
			case IconType.IT_YingDao:
				text = ((!WorldManager.Instance.IsShouBing()) ? ("Prefab/UISprite/UI_YingDao/" + iconName) : ("Prefab/UISprite/UI_YingDao/提示-" + iconName));
				break;
			case IconType.IT_MAPICON:
				text = "Prefab/UISprite/UI_MapIcon/" + iconName;
				break;
			case IconType.IT_NanDu:
				text = "Prefab/UISprite/UI_NanDu/" + iconName;
				break;
			case IconType.IT_Shangchengicon:
				text = "Prefab/UISprite/UI-Shangchengicon/" + iconName;
				break;
			case IconType.IT_TOU:
				text = "Prefab/UISprite/UI-TOU/" + iconName;
				break;
			case IconType.IT_DLC:
				text = "Prefab/UISprite/UI_DLC/" + iconName;
				break;
			case IconType.IT_ShiLiArea:
				text = "Prefab/UISprite/ShiLiArea/" + iconName;
				break;
			case IconType.IT_PVE:
				text = "Prefab/UISprite/PVE/" + iconName;
				break;
			case IconType.IT_BuildIcon:
				text = "Prefab/UISprite/UI_BuildHeadicon/" + iconName;
				break;
			case IconType.IT_GamePadTip:
				text = "Prefab/UISprite/GamePadTip/" + iconName;
				break;
			case IconType.IT_JieMi:
				text = "Prefab/UISprite/UI-JieMi/" + iconName;
				break;
			case IconType.IT_GameManual:
				text = "Prefab/UISprite/UI-GameManual/" + iconName;
				break;
			case IconType.IT_FaceModel:
				text = "Prefab/UISprite/UI_FaceModel/" + iconName;
				break;
			case IconType.IT_FileIcon:
				text = "Prefab/UISprite/UI_FileIcon/" + iconName;
				break;
			case IconType.IT_ExpSprite:
				text = "Prefab/UISprite/UI_ExpSprite/" + iconName;
				break;
			case IconType.IT_Epilogue:
				text = "Prefab/UISprite/UI_EpilogueView/" + iconName;
				break;
			}
		}
		if (text != null)
		{
			sprite = ResourceManager.Instance.GetSprite(text);
			if ((bool)sprite)
			{
				return sprite;
			}
			switch (iconType)
			{
			case IconType.IT_ITEM:
			case IconType.IT_FIGHT:
			case IconType.IT_QUEST:
			case IconType.IT_CHATPORTRAIT:
				sprite = ResourceManager.Instance.GetSprite(text);
				break;
			case IconType.IT_HEAD:
				text = "Prefab/UISprite/UI_Head_New/" + iconName;
				sprite = ResourceManager.Instance.GetSprite(text);
				break;
			case IconType.IT_WEAPONTYPE:
				text = "Prefab/UISprite/UI_WeaponType/" + 0;
				break;
			case IconType.IT_QUALITY:
				text = "Prefab/UISprite/UI_Quality/" + iconName;
				break;
			case IconType.IT_QUALITYWROD:
				text = "Prefab/UISprite/UI_QualityWord/" + iconName;
				break;
			default:
				sprite = GetIconSpriteByName(text);
				break;
			}
		}
		if (sprite == null)
		{
			switch (iconType)
			{
			case IconType.IT_HEAD:
			{
				int.TryParse(iconName, out var result7);
				iconName = "default";
				if (NpcPrototypeBase.GetNpcPrototypeBase(result7) != null)
				{
					iconName = ((!HasAttribute(NpcPrototypeBase.GetNpcPrototypeBase(result7).type, 8)) ? "default" : "default_female");
				}
				text = "Prefab/UISprite/UI_Head_New/" + iconName;
				sprite = ResourceManager.Instance.GetSprite(text);
				break;
			}
			case IconType.IT_HEAD_MAIL:
			{
				int.TryParse(iconName, out var result6);
				iconName = "default";
				NpcPrototypeBase npcPrototypeBase2 = NpcPrototypeBase.GetNpcPrototypeBase(result6);
				if (npcPrototypeBase2 != null)
				{
					iconName = ((!HasAttribute(npcPrototypeBase2.type, 8)) ? "default" : "default_female");
				}
				text = "Prefab/UISprite/UI_Head_Mail/" + iconName;
				sprite = ResourceManager.Instance.GetSprite(text);
				break;
			}
			case IconType.IT_GANG_NEW:
				text = "Prefab/UISprite/UI_Gang_New/gang_default";
				sprite = ResourceManager.Instance.GetSprite(text);
				break;
			case IconType.IT_CHATPORTRAIT:
			{
				int.TryParse(iconName, out var result8);
				iconName = "default";
				NpcPrototypeBase npcPrototypeBase3 = NpcPrototypeBase.GetNpcPrototypeBase(result8);
				if (npcPrototypeBase3 != null)
				{
					iconName = ((!HasAttribute(npcPrototypeBase3.type, 8)) ? "default" : "default_female");
				}
				text = "Prefab/UISprite/UI_ChatPortrait/" + iconName;
				break;
			}
			case IconType.IT_NPCPortrait:
			{
				int.TryParse(iconName, out var result5);
				iconName = "default";
				NpcPrototypeBase npcPrototypeBase = NpcPrototypeBase.GetNpcPrototypeBase(result5);
				if (npcPrototypeBase != null)
				{
					iconName = ((!HasAttribute(npcPrototypeBase.type, 8)) ? "default" : "default_female");
				}
				text = "Prefab/UISprite/UI_NPCPortrait/" + iconName;
				break;
			}
			case IconType.IT_QUALITY:
				text = "Prefab/UISprite/UI_Quality/" + iconName;
				break;
			case IconType.IT_QUALITYWROD:
				text = "Prefab/UISprite/UI_QualityWord/" + iconName;
				break;
			case IconType.IT_WEAPONTYPE:
				text = "Prefab/UISprite/UI_WeaponType/" + iconName;
				break;
			case IconType.IT_NPCDes:
				text = "Prefab/UISprite/UI_NPCDes/1";
				break;
			}
			if (iconType == IconType.IT_HEAD || iconType == IconType.IT_CHATPORTRAIT || iconType == IconType.IT_QUALITY || iconType == IconType.IT_QUALITYWROD || iconType == IconType.IT_WEAPONTYPE || iconType == IconType.IT_NPCPortrait)
			{
				if (sprite == null)
				{
					sprite = ResourceManager.Instance.GetSprite(text);
				}
			}
			else if (sprite == null)
			{
				sprite = GetIconSpriteByName(text);
			}
		}
		return sprite;
	}

	private static Sprite GetIconSpriteByName(string pathName)
	{
		return ResourceManager.Instance.GetIconSpriteByName(pathName);
	}

	public static Texture2D GetTexture(Sprite sprite)
	{
		Texture2D texture2D = null;
		if (sprite.texture.isReadable)
		{
			Texture2D texture2D2 = new Texture2D(sprite.texture.width, sprite.texture.height);
			texture2D2.SetPixels32(sprite.texture.GetPixels32());
			texture2D2.Apply();
			texture2D = new Texture2D((int)sprite.textureRect.width, (int)sprite.textureRect.height);
			Color[] pixels = texture2D2.GetPixels((int)sprite.textureRect.x, (int)sprite.textureRect.y, (int)sprite.textureRect.width, (int)sprite.textureRect.height);
			texture2D.SetPixels(pixels);
			texture2D.Apply();
		}
		else
		{
			texture2D = sprite.texture;
		}
		texture2D.name = sprite.name;
		return texture2D;
	}

	public static bool IsPointerOverUIObject(Vector2 screenPosition, GameObject go = null)
	{
		if (EventSystem.current == null)
		{
			return false;
		}
		if (_pointerEventData == null)
		{
			_pointerEventData = new PointerEventData(EventSystem.current);
		}
		else
		{
			_pointerEventData.Reset();
		}
		_pointerEventData.position = screenPosition;
		_raycastResults.Clear();
		EventSystem.current.RaycastAll(_pointerEventData, _raycastResults);
		if (_raycastResults.Count > 0 && go != null)
		{
			return _raycastResults[0].gameObject == go;
		}
		return _raycastResults.Count > 0;
	}

	public static T ExtAddComp<T>(GameObject go) where T : Component
	{
		T component = go.GetComponent<T>();
		if (component != null)
		{
			return component;
		}
		return go.AddComponent<T>();
	}

	public static void ExtDestroyComp<T>(GameObject go) where T : Component
	{
		T component = go.GetComponent<T>();
		if (null != component)
		{
			UnityEngine.Object.Destroy(component);
		}
	}

	public static void SetUIPosWithUnitTop2d(RectTransform uiRectTrans, long guid, UnitPosType unitPosType, Vector2 offsetPixel)
	{
		UnitController unit = WorldManager.Instance.GetUnit(guid);
		if (!(unit == null) && !(Camera.main == null) && !(Camera.main.gameObject == null))
		{
			Vector3 zero = Vector3.zero;
			Vector3 vector = Vector3.zero;
			switch (unitPosType)
			{
			case UnitPosType.UNIT_TOP:
				vector = unit.m_PosOffsetTop;
				break;
			case UnitPosType.UNIT_SELF:
				vector = unit.m_PosOffsetSelf;
				break;
			case UnitPosType.UNIT_BOTTOM:
				vector = unit.m_PosTopOffBottom;
				break;
			}
			zero = unit.transform.position + vector;
			uiRectTrans.anchoredPosition = Camera.main.GetComponent<Camera>().WorldToScreenPoint(zero) - new Vector3((float)Screen.width / 2f, (float)Screen.height / 2f);
			uiRectTrans.anchoredPosition += offsetPixel;
		}
	}

	public static void SetUIPosWithUnitTop3d(RectTransform uiRectTrans, long guid, UnitPosType unitPosType, Vector2 offsetPixel)
	{
		UnitController unit = WorldManager.Instance.GetUnit(guid);
		if (unit == null || Camera.main == null || Camera.main.gameObject == null)
		{
			return;
		}
		Vector3 zero = Vector3.zero;
		Vector3 vector = Vector3.zero;
		switch (unitPosType)
		{
		case UnitPosType.UNIT_TOP:
			vector = unit.m_PosOffsetTop;
			break;
		case UnitPosType.UNIT_SELF:
			vector = unit.m_PosOffsetSelf;
			break;
		case UnitPosType.UNIT_BOTTOM:
			vector = unit.m_PosTopOffBottom;
			break;
		}
		float num = (Vector3.Distance(unit.transform.position, Camera.main.gameObject.transform.position) - 0.7f) * 0.01f;
		num = (Camera.main.WorldToScreenPoint(unit.transform.position).z - Camera.main.nearClipPlane) * 0.01f;
		num *= (float)Screen.width / 2436f;
		if (guid == 1)
		{
			if (num >= 0.06f)
			{
				num = 0.06f;
			}
			if (num <= 0.025f)
			{
				num = 0.025f;
			}
		}
		else if (num <= 0f)
		{
			num = 0f;
		}
		uiRectTrans.localScale = new Vector3(num, num, num);
		zero = unit.transform.position + vector;
		zero.y += offsetPixel.y;
		zero.y -= num * 3f;
		zero.y += 2f;
		uiRectTrans.position = zero;
	}

	public static void PopDefinePaoPao(int roleId, int chatlangid = 0)
	{
	}

	private static int SM_FIValue(int guid, int affectedSpellId, int paramIndex, int baseValue)
	{
		if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity))
		{
			return baseValue;
		}
		if (npcEntity.m_UnitController == null)
		{
			return baseValue;
		}
		int value = 0;
		if (((Dictionary<int, int>)null).TryGetValue(paramIndex, out value))
		{
			return value + baseValue;
		}
		return baseValue;
	}

	public static List<int> GetSM_EffectIdList(int guid, int spellId, bool mbIncoudZero = false, bool mbIncludeGuantong = true, bool mbSpellUpJingJie = false, bool _calNextJingjie = false)
	{
		List<int> result = new List<int>();
		SpellPrototype.GetSpellProtype(spellId);
		return result;
	}

	public static void SetChildrenButtonInteractable(Transform parent, bool mbInteractable)
	{
		if (!(parent == null))
		{
			SetButtonInteractableRecursive(parent, mbInteractable);
		}
	}

	private static void SetButtonInteractableRecursive(Transform trans, bool mbInteractable)
	{
		Button component = trans.GetComponent<Button>();
		if (component != null)
		{
			component.interactable = mbInteractable;
		}
		for (int i = 0; i < trans.childCount; i++)
		{
			SetButtonInteractableRecursive(trans.GetChild(i), mbInteractable);
		}
	}

	public static string String2Uni(string value)
	{
		byte[] bytes = Encoding.Unicode.GetBytes(value);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < bytes.Length; i += 2)
		{
			stringBuilder.AppendFormat("u{0}{1}", bytes[i + 1].ToString("x").PadLeft(2, '0'), bytes[i].ToString("x").PadLeft(2, '0'));
		}
		return stringBuilder.ToString();
	}

	public static string Uni2String(string unicode)
	{
		string text = "";
		string[] array = unicode.Split('u');
		for (int i = 1; i < array.Length; i++)
		{
			text += (char)int.Parse(array[i], NumberStyles.HexNumber);
		}
		return text;
	}

	[Obsolete]
	public static long PlayEffect(long guid, string sfxStr)
	{
		long num = -1L;
		UnitController unit = WorldManager.Instance.GetUnit(guid);
		if (unit == null)
		{
			return num;
		}
		if (sfxStr == "")
		{
			return num;
		}
		string[] array = sfxStr.Split('|');
		if (sfxStr != "" && array.Length == 3)
		{
			string effectName = array[0];
			GameObject target = ((!(array[1] == "self")) ? GetGameobjectByName(unit.transform, array[1]) : unit.gameObject);
			bool.TryParse(array[2], out var result);
			num = EffectManager.Instance.PlayEffect(unit, effectName, target, result, isFlush: false, null, -1f);
		}
		if (num == -1)
		{
			DebugManager.ExDebugLogErrorFormat("角色id：{0}的特效：{1}字符串有问题", guid, sfxStr);
		}
		return num;
	}

	public static void DebugEx(object message)
	{
		if (AppGame.Instance != null && AppGame.Instance.debug)
		{
			DebugManager.ExDebugLog(message);
		}
	}

	public static void DebugErrorFormatEx(string format, params object[] args)
	{
		if (AppGame.Instance != null && AppGame.Instance.debug)
		{
			DebugManager.ExDebugLogErrorFormat(format, args);
		}
	}

	public static void LogErrorEx(object message)
	{
		if (AppGame.Instance != null && AppGame.Instance.debug)
		{
			DebugManager.ExDebugLogError(message);
		}
	}

	public static void ClearErrorText(string messageFileName)
	{
		FileInfo fileInfo = new FileInfo($"{Application.persistentDataPath}" + "/" + messageFileName + ".txt");
		if (fileInfo.Exists)
		{
			fileInfo.Delete();
		}
	}

	public static void WriteIntoTxt(string message, string messageFileName)
	{
		FileInfo fileInfo = new FileInfo($"{Application.persistentDataPath}" + "/" + messageFileName + ".txt");
		StreamWriter streamWriter = (fileInfo.Exists ? fileInfo.AppendText() : fileInfo.CreateText());
		streamWriter.WriteLine(message);
		streamWriter.Flush();
		streamWriter.Dispose();
		streamWriter.Close();
	}

	public static List<UIItemData> SortItemList(List<UIItemData> _origItemDataList, bool _mbItem)
	{
		List<UIItemData> list = new List<UIItemData>();
		Dictionary<int, List<UIItemData>> dictionary = new Dictionary<int, List<UIItemData>>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < _origItemDataList.Count; i++)
		{
			ItemPrototype itemPrototype = null;
			if (_mbItem)
			{
				if (!(_origItemDataList[i] is Item item))
				{
					continue;
				}
				itemPrototype = item.GetItemPro();
			}
			else
			{
				if (!(_origItemDataList[i] is ShopItemData shopItemData))
				{
					continue;
				}
				ShopProto infoById = ShopProto.GetInfoById(shopItemData.id);
				if (infoById == null)
				{
					continue;
				}
				itemPrototype = ItemPrototype.GetItemPrototype(infoById.itemid);
			}
			if (itemPrototype != null)
			{
				int weight = itemPrototype.weight;
				if (!dictionary.ContainsKey(weight))
				{
					dictionary.Add(weight, new List<UIItemData>());
					list2.Add(weight);
				}
				dictionary[weight].Add(_origItemDataList[i]);
			}
		}
		for (int j = 0; j < list2.Count; j++)
		{
			int num = j;
			for (int k = j + 1; k < list2.Count; k++)
			{
				if (list2[num] > list2[k])
				{
					num = k;
				}
			}
			if (num != j)
			{
				int value = list2[j];
				list2[j] = list2[num];
				list2[num] = value;
			}
		}
		List<List<UIItemData>> list3 = new List<List<UIItemData>>();
		for (int l = 0; l < list2.Count; l++)
		{
			list3.Add(dictionary[list2[l]]);
		}
		foreach (List<UIItemData> item2 in list3)
		{
			for (int m = 0; m < item2.Count; m++)
			{
				int num2 = m;
				for (int n = m + 1; n < item2.Count; n++)
				{
					if (_mbItem)
					{
						if (((Item)item2[num2]).GetItemPro().quality > ((Item)item2[n]).GetItemPro().quality)
						{
							num2 = n;
						}
					}
					else if (ItemPrototype.GetItemPrototype(ShopProto.GetInfoById(((ShopItemData)item2[num2]).id).itemid).quality > ItemPrototype.GetItemPrototype(ShopProto.GetInfoById(((ShopItemData)item2[n]).id).itemid).quality)
					{
						num2 = n;
					}
				}
				if (num2 != m)
				{
					UIItemData value2 = item2[m];
					item2[m] = item2[num2];
					item2[num2] = value2;
				}
			}
			for (int num3 = 0; num3 < item2.Count; num3++)
			{
				list.Add(item2[num3]);
			}
		}
		return list;
	}

	public static List<UIItemData> SortItems2022_6(List<UIItemData> origin)
	{
		return OptimizedSort(origin);
	}

	public static List<UIItemData> OptimizedSort(List<UIItemData> origin)
	{
		if (origin == null || origin.Count <= 1)
		{
			return origin.ToList();
		}
		return (from x in PrecomputeSortKeys(origin)
			orderby x.Key.type, x.Key.weight, x.Key.subType, x.Key.itemId, x.Key.quality descending
			select x.Item).ToList();
	}

	private static List<(UIItemData Item, SortKey Key)> PrecomputeSortKeys(List<UIItemData> origin)
	{
		List<(UIItemData, SortKey)> list = new List<(UIItemData, SortKey)>(origin.Count);
		foreach (UIItemData item2 in origin)
		{
			Item item = (Item)item2;
			ItemPrototype itemPrototype = item.Proto_NOS();
			ItemEquip equip = ((itemPrototype.type == 1) ? item.GetEquip() : null);
			list.Add((item2, new SortKey
			{
				type = itemPrototype.type,
				weight = itemPrototype.weight,
				subType = GetAdjustedSubType(itemPrototype, equip),
				itemId = itemPrototype.itemId,
				quality = item.m_Quality
			}));
		}
		return list;
	}

	private static int GetAdjustedSubType(ItemPrototype proto, ItemEquip equip)
	{
		if (proto.type == 1 && equip != null)
		{
			return (int)equip.subTypeId;
		}
		if (proto.type == 4)
		{
			return (ItemPrototype._SUB_CLASS)proto.subType switch
			{
				ItemPrototype._SUB_CLASS.SC_RING => -2, 
				ItemPrototype._SUB_CLASS.SC_BELT => -1, 
				ItemPrototype._SUB_CLASS.SC_NECKLACE => 0, 
				_ => proto.subType, 
			};
		}
		return proto.subType;
	}

	public static List<T> RandomSortList<T>(List<T> ListT)
	{
		System.Random random = new System.Random();
		List<T> list = new List<T>();
		foreach (T item in ListT)
		{
			list.Insert(random.Next(list.Count + 1), item);
		}
		return list;
	}

	public static void RandomMuti_WeightingIsRespected_Probabilistic()
	{
		Dictionary<string, int> proDict = new Dictionary<string, int>
		{
			{ "A", 90 },
			{ "B", 10 },
			{ "C", 20 },
			{ "D", 30 }
		};
		Dictionary<string, int> dictionary = new Dictionary<string, int>
		{
			{ "A", 0 },
			{ "B", 0 },
			{ "C", 0 },
			{ "D", 0 }
		};
		int num = 15000;
		int randCount = 1;
		for (int i = 0; i < num; i++)
		{
			List<string> list = RandomMuti(proDict, randCount);
			if (list.Count > 0)
			{
				dictionary[list[0]]++;
			}
		}
		foreach (KeyValuePair<string, int> item in dictionary)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log($"{item.Key} selected {item.Value} times ({(double)item.Value / (double)num:P2})");
			}
		}
	}

	public static List<T> RandomMuti<T>(Dictionary<T, int> m_proDict, int randCount, List<T> ret = null)
	{
		using (sRandomMuti.Auto())
		{
			if (m_proDict == null || m_proDict.Count == 0)
			{
				return ret ?? new List<T>();
			}
			if (randCount >= m_proDict.Count)
			{
				return m_proDict.Keys.ToList();
			}
			List<T> list = ret ?? new List<T>();
			if (randCount <= 0)
			{
				return list;
			}
			List<KeyValuePair<double, T>> list2 = new List<KeyValuePair<double, T>>(randCount);
			foreach (KeyValuePair<T, int> item in m_proDict)
			{
				if (item.Value <= 0)
				{
					continue;
				}
				double num = Math.Pow(rand.NextDouble(), 1.0 / (double)item.Value);
				if (list2.Count < randCount)
				{
					list2.Add(new KeyValuePair<double, T>(num, item.Key));
					if (list2.Count != randCount)
					{
						continue;
					}
					for (int num2 = list2.Count / 2 - 1; num2 >= 0; num2--)
					{
						int num3 = num2;
						while (num3 * 2 + 1 < list2.Count)
						{
							int num4 = num3 * 2 + 1;
							if (num4 + 1 < list2.Count && list2[num4 + 1].Key < list2[num4].Key)
							{
								num4++;
							}
							if (!(list2[num3].Key > list2[num4].Key))
							{
								break;
							}
							KeyValuePair<double, T> value = list2[num3];
							list2[num3] = list2[num4];
							list2[num4] = value;
							num3 = num4;
						}
					}
				}
				else
				{
					if (!(num > list2[0].Key))
					{
						continue;
					}
					list2[0] = new KeyValuePair<double, T>(num, item.Key);
					int num5 = 0;
					while (num5 * 2 + 1 < list2.Count)
					{
						int num6 = num5 * 2 + 1;
						if (num6 + 1 < list2.Count && list2[num6 + 1].Key < list2[num6].Key)
						{
							num6++;
						}
						if (!(list2[num5].Key > list2[num6].Key))
						{
							break;
						}
						KeyValuePair<double, T> value2 = list2[num5];
						list2[num5] = list2[num6];
						list2[num6] = value2;
						num5 = num6;
					}
				}
			}
			for (int i = 0; i < list2.Count; i++)
			{
				list.Add(list2[i].Value);
			}
			return list;
		}
	}

	public static T RandomOne<T>(List<T> list)
	{
		if (list.Count > 0)
		{
			return list[UnityEngine.Random.Range(0, list.Count)];
		}
		return default(T);
	}

	public static long RandomOne(Dictionary<long, int> m_proDict)
	{
		long result = -1L;
		int num = 0;
		foreach (KeyValuePair<long, int> item in m_proDict)
		{
			num += item.Value;
		}
		int num2 = UnityEngine.Random.Range(0, num);
		foreach (KeyValuePair<long, int> item2 in m_proDict)
		{
			if (num2 < item2.Value)
			{
				result = item2.Key;
				break;
			}
			num2 -= item2.Value;
		}
		return result;
	}

	public static int RandomOne(Dictionary<int, int> m_proDict)
	{
		int result = -1;
		int num = 0;
		foreach (KeyValuePair<int, int> item in m_proDict)
		{
			num += item.Value;
		}
		int num2 = UnityEngine.Random.Range(0, num);
		foreach (KeyValuePair<int, int> item2 in m_proDict)
		{
			if (num2 < item2.Value)
			{
				result = item2.Key;
				break;
			}
			num2 -= item2.Value;
		}
		return result;
	}

	public static KeyValuePair<TKey, TValue> GetRandomKeyPairDictionary<TKey, TValue>(Dictionary<TKey, TValue> dir)
	{
		if (dir == null || dir.Count == 0)
		{
			return default(KeyValuePair<TKey, TValue>);
		}
		int num = 0;
		KeyValuePair<TKey, TValue> result = default(KeyValuePair<TKey, TValue>);
		foreach (KeyValuePair<TKey, TValue> item in dir)
		{
			num++;
			if (UnityEngine.Random.Range(0, num) == 0)
			{
				result = item;
			}
		}
		return result;
	}

	public static int GetRandomKey(Dictionary<int, int> dictionary)
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			num += item.Value;
		}
		int num2 = m_random.Next(num) + 1;
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			num2 -= item2.Value;
			if (num2 <= 0)
			{
				return item2.Key;
			}
		}
		return 0;
	}

	public static string NumberToChinese(int number, bool first = true, bool isMonth = false)
	{
		number = Mathf.Max(1, number);
		if (isMonth)
		{
			return LocalStringArray.Months[number - 1];
		}
		return number.ToString();
	}

	public static GameObject ShowSelectPanel(Action<Item> action, Transform parent, List<UIItemData> unselectitems)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("GUI/SelectItemPanel"), parent);
		gameObject.GetComponent<SelectPanel>().OnSelect = action;
		gameObject.GetComponent<SelectPanel>().Grid.DataProvider = unselectitems;
		return gameObject;
	}

	public static float Vector3ToAngle360(Vector3 from, Vector3 to)
	{
		float num = Vector3.Angle(from, to);
		if (!(Vector3.Dot(from, to) >= 0f))
		{
			return 360f - num;
		}
		return num;
	}

	public static bool FindAPointInNav(Vector3 center, out Vector3 result)
	{
		result = Vector3.zero;
		for (float num = 0.1f; num <= 100f; num += 0.1f)
		{
			if (RandomPoint(center, num, out result))
			{
				if (Debuger.EnableLog)
				{
					Debuger.Log("tlks pos:" + result.ToString() + " range:" + num);
				}
				return true;
			}
		}
		return false;
	}

	private static bool RandomPoint(Vector3 center, float range, out Vector3 result)
	{
		for (int i = 0; i < 300; i++)
		{
			if (MoveComponent.GetPositionOnNavMesh(center + UnityEngine.Random.insideUnitSphere * range, out var hitPos, 1f))
			{
				result = hitPos;
				return true;
			}
		}
		result = Vector3.zero;
		return false;
	}

	public static bool GetCanLocatPos(ref Vector3 pos)
	{
		int layerMask = 1;
		RaycastHit[] array = Physics.RaycastAll(pos + new Vector3(0f, 20f, 0f), new Vector3(0f, -1f, 0f), float.PositiveInfinity, layerMask);
		if (array.Length == 1)
		{
			pos = array[0].point;
			return true;
		}
		return false;
	}

	public static Vector3 GetPhyPos(Vector3 pos, bool filterHigher = true)
	{
		Vector3 result = pos;
		int layerMask = 1;
		if (Physics.Raycast(pos + new Vector3(0f, 20f, 0f), new Vector3(0f, -1f, 0f), out var hitInfo, float.PositiveInfinity, layerMask) && (!filterHigher || hitInfo.point.y <= pos.y))
		{
			result = hitInfo.point;
		}
		return result;
	}

	public static float DistancePointLine(Vector3 point, Vector3 lineStart, Vector3 lineEnd)
	{
		Vector3 rhs = point - lineStart;
		Vector3 vector = lineEnd - lineStart;
		float magnitude = vector.magnitude;
		Vector3 vector2 = vector;
		if ((double)magnitude > 9.99999997475243E-07)
		{
			vector2 /= magnitude;
		}
		float num = Mathf.Clamp(Vector3.Dot(vector2, rhs), 0f, magnitude);
		return Vector3.Magnitude(lineStart + vector2 * num - point);
	}

	public static bool GetRandomResult(int suc, int min, int max)
	{
		return UnityEngine.Random.Range(min, max) <= suc;
	}

	public static int RandomInt(int min, int max)
	{
		return UnityEngine.Random.Range(min, max);
	}

	public static float Random(float min, float max)
	{
		return Mathf.Clamp((float)((double)min + m_random.NextDouble() * (double)(max - min)), min, max);
	}

	public static Mesh CreateMesh(float radius, float innerradius, float angledegree, int segments)
	{
		int num = segments * 2 + 2;
		Vector3[] array = new Vector3[num];
		float num3;
		float num2 = (num3 = MathF.PI / 180f * angledegree) / (float)segments;
		for (int i = 0; i < num; i += 2)
		{
			float num4 = Mathf.Cos(num3);
			float num5 = Mathf.Sin(num3);
			array[i] = new Vector3(radius * num4, 0f, radius * num5);
			array[i + 1] = new Vector3(innerradius * num4, 0f, innerradius * num5);
			num3 -= num2;
		}
		int num6 = segments * 6;
		int[] array2 = new int[num6];
		int num7 = 0;
		int num8 = 0;
		while (num7 < num6)
		{
			array2[num7] = num8;
			array2[num7 + 1] = num8 + 3;
			array2[num7 + 2] = num8 + 1;
			array2[num7 + 3] = num8 + 2;
			array2[num7 + 4] = num8 + 3;
			array2[num7 + 5] = num8;
			num7 += 6;
			num8 += 2;
		}
		Vector2[] array3 = new Vector2[num];
		for (int j = 0; j < num; j++)
		{
			array3[j] = new Vector2(array[j].x / radius / 2f + 0.5f, array[j].z / radius / 2f + 0.5f);
		}
		return new Mesh
		{
			vertices = array,
			triangles = array2,
			uv = array3
		};
	}

	public static string GetRealTimeDate2(double mtime)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		num = (int)(mtime / 1440.0);
		num2 = (int)((mtime - (double)((float)num * 1440f)) / 120.0);
		num3 = (int)((mtime - (double)((float)num * 1440f) - (double)((float)num2 * 120f)) / 15.0);
		if (mtime > 1440.0)
		{
			return string.Format(LocalString.shike, num, num2, num3);
		}
		if (mtime > 120.0)
		{
			return string.Format(LocalString.shike2, num2, num3);
		}
		if (mtime > 15.0)
		{
			return string.Format(LocalString.shike3, num3);
		}
		return string.Format(LocalString.shike4);
	}

	public static string GetGameTimeDate(double realTime)
	{
		double num = realTime * (double)mMin + BeginYearMouthDay;
		int number = Mathf.FloorToInt((float)(num / (double)mYear));
		int number2 = Mathf.CeilToInt((float)(num % (double)mYear) / mMouth);
		int number3 = Mathf.CeilToInt((float)(num % (double)mMouth) / mDay);
		int num2 = Mathf.FloorToInt((float)(num % (double)mDay) / mHour);
		num2 = ((num2 != 24) ? num2 : 0);
		return LocalString.jingyan + string.Format(LocalString.year2, NumberToChinese(number)) + NumberToChinese(number2, first: true, isMonth: true) + string.Format(LocalString.day3, NumberToChinese(number3)) + string.Format(LocalString.hour, LocalStringArray.DI_ZHI[num2 / 2]);
	}

	public static void GetGameTimeDate(double realTime, out int year, out int month, out int day)
	{
		double num = realTime * (double)mMin + BeginYearMouthDay;
		year = Mathf.FloorToInt((float)(num / (double)mYear));
		month = Mathf.CeilToInt((float)(num % (double)mYear) / mMouth);
		day = Mathf.CeilToInt((float)(num % (double)mMouth) / mDay);
	}

	public static double GetMainQuestTimeByDate(int year, int month, int day)
	{
		float num = (float)((year - 40) * 360 + (month - 6) * 30 + (day - 4)) - 0.5f;
		if (num < 0f)
		{
			return 0.0;
		}
		return num * mDay / mMin;
	}

	public static string GetGameTerm(double realTime)
	{
		double num = realTime * (double)mMin + BeginYearMouthDay;
		int num2 = Mathf.CeilToInt((float)(num % (double)mYear) / mMouth);
		int num3 = Mathf.CeilToInt((float)(num % (double)mMouth) / mDay);
		return LocalStringArray.TERMS[Mathf.Clamp((num2 - 1) * 2 + num3 / 15, 0, 23)];
	}

	public static string GetXiaoxiGameTimeDate(double realTime)
	{
		double num = realTime * (double)mMin + (double)(12f * mHour) + (double)(3f * mDay) + (double)(5f * mMouth) + (double)(40f * mYear);
		int number = Mathf.FloorToInt((float)(num / (double)mYear));
		int number2 = Mathf.CeilToInt((float)(num % (double)mYear) / mMouth);
		int number3 = Mathf.CeilToInt((float)(num % (double)mMouth) / mDay);
		Mathf.FloorToInt((float)(num % (double)mDay) / mHour);
		return LocalString.jinyan + string.Format(LocalString.year2, NumberToChinese(number)) + NumberToChinese(number2, first: true, isMonth: true) + string.Format(LocalString.day3, NumberToChinese(number3));
	}

	public static string GetTaskGameTimeDate(double realTime, bool contanHour = true, bool addOriginTIme = true)
	{
		double num = realTime * (double)mMin + (double)(12f * mHour) + (double)(3f * mDay) + (double)(5f * mMouth) + (double)(40f * mYear);
		if (!addOriginTIme)
		{
			num = realTime;
		}
		int number = Mathf.FloorToInt((float)(num / (double)mYear));
		int number2 = Mathf.CeilToInt((float)(num % (double)mYear) / mMouth);
		int number3 = Mathf.CeilToInt((float)(num % (double)mMouth) / mDay);
		int num2 = Mathf.FloorToInt((float)(num % (double)mDay) / mHour);
		string text = "";
		if (contanHour)
		{
			return string.Format(LocalString.year2, NumberToChinese(number)) + NumberToChinese(number2, first: true, isMonth: true) + string.Format(LocalString.day3, NumberToChinese(number3)) + string.Format(LocalString.hour, LocalStringArray.DI_ZHI[num2 / 2]);
		}
		return string.Format(LocalString.year2, NumberToChinese(number)) + NumberToChinese(number2, first: true, isMonth: true) + string.Format(LocalString.day3, NumberToChinese(number3));
	}

	public static string GetRemainTimeDate(float remainTime, bool contanHour = true)
	{
		remainTime *= mMin;
		int num = Mathf.FloorToInt(remainTime / mYear);
		int num2 = Mathf.FloorToInt((remainTime - (float)num * mYear) / mMouth);
		int num3 = Mathf.FloorToInt((remainTime - (float)num * mYear - (float)num2 * mMouth) / mDay);
		int num4 = Mathf.FloorToInt((remainTime - (float)num * mYear - (float)num2 * mMouth - (float)num3 * mDay) / mHour);
		string text = "";
		if (num > 0)
		{
			text += string.Format(LocalString.year2, NumberToChinese(num));
		}
		if (num2 > 0)
		{
			text += NumberToChinese(num2, first: true, isMonth: true);
		}
		if (num3 > 0)
		{
			text += string.Format(LocalString.day3, NumberToChinese(num3));
		}
		if (contanHour && num4 > 0)
		{
			text += string.Format(LocalString.hour, LocalStringArray.DI_ZHI[num4 / 2]);
		}
		return text;
	}

	public static int GetRemainDayCount(double remainTime)
	{
		return Mathf.FloorToInt((float)(remainTime * (double)mMin / (double)mDay));
	}

	public static int GetRemainHourCount(double remainTime)
	{
		return Mathf.FloorToInt((float)(remainTime * (double)mMin / (double)(2f * mHour)));
	}

	public static int GetGameTimeYear(double realTime)
	{
		double num = realTime * (double)mMin + (double)(12f * mHour) + (double)(3f * mDay) + (double)(5f * mMouth) + (double)(40f * mYear);
		int result = Mathf.FloorToInt((float)(num / (double)mYear));
		Mathf.FloorToInt((float)(num % (double)mYear) / mMouth);
		Mathf.FloorToInt((float)(num % (double)mMouth) / mDay);
		Mathf.FloorToInt((float)(num % (double)mDay) / mHour);
		return result;
	}

	public static int GetGameTimeMonth(double realTime)
	{
		double num = realTime * (double)mMin + (double)(12f * mHour) + (double)(3f * mDay) + (double)(5f * mMouth) + (double)(40f * mYear);
		Mathf.FloorToInt((float)(num / (double)mYear));
		int result = Mathf.FloorToInt((float)(num % (double)mYear) / mMouth);
		Mathf.FloorToInt((float)(num % (double)mMouth) / mDay);
		Mathf.FloorToInt((float)(num % (double)mDay) / mHour);
		return result;
	}

	public static int GetGameTimeDay(double realTime)
	{
		double num = realTime * (double)mMin + (double)(12f * mHour) + (double)(3f * mDay) + (double)(5f * mMouth) + (double)(40f * mYear);
		Mathf.FloorToInt((float)(num / (double)mYear));
		Mathf.FloorToInt((float)(num % (double)mYear) / mMouth);
		int result = Mathf.FloorToInt((float)(num % (double)mMouth) / mDay);
		Mathf.FloorToInt((float)(num % (double)mDay) / mHour);
		return result;
	}

	public static int GetGameTimeHour(double realTime)
	{
		double num = realTime * (double)mMin + (double)(12f * mHour) + (double)(3f * mDay) + (double)(5f * mMouth) + (double)(40f * mYear);
		Mathf.FloorToInt((float)(num / (double)mYear));
		Mathf.FloorToInt((float)(num % (double)mYear) / mMouth);
		Mathf.FloorToInt((float)(num % (double)mMouth) / mDay);
		return Mathf.FloorToInt((float)(num % (double)mDay) / mHour);
	}

	public static float GetGameTimeHourF(double realTime)
	{
		double num = realTime * (double)mMin + (double)(12f * mHour) + (double)(3f * mDay) + (double)(5f * mMouth) + (double)(40f * mYear);
		Mathf.FloorToInt((float)(num / (double)mYear));
		Mathf.FloorToInt((float)(num % (double)mYear) / mMouth);
		Mathf.FloorToInt((float)(num % (double)mMouth) / mDay);
		return Mathf.FloorToInt((float)(num % (double)mDay) / mHour);
	}

	public static string GetSkillDes(int attriValue)
	{
		int num = -1;
		string result = string.Empty;
		if (attriValue <= LVL_GRADE[0])
		{
			num = 0;
		}
		else if (attriValue > LVL_GRADE[3])
		{
			num = 4;
		}
		else
		{
			for (int i = 1; i < LVL_GRADE.Length - 1; i++)
			{
				if (attriValue > LVL_GRADE[i - 1] && attriValue <= LVL_GRADE[i])
				{
					num = i;
					break;
				}
			}
		}
		switch (num)
		{
		case -1:
		case 0:
			result = LocalString.RUMEN;
			break;
		case 1:
			result = LocalString.SHANGSHOU;
			break;
		case 2:
			result = LocalString.SHULIAN;
			break;
		case 3:
			result = LocalString.JINGTONG;
			break;
		case 4:
			result = LocalString.ZHUANJING;
			break;
		}
		return result;
	}

	public static int GetSkillLevel(int attriValue)
	{
		int result = -1;
		for (int i = 0; i < LVL_GRADE.Length; i++)
		{
			if (attriValue <= LVL_GRADE[i])
			{
				result = i;
				break;
			}
		}
		if (attriValue > LVL_GRADE[LVL_GRADE.Length - 1])
		{
			result = LVL_GRADE.Length - 1;
		}
		return result;
	}

	public static bool HaveSkillLevel(int attriType)
	{
		if (attriType >= 34)
		{
			return attriType <= 65;
		}
		return false;
	}

	public static AttriType GetAttriTypeByLiveSkillType(LivingType livingType)
	{
		switch (livingType)
		{
		case LivingType.L_ELIXIR:
			return AttriType.LianDan;
		case LivingType.L_SMELT:
			return AttriType.LianQi;
		case LivingType.L_DAB:
			return AttriType.QiaoShou;
		case LivingType.L_SEW:
			return AttriType.FengRen;
		case LivingType.L_WINE:
			return AttriType.NiangJiu;
		case LivingType.L_COOK:
			return AttriType.PenRen;
		case LivingType.L_ORE:
			return AttriType.BianKuang;
		case LivingType.L_HERB:
			return AttriType.CaiYao;
		default:
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("GetAttriTypeByLiveSkillType 没有对应的类型 {0}", livingType);
			}
			return AttriType.LianDan;
		}
	}

	public static float GetRateOfAttriType(AttriType attriType)
	{
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(attriType);
		float num = (float)attriResult * sucRate;
		if (attriResult >= 100)
		{
			return (float)Math.Round(num, 1, MidpointRounding.AwayFromZero);
		}
		return 0f;
	}

	public static int GetTSDByQuaAndLvl(int type, long itemid, int qua = -1, int lvl = -1)
	{
		ItemEquip entry = ItemEquip.GetEntry(itemid);
		if (entry == null)
		{
			return 0;
		}
		int num = 0;
		switch (type)
		{
		case 0:
			num = entry.tenacity;
			break;
		case 1:
			num = entry.sharp;
			break;
		case 2:
			num = entry.durability;
			break;
		}
		if (type == 2)
		{
			return num;
		}
		return num + (qua + lvl) * BASE_INTERVAL;
	}

	public static int[] SplitToIntArray(string src, char split, bool needCheckEmpty = true)
	{
		if (needCheckEmpty && !IsStrAvailable(src))
		{
			return null;
		}
		string[] array = src.Split(split);
		if (array.Length != 0)
		{
			int[] array2 = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				int.TryParse(array[i], out array2[i]);
			}
			return array2;
		}
		return null;
	}

	public static long[] SplitToInt64Array(string src, char split, bool needCheckEmpty = true)
	{
		if (needCheckEmpty && !IsStrAvailable(src))
		{
			return null;
		}
		string[] array = src.Split(split);
		if (array.Length != 0)
		{
			long[] array2 = new long[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				long.TryParse(array[i], out array2[i]);
			}
			return array2;
		}
		return null;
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

	public static List<long> String2IntList64(string src)
	{
		List<long> list = new List<long>();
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

	public static void TransfromAttriDic(ref Dictionary<short, int> srcAttriDic)
	{
		using (sTransfromAttriDic.Auto())
		{
			foreach (KeyValuePair<int, AttributeAdditionInfo> mTemplate in AttributeAdditionInfo.mTemplateList)
			{
				if (srcAttriDic.ContainsKey((short)mTemplate.Value.attType))
				{
					if (srcAttriDic.ContainsKey((short)mTemplate.Value.influenceAtt))
					{
						srcAttriDic[(short)mTemplate.Value.influenceAtt] += srcAttriDic[(short)mTemplate.Value.attType] * mTemplate.Value.additionValue / 100;
					}
					else
					{
						srcAttriDic[(short)mTemplate.Value.influenceAtt] = srcAttriDic[(short)mTemplate.Value.attType] * mTemplate.Value.additionValue / 100;
					}
				}
			}
		}
	}

	public static long GetRandomIDFromLootGroup(List<Loot_items> lootItems)
	{
		long result = -1L;
		long num = 0L;
		float num2 = 0f;
		for (int i = 0; i < lootItems.Count; i++)
		{
			num2 += (float)lootItems[i].chance;
		}
		float num3 = UnityEngine.Random.Range(0f, num2);
		for (int j = 0; j < lootItems.Count; j++)
		{
			if (num3 <= (float)lootItems[j].chance)
			{
				result = lootItems[j].lootItemid;
				WorldManager.Instance.m_PlayerEntity.AddItemLootCount((int)lootItems[j].id);
				break;
			}
			num3 -= (float)lootItems[j].chance;
			num++;
		}
		return result;
	}

	public static int GetFishRodDurability(int level)
	{
		return BASE_FISHRODDURABILITY + (level + 1) * 10;
	}

	public static bool HasOtherViewOpen(bool needCheckJustCloseForm = true)
	{
		if (Form.IsJustCloseForm() && needCheckJustCloseForm)
		{
			return true;
		}
		bool result = false;
		foreach (UILayerStack.FormDecs item in MainUILayer.Instance.StackComLayer)
		{
			if (!(item.form == null))
			{
				FormType formType = item.form.GetFormType();
				if ((uint)(formType - 13) > 3u && formType != FormType.FORM_TYPE_NPCBUBBLECHAT && !item.form.IsClosed())
				{
					result = true;
				}
			}
		}
		return result;
	}

	public static int GetProByTeamMemberCount(int count)
	{
		int result = 0;
		if (count <= 2)
		{
			result = 70;
		}
		else if (count >= 3 && count <= 5)
		{
			result = 40;
		}
		else if (count >= 6 && count <= 10)
		{
			result = 35;
		}
		else if (count >= 11)
		{
			result = 30;
		}
		return result;
	}

	public static bool IsListContained(List<int> srcList, List<int> baseList)
	{
		foreach (int src in srcList)
		{
			if (!baseList.Contains(src))
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsListContained(List<long> srcList, List<long> baseList)
	{
		foreach (long src in srcList)
		{
			if (!baseList.Contains(src))
			{
				return false;
			}
		}
		return true;
	}

	public static string GetQualityDes(int quality, string str = "")
	{
		quality = Mathf.Clamp(quality, 0, 4);
		string result = "<color=" + QualityColor[quality] + ">" + LocalStringArray.QualityDes[quality] + "</color>";
		if (!string.IsNullOrEmpty(str))
		{
			result = "<color=" + QualityColor[quality] + ">" + str + "</color>";
		}
		return result;
	}

	public static string GetQualityDesNew(int quality, string str = "")
	{
		quality = Mathf.Clamp(quality, 0, 6);
		string result = "<color=" + QualityColor[quality] + ">" + LocalStringArray.MartialDes[quality] + "</color>";
		if (!string.IsNullOrEmpty(str))
		{
			result = "<color=" + QualityColor[quality] + ">" + str + "</color>";
		}
		return result;
	}

	public static string GetLevelDes(int level, bool equip)
	{
		string[] array = (equip ? LocalStringArray.LevelDes : LocalStringArray.RarityDes);
		level = Mathf.Clamp(level, 0, array.Length - 1);
		string text = array[level];
		if (equip)
		{
			text = text + "·" + LocalStringArray.RarityDes[level];
		}
		return text;
	}

	public static string GetLevelDesNew(int level, bool equip)
	{
		string[] rarityDes = LocalStringArray.RarityDes;
		level = Mathf.Clamp(level, 0, rarityDes.Length - 1);
		return LocalStringArray.RarityDes[level];
	}

	public static void CloseTartgetView(string view)
	{
		Form form = FormManager.Instance.Find(view);
		if (form != null && !form.SafeClose())
		{
			form.Close();
		}
	}

	public static int GetItemMiscvalue2Int(string str)
	{
		int result = 0;
		int.TryParse(str, out result);
		return result;
	}

	public static int[] GetItemMiscvalue2Int2(string str)
	{
		int result = 0;
		int result2 = 0;
		if (!string.IsNullOrEmpty(str))
		{
			string[] array = str.Split('&');
			int.TryParse(array[0], out result);
			int.TryParse(array[1], out result2);
			return new int[2] { result, result2 };
		}
		return new int[2] { result, result2 };
	}

	public static Dictionary<int, int> GetItemMisvalueDic(string str)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		string[] array = str.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('&');
			int key = int.Parse(array2[0]);
			int value = int.Parse(array2[1]);
			dictionary.Add(key, value);
		}
		return dictionary;
	}

	public static int[][] GetItemMiscvalue2Int3(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return new int[0][];
		}
		string[] array = str.Split('|');
		int[][] array2 = new int[array.Length][];
		for (int i = 0; i < array.Length; i++)
		{
			string[] array3 = array[i].Split('&');
			array2[i] = new int[array3.Length];
			for (int j = 0; j < array3.Length; j++)
			{
				array2[i][j] = int.Parse(array3[j]);
			}
		}
		return array2;
	}

	public static bool IsFixAttri(AttriType attriType)
	{
		if (attriType == AttriType.FieldHp || attriType == AttriType.FieldMp || attriType == AttriType.WeiWang || attriType == AttriType.DaoDe || attriType == AttriType.Money || attriType == AttriType.XiuWei || attriType == AttriType.GanWu)
		{
			return false;
		}
		return true;
	}

	public static float DisPoint2Line(Vector3 target, Vector3 p1, Vector3 p2)
	{
		Vector3 onNormal = p2 - p1;
		Vector3 vector = Vector3.Project(target - p1, onNormal);
		return Vector3.Distance(target, vector + p1);
	}

	public static object DeepClone(object obj)
	{
		Type type = obj.GetType();
		object obj2 = Activator.CreateInstance(type);
		FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			object value = fieldInfo.GetValue(obj);
			if (value.GetType().IsValueType || value.GetType().Equals(typeof(string)) || value.GetType().IsEnum)
			{
				fieldInfo.SetValue(obj2, value);
			}
			else
			{
				fieldInfo.SetValue(obj2, DeepClone(value));
			}
		}
		PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (PropertyInfo propertyInfo in properties)
		{
			object value2 = propertyInfo.GetValue(obj);
			if (value2.GetType().IsValueType || value2.GetType().Equals(typeof(string)) || value2.GetType().IsEnum)
			{
				propertyInfo.SetValue(obj2, value2);
			}
			else
			{
				propertyInfo.SetValue(obj2, DeepClone(value2));
			}
		}
		return obj2;
	}

	public static void SetLayer(GameObject gameObject, int layer)
	{
		if (!(gameObject == null))
		{
			SetLayerRecursive(gameObject.transform, layer);
		}
	}

	private static void SetLayerRecursive(Transform trans, int layer)
	{
		trans.gameObject.layer = layer;
		for (int i = 0; i < trans.childCount; i++)
		{
			SetLayerRecursive(trans.GetChild(i), layer);
		}
	}

	public static void SetLayerOutlineBack(GameObject gameObject, int layer)
	{
		if (!(gameObject == null))
		{
			SetLayerOutlineRecursive(gameObject.transform, layer, LayerManager.layerOutline);
		}
	}

	private static void SetLayerOutlineRecursive(Transform trans, int layer, int targetLayer)
	{
		if (trans.gameObject.layer == targetLayer)
		{
			trans.gameObject.layer = layer;
		}
		for (int i = 0; i < trans.childCount; i++)
		{
			SetLayerOutlineRecursive(trans.GetChild(i), layer, targetLayer);
		}
	}

	public static void SetLayerOutline(GameObject gameObject, int layer)
	{
		if (!(gameObject == null))
		{
			SetLayerOutlineRecursive(gameObject.transform, layer, LayerManager.layerCharactor);
		}
	}

	public static Vector2 GetMouseScreenPos()
	{
		AppGame.ScreenPointToLocalPointInRectangle((HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).GetComponent<RectTransform>(), Input.mousePosition, out var localPoint);
		return localPoint;
	}

	public static Vector2 UICoordinateTransform(RectTransform parent, Vector2 point)
	{
		Vector2 screenPoint = AppGame.WorldToScreenPoint(point);
		AppGame.ScreenPointToLocalPointInRectangle(parent, screenPoint, out var localPoint);
		return localPoint;
	}

	public static int GetPoint(bool success)
	{
		if (!success)
		{
			return 1;
		}
		return UnityEngine.Random.Range(3, 6);
	}

	public static void PlayCloud(bool toScreen, UnityAction call, bool reverse = false, bool flashScreen = false)
	{
		CommonTipView commonTipView = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
		if (commonTipView == null)
		{
			commonTipView = HintUILayer.Instance.PushForm("CommonTipView") as CommonTipView;
		}
		commonTipView.PlayCloud(toScreen, call, reverse, flashScreen);
	}

	public static void MsgBox(string param, UnityAction call, bool confirmBtnOnly = false)
	{
		MessageBox messageBox = HintUILayer.Instance.PushForm("MessageBox") as MessageBox;
		call = (UnityAction)Delegate.Combine(call, new UnityAction(messageBox.OnClickClose));
		messageBox.Show(param, call, confirmBtnOnly);
	}

	public static void ShowItemUsedPop(string popText, bool showDebug = false)
	{
		Form form = FormManager.Instance?.Find("CommonTipView");
		if (form == null)
		{
			form = HintUILayer.Instance?.PushForm("CommonTipView");
		}
		HintUILayer.Instance.SetFormToTop(form);
		(form as CommonTipView).ItemUseResultPop.ShowPop(popText, 1f, 1f, showDebug);
	}

	public static void PopMsgCenter(string msg)
	{
		if (!GameSaving.Instance.hideAttriTip)
		{
			PopCenterMsg.Instance.PopMsg(msg);
		}
	}

	public static void CalculateArtistryValue(ref int value)
	{
		value *= 1 + Mathf.FloorToInt((float)WorldManager.Instance.m_PlayerEntity.m_WordEntryManager.GetHideAttriFromWordEntry(AttriType.QiShu) / 100f * 4f);
	}

	public static void ShowMsgTip(Transform rect, ItemPrototype proto = null)
	{
		Form form = FormManager.Instance?.Find("CommonTipView");
		if (form == null)
		{
			form = HintUILayer.Instance?.PushForm("CommonTipView");
		}
		(form as CommonTipView).ShowMsgTipProto(rect, proto);
	}

	public static void ShowMsgTipString(Transform rect, string content = "")
	{
		CommonTipView instance = CommonTipView.Instance;
		if (instance != null)
		{
			instance.ShowMsgTipString(rect, content);
		}
	}

	public static bool IsMsgTipActive()
	{
		if (FormManager.Instance?.Find("CommonTipView") == null)
		{
			return false;
		}
		return CommonTipView.Instance.MsgTipShowing;
	}

	public static string GetCelestialStem(int year)
	{
		int index = (year - 4) % LocalStringArray.TIAN_GAN.Count;
		return LocalStringArray.TIAN_GAN[index].ToString();
	}

	public static string GetTerrestrialBranch(int year)
	{
		int index = (year - 4) % LocalStringArray.DI_ZHI.Count;
		return LocalStringArray.DI_ZHI[index].ToString();
	}

	public static string GetCelestialStemAndTerrestrialBranch(int year)
	{
		return string.Format(LocalString.year2, GetCelestialStem(year) + GetTerrestrialBranch(year));
	}

	public static string SolarToChineseLunisolarMonth(DateTime solar)
	{
		int month = new ChineseLunisolarCalendar().GetMonth(solar);
		return LocalStringArray.LUNAR[month - 1];
	}

	public static string SolarToChineseLunisolarDay(DateTime solar)
	{
		int dayOfMonth = new ChineseLunisolarCalendar().GetDayOfMonth(solar);
		return LocalStringArray.LUNARDAY[dayOfMonth - 1];
	}

	public static string SolarToChineseLunisolarDate(DateTime solar)
	{
		return SolarToChineseLunisolarMonth(solar) + SolarToChineseLunisolarDay(solar);
	}

	public static Sprite GetWeaponTypeIcon(long npcid)
	{
		Sprite iconSprite = GetIconSprite(IconType.IT_WEAPONTYPE, "3");
		if (npcid == WorldManager.Instance.m_PlayerEntity.guid)
		{
			ItemStorage itemStorage = WorldManager.Instance.m_PlayerEntity.m_itemStorage;
			Item item = itemStorage.GetItem((int)itemStorage.GetEquipSlotByPart(ItemEquip.EQUIP_PART.EP_WEAPON));
			if (item != null)
			{
				iconSprite = GetIconSprite(IconType.IT_WEAPONTYPE, item.GetEquip().subTypeId.ToString());
			}
		}
		else
		{
			NpcController npcController = WorldManager.Instance.GetUnit(npcid) as NpcController;
			if (npcController != null)
			{
				ItemStorage itemStorage2 = npcController.m_Entity.m_itemStorage;
				if (itemStorage2 != null)
				{
					Item item2 = itemStorage2.GetItem((int)itemStorage2.GetEquipSlotByPart(ItemEquip.EQUIP_PART.EP_WEAPON));
					if (item2 != null)
					{
						iconSprite = GetIconSprite(IconType.IT_WEAPONTYPE, item2.GetEquip().subTypeId.ToString());
					}
				}
			}
		}
		return iconSprite;
	}

	public static int IntensifyValue(int baseValue, int intensify)
	{
		intensify = Mathf.Clamp(intensify, 0, 9);
		return Mathf.FloorToInt((float)baseValue * INTENSIFY_RATE[intensify]);
	}

	public static bool IsPointInPolygon(Vector2 p, List<Vector2> vertexs)
	{
		int num = 0;
		int count = vertexs.Count;
		for (int i = 0; i < count; i++)
		{
			Vector2 vector = vertexs[i];
			Vector2 vector2 = vertexs[(i + 1) % count];
			if (((vector.y <= p.y && vector2.y > p.y) || (vector.y > p.y && vector2.y <= p.y)) && p.x < vector.x + (p.y - vector.y) / (vector2.y - vector.y) * (vector2.x - vector.x))
			{
				num++;
			}
		}
		if (num % 2 == 0)
		{
			return false;
		}
		return true;
	}

	public static bool ContainsPoint(List<Vector2> polyPoints, Vector2 p)
	{
		int index = polyPoints.Count - 1;
		bool flag = false;
		int num = 0;
		while (num < polyPoints.Count)
		{
			Vector2 vector = polyPoints[num];
			Vector2 vector2 = polyPoints[index];
			if (((vector.y <= p.y && p.y < vector2.y) || (vector2.y <= p.y && p.y < vector.y)) && p.x < (vector2.x - vector.x) * (p.y - vector.y) / (vector2.y - vector.y) + vector.x)
			{
				flag = !flag;
			}
			index = num++;
		}
		return flag;
	}

	public static List<Vector3> SortPolyPoints(List<Vector3> vPoints)
	{
		if (vPoints == null || vPoints.Count == 0)
		{
			return null;
		}
		Vector3 vector = default(Vector3);
		double num = 0.0;
		double num2 = 0.0;
		for (int i = 0; i < vPoints.Count; i++)
		{
			num += (double)vPoints[i].x;
			num2 += (double)vPoints[i].y;
		}
		vector = new Vector3((float)num / (float)vPoints.Count, (float)num2 / (float)vPoints.Count, vPoints[0].z);
		for (int j = 0; j < vPoints.Count - 1; j++)
		{
			for (int k = 0; k < vPoints.Count - 1 - j; k++)
			{
				if (PointCmp(vPoints[k], vPoints[k + 1], vector))
				{
					Vector3 value = vPoints[k];
					vPoints[k] = vPoints[k + 1];
					vPoints[k + 1] = value;
				}
			}
		}
		return vPoints;
	}

	private static bool PointCmp(Vector3 a, Vector3 b, Vector3 center)
	{
		Vector3 vector = a - center;
		Vector3 vector2 = b - center;
		float num = Vector3.Angle(Vector3.up, vector);
		if (Vector3.Cross(Vector3.up, vector).z > 0f)
		{
			num = 360f - num;
		}
		float num2 = Vector3.Angle(Vector3.up, vector2);
		if (Vector3.Cross(Vector3.up, vector2).z > 0f)
		{
			num2 = 360f - num2;
		}
		if (num > num2)
		{
			return true;
		}
		return false;
	}

	public static bool HasAttribute(int attribute, int attr)
	{
		return (attribute & attr) > 0;
	}

	public static bool IsPlayerVigorEng(int value)
	{
		return WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi) >= value;
	}

	public static bool IsVigorEngEnough(long npcid, int value)
	{
		int attriResult = (WorldManager.Instance.GetEntity(npcid) as NpcEntity).m_AttriManager.GetAttriResult(AttriType.FieldJingLi);
		int attriResult2 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi);
		if (attriResult < value || attriResult2 < value)
		{
			ShowItemUsedPop(LocalString.nojingli7);
			return false;
		}
		return true;
	}

	public static Vector3 GetForwardPostionWithinAngleDistance(UnitController controller, float angle = 60f, float mindistance = 0.5f, float maxdistance = 4.5f)
	{
		angle = Mathf.Clamp(Mathf.Abs(angle), 30f, 90f);
		float angle2 = UnityEngine.Random.Range(0f - angle, angle);
		if (mindistance > maxdistance)
		{
			mindistance = maxdistance;
		}
		float num = UnityEngine.Random.Range(mindistance, maxdistance);
		Vector3 normalized = (Quaternion.AngleAxis(angle2, Vector3.up) * controller.transform.forward).normalized;
		return controller.transform.position + normalized * num;
	}

	public static float MoleculeDenominator(int attriType, int attriValue)
	{
		int attriLevel = GetAttriLevel(attriType, attriValue);
		if (attriLevel == -1)
		{
			return 1f;
		}
		if (!InstantiateView.IsZhanDouShuXing(attriType))
		{
			return (float)attriValue / (float)LVL_GRADE[attriLevel];
		}
		return (float)attriValue / 300f;
	}

	public static int GetAttriLevel(int attriType, int attriValue)
	{
		float num = attriValue;
		int result = -1;
		for (int i = 0; i < LVL_GRADE.Length; i++)
		{
			if (num - (float)LVL_GRADE[i] <= 0f)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public static int GetAttriLevelDenominator(int attriType, int attriValue)
	{
		int attriLevel = GetAttriLevel(attriType, attriValue);
		if (attriLevel == -1)
		{
			return 300;
		}
		if (!InstantiateView.IsZhanDouShuXing(attriType))
		{
			return LVL_GRADE[attriLevel];
		}
		return 300;
	}

	public static bool IsInScreen(Vector3 targetPos)
	{
		Vector3 vector = Camera.main.WorldToViewportPoint(targetPos);
		if ((double)vector.x >= 0.1 && vector.x <= 0.9f && vector.y >= 0.1f && vector.y <= 0.9f)
		{
			return true;
		}
		return false;
	}

	public static Color GetColor(float r, float g, float b)
	{
		r = Mathf.Clamp(r, 0f, 255f);
		g = Mathf.Clamp(g, 0f, 255f);
		b = Mathf.Clamp(b, 0f, 255f);
		return new Color(r / 255f, g / 255f, b / 255f);
	}

	public static string GetItemTypeDes(BagChooseData data)
	{
		string result = string.Empty;
		switch (data.chooseType)
		{
		case BagChooseData.BagChooseType.ItemPrototype:
			result = LocalStringArray.FilterTitleTypeOfNameDic[(int)data.itemType][(int)data.itemSubtype];
			break;
		case BagChooseData.BagChooseType.ItemEquip:
			return GetItemEquipDes(data.equipType, data.equipSubType);
		}
		return result;
	}

	public static string GetItemEquipDes(ItemEquip.EQUIP_PART part, ItemEquip.EQUIP_SUBTYPE subType)
	{
		string result = string.Empty;
		switch (part)
		{
		case ItemEquip.EQUIP_PART.EP_WEAPON:
			result = LocalStringArray.WEAPON_DES[(int)subType];
			break;
		case ItemEquip.EQUIP_PART.EP_ARMOR:
			result = LocalStringArray.ARMOR_DES[(int)(subType - 20)];
			break;
		case ItemEquip.EQUIP_PART.EP_JEWELRY:
			result = LocalStringArray.BALDRIC_DES[(int)(subType - 40)];
			break;
		}
		return result;
	}

	public static string GetItemEquipDes(ItemEquip.EQUIP_PART part)
	{
		string result = string.Empty;
		switch (part)
		{
		case ItemEquip.EQUIP_PART.EP_WEAPON:
			result = LocalString.title_wuqi;
			break;
		case ItemEquip.EQUIP_PART.EP_ARMOR:
			result = LocalString.hujia;
			break;
		case ItemEquip.EQUIP_PART.EP_JEWELRY:
			result = LocalString.peishi;
			break;
		case ItemEquip.EQUIP_PART.EP_SPECIAL:
			result = LocalString.title_tesu;
			break;
		}
		return result;
	}

	public static AttriType LivingTypeToAttriType(LivingType type)
	{
		AttriType result = AttriType.LianDan;
		switch (type)
		{
		case LivingType.L_ELIXIR:
			result = AttriType.LianDan;
			break;
		case LivingType.L_SMELT:
			result = AttriType.LianQi;
			break;
		case LivingType.L_DAB:
			result = AttriType.QiaoShou;
			break;
		case LivingType.L_SEW:
			result = AttriType.FengRen;
			break;
		case LivingType.L_WINE:
			result = AttriType.NiangJiu;
			break;
		case LivingType.L_COOK:
			result = AttriType.PenRen;
			break;
		case LivingType.L_ORE:
			result = AttriType.BianKuang;
			break;
		case LivingType.L_HERB:
			result = AttriType.CaiYao;
			break;
		}
		return result;
	}

	public static string GetGameSaveKey(object myClass, string propName)
	{
		Type type = myClass.GetType();
		FieldInfo field = type.GetField(propName, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (field != null)
		{
			GameSaveKey customAttribute = field.GetCustomAttribute<GameSaveKey>();
			if (customAttribute != null)
			{
				return customAttribute.keyName;
			}
		}
		PropertyInfo property = type.GetProperty(propName, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (property != null)
		{
			GameSaveKey customAttribute2 = property.GetCustomAttribute<GameSaveKey>();
			if (customAttribute2 != null)
			{
				return customAttribute2.keyName;
			}
		}
		MemberInfo[] member = type.GetMember(propName, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (member != null && member.Count() > 0)
		{
			MemberInfo[] array = member;
			for (int i = 0; i < array.Length; i++)
			{
				GameSaveKey customAttribute3 = array[i].GetCustomAttribute<GameSaveKey>();
				if (customAttribute3 != null)
				{
					return customAttribute3.keyName;
				}
			}
		}
		return null;
	}

	public static Vector3 GetBezierPoint(List<Vector3> controlPoints, float t)
	{
		int num = controlPoints.Count - 1;
		Vector3 zero = Vector3.zero;
		for (int i = 0; i <= num; i++)
		{
			float num2 = (float)BinomialCoefficient(num, i) * Mathf.Pow(t, i) * Mathf.Pow(1f - t, num - i);
			zero += num2 * controlPoints[i];
		}
		return zero;
	}

	private static int BinomialCoefficient(int n, int k)
	{
		int num = 1;
		for (int i = 1; i <= k; i++)
		{
			num *= n - i + 1;
			num /= i;
		}
		return num;
	}

	public static T FindFirstComponentInChildren<T>(this Transform transform) where T : Component
	{
		T result = null;
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			T component = child.GetComponent<T>();
			if (component != null)
			{
				return component;
			}
			component = child.FindFirstComponentInChildren<T>();
			if (component != null)
			{
				return component;
			}
		}
		return result;
	}

	public static List<T> FindAllComponentsInChildren<T>(this Transform transform) where T : Component
	{
		List<T> list = new List<T>(16);
		Stack<Transform> stack = new Stack<Transform>();
		stack.Push(transform);
		while (stack.Count > 0)
		{
			Transform transform2 = stack.Pop();
			if (transform2.TryGetComponent<T>(out var component))
			{
				list.Add(component);
			}
			for (int num = transform2.childCount - 1; num >= 0; num--)
			{
				stack.Push(transform2.GetChild(num));
			}
		}
		return list;
	}

	public static string GetHMSTime(float time)
	{
		float num = Mathf.FloorToInt(time / 3600f);
		float num2 = Mathf.FloorToInt(time / 60f - num * 60f);
		float num3 = Mathf.FloorToInt(time - num2 * 60f - num * 3600f);
		if (num > 0f)
		{
			return num.ToString("00") + ":" + num2.ToString("00") + ":" + num3.ToString("00");
		}
		return num2.ToString("00") + ":" + num3.ToString("00");
	}

	public static bool SetUIInScreen(RectTransform rectTransform)
	{
		bool flag = true;
		Canvas componentInParent = rectTransform.GetComponentInParent<Canvas>();
		if (componentInParent != null)
		{
			RectTransform component = componentInParent.GetComponent<RectTransform>();
			Vector3[] array = new Vector3[4];
			RectTransform component2 = rectTransform.GetComponent<RectTransform>();
			component2.GetWorldCorners(array);
			_ = Vector2.zero;
			for (int i = 0; i < 4; i++)
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(component, array[i], null, out var localPoint);
				if (!component.rect.Contains(localPoint))
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				Vector2 pivot = component2.pivot;
				Vector2 size = component2.rect.size;
				Vector2 anchoredPosition = component2.anchoredPosition;
				Vector2 min = component.rect.min;
				Vector2 max = component.rect.max;
				float x = Mathf.Clamp(anchoredPosition.x, min.x + pivot.x * size.x, max.x - (1f - pivot.x) * size.x);
				float y = Mathf.Clamp(anchoredPosition.y, min.y + pivot.y * size.y, max.y - (1f - pivot.y) * size.y);
				component2.anchoredPosition = new Vector2(x, y);
			}
		}
		return !flag;
	}

	public static bool SetUIInScreenEllipse(RectTransform rectTransform, float ellipseWidth, float ellipseHeight, bool justCheck)
	{
		bool result = false;
		float num = Screen.width;
		float num2 = Screen.height;
		Vector2 vector = new Vector2(num * 0.5f, num2 * 0.5f);
		Vector2 vector2 = AppGame.WorldToScreenPoint(rectTransform.position);
		float num3 = ellipseWidth * 0.5f;
		float num4 = ellipseHeight * 0.5f;
		Vector2 vector3 = vector;
		Vector2 vector4 = new Vector2(vector2.x - vector3.x, vector2.y - vector3.y);
		Vector2 vector5 = new Vector2(vector4.x / num3, vector4.y / num4);
		float magnitude = vector5.magnitude;
		if (magnitude > 1f)
		{
			result = true;
			vector5 /= magnitude;
		}
		Vector2 vector6 = new Vector2(vector5.x * num3, vector5.y * num4);
		AppGame.ScreenPointToLocalPointInRectangle(screenPoint: new Vector2(vector6.x + vector3.x, vector6.y + vector3.y), rect: rectTransform.parent as RectTransform, localPoint: out var localPoint);
		if (!justCheck)
		{
			rectTransform.localPosition = localPoint;
		}
		return result;
	}

	public static Vector3 StringToVector3(string sVector)
	{
		if (sVector.StartsWith("(") && sVector.EndsWith(")"))
		{
			sVector = sVector.Substring(1, sVector.Length - 2);
		}
		string[] array = sVector.Split(',');
		return new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
	}

	public static void AddShowAttriTip(GameObject text, string tipText)
	{
		PointerInOutClickComponnet orAddComponent = text.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = delegate
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).m_TextMeshLinkTip.ShowTip(tipText);
		};
		orAddComponent.On_MouseOut = delegate
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).m_TextMeshLinkTip.HideTip();
		};
		if (AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseClick = orAddComponent.On_MouseIn;
			orAddComponent.On_MouseIn = null;
			orAddComponent.On_MouseOut = null;
		}
	}

	public static bool RollDiceWin(int SuccessRate, int MinDice = 0, int MaxDice = 100)
	{
		UnityEngine.Random.InitState((int)Time.time);
		return UnityEngine.Random.Range(MinDice, MaxDice + 1) <= SuccessRate;
	}

	public static Sprite GetShopItemIconByQuality(int quality)
	{
		string text = "Prefab/UISprite/UI_ItemBG/道具框-";
		text += quality;
		return ResourceManager.Instance.GetSprite(text);
	}

	public static T FindComponentByPath<T>(Transform parent, string pathName) where T : Component
	{
		if (parent == null)
		{
			return null;
		}
		Transform transform = parent.Find(pathName);
		if (transform == null)
		{
			return null;
		}
		return transform.GetComponent<T>();
	}

	public static string FormatString(long num)
	{
		return num.ToString();
	}

	public static Color GetRealmColor(int realmLevel)
	{
		int value = (realmLevel - 1) / 2;
		value = Mathf.Clamp(value, 0, RealmColorStr.Count - 1);
		ColorUtility.TryParseHtmlString(RealmColorStr[value], out var color);
		return color;
	}
}
