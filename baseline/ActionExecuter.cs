using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ActionExecuter : MonoBehaviour
{
	[Header("Component")]
	public GameObject obj_State;

	public GameObject obj_StateSld;

	public GameObject obj_Performer;

	public Image sld_State;

	public TextMeshProUGUI txt_State;

	public Transform tf_Pool;

	public PopPerformer performer;

	[SerializeField]
	private float stateTime;

	[SerializeField]
	private float stateTimer;

	public bool canCancle = true;

	private string animName;

	private UnityAction uAc;

	private UnityAction<float> uAcf;

	private float uAcfParam;

	private Queue<PopPerformer> popQueue = new Queue<PopPerformer>();

	private List<PopPerformer> tempPop = new List<PopPerformer>();

	public bool finishToIdel;

	private void Update()
	{
		if (tempPop.Count > 0)
		{
			List<PopPerformer> list = new List<PopPerformer>();
			for (int i = 0; i < tempPop.Count; i++)
			{
				if (!tempPop[i].Moving)
				{
					list.Add(tempPop[i]);
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				EnQueue(list[j]);
				tempPop.Remove(list[j]);
			}
		}
		if (PlayerController.Instance != null)
		{
			DoPlayerAction();
		}
	}

	public void DoActionWithNoParameter(float time, string stateName, string animName, UnityAction uAc)
	{
		if (!IsPlayerDoingAction())
		{
			this.uAc = uAc;
			SetupActionState(time, stateName, animName);
		}
	}

	public void DoActionWithOneFloatParameter(float time, string stateName, string animName, UnityAction<float> uAcf, float uAcfValue)
	{
		if (!IsPlayerDoingAction())
		{
			this.uAcf = uAcf;
			uAcfParam = uAcfValue;
			SetupActionState(time, stateName, animName);
		}
	}

	public void DoPlayerAction()
	{
		if (!IsPlayerDoingAction())
		{
			return;
		}
		if (canCancle && (Input.GetKeyDown(KeyCode.Space) || PlayerController.Instance.IsOutOfControl()))
		{
			StopAction();
			return;
		}
		if (stateTimer > 0f)
		{
			stateTimer -= Time.deltaTime;
			sld_State.fillAmount = stateTimer / stateTime;
			return;
		}
		if (uAc != null && uAc.Target != null)
		{
			uAc?.Invoke();
		}
		uAc = null;
		if (uAcf != null && uAcf.Target != null)
		{
			uAcf?.Invoke(uAcfParam);
		}
		uAcf = null;
		obj_StateSld.SetActive(value: false);
		obj_State.SetActive(value: false);
		PlayerController.Instance.m_CanCastSpell = true;
		PlayerController.Instance.DoingAction = false;
		if (finishToIdel)
		{
			PlayerController.Instance.m_AnimationComponent.PlayAnim("idle", 0.1f);
		}
	}

	public void StopAction()
	{
		uAc = null;
		uAcf = null;
		obj_StateSld.SetActive(value: false);
		obj_State.SetActive(value: false);
		PlayerController.Instance.m_CanCastSpell = true;
		PlayerController.Instance.DoingAction = false;
	}

	public void PopMsgWithPortrait(string param)
	{
		performer.PopMsg(param, withPortrait: true);
	}

	public void PopMessage(string param)
	{
		PopPerformer popPerformer = DeQueue();
		popPerformer.PopMsg(param);
		tempPop.Add(popPerformer);
	}

	public void SetupActionState(float time, string stateName, string animName, bool noAnim = false, bool canCancle = true, bool finishToIdel = true)
	{
		stateTime = (stateTimer = time);
		obj_State.SetActive(!string.IsNullOrEmpty(stateName));
		obj_StateSld.SetActive(value: true);
		PrintStateContent(stateName);
		if (!noAnim)
		{
			PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
			PlayerController.Instance.m_AnimationComponent.PlayAnim(animName, 0.1f);
		}
		this.canCancle = canCancle;
		this.animName = animName;
		this.finishToIdel = finishToIdel;
		PlayerController.Instance.m_CanCastSpell = false;
		PlayerController.Instance.DoingAction = true;
		DoPlayerAction();
	}

	private bool IsPlayerDoingAction()
	{
		if (!PlayerController.Instance.DoingAction && uAc == null)
		{
			return uAcf != null;
		}
		return true;
	}

	public void ResetAll()
	{
		sld_State.fillAmount = 1f;
		stateTime = 0f;
		stateTimer = 0f;
		uAc = null;
		uAcf = null;
	}

	public void UpdateSldValue(float value)
	{
		sld_State.fillAmount = value;
	}

	public void PrintStateContent(string stateName)
	{
		txt_State.SetLocalText(stateName);
	}

	public void SetActive(bool param)
	{
		base.gameObject.SetActive(param);
	}

	public void Hide()
	{
		obj_State.SetActive(value: false);
		obj_Performer.SetActive(value: false);
		obj_StateSld.SetActive(value: false);
	}

	private void EnQueue(PopPerformer current)
	{
		popQueue.Enqueue(current);
		current.gameObject.SetActive(value: false);
	}

	private PopPerformer DeQueue()
	{
		if (popQueue.Count <= 0)
		{
			return Object.Instantiate(performer, tf_Pool);
		}
		PopPerformer popPerformer = popQueue.Dequeue();
		popPerformer.gameObject.SetActive(value: true);
		return popPerformer;
	}
}
