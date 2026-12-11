using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class MiniMapTable : MonoBehaviour
{
	private static MiniMapTable mInstance;

	private Vector3 minVector;

	private Vector3 maxVector;

	public GameObject m_gbHero;

	private Image m_iconCamer;

	private float m_showLenth = 105f;

	public bool m_bHasMinimap;

	public Quaternion m_texQuat = Quaternion.identity;

	public Dictionary<long, Image> m_FlagIconDir = new Dictionary<long, Image>();

	public Dictionary<string, Sprite> m_IconCache = new Dictionary<string, Sprite>();

	public GameObject m_HeroFlag;

	private Vector2 scaleCoord = Vector2.zero;

	private MainView m_mainView;

	public float WorldWidth => maxVector.x - minVector.x;

	public float WorldHeight => maxVector.z - minVector.z;

	public int RawTextureWidth => WorldManager.Instance.M_MapTexture.width;

	public int RawTextureHeight => WorldManager.Instance.M_MapTexture.height;

	public float Scale => 1f;

	public static MiniMapTable Instance => mInstance;

	private void ResetBound()
	{
	}

	private void Awake()
	{
		mInstance = this;
	}

	public void UpdateHeroIconFlag(Image flagGo)
	{
		Vector3 flagLocationPosition = GetFlagLocationPosition(PlayerController.Instance.gameObject.transform.position);
		flagLocationPosition = m_texQuat * flagLocationPosition;
		int num = 512;
		if (flagLocationPosition.x < (float)(-num) + m_showLenth)
		{
			flagLocationPosition.x = (float)(-num) + m_showLenth;
		}
		else if (flagLocationPosition.x > (float)num - m_showLenth)
		{
			flagLocationPosition.x = (float)num - m_showLenth;
		}
		if (flagLocationPosition.y < (float)(-num) + m_showLenth)
		{
			flagLocationPosition.y = (float)(-num) + m_showLenth;
		}
		else if (flagLocationPosition.y > (float)num - m_showLenth)
		{
			flagLocationPosition.y = (float)num - m_showLenth;
		}
		MainView mainView = FormManager.Instance.FindStack("MainView") as MainView;
		if (mainView != null)
		{
			mainView.m_Map.gameObject.transform.localPosition = -1f * flagLocationPosition * Scale;
		}
		Quaternion identity = Quaternion.identity;
		identity.eulerAngles = new Vector3(0f, 0f, 0f - PlayerController.Instance.gameObject.transform.localEulerAngles.y + 90f);
		flagGo.transform.localRotation = identity;
		flagGo.transform.SetSiblingIndex(m_FlagIconDir.Count);
		if (m_iconCamer != null)
		{
			m_iconCamer.transform.SetSiblingIndex(m_FlagIconDir.Count - 1);
		}
	}

	private Sprite GetUISprite(string spriteName)
	{
		Sprite value = null;
		if (m_IconCache.TryGetValue(spriteName, out value))
		{
			return value;
		}
		value = Tools.GetIconSprite(IconType.IT_MAP, spriteName);
		m_IconCache.Add(spriteName, value);
		return value;
	}

	public void FreeUISprite(Image sprite)
	{
		if (!(sprite == null))
		{
			Object.Destroy(sprite.gameObject);
		}
	}

	public void Clear()
	{
		Dictionary<long, Image>.Enumerator enumerator = m_FlagIconDir.GetEnumerator();
		while (enumerator.MoveNext())
		{
			FreeUISprite(enumerator.Current.Value);
		}
		enumerator.Dispose();
		m_FlagIconDir.Clear();
		m_IconCache.Clear();
	}

	public void Config()
	{
		GameObject gameObject = GameObject.Find("map_max");
		GameObject gameObject2 = GameObject.Find("map_min");
		MainView mainView = FormManager.Instance.FindStack("MainView") as MainView;
		if (gameObject == null || gameObject2 == null || WorldManager.Instance.M_MapTexture == null)
		{
			DebugManager.ExDebugLog("max,min point not found!");
			m_bHasMinimap = false;
			return;
		}
		mainView.m_Map.transform.parent.gameObject.SetActive(value: true);
		m_bHasMinimap = true;
		maxVector = gameObject.transform.position;
		minVector = gameObject2.transform.position;
		if (gameObject2.transform.position.x < gameObject.transform.position.x)
		{
			minVector.x = gameObject2.transform.position.x;
			maxVector.x = gameObject.transform.position.x;
		}
		else
		{
			minVector.x = gameObject.transform.position.x;
			maxVector.x = gameObject2.transform.position.x;
		}
		if (gameObject2.transform.position.z < gameObject.transform.position.z)
		{
			minVector.z = gameObject2.transform.position.z;
			maxVector.z = gameObject.transform.position.z;
		}
		else
		{
			minVector.z = gameObject.transform.position.z;
			maxVector.z = gameObject2.transform.position.z;
		}
		if (mainView != null)
		{
			mainView.m_Map.texture = WorldManager.Instance.M_MapTexture;
			mainView.m_Map.rectTransform.sizeDelta = new Vector2(WorldManager.Instance.M_MapTexture.width, WorldManager.Instance.M_MapTexture.height);
			mainView.m_Map.transform.localScale = new Vector3(Scale, Scale, 1f);
		}
		List<long> list = new List<long>();
		Dictionary<long, Image>.Enumerator enumerator = m_FlagIconDir.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value == null)
			{
				list.Add(enumerator.Current.Key);
			}
		}
		enumerator.Dispose();
		for (int i = 0; i < list.Count; i++)
		{
			if (mainView != null)
			{
				m_FlagIconDir[list[i]] = CreateUIFlag(list[i], mainView.m_Map.transform);
			}
		}
		enumerator = m_FlagIconDir.GetEnumerator();
		while (enumerator.MoveNext())
		{
			LocatableController controller = WorldManager.Instance.GetController(enumerator.Current.Key);
			if (controller != null)
			{
				enumerator.Current.Value.transform.localPosition = GetFlagLocationPosition(controller.transform.position);
				if (enumerator.Current.Key == PlayerController.Instance.m_Entity.guid)
				{
					UpdateHeroIconFlag(enumerator.Current.Value);
				}
			}
		}
		enumerator.Dispose();
	}

	public void UpdateLocatable(LocatableController locatableController)
	{
		if (!base.gameObject.activeSelf)
		{
			return;
		}
		if (m_mainView == null)
		{
			m_mainView = FormManager.Instance.FindStack("MainView") as MainView;
		}
		if (m_mainView == null || !m_FlagIconDir.TryGetValue(locatableController.GetGuid(), out var value))
		{
			return;
		}
		value.transform.localPosition = GetFlagLocationPosition(locatableController.gameObject.transform.position);
		if (PlayerController.Instance != null && PlayerController.Instance == locatableController)
		{
			UpdateHeroIconFlag(value);
			if (m_iconCamer != null)
			{
				m_iconCamer.transform.localPosition = value.transform.localPosition + value.transform.localRotation * (Vector3.up * (value.rectTransform.sizeDelta.y / 2f - 8f));
				UpdateCamera();
			}
		}
	}

	public void UpdateCamera()
	{
		if (m_iconCamer != null)
		{
			Quaternion identity = Quaternion.identity;
			identity.eulerAngles = new Vector3(0f, 0f, 0f - CameraController.Instance.gameObject.transform.localEulerAngles.y + 90f);
			m_iconCamer.transform.localRotation = identity;
		}
	}

	public void ShowLocatable(long guid, bool isShow)
	{
	}

	public Vector3 GetFlagLocationPosition(Vector3 position)
	{
		Vector3 zero = Vector3.zero;
		zero.y = (position.x - minVector.x) / (maxVector.x - minVector.x) * (float)RawTextureWidth - (float)(RawTextureWidth / 2);
		zero.x = (maxVector.z - position.z) / (maxVector.z - minVector.z) * (float)RawTextureHeight - (float)(RawTextureHeight / 2);
		zero.z = 0f;
		return zero;
	}

	public Image CreateUIFlag(long guid, Transform parent)
	{
		string text = "no name";
		string text2 = "";
		LocatableController controller = WorldManager.Instance.GetController(guid);
		Vector3 position = Vector3.zero;
		if (controller != null)
		{
			NpcController npcController = controller as NpcController;
			if (npcController != null)
			{
				text = "npc" + npcController.m_NpcEntity.m_NpcPrototype.id;
				text2 = "npc";
			}
			PlayerController playerController = controller as PlayerController;
			if (playerController != null)
			{
				text = playerController.name;
				text2 = "player";
			}
			TeleportController teleportController = controller as TeleportController;
			if (teleportController != null)
			{
				text = "TeleportController" + teleportController.name;
				text2 = "teleporter";
			}
			position = controller.transform.position;
		}
		else
		{
			UnitEntity unitEntity = WorldManager.Instance.FindEntityInDir(guid);
			if (unitEntity != null)
			{
				if (unitEntity.m_EntityType == EntityType.P_NPC)
				{
					text = "npc" + guid;
					text2 = "npc";
				}
				else if (unitEntity.m_EntityType == EntityType.P_TELEPORT)
				{
					text = "TeleportController" + guid;
					text2 = "teleporter";
				}
				position = unitEntity.savePos;
			}
		}
		if (PlayerController.Instance.m_PlayerHintComponent.m_QuestHintGuid == guid)
		{
			text2 = ((WorldManager.Instance.m_PlayerEntity.m_Quest.FollowMain != QUEST_TYPE.QUEST_TYPE_MAIN) ? "questFlag_branch" : "questFlag_main");
		}
		if (text2 == "")
		{
			return null;
		}
		Sprite uISprite = GetUISprite(text2);
		GameObject obj = new GameObject();
		Image image = obj.AddComponent<Image>();
		obj.transform.SetParent(parent);
		obj.transform.localScale = Vector3.one;
		image.sprite = Object.Instantiate(uISprite);
		image.SetNativeSize();
		image.name = text;
		Vector3 flagLocationPosition = GetFlagLocationPosition(position);
		image.gameObject.transform.localPosition = flagLocationPosition;
		return image;
	}
}
