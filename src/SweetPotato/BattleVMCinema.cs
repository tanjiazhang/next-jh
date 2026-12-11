using Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

namespace SweetPotato;

public class BattleVMCinema : MonoBehaviour
{
	public CinemachineVirtualCamera cinema;

	public float hight = 2f;

	public float rotateX = 50f;

	public Vector3 targetPos;

	public float posX;

	public float posY;

	public float limit = 15f;

	private void Awake()
	{
		base.gameObject.name = "BattleVMCinema";
	}

	private void Update()
	{
		_ = targetPos;
		base.transform.LookAt(targetPos);
		Input.GetAxis("Mouse ScrollWheel");
		_ = 0f;
		if (Input.GetMouseButtonDown(1))
		{
			float axis = Input.GetAxis("Mouse X");
			if (axis != 0f)
			{
				float value = cinema.transform.position.x + 2f * axis;
				value = Mathf.Clamp(value, -15f, 15f);
				cinema.transform.position = new Vector3(value, cinema.transform.position.y, cinema.transform.position.z);
			}
		}
	}

	public void SetPosition(Vector3 pos)
	{
		targetPos = pos;
		cinema.transform.localPosition = Vector3.zero;
	}

	public void SetEnable(bool enable)
	{
		CreateCinema();
		cinema.enabled = enable;
		cinema.Priority = (enable ? 50 : 0);
		RandomNpcManager.Instance.PlayerAreaRefresh();
	}

	public void CreateCinema()
	{
		if (cinema == null)
		{
			cinema = base.transform.AddComponent<CinemachineVirtualCamera>();
		}
	}
}
