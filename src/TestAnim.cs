using SweetPotato;
using UnityEngine;

public class TestAnim : MonoBehaviour
{
	public int guid;

	public Animator tanimation;

	public UnitController unit;

	public float speed = 1f;

	public string sfxname;

	public string stateName;

	private void Start()
	{
		tanimation = base.gameObject.GetComponentInChildren<Animator>();
		unit = base.gameObject.GetComponentInParent<UnitController>();
	}
}
