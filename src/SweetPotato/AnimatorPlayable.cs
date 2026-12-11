using System.Collections;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace SweetPotato;

public class AnimatorPlayable : MonoBehaviour
{
	public PlayableGraph playableGraph;

	public AnimationClipPlayable animationClipPlayable;

	public AnimationPlayableOutput playableOutput;

	public AnimationComponent.AnimationClipWrap playerAnimClipWrap;

	public AnimationMixerPlayable mixerPlayable;

	public AnimationMixerPlayable walkMixerPlayable;

	public AnimationStateProxy animationState;

	public Animator animator;

	private Coroutine CrossFadeCoroutine;

	private bool isInit;

	private int m_guid;

	private int m_slot;

	private AnimationComponent.AnimationClipWrap idle;

	private AnimationComponent.AnimationClipWrap walk;

	private AnimationComponent.AnimationClipWrap run;

	private float idleThreshold;

	private float walkThreshold = 0.5f;

	private float runThreshold = 1f;

	private AnimationCurveData curveData;

	private void CreatePlayableGraph()
	{
		if (!(animator == null) && (!playableGraph.IsValid() || !(playableOutput.GetTarget() == animator)))
		{
			if (playableGraph.IsValid())
			{
				playableGraph.Destroy();
			}
			playableGraph = PlayableGraph.Create("AnimationManager" + m_guid + "_" + m_slot);
			playableGraph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
			playableOutput = AnimationPlayableOutput.Create(playableGraph, "Animation", animator);
			mixerPlayable = AnimationMixerPlayable.Create(playableGraph, 2);
			playableOutput.SetSourcePlayable(mixerPlayable);
			walkMixerPlayable = AnimationMixerPlayable.Create(playableGraph, 3);
			mixerPlayable.SetInputWeight(0, 1f);
			playableGraph.Play();
		}
	}

	private void OnDestroy()
	{
		if (m_slot == 0)
		{
			UnGrabAnimationClip();
		}
	}

	public void UnGrabAnimationClip()
	{
		if (idle != null)
		{
			AnimationComponent.RemoveAssetCache(idle.path);
		}
		if (walk != null)
		{
			AnimationComponent.RemoveAssetCache(walk.path);
		}
		if (run != null)
		{
			AnimationComponent.RemoveAssetCache(run.path);
		}
		idle = null;
		walk = null;
		run = null;
		ExitAnimationClipState();
	}

	public void InitWalkMixGraph(Animator animator, AnimationComponent.AnimationClipWrap idle, AnimationComponent.AnimationClipWrap walk, AnimationComponent.AnimationClipWrap run, int guid, int slot)
	{
		this.animator = animator;
		m_guid = guid;
		m_slot = slot;
		this.idle = idle;
		this.walk = walk;
		this.run = run;
		if (idle != null && walk != null && run != null && !isInit)
		{
			CreatePlayableGraph();
			isInit = true;
			AnimationClipPlayable source = AnimationClipPlayable.Create(playableGraph, idle.animationClip);
			AnimationClipPlayable source2 = AnimationClipPlayable.Create(playableGraph, walk.animationClip);
			AnimationClipPlayable source3 = AnimationClipPlayable.Create(playableGraph, run.animationClip);
			playableGraph.Connect(source, 0, walkMixerPlayable, 0);
			playableGraph.Connect(source2, 0, walkMixerPlayable, 1);
			playableGraph.Connect(source3, 0, walkMixerPlayable, 2);
		}
	}

	public void SetWalkSpeed(float walkSpeed)
	{
		float weight = 0f;
		float weight2 = 0f;
		float weight3 = 0f;
		if (walkSpeed < idleThreshold)
		{
			weight = 1f;
		}
		else if (walkSpeed < walkThreshold)
		{
			weight = Mathf.Lerp(1f, 0f, walkSpeed / walkThreshold);
			weight2 = Mathf.Lerp(0f, 1f, walkSpeed / walkThreshold);
		}
		else if (walkSpeed < runThreshold)
		{
			weight2 = Mathf.Lerp(1f, 0f, (walkSpeed - walkThreshold) / (runThreshold - walkThreshold));
			weight3 = Mathf.Lerp(0f, 1f, (walkSpeed - walkThreshold) / (runThreshold - walkThreshold));
		}
		else
		{
			weight3 = 1f;
		}
		walkMixerPlayable.SetInputWeight(0, weight);
		walkMixerPlayable.SetInputWeight(1, weight2);
		walkMixerPlayable.SetInputWeight(2, weight3);
	}

	public void PlayerFreeWalk(Animator animator, float fadetime)
	{
		for (int i = 0; i < 3; i++)
		{
			if (walkMixerPlayable.GetInput(i).IsValid())
			{
				walkMixerPlayable.GetInput(i).SetTime(0.0);
			}
		}
		this.animator = animator;
		CreatePlayableGraph();
		SwitchPlayable();
		mixerPlayable.DisconnectInput(1);
		playableGraph.Connect(walkMixerPlayable, 0, mixerPlayable, 1);
		for (int j = 0; j < 3; j++)
		{
			if (walkMixerPlayable.GetInput(j).IsValid())
			{
				walkMixerPlayable.GetInput(j).SetTime(0.0);
			}
		}
		if (CrossFadeCoroutine != null)
		{
			StopCoroutine(CrossFadeCoroutine);
			CrossFadeCoroutine = null;
		}
		if (fadetime == 0f || !base.gameObject.activeInHierarchy)
		{
			mixerPlayable.SetInputWeight(0, 0f);
			mixerPlayable.SetInputWeight(1, 1f);
		}
		else
		{
			CrossFadeCoroutine = StartCoroutine(CrossFade(mixerPlayable, fadetime));
		}
	}

	public void PlayerAnimCustom(Animator animator, AnimationStateProxy animationState, AnimationComponent.AnimationClipWrap animationClipWrap, float fadetime)
	{
		this.animator = animator;
		if (animationClipWrap == null || animator == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("Animator or AnimationClip is not assigned.");
			}
			return;
		}
		CreatePlayableGraph();
		SwitchPlayable();
		this.animationState = animationState;
		playerAnimClipWrap = animationClipWrap;
		animationClipPlayable = AnimationClipPlayable.Create(playableGraph, animationClipWrap.animationClip);
		mixerPlayable.DisconnectInput(1);
		playableGraph.Connect(animationClipPlayable, 0, mixerPlayable, 1);
		animationClipPlayable.SetTime(0.0);
		if (CrossFadeCoroutine != null)
		{
			StopCoroutine(CrossFadeCoroutine);
			CrossFadeCoroutine = null;
		}
		if (fadetime == 0f || !base.gameObject.activeInHierarchy)
		{
			mixerPlayable.SetInputWeight(0, 0f);
			mixerPlayable.SetInputWeight(1, 1f);
		}
		else
		{
			CrossFadeCoroutine = StartCoroutine(CrossFade(mixerPlayable, fadetime));
		}
	}

	private void ExitAnimationClipState()
	{
		if (curveData != null)
		{
			Resources.UnloadAsset(curveData);
			curveData = null;
		}
		if (playerAnimClipWrap != null)
		{
			AnimationComponent.RemoveAssetCache(playerAnimClipWrap.path);
			playerAnimClipWrap = null;
		}
		if (animationState != null)
		{
			animationState.ExitState();
			animationState = null;
		}
	}

	private void SwitchPlayable()
	{
		if (mixerPlayable.IsValid())
		{
			Playable input = mixerPlayable.GetInput(0);
			Playable input2 = mixerPlayable.GetInput(1);
			mixerPlayable.DisconnectInput(0);
			mixerPlayable.DisconnectInput(1);
			playableGraph.Connect(input2, 0, mixerPlayable, 0);
			playableGraph.Connect(input, 0, mixerPlayable, 1);
			mixerPlayable.SetTime(0.0);
			if (input.IsValid() && !input.Equals(walkMixerPlayable))
			{
				input.Destroy();
			}
			ExitAnimationClipState();
		}
	}

	private IEnumerator CrossFade(AnimationMixerPlayable mixerPlayable, float fadeTime)
	{
		mixerPlayable.SetInputWeight(0, 1f);
		mixerPlayable.SetInputWeight(1, 0f);
		float elapsedTime = 0f;
		while (elapsedTime < fadeTime)
		{
			if (!mixerPlayable.IsValid())
			{
				yield break;
			}
			elapsedTime += Time.deltaTime;
			float num = elapsedTime / fadeTime;
			mixerPlayable.SetInputWeight(0, Mathf.Clamp(1f - num, 0f, 1f));
			mixerPlayable.SetInputWeight(1, Mathf.Clamp(num, 0f, 1f));
			yield return null;
		}
		mixerPlayable.SetInputWeight(0, 0f);
		mixerPlayable.SetInputWeight(1, 1f);
	}

	public bool IsFinishedCurAnim(string name, float targetNormalizedTime)
	{
		if (playerAnimClipWrap == null)
		{
			return false;
		}
		float num = (float)animationClipPlayable.GetTime();
		float length = playerAnimClipWrap.animationClip.length;
		if (num >= length * targetNormalizedTime)
		{
			return true;
		}
		return false;
	}

	public bool IsFinishedCurAnim()
	{
		if (playerAnimClipWrap == null)
		{
			return false;
		}
		if (!animationClipPlayable.IsValid())
		{
			return false;
		}
		if (playerAnimClipWrap.animationClip.isLooping)
		{
			return false;
		}
		float num = (float)animationClipPlayable.GetTime();
		float length = playerAnimClipWrap.animationClip.length;
		if (num >= length)
		{
			return true;
		}
		return false;
	}

	public float GetCurNormalizedTime()
	{
		if (!animationClipPlayable.IsValid())
		{
			return 1f;
		}
		if (playerAnimClipWrap.animationClip.isLooping)
		{
			return 1f;
		}
		float num = (float)animationClipPlayable.GetTime();
		float length = playerAnimClipWrap.animationClip.length;
		return Mathf.Clamp(num / length, 0f, 1f);
	}

	public float GetFloat(string name)
	{
		if (!animationClipPlayable.IsValid() || playerAnimClipWrap == null)
		{
			return 0f;
		}
		if (curveData == null)
		{
			string text = playerAnimClipWrap.path.Replace(".anim", "_camera.asset");
			AssetBundle loadedBundle = ResourceManager.Instance.GetLoadedBundle("Prefab/prefabanimtionclip");
			if (loadedBundle != null)
			{
				curveData = loadedBundle.LoadAsset<AnimationCurveData>(text);
			}
		}
		if (curveData != null)
		{
			float time = (float)animationClipPlayable.GetTime();
			return curveData.curve.Evaluate(time);
		}
		return 0f;
	}
}
