using System.Collections.Generic;
using Excalibur;

public class ListenerSpellManager : Singleton<ListenerSpellManager>
{
	private Dictionary<long, List<SpellListener>> m_AllSpellListener = new Dictionary<long, List<SpellListener>>();

	public void ClearListener(long guid)
	{
		if (m_AllSpellListener.ContainsKey(guid))
		{
			m_AllSpellListener[guid].Clear();
		}
	}

	public void ManagedUpdate()
	{
		foreach (KeyValuePair<long, List<SpellListener>> item in m_AllSpellListener)
		{
			foreach (SpellListener item2 in item.Value)
			{
				item2.Update();
			}
		}
	}

	public void AddSpellListener(long guid, long skillId, int skillListenerDataId)
	{
		if (m_AllSpellListener.ContainsKey(guid))
		{
			for (int num = m_AllSpellListener[guid].Count - 1; num >= 0; num--)
			{
				if (m_AllSpellListener[guid][num].skillId == skillId && m_AllSpellListener[guid][num].skillListenerDataId == skillListenerDataId)
				{
					return;
				}
			}
		}
		else
		{
			m_AllSpellListener.Add(guid, new List<SpellListener>());
		}
		SpellListener spellListener = new SpellListener();
		spellListener.Initial(guid, skillId, skillListenerDataId);
		m_AllSpellListener[guid].Add(spellListener);
	}

	public void RemoveSpellListener(long guid, long skillId, int listenerSpellDataId)
	{
		if (!m_AllSpellListener.ContainsKey(guid))
		{
			return;
		}
		for (int num = m_AllSpellListener[guid].Count - 1; num >= 0; num--)
		{
			if (m_AllSpellListener[guid][num].skillId == skillId && m_AllSpellListener[guid][num].skillListenerDataId == listenerSpellDataId)
			{
				m_AllSpellListener[guid].RemoveAt(num);
				break;
			}
		}
	}

	public long GetAvailableSlayListenerSkill(long guid)
	{
		if (!m_AllSpellListener.ContainsKey(guid))
		{
			return 0L;
		}
		List<SpellListener> list = m_AllSpellListener[guid];
		list.Sort((SpellListener a, SpellListener b) => b.latestEnableTime.CompareTo(a.latestEnableTime));
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (list[num].GetHud() == 0 && list[num].Available())
			{
				return list[num].skillId;
			}
		}
		return 0L;
	}

	public SpellListener GetAvailableReplaceListenerSkill(long guid)
	{
		if (!m_AllSpellListener.ContainsKey(guid))
		{
			return null;
		}
		List<SpellListener> list = m_AllSpellListener[guid];
		list.Sort((SpellListener a, SpellListener b) => b.latestEnableTime.CompareTo(a.latestEnableTime));
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (list[num].GetHud() > 0 && list[num].Available())
			{
				return list[num];
			}
		}
		return null;
	}
}
