using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;
using UnityEngine.VFX.Utility;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class HDRPWeatherBaseSettings
{
	public Transform m_player;

	public HDRPTimeOfDayWeatherProfile m_weatherProfile;

	public AudioSource m_audioSource;

	public WeatherVFXState m_state;

	public bool m_syncWind;

	[Range(0f, 1f)]
	public float m_currentMaxVolume = 0.5f;

	[Range(0f, 1f)]
	public float m_duration;

	public bool m_allowVFXStateChange = true;

	public bool m_instantiateShaderSettings;

	public bool m_isAdditionalEffect;

	public WeatherShaderData ShaderDataInstance = new WeatherShaderData();

	public WeatherShaderData LerpShaderData = new WeatherShaderData();

	public static HDRPWeatherBaseSettings CreateNewBaseSettings(Transform player, HDRPTimeOfDayWeatherProfile weatherProfile, AudioSource audioSource, WeatherVFXState startingState, float currentMaxVolume, float startDuration)
	{
		return new HDRPWeatherBaseSettings
		{
			m_player = player,
			m_weatherProfile = weatherProfile,
			m_audioSource = audioSource,
			m_state = startingState,
			m_currentMaxVolume = currentMaxVolume,
			m_duration = startDuration
		};
	}

	public void InstanciateShaderInstance()
	{
		if (m_instantiateShaderSettings)
		{
			ShaderDataInstance.m_rainShaderData = RainShaderData.Copy(m_weatherProfile.WeatherShaderData.m_rainShaderData);
			ShaderDataInstance.m_snowShaderData = SnowShaderData.Copy(m_weatherProfile.WeatherShaderData.m_snowShaderData);
			ShaderDataInstance.m_sandShaderData = SandShaderData.Copy(m_weatherProfile.WeatherShaderData.m_sandShaderData);
			LoadDefaultShaderData(ref LerpShaderData, HDRPTimeOfDayAPI.WeatherActive(), m_weatherProfile.WeatherShaderData);
		}
	}

	public void IncreaseDurationValue(float value)
	{
		m_duration += value;
	}

	public void SetWeatherProfile(HDRPTimeOfDayWeatherProfile profile)
	{
		m_weatherProfile = profile;
		if (profile != null)
		{
			InstanciateShaderInstance();
		}
	}

	public void ChangeState(WeatherVFXState state)
	{
		m_state = state;
	}

	public void SetDuration(float duration)
	{
		m_duration = duration;
	}

	public bool CheckIsActive()
	{
		if (m_state == WeatherVFXState.FadeIn)
		{
			if (m_duration >= 1f)
			{
				ChangeState(WeatherVFXState.Active);
				return true;
			}
			return false;
		}
		return m_state == WeatherVFXState.Active;
	}

	public void SetNewCurrentMaxVolume(float value)
	{
		m_currentMaxVolume = value;
	}

	public float GetTransitionDuration()
	{
		if (m_weatherProfile != null)
		{
			return m_weatherProfile.WeatherData.m_transitionDuration;
		}
		return 0f;
	}

	public float GetWeatherEffectVolume()
	{
		if (m_weatherProfile != null)
		{
			return m_weatherProfile.WeatherFXData.m_weatherEffectVolume;
		}
		return 0f;
	}

	public void GetOrCreateAudioSource(GameObject currentObject)
	{
		if (!(m_audioSource != null))
		{
			m_audioSource = currentObject.GetComponent<AudioSource>();
			if (m_audioSource == null)
			{
				m_audioSource = currentObject.AddComponent<AudioSource>();
			}
		}
	}

	public AudioClip GetWeatherAudioClip()
	{
		if (m_weatherProfile != null)
		{
			return m_weatherProfile.WeatherFXData.m_weatherAudio;
		}
		return null;
	}

	public void SetAudioSourceSettings(AudioClip clip, float startingVolume, bool loop, bool startAudioSource)
	{
		if (!(m_audioSource != null))
		{
			return;
		}
		if (clip != null)
		{
			m_audioSource.clip = clip;
		}
		m_audioSource.loop = loop;
		m_audioSource.volume = startingVolume;
		if (startAudioSource)
		{
			if (!m_audioSource.isPlaying)
			{
				m_audioSource.Play();
			}
		}
		else
		{
			m_audioSource.Stop();
		}
	}

	public float LerpFromDuration(float from, float to)
	{
		return Mathf.Lerp(from, to, m_duration);
	}

	public void SetAudioVolume(float value)
	{
		if (m_audioSource != null)
		{
			m_audioSource.volume = value;
		}
	}

	public float GetCurrentVolume()
	{
		return m_currentMaxVolume;
	}

	public float GetRandomValue(float min, float max)
	{
		return UnityEngine.Random.Range(min, max);
	}

	public int GetRandomValue(int min, int max)
	{
		return UnityEngine.Random.Range(min, max);
	}

	public Transform GetActivePlayerTransform()
	{
		HDRPTimeOfDay instance = HDRPTimeOfDay.Instance;
		if (instance != null)
		{
			m_player = instance.Player;
			return instance.Player;
		}
		return null;
	}

	public float GetGroundPosition(Vector3 worldPosition, float yOffsetCheck = 1000f)
	{
		Vector3 origin = worldPosition;
		origin.y += yOffsetCheck;
		if (Physics.Raycast(new Ray(origin, Vector3.down), out var hitInfo))
		{
			Terrain component = hitInfo.transform.GetComponent<Terrain>();
			if (component != null)
			{
				return component.SampleHeight(hitInfo.point);
			}
			return hitInfo.point.y;
		}
		return 0f;
	}

	public HDRPTimeOfDay GetTimeOfDaySystem()
	{
		return HDRPTimeOfDay.Instance;
	}

	public void MoveGameObjectToPlayerPosition(GameObject objectToMove, float yOffset)
	{
		if (objectToMove != null && m_player != null)
		{
			Vector3 position = m_player.position;
			position.y += yOffset;
			objectToMove.transform.position = position;
		}
	}

	public void SetRainPowerValue(float value)
	{
		if (m_weatherProfile != null)
		{
			RainShaderData rainShaderData = ShaderDataInstance.m_rainShaderData;
			rainShaderData.m_rainPower = value;
			WeatherShaderManager.ApplyRainShaderValues(rainShaderData);
		}
	}

	public void SetRainPowerOnTerrainValue(float value)
	{
		if (m_weatherProfile != null)
		{
			RainShaderData rainShaderData = ShaderDataInstance.m_rainShaderData;
			rainShaderData.m_rainPowerOnTerrain = value;
			WeatherShaderManager.ApplyRainShaderValues(rainShaderData);
		}
	}

	public void SetSandPowerValue(float value)
	{
		if (m_weatherProfile != null)
		{
			SandShaderData sandShaderData = ShaderDataInstance.m_sandShaderData;
			sandShaderData.m_sandPower = value;
			WeatherShaderManager.ApplySandShaderValues(sandShaderData);
		}
	}

	public void SetSandPowerOnTerrainValue(float value)
	{
		if (m_weatherProfile != null)
		{
			SandShaderData sandShaderData = ShaderDataInstance.m_sandShaderData;
			sandShaderData.m_sandPowerOnTerrain = value;
			WeatherShaderManager.ApplySandShaderValues(sandShaderData);
		}
	}

	public void SetSnowPowerValue(float value)
	{
		if (m_weatherProfile != null)
		{
			SnowShaderData snowShaderData = ShaderDataInstance.m_snowShaderData;
			snowShaderData.m_snowPower = value;
			WeatherShaderManager.ApplySnowShaderValues(snowShaderData);
		}
	}

	public void SetSnowPowerOnTerrainValue(float value)
	{
		if (m_weatherProfile != null)
		{
			SnowShaderData snowShaderData = ShaderDataInstance.m_snowShaderData;
			snowShaderData.m_snowPowerOnTerrain = value;
			WeatherShaderManager.ApplySnowShaderValues(snowShaderData);
		}
	}

	public void SetSnowMinHeight(float value)
	{
		if (m_weatherProfile != null)
		{
			SnowShaderData snowShaderData = ShaderDataInstance.m_snowShaderData;
			snowShaderData.m_snowMinHeight = value;
			WeatherShaderManager.ApplySnowShaderValues(snowShaderData);
		}
	}

	public Vector3 GetRandomPosition(Vector2 minMax, bool snapToGround, float yOffsetCheck)
	{
		if (m_player == null)
		{
			return Vector3.zero;
		}
		Vector3 vector = new Vector3(m_player.transform.position.x, 0f, m_player.transform.position.z);
		if (GetRandomValue(minMax, out var value))
		{
			vector.x += value;
		}
		else
		{
			vector.x -= value;
		}
		if (GetRandomValue(minMax, out var value2))
		{
			vector.z += value2;
		}
		else
		{
			vector.z -= value2;
		}
		if (snapToGround)
		{
			vector.y = GetGroundPosition(vector, yOffsetCheck);
		}
		return vector;
	}

	public bool GetRandomValue(Vector2 minMax, out float value)
	{
		value = UnityEngine.Random.Range(minMax.x, minMax.y);
		return value >= 0f;
	}

	public bool GetRandomValue(Vector2Int minMax, out int value)
	{
		value = UnityEngine.Random.Range(minMax.x, minMax.y);
		return value >= 0;
	}

	public float LerpFloat(float startValue, float endValue, float time)
	{
		return Mathf.Lerp(startValue, endValue, time);
	}

	public Color LerpColor(Color startValue, Color endValue, float time)
	{
		return Color.Lerp(startValue, endValue, time);
	}

	private void LoadDefaultShaderData(ref WeatherShaderData data, bool weatherActive, WeatherShaderData weatherProfileData)
	{
		data.m_isUsingGTS = false;
		data.m_rainShaderData.m_rainPower = (weatherActive ? 0f : weatherProfileData.m_rainShaderData.m_rainPower);
		data.m_rainShaderData.m_rainPowerOnTerrain = (weatherActive ? 0f : weatherProfileData.m_rainShaderData.m_rainPowerOnTerrain);
		data.m_snowShaderData.m_snowPower = (weatherActive ? 0f : weatherProfileData.m_snowShaderData.m_snowPower);
		data.m_snowShaderData.m_snowPowerOnTerrain = (weatherActive ? 0f : weatherProfileData.m_snowShaderData.m_snowPowerOnTerrain);
		data.m_sandShaderData.m_sandPower = (weatherActive ? 0f : weatherProfileData.m_sandShaderData.m_sandPower);
		data.m_sandShaderData.m_sandPowerOnTerrain = (weatherActive ? 0f : weatherProfileData.m_sandShaderData.m_sandPowerOnTerrain);
	}

	private void LoadGTSShaderData(ref WeatherShaderData data, bool weatherActive, WeatherShaderData weatherProfileData)
	{
		data.m_isUsingGTS = true;
		Vector4 globalVector = Shader.GetGlobalVector(WeatherShaderID.m_TOD_RainDataA);
		data.m_rainShaderData.m_rainPower = (weatherActive ? globalVector.x : weatherProfileData.m_rainShaderData.m_rainPower);
		data.m_rainShaderData.m_rainPowerOnTerrain = (weatherActive ? globalVector.y : weatherProfileData.m_rainShaderData.m_rainPowerOnTerrain);
		data.m_rainShaderData.m_rainMinHeight = (weatherActive ? globalVector.z : weatherProfileData.m_rainShaderData.m_rainMinHeight);
		data.m_rainShaderData.m_rainMaxHeight = (weatherActive ? globalVector.w : weatherProfileData.m_rainShaderData.m_rainMaxHeight);
		Vector4 globalVector2 = Shader.GetGlobalVector(WeatherShaderID.m_TOD_SnowDataA);
		data.m_snowShaderData.m_snowPower = (weatherActive ? globalVector2.x : weatherProfileData.m_snowShaderData.m_snowPower);
		data.m_snowShaderData.m_snowPowerOnTerrain = (weatherActive ? globalVector2.y : weatherProfileData.m_snowShaderData.m_snowPowerOnTerrain);
		data.m_snowShaderData.m_snowMinHeight = (weatherActive ? globalVector2.z : weatherProfileData.m_snowShaderData.m_snowMinHeight);
		Vector4 globalVector3 = Shader.GetGlobalVector(WeatherShaderID.m_TOD_SnowDataB);
		data.m_snowShaderData.m_snowContrast = (weatherActive ? globalVector3.y : weatherProfileData.m_snowShaderData.m_snowContrast);
		data.m_sandShaderData.m_sandPower = (weatherActive ? 0f : weatherProfileData.m_sandShaderData.m_sandPower);
		data.m_sandShaderData.m_sandPowerOnTerrain = (weatherActive ? 0f : weatherProfileData.m_sandShaderData.m_sandPowerOnTerrain);
	}

	public void DestroyVisualEffect(VisualEffect vfx, bool destroyPropertyBinder = true)
	{
		if (destroyPropertyBinder)
		{
			VFXPropertyBinder vFXPropertyBinder = vfx.GetComponent<VFXPropertyBinder>();
			if (vFXPropertyBinder == null)
			{
				vFXPropertyBinder = vfx.GetComponentInChildren<VFXPropertyBinder>();
			}
			if (vFXPropertyBinder != null)
			{
				VFXBinderBase[] components = vFXPropertyBinder.GetComponents<VFXBinderBase>();
				if (components.Length != 0)
				{
					VFXBinderBase[] array = components;
					for (int i = 0; i < array.Length; i++)
					{
						UnityEngine.Object.DestroyImmediate(array[i]);
					}
				}
				vFXPropertyBinder.m_Bindings.Clear();
				UnityEngine.Object.DestroyImmediate(vFXPropertyBinder);
			}
		}
		UnityEngine.Object.DestroyImmediate(vfx);
	}

	public void SetPlayState(VisualEffect vfx, bool state)
	{
		if (vfx != null)
		{
			if (state)
			{
				vfx.Play();
			}
			else
			{
				vfx.Stop();
			}
		}
	}

	public void SetPlayerPosition(VisualEffect vfx, float offsetY, string property)
	{
		if (vfx != null && m_player != null && vfx.HasVector3(property))
		{
			Vector3 position = m_player.transform.position;
			if (offsetY > 0f)
			{
				position.y += offsetY;
			}
			else if (offsetY < 0f)
			{
				position.y -= offsetY;
			}
			vfx.SetVector3(property, position);
		}
	}

	public void SetGradientColorBlend(VisualEffect vfx, string property, AnimationCurve blendCurve, float time)
	{
		if (vfx != null && blendCurve != null && vfx.HasFloat(property))
		{
			vfx.SetFloat(property, Mathf.Clamp01(blendCurve.Evaluate(time)));
		}
	}

	public void SetPlayerPosition(VisualEffect vfx, float offsetY, int property)
	{
		if (vfx != null && m_player != null && vfx.HasVector3(property))
		{
			Vector3 position = m_player.transform.position;
			if (offsetY > 0f)
			{
				position.y += offsetY;
			}
			else if (offsetY < 0f)
			{
				position.y -= offsetY;
			}
			vfx.SetVector3(property, position);
		}
	}

	public void SetPlayerYPosition(VisualEffect vfx, string property)
	{
		if (vfx != null && m_player != null && vfx.HasFloat(property))
		{
			vfx.SetFloat(property, m_player.transform.position.y);
		}
	}

	public void SetPlayerYPosition(VisualEffect vfx, int property)
	{
		if (vfx != null && m_player != null && vfx.HasFloat(property))
		{
			vfx.SetFloat(property, m_player.transform.position.y);
		}
	}

	public void ParentEffectToPlayer(VisualEffect vfx)
	{
		if (vfx != null && m_player != null)
		{
			vfx.transform.SetParent(m_player.transform);
			vfx.transform.localPosition = Vector3.zero;
			vfx.transform.localEulerAngles = Vector3.zero;
		}
	}

	public void SetVisualEffectAsset(VisualEffect vfx, VisualEffectAsset asset)
	{
		if (vfx != null && asset != null)
		{
			vfx.visualEffectAsset = asset;
		}
	}

	public HDRPWeatherVisualEffect GetMainEffect(List<HDRPWeatherVisualEffect> effects)
	{
		foreach (HDRPWeatherVisualEffect effect in effects)
		{
			if (effect.m_mainEffect)
			{
				return effect;
			}
		}
		return null;
	}

	public void SetVisualEffectBool(VisualEffect vfx, bool value, string property)
	{
		if (vfx != null && vfx.HasBool(property))
		{
			vfx.SetBool(property, value);
		}
	}

	public void SetVisualEffectBool(VisualEffect vfx, bool value, int property)
	{
		if (vfx != null && vfx.HasBool(property))
		{
			vfx.SetBool(property, value);
		}
	}

	public void SetVisualEffectFloat(VisualEffect vfx, float value, string property)
	{
		if (vfx != null && vfx.HasFloat(property))
		{
			vfx.SetFloat(property, value);
		}
	}

	public void SetVisualEffectFloat(VisualEffect vfx, float value, int property)
	{
		if (vfx != null && vfx.HasFloat(property))
		{
			vfx.SetFloat(property, value);
		}
	}

	public void SetVisualEffectInt(VisualEffect vfx, int value, string property)
	{
		if (vfx != null && vfx.HasInt(property))
		{
			vfx.SetInt(property, value);
		}
	}

	public void SetVisualEffectInt(VisualEffect vfx, int value, int property)
	{
		if (vfx != null && vfx.HasInt(property))
		{
			vfx.SetInt(property, value);
		}
	}

	public void SetVisualEffectVector(VisualEffect vfx, Vector4 value, string property, VFXVectorType type)
	{
		if (!(vfx != null))
		{
			return;
		}
		switch (type)
		{
		case VFXVectorType.Vector2:
			if (vfx.HasVector2(property))
			{
				vfx.SetVector2(property, value);
			}
			break;
		case VFXVectorType.Vector3:
			if (vfx.HasVector3(property))
			{
				vfx.SetVector3(property, value);
			}
			break;
		case VFXVectorType.Vector4:
			if (vfx.HasVector4(property))
			{
				vfx.SetVector4(property, value);
			}
			break;
		}
	}

	public void SetVisualEffectVector(VisualEffect vfx, Vector4 value, int property, VFXVectorType type)
	{
		if (!(vfx != null))
		{
			return;
		}
		switch (type)
		{
		case VFXVectorType.Vector2:
			if (vfx.HasVector2(property))
			{
				vfx.SetVector2(property, value);
			}
			break;
		case VFXVectorType.Vector3:
			if (vfx.HasVector3(property))
			{
				vfx.SetVector3(property, value);
			}
			break;
		case VFXVectorType.Vector4:
			if (vfx.HasVector4(property))
			{
				vfx.SetVector4(property, value);
			}
			break;
		}
	}

	public void SetVisualEffectGradient(VisualEffect vfx, Gradient value, string property)
	{
		if (vfx != null && vfx.HasGradient(property))
		{
			vfx.SetGradient(property, value);
		}
	}

	public void SetVisualEffectGradient(VisualEffect vfx, Gradient value, int property)
	{
		if (vfx != null && vfx.HasGradient(property))
		{
			vfx.SetGradient(property, value);
		}
	}

	public void SetVisualEffectAnimationCurve(VisualEffect vfx, AnimationCurve value, string property)
	{
		if (vfx != null && vfx.HasAnimationCurve(property))
		{
			vfx.SetAnimationCurve(property, value);
		}
	}

	public void SetVisualEffectAnimationCurve(VisualEffect vfx, AnimationCurve value, int property)
	{
		if (vfx != null && vfx.HasAnimationCurve(property))
		{
			vfx.SetAnimationCurve(property, value);
		}
	}

	public void SetVisualEffectMesh(VisualEffect vfx, Mesh value, string property)
	{
		if (vfx != null && vfx.HasMesh(property))
		{
			vfx.SetMesh(property, value);
		}
	}

	public void SetVisualEffectMesh(VisualEffect vfx, Mesh value, int property)
	{
		if (vfx != null && vfx.HasMesh(property))
		{
			vfx.SetMesh(property, value);
		}
	}

	public bool GetVisualEffectBoolValue(VisualEffect vfx, string property)
	{
		if (vfx != null && vfx.HasBool(property))
		{
			return vfx.GetBool(property);
		}
		return false;
	}

	public bool GetVisualEffectBoolValue(VisualEffect vfx, int property)
	{
		if (vfx != null && vfx.HasBool(property))
		{
			return vfx.GetBool(property);
		}
		return false;
	}

	public float GetVisualEffectFloatValue(VisualEffect vfx, string property)
	{
		if (vfx != null && vfx.HasFloat(property))
		{
			return vfx.GetFloat(property);
		}
		return -1f;
	}

	public float GetVisualEffectFloatValue(VisualEffect vfx, int property)
	{
		if (vfx != null && vfx.HasFloat(property))
		{
			return vfx.GetFloat(property);
		}
		return -1f;
	}

	public int GetVisualEffectIntValue(VisualEffect vfx, string property)
	{
		if (vfx != null && vfx.HasInt(property))
		{
			return vfx.GetInt(property);
		}
		return -1;
	}

	public int GetVisualEffectIntValue(VisualEffect vfx, int property)
	{
		if (vfx != null && vfx.HasInt(property))
		{
			return vfx.GetInt(property);
		}
		return -1;
	}

	public Vector4 GetVisualEffectVectorValue(VisualEffect vfx, string property)
	{
		if (vfx != null)
		{
			if (vfx.HasVector2(property))
			{
				Vector2 vector = vfx.GetVector2(property);
				return new Vector4(vector.x, vector.y, 0f, 0f);
			}
			if (vfx.HasVector3(property))
			{
				Vector3 vector2 = vfx.GetVector3(property);
				return new Vector4(vector2.x, vector2.y, vector2.z, 0f);
			}
			if (vfx.HasVector4(property))
			{
				return vfx.GetVector4(property);
			}
		}
		return Vector4.zero;
	}

	public Vector4 GetVisualEffectVectorValue(VisualEffect vfx, int property)
	{
		if (vfx != null)
		{
			if (vfx.HasVector2(property))
			{
				Vector2 vector = vfx.GetVector2(property);
				return new Vector4(vector.x, vector.y, 0f, 0f);
			}
			if (vfx.HasVector3(property))
			{
				Vector3 vector2 = vfx.GetVector3(property);
				return new Vector4(vector2.x, vector2.y, vector2.z, 0f);
			}
			if (vfx.HasVector4(property))
			{
				return vfx.GetVector4(property);
			}
		}
		return Vector4.zero;
	}

	public Gradient GetVisualEffectGradientValue(VisualEffect vfx, string property)
	{
		if (vfx != null && vfx.HasGradient(property))
		{
			return vfx.GetGradient(property);
		}
		return null;
	}

	public Gradient GetVisualEffectGradientValue(VisualEffect vfx, int property)
	{
		if (vfx != null && vfx.HasGradient(property))
		{
			return vfx.GetGradient(property);
		}
		return null;
	}

	public AnimationCurve GetVisualEffectAnimationCurveValue(VisualEffect vfx, string property)
	{
		if (vfx != null && vfx.HasAnimationCurve(property))
		{
			return vfx.GetAnimationCurve(property);
		}
		return null;
	}

	public AnimationCurve GetVisualEffectGAnimationCurveValue(VisualEffect vfx, int property)
	{
		if (vfx != null && vfx.HasAnimationCurve(property))
		{
			return vfx.GetAnimationCurve(property);
		}
		return null;
	}

	public Mesh GetVisualEffectMeshValue(VisualEffect vfx, string property)
	{
		if (vfx != null && vfx.HasMesh(property))
		{
			return vfx.GetMesh(property);
		}
		return null;
	}

	public Mesh GetVisualEffectMeshValue(VisualEffect vfx, int property)
	{
		if (vfx != null && vfx.HasMesh(property))
		{
			return vfx.GetMesh(property);
		}
		return null;
	}
}
