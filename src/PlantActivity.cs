using UnityEngine;
using UnityEngine.UI;

public class PlantActivity : MonoBehaviour
{
	public enum PlantState
	{

	}

	public Button btnPlant;

	public Button btnWeeding;

	public Button btnReap;

	public Button btnIrrigate;

	public Button btnDeinsec;

	public Button btnLeava;

	private void Awake()
	{
		btnPlant.onClick.AddListener(StartPlanting);
		btnPlant.onClick.AddListener(StartWeeding);
		btnPlant.onClick.AddListener(StartReaping);
		btnPlant.onClick.AddListener(StartIrrigating);
		btnPlant.onClick.AddListener(StartDeinsecing);
		btnPlant.onClick.AddListener(StopPlanting);
	}

	private void StartPlanting()
	{
	}

	private void StartWeeding()
	{
	}

	private void StartReaping()
	{
	}

	private void StartIrrigating()
	{
	}

	private void StartDeinsecing()
	{
	}

	private void StopPlanting()
	{
	}

	public void Show(bool isShow = true)
	{
		base.gameObject.SetActive(isShow);
	}
}
