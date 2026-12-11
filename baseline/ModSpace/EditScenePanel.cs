using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ModSpace;

public class EditScenePanel : MonoBehaviour
{
	public Button btn_model;

	public Toggle tog_query;

	public RectTransform rightRect;

	[Header("位置")]
	public TMP_InputField x_input;

	public TMP_InputField y_input;

	public TMP_InputField z_input;

	public Button btn_copy1;

	[Header("选择")]
	public TMP_InputField o_input;

	public Button btn_copy2;

	[Header("位置调整")]
	public Button btn_up;

	public Button btn_down;

	public Button btn_left;

	public Button btn_right;

	public Button btn_y_up;

	public Button btn_y_down;

	private bool isclickui;

	private Transform selectedObj;

	private Vector3 m_DragStartPoint;

	private void Awake()
	{
		btn_model.onClick.AddListener(CloseScene);
		btn_copy1.onClick.AddListener(CopyPos);
		btn_copy2.onClick.AddListener(CopyRot);
		btn_up.onClick.AddListener(delegate
		{
			selectedObj.transform.Translate(Vector3.forward / 5f, Space.Self);
			x_input.SetTextWithoutNotify(selectedObj.transform.position.x.ToString());
		});
		btn_down.onClick.AddListener(delegate
		{
			selectedObj.transform.Translate(-Vector3.forward / 5f, Space.Self);
			x_input.SetTextWithoutNotify(selectedObj.transform.position.x.ToString());
		});
		btn_left.onClick.AddListener(delegate
		{
			selectedObj.transform.Translate(-Vector3.right, Space.Self);
			z_input.SetTextWithoutNotify(selectedObj.transform.position.z.ToString());
		});
		btn_right.onClick.AddListener(delegate
		{
			selectedObj.transform.Translate(Vector3.right, Space.Self);
			z_input.SetTextWithoutNotify(selectedObj.transform.position.z.ToString());
		});
		btn_y_up.onClick.AddListener(delegate
		{
			selectedObj.transform.Translate(Vector3.up / 5f);
			y_input.SetTextWithoutNotify(selectedObj.transform.position.y.ToString());
		});
		btn_y_down.onClick.AddListener(delegate
		{
			selectedObj.transform.Translate(-Vector3.up / 5f);
			y_input.SetTextWithoutNotify(selectedObj.transform.position.y.ToString());
		});
		x_input.onValueChanged.AddListener(delegate(string value)
		{
			if (float.TryParse(value, out var result))
			{
				selectedObj.position = new Vector3(result, selectedObj.position.y, selectedObj.position.z);
			}
		});
		y_input.onValueChanged.AddListener(delegate(string value)
		{
			if (float.TryParse(value, out var result))
			{
				selectedObj.position = new Vector3(selectedObj.position.x, result, selectedObj.position.z);
			}
		});
		z_input.onValueChanged.AddListener(delegate(string value)
		{
			if (float.TryParse(value, out var result))
			{
				selectedObj.position = new Vector3(selectedObj.position.x, selectedObj.position.y, result);
			}
		});
		o_input.onValueChanged.AddListener(delegate(string value)
		{
			if (float.TryParse(value, out var result))
			{
				selectedObj.rotation = Quaternion.Euler(0f, result, 0f);
			}
		});
	}

	private void Update()
	{
		isclickui = EventSystem.current.IsPointerOverGameObject();
		if (isclickui)
		{
			return;
		}
		if (Input.GetMouseButtonDown(0) && tog_query.isOn)
		{
			if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hitInfo))
			{
				Transform transform = hitInfo.transform;
				if (selectedObj != transform)
				{
					if (selectedObj != null)
					{
						SetColor(Color.red);
					}
					if (transform.GetComponent<ShowEditObjID>() == null)
					{
						GameObject gameObject = Object.Instantiate(ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/editmodel/Sphere.prefab"));
						gameObject.GetComponent<Renderer>().material.color = Color.red;
						gameObject.transform.parent = AppGame.Instance._ObjectRoot.transform;
						gameObject.transform.localScale = Vector3.one;
						gameObject.transform.position = hitInfo.point;
						gameObject.transform.rotation = Quaternion.Euler(Vector3.zero);
						gameObject.AddComponent<ShowEditObjID>();
						selectedObj = gameObject.transform;
					}
					else
					{
						selectedObj = transform;
					}
					SetColor(Color.yellow);
				}
				m_DragStartPoint = selectedObj.position;
				SetPosText(selectedObj.position, selectedObj.rotation.y);
				ShowOrHidePanel(show: true);
			}
			else
			{
				ShowOrHidePanel(show: false);
			}
		}
		if (!Input.GetMouseButton(0) || !tog_query.isOn || !(selectedObj != null))
		{
			return;
		}
		Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
		RaycastHit[] array = Physics.RaycastAll(ray);
		if (array.Length == 0)
		{
			return;
		}
		RaycastHit raycastHit = (from e in array.ToList()
			where e.transform != selectedObj
			select e).FirstOrDefault();
		foreach (RaycastHit item in from e in array.ToList()
			where e.transform != selectedObj
			select e)
		{
			if (Vector3.Distance(ray.origin, item.point) < Vector3.Distance(ray.origin, raycastHit.point))
			{
				raycastHit = item;
			}
		}
		if (!(raycastHit.transform == null) && !(raycastHit.transform == selectedObj) && !(Vector3.Distance(m_DragStartPoint, raycastHit.point) < 0.3f))
		{
			selectedObj.transform.position = raycastHit.point;
			SetPosText(selectedObj.transform.position, selectedObj.transform.rotation.y);
		}
	}

	private void SetColor(Color color)
	{
		MeshRenderer[] componentsInChildren = selectedObj.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].material.color = color;
		}
	}

	private void Query()
	{
	}

	private void CopyPos()
	{
		GUIUtility.systemCopyBuffer = "x:" + x_input.text + ";y:" + y_input.text + ";z:" + z_input.text;
		SweetPotato.Tools.ShowItemUsedPop(LocalString.copysuccess);
	}

	private void CopyRot()
	{
		GUIUtility.systemCopyBuffer = "o:" + o_input.text;
		SweetPotato.Tools.ShowItemUsedPop(LocalString.copysuccess);
	}

	private void SetPosText(Vector3 vector, float rotation)
	{
		x_input.SetTextWithoutNotify(vector.x.ToString());
		y_input.SetTextWithoutNotify(vector.y.ToString());
		z_input.SetTextWithoutNotify(vector.z.ToString());
		o_input.SetTextWithoutNotify(rotation.ToString());
	}

	public void ShowOrHidePanel(bool show)
	{
		rightRect.SetActivate(show);
	}

	public void CloseScene()
	{
		MonoSingleton<ModelView>.Instance?.CloseScene();
		ShowOrHidePanel(show: false);
		tog_query.SetActivate(active: false);
		btn_model.GetComponent<RectTransform>().anchoredPosition = new Vector2(-200f, 0f);
	}

	public void LookScene()
	{
		tog_query.SetActivate(active: true);
		tog_query.isOn = false;
		btn_model.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
	}
}
