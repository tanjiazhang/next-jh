using UnityEngine;

namespace SweetPotato;

public class SpellObjTime
{
	public GameObject _go;

	public float _time;

	public bool _bChangePos;

	public SpellObjTime(GameObject go, float time, bool bChangePos = false)
	{
		_go = go;
		_time = time;
		_bChangePos = bChangePos;
	}
}
