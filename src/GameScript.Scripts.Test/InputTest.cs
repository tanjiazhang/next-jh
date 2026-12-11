using UnityEngine;

namespace GameScript.Scripts.Test;

public class InputTest : MonoBehaviour
{
	public PlayerInputAction m_PlayerInputAction;

	private void Awake()
	{
		m_PlayerInputAction = new PlayerInputAction();
		m_PlayerInputAction.Enable();
	}

	private void Update()
	{
		Vector2 vector = m_PlayerInputAction.Main.Move.ReadValue<Vector2>();
		if ((vector.x != 0f || vector.y != 0f) && Debuger.EnableLog)
		{
			Debuger.Log(vector);
		}
	}
}
