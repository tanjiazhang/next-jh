using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class MusicGameInfo
{
	public static Dictionary<int, MusicGameInfo> mTemplateList = new Dictionary<int, MusicGameInfo>();

	public static Dictionary<int, List<MusicGameInfo>> m_GroupList = new Dictionary<int, List<MusicGameInfo>>();

	public int id;

	public int group;

	public int endtime;

	public int hittime;

	public string keyvalue;

	public int duration;

	public string sound;

	public string music;

	public string position;

	public int image;

	public string reinvalue;

	public int random;

	public static string GetTableName()
	{
		return "musicgame";
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			MusicGameInfo musicGameInfo = new MusicGameInfo();
			int num = 0;
			musicGameInfo.id = int.Parse(array[num++]);
			musicGameInfo.group = int.Parse(array[num++]);
			musicGameInfo.endtime = int.Parse(array[num++]);
			musicGameInfo.hittime = int.Parse(array[num++]);
			musicGameInfo.keyvalue = StringPool.InternZero(array[num++]);
			musicGameInfo.duration = int.Parse(array[num++]);
			musicGameInfo.sound = StringPool.InternZero(array[num++]);
			musicGameInfo.music = StringPool.InternZero(array[num++]);
			musicGameInfo.position = StringPool.InternZero(array[num++]);
			musicGameInfo.image = int.Parse(array[num++]);
			musicGameInfo.reinvalue = StringPool.InternZero(array[num++]);
			musicGameInfo.random = int.Parse(array[num++]);
			mTemplateList.Add(musicGameInfo.id, musicGameInfo);
			if (!m_GroupList.ContainsKey(musicGameInfo.group))
			{
				m_GroupList.Add(musicGameInfo.group, new List<MusicGameInfo>());
			}
			m_GroupList[musicGameInfo.group].Add(musicGameInfo);
		}
	}

	public static List<MusicGameInfo> GetInfoListByGroup(int group)
	{
		return m_GroupList[group];
	}

	public static MusicGameInfo GetInfoById(int id)
	{
		if (mTemplateList.ContainsKey(id))
		{
			return mTemplateList[id];
		}
		return null;
	}

	public string GetSound()
	{
		string[] array = sound.Split("|");
		if (array != null && array.Length != 0)
		{
			return array[Random.Range(0, array.Length)];
		}
		return "";
	}

	public KeyCode GetKeyCode()
	{
		int[] array = Tools.SplitToIntArray(keyvalue, '|');
		if (array != null && array.Length != 0)
		{
			return (KeyCode)array[Random.Range(0, array.Length)];
		}
		return KeyCode.Space;
	}

	public int GetReinValue()
	{
		int[] array = Tools.SplitToIntArray(reinvalue, '|');
		if (array != null && array.Length != 0)
		{
			return array[Random.Range(0, array.Length)];
		}
		return 5;
	}

	public float GetEndTime()
	{
		return (float)endtime / 1000f;
	}

	public float GetBeginTime()
	{
		return (float)(endtime - hittime) / 1000f;
	}

	public float GetHitTime()
	{
		return (float)hittime / 1000f;
	}

	public Vector2 GetPos()
	{
		Vector2 result = default(Vector2);
		if (random == 0)
		{
			string[] array = position.Split(',');
			if (array.Length != 0)
			{
				int.TryParse(array[0], out var result2);
				result.x = result2;
				int.TryParse(array[1], out var result3);
				result.y = result3;
			}
		}
		else
		{
			float x = Random.Range(-Screen.width / 4, Screen.width / 4);
			float y = -300f;
			result = new Vector2(x, y);
		}
		return result;
	}
}
