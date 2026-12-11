using UnityEngine;

public class DebugShow : MonoBehaviour
{
	public bool Log = true;

	private Vector2 m_scroll;

	public GUIStyle labelStyle;

	private string m_logs = "";

	internal void OnEnable()
	{
		Application.logMessageReceived += HandleLog;
	}

	internal void OnDisable()
	{
		Application.logMessageReceived -= HandleLog;
	}

	private void Start()
	{
		labelStyle = new GUIStyle();
		labelStyle.fontSize = 30;
	}

	private void HandleLog(string logString, string stackTrace, LogType type)
	{
	}
}
