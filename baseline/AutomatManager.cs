using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using SweetPotato.GambleGame;
using SweetPotato.Identity;
using SweetPotato.MiniGames.GeZi1;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AutomatManager
{
	public delegate bool HandlerExeFunc(AutomatScript component, CallFunc callFunc);

	public static Dictionary<string, HandlerExeFunc> handlerMap = new Dictionary<string, HandlerExeFunc>(500);

	private static int randomRange = 10000;

	private int[] m_random = new int[100];

	public static bool m_gSlopeDirectionLeft = false;

	public static float[] g_nNearByAngle = new float[6] { 45f, -45f, 90f, -90f, 135f, -135f };

	public AutomatManager()
	{
		if (handlerMap.Count == 0)
		{
			handlerMap["ExecuteScript"] = Script_ExecuteScript;
			handlerMap["RunScript"] = Script_RunScript;
			handlerMap["IsRunScript"] = Script_IsRunScript;
			handlerMap["ForceRemoveScript"] = Script_ForceRemoveScript;
			handlerMap["PauseScript"] = Script_PauseScript;
			handlerMap["ResumeScript"] = Script_ResumeScript;
			handlerMap["JumpScript"] = Script_JumpScript;
			handlerMap["PauseFightScript"] = Script_PauseFightScript;
			handlerMap["ResumeFightScript"] = Script_ResumeFightScript;
			handlerMap["ShowFogingView"] = Script_ShowFogingView;
			handlerMap["Exit"] = Script_Exit;
			handlerMap["RunCinematic"] = Script_RunCinematic;
			handlerMap["RunCinematic2"] = Script_RunCinematic2;
			handlerMap["IsEndCinematic"] = Script_IsEndCinematic;
			handlerMap["Dialog"] = Script_Dialog;
			handlerMap["IsEndDialog"] = Script_IsEndDialog;
			handlerMap["WaitForSeconds"] = Script_WaitForSeconds;
			handlerMap["IsTimeCountEnd"] = Script_IsTimeCountEnd;
			handlerMap["RunTutorial"] = Script_RunTutorial;
			handlerMap["IsEndTutorial"] = Script_IsEndTutorial;
			handlerMap["MoveToHelpPoint"] = Script_MoveToHelpPoint;
			handlerMap["IsArriveHelpPoint"] = Script_IsArriveHelpPoint;
			handlerMap["ShowSpellCell"] = Script_ShowSpellCell;
			handlerMap["IsShowSpellCellEnd"] = Script_IsShowSpellCellEnd;
			handlerMap["IsOpenSwitchEnemy"] = Script_IsOpenSwitchEnemy;
			handlerMap["CreatureScriptEnd"] = Script_CreatureScriptEnd;
			handlerMap["PlayBorn"] = Script_PlayBorn;
			handlerMap["PlayDie"] = Script_PlayDie;
			handlerMap["BeginCinematic"] = Script_BeginCinematic;
			handlerMap["EndCinematic"] = Script_EndCinematic;
			handlerMap["StartColorBack"] = Script_StartColorBack;
			handlerMap["IsTopmostFormByName"] = Script_IsTopmostFormByName;
			handlerMap["IsCreateGangComplete"] = Script_IsCreateGangComplete;
			handlerMap["GetMenpaiHaogan"] = Script_GetMenpaiHaogan;
			handlerMap["AddMenpaiHaogan"] = Script_AddMenpaiHaogan;
			handlerMap["IsLoadSceneComplete"] = Script_IsLoadSceneComplete;
			handlerMap["IsGang"] = Script_IsGang;
			handlerMap["BlackScreen"] = Script_BlackScreen;
			handlerMap["WhiteScreen"] = Script_WhiteScreen;
			handlerMap["CreateDynamicNpc"] = Script_CreateDynamicNpc;
			handlerMap["CreateDynamicNpcandWalk"] = Script_CreateDynamicNpcandWalk;
			handlerMap["CreateDynamicNpcInCircle"] = Script_CreateDynamicNpcInCircle;
			handlerMap["CreateCubeCollider"] = Script_CreateCubeCollider;
			handlerMap["DeleteCubeCollider"] = Script_DeleteCubeCollider;
			handlerMap["PauseTriggerUpdate"] = Script_PauseTriggerUpdate;
			handlerMap["ResumeTriggerUpdate"] = Script_ResumeTriggerUpdate;
			handlerMap["ActiveGameObject"] = Script_ActiveGameObject;
			handlerMap["ActiveGameObjectInRoot"] = Script_ActiveGameObjectInRoot;
			handlerMap["Random"] = Script_Random;
			handlerMap["StartCounter"] = Script_StartCounter;
			handlerMap["AddCounter"] = Script_AddCounter;
			handlerMap["ClearCounter"] = Script_ClearCounter;
			handlerMap["StartUnitCounter"] = Script_StartUnitCounter;
			handlerMap["AddUnitCounter"] = Script_AddUnitCounter;
			handlerMap["ClearUnitCounter"] = Script_ClearUnitCounter;
			handlerMap["HasUnitCounterCounted"] = Script_HasUnitCounterCounted;
			handlerMap["StartTimer"] = Script_StartTimer;
			handlerMap["StopTimer"] = Script_StopTimer;
			handlerMap["HasTimerCounted"] = Script_HasTimerCounted;
			handlerMap["LoadShake"] = Script_LoadShake;
			handlerMap["AutoFindPathSureSpawnPoint"] = Script_AutoFindPathSureSpawnPoint;
			handlerMap["SetScriptNotFunction"] = Script_SetScriptNotFunction;
			handlerMap["RemoveSelf"] = Script_RemoveSelf;
			handlerMap["FindPathPoint"] = Script_FindPathPoint;
			handlerMap["FindPathPoint2"] = Script_FindPathPoint2;
			handlerMap["FindPathPoint2Count"] = Script_FindPathPoint2Count;
			handlerMap["FindPathPoint2Success"] = Script_FindPathPoint2Success;
			handlerMap["FindPathPointStart"] = Script_FindPathPointStart;
			handlerMap["FindWayToDbPos"] = Script_FindWayToDbPos;
			handlerMap["IsFindSucess"] = Script_IsFindSucess;
			handlerMap["IsPathFinding"] = Script_IsPathFinding;
			handlerMap["HasCounterCounted"] = Script_HasCounterCounted;
			handlerMap["PlayCeshidemo"] = Script_PlayCeshidemo;
			handlerMap["CastSpell"] = Script_CastSpell;
			handlerMap["CastSpellRootMove"] = Script_CastSpellRootMove;
			handlerMap["IsPostCastDelay"] = Script_IsPostCastDelay;
			handlerMap["IsInCoolDown"] = Script_IsInCoolDown;
			handlerMap["IsFightRandomSuc"] = Script_IsFightRandomSuc;
			handlerMap["IsInSpellRange"] = Script_IsInSpellRange;
			handlerMap["IsInChaos"] = Script_IsInChaos;
			handlerMap["CastInRangeSpell"] = Script_CastInRangeSpell;
			handlerMap["CastSpellFromList"] = Script_CastSpellFromList;
			handlerMap["HasSpellByDesignType"] = Script_HasSpellByDesignType;
			handlerMap["CastSpellByDesignType"] = Script_CastSpellByDesignType;
			handlerMap["SetForceNotCull"] = Script_SetForceNotCull;
			handlerMap["MoveToPosition"] = Script_MoveToPosition;
			handlerMap["StopFindWay"] = Script_StopFindWay;
			handlerMap["StopMove"] = Script_StopMove;
			handlerMap["StartWave"] = Script_StartWave;
			handlerMap["CreateCustomGang"] = Script_CreateCustomGang;
			handlerMap["IsCustomMenPaiManagerEnough"] = Script_IsCustomMenPaiManagerEnough;
			handlerMap["AddNpcEquip"] = Script_AddNpcEquip;
			handlerMap["RemoveNpcEquip"] = Script_RemoveNpcEquip;
			handlerMap["AddMenPaiManager"] = Script_AddMenPaiManager;
			handlerMap["HasMenPaiManager"] = Script_HasMenPaiManager;
			handlerMap["AddMenPaiShengWang"] = Script_AddMenPaiShengWang;
			handlerMap["RemoveMenPaiManager"] = Script_RemoveMenPaiManager;
			handlerMap["AddHouseManager"] = Script_AddHouseManager;
			handlerMap["IsMenPaiShengWangMoreThan"] = Script_IsMenPaiShengWangMoreThan;
			handlerMap["RemoveHouseManager"] = Script_RemoveHouseManager;
			handlerMap["QuestConditionAdd"] = Script_QuestConditionAdd;
			handlerMap["IsLoadComplete"] = Script_IsLoadComplete;
			handlerMap["IsSceneLoadComplete"] = Script_IsSceneLoadComplete;
			handlerMap["IsNpcLoadBodyComplete"] = Script_IsNpcLoadBodyComplete;
			handlerMap["IsHurtRecover"] = Script_IsHurtRecover;
			handlerMap["IsInControlBuff"] = Script_IsInControlBuff;
			handlerMap["IsMainViewShow"] = Script_IsMainViewShow;
			handlerMap["IsLuanZouState"] = Script_IsLuanZouState;
			handlerMap["PopDialog"] = Script_PopDialog;
			handlerMap["PopDialogPlotJieYi"] = Script_PopDialogPlotJieYi;
			handlerMap["PopRandomDialog"] = Script_PopRandomDialog;
			handlerMap["AcceptNpcTargetItem"] = Script_AcceptNpcTargetItem;
			handlerMap["SetNpcTargetItemFlag"] = Script_SetNpcTargetItemFlag;
			handlerMap["IsPlayerHasNpcTargetItem"] = Script_IsPlayerHasNpcTargetItem;
			handlerMap["GetKillRandomNpcTime"] = Script_GetKillRandomNpcTime;
			handlerMap["GetFightRandomNpcTime"] = Script_GetFightRandomNpcTime;
			handlerMap["CopyNpcData"] = Script_CopyNpcData;
			handlerMap["PopDialogByHugeNum"] = Script_PopDialogByHugeNum;
			handlerMap["PopDialogByDefine"] = Script_PopDialogByDefine;
			handlerMap["StopPaoPao"] = Script_StopPaoPao;
			handlerMap["IsClosePaoPao"] = Script_IsClosePaoPao;
			handlerMap["IsCloseMusicView"] = Script_IsCloseMusicView;
			handlerMap["IsCloseShopView"] = Script_IsCloseShopView;
			handlerMap["IsCloseDialog"] = Script_IsCloseDialog;
			handlerMap["IsYesDialog"] = Script_IsYesDialog;
			handlerMap["PopConditionDialog"] = Script_PopConditionDialog;
			handlerMap["FinishQuestById"] = Script_FinishQuestById;
			handlerMap["QuestTriggerChuanWen"] = Script_QuestTriggerChuanWen;
			handlerMap["IsPlayerHasChuanWen"] = Script_IsPlayerHasChuanWen;
			handlerMap["PopMassageView"] = Script_PopMassageView;
			handlerMap["CloseLearnViewNew"] = Script_CloseLearnViewNew;
			handlerMap["HasUnFinishedQuest"] = Script_HasUnFinishedQuest;
			handlerMap["UnFinishedQuest"] = Script_UnFinishedQuest;
			handlerMap["IsConditionsFinished"] = Script_IsConditionsFinished;
			handlerMap["HasFinishedQuest"] = Script_HasFinishedQuest;
			handlerMap["HasNoneQuest"] = Script_HasNoneQuest;
			handlerMap["PopRandomAnswer"] = Script_PopRandomAnswer;
			handlerMap["PopStringDlg"] = Script_PopStringDlg;
			handlerMap["StrDlgSelect"] = Script_StrDlgSelect;
			handlerMap["IsRandomAnswerComplete"] = Script_IsRandomAnswerComplete;
			handlerMap["IsRandomAnswerAllRight"] = Script_IsRandomAnswerAllRight;
			handlerMap["AddFailedQuest"] = Script_AddFailedQuest;
			handlerMap["AcceptQuestById"] = Script_AcceptQuestById;
			handlerMap["HasQustById"] = Script_HasQustById;
			handlerMap["HasNotFinishQuestSection"] = Script_HasNotFinishQuestSection;
			handlerMap["PopMusicView"] = Script_PopMusicView;
			handlerMap["StartAnswer"] = Script_StartAnswer;
			handlerMap["IsAnswerDialogFinish"] = Script_IsAnswerDialogFinish;
			handlerMap["IsAnswerDialogFinishNew"] = Script_IsAnswerDialogFinishNew;
			handlerMap["InitAnswer"] = Script_InitAnswer;
			handlerMap["InitAnswerMod"] = Script_InitAnswerMod;
			handlerMap["IsAnswerSelected"] = Script_IsAnswerSelected;
			handlerMap["IsAnswerSelectedNew"] = Script_IsAnswerSelectedNew;
			handlerMap["InitAnswerExtra"] = Script_InitAnswerExtra;
			handlerMap["InitAnswerNew"] = Script_InitAnswerNew;
			handlerMap["IsAnswerExtraSelected"] = Script_IsAnswerExtraSelected;
			handlerMap["PopAnswer"] = Script_PopAnswer;
			handlerMap["PopAnswerNew"] = Script_PopAnswerNew;
			handlerMap["ModifyMenPaiHaogan"] = Script_ModifyMenPaiHaogan;
			handlerMap["ShowMenpaiHaogan"] = Script_ShowMenpaiHaogan;
			handlerMap["EnterRandBattle"] = Script_EnterRandBattle;
			handlerMap["EnterBossRandBattle"] = Script_EnterBossRandBattle;
			handlerMap["EnterYunBiaoBattle"] = Script_EnterYunBiaoBattle;
			handlerMap["EnterRandBattleSelf"] = Script_EnterRandBattleSelf;
			handlerMap["SetNpcDead"] = Script_SetNpcDead;
			handlerMap["SetNpcDeadWithCurNpc"] = Script_SetNpcDeadWithCurNpc;
			handlerMap["IsNpcLoadComplete"] = Script_IsNpcLoadComplete;
			handlerMap["PopPushBoxView"] = Script_PopPushBoxView;
			handlerMap["IsPushBoxOver"] = Script_IsPushBoxOver;
			handlerMap["IsPushBoxWin"] = Script_IsPushBoxWin;
			handlerMap["IsUnitAttri"] = Script_IsUnitAttri;
			handlerMap["AddUnitAttri"] = Script_AddUnitAttri;
			handlerMap["AddUnitAttriTemp"] = Script_AddUnitAttriTemp;
			handlerMap["AddUnitGongLiRatio"] = Script_AddUnitGongLiRatio;
			handlerMap["AddFactionGongLiRatio"] = Script_AddFactionGongLiRatio;
			handlerMap["GetUnitAttri"] = Script_GetUnitAttri;
			handlerMap["GetInteractNpcId"] = Script_GetInteractNpcId;
			handlerMap["GetUnitAttriFly"] = Script_GetUnitAttriFly;
			handlerMap["SetAttackTarget"] = Script_SetAttackTarget;
			handlerMap["SubtractTriggerCount"] = Script_SubtractTriggerCount;
			handlerMap["Randoms"] = Script_Randoms;
			handlerMap["GetRandoms"] = Script_GetRandoms;
			handlerMap["EnterBattle"] = Script_EnterBattle;
			handlerMap["EnterHJHBattle"] = Script_EnterHJHBattle;
			handlerMap["IsDeployFinish"] = Script_IsDeployFinish;
			handlerMap["SetGangPowerAddPct"] = Script_SetGangPowerAddPct;
			handlerMap["FullRoleState"] = Script_FullRoleState;
			handlerMap["IsMatchUnitHpPercent"] = Script_IsMatchUnitHpPercent;
			handlerMap["IsMatchUnitMpPercent"] = Script_IsMatchUnitMpPercent;
			handlerMap["CastCinimaticSpell"] = Script_CastCinimaticSpell;
			handlerMap["HasMassage"] = Script_HasMassage;
			handlerMap["SetShowDis"] = Script_SetShowDis;
			handlerMap["LookAtInitDirction"] = Script_LookAtInitDirction;
			handlerMap["LookAtHero"] = Script_LookAtHero;
			handlerMap["LookAtHeroById"] = Script_LookAtHeroById;
			handlerMap["LookAtTarget"] = Script_LookAtTarget;
			handlerMap["EnterXiuXian"] = Script_EnterXiuXian;
			handlerMap["ExitXiuXian"] = Script_ExitXiuXian;
			handlerMap["CinematicResume"] = Script_CinematicResume;
			handlerMap["SetNpcShowHide"] = Script_SetNpcShowHide;
			handlerMap["SetSelfNpcShowHide"] = Script_SetSelfNpcShowHide;
			handlerMap["SetNpcCanBeAttack"] = Script_SetNpcCanBeAttack;
			handlerMap["SetNpcCantBeAttack"] = Script_SetNpcCantBeAttack;
			handlerMap["SetNpcSelfCanBeAttack"] = Script_SetNpcSelfCanBeAttack;
			handlerMap["ClearNpcWinState"] = Script_ClearNpcWinState;
			handlerMap["SetNpcCanBeAttackRange"] = Script_SetNpcCanBeAttackRange;
			handlerMap["SetNpcCantBeAttackRange"] = Script_SetNpcCantBeAttackRange;
			handlerMap["SetGlobalNpcState"] = Script_SetGlobalNpcState;
			handlerMap["AddItemByItemId"] = Script_AddItemByItemId;
			handlerMap["AddItemByItemIdWithCurNpc"] = Script_AddItemByItemIdWithCurNpc;
			handlerMap["SetFollowWithCurNpc"] = Script_SetFollowWithCurNpc;
			handlerMap["SetNpcPostion"] = Script_SetNpcPostion;
			handlerMap["SetNpcPostionWithCurNpc"] = Script_SetNpcPostionWithCurNpc;
			handlerMap["SetNpc2DbPostion"] = Script_SetNpc2DbPostion;
			handlerMap["SetHuBiaoState"] = Script_SetHuBiaoState;
			handlerMap["SetSceneTimeStart"] = Script_SetSceneTimeStart;
			handlerMap["SetSceneTime"] = Script_SetSceneTime;
			handlerMap["SetTodEnable"] = Script_SetTodEnable;
			handlerMap["KickFromTeam"] = Script_KickFromTeam;
			handlerMap["SetAsHeroine"] = Script_SetAsHeroine;
			handlerMap["InviteToTeam"] = Script_InviteToTeam;
			handlerMap["CanInviteToTeam"] = Script_CanInviteToTeam;
			handlerMap["IsTeamUnit"] = Script_IsTeamUnit;
			handlerMap["NpcPathMove"] = Script_NpcPathMove;
			handlerMap["OpenEquipUpView"] = Script_OpenEquipUpView;
			handlerMap["OpenWineView"] = Script_OpenWineView;
			handlerMap["OpenMedicineView"] = Script_OpenMedicineView;
			handlerMap["OpenWashIntensifyView"] = Script_OpenWashIntensifyView;
			handlerMap["JoinGang"] = Script_JoinGang;
			handlerMap["QuitGang"] = Script_QuitGang;
			handlerMap["IsGangMember"] = Script_IsGangMember;
			handlerMap["AddTudiByID"] = Script_AddTudiByID;
			handlerMap["RemoveTudiByID"] = Script_RemoveTudiByID;
			handlerMap["SetBattlePostScript"] = Script_SetBattlePostScript;
			handlerMap["CanSetNormalPostScript"] = Script_CanSetNormalPostScript;
			handlerMap["SetNormalPostScript"] = Script_SetNormalPostScript;
			handlerMap["EnterAutomatScript"] = Script_EnterAutomatScript;
			handlerMap["ReplaceAutomatScript"] = Script_ReplaceAutomatScript;
			handlerMap["SetHJHComplete"] = Script_SetHJHComplete;
			handlerMap["Communication"] = Script_Communication;
			handlerMap["StartDongChaView"] = Script_StartDongChaView;
			handlerMap["StartSteal"] = Script_StartSteal;
			handlerMap["StealItemFromInteractNpc"] = Script_StealItemFromInteractNpc;
			handlerMap["RefreshXiaYunBangAndTongZhiPlayer"] = Script_RefreshXiaYunBangAndTongZhiPlayer;
			handlerMap["RefreshShenBingBang"] = Script_RefreshShenBingBang;
			handlerMap["SetQuestFollowNpc"] = Script_SetQuestFollowNpc;
			handlerMap["PickoutQuestFollowNpc"] = Script_PickoutQuestFollowNpc;
			handlerMap["PopMsgBox"] = Script_PopMsgBox;
			handlerMap["AddMailRole"] = Script_AddMailRole;
			handlerMap["AddMail"] = Script_AddMail;
			handlerMap["CheckFeiGeFinish"] = Script_CheckFeiGeFinish;
			handlerMap["FlyToPoint"] = Script_FlyToPoint;
			handlerMap["PlayAnim"] = Script_PlayAnim;
			handlerMap["IsPlayAnim"] = Script_IsPlayAnim;
			handlerMap["GetDLCVersion"] = Script_GetDLCVersion;
			handlerMap["PlayAnimRandom"] = Script_PlayAnimRandom;
			handlerMap["PlayDefaultAnim"] = Script_PlayDefaultAnim;
			handlerMap["IsPlayLastAnimFinish"] = Script_IsPlayLastAnimFinish;
			handlerMap["IsPlayAnimFinish"] = Script_IsPlayAnimFinish;
			handlerMap["IsPlayDisLessThan"] = Script_IsPlayDisLessThan;
			handlerMap["IsNpcClose2Point"] = Script_IsNpcClose2Point;
			handlerMap["AutoFindPath"] = Script_AutoFindPath;
			handlerMap["MoveAlongPoint"] = Script_MoveAlongPoint;
			handlerMap["TeleportRandomNpc"] = Script_TeleportRandomNpc;
			handlerMap["MoveAlongWayPoint"] = Script_MoveAlongWayPoint;
			handlerMap["IsMoveAlongPointFinish"] = Script_IsMoveAlongPointFinish;
			handlerMap["AutoFindPathWalk"] = Script_AutoFindPathWalk;
			handlerMap["AutoFindPathBySpeed"] = Script_AutoFindPathBySpeed;
			handlerMap["AutoFindPathBySpeedBack"] = Script_AutoFindPathBySpeedBack;
			handlerMap["IsMoveFinished"] = Script_IsMoveFinished;
			handlerMap["IsDead"] = Script_IsDead;
			handlerMap["ExitDialog"] = Script_ExitDialog;
			handlerMap["IsNpcChatViewClose"] = Script_IsNpcChatViewClose;
			handlerMap["Start"] = Script_StartScript;
			handlerMap["Pause"] = Script_Pause;
			handlerMap["SetSpeed"] = Script_SetSpeed;
			handlerMap["OpenForm"] = Script_OpenForm;
			handlerMap["IsCloseForm"] = Script_IsCloseForm;
			handlerMap["SetNpcClick"] = Script_SetNpcClick;
			handlerMap["SetNpcTalked"] = Script_SetNpcTalked;
			handlerMap["IsNpcTalked"] = Script_IsNpcTalked;
			handlerMap["IsAutoNpcTalked"] = Script_IsAutoNpcTalked;
			handlerMap["DeleteAutoNpcTalked"] = Script_DeleteAutoNpcTalked;
			handlerMap["ShowTouchInput"] = Script_ShowTouchInput;
			handlerMap["SetCameraCinematicMove"] = Script_SetCameraCinematicMove;
			handlerMap["ActivateCameraBrain"] = Script_ActivateCameraBrain;
			handlerMap["SetCameraRotateAroundPoint"] = Script_SetCameraRotateAroundPoint;
			handlerMap["SetFollowTarget"] = Script_SetFollowTarget;
			handlerMap["SetFollowTarget2"] = Script_SetFollowTarget2;
			handlerMap["CameraLookAtUnit"] = Script_CameraLookAtUnit;
			handlerMap["ShowBlackScreen"] = Script_ShowBlackScreen;
			handlerMap["ForceFinishBlackScreen"] = Script_ForceFinishBlackScreen;
			handlerMap["StartBlackScreen"] = Script_StartBlackScreen;
			handlerMap["StartBlackScreenNew"] = Script_StartBlackScreenNew;
			handlerMap["IsBlackScreenShowFaded"] = Script_IsBlackScreenShowFaded;
			handlerMap["HideBlackScreen"] = Script_HideBlackScreen;
			handlerMap["IsHideBlackScreenFinished"] = Script_IsHideBlackScreenFinished;
			handlerMap["IsCameraActivityFinish"] = Script_IsCameraActivityFinish;
			handlerMap["IsMove2CinematicCode"] = Script_IsMove2CinematicCode;
			handlerMap["AllowPlayerAction"] = Script_AllowPlayerAction;
			handlerMap["EquipItem"] = Script_EquipItem;
			handlerMap["RemoveItem"] = Script_RemoveItem;
			handlerMap["PlayerAttriResetFieldFull"] = Script_PlayerAttriResetFieldFull;
			handlerMap["SetLianZhaoConfig"] = Script_SetLianZhaoConfig;
			handlerMap["LearnMiJi"] = Script_LearnMiJi;
			handlerMap["LearnSpell"] = Script_LearnSpell;
			handlerMap["EquipSpell"] = Script_EquipSpell;
			handlerMap["UnEquipSpell"] = Script_UnEquipSpell;
			handlerMap["ForceShowNode"] = Script_ForceShowNode;
			handlerMap["MiJiLingWu"] = Script_MiJiLingWu;
			handlerMap["ForceMiJiLingWu"] = Script_ForceMiJiLingWu;
			handlerMap["MiJiNodeIsActive"] = Script_MiJiNodeIsActive;
			handlerMap["MiJiLingWuAndRefresh"] = Script_MiJiLingWuAndRefresh;
			handlerMap["PushXiaQi"] = Script_PushXiaQi;
			handlerMap["PopHireView"] = Script_PopHireView;
			handlerMap["IsClickNpcFollow"] = Script_IsClickNpcFollow;
			handlerMap["IsTriggerNpcFollow"] = Script_IsTriggerNpcFollow;
			handlerMap["IsTriggerActived"] = Script_IsTriggerActived;
			handlerMap["IsNpcInPlayerTeam"] = Script_IsNpcInPlayerTeam;
			handlerMap["IsInMap"] = Script_IsInMap;
			handlerMap["IsInHuBiao"] = Script_IsInHuBiao;
			handlerMap["GetHuBiaoValue"] = Script_GetHuBiaoValue;
			handlerMap["ExitNpcFollowScript"] = Script_ExitNpcFollowScript;
			handlerMap["ShowAllFollowNpc"] = Script_ShowAllFollowNpc;
			handlerMap["IsTeamFightPower"] = Script_IsTeamFightPower;
			handlerMap["ActiveTutorial"] = Script_ActiveTutorial;
			handlerMap["IsInTutorial"] = Script_IsInTutorial;
			handlerMap["ActiveDianTi"] = Script_ActiveDianTi;
			handlerMap["BeginCameraCinematic2"] = Script_BeginCameraCinematic2;
			handlerMap["TeleportFromCinematicMap2LastMap"] = Script_TeleportFromCinematicMap2LastMap;
			handlerMap["SetCameraCinematic2Target"] = Script_SetCameraCinematic2Target;
			handlerMap["SetCameraCinematicFollowNpc"] = Script_SetCameraCinematicFollowNpc;
			handlerMap["SetCameraCinematic2FixCurrentPos"] = Script_SetCameraCinematic2FixCurrentPos;
			handlerMap["IsUnitOwnedSingleItemCount"] = Script_IsUnitOwnedSingleItemCount;
			handlerMap["IsUnitOwnedSingleItemCountWithCurNpc"] = Script_IsUnitOwnedSingleItemCountWithCurNpc;
			handlerMap["IsUnitOwnEnoughItemsCount"] = Script_IsUnitOwnEnoughItemsCount;
			handlerMap["IsUnitOwnedTypeItem"] = Script_IsUnitOwnedTypeItem;
			handlerMap["UnitUseItemWithCount"] = Script_UnitUseItemWithCount;
			handlerMap["UnitUseItemWithCountEx"] = Script_UnitUseItemWithCountEx;
			handlerMap["UnitUseItemImmediately"] = Script_UnitUseItemImmediately;
			handlerMap["HasSingleItemByType"] = Script_HasSingleItemByType;
			handlerMap["GetUseItemCount"] = Script_GetUseItemCount;
			handlerMap["GetUseBookItemCount"] = Script_GetUseBookItemCount;
			handlerMap["ClearUseItemCount"] = Script_ClearUseItemCount;
			handlerMap["ForceActiveQingGongNode"] = Script_ForceActiveQingGongNode;
			handlerMap["ForceActiveJingMaiNode"] = Script_ForceActiveJingMaiNode;
			handlerMap["IsNpcSocialValue"] = Script_IsNpcSocialValue;
			handlerMap["AddNpcSocialValue"] = Script_AddNpcSocialValue;
			handlerMap["SetNpcShowHideRange"] = Script_SetNpcShowHideRange;
			handlerMap["SetNpcSocialTalkData"] = Script_SetNpcSocialTalkData;
			handlerMap["IsNpcSocialTalkData"] = Script_IsNpcSocialTalkData;
			handlerMap["TeleportToBornPoint"] = Script_TeleportToBornPoint;
			handlerMap["TeleportToPosition"] = Script_TeleportToPosition;
			handlerMap["TeleportToTeleportController"] = Script_TeleportToTeleportController;
			handlerMap["SetNotTriggerNextTime"] = Script_SetNotTriggerNextTime;
			handlerMap["GameOver"] = Script_GameOver;
			handlerMap["IsChessOver"] = Script_IsChessOver;
			handlerMap["IsChessPlayerWin"] = Script_IsChessPlayerWin;
			handlerMap["CastSpawnpointSpell"] = Script_CastSpawnpointSpell;
			handlerMap["PopPaopaoSelf"] = Script_PopPaopaoSelf;
			handlerMap["HasGameEnd"] = Script_HasGameEnd;
			handlerMap["IsRecodeInput"] = Script_IsRecodeInput;
			handlerMap["DisableCanCombo"] = Script_DisableCanCombo;
			handlerMap["IsPlayerCanCombo"] = Script_IsPlayerCanCombo;
			handlerMap["ClearRecodeInput"] = Script_ClearRecodeInput;
			handlerMap["PlayAttackerSfx"] = Script_PlayAttackerSfx;
			handlerMap["PlayNpcSfx"] = Script_PlayNpcSfx;
			handlerMap["RemoveNpcSfx"] = Script_RemoveNpcSfx;
			handlerMap["PlayVictimSfx"] = Script_PlayVictimSfx;
			handlerMap["Freeze"] = Script_Freeze;
			handlerMap["FindAttackTarget"] = Script_FindAttackTarget;
			handlerMap["CrossAttackerAnim2Target"] = Script_CrossAttackerAnim2Target;
			handlerMap["BanMove"] = Script_BanMove;
			handlerMap["CrossVictimAnim2Target"] = Script_CrossVictimAnim2Target;
			handlerMap["HasVictim"] = Script_HasVictim;
			handlerMap["GetBeingComboCount"] = Script_GetBeingComboCount;
			handlerMap["ResetComboCount"] = Script_ResetComboCount;
			handlerMap["HasAttackTarget"] = Script_HasAttackTarget;
			handlerMap["IsAnimPlayProgress"] = Script_IsAnimPlayProgress;
			handlerMap["LoadAnimToObject"] = Script_LoadAnimToObject;
			handlerMap["RemoveAnimToObject"] = Script_RemoveAnimToObject;
			handlerMap["IsAnimPlayType"] = Script_IsAnimPlayType;
			handlerMap["IsPlayerAnimPlayType"] = Script_IsPlayerAnimPlayType;
			handlerMap["IsPlayerInCombat"] = Script_IsPlayerInCombat;
			handlerMap["IsAnimPlaying"] = Script_IsAnimPlaying;
			handlerMap["IsAnimatorPlayingNotTransation"] = Script_IsAnimatorPlayingNotTransation;
			handlerMap["IsAnimNotPlaying"] = Script_IsAnimNotPlaying;
			handlerMap["HasEnemyInSight"] = Script_HasEnemyInSight;
			handlerMap["IsTargetInWarnRange"] = Script_IsTargetInWarnRange;
			handlerMap["BeingAttacked"] = Script_BeingAttacked;
			handlerMap["IsMoveInControl"] = Script_IsMoveInControl;
			handlerMap["MoveToTarget"] = Script_MoveToTarget;
			handlerMap["TryMoveToTarget"] = Script_TryMoveToTarget;
			handlerMap["ClimeTree"] = Script_ClimeTree;
			handlerMap["ResetTree"] = Script_ResetTree;
			handlerMap["IsClimingTree"] = Script_IsClimingTree;
			handlerMap["MoveFootBack"] = Script_MoveFootBack;
			handlerMap["MoveFootBackTargetBase"] = Script_MoveFootBackTargetBase;
			handlerMap["MoveTargetBase"] = Script_MoveTargetBase;
			handlerMap["MoveToTargetRotate"] = Script_MoveToTargetRotate;
			handlerMap["MoveToTargetRotateAuto"] = Script_MoveToTargetRotateAuto;
			handlerMap["MoveToTargetRotateAuto2"] = Script_MoveToTargetRotateAuto2;
			handlerMap["MoveToTargetRotateAuto3"] = Script_MoveToTargetRotateAuto3;
			handlerMap["GetRotateToTargetDis"] = Script_GetRotateToTargetDis;
			handlerMap["StopRotateToTarget"] = Script_StopRotateToTarget;
			handlerMap["IsRotateFinish"] = Script_IsRotateFinish;
			handlerMap["IsFriendInCombat"] = Script_IsFriendInCombat;
			handlerMap["PrepareAttack"] = Script_PrepareAttack;
			handlerMap["HasFriendPrepareAttack"] = Script_HasFriendPrepareAttack;
			handlerMap["HasFriendInDis"] = Script_HasFriendInDis;
			handlerMap["EnableRootMove"] = Script_EnableRootMove;
			handlerMap["EnableNpcRootMove"] = Script_EnableNpcRootMove;
			handlerMap["EnableTargetRootMove"] = Script_EnableTargetRootMove;
			handlerMap["HasFriendInDisIgnoreMove"] = Script_HasFriendInDisIgnoreMove;
			handlerMap["SetInWarnCombat"] = Script_SetInWarnCombat;
			handlerMap["GetDisToTarget"] = Script_GetDisToTarget;
			handlerMap["ShouldRefreshMoveToTarget"] = Script_ShouldRefreshMoveToTarget;
			handlerMap["IsAttackInRange"] = Script_IsAttackInRange;
			handlerMap["IsOutOfAttackInRange"] = Script_IsOutOfAttackInRange;
			handlerMap["IsCastingSpell"] = Script_IsCastingSpell;
			handlerMap["IsCastingSpell2"] = Script_IsCastingSpell2;
			handlerMap["IsCastingSpell3"] = Script_IsCastingSpell3;
			handlerMap["Attack"] = Script_Attack;
			handlerMap["OutOfTrackingRange"] = Script_OutOfTrackingRange;
			handlerMap["OutOfYRange"] = Script_OutOfYRange;
			handlerMap["OutOfPlayerRange"] = Script_OutOfPlayerRange;
			handlerMap["SetComsumeQingGong"] = Script_SetComsumeQingGong;
			handlerMap["RotateToInputOrTarget"] = Script_RotateToInputOrTarget;
			handlerMap["ClearSpellRotation"] = Script_ClearSpellRotation;
			handlerMap["CastAttackEffect"] = Script_CastAttackEffect;
			handlerMap["RemoveAttackEffect"] = Script_RemoveAttackEffect;
			handlerMap["IsNpcWined"] = Script_IsNpcWined;
			handlerMap["IsNpcRangeWin"] = Script_IsNpcRangeWin;
			handlerMap["PrintLog"] = Script_PrintLog;
			handlerMap["IsMatchCondition"] = Script_IsMatchCondition;
			handlerMap["OpenSelectQuestReward"] = Script_OpenSelectQuestReward;
			handlerMap["DisToPlayer"] = Script_DisToPlayer;
			handlerMap["ShowKeyTip"] = Script_ShowKeyTip;
			handlerMap["AddTmpState"] = Script_AddTmpState;
			handlerMap["ViewOpened"] = Script_ViewOpened;
			handlerMap["OpenForm"] = Script_OpenForm;
			handlerMap["AddSceneState"] = Script_AddSceneState;
			handlerMap["ClearTmpState"] = Script_ClearTmpState;
			handlerMap["ChangeSceneState"] = Script_ChangeSceneState;
			handlerMap["IsAnimComplete"] = Script_IsAnimComplete;
			handlerMap["CheckState"] = Script_CheckState;
			handlerMap["ControlToPositionThenPlayAnim"] = Script_ControlToPositionThenPlayAnim;
			handlerMap["MoveToEnterCombatPos"] = Script_MoveToEnterCombatPos;
			handlerMap["MoveToPlayer"] = Script_MoveToPlayer;
			handlerMap["IsOnWater"] = Script_IsOnWater;
			handlerMap["IsPlayerOnWater"] = Script_IsPlayerOnWater;
			handlerMap["IsTargetNotOnNav"] = Script_IsTargetNotOnNav;
			handlerMap["IsNeedSlopeMove"] = Script_IsNeedSlopeMove;
			handlerMap["SlopeMove"] = Script_SlopeMove;
			handlerMap["ResetHPMP"] = Script_ResetHPMP;
			handlerMap["SlopeMoveAuto"] = Script_SlopeMoveAuto;
			handlerMap["AddFightState"] = Script_AddFightState;
			handlerMap["RemoveFightState"] = Script_RemoveFightState;
			handlerMap["IsFriendBeAttack"] = Script_IsFriendBeAttack;
			handlerMap["IsInTargetAttackRange"] = Script_IsInTargetAttackRange;
			handlerMap["CloseView"] = Script_CloseView;
			handlerMap["CloseViewNew"] = Script_CloseViewNew;
			handlerMap["PlayMouldAnim"] = Script_PlayMouldAnim;
			handlerMap["PlayerCanAttack"] = Script_PlayerCanAttack;
			handlerMap["OpenBox"] = Script_OpenBox;
			handlerMap["OpenBoxSelf"] = Script_OpenBoxSelf;
			handlerMap["PopMsgsInAction"] = Script_PopMsgsInAction;
			handlerMap["WandingOnly"] = Script_WandingOnly;
			handlerMap["Fade"] = Script_Fade;
			handlerMap["PreLoadMainSprite"] = Script_PreLoadMainSprite;
			handlerMap["ClearPreSprites"] = Script_ClearPreSprites;
			handlerMap["ChangeFadeSprite"] = Script_ChangeFadeSprite;
			handlerMap["FadeIn"] = Script_FadeIn;
			handlerMap["FadeOut"] = Script_FadeOut;
			handlerMap["HasFadeInFinished"] = Script_HasFadeInFinished;
			handlerMap["HasFadeOutFinished"] = Script_HasFadeOutFinished;
			handlerMap["CheckTask"] = Script_CheckTask;
			handlerMap["ShowPaopao"] = Script_ShowPaopao;
			handlerMap["IsLianZhaoNodeEquip"] = Script_IsLianZhaoNodeEquip;
			handlerMap["IsWeaponType"] = Script_IsWeaponType;
			handlerMap["ClearPlayerAttackCount"] = Script_ClearPlayerAttackCount;
			handlerMap["GameObjectDoRotate"] = Script_GameObjectDoRotate;
			handlerMap["GameObjectDoScale"] = Script_GameObjectDoScale;
			handlerMap["GetUnitToUnitDistance"] = Script_GetUnitToUnitDistance;
			handlerMap["GetPlayerToSelfDistance"] = Script_GetPlayerToSelfDistance;
			handlerMap["NavMoveUnitToUnit"] = Script_NavMoveUnitToUnit;
			handlerMap["PlayerNavToSelfFront"] = Script_PlayerNavToSelfFront;
			handlerMap["GetGuidHp"] = Script_GetGuidHp;
			handlerMap["UnitLearnPeiFang"] = Script_UnitLearnPeiFang;
			handlerMap["UnitAddEnemyDamageLimit"] = Script_UnitAddEnemyDamageLimit;
			handlerMap["UnitRemoveEnemyDamageLimit"] = Script_UnitRemoveEnemyDamageLimit;
			handlerMap["IsBubbleFinised"] = Script_IsBubbleFinised;
			handlerMap["GameObjectDoLocalPosition"] = Script_GameObjectDoLocalPosition;
			handlerMap["ShowDoingXiulianActionPanel"] = Script_ShowDoingXiulianActionPanel;
			handlerMap["IsPlayerDead"] = Script_IsPlayerDead;
			handlerMap["InitMurenzhuang"] = Script_InitMurenzhuang;
			handlerMap["HideNpcHpBar"] = Script_HideNpcHpBar;
			handlerMap["SetNpcsTipType"] = Script_SetNpcsTipType;
			handlerMap["SetNpcsHpLock"] = Script_SetNpcsHpLock;
			handlerMap["HasVictimByGuid"] = Script_HasVictimByGuid;
			handlerMap["ChangeLianwumuzhuangState"] = Script_ChangeLianwumuzhuangState;
			handlerMap["PlayAnimBySceneInteractiveState"] = Script_PlayAnimBySceneInteractiveState;
			handlerMap["ChangeNpcSubType"] = Script_ChangeNpcSubType;
			handlerMap["PlayAnimBySceneInteractiveState2"] = Script_PlayAnimBySceneInteractiveState2;
			handlerMap["GameObjectAnimatorSetBool"] = Script_GameObjectAnimatorSetBool;
			handlerMap["GetGameObjectCurrentAnimatorStateProgress"] = Script_GetGameObjectCurrentAnimatorStateProgress;
			handlerMap["GameObjectPlayAnim"] = Script_GameObjectPlayAnim;
			handlerMap["SetGameObjectAnimatorLayerWeight"] = Script_SetGameObjectAnimatorLayerWeight;
			handlerMap["IsInTheInteract"] = Script_IsInTheInteract;
			handlerMap["CheckSceneInteractiveState"] = Script_CheckSceneInteractiveState;
			handlerMap["SaveSceneObjectAnim"] = Script_SaveSceneObjectAnim;
			handlerMap["HaveUnit"] = Script_HaveUnit;
			handlerMap["AddRandomItems"] = Script_AddRandomItems;
			handlerMap["CheckBagFreeSlot"] = Script_CheckBagFreeSlot;
			handlerMap["CheckJustNowGetItemId"] = Script_CheckJustNowGetItemId;
			handlerMap["ChangeSceneInteractiveState"] = Script_ChangeSceneInteractiveState;
			handlerMap["CheckSceneInteractiveStateWithOpt"] = Script_CheckSceneInteractiveStateWithOpt;
			handlerMap["CastSpellByGuid"] = Script_CastSpellByGuid;
			handlerMap["MoveUnitToAnotherUnitFront"] = Script_MoveUnitToAnotherUnitFront;
			handlerMap["MoveUnitToPos"] = Script_MoveUnitToPos;
			handlerMap["InitJianChi"] = Script_InitJianChi;
			handlerMap["NavMoveUnitToCloseGameObjectFront"] = Script_NavMoveUnitToCloseGameObjectFront;
			handlerMap["HideSavedGameObject"] = Script_HideSavedGameObject;
			handlerMap["AllNotHaveGameObject"] = Script_AllNotHaveGameObject;
			handlerMap["CheckNpcIsActive"] = Script_CheckNpcIsActive;
			handlerMap["InitRigui"] = Script_InitRigui;
			handlerMap["SetGameObjectAnimProgressByGameTime"] = Script_SetGameObjectAnimProgressByGameTime;
			handlerMap["CheckGameTime"] = Script_CheckGameTime;
			handlerMap["ShowOrHideGameObject"] = Script_ShowOrHideGameObject;
			handlerMap["ShowOrHideGameObjectByPrefab"] = Script_ShowOrHideGameObjectByPrefab;
			handlerMap["ShowHideBattleWall"] = Script_ShowHideBattleWall;
			handlerMap["CheckEntityIsInArea"] = Script_CheckEntityIsInArea;
			handlerMap["CreateEffect"] = Script_CreateEffect;
			handlerMap["DestroyEffect"] = Script_DestroyEffect;
			handlerMap["GameObjectCopyMaterial"] = Script_GameObjectCopyMaterial;
			handlerMap["SetGameObjectMaterialFloat"] = Script_SetGameObjectMaterialFloat;
			handlerMap["CheckPlayerIsOnGround"] = Script_CheckPlayerIsOnGround;
			handlerMap["SetGameObjectEmissiveIntensity"] = Script_SetGameObjectEmissiveIntensity;
			handlerMap["GetUnitLastBeDamageValue"] = Script_GetUnitLastBeDamageValue;
			handlerMap["LootItemByGroupId"] = Script_LootItemByGroupId;
			handlerMap["HasGameObject"] = Script_HasGameObject;
			handlerMap["IsChatToNpc"] = Script_IsChatToNpc;
			handlerMap["SetGameObjectMaterialColor"] = Script_SetGameObjectMaterialColor;
			handlerMap["InitBagua"] = Script_InitBagua;
			handlerMap["AddList"] = Script_AddList;
			handlerMap["CheckList"] = Script_CheckList;
			handlerMap["InstantiateGameobject"] = Script_InstantiateGameobject;
			handlerMap["InstantiateGameobjectToStatePos"] = Script_InstantiateGameobjectToStatePos;
			handlerMap["SetPlayerChatDistance"] = Script_SetPlayerChatDistance;
			handlerMap["SetPlayerFarChatNpc"] = Script_SetPlayerFarChatNpc;
			handlerMap["MoveGameobjectToUnitPosition"] = Script_MoveGameobjectToUnitPosition;
			handlerMap["CheckAreaHaveTagGameObject"] = Script_CheckAreaHaveTagGameObject;
			handlerMap["FixTagGameobjectPositionToMeshPoint"] = Script_FixTagGameobjectPositionToMeshPoint;
			handlerMap["DestryObjByTag"] = Script_DestryObjByTag;
			handlerMap["SetPlayerStateQiju"] = Script_SetPlayerStateQiju;
			handlerMap["ShowPlayerQizi"] = Script_ShowPlayerQizi;
			handlerMap["SetNpcCanChat"] = Script_SetNpcCanChat;
			handlerMap["SetSelfCanChat"] = Script_SetSelfCanChat;
			handlerMap["PlayerEnterIdleState"] = Script_PlayerEnterIdleState;
			handlerMap["InitGuanYinChi"] = Script_InitGuanYinChi;
			handlerMap["PlayerPushForwardUnit"] = Script_PlayerPushForwardUnit;
			handlerMap["GetUnitCloseGameObjDistance"] = Script_GetUnitCloseGameObjDistance;
			handlerMap["AddGameObjectPosition"] = Script_AddGameObjectPosition;
			handlerMap["RemoveComponentByName"] = Script_RemoveComponentByName;
			handlerMap["SceneIsLoaded"] = Script_SceneIsLoaded;
			handlerMap["SaveGameobjectPos"] = Script_SaveGameobjectPos;
			handlerMap["SetGameobjectFromSavePos"] = Script_SetGameobjectFromSavePos;
			handlerMap["AddUnitStunt"] = Script_AddUnitStunt;
			handlerMap["RemoveUnitStunt"] = Script_RemoveUnitStunt;
			handlerMap["CheckUnitHaveStunt"] = Script_UnitHaveStunt;
			handlerMap["UnitOnHPChanged"] = Script_UnitOnHPChanged;
			handlerMap["IsUnitInObjLocalRect"] = Script_IsUnitInObjLocalRect;
			handlerMap["ObjAddComponent"] = Script_ObjAddComponent;
			handlerMap["InitDici"] = Script_InitDici;
			handlerMap["OpenFormView"] = Script_OpenFormView;
			handlerMap["IsFormClosed"] = Script_IsFormClosed;
			handlerMap["IsPingTuSuccess"] = Script_IsPingTuSuccess;
			handlerMap["SetGBVisible"] = Script_SetGBVisible;
			handlerMap["CheckNpcLiWu"] = Script_CheckNpcLiWu;
			handlerMap["CheckInteractNpcJieYuanOrJieYi"] = Script_CheckInteractNpcJieYuanOrJieYi;
			handlerMap["CheckNpcIsInCameraView"] = Script_CheckNpcIsInCameraView;
			handlerMap["NavSelfToPatrolPoint"] = Script_NavSelfToPatrolPoint;
			handlerMap["EnableOrDisableNpcPatrol"] = Script_EnableOrDisableNpcPatrol;
			handlerMap["SelfIsInSightCombat"] = Script_SelfIsInSightCombat;
			handlerMap["IsInSightCombat"] = Script_IsInSightCombat;
			handlerMap["XiaoDiFollowMe"] = Script_XiaoDiFollowMe;
			handlerMap["FollowDaGe"] = Script_FollowDaGe;
			handlerMap["CheckKilledSpawnPointCount"] = Script_CheckKilledSpawnPointCount;
			handlerMap["SetCurrentNpcScriptKeepRun"] = Script_SetCurrentNpcScriptKeepRun;
			handlerMap["MarkScriptNeedSave"] = Script_MarkScriptNeedSave;
			handlerMap["MarkConditionScriptNeedSave"] = Script_MarkConditionScriptNeedSave;
			handlerMap["PopAutoDialog"] = Script_PopAutoDialog;
			handlerMap["PopAutoDialogByNpcId"] = Script_PopAutoDialogByNpcId;
			handlerMap["IsNpcAutoChatFinished"] = Script_IsNpcAutoChatFinished;
			handlerMap["CompleteCondition"] = Script_CompleteCondition;
			handlerMap["FieldEventReject"] = Script_FieldEventReject;
			handlerMap["SwapEventRandomNpc"] = Script_SwapEventRandomNpc;
			handlerMap["FieldEventSetScriptSwapNpcsCanBeKillOrWin"] = Script_FieldEventSetScriptSwapNpcsCanBeKillOrWin;
			handlerMap["FieldEventSetNpcsCanBeKill"] = Script_FieldEventSetNpcsCanBeKill;
			handlerMap["FieldEventSetNpcsCanBeWin"] = Script_FieldEventSetNpcsCanBeWin;
			handlerMap["FieldEventCheckGroupNpcBeWin"] = Script_FieldEventCheckGroupNpcBeWin;
			handlerMap["FieldEventNpcGroupAutoFindPath"] = Script_FieldEventNpcGroupAutoFindPath;
			handlerMap["FieldEventNpcGroupSetPosToAnotherNpcGroupFront"] = Script_FieldEventNpcGroupSetPosToAnotherNpcGroupFront;
			handlerMap["FieldEventNpcGroupAutoFindPathFinished"] = Script_FieldEventNpcGroupAutoFindPathFinished;
			handlerMap["FieldEventNpcGroupStopFindPath"] = Script_FieldEventNpcGroupStopFindPath;
			handlerMap["FieldEventNpcGroupFaceToUnit"] = Script_FieldEventNpcGroupFaceToUnit;
			handlerMap["FieldEventSetDialogNpcIdUseName"] = Script_FieldEventSetDialogNpcIdUseName;
			handlerMap["FieldEventSetDialogReplaceE"] = Script_FieldEventSetDialogReplaceE;
			handlerMap["FieldEventGetGroupNpcToPlayerDis"] = Script_FieldEventGetGroupNpcToPlayerDis;
			handlerMap["FieldEventSetGroupNpcPos"] = Script_FieldEventSetGroupNpcPos;
			handlerMap["FieldEventGroupNpcLoadComplete"] = Script_FieldEventGroupNpcLoadComplete;
			handlerMap["FieldEventSetItemDesReplaceToGroupNpcPos"] = Script_FieldEventSetItemDesReplaceToGroupNpcPos;
			handlerMap["FieldEventSetItemCorrelationToNpc"] = Script_FieldEventSetItemCorrelationToNpc;
			handlerMap["RemoveNpcCorrelationItems"] = Script_RemoveNpcCorrelationItems;
			handlerMap["FieldEventCheckHaveRandomHighOrLowPos"] = Script_FieldEventCheckHaveRandomHighOrLowPos;
			handlerMap["FieldEventSetCameraCinematicMove"] = Script_FieldEventSetCameraCinematicMove;
			handlerMap["FieldEventCheckHaveAvailableEventPoint"] = Script_FieldEventCheckHaveAvailableEventPoint;
			handlerMap["FieldEventForceRefreshOneEvent"] = Script_FieldEventForceRefreshOneEvent;
			handlerMap["FieldEventSetGroupNpcPosToPoint"] = Script_FieldEventSetGroupNpcPosToPoint;
			handlerMap["FieldEventRandomOneEventPoint"] = Script_FieldEventRandomOneEventPoint;
			handlerMap["FieldEventSetEventPointUsed"] = Script_FieldEventSetEventPointUsed;
			handlerMap["FieldEventRemoveClosedUsedEventPoint"] = Script_FieldEventRemoveClosedUsedEventPoint;
			handlerMap["FieldEventRemoveUsedEventPoint"] = Script_FieldEventRemoveUsedEventPoint;
			handlerMap["FieldEventRandomGroupNpcRunScript"] = Script_FieldEventRandomGroupNpcRunScript;
			handlerMap["FieldEventRandomGroupNpcRemoveScript"] = Script_FieldEventRandomGroupNpcRemoveScript;
			handlerMap["FieldEventSelfNpcRemoveCorrelateNpcGroup"] = Script_FieldEventSelfNpcRemoveCorrelateNpcGroup;
			handlerMap["FieldEventSelfNpcSetCorrelateNpcCanBeAttackOrWin"] = Script_FieldEventSelfNpcSetCorrelateNpcCanBeAttackOrWin;
			handlerMap["FieldEventSetGroupNpcPosToWoDianChildPos"] = Script_FieldEventSetGroupNpcPosToWoDianChildPos;
			handlerMap["FieldEventSelfNpcCheckCorrelateNpcGroupIsDead"] = Script_FieldEventSelfNpcCheckCorrelateNpcGroupIsDead;
			handlerMap["FieldEventCheckNpcGroupIsDead"] = Script_FieldEventCheckNpcGroupIsDead;
			handlerMap["FieldEventRemoveNpcGroup"] = Script_FieldEventRemoveNpcGroup;
			handlerMap["FieldEventRandomOneItem"] = Script_FieldEventRandomOneItem;
			handlerMap["FieldEventRandomOnePlayerExistItem"] = Script_FieldEventRandomOnePlayerExistItem;
			handlerMap["FieldEventRandomOneNpcExistItem"] = Script_FieldEventRandomOneNpcExistItem;
			handlerMap["FieldEventSetDialogItemNameReplaceI"] = Script_FieldEventSetDialogItemNameReplaceI;
			handlerMap["FieldEventSetDialogItemNameReplaceO"] = Script_FieldEventSetDialogItemNameReplaceO;
			handlerMap["FieldEventRandomItemAddToGroupNpc"] = Script_FieldEventRandomItemAddToGroupNpc;
			handlerMap["FieldEventRandomItemRemoveToGroupNpc"] = Script_FieldEventRandomItemRemoveToGroupNpc;
			handlerMap["FieldEventRandomItemMoneyAddToGroupNpc"] = Script_FieldEventRandomItemMoneyAddToGroupNpc;
			handlerMap["FieldEventPlayerNavToGroupNpc"] = Script_FieldEventPlayerNavToGroupNpc;
			handlerMap["FieldEventPGroupNpcFaceToUnit"] = Script_FieldEventPGroupNpcFaceToUnit;
			handlerMap["FieldEventCheckHasFoe"] = Script_FieldEventCheckHasFoe;
			handlerMap["FieldEventRandomOneFoeNpcToGroup"] = Script_FieldEventRandomOneFoeNpcToGroup;
			handlerMap["FieldEventCheckHasFirend"] = Script_FieldEventCheckHasFirend;
			handlerMap["FieldEventRandomOneFirendNpcToGroup"] = Script_FieldEventRandomOneFirendNpcToGroup;
			handlerMap["FieldEventSetGroupNpcToPlayerBack"] = Script_FieldEventSetGroupNpcToPlayerBack;
			handlerMap["FieldEventSetGroupNpcJueDou"] = Script_FieldEventSetGroupNpcJueDou;
			handlerMap["FieldEventSetGroupNpcPlayAnim"] = Script_FieldEventSetGroupNpcPlayAnim;
			handlerMap["FieldEventSetGroupNpcPlayAnimFnished"] = Script_FieldEventSetGroupNpcPlayAnimFnished;
			handlerMap["GetRandomMoveTargetNpc"] = Script_GetRandomMoveTargetNpc;
			handlerMap["HasFindMoveTargetNpc"] = Script_HasFindMoveTargetNpc;
			handlerMap["MoveToRandomTargetNpc"] = Script_MoveToRandomTargetNpc;
			handlerMap["HasRandomNpcBubbleCompleted"] = Script_HasRandomNpcBubbleCompleted;
			handlerMap["GetRandomMoveTargetVirtualEvent"] = Script_GetRandomMoveTargetVirtualEvent;
			handlerMap["HasFindMoveTargetVirtualEvent"] = Script_HasFindMoveTargetVirtualEvent;
			handlerMap["MoveToRandomTargetVirtualEvent"] = Script_MoveToRandomTargetVirtualEvent;
			handlerMap["IsRandomTargetVirtualEventChuanHua"] = Script_IsRandomTargetVirtualEventChuanHua;
			handlerMap["PopDialogRandomTargetVirtualEventChuanHua"] = Script_PopDialogRandomTargetVirtualEventChuanHua;
			handlerMap["MoveCompletedBubbleAction"] = Script_MoveCompletedBubbleAction;
			handlerMap["HasRandomNpcBubbleStarted"] = Script_HasRandomNpcBubbleStarted;
			handlerMap["CloseRandomNpcBubble"] = Script_CloseRandomNpcBubble;
			handlerMap["ChuanWenOpenZMD"] = Script_ChuanWenOpenZMD;
			handlerMap["SetEntityToPlayerBack"] = Script_SetEntityToPlayerBack;
			handlerMap["ZDL_CheckCurrentMonthZhengDuoLeiDid"] = Script_ZDL_CheckCurrentMonthZhengDuoLeiDid;
			handlerMap["ZDL_CheckIsCanDoZhengDuoLei"] = Script_ZDL_CheckIsCanDoZhengDuoLei;
			handlerMap["ZDL_StartZhengDuoLei"] = Script_ZDL_StartZhengDuoLei;
			handlerMap["ZDL_FinishZhengDuoLei"] = Script_ZDL_FinishZhengDuoLei;
			handlerMap["ZDL_CreateLeiTaiNpc"] = Script_ZDL_CreateLeiTaiNpc;
			handlerMap["ZDL_SetLeiTaiNpcPos"] = Script_ZDL_SetLeiTaiNpcPos;
			handlerMap["ZDL_SetLeiTaiNpcCanBeAttack"] = Script_ZDL_SetLeiTaiNpcCanBeAttack;
			handlerMap["ZDL_SetLeiTaiNpcCanNotBeAttack"] = Script_ZDL_SetLeiTaiNpcCanNotBeAttack;
			handlerMap["ZDL_CheckLeiTaiNpcIsDead"] = Script_ZDL_CheckLeiTaiNpcIsDead;
			handlerMap["ZDL_CheckLeiTaiPlayerIsDead"] = Script_ZDL_CheckLeiTaiPlayerIsDead;
			handlerMap["ZDL_ZhengDuoLeiShengLiYiBa"] = Script_ZDL_ZhengDuoLeiShengLiYiBa;
			handlerMap["ZDL_GetZhengDuoLeiShengLiCiShu"] = Script_ZDL_GetZhengDuoLeiShengLiCiShu;
			handlerMap["ZDL_CheckLeiTaiNpcIsLoadComplete"] = Script_ZDL_CheckLeiTaiNpcIsLoadComplete;
			handlerMap["ZDL_OpenLeiTaiPKView"] = Script_ZDL_OpenLeiTaiPKView;
			handlerMap["ZDL_CloseLeiTaiPKView"] = Script_ZDL_CloseLeiTaiPKView;
			handlerMap["ZDL_IsLeiTaiPKViewClosed"] = Script_ZDL_IsLeiTaiPKViewClosed;
			handlerMap["ZDL_IsLeiTaiPKContinue"] = Script_ZDL_IsLeiTaiPKContinue;
			handlerMap["ZDL_RemoveLeiTaiNpc"] = Script_ZDL_RemoveLeiTaiNpc;
			handlerMap["ZDL_OpenRewardSelectView"] = Script_ZDL_OpenRewardSelectView;
			handlerMap["ZDL_IsRewardSelectViewClose"] = Script_ZDL_IsRewardSelectViewClose;
			handlerMap["OpenJingYuZhuXuanZe"] = Script_OpenJingYuZhuXuanZe;
			handlerMap["IsJingYuZhuEventDoing"] = Script_IsJingYuZhuEventDoing;
			handlerMap["CheckJingYuZhuXuanZeNpc"] = Script_CheckJingYuZhuXuanZeNpc;
			handlerMap["OpenJueYingLouXuanZe"] = Script_OpenJueYingLouXuanZe;
			handlerMap["AddJueYingLouShaShouGuYongCiShu"] = Script_AddJueYingLouShaShouGuYongCiShu;
			handlerMap["RobAssignItemFormNpc"] = Script_RobAssignItemFormNpc;
			handlerMap["ShowItemUsePop"] = Script_ShowItemUsePop;
			handlerMap["Interactable"] = Script_Interactable;
			handlerMap["SetNpcInteractable"] = Script_SetNpcInteractable;
			handlerMap["AddPlayerPlayTime"] = Script_AddPlayerPlayTime;
			handlerMap["AddQuestTimeNotAddXiuWei"] = Script_AddQuestTimeNotAddXiuWei;
			handlerMap["AddQuestTime"] = Script_AddQuestTime;
			handlerMap["CanPlayAnim"] = Script_CanPlayAnim;
			handlerMap["NpcFollowStart"] = Script_NpcFollowStart;
			handlerMap["NpcFollowStop"] = Script_NpcFollowStop;
			handlerMap["AddTeamMember"] = Script_AddTeamMember;
			handlerMap["IsTeamMember"] = Script_IsTeamMember;
			handlerMap["RemoveTeamMember"] = Script_RemoveTeamMember;
			handlerMap["DeployMember"] = Script_DeployMember;
			handlerMap["UnDeployMember"] = Script_UnDeployMember;
			handlerMap["IsPlayerMemberDead"] = Script_IsPlayerMemberDead;
			handlerMap["AddHostility"] = Script_AddHostility;
			handlerMap["RemoveHostility"] = Script_RemoveHostility;
			handlerMap["AddNeutrality"] = Script_AddNeutrality;
			handlerMap["RemoveNeutrality"] = Script_RemoveNeutrality;
			handlerMap["TuneNeutrality2Hostility"] = Script_TuneNeutrality2Hostility;
			handlerMap["TuneHostility2Neutrality"] = Script_TuneHostility2Neutrality;
			handlerMap["LoadTimeline"] = Script_LoadTimeline;
			handlerMap["IsTimelineFinished"] = Script_IsTimelineFinished;
			handlerMap["IsTimelineLoadFinished"] = Script_IsTimelineLoadFinished;
			handlerMap["PauseTimeLine"] = Script_PauseTimeLine;
			handlerMap["ResumeTimeLine"] = Script_ResumeTimeLine;
			handlerMap["StopTimeLine"] = Script_StopTimeLine;
			handlerMap["WayPointEventMoveToTargetNpc"] = Script_WayPointEventMoveToTargetNpc;
			handlerMap["WayPointEventPlayAnim"] = Script_WayPointEventPlayAnim;
			handlerMap["WayPointEventTargetNpcPlayAnim"] = Script_WayPointEventTargetNpcPlayAnim;
			handlerMap["WayPointEventTargetNpcPlayAnimIdle"] = Script_WayPointEventTargetNpcPlayAnimIdle;
			handlerMap["WayPointEventPlayAnimRefresh"] = Script_WayPointEventPlayAnimRefresh;
			handlerMap["WayPointEventTargetNpcPlayAnimRefresh"] = Script_WayPointEventTargetNpcPlayAnimRefresh;
			handlerMap["WayPointEventPopBubbleDialogue"] = Script_WayPointEventPopBubbleDialogue;
			handlerMap["WayPointEventAcceptWeiTuo"] = Script_WayPointEventAcceptWeiTuo;
			handlerMap["AddPlayerAutoTalk"] = Script_AddPlayerAutoTalk;
			handlerMap["IsWayPointEventForceRemove"] = Script_IsWayPointEventForceRemove;
			handlerMap["WayPointEventNpcChatView"] = Script_WayPointEventNpcChatView;
			handlerMap["WayPointEventNpcChatView1"] = Script_WayPointEventNpcChatView1;
			handlerMap["WayPointEventNpcChatView2"] = Script_WayPointEventNpcChatView2;
			handlerMap["IsNpcHaveEntrust"] = Script_IsNpcHaveEntrust;
			handlerMap["IsWayPointEventTypeMatch"] = Script_IsWayPointEventTypeMatch;
			handlerMap["WayPointEventFaBuWeiTuo"] = Script_WayPointEventFaBuWeiTuo;
			handlerMap["IsWayPointEventNpcChatViewClose"] = Script_IsWayPointEventNpcChatViewClose;
			handlerMap["IsWayPointEventQuestAcceptViewClose"] = Script_IsWayPointEventQuestAcceptViewClose;
			handlerMap["WayPointEventQieCuo"] = Script_WayPointEventQieCuo;
			handlerMap["IsNpcQieCuoFinish"] = Script_IsNpcQieCuoFinish;
			handlerMap["WayPointEventBiDou"] = Script_WayPointEventBiDou;
			handlerMap["WayPointEventQingJiao"] = Script_WayPointEventQingJiao;
			handlerMap["IsNpcBiDouQingJiaoFinish"] = Script_IsNpcBiDouQingJiaoFinish;
			handlerMap["WayPointEventRemove"] = Script_WayPointEventRemove;
			handlerMap["WayPointEventIsAnimComplete"] = Script_WayPointEventIsAnimComplete;
			handlerMap["WayPointEventTargetNpcIsAnimComplete"] = Script_WayPointEventTargetNpcIsAnimComplete;
			handlerMap["WayPointEventMoveToPlayer"] = Script_WayPointEventMoveToPlayer;
			handlerMap["WayPointEventGiveMoney"] = Script_WayPointEventGiveMoney;
			handlerMap["NpcLootItem"] = Script_NpcLootItem;
			handlerMap["IsPlayerNpcHaoGanValue"] = Script_IsPlayerNpcHaoGanValue;
			handlerMap["IsPlayerHasNpcEntrust"] = Script_IsPlayerHasNpcEntrust;
			handlerMap["AddItemToShotCut"] = Script_AddItemToShotCut;
			handlerMap["CheckTimeIsHour"] = Script_CheckTimeIsHour;
			handlerMap["PaiMaiHangPopBubbleDialogue"] = Script_PaiMaiHangPopBubbleDialogue;
			handlerMap["CloseJieMiView"] = Script_CloseJieMiView;
			handlerMap["CloseJieMiQuestView"] = Script_CloseJieMiQuestView;
			handlerMap["IsQingGongNodeActived"] = Script_IsQingGongNodeActived;
			handlerMap["ShowOrHideCustomGameObject"] = Script_ShowOrHideCustomGameObject;
			handlerMap["NpcTanPaoPao"] = Script_NpcTanPaoPao;
			handlerMap["ForceTanPaoPao"] = Script_ForceTanPaoPao;
			handlerMap["NpcTanPaoPaoByStringLang"] = Script_NpcTanPaoPaoByStringLang;
			handlerMap["IsNpcPaoPaoTanWan"] = Script_IsNpcPaoPaoTanWan;
			handlerMap["IsPlayerWanZhongGongJiLe"] = Script_IsPlayerWanZhongGongJiLe;
			handlerMap["GameObjectDemolish"] = Script_GameObjectDemolish;
			handlerMap["SetUnitHeadHide"] = Script_SetUnitHeadHide;
			handlerMap["ForceKillEntrust"] = Script_ForceKillEntrust;
			handlerMap["IsAcceptOrFinishEntrustXuanShang"] = Script_IsAcceptOrFinishEntrustXuanShang;
			handlerMap["CommonTipViewCounter"] = Script_CommonTipViewCounter;
			handlerMap["CommonTipViewCounterFinish"] = Script_CommonTipViewCounterFinish;
			handlerMap["CheckDemolishObject"] = Script_CheckDemolishObject;
			handlerMap["NpcLeaveCompareMoveToOriginPos"] = Script_NpcLeaveCompareMoveToOriginPos;
			handlerMap["IsNpcNeedMoveToCompareOriginPos"] = Script_IsNpcNeedMoveToCompareOriginPos;
			handlerMap["NpcIsCompareWithPlayer"] = Script_NpcIsCompareWithPlayer;
			handlerMap["IsNpcCanBeKill"] = Script_IsNpcCanBeKill;
			handlerMap["IsPlayerMoveState"] = Script_IsPlayerMoveState;
			handlerMap["AddNotCheckBubbleDisNpcId"] = Script_AddNotCheckBubbleDisNpcId;
			handlerMap["LoadTmpScene"] = Script_LoadTmpScene;
			handlerMap["ClearTmpScene"] = Script_ClearTmpScene;
			handlerMap["OpenGeZiGame"] = Script_OpenGeZiGame;
			handlerMap["IsGeZiGameFinished"] = Script_IsGeZiGameFinished;
			handlerMap["IsGeZiGameSuccess"] = Script_IsGeZiGameSuccess;
			handlerMap["OpenSheepView"] = Script_OpenSheepView;
			handlerMap["GetSheepResult"] = Script_GetSheepResult;
			handlerMap["IsSheepGameFinished"] = Script_IsSheepGameFinished;
			handlerMap["OpenShuangXiuViewWithInteractNpc"] = Script_OpenShuangXiuViewWithInteractNpc;
			handlerMap["AudioPreloadMusic"] = Script_AudioPreloadMusic;
			handlerMap["AudioPlayMusic"] = Script_AudioPlayMusic;
			handlerMap["SetPlayMusicYouYin"] = Script_SetPlayMusicYouYin;
			handlerMap["AudioStopSpecialMusic"] = Script_AudioStopSpecialMusic;
			handlerMap["AudioPlaySfx"] = Script_AudioPlaySfx;
			handlerMap["IsAudioEnd"] = Script_IsAudioEnd;
			handlerMap["AudioPlayPlayerAreaMusic"] = Script_AudioPlayPlayerAreaMusic;
			handlerMap["ShowTelepoterLoadingView"] = Script_ShowTelepoterLoadingView;
			handlerMap["IsTelepoterLoadingViewClosed"] = Script_IsTelepoterLoadingViewClosed;
			handlerMap["SetEnterMap"] = Script_SetEnterMap;
			handlerMap["CheckActionType"] = Script_CheckActionType;
			handlerMap["CheckWineResult"] = Script_CheckWineResult;
			handlerMap["OpenWineGame"] = Script_OpenWineGame;
			handlerMap["OpenGambleGame"] = Script_OpenGambleGame;
			handlerMap["CloseWineGame"] = Script_CloseWineGame;
			handlerMap["CheckWineGameIsClose"] = Script_CheckWineGameIsClose;
			handlerMap["OpenDiceGameView"] = Script_OpenDiceGameView;
			handlerMap["CheckDiceGameIsClose"] = Script_CheckDiceGameIsClose;
			handlerMap["CloseDiceGameView"] = Script_CloseDiceGameView;
			handlerMap["IsHuaYuanFinish"] = Script_IsHuaYuanFinish;
			handlerMap["IsHuaYuan"] = Script_IsHuaYuan;
			handlerMap["HuaYuanCount"] = Script_HuaYuanCount;
			handlerMap["ShowOrHideButtons"] = Script_ShowOrHideButtons;
			handlerMap["OpenQieHuanMoShiView"] = Script_OpenQieHuanMoShiView;
			handlerMap["LearnMiShuMiFa"] = Script_LearnMiShuMiFa;
			handlerMap["RemoveLearnedMiShuMiFa"] = Script_RemoveLearnedMiShuMiFa;
			handlerMap["AddYinDaoValue"] = Script_AddYinDaoValue;
			handlerMap["OpenYinDaoForm"] = Script_OpenYinDaoForm;
			handlerMap["OpenDiaoYuForm"] = Script_OpenDiaoYuForm;
			handlerMap["CheckLiveCount"] = Script_CheckLiveCount;
			handlerMap["CheckYinDaoFinish"] = Script_CheckYinDaoFinish;
			handlerMap["OpenJingMaiYinDao"] = Script_OpenJingMaiYinDao;
			handlerMap["SetLeftItemTipShow"] = Script_SetLeftItemTipShow;
			handlerMap["ShowOrHideMainView"] = Script_ShowOrHideMainView;
			handlerMap["OpenCharacterYinDao"] = Script_OpenCharacterYinDao;
			handlerMap["ShowOrHideNpcChat"] = Script_ShowOrHideNpcChat;
			handlerMap["OpenSpellYinDao"] = Script_OpenSpellYinDao;
			handlerMap["OpenWanZongYinDao"] = Script_OpenWanZongYinDao;
			handlerMap["OpenTelePortMap"] = Script_OpenTelePortMap;
			handlerMap["CheckCondition"] = Script_CheckCondition;
			handlerMap["SetMenPaiQuest"] = Script_SetMenPaiQuest;
			handlerMap["NpcJoinMenPai"] = Script_NpcJoinMenPai;
			handlerMap["NpcLeaveMenPai"] = Script_NpcLeaveMenPai;
			handlerMap["NpcMenPaiShenFenLevelUp"] = Script_NpcMenPaiShenFenLevelUp;
			handlerMap["SetMenPaiName"] = Script_SetMenPaiName;
			handlerMap["SetMenPaiRelation"] = Script_SetMenPaiRelation;
			handlerMap["StartGuanQia"] = Script_StartGuanQia;
			handlerMap["OpenMusicGame"] = Script_OpenMusicGame;
			handlerMap["CheckMusicGameSuc"] = Script_CheckMusicGameSuc;
			handlerMap["CheckMusicGameCombo"] = Script_CheckMusicGameCombo;
			handlerMap["CheckMusicGameState"] = Script_CheckMusicGameState;
			handlerMap["SetXuanShangQuestState"] = Script_SetXuanShangQuestState;
			handlerMap["FinishOrFailXuanShang"] = Script_FinishOrFailXuanShang;
			handlerMap["SetCanContinueWayPointEvent"] = Script_SetCanContinueWayPointEvent;
			handlerMap["MoveToBack"] = Script_MoveToBack;
			handlerMap["IsFollowPlayer"] = Script_IsFollowPlayer;
			handlerMap["IsNpcFollowPlayer"] = Script_IsNpcFollowPlayer;
			handlerMap["IsHaveNpcFollowPlayer"] = Script_IsHaveNpcFollowPlayer;
			handlerMap["NpcAddBuff"] = Script_NpcAddBuff;
			handlerMap["NpcAddBuffStr"] = Script_NpcAddBuffStr;
			handlerMap["NpcAddShuanMingBuff"] = Script_NpcAddShuanMingBuff;
			handlerMap["NpcHaveShuanMingBuff"] = Script_NpcHaveShuanMingBuff;
			handlerMap["ClearSpawnPoint"] = Script_ClearSpawnPoint;
			handlerMap["RefreshSpawnPoint"] = Script_RefreshSpawnPoint;
			handlerMap["ForceRefreshSpawnPointAllChild"] = Script_ForceRefreshSpawnPointAllChild;
			handlerMap["ActiveSpawnPoint"] = Script_ActiveSpawnPoint;
			handlerMap["ForceShowTips"] = Script_ForceShowTips;
			handlerMap["CheckAllDeadRefreshSpawnPoint"] = Script_CheckAllDeadRefreshSpawnPoint;
			handlerMap["ShowWuXueBtn"] = Script_ShowWuXueBtn;
			handlerMap["OpenBagYingDao"] = Script_OpenBagYingDao;
			handlerMap["OpenBagTianGongTuYinDaoTip"] = Script_OpenBagTianGongTuYinDaoTip;
			handlerMap["CheckMijiTipUnShow"] = Script_CheckMijiTipUnShow;
			handlerMap["OpenGeZiYinDaoTip"] = Script_OpenGeZiYinDaoTip;
			handlerMap["DistanceToDBPos"] = Script_DistanceToDBPos;
			handlerMap["ForceAcceptEntrust"] = Script_ForceAcceptEntrust;
			handlerMap["SetSceneLoadDistance"] = Script_SetSceneLoadDistance;
			handlerMap["UnSetSceneLoadDistance"] = Script_UnSetSceneLoadDistance;
			handlerMap["RefreshRankShouBang"] = Script_RefreshRankShouBang;
			handlerMap["CheckXiaYunLuRank"] = Script_CheckXiaYunLuRank;
			handlerMap["UnLockXiaYunLu"] = Script_UnLockXiaYunLu;
			handlerMap["ChangeXiaYunLuRank"] = Script_ChangeXiaYunLuRank;
			handlerMap["NaQiQiZiByObjName"] = Script_NaQiQiZiByObjName;
			handlerMap["FangXiaQiZiByObjName"] = Script_FangXiaQiZiByObjName;
			handlerMap["IsQiZiDoingActionByObjName"] = Script_IsQiZiDoingActionByObjName;
			handlerMap["IsPlayerNotHoldQiZi"] = Script_IsPlayerNotHoldQiZi;
			handlerMap["IsGameObjectPositionInPosArea"] = Script_IsGameObjectPositionInPosArea;
			handlerMap["NpcSetRemoveDis"] = Script_NpcSetRemoveDis;
			handlerMap["NpcAddTalent"] = Script_NpcAddTalent;
			handlerMap["IsNpcLearntTalent"] = Script_IsNpcLearntTalent;
			handlerMap["NpcDeleteTalent"] = Script_NpcDeleteTalent;
			handlerMap["HidePlayerBuffSfx"] = Script_HidePlayerBuffSfx;
			handlerMap["HideNpcBuffSfx"] = Script_HideNpcBuffSfx;
			handlerMap["HideAllNpcBuffSfx"] = Script_HideAllNpcBuffSfx;
			handlerMap["ShowOrHideNpcModel"] = Script_ShowOrHideNpcModel;
			handlerMap["CheckDay"] = Script_CheckDay;
			handlerMap["Addmeigeyueqingzhuangtai"] = Script_Addmeigeyueqingzhuangtai;
			handlerMap["IsHavemeigeyueqingzhuangtai"] = Script_IsHavemeigeyueqingzhuangtai;
			handlerMap["Addmeige10tianqingzhuangtai"] = Script_Addmeige10tianqingzhuangtai;
			handlerMap["IsHavemeige10tianqingzhuangtai"] = Script_IsHavemeige10tianqingzhuangtai;
			handlerMap["StopBuKuaiZhuaBu"] = Script_StopBuKuaiZhuaBu;
			handlerMap["StopBuKuaiZhuaBuTouXiang"] = Script_StopBuKuaiZhuaBuTouXiang;
			handlerMap["StopBuKuaiZhuaBu_BianHongMing"] = Script_StopBuKuaiZhuaBu_BianHongMing;
			handlerMap["ShowFaceView"] = Script_ShowFaceView;
			handlerMap["StartAutoSave"] = Script_StartAutoSave;
			handlerMap["LoadSceneByPos"] = Script_LoadSceneByPos;
			handlerMap["SetLoginVirtulCamera"] = Script_SetLoginVirtulCamera;
			handlerMap["AchievedConditionGroup"] = Script_AchievedConditionGroup;
			handlerMap["LoadTimelineCondition"] = Script_LoadTimelineCondition;
			handlerMap["SetNpcCanBeAttackCondition"] = Script_SetNpcCanBeAttackCondition;
			handlerMap["SetNpcPostionCondition"] = Script_SetNpcPostionCondition;
			handlerMap["SetNpcShowHideCondition"] = Script_SetNpcShowHideCondition;
			handlerMap["IsTimelineFinishedCondition"] = Script_IsTimelineFinishedCondition;
			handlerMap["SetNpcDeadCondition"] = Script_SetNpcDeadCondition;
			handlerMap["PopDialogCondition"] = Script_PopDialogCondition;
			handlerMap["ShowBlackScreenCondition"] = Script_ShowBlackScreenCondition;
			handlerMap["AutoFindPathCondition"] = Script_AutoFindPathCondition;
			handlerMap["AutoFindPathWalkCondition"] = Script_AutoFindPathWalkCondition;
			handlerMap["AcceptQuestByIdCondition"] = Script_AcceptQuestByIdCondition;
			handlerMap["InitAnswerCondition"] = Script_InitAnswerCondition;
			handlerMap["StartAnswerCondition"] = Script_StartAnswerCondition;
			handlerMap["IsMoveFinishedCondition"] = Script_IsMoveFinishedCondition;
			handlerMap["JumpScriptCondition"] = Script_JumpScriptCondition;
			handlerMap["ResumeScriptCondition"] = Script_ResumeScriptCondition;
			handlerMap["RunScriptCondition"] = Script_RunScriptCondition;
			handlerMap["PauseScriptCondition"] = Script_PauseScriptCondition;
			handlerMap["SetCameraCinematicMoveCondition"] = Script_SetCameraCinematicMoveCondition;
			handlerMap["SetFollowTarget2Condition"] = Script_SetFollowTarget2Condition;
			handlerMap["PlayAnimCondition"] = Script_PlayAnimCondition;
			handlerMap["IsPlayAnimFinishCondition"] = Script_IsPlayAnimFinishCondition;
			handlerMap["AcceptQuestByIdDialogCondition"] = Script_AcceptQuestByIdDialogCondition;
			handlerMap["SetCameraCinematicMoveDialogCondition"] = Script_SetCameraCinematicMoveDialogCondition;
			handlerMap["SetFollowTarget2DialogCondition"] = Script_SetFollowTarget2DialogCondition;
			handlerMap["AutoFindPathDialogCondition"] = Script_AutoFindPathDialogCondition;
			handlerMap["AutoFindPathWalkDialogCondition"] = Script_AutoFindPathWalkDialogCondition;
			handlerMap["RunScriptDialogCondition"] = Script_RunScriptDialogCondition;
			handlerMap["IsMoveFinishedDialogCondition"] = Script_IsMoveFinishedDialogCondition;
			handlerMap["IsNullCondition"] = Script_IsNullCondition;
			handlerMap["PlayAnimDialogCondition"] = Script_PlayAnimDialogCondition;
			handlerMap["IsPlayAnimFinishDialogCondition"] = Script_IsPlayAnimFinishDialogCondition;
			handlerMap["OpenAnqiView"] = Script_OpenAnqiView;
			handlerMap["ZhuaBuGuiAn"] = Script_ZhuaBuGuiAn;
			handlerMap["FangQiTaoYi"] = Script_FangQiTaoYi;
			handlerMap["Tutorial"] = Script_Tutorial;
			handlerMap["QingLouDeploy"] = Script_QingLouDeploy;
			handlerMap["OpenQingLou"] = Script_OpenQingLou;
			handlerMap["OpenDaTi"] = Script_OpenDaTi;
			handlerMap["IsDaTiComplete"] = Script_IsDaTiComplete;
			handlerMap["IsDaTiAllRight"] = Script_IsDaTiAllRight;
			handlerMap["IsCloseDaTi"] = Script_IsCloseDaTi;
			handlerMap["OpenStealView"] = Script_OpenStealView;
			handlerMap["CloseStealView"] = Script_CloseStealView;
			handlerMap["CheckStealSuccess"] = Script_CheckStealSuccess;
			handlerMap["CheckStealFail"] = Script_CheckStealFail;
			handlerMap["CreateEntityByGM"] = Script_CreateEntityByGM;
			handlerMap["MoveAlongBiaoPoint"] = Script_MoveAlongBiaoPoint;
			handlerMap["CreateBiaoTeam"] = Script_CreateBiaoTeam;
			handlerMap["ClearBiaoTeam"] = Script_ClearBiaoTeam;
			handlerMap["GetHolderToPlayerDistance"] = Script_GetHolderToPlayerDistance;
			handlerMap["IsBiaoTeamDuiZhi"] = Script_IsBiaoTeamDuiZhi;
			handlerMap["IsChatToBiaoSelf"] = Script_IsChatToBiaoSelf;
			handlerMap["SelectBiaoTeamBattleState"] = Script_SelectBiaoTeamBattleState;
			handlerMap["IsBiaoTeamBattle"] = Script_IsBiaoTeamBattle;
			handlerMap["IsBiaoTeamBattleOver"] = Script_IsBiaoTeamBattleOver;
			handlerMap["IsPlayerInteractWithBiaoTeam"] = Script_IsPlayerInteractWithBiaoTeam;
			handlerMap["GetPlayerBiaoTeam"] = Script_GetPlayerBiaoTeam;
			handlerMap["IsBiaoTeamAlive"] = Script_IsBiaoTeamAlive;
			handlerMap["GuidToClosestDaZuoPoint"] = Script_GuidToClosestDaZuoPoint;
			handlerMap["ActiveQianXing"] = Script_ActiveQianXing;
			handlerMap["SetNpcReactToQianXing"] = Script_SetNpcReactToQianXing;
			handlerMap["IsPlayerBeFound"] = Script_IsPlayerBeFound;
			handlerMap["IsPlayerInQianXingState"] = Script_IsPlayerInQianXingState;
			handlerMap["RelationShipAddMate"] = Script_RelationShipAddMate;
			handlerMap["JingJieUp"] = Script_JingJieUp;
			handlerMap["SetShiZhuang"] = Script_SetShiZhuang;
			handlerMap["SetShopPriceBuy"] = Script_SetShopPriceBuy;
			handlerMap["SetShopPriceSell"] = Script_SetShopPriceSell;
			handlerMap["RemovePlayerMiJi"] = Script_RemovePlayerMiJi;
			handlerMap["OpenScratchCardView"] = Script_OpenScratchCardView;
			handlerMap["CheckPlatform"] = Script_CheckPlatform;
			handlerMap["CheckPCPlatform"] = Script_CheckPCPlatform;
			handlerMap["AddTalentPoint"] = Script_AddTalentPoint;
			handlerMap["PlayEpilogue"] = Script_PlayEpilogue;
			handlerMap["IsPlayEpilogue"] = Script_IsPlayEpilogue;
			handlerMap["ShowSkipTLBtn"] = Script_ShowSkipTLBtn;
		}
	}

	public bool Script_HasGameEnd(AutomatScript component, CallFunc funcParams)
	{
		int num = GameSaving.Instance.GetGamePlusTime();
		int num2 = AchieveManager.Instance.achieve_progress.Count;
		if (AchieveManager.Instance.achieve_progress.Contains(1))
		{
			num2--;
		}
		if (num2 >= num)
		{
			num = num2;
		}
		component.PushNumber(num);
		return true;
	}

	public bool Script_IsPlayerHasChuanWen(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_ShowTouchInput(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (WorldManager.Instance.m_TouchInput != null)
		{
			if (tok.number > 0.1f)
			{
				WorldManager.Instance.m_TouchInput.m_bControledByScript = false;
				WorldManager.Instance.m_TouchInput.Enable = true;
			}
			else
			{
				WorldManager.Instance.m_TouchInput.HideInvisible();
				WorldManager.Instance.m_TouchInput.m_bControledByScript = true;
			}
		}
		return true;
	}

	public bool Script_PushXiaQi(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
			if (!funcParams.GetToken(1, ref tok))
			{
				return false;
			}
			npcController = WorldManager.Instance.GetUnit((int)tok.number) as NpcController;
		}
		if (npcController == null)
		{
			return false;
		}
		GameModel.GameDifficulty gameDifficulty = GameModel.GameDifficulty.Normal;
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok2))
		{
			gameDifficulty = (GameModel.GameDifficulty)tok2.number;
		}
		ChessView chessView = MainUILayer.Instance.FindOrElsePushForm("ChessView") as ChessView;
		if (chessView != null && ChessView.m_game != null)
		{
			ChessView.m_game.m_gameDifficulty = gameDifficulty;
			chessView.StartChess(npcController.m_NpcEntity.m_NpcPrototype.id);
		}
		return true;
	}

	public bool Script_PlayAnimRandom(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return false;
		}
		AnimationComponent component2 = unitController.gameObject.GetComponent<AnimationComponent>();
		if (component2 == null)
		{
			return false;
		}
		component2.ClearPrimAnm();
		component2.ClearSecondAnm();
		string[] array = tok.str.Split('|');
		if (array.Length != 0)
		{
			int num = UnityEngine.Random.Range(0, array.Length);
			component2.PlayAnim(array[num]);
		}
		return true;
	}

	public bool Script_GetDLCVersion(AutomatScript component, CallFunc funcParams)
	{
		if (AppGame.Instance.dlcTestVersion != 0)
		{
			component.PushNumber(AppGame.Instance.dlcTestVersion);
			return true;
		}
		if (WorldManager.Instance.m_PlayerEntity != null)
		{
			component.PushNumber(GameSaving.Instance.m_DLC_version);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsPlayAnim(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = null;
		unitController = (funcParams.GetToken(1, ref tok2) ? WorldManager.Instance.GetUnit((int)tok2.number, needCreate: true) : (component.entity.m_Controller as UnitController));
		if (unitController == null)
		{
			return false;
		}
		AnimationComponent component2 = unitController.gameObject.GetComponent<AnimationComponent>();
		if (component2 != null && component2.GetCurAnim() == tok.str)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_CanPlayAnim(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		UnitController unitController = ((!funcParams.GetToken(0, ref tok)) ? (component.entity.m_Controller as UnitController) : WorldManager.Instance.GetUnit((int)tok.number, needCreate: true));
		int val = ((unitController.m_AnimationComponent != null && unitController.m_AnimationComponent.m_animators.Length != 0) ? 1 : 0);
		component.PushNumber(val);
		return true;
	}

	public bool Script_FlyToPoint(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		new AutomatToken(AutomatToken.Token.INVALID);
		new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok) && funcParams.GetToken(1, ref tok2) && funcParams.GetToken(2, ref tok3) && funcParams.GetToken(3, ref tok4))
		{
			Vector3 targetPos = new Vector3(tok.number, tok2.number, tok3.number);
			string str = tok4.str;
			npcController.FlyToPoint(str, targetPos);
		}
		return true;
	}

	public bool Script_PlayAnim(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = null;
		unitController = (funcParams.GetToken(1, ref tok2) ? WorldManager.Instance.GetUnit((int)tok2.number, needCreate: true) : (component.entity.m_Controller as UnitController));
		if (unitController == null)
		{
			return false;
		}
		AnimationComponent component2 = unitController.gameObject.GetComponent<AnimationComponent>();
		if (component2 == null)
		{
			return false;
		}
		component2.ClearPrimAnm();
		component2.ClearSecondAnm();
		component2.PlayAnimByScript(tok.str);
		return true;
	}

	public bool Script_PlayAnimCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			foreach (string obj in array)
			{
				UnitController unitController = null;
				string[] array2 = obj.Split('&');
				unitController = ((array2.Length < 2) ? (component.entity.m_Controller as UnitController) : WorldManager.Instance.GetUnit(int.Parse(array2[1]), needCreate: true));
				if (unitController == null)
				{
					return false;
				}
				AnimationComponent component2 = unitController.gameObject.GetComponent<AnimationComponent>();
				if (component2 == null)
				{
					return false;
				}
				component2.ClearPrimAnm();
				component2.ClearSecondAnm();
				component2.PlayAnimByScript(array2[0]);
			}
			return true;
		}
		}
	}

	public bool Script_PlayAnimDialogCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.DialogList == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.DialogList.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			foreach (string obj in array)
			{
				UnitController unitController = null;
				string[] array2 = obj.Split('&');
				unitController = ((array2.Length < 2) ? (component.entity.m_Controller as UnitController) : WorldManager.Instance.GetUnit(int.Parse(array2[1]), needCreate: true));
				if (unitController == null)
				{
					return false;
				}
				AnimationComponent component2 = unitController.gameObject.GetComponent<AnimationComponent>();
				if (component2 == null)
				{
					return false;
				}
				component2.ClearPrimAnm();
				component2.ClearSecondAnm();
				component2.PlayAnimByScript(array2[0]);
			}
			return true;
		}
		}
	}

	public bool Script_PlayDefaultAnim(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return false;
		}
		AnimationComponent component2 = npcController.gameObject.GetComponent<AnimationComponent>();
		if (component2 == null)
		{
			return false;
		}
		if (npcController.m_NpcEntity.m_NpcPrototype == null)
		{
			return false;
		}
		string defaultAnim = npcController.m_NpcEntity.m_NpcPrototype.defaultAnim;
		if (defaultAnim == null || "0" == defaultAnim || "" == defaultAnim)
		{
			return false;
		}
		component2.ClearPrimAnm();
		component2.ClearSecondAnm();
		component2.PlayAnim(defaultAnim);
		return true;
	}

	public bool Script_IsPlayLastAnimFinish(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		UnitController unitController = null;
		unitController = (funcParams.GetToken(0, ref tok) ? WorldManager.Instance.GetUnit((int)tok.number, needCreate: true) : (component.entity.m_Controller as UnitController));
		if (unitController == null)
		{
			return false;
		}
		AnimationComponent component2 = unitController.gameObject.GetComponent<AnimationComponent>();
		if (component2 == null)
		{
			return false;
		}
		if (component2.IsAllPriAnimFinish())
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_IsPlayAnimFinish(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = null;
		unitController = (funcParams.GetToken(1, ref tok2) ? WorldManager.Instance.GetUnit((int)tok2.number, needCreate: true) : (component.entity.m_Controller as UnitController));
		if (unitController == null)
		{
			return false;
		}
		string str = tok.str;
		AnimationComponent component2 = unitController.gameObject.GetComponent<AnimationComponent>();
		if (component2 == null)
		{
			return false;
		}
		if (component2.IsAnimFinishedByScript(str))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_IsPlayAnimFinishCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			int num = 0;
			if (num < array.Length)
			{
				string obj = array[num];
				UnitController unitController = null;
				string[] array2 = obj.Split('&');
				unitController = ((array2.Length < 2) ? (component.entity.m_Controller as UnitController) : WorldManager.Instance.GetUnit(int.Parse(array2[1]), needCreate: true));
				if (unitController == null)
				{
					return false;
				}
				string str = array2[0];
				AnimationComponent component2 = unitController.gameObject.GetComponent<AnimationComponent>();
				if (component2 == null)
				{
					return false;
				}
				if (component2.IsAnimFinishedByScript(str))
				{
					component.PushNumber(1);
					return true;
				}
				component.PushNumber(0);
				return false;
			}
			return true;
		}
		}
	}

	public bool Script_IsPlayAnimFinishDialogCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.DialogList == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.DialogList.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			int num = 0;
			if (num < array.Length)
			{
				string obj = array[num];
				UnitController unitController = null;
				string[] array2 = obj.Split('&');
				unitController = ((array2.Length < 2) ? (component.entity.m_Controller as UnitController) : WorldManager.Instance.GetUnit(int.Parse(array2[1]), needCreate: true));
				if (unitController == null)
				{
					return false;
				}
				string str = array2[0];
				AnimationComponent component2 = unitController.gameObject.GetComponent<AnimationComponent>();
				if (component2 == null)
				{
					return false;
				}
				if (component2.IsAnimFinishedByScript(str))
				{
					component.PushNumber(1);
					return true;
				}
				component.PushNumber(0);
				return false;
			}
			return true;
		}
		}
	}

	public bool Script_IsNpcClose2Point(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2) || !funcParams.GetToken(2, ref tok3) || !funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		Vector3 vector = new Vector3(tok.number, tok2.number, tok3.number);
		float num = tok4.number / 100f;
		if ((component.entity.m_Controller.transform.position - vector).magnitude < num)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_IsPlayDisLessThan(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (funcParams.GetToken(1, ref tok2))
		{
			if (WorldManager.Instance.m_PlayerEntity.m_nHuBiao != (int)tok2.number)
			{
				component.PushNumber(1);
				return true;
			}
			float num = tok.number / 100f;
			if ((component.entity.m_Controller.transform.position - PlayerController.Instance.transform.position).magnitude < num)
			{
				component.PushNumber(1);
				return true;
			}
			component.PushNumber(0);
		}
		else
		{
			float num2 = tok.number / 100f;
			if ((component.entity.m_Controller.transform.position - PlayerController.Instance.transform.position).magnitude < num2)
			{
				component.PushNumber(1);
				return true;
			}
			component.PushNumber(0);
		}
		return false;
	}

	public bool Script_Communication(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return false;
		}
		_ = unitController.m_Entity.guid;
		return true;
	}

	public bool Script_CastCinimaticSpell(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_CastSpawnpointSpell(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_ShowFogingView(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_IsMatchUnitHpPercent(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		UnitController unitController = WorldManager.Instance.GetUnit((int)tok.number);
		if ((int)tok.number == 0)
		{
			unitController = component.entity.m_Controller as UnitController;
		}
		if (unitController == null || unitController.m_Entity == null)
		{
			return false;
		}
		int attriResult = unitController.m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldHp);
		int attriResult2 = unitController.m_Entity.m_AttriManager.GetAttriResult(AttriType.HpMax);
		int num = (int)tok2.number;
		if ((float)attriResult <= (float)attriResult2 * ((float)num / 10000f))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_IsMatchUnitMpPercent(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		UnitController unit = WorldManager.Instance.GetUnit((int)tok.number);
		if (unit == null || unit.m_Entity == null)
		{
			return false;
		}
		int attriResult = unit.m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldMp);
		int attriResult2 = unit.m_Entity.m_AttriManager.GetAttriResult(AttriType.MpMax);
		int num = (int)tok2.number;
		if ((float)attriResult <= (float)attriResult2 * ((float)num / 10000f))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_IsDeployFinish(AutomatScript component, CallFunc funcParams)
	{
		return false;
	}

	public bool Script_AutoFindPathBySpeedBack(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok6 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken token6 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		if (!funcParams.GetToken(4, ref tok5))
		{
			return false;
		}
		if (!funcParams.GetToken(5, ref tok6))
		{
			return false;
		}
		if (!funcParams.GetToken(6, ref token6))
		{
			return false;
		}
		Vector3 destPos = new Vector3(tok2.number, tok3.number, tok4.number);
		UnitController unitController = WorldManager.Instance.GetUnit((int)tok.number);
		if (unitController != null && unitController.m_MoveComponent != null)
		{
			unitController.AutoFindWay(destPos, 0.1f, tok5.number, delegate
			{
				unitController.SetDirectionY(token6.number);
				unitController.m_Entity.savePos = destPos;
			}, STATE_ID.ACTION_STATE_RUN, frontFace: false, tok6.str);
		}
		return true;
	}

	public bool Script_AutoFindPathBySpeed(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok6 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken token6 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		if (!funcParams.GetToken(4, ref tok5))
		{
			return false;
		}
		if (!funcParams.GetToken(5, ref tok6))
		{
			return false;
		}
		if (!funcParams.GetToken(6, ref token6))
		{
			return false;
		}
		Vector3 destPos = new Vector3(tok2.number, tok3.number, tok4.number);
		UnitController unitController = WorldManager.Instance.GetUnit((int)tok.number);
		if (unitController != null && unitController.m_MoveComponent != null)
		{
			unitController.AutoFindWay(destPos, 0.1f, tok5.number, delegate
			{
				unitController.SetDirectionY(token6.number);
				unitController.m_Entity.savePos = destPos;
			}, STATE_ID.ACTION_STATE_RUN, frontFace: true, tok6.str);
		}
		return true;
	}

	public bool Script_AutoFindPathCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			foreach (string text in array)
			{
				string[] subitem = text.Split('&');
				float x = float.Parse(subitem[0]);
				float y = float.Parse(subitem[1]);
				float z = float.Parse(subitem[2]);
				Vector3 destPos = new Vector3(x, y, z);
				if (subitem.Length == 4)
				{
					UnitController unit = component.entity.m_Controller as UnitController;
					if (unit != null && unit.m_MoveComponent != null)
					{
						unit.AutoFindWay(destPos, 0.1f, unit.GetSpeed(), delegate
						{
							unit.SetDirectionY(float.Parse(subitem[3]));
							unit.m_Entity.savePos = destPos;
						});
					}
					continue;
				}
				UnitController unitController = WorldManager.Instance.GetUnit(int.Parse(subitem[4]));
				if (unitController != null && unitController.m_MoveComponent != null)
				{
					unitController.AutoFindWay(destPos, 0.1f, unitController.GetSpeed(), delegate
					{
						unitController.SetDirectionY(float.Parse(subitem[3]));
						unitController.m_Entity.savePos = destPos;
					});
					if (unitController as PlayerController != null && WorldManager.Instance.m_PlayerEntity.m_Team != null)
					{
						WorldManager.Instance.m_PlayerEntity.m_Team.SetMoveDis(findway: true, destPos);
					}
				}
			}
			return true;
		}
		}
	}

	public bool Script_AutoFindPathDialogCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.DialogList == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.DialogList.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			foreach (string text in array)
			{
				string[] subitem = text.Split('&');
				float x = float.Parse(subitem[0]);
				float y = float.Parse(subitem[1]);
				float z = float.Parse(subitem[2]);
				Vector3 destPos = new Vector3(x, y, z);
				if (subitem.Length == 4)
				{
					UnitController unit = component.entity.m_Controller as UnitController;
					if (unit != null && unit.m_MoveComponent != null)
					{
						unit.AutoFindWay(destPos, 0.1f, unit.GetSpeed(), delegate
						{
							unit.SetDirectionY(float.Parse(subitem[3]));
							unit.m_Entity.savePos = destPos;
						});
					}
					continue;
				}
				UnitController unitController = WorldManager.Instance.GetUnit(int.Parse(subitem[4]));
				if (unitController != null && unitController.m_MoveComponent != null)
				{
					unitController.AutoFindWay(destPos, 0.1f, unitController.GetSpeed(), delegate
					{
						unitController.SetDirectionY(float.Parse(subitem[3]));
						unitController.m_Entity.savePos = destPos;
					});
					if (unitController as PlayerController != null && WorldManager.Instance.m_PlayerEntity.m_Team != null)
					{
						WorldManager.Instance.m_PlayerEntity.m_Team.SetMoveDis(findway: true, destPos);
					}
				}
			}
			return true;
		}
		}
	}

	public bool Script_AutoFindPath(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken token4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref token4))
		{
			return false;
		}
		Vector3 destPos = new Vector3(tok.number, tok2.number, tok3.number);
		if (!funcParams.GetToken(4, ref tok4))
		{
			UnitController unit = component.entity.m_Controller as UnitController;
			if (unit != null && unit.m_MoveComponent != null)
			{
				unit.AutoFindWay(destPos, 0.1f, unit.GetSpeed(), delegate
				{
					unit.SetDirectionY(token4.number);
					unit.m_Entity.savePos = destPos;
				});
			}
			else if (component.entity is NpcEntity npcEntity && !npcEntity.IsDead())
			{
				npcEntity.savePos = destPos;
			}
		}
		else
		{
			long id = tok4.Integer;
			DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
			if (!WorldManager.Instance.IsPlayer(id))
			{
				SetNpcShow(id, bShow: true);
			}
			UnitController unitController = WorldManager.Instance.GetUnit(id);
			if (unitController != null && unitController.m_MoveComponent != null)
			{
				unitController.AutoFindWay(destPos, 0.1f, unitController.GetSpeed(), delegate
				{
					unitController.SetDirectionY(token4.number);
					unitController.m_Entity.savePos = destPos;
				});
				if (unitController as PlayerController != null && WorldManager.Instance.m_PlayerEntity.m_Team != null)
				{
					WorldManager.Instance.m_PlayerEntity.m_Team.SetMoveDis(findway: true, destPos);
				}
			}
			else if (WorldManager.Instance.GetEntity(id) is NpcEntity npcEntity2 && !npcEntity2.IsDead())
			{
				npcEntity2.savePos = destPos;
			}
		}
		return true;
	}

	public bool Script_IsMoveAlongPointFinish(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController != null && !unitController.m_bMoveAlongPoint)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_MoveAlongWayPoint(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		long closestPointIndex = WayPoint.GetClosestPointIndex(unitController.transform.position);
		if (closestPointIndex == -1)
		{
			closestPointIndex = WayPoint.GetClosestPointIndex(unitController.transform.position, 3);
		}
		if (closestPointIndex == -1)
		{
			return false;
		}
		unitController.MoveAlongWayPoint(closestPointIndex, (int)tok.number);
		return true;
	}

	public bool Script_MoveAlongPoint(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		UnitController obj = component.entity.m_Controller as UnitController;
		List<Vector3> randomPoint = WayPoint.GetRandomPoint(obj.transform.position, (int)tok.number, tok2.number);
		obj.MoveAlongPoint(randomPoint);
		return true;
	}

	public bool Script_TeleportRandomNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2) || !funcParams.GetToken(2, ref tok3) || !funcParams.GetToken(3, ref tok4) || !funcParams.GetToken(4, ref tok5))
		{
			return false;
		}
		Vector3 vector = new Vector3(tok.number, tok2.number, tok3.number);
		float number = tok4.number;
		float number2 = tok5.number;
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			NpcController npcController = item.Value as NpcController;
			if (!(npcController == null) && npcController.m_Entity.IsRandomNpc() && !(Vector3.Distance(vector, npcController.transform.position) > number) && MoveComponent.GetPositionOnNavMesh(npcController.transform.position + (npcController.transform.position - vector).normalized * number2, out var hitPos, number2))
			{
				npcController.transform.position = hitPos;
			}
		}
		return true;
	}

	public bool Script_AutoFindPathBack(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		Vector3 des = PlayerController.Instance.transform.position - PlayerController.Instance.transform.forward * tok.number;
		PlayerController.Instance.AutoFindWay(des, 0.2f, PlayerController.Instance.GetSpeed());
		return true;
	}

	public bool Script_LoadShake(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		float duration = 0f;
		if (funcParams.GetToken(1, ref tok2))
		{
			duration = tok2.number;
		}
		CameraController.Instance.LoadShake(tok.str, duration);
		return true;
	}

	public bool Script_AutoFindPathWalk(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken token4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref token4))
		{
			return false;
		}
		Vector3 destPos = new Vector3(tok.number, tok2.number, tok3.number);
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (funcParams.GetToken(4, ref tok4))
		{
			long id = tok4.Integer;
			DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
			unitController = WorldManager.Instance.GetUnit(id);
		}
		if (unitController != null && unitController.m_MoveComponent != null)
		{
			unitController.SetInSightCombat(set: false);
			unitController.AutoFindWay(destPos, 0.1f, unitController.GetSpeed() / 2f, delegate
			{
				unitController.SetDirectionY(token4.number);
				unitController.m_Entity.savePos = destPos;
			}, STATE_ID.ACTION_STATE_WALK);
		}
		if (unitController as PlayerController != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_Team.SetMoveDis(findway: true, destPos, 2f);
		}
		return true;
	}

	public bool Script_AutoFindPathWalkCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			foreach (string text in array)
			{
				string[] subitem = text.Split('&');
				float x = float.Parse(subitem[0]);
				float y = float.Parse(subitem[1]);
				float z = float.Parse(subitem[2]);
				Vector3 destPos = new Vector3(x, y, z);
				UnitController unitController = component.entity.m_Controller as UnitController;
				if (subitem.Length != 4)
				{
					unitController = WorldManager.Instance.GetUnit(int.Parse(subitem[4]));
				}
				if (unitController != null && unitController.m_MoveComponent != null)
				{
					unitController.SetInSightCombat(set: false);
					unitController.AutoFindWay(destPos, 0.1f, unitController.GetSpeed() / 2f, delegate
					{
						unitController.SetDirectionY(float.Parse(subitem[3]));
						unitController.m_Entity.savePos = destPos;
					}, STATE_ID.ACTION_STATE_WALK);
				}
				if (unitController as PlayerController != null)
				{
					WorldManager.Instance.m_PlayerEntity.m_Team.SetMoveDis(findway: true, destPos, 2f);
				}
			}
			return true;
		}
		}
	}

	public bool Script_AutoFindPathWalkDialogCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.DialogList == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.DialogList.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			foreach (string text in array)
			{
				string[] subitem = text.Split('&');
				float x = float.Parse(subitem[0]);
				float y = float.Parse(subitem[1]);
				float z = float.Parse(subitem[2]);
				Vector3 destPos = new Vector3(x, y, z);
				UnitController unitController = component.entity.m_Controller as UnitController;
				if (subitem.Length != 4)
				{
					unitController = WorldManager.Instance.GetUnit(int.Parse(subitem[4]));
				}
				if (unitController != null && unitController.m_MoveComponent != null)
				{
					unitController.SetInSightCombat(set: false);
					unitController.AutoFindWay(destPos, 0.1f, unitController.GetSpeed() / 2f, delegate
					{
						unitController.SetDirectionY(float.Parse(subitem[3]));
						unitController.m_Entity.savePos = destPos;
					}, STATE_ID.ACTION_STATE_WALK);
				}
				if (unitController as PlayerController != null)
				{
					WorldManager.Instance.m_PlayerEntity.m_Team.SetMoveDis(findway: true, destPos, 2f);
				}
			}
			return true;
		}
		}
	}

	public bool Script_IsMoveFinished(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			long id = tok.Integer;
			DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
			UnitController unit = WorldManager.Instance.GetUnit(id);
			if (unit != null && unit.m_MoveComponent.IsNavStop() && !unit.m_IsTryPhysicMove && !unit.m_bMoveAlongPoint)
			{
				component.PushNumber(1);
				return true;
			}
		}
		else
		{
			UnitController unitController = component.entity.m_Controller as UnitController;
			if (unitController != null && unitController.m_MoveComponent.IsNavStop() && !unitController.m_IsTryPhysicMove && !unitController.m_bMoveAlongPoint)
			{
				component.PushNumber(1);
				return true;
			}
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_IsMoveFinishedCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				if (array2.Length >= 5)
				{
					UnitController unit = WorldManager.Instance.GetUnit(int.Parse(array2[4]));
					if (unit != null && unit.m_MoveComponent.IsNavStop() && !unit.m_IsTryPhysicMove && !unit.m_bMoveAlongPoint)
					{
						component.PushNumber(1);
						return true;
					}
				}
				else
				{
					UnitController unitController = component.entity.m_Controller as UnitController;
					if (unitController != null && unitController.m_MoveComponent.IsNavStop() && !unitController.m_IsTryPhysicMove && !unitController.m_bMoveAlongPoint)
					{
						component.PushNumber(1);
						return true;
					}
				}
			}
			component.PushNumber(0);
			return false;
		}
		}
	}

	public bool Script_IsMoveFinishedDialogCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.DialogList == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.DialogList.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				if (array2.Length >= 5)
				{
					UnitController unit = WorldManager.Instance.GetUnit(int.Parse(array2[4]));
					if (unit != null && unit.m_MoveComponent.IsNavStop() && !unit.m_IsTryPhysicMove && !unit.m_bMoveAlongPoint)
					{
						component.PushNumber(1);
						return true;
					}
				}
				else
				{
					UnitController unitController = component.entity.m_Controller as UnitController;
					if (unitController != null && unitController.m_MoveComponent.IsNavStop() && !unitController.m_IsTryPhysicMove && !unitController.m_bMoveAlongPoint)
					{
						component.PushNumber(1);
						return true;
					}
				}
			}
			component.PushNumber(0);
			return false;
		}
		}
	}

	public bool Script_ExitDialog(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = null;
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			npcController = WorldManager.Instance.GetUnit((int)tok.number) as NpcController;
		}
		else if (component.entity != null)
		{
			npcController = component.entity.m_Controller as NpcController;
		}
		if (npcController != null)
		{
			npcController.LeaveChat();
		}
		NpcChatView npcChatView = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
		if (npcChatView != null)
		{
			npcChatView.OnClickClose();
		}
		return false;
	}

	public bool Script_IsNpcChatViewClose(AutomatScript component, CallFunc funcParams)
	{
		if (FormManager.Instance.FindStack("NpcChatView") as NpcChatView == null)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return false;
	}

	public bool Script_StartScript(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (AutomatScriptManager.Instance != null)
		{
			AutomatScriptManager.Instance.StartScript((int)tok.number);
		}
		return false;
	}

	public bool Script_IsDead(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController != null && unitController.IsDead())
		{
			component.PushNumber(1);
			return false;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_Random(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (UnityEngine.Random.Range(0, randomRange) < (int)tok.number)
		{
			DebugManager.ExDebugLog("random 1" + (int)tok.number);
			component.PushNumber(1);
			return true;
		}
		DebugManager.ExDebugLog("random 0" + (int)tok.number);
		component.PushNumber(0);
		return false;
	}

	public bool Script_SetHuBiaoState(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		WorldManager.Instance.m_PlayerEntity.m_nHuBiao = (int)tok.number;
		return true;
	}

	public bool Script_SetNpc2DbPostion(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(1, ref tok2))
		{
			long num = tok.Integer;
			long num2 = tok2.Integer;
			for (long num3 = num; num3 <= num2; num3++)
			{
				long id = num3;
				DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
				if (WorldManager.Instance.GetEntity(id) is NpcEntity npcEntity)
				{
					npcEntity.savePos = new Vector3(npcEntity.m_NpcPrototype.x, npcEntity.m_NpcPrototype.y, npcEntity.m_NpcPrototype.z);
					npcEntity.saveAngleY = npcEntity.m_NpcPrototype.o;
					npcEntity.saveMoving = false;
					if (npcEntity.m_Controller != null)
					{
						UnitController obj = npcEntity.m_Controller as UnitController;
						obj.transform.position = npcEntity.savePos;
						obj.SetPosition(npcEntity.savePos);
						obj.SetDirectionY(npcEntity.saveAngleY);
					}
				}
			}
		}
		else
		{
			long id2 = tok.Integer;
			DataMgr.ConditionMakeInt64(component.ModId, ref id2, NpcPrototype.IsModReserve);
			if (WorldManager.Instance.GetEntity(id2) is NpcEntity npcEntity2)
			{
				npcEntity2.savePos = new Vector3(npcEntity2.m_NpcPrototype.x, npcEntity2.m_NpcPrototype.y, npcEntity2.m_NpcPrototype.z);
				npcEntity2.saveAngleY = npcEntity2.m_NpcPrototype.o;
				npcEntity2.saveMoving = false;
				if (npcEntity2.m_Controller != null)
				{
					UnitController obj2 = npcEntity2.m_Controller as UnitController;
					obj2.transform.position = npcEntity2.savePos;
					obj2.SetPosition(npcEntity2.savePos);
					obj2.SetDirectionY(npcEntity2.saveAngleY);
				}
			}
		}
		return true;
	}

	public bool Script_SetTodEnable(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		bool todEnable = (int)tok.number == 1;
		WorldManager.Instance.SetTodEnable(todEnable);
		return true;
	}

	public bool Script_SetSceneTime(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		float number = tok.number;
		if (number > 0f)
		{
			WorldManager.Instance.m_SceneHourChangeStarted = false;
			WorldManager.Instance.SetFixTod(number);
		}
		else
		{
			WorldManager.Instance.m_SceneHourChangeStarted = true;
			WorldManager.Instance.SetSceneByTime();
		}
		return false;
	}

	public bool Script_SetSceneTimeStart(AutomatScript component, CallFunc funcParams)
	{
		return false;
	}

	public bool Script_SetNpcPostionCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				if (array2.Length != 5)
				{
					continue;
				}
				int num = int.Parse(array2[0]);
				UnitEntity unitEntity = null;
				if (num == 1)
				{
					unitEntity = WorldManager.Instance.m_PlayerEntity;
				}
				else if (WorldManager.Instance.HasEntity(num))
				{
					unitEntity = WorldManager.Instance.FindEntityInDir(num);
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("WorldManager.Instance.m_EntityDir.不包含id:{0}", (int)tok.number);
				}
				if (unitEntity == null)
				{
					continue;
				}
				unitEntity.savePos = new Vector3(float.Parse(array2[1]), float.Parse(array2[2]), float.Parse(array2[3]));
				unitEntity.saveAngleY = float.Parse(array2[4]);
				if (!(unitEntity.m_Controller != null))
				{
					continue;
				}
				UnitController unitController = unitEntity.m_Controller as UnitController;
				unitController.transform.position = unitEntity.savePos;
				unitController.BreakAnimatorMove();
				unitController.StopAllMove();
				if (unitController is PlayerController)
				{
					unitController.SetPosition(unitEntity.savePos, findFhy: false);
					MySceneManager.Instance.Update();
					if (!MySceneManager.Instance.IsLoading())
					{
						unitController.SetPosition(unitEntity.savePos);
					}
				}
				else
				{
					if (!MySceneManager.Instance.IsLoading())
					{
						int layerMask = 1;
						if (Physics.Raycast(unitEntity.savePos + new Vector3(0f, 0.5f, 0f), new Vector3(0f, -1f, 0f), out var hitInfo, 1f, layerMask))
						{
							unitEntity.savePos = hitInfo.point;
						}
					}
					unitController.SetPosition(unitEntity.savePos, findFhy: false);
				}
				unitController.SetDirectionY(unitEntity.saveAngleY);
			}
			return true;
		}
		}
	}

	public bool Script_SetNpcPostion(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok6 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		if (!funcParams.GetToken(4, ref tok5))
		{
			return false;
		}
		if (funcParams.GetToken(5, ref tok6))
		{
			_ = (int)tok6.number;
			_ = 1;
		}
		UnitEntity unitEntity = null;
		if (tok.number == 1f)
		{
			unitEntity = WorldManager.Instance.m_PlayerEntity;
		}
		else
		{
			long id = tok.Integer;
			WorldManager.Instance.DelayCreateNoActiveNpc(id);
			DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
			unitEntity = WorldManager.Instance.FindEntityInDir(id);
			if (unitEntity == null && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("WorldManager.Instance.m_EntityDir.不包含id:{0}", (int)tok.number);
			}
		}
		if (unitEntity != null)
		{
			unitEntity.savePos = new Vector3(tok2.number, tok3.number, tok4.number);
			unitEntity.saveAngleY = tok5.number;
			if (unitEntity is NpcEntity npcEntity)
			{
				npcEntity.saveMoving = false;
			}
			if (unitEntity.m_Controller != null)
			{
				UnitController unitController = unitEntity.m_Controller as UnitController;
				unitController.transform.position = unitEntity.savePos;
				unitController.BreakAnimatorMove();
				unitController.StopAllMove();
				if (unitController is PlayerController)
				{
					PlayerController.Instance.TransportSafePos(unitEntity.savePos);
				}
				else
				{
					if (!MySceneManager.Instance.IsLoading())
					{
						int layerMask = 1;
						if (Physics.Raycast(unitEntity.savePos + new Vector3(0f, 0.5f, 0f), new Vector3(0f, -1f, 0f), out var hitInfo, 1f, layerMask))
						{
							unitEntity.savePos = hitInfo.point;
						}
					}
					unitController.SetPosition(unitEntity.savePos, findFhy: false);
				}
				unitController.SetDirectionY(unitEntity.saveAngleY);
			}
		}
		return true;
	}

	public bool Script_SetNpcPostionWithCurNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok6 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		if (!funcParams.GetToken(4, ref tok5))
		{
			return false;
		}
		if (funcParams.GetToken(5, ref tok6))
		{
			_ = (int)tok6.number;
			_ = 1;
		}
		UnitEntity unitEntity = null;
		if (WorldManager.Instance.HasEntity(component.scriptNpcId))
		{
			unitEntity = WorldManager.Instance.FindEntityInDir(component.scriptNpcId);
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("WorldManager.Instance.m_EntityDir.不包含id:{0}", (int)tok.number);
		}
		if (unitEntity != null)
		{
			unitEntity.savePos = new Vector3(tok2.number, tok3.number, tok4.number);
			unitEntity.saveAngleY = tok5.number;
			(unitEntity as NpcEntity).FollowNpc(PlayerController.Instance.guid, follow: false);
			if (unitEntity.m_Controller != null)
			{
				UnitController unitController = unitEntity.m_Controller as UnitController;
				unitController.transform.position = unitEntity.savePos;
				unitController.BreakAnimatorMove();
				unitController.StopAllMove();
				if (unitController is PlayerController)
				{
					unitController.SetPosition(unitEntity.savePos, findFhy: false);
					MySceneManager.Instance.Update();
					if (!MySceneManager.Instance.IsLoading())
					{
						unitController.SetPosition(unitEntity.savePos);
					}
				}
				else
				{
					if (!MySceneManager.Instance.IsLoading())
					{
						int layerMask = 1;
						if (Physics.Raycast(unitEntity.savePos + new Vector3(0f, 0.5f, 0f), new Vector3(0f, -1f, 0f), out var hitInfo, 1f, layerMask))
						{
							unitEntity.savePos = hitInfo.point;
						}
					}
					unitController.SetPosition(unitEntity.savePos, findFhy: false);
				}
				unitController.SetDirectionY(unitEntity.saveAngleY);
			}
		}
		return true;
	}

	public bool Script_SetHJHComplete(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		WorldManager.Instance.m_PlayerEntity.AddCompleteCityFunction((int)tok.number);
		return true;
	}

	public bool Script_SetBattlePostScript(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		WorldManager.Instance.m_postbattleYed = (uint)tok.number;
		return true;
	}

	public bool Script_CanSetNormalPostScript(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (AutomatScriptManager.Instance == null)
		{
			return false;
		}
		if (AutomatScriptManager.Instance.GetScript((uint)tok.number, component.entity) == null)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_SetNormalPostScript(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		bool flag = false;
		if (funcParams.GetToken(1, ref tok2))
		{
			flag = (int)tok2.number != 0;
		}
		if (AutomatScriptManager.Instance == null)
		{
			return false;
		}
		if (flag)
		{
			AutomatScriptManager.Instance.RemoveScript(component.entity);
		}
		long id = tok.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, ClientScriptsDef.IsModReserve);
		AutomatScriptManager.Instance.ExeScript(id, component.entity, AutomatScript.ScriptType.ST_NONE);
		return true;
	}

	public bool Script_EnterAutomatScript(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		NpcController npcController = WorldManager.Instance.GetUnit((int)tok.number) as NpcController;
		if ((int)tok.number == 0)
		{
			npcController = component.entity.m_Controller as NpcController;
		}
		if (npcController == null)
		{
			return false;
		}
		npcController.EnterAutomatScript((int)tok2.number != 0);
		return true;
	}

	public bool Script_ReplaceAutomatScript(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_HasNoneQuest(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		if (funcParams.GetToken(1, ref tok2))
		{
			num = CombineNum((int)tok.number, (int)tok2.number);
		}
		if (WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(num) || WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFailed(num) || WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestDoing(num))
		{
			component.PushNumber(0);
			return true;
		}
		component.PushNumber(1);
		return true;
	}

	public bool Script_NpcPathMove(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_AddTudiByID(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		RelationShipManager.Instance.AddShiTu((int)tok.number, (int)tok2.number);
		return true;
	}

	public bool Script_RemoveTudiByID(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		RelationShipManager.Instance.RemoveShiTu((int)tok.number, (int)tok2.number);
		return true;
	}

	public bool Script_AddItemByItemId(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			if (WorldManager.Instance.m_PlayerEntity.m_itemStorage != null)
			{
				long id = tok.Integer;
				DataMgr.ConditionMakeInt64(component.ModId, ref id, ItemPrototype.IsModReserve);
				ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(id);
				if (itemPrototype != null)
				{
					Item item = new Item();
					item.Create(itemPrototype);
					if (item.IsEquip_NOS)
					{
						for (int i = 0; i < (int)tok2.number; i++)
						{
							WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(itemPrototype.itemId, 1);
						}
					}
					else
					{
						WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(itemPrototype.itemId, (int)tok2.number);
					}
				}
			}
		}
		else
		{
			long id2 = tok3.Integer;
			DataMgr.ConditionMakeInt64(component.ModId, ref id2, NpcPrototype.IsModReserve);
			if (WorldManager.Instance.GetEntity(id2) is NpcEntity { m_itemStorage: not null })
			{
				long id3 = tok.Integer;
				DataMgr.ConditionMakeInt64(component.ModId, ref id3, ItemPrototype.IsModReserve);
				ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(id3);
				if (itemPrototype2 != null)
				{
					Item item2 = new Item();
					item2.Create(itemPrototype2);
					if (item2.IsEquip_NOS)
					{
						for (int j = 0; j < (int)tok2.number; j++)
						{
							WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(itemPrototype2.itemId, 1);
						}
					}
					else
					{
						WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(itemPrototype2.itemId, (int)tok2.number);
					}
				}
			}
		}
		return true;
	}

	public bool Script_AddItemByItemIdWithCurNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (component.scriptNpcId != 0L)
		{
			if (WorldManager.Instance.GetEntity(component.scriptNpcId) is NpcEntity { m_itemStorage: not null } npcEntity)
			{
				long id = tok.Integer;
				DataMgr.ConditionMakeInt64(component.ModId, ref id, ItemPrototype.IsModReserve);
				ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(id);
				if (itemPrototype != null)
				{
					Item item = new Item();
					item.Create(itemPrototype);
					if (item.IsEquip_NOS)
					{
						for (int i = 0; i < (int)tok2.number; i++)
						{
							npcEntity.m_itemStorage.CreateAndAddByItemId(itemPrototype.itemId, 1)?.CreateData();
						}
					}
					else
					{
						npcEntity.m_itemStorage.CreateAndAddByItemId(itemPrototype.itemId, (int)tok2.number)?.CreateData();
					}
				}
			}
		}
		else if (WorldManager.Instance.GetEntity(component.scriptNpcId) is NpcEntity { m_itemStorage: not null } npcEntity2)
		{
			long id2 = tok.Integer;
			DataMgr.ConditionMakeInt64(component.ModId, ref id2, ItemPrototype.IsModReserve);
			ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(id2);
			if (itemPrototype2 != null)
			{
				Item item2 = new Item();
				item2.Create(itemPrototype2);
				if (item2.IsEquip_NOS)
				{
					for (int j = 0; j < (int)tok2.number; j++)
					{
						npcEntity2.m_itemStorage.CreateAndAddByItemId(itemPrototype2.itemId, 1)?.CreateData();
					}
				}
				else
				{
					npcEntity2.m_itemStorage.CreateAndAddByItemId(itemPrototype2.itemId, (int)tok2.number)?.CreateData();
				}
			}
		}
		return true;
	}

	public bool Script_SetFollowWithCurNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (component.scriptNpcId != 0L)
		{
			(WorldManager.Instance.GetEntity(component.scriptNpcId) as NpcEntity).FollowNpc(follow: (tok.numberInt != 0) ? true : false, npcId: PlayerController.Instance.guid);
		}
		return true;
	}

	public bool Script_SetGlobalNpcState(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		int num = (int)tok.number;
		bool isActive = (int)tok2.number == 1;
		UnitEntity entity = WorldManager.Instance.GetEntity(num);
		if (entity != null)
		{
			entity.isActive = isActive;
		}
		return true;
	}

	public bool Script_ClearNpcWinState(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (funcParams.GetToken(2, ref tok3))
		{
			long num = tok.Integer;
			long num2 = tok2.Integer;
			bool flag = (int)tok3.number == 1;
			for (long num3 = num; num3 <= num2; num3++)
			{
				long id = num3;
				DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
				if (flag)
				{
					WorldManager.Instance.m_PlayerEntity.m_KilledNpc.Remove(id);
				}
				else
				{
					WorldManager.Instance.m_PlayerEntity.m_WinedNpc.Remove(id);
				}
			}
		}
		else
		{
			long id2 = tok.Integer;
			bool num4 = (int)tok2.number == 1;
			DataMgr.ConditionMakeInt64(component.ModId, ref id2, NpcPrototype.IsModReserve);
			if (num4)
			{
				WorldManager.Instance.m_PlayerEntity.m_KilledNpc.Remove(id2);
			}
			else
			{
				WorldManager.Instance.m_PlayerEntity.m_WinedNpc.Remove(id2);
			}
		}
		return true;
	}

	public bool Script_SetNpcCantBeAttack(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		long id = tok.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		if (WorldManager.Instance.GetEntity(id) is NpcEntity npcEntity)
		{
			npcEntity.SetNpcCantBeAttack();
		}
		return true;
	}

	public bool Script_SetNpcSelfCanBeAttack(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (component.entity is NpcEntity npcEntity)
		{
			if (tok.number == 0f)
			{
				npcEntity.SetCanBeKill();
			}
			else
			{
				npcEntity.SetCanBeWin();
			}
		}
		return true;
	}

	public bool Script_SetNpcCanBeAttackCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			if (string.IsNullOrEmpty(scriptParam))
			{
				return false;
			}
			string[] array = scriptParam.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				if (array2.Length != 2)
				{
					continue;
				}
				int num = int.Parse(array2[0]);
				int num2 = int.Parse(array2[1]);
				if (WorldManager.Instance.HasEntity(num) && WorldManager.Instance.FindEntityInDir(num) is NpcEntity npcEntity)
				{
					npcEntity.m_NotChangeHaogan = true;
					if (num2 == 1)
					{
						npcEntity.SetCanBeKill();
					}
					else
					{
						npcEntity.SetCanBeWin();
					}
					bool flag = false;
					if ((Tools.HasAttribute(npcEntity.NpcGender(), 16) || Tools.HasAttribute(npcEntity.NpcGender(), 64)) && npcEntity.m_NpcFight != null && Tools.IsStrAvailable(npcEntity.m_NpcFight.fightMusic))
					{
						flag = true;
					}
					if (!flag)
					{
						WorldManager.Instance.mbPlayFightMusic = true;
						AudioController.PlayMusic("shashou_theme");
					}
				}
			}
			return true;
		}
		}
	}

	public bool Script_SetNpcCanBeAttack(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		bool flag = false;
		if (funcParams.GetToken(2, ref tok3))
		{
			flag = tok3.Integer == 1;
		}
		long id = tok.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		_ = tok2.number;
		if ((int)tok2.number == 10)
		{
			if (!(component.entity is NpcEntity npcEntity))
			{
				return true;
			}
			if (flag)
			{
				npcEntity.SetCanBeWin();
			}
			else
			{
				npcEntity.SetCanBeKill();
			}
			return true;
		}
		if (!WorldManager.Instance.HasEntity(id))
		{
			return false;
		}
		if (WorldManager.Instance.FindEntityInDir(id) is NpcEntity npcEntity2)
		{
			npcEntity2.m_NotChangeHaogan = true;
			if (flag)
			{
				npcEntity2.SetCanBeWin();
			}
			else
			{
				npcEntity2.SetCanBeKill();
			}
			bool flag2 = false;
			if ((Tools.HasAttribute(npcEntity2.NpcGender(), 16) || Tools.HasAttribute(npcEntity2.NpcGender(), 64)) && npcEntity2.m_NpcFight != null && Tools.IsStrAvailable(npcEntity2.m_NpcFight.fightMusic))
			{
				flag2 = true;
			}
			if (!flag2)
			{
				WorldManager.Instance.mbPlayFightMusic = true;
				AudioController.PlayMusic("shashou_theme");
			}
		}
		return true;
	}

	public bool Script_SetNpcCanBeAttackRange(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		long id = tok.Integer;
		long id2 = tok2.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		DataMgr.ConditionMakeInt64(component.ModId, ref id2, NpcPrototype.IsModReserve);
		_ = (int)tok3.number;
		_ = 1;
		if (id > id2)
		{
			return false;
		}
		bool flag = false;
		for (long num = id; num <= id2; num++)
		{
			if (WorldManager.Instance.HasEntity(num) && WorldManager.Instance.FindEntityInDir(num) is NpcEntity npcEntity)
			{
				if (funcParams.GetToken(3, ref tok4))
				{
					npcEntity.SetCanBeWin();
				}
				else
				{
					npcEntity.SetCanBeKill();
				}
				npcEntity.m_NotChangeHaogan = true;
				if (!flag && (Tools.HasAttribute(npcEntity.NpcGender(), 16) || Tools.HasAttribute(npcEntity.NpcGender(), 64)) && npcEntity.m_NpcFight != null && Tools.IsStrAvailable(npcEntity.m_NpcFight.fightMusic))
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			WorldManager.Instance.mbPlayFightMusic = true;
			AudioController.PlayMusic("shashou_theme");
		}
		return true;
	}

	public bool Script_SetNpcCantBeAttackRange(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		long id = tok.Integer;
		long id2 = tok2.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		DataMgr.ConditionMakeInt64(component.ModId, ref id2, NpcPrototype.IsModReserve);
		for (long num = id; num <= id2; num++)
		{
			if (WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity)
			{
				npcEntity.SetNpcCantBeAttack();
			}
		}
		return true;
	}

	public bool SetNpcShow(long guid, bool bShow)
	{
		if (bShow)
		{
			WorldManager.Instance.CreateNPCById(guid, guid);
		}
		else
		{
			WorldManager.Instance.DelayCreateNoActiveNpc(guid);
		}
		NpcPrototype infoById = NpcPrototype.GetInfoById(guid);
		if (infoById != null)
		{
			Debuger.LogFormat("SetNpcShow name:{0}, guid:{1}, bShow:{2}", Stringlang.GetStr(infoById.nameId), guid, bShow);
		}
		UnitEntity unitEntity = WorldManager.Instance.FindEntityInDir(guid);
		if (unitEntity != null)
		{
			unitEntity.SetUnitEntityActive(bShow);
			unitEntity.activeByScript = bShow;
			return true;
		}
		return false;
	}

	public bool Script_SetNpcShowHideCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				int[] array2 = Tools.SplitToIntArray(array[i], '&');
				if (array2.Length == 2)
				{
					int num = array2[0];
					bool bShow = array2[1] == 1;
					SetNpcShow(num, bShow);
				}
			}
			return true;
		}
		}
	}

	public bool Script_SetNpcShowHide(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		long id = tok.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		bool bShow = (int)tok2.number == 1;
		SetNpcShow(id, bShow);
		return true;
	}

	public bool Script_SetSelfNpcShowHide(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (component.entity == null)
		{
			component.PushNumber(0);
			return false;
		}
		bool unitEntityActive = (int)tok.number == 1;
		if (component.entity is NpcEntity npcEntity)
		{
			npcEntity.SetUnitEntityActive(unitEntityActive);
			component.PushNumber(1);
			return true;
		}
		return true;
	}

	public bool Script_StartTimer(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		funcParams.GetToken(0, ref tok);
		funcParams.GetToken(1, ref tok2);
		funcParams.GetToken(2, ref tok3);
		_ = component.entity.m_Controller;
		if (tok.type == AutomatToken.Token.NUMBER && tok2.type == AutomatToken.Token.NUMBER && tok3.type == AutomatToken.Token.NUMBER)
		{
			TimerData[] timer = component.m_Timer;
			timer[(int)tok.number].nowtime = (long)(Time.realtimeSinceStartup * 1000f);
			timer[(int)tok.number].intervaltime = (int)tok2.number;
			timer[(int)tok.number].loopcount = (int)tok3.number;
			timer[(int)tok.number].isActive = true;
		}
		return true;
	}

	public bool Script_StopTimer(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok) && tok.type == AutomatToken.Token.NUMBER)
		{
			TimerData[] timer = component.m_Timer;
			timer[(int)tok.number].loopcount = -1L;
			timer[(int)tok.number].isActive = false;
		}
		return true;
	}

	public bool Script_HasTimerCounted(AutomatScript component, CallFunc funcParams)
	{
		_ = component.entity.m_Controller;
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok) && tok.type == AutomatToken.Token.NUMBER)
		{
			TimerData[] timer = component.m_Timer;
			if (!timer[(int)tok.number].isActive)
			{
				component.PushNumber(0);
				return true;
			}
			long num = (long)(Time.realtimeSinceStartup * 1000f);
			if (num - timer[(int)tok.number].nowtime >= timer[(int)tok.number].intervaltime && timer[(int)tok.number].loopcount >= 0)
			{
				if (timer[(int)tok.number].loopcount == 1)
				{
					timer[(int)tok.number].loopcount = -1L;
				}
				else if (timer[(int)tok.number].loopcount > 1)
				{
					timer[(int)tok.number].loopcount--;
				}
				timer[(int)tok.number].nowtime = num;
				component.PushNumber(1);
				return true;
			}
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_StartUnitCounter(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok) && tok.type == AutomatToken.Token.NUMBER)
		{
			unitController.m_iCounter[(int)tok.number] = 0;
		}
		return true;
	}

	public bool Script_AddUnitCounter(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok) && tok.type == AutomatToken.Token.NUMBER)
		{
			unitController.m_iCounter[(int)tok.number]++;
		}
		return true;
	}

	public bool Script_ClearUnitCounter(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok) && tok.type == AutomatToken.Token.NUMBER)
		{
			unitController.m_iCounter[(int)tok.number] = 0;
		}
		return true;
	}

	public bool Script_HasUnitCounterCounted(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok) && tok.type == AutomatToken.Token.NUMBER && funcParams.GetToken(1, ref tok2) && tok2.type == AutomatToken.Token.NUMBER && (float)unitController.m_iCounter[(int)tok.number] == tok2.number)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_StartCounter(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok) && tok.type == AutomatToken.Token.NUMBER)
		{
			component.m_iCounter[(int)tok.number] = 0L;
			component.m_iCounterType[(int)tok.number] = 2;
		}
		return true;
	}

	public bool Script_AddCounter(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok) && tok.type == AutomatToken.Token.NUMBER)
		{
			component.m_iCounter[(int)tok.number]++;
		}
		return true;
	}

	public bool Script_ClearCounter(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok) && tok.type == AutomatToken.Token.NUMBER)
		{
			component.m_iCounter[(int)tok.number] = 0L;
		}
		return true;
	}

	public bool Script_HasCounterCounted(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok) && tok.type == AutomatToken.Token.NUMBER && funcParams.GetToken(1, ref tok2) && tok2.type == AutomatToken.Token.NUMBER)
		{
			if (component.entity.guid == 20000097 && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("count:{0}", component.m_iCounter[(int)tok.number]);
			}
			if ((float)component.m_iCounter[(int)tok.number] == tok2.number)
			{
				component.PushNumber(1);
				return true;
			}
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsLuanZouState(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null || unitController.m_Entity == null)
		{
			return false;
		}
		return true;
	}

	public bool Script_SetShowDis(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		return true;
	}

	public bool Script_LookAtTarget(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		UnitController unit = WorldManager.Instance.GetUnit((int)tok.number);
		UnitController unit2 = WorldManager.Instance.GetUnit((int)tok2.number);
		if (unit != null && unit2 != null)
		{
			Vector3 position = unit2.transform.position;
			position.y = unit.transform.position.y;
			unit.transform.LookAt(position);
		}
		return true;
	}

	public bool Script_LookAtHero(AutomatScript component, CallFunc funcParams)
	{
		AnimationComponent component2 = component.entity.m_Controller.GetComponent<AnimationComponent>();
		if (component2 != null && component2.m_animators.Length != 0 && (component2.GetCurAnim().IndexOf("extra") > -1 || component2.GetCurAnim().IndexOf("hejiu_loop") > -1 || component2.GetCurAnim().IndexOf("sit") > -1 || component2.GetCurAnim().IndexOf("sitnew") > -1))
		{
			return true;
		}
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController != null && npcController.m_Entity != null && npcController.m_Entity.saveAnim != "dead" && npcController.m_Entity.saveAnim != "sit" && npcController.m_Entity.saveAnim != "sitnew" && PlayerController.Instance != null)
		{
			Vector3 position = PlayerController.Instance.transform.position;
			position.y = npcController.transform.position.y;
			npcController.eulerBeforeLookAtHero = npcController.transform.rotation.eulerAngles;
			npcController.transform.LookAt(position);
		}
		return true;
	}

	public bool Script_LookAtHeroById(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		NpcController npcController = null;
		if ((bool)component.entity.m_Controller)
		{
			AnimationComponent component2 = component.entity.m_Controller.GetComponent<AnimationComponent>();
			if (component2 != null && component2.m_animators.Length != 0 && (component2.GetCurAnim().IndexOf("extra") > -1 || component2.GetCurAnim().IndexOf("hejiu_loop") > -1 || component2.GetCurAnim().IndexOf("sit") > -1 || component2.GetCurAnim().IndexOf("sitnew") > -1))
			{
				return true;
			}
			npcController = component.entity.m_Controller as NpcController;
		}
		if (funcParams.GetToken(0, ref tok))
		{
			npcController = WorldManager.Instance.GetNpc((int)tok.number);
		}
		if (npcController != null && npcController.m_Entity != null && npcController.m_Entity.saveAnim != "dead" && npcController.m_Entity.saveAnim != "sit" && npcController.m_Entity.saveAnim != "sitnew" && PlayerController.Instance != null)
		{
			Vector3 position = PlayerController.Instance.transform.position;
			position.y = npcController.transform.position.y;
			npcController.eulerBeforeLookAtHero = npcController.transform.rotation.eulerAngles;
			npcController.transform.LookAt(position);
		}
		return true;
	}

	public bool Script_LookAtInitDirction(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController != null && npcController.m_Entity != null && npcController.m_Entity.saveAnim != "dead" && npcController.m_Entity.saveAnim != "sit" && npcController.m_Entity.saveAnim != "sitnew")
		{
			npcController.LookAtOrginDirction();
		}
		return true;
	}

	public bool Script_EnterXiuXian(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (funcParams.GetToken(0, ref tok))
		{
			npcController = WorldManager.Instance.GetNpc((int)tok.number);
		}
		if (npcController != null && npcController.m_NpcXiuXianAnimComponent != null)
		{
			npcController.m_NpcXiuXianAnimComponent.EnterXiuXian();
		}
		return true;
	}

	public bool Script_ExitXiuXian(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (funcParams.GetToken(0, ref tok))
		{
			npcController = WorldManager.Instance.GetNpc((int)tok.number);
		}
		if (npcController != null && npcController.m_NpcXiuXianAnimComponent != null)
		{
			npcController.m_NpcXiuXianAnimComponent.ExitXiuXian();
		}
		return true;
	}

	public bool Script_EnterHJHBattle(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_EnterBattle(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_SetGangPowerAddPct(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (WorldManager.Instance.m_PlayerEntity == null)
		{
			return false;
		}
		WorldManager.Instance.m_PlayerEntity.gangPowerAddPct = (int)tok.number;
		return true;
	}

	public bool Script_FullRoleState(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		long num = 0L;
		if (!funcParams.GetToken(0, ref tok))
		{
			UnitController unitController = component.entity.m_Controller as UnitController;
			if (unitController == null)
			{
				return false;
			}
			if (unitController.m_Entity == null)
			{
				return false;
			}
			num = unitController.m_Entity.guid;
		}
		else
		{
			num = (int)tok.number;
		}
		if (!(WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity) || npcEntity.m_UnitController == null)
		{
			return false;
		}
		npcEntity.m_AttriManager.SetAttriField(AttriType.FieldHp, npcEntity.m_AttriManager.GetAttriResult(AttriType.HpMax));
		npcEntity.m_AttriManager.SetAttriField(AttriType.FieldMp, npcEntity.m_AttriManager.GetAttriResult(AttriType.MpMax));
		Tools.PlayEffect(num, "sfx_tongyong_shengji|self|true");
		return true;
	}

	public bool Script_StopMove(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return false;
		}
		if (unitController.m_Entity == null)
		{
			return false;
		}
		unitController.m_MoveComponent.StopFindWay(playAnim: false);
		unitController.m_MoveComponent.StopMoveRotate(playAnim: false);
		return true;
	}

	public bool Script_StopFindWay(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			unitController = WorldManager.Instance.GetUnit((int)tok.number);
		}
		if (unitController == null)
		{
			return false;
		}
		if (unitController.m_Entity == null)
		{
			return false;
		}
		unitController.m_MoveComponent?.StopFindWay();
		return true;
	}

	public bool Script_QuestConditionAdd(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		return true;
	}

	public bool Script_StartWave(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		WaveController waveController = CameraController.Instance.gameObject.GetComponent<WaveController>();
		if (waveController == null)
		{
			waveController = CameraController.Instance.gameObject.AddComponent<WaveController>();
			waveController.m_duration = tok.number / 1000f;
		}
		waveController.enabled = true;
		return true;
	}

	public bool Script_CreateCustomGang(AutomatScript component, CallFunc funcParams)
	{
		GangName gangName = MainUILayer.Instance.PushForm("GangName") as GangName;
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok) && (int)tok.number == 1 && gangName != null)
		{
			gangName.SetNewCustomGang();
		}
		return true;
	}

	public bool Script_IsMenPaiShengWangMoreThan(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (GangMgr.Instance.m_MenPaiShengWang >= (int)tok.number)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_IsCustomMenPaiManagerEnough(AutomatScript component, CallFunc funcParams)
	{
		if (GangMgr.Instance.m_MenPaiManagerNpc.Count >= 6)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.nomenpaimgr);
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_AddHouseManager(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		GangMgr.Instance.AddHouseManager((int)tok.number);
		return true;
	}

	public bool Script_RemoveHouseManager(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		GangMgr.Instance.RemoveHouseManager((int)tok.number);
		return true;
	}

	public bool Script_HasMenPaiManager(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int npcid = (int)tok.number;
		if (GangMgr.Instance.HasMenPaiManager(npcid))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_RemoveNpcEquip(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		int npcId = (int)tok.number;
		int partId = (int)tok2.number;
		WorldManager.Instance.RemoveNpcEquip(npcId, partId);
		return true;
	}

	public bool Script_AddNpcEquip(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		int npcId = (int)tok.number;
		int itemId = (int)tok2.number;
		WorldManager.Instance.AddNpcEquip(npcId, itemId);
		return true;
	}

	public bool Script_AddMenPaiManager(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		GangMgr.Instance.AddMenPaiManager((int)tok.number);
		return true;
	}

	public bool Script_AddMenPaiShengWang(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		GangMgr.Instance.AddMenPaiShengWang((int)tok.number);
		return true;
	}

	public bool Script_RemoveMenPaiManager(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		GangMgr.Instance.RemoveMenPaiManager((int)tok.number);
		return true;
	}

	public bool Script_MoveToPosition(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2) || !funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (funcParams.GetToken(3, ref tok4) && funcParams.GetToken(4, ref tok5))
		{
			if (WorldManager.Instance.HasEntity((int)tok4.number))
			{
				int num = (int)tok4.number;
				UnitEntity unitEntity = WorldManager.Instance.FindEntityInDir(num);
				if (unitEntity != null)
				{
					unitEntity.savePos = new Vector3(tok.number, tok2.number, tok3.number);
					unitEntity.saveMapid = (int)tok5.number;
					if (unitEntity.saveMapid != WorldManager.Instance.m_CurMapinfo.id)
					{
						WorldManager.Instance.RemoveObject(num);
					}
				}
				UnitController unit = WorldManager.Instance.GetUnit((int)tok4.number);
				if (unit != null)
				{
					unit.SetPosition(new Vector3(tok.number, tok2.number, tok3.number));
				}
			}
		}
		else
		{
			UnitController unitController = component.entity.m_Controller as UnitController;
			if (unitController != null)
			{
				unitController.AutoFindWay(new Vector3(tok.number, tok2.number, tok3.number), 0.1f, 2.5f);
			}
		}
		return true;
	}

	public bool Script_IsMainViewShow(AutomatScript component, CallFunc funcParams)
	{
		if (MainUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_MAINVIEW) as MainView != null)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsTopmostFormByName(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok) && MainUILayer.Instance.IsTopmostFormByName(tok.str))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsCreateGangComplete(AutomatScript component, CallFunc funcParams)
	{
		if (GangName.m_CreateComplete)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_IsLoadSceneComplete(AutomatScript component, CallFunc funcParams)
	{
		if (WorldManager.Instance.m_bLoadingScene)
		{
			component.PushNumber(0);
		}
		else
		{
			component.PushNumber(1);
		}
		return true;
	}

	public bool Script_IsLoadComplete(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return false;
		}
		if (npcController.m_LoadBodyComplete)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsSceneLoadComplete(AutomatScript component, CallFunc funcParams)
	{
		if (!MySceneManager.Instance.IsLoading())
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsInControlBuff(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		NpcController npcController = WorldManager.Instance.GetUnit(num) as NpcController;
		if (npcController != null && npcController.IsInControlBuff())
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsHurtRecover(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		NpcController npcController = WorldManager.Instance.GetUnit(num) as NpcController;
		if (npcController != null && npcController.m_bHurtRecover)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsNpcLoadBodyComplete(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		NpcController npcController = WorldManager.Instance.GetUnit(num) as NpcController;
		if (npcController != null && npcController.m_LoadBodyComplete)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_FindPathPoint(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			float number = tok.number;
			Vector3 center = npcController.transform.position;
			if (funcParams.GetToken(1, ref tok2) && (int)tok2.number == 1)
			{
				center = new Vector3(npcController.m_NpcEntity.m_NpcPrototype.x, npcController.m_NpcEntity.m_NpcPrototype.y, npcController.m_NpcEntity.m_NpcPrototype.z);
			}
			npcController.m_MoveComponent.AutoFindWay(number / 3f, number, center, STATE_ID.ACTION_STATE_WALK);
		}
		return true;
	}

	public bool Script_FindPathPoint2(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		float number = tok.number;
		Vector3 position = npcController.transform.position;
		npcController.m_MoveComponent.FindPathPoint2(2f, number, position);
		return true;
	}

	public bool Script_FindPathPoint2Count(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return false;
		}
		int findPathPoint2Count = npcController.m_MoveComponent.m_FindPathPoint2Count;
		component.PushNumber(findPathPoint2Count);
		return true;
	}

	public bool Script_FindPathPoint2Success(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return false;
		}
		if (npcController.m_MoveComponent.m_HasPathPoint)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_FindPathPointStart(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		float number = tok.number;
		_ = tok2.number;
		float number2 = tok3.number;
		if (npcController.m_MoveComponent.m_HasPathPoint)
		{
			Vector3 pathPoint = npcController.m_MoveComponent.m_PathPoint;
			STATE_ID state = STATE_ID.ACTION_STATE_WALK;
			if (number >= number2)
			{
				state = STATE_ID.ACTION_STATE_RUN;
			}
			npcController.AutoFindWay(pathPoint, 0.1f, number, null, state);
			return true;
		}
		return true;
	}

	public bool Script_FindWayToDbPos(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		float number = tok.number;
		_ = tok2.number;
		float number2 = tok3.number;
		Vector3 des = new Vector3(npcController.m_NpcEntity.m_NpcPrototype.x, npcController.m_NpcEntity.m_NpcPrototype.y, npcController.m_NpcEntity.m_NpcPrototype.z);
		STATE_ID state = STATE_ID.ACTION_STATE_WALK;
		if (number >= number2)
		{
			state = STATE_ID.ACTION_STATE_RUN;
		}
		npcController.AutoFindWay(des, 0.1f, number, null, state);
		return true;
	}

	public bool Script_GetRandomMoveTargetNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		int subtype = 0;
		if (funcParams.GetToken(0, ref tok))
		{
			subtype = (int)tok.number;
		}
		NpcController unitByType = WorldManager.Instance.GetUnitByType(7, subtype, component.entity.guid);
		if (unitByType == null)
		{
			return true;
		}
		if (component.entity is NpcEntity)
		{
			(component.entity as NpcEntity).targetOfRandomNpc = unitByType.guid;
		}
		return true;
	}

	public bool Script_HasFindMoveTargetNpc(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity is NpcEntity)
		{
			if ((component.entity as NpcEntity).targetOfRandomNpc <= 0)
			{
				component.PushNumber(0);
				return true;
			}
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_MoveToRandomTargetNpc(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null || (component.entity as NpcEntity).targetOfRandomNpc <= 0)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			_ = tok.number;
			if (funcParams.GetToken(1, ref tok2))
			{
				_ = tok2.number;
			}
			NpcEntity npcEntity = component.entity as NpcEntity;
			if (WorldManager.Instance.GetUnit(npcEntity.targetOfRandomNpc) == null)
			{
				return true;
			}
			List<Vector3> pathPiontPos = Singleton<FloydManager>.Instance.GetPathPiontPos(npcEntity.m_Controller.Position, WorldManager.Instance.GetUnit(npcEntity.targetOfRandomNpc));
			(npcEntity.m_Controller as NpcController).MoveAlongPoint(pathPiontPos);
		}
		return true;
	}

	public bool Script_HasRandomNpcBubbleCompleted(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity == null)
		{
			component.PushNumber(0);
			return false;
		}
		int val = (Singleton<NpcBubbleChatRegulator>.Instance.BubbleView.HasRandomNpcTalkCompleted(component.entity.guid) ? 1 : 0);
		component.PushNumber(val);
		return true;
	}

	public bool Script_HasRandomNpcBubbleStarted(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity == null)
		{
			component.PushNumber(0);
			return false;
		}
		int val = ((!Singleton<NpcBubbleChatRegulator>.Instance.BubbleView.HasRandomNpcTalkCompleted(component.entity.guid)) ? 1 : 0);
		component.PushNumber(val);
		return true;
	}

	public bool Script_CloseRandomNpcBubble(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity == null)
		{
			return false;
		}
		Singleton<NpcBubbleChatRegulator>.Instance.BubbleView.AddToRemoveList(component.entity.guid);
		return true;
	}

	public bool Script_GetRandomMoveTargetVirtualEvent(AutomatScript component, CallFunc funcParams)
	{
		if (!(component.entity is NpcEntity npcEntity))
		{
			return false;
		}
		List<VirtualEvent> npcVirtualEvents = Singleton<VirtualEventManager>.Instance.GetNpcVirtualEvents(npcEntity.guid);
		List<VirtualEvent> list = new List<VirtualEvent>();
		foreach (VirtualEvent item in npcVirtualEvents)
		{
			if (item.Prototype.finishCondition != null)
			{
				AnswerViewNew.ExtraConditonType conditionType = item.Prototype.finishCondition[0].answerValue[0].conditionType;
				if (conditionType == AnswerViewNew.ExtraConditonType.ECT_EntrustChuanhua || conditionType == AnswerViewNew.ExtraConditonType.ECT_EntrustCanFiniseEntrustKeys)
				{
					list.Add(item);
				}
			}
		}
		if (list.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			npcEntity.targetOfRandomVirtualEvent = list[index];
		}
		return true;
	}

	public bool Script_HasFindMoveTargetVirtualEvent(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity is NpcEntity)
		{
			if ((component.entity as NpcEntity).targetOfRandomVirtualEvent == null)
			{
				component.PushNumber(0);
				return true;
			}
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_MoveToRandomTargetVirtualEvent(AutomatScript component, CallFunc funcParams)
	{
		NpcEntity npcEntity = component.entity as NpcEntity;
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null || npcEntity.targetOfRandomVirtualEvent == null)
		{
			return false;
		}
		if (npcEntity.targetOfRandomVirtualEvent.Prototype.finishCondition == null)
		{
			return false;
		}
		AnswerCondition answerCondition = npcEntity.targetOfRandomVirtualEvent.Prototype.finishCondition[0].answerValue[0];
		switch (answerCondition.conditionType)
		{
		case AnswerViewNew.ExtraConditonType.ECT_EntrustChuanhua:
		{
			List<NpcController> list = new List<NpcController>();
			foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
			{
				NpcController npcController2 = item.Value as NpcController;
				if (!(npcController2 == null) && npcController2.m_Entity != null && npcController2.m_NpcEntity.m_NpcPrototype != null && npcController2.m_NpcEntity.m_NpcPrototype.aiScript == 0)
				{
					NpcPrototype.NPC_TYPE npcType = npcController2.m_NpcEntity.m_NpcPrototype.NpcType;
					if ((uint)npcType <= 1u && npcController2.m_NpcEntity.m_NpcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_NPC)
					{
						list.Add(npcController2);
					}
				}
			}
			if (list.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, list.Count);
				npcEntity.targetOfRandomNpc = list[index].m_Entity.guid;
				NpcController npc = WorldManager.Instance.GetNpc(list[index].m_Entity.guid);
				if (npc != null)
				{
					List<Vector3> pathPiontPos2 = Singleton<FloydManager>.Instance.GetPathPiontPos(npcController.transform.position, npc);
					npcController.MoveAlongPoint(pathPiontPos2);
				}
			}
			else
			{
				npcEntity.targetOfRandomVirtualEvent = null;
			}
			break;
		}
		case AnswerViewNew.ExtraConditonType.ECT_EntrustCanFiniseEntrustKeys:
		{
			string[] array = answerCondition.str1.Split('-');
			Vector3 endPos = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
			List<Vector3> pathPiontPos = Singleton<FloydManager>.Instance.GetPathPiontPos(npcController.transform.position, endPos);
			npcController.MoveAlongPoint(pathPiontPos);
			break;
		}
		}
		return true;
	}

	public bool Script_IsRandomTargetVirtualEventChuanHua(AutomatScript component, CallFunc funcParams)
	{
		NpcEntity npcEntity = component.entity as NpcEntity;
		if (component.entity.m_Controller as NpcController != null && npcEntity.targetOfRandomVirtualEvent != null && npcEntity.targetOfRandomVirtualEvent.Prototype != null && npcEntity.targetOfRandomVirtualEvent.Prototype.finishCondition != null && npcEntity.targetOfRandomVirtualEvent.Prototype.finishCondition.Length != 0 && npcEntity.targetOfRandomVirtualEvent.Prototype.finishCondition[0].answerValue[0].conditionType == AnswerViewNew.ExtraConditonType.ECT_EntrustChuanhua)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_PopDialogRandomTargetVirtualEventChuanHua(AutomatScript component, CallFunc funcParams)
	{
		NpcEntity npcEntity = component.entity as NpcEntity;
		if (component.entity.m_Controller as NpcController != null && npcEntity.targetOfRandomVirtualEvent != null && npcEntity.targetOfRandomVirtualEvent.Prototype != null && npcEntity.targetOfRandomVirtualEvent.Prototype.finishCondition != null)
		{
			AnswerCondition answerCondition = npcEntity.targetOfRandomVirtualEvent.Prototype.finishCondition[0].answerValue[0];
			if (answerCondition.conditionType == AnswerViewNew.ExtraConditonType.ECT_EntrustChuanhua)
			{
				_ = answerCondition.conditionValue1;
				int conditionValue = answerCondition.conditionValue2;
				long targetOfRandomNpc = npcEntity.targetOfRandomNpc;
				if (WorldManager.Instance.GetUnit(targetOfRandomNpc) as NpcController == null)
				{
					return false;
				}
				Singleton<NpcBubbleChatRegulator>.Instance.AddRandomNpcBubbleDialogue(npcEntity.guid, conditionValue, RandomTalk.RANDOMTALKTYPE.RT_RANDOM_BUBBLEACTION);
			}
		}
		return true;
	}

	public bool Script_MoveCompletedBubbleAction(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		int popid = (NpcInteract.mTemplateListMerchant.ContainsKey(npcEntity.targetOfRandomNpc) ? NpcInteract.GetInfoById(NpcInteract.mTemplateListMerchant[npcEntity.targetOfRandomNpc]).param0 : 0);
		UnitController unit = WorldManager.Instance.GetUnit(npcEntity.targetOfRandomNpc);
		if (unit != null)
		{
			npcController.LookAtTarget(unit);
		}
		Singleton<NpcBubbleChatRegulator>.Instance.AddRandomNpcBubbleDialogue(npcEntity.guid, popid, RandomTalk.RANDOMTALKTYPE.RT_RANDOM_BUBBLEACTION);
		return true;
	}

	private bool Script_ChuanWenOpenZMD(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		callfunc.GetToken(0, ref tok);
		return true;
	}

	private bool Script_SetEntityToPlayerBack(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (callfunc.GetToken(0, ref tok) && WorldManager.Instance.GetEntity((int)tok.number) is NpcEntity npcEntity)
		{
			MapAreaEvent.SetNpcEntityPosOnPlayerBack(npcEntity);
		}
		return true;
	}

	public bool Script_IsFindSucess(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return false;
		}
		if (npcController.m_MoveComponent.ispathfinding)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsPathFinding(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return false;
		}
		if (npcController.m_MoveComponent.ispathfinding)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_RemoveSelf(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = (component.entity.m_Controller as UnitController) as NpcController;
		if (npcController == null)
		{
			return false;
		}
		WorldManager.Instance.RemoveObject(npcController.m_Entity.guid);
		return true;
	}

	public bool Script_SetScriptNotFunction(AutomatScript component, CallFunc funcParams)
	{
		component.m_ScriptType = AutomatScript.ScriptType.ST_NONE;
		return true;
	}

	public bool Script_AutoFindPathSureSpawnPoint(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = (component.entity.m_Controller as UnitController) as NpcController;
		if (npcController == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string[] array = tok.str.Split('|');
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < array.Length; i++)
		{
			born_points infoById = born_points.GetInfoById(int.Parse(array[i]));
			Vector3 item = new Vector3(infoById.x, infoById.y, infoById.z);
			list.Add(item);
		}
		int index = UnityEngine.Random.Range(0, list.Count);
		Vector3 des = new Vector3(list[index].x, list[index].y, list[index].z);
		npcController.AutoFindWay(des, 0.1f, npcController.GetSpeed());
		return true;
	}

	public bool Script_IsNpcLoadComplete(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		bool flag = true;
		if (funcParams.GetToken(0, ref tok))
		{
			string[] array = tok.str.Split('|');
			List<int> list = new List<int>();
			for (int i = 0; i < array.Length; i++)
			{
				int result3;
				if (array[i].Contains("-"))
				{
					string[] array2 = array[i].Split('-');
					if (array2.Length == 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
					{
						for (int j = result; j <= result2; j++)
						{
							list.Add(j);
						}
					}
				}
				else if (int.TryParse(array[i], out result3))
				{
					list.Add(result3);
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				UnitController unit = WorldManager.Instance.GetUnit(list[k]);
				if (unit == null)
				{
					flag = false;
					break;
				}
				if (!unit.m_MeshComponent.IsLoadComplete() || unit.m_MeshComponent.m_LoadBodyMeshCount > 0)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				component.PushNumber(1);
			}
			else
			{
				component.PushNumber(0);
			}
			return true;
		}
		if (component.entity != null && component.entity.m_Controller != null)
		{
			if (component.entity.m_Controller.m_MeshComponent.IsLoadComplete())
			{
				if (component.entity.m_Controller is NpcController)
				{
					if (((NpcController)component.entity.m_Controller).m_LoadBodyComplete)
					{
						component.PushNumber(1);
						return true;
					}
					component.PushNumber(0);
					return true;
				}
				component.PushNumber(1);
				return true;
			}
			component.PushNumber(0);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_SetNpcDeadCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			int[] array = Tools.SplitToIntArray(scriptParam, '|');
			foreach (int num in array)
			{
				WorldManager.Instance.RemoveEntity(num);
			}
			return true;
		}
		}
	}

	public bool Script_SetNpcDead(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			string[] array = tok.str.Split('|');
			List<int> list = new List<int>();
			for (int i = 0; i < array.Length; i++)
			{
				int result3;
				if (array[i].Contains("-"))
				{
					string[] array2 = array[i].Split('-');
					if (array2.Length == 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
					{
						for (int j = result; j <= result2; j++)
						{
							list.Add(j);
						}
					}
				}
				else if (int.TryParse(array[i], out result3))
				{
					list.Add(result3);
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				WorldManager.Instance.RemoveEntity(list[k]);
			}
		}
		else if (component.entity != null)
		{
			WorldManager.Instance.RemoveEntity(component.entity.guid);
		}
		return true;
	}

	public bool Script_SetNpcDeadWithCurNpc(AutomatScript component, CallFunc funcParams)
	{
		new AutomatToken(AutomatToken.Token.INVALID);
		if (component.scriptNpcId != 0L)
		{
			WorldManager.Instance.RemoveEntity(component.scriptNpcId);
		}
		else if (component.entity != null)
		{
			WorldManager.Instance.RemoveEntity(component.entity.guid);
		}
		return true;
	}

	public bool Script_PopPushBoxView(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		PushBoxView pushBoxView = MainUILayer.Instance.PushForm("PushBoxView") as PushBoxView;
		if (pushBoxView == null)
		{
			return false;
		}
		pushBoxView.StartGame((int)tok.number);
		return true;
	}

	public bool Script_IsPushBoxOver(AutomatScript component, CallFunc funcParams)
	{
		if (PushBoxView.m_game.gameStatus != GamePushBox.GameStatus.PLAYING)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsPushBoxWin(AutomatScript component, CallFunc funcParams)
	{
		if (PushBoxView.m_game.gameStatus == GamePushBox.GameStatus.WIN)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_ExecuteScript(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			long id = tok.Integer;
			DataMgr.ConditionMakeInt64(component.ModId, ref id, ClientScriptsDef.IsModReserve);
			AutomatScriptManager.Instance.ExeScript(id, null, AutomatScript.ScriptType.ST_NONE);
		}
		return true;
	}

	public bool Script_RunScript(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			long id = tok.Integer;
			DataMgr.ConditionMakeInt64(component.ModId, ref id, ClientScriptsDef.IsModReserve);
			AutomatScript automatScript = AutomatScriptManager.Instance.ExeScript(id, unitController.m_Entity, AutomatScript.ScriptType.ST_SUB_SCRIPT);
			if (automatScript != null)
			{
				automatScript.m_pParentScript = component;
			}
		}
		return true;
	}

	public bool Script_RunScriptCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				if (array2.Length >= 1)
				{
					long id = int.Parse(array2[0]);
					DataMgr.ConditionMakeInt64(component.ModId, ref id, ClientScriptsDef.IsModReserve);
					AutomatScript automatScript = AutomatScriptManager.Instance.ExeScript(id, unitController.m_Entity, AutomatScript.ScriptType.ST_SUB_SCRIPT);
					if (automatScript != null)
					{
						automatScript.m_pParentScript = component;
					}
				}
			}
			return true;
		}
		}
	}

	public bool Script_RunScriptDialogCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.DialogList == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		string scriptParam = component.DialogList.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				if (array2.Length >= 1)
				{
					long id = int.Parse(array2[0]);
					DataMgr.ConditionMakeInt64(component.ModId, ref id, ClientScriptsDef.IsModReserve);
					AutomatScript automatScript = AutomatScriptManager.Instance.ExeScript(id, unitController.m_Entity, AutomatScript.ScriptType.ST_SUB_SCRIPT);
					if (automatScript != null)
					{
						automatScript.m_pParentScript = component;
					}
				}
			}
			return true;
		}
		}
	}

	public bool Script_PauseScript(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			uint id = (uint)tok.number;
			AutomatScript script = AutomatScriptManager.Instance.GetScript(id, unitController.m_Entity);
			if (script != null)
			{
				script.m_bUpdateable = false;
			}
		}
		return true;
	}

	public bool Script_PauseScriptCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				if (array2.Length >= 1)
				{
					uint id = (uint)int.Parse(array2[0]);
					AutomatScript script = AutomatScriptManager.Instance.GetScript(id, unitController.m_Entity);
					if (script != null)
					{
						script.m_bUpdateable = false;
					}
				}
			}
			return true;
		}
		}
	}

	public bool Script_PauseFightScript(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (unitController.m_AutomatFightScript != null)
		{
			unitController.m_AutomatFightScript.m_bUpdateable = false;
		}
		return true;
	}

	public bool Script_ResumeFightScript(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (unitController.m_AutomatFightScript != null)
		{
			unitController.m_AutomatFightScript.m_bUpdateable = true;
		}
		return true;
	}

	public bool Script_ResumeScript(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			uint id = (uint)tok.number;
			AutomatScript script = AutomatScriptManager.Instance.GetScript(id, unitController.m_Entity);
			if (script != null)
			{
				script.m_bUpdateable = true;
			}
		}
		return true;
	}

	public bool Script_ResumeScriptCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				if (array2.Length >= 1)
				{
					uint id = (uint)int.Parse(array2[0]);
					AutomatScript script = AutomatScriptManager.Instance.GetScript(id, unitController.m_Entity);
					if (script != null)
					{
						script.m_bUpdateable = true;
					}
				}
			}
			return true;
		}
		}
	}

	public bool Script_JumpScript(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok) && funcParams.GetToken(1, ref tok2))
		{
			uint id = (uint)tok.number;
			AutomatScriptManager.Instance.GetScript(id, unitController.m_Entity)?.JumpState(tok2.str);
		}
		return true;
	}

	public bool Script_JumpScriptCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				if (array2.Length >= 1)
				{
					uint id = (uint)int.Parse(array2[0]);
					AutomatScriptManager.Instance.GetScript(id, unitController.m_Entity)?.JumpState("Entry");
				}
			}
			return true;
		}
		}
	}

	public bool Script_ForceRemoveScript(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			uint id = (uint)tok.number;
			AutomatScriptManager.Instance.RemoveScript(id, unitController.m_Entity);
		}
		return true;
	}

	public bool Script_IsRunScript(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		if (AutomatScriptManager.Instance.IsExeScript(num, unitController.m_Entity))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_PlayCeshidemo(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_Exit(AutomatScript component, CallFunc funcParams)
	{
		component.Exit = true;
		return true;
	}

	public bool Script_Pause(AutomatScript component, CallFunc funcParams)
	{
		component.m_bUpdateable = false;
		return true;
	}

	public bool Script_RunCinematic(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok) && CinematicManager.Instance != null)
		{
			CinematicManager.Instance.PlayerCinematic(tok.str);
		}
		return true;
	}

	public bool Script_RunCinematic2(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok) && CinematicManager.Instance != null)
		{
			CinematicManager.Instance.PlayerCinematic(tok.str, newCine: true);
		}
		return true;
	}

	public bool Script_CreateDynamicNpcandWalk(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_CreateDynamicNpcInCircle(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok6 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		if (!funcParams.GetToken(4, ref tok5))
		{
			return false;
		}
		if (!funcParams.GetToken(5, ref tok6))
		{
			return false;
		}
		int num = (int)tok6.number;
		Vector3 vector = new Vector3(tok.number, tok2.number, tok3.number);
		float number = tok4.number;
		int num2 = (int)tok5.number;
		for (int i = 0; i < num2; i++)
		{
			float f = 360f / (float)num2 * (float)i;
			float x = Mathf.Cos(f);
			float z = Mathf.Sin(f);
			Vector3 vector2 = new Vector3(x, 0f, z);
			Vector3 position = vector + vector2 * number;
			GameObject gameObject = WorldManager.Instance.CreateNPCById(NpcPrototype.GetGuid(), num);
			gameObject.transform.position = position;
			Vector3 eulerAngles = gameObject.transform.transform.rotation.eulerAngles;
			eulerAngles.y = (int)tok6.number;
			gameObject.transform.rotation = Quaternion.LookRotation(-vector2);
		}
		return true;
	}

	public bool Script_DeleteCubeCollider(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		GameObject gameObject = GameObject.Find("cubeCollider" + tok.str);
		if (gameObject != null)
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
		return true;
	}

	public bool Script_PauseTriggerUpdate(AutomatScript component, CallFunc funcParams)
	{
		AreaTriggerObject.pauseTriggerUpdate = true;
		return true;
	}

	public bool Script_ResumeTriggerUpdate(AutomatScript component, CallFunc funcParams)
	{
		AreaTriggerObject.pauseTriggerUpdate = false;
		return true;
	}

	public bool Script_CreateCubeCollider(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		string name = "cubeCollider" + tok.str;
		float number = tok2.number;
		GameObject gameObject = new GameObject(name);
		gameObject.transform.position = PlayerController.Instance.transform.position;
		GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Quad);
		gameObject2.transform.parent = gameObject.transform;
		gameObject2.transform.localPosition = new Vector3(0f, 0f, number / 2f);
		gameObject2.transform.localScale = new Vector3(number, number, number);
		gameObject2.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		GameObject gameObject3 = GameObject.CreatePrimitive(PrimitiveType.Quad);
		gameObject3.transform.parent = gameObject.transform;
		gameObject3.transform.localPosition = new Vector3(number / 2f, 0f, 0f);
		gameObject3.transform.localScale = new Vector3(number, number, number);
		gameObject3.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
		GameObject gameObject4 = GameObject.CreatePrimitive(PrimitiveType.Quad);
		gameObject4.transform.parent = gameObject.transform;
		gameObject4.transform.localPosition = new Vector3(0f, 0f, (0f - number) / 2f);
		gameObject4.transform.localScale = new Vector3(number, number, number);
		gameObject4.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
		GameObject gameObject5 = GameObject.CreatePrimitive(PrimitiveType.Quad);
		gameObject5.transform.parent = gameObject.transform;
		gameObject5.transform.localPosition = new Vector3((0f - number) / 2f, 0f, 0f);
		gameObject5.transform.localScale = new Vector3(number, number, number);
		gameObject5.transform.localRotation = Quaternion.Euler(0f, 270f, 0f);
		Tools.SetLayer(gameObject, LayerManager.layerZhanDouWall);
		MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
		return true;
	}

	public bool Script_CreateDynamicNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok6 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2) || !funcParams.GetToken(2, ref tok3) || !funcParams.GetToken(3, ref tok4) || !funcParams.GetToken(4, ref tok5))
		{
			return false;
		}
		UnitController unit = WorldManager.Instance.GetUnit((int)tok.number);
		GameObject gameObject = WorldManager.Instance.CreateNPCById(NpcPrototype.GetGuid(), (int)tok2.number);
		gameObject.transform.position = new Vector3(tok3.number, tok4.number, tok5.number);
		if (unit != null)
		{
			gameObject.transform.position += unit.transform.position;
		}
		if (funcParams.GetToken(5, ref tok6))
		{
			Vector3 eulerAngles = gameObject.transform.transform.rotation.eulerAngles;
			eulerAngles.y = (int)tok6.number;
			gameObject.transform.rotation = Quaternion.Euler(eulerAngles);
		}
		return true;
	}

	public bool Script_IsEndCinematic(AutomatScript component, CallFunc funcParams)
	{
		if (CinematicManager.Instance != null)
		{
			component.PushNumber((!CinematicManager.Instance.IsPlayingCinematic()) ? 1 : 0);
		}
		return true;
	}

	public bool Script_StartColorBack(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_PlayBorn(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_PlayDie(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_CreatureScriptEnd(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_Dialog(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		funcParams.GetToken(1, ref tok2);
		return true;
	}

	public bool Script_IsEndDialog(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_ActiveGameObjectInRoot(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		string str = tok.str;
		bool active = tok2.number != 0f;
		GameObject[] rootGameObjects = SceneManager.GetSceneByName(MoveComponent.USECUSTOMNAVMESH ? "art_6_world_NoNavMesh" : "art_6_world").GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			if (rootGameObjects[i].name == str)
			{
				rootGameObjects[i].SetActive(active);
			}
		}
		return true;
	}

	public bool Script_ActiveGameObject(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		string str = tok.str;
		bool active = tok2.number != 0f;
		GameObject gameObject = GameObject.Find(str);
		if (gameObject != null)
		{
			gameObject.SetActive(active);
		}
		return true;
	}

	public bool Script_WaitForSeconds(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			component.timerCount = Time.realtimeSinceStartup + tok.number;
		}
		return true;
	}

	public bool Script_IsTimeCountEnd(AutomatScript component, CallFunc funcParams)
	{
		component.PushNumber((component.timerCount < Time.realtimeSinceStartup) ? 1 : 0);
		return true;
	}

	public bool Script_RunTutorial(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_IsEndTutorial(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_MoveToHelpPoint(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_IsArriveHelpPoint(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_ShowSpellCell(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_IsOpenSwitchEnemy(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_IsShowSpellCellEnd(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_HasQustById(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		PlayerQuest quest = WorldManager.Instance.m_PlayerEntity.m_Quest;
		if (quest == null)
		{
			return false;
		}
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (quest.IsQuestDoing((int)tok.number))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_PopRandomDialog(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return false;
		}
		int minInclusive = CombineNum((int)tok.number, (int)tok2.number);
		int num = CombineNum((int)tok3.number, (int)tok4.number);
		int num2 = UnityEngine.Random.Range(minInclusive, num + 1);
		(MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView).ShowTargetNpcTalk(num2, npcController.m_NpcEntity);
		return true;
	}

	public bool Script_SetNpcTargetItemFlag(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return false;
		}
		return true;
	}

	public bool Script_AcceptNpcTargetItem(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return false;
		}
		return true;
	}

	public bool Script_GetKillRandomNpcTime(AutomatScript component, CallFunc funcParams)
	{
		component.PushNumber(WorldManager.Instance.m_PlayerEntity.killRandNpcTime);
		return true;
	}

	public bool Script_GetFightRandomNpcTime(AutomatScript component, CallFunc funcParams)
	{
		component.PushNumber(WorldManager.Instance.m_PlayerEntity.fightRandNpcTime);
		return true;
	}

	public bool Script_IsPlayerHasNpcTargetItem(AutomatScript component, CallFunc funcParams)
	{
		_ = component.entity.m_Controller as NpcController != null;
		component.PushNumber(0);
		return true;
	}

	public bool Script_CopyNpcData(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_PopDialogCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		if (string.IsNullOrWhiteSpace(scriptParam) || scriptParam == "" || scriptParam == "0")
		{
			return true;
		}
		int[] array = Tools.SplitToIntArray(scriptParam, '|');
		long id = array[0];
		DataMgr.ConditionMakeInt64(component.ModId, ref id, Dialoguelist.IsModReserve);
		Dialoguelist value = null;
		Dialoguelist.mTemplateList.TryGetValue(id, out value);
		if (value != null)
		{
			if (value.chattype == 4)
			{
				UnitController unitController = component.entity.m_Controller as UnitController;
				if (unitController == null || !unitController.gameObject.activeSelf || !unitController.m_MeshComponent.IsLoadComplete())
				{
					return false;
				}
				UnitIcon2DView unitIcon2DView = FormManager.Instance.GetForm(FormType.FORM_TYPE_UNITICON2D) as UnitIcon2DView;
				if (unitIcon2DView == null)
				{
					return false;
				}
				unitIcon2DView.OnShowTalkPaoPao(unitController.m_Entity.guid, value);
			}
			else
			{
				if (MainUILayer.Instance.IsTopmostFormType(FormType.FORM_TYPE_ANSWER_NEW))
				{
					MainUILayer.Instance.PopForm();
				}
				NpcChatView npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
				if (component.entity != null && component.entity is NpcEntity && array.Length == 2 && array[1] == 1)
				{
					npcChatView.SetNpcIdUseName(component.entity.guid, useNpcName: true);
				}
				npcChatView.ShowNpcTalk(id, 0L);
			}
			if (!WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(id))
			{
				WorldManager.Instance.m_PlayerEntity.m_SocialManager.AddPlayerAutoTalk(id);
			}
		}
		return true;
	}

	public bool Script_PopDialog(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		long id = tok.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, Dialoguelist.IsModReserve);
		Dialoguelist value = null;
		Dialoguelist.mTemplateList.TryGetValue(id, out value);
		if (value != null)
		{
			if (value.chattype == 4)
			{
				UnitController unitController = component.entity.m_Controller as UnitController;
				if (unitController == null || !unitController.gameObject.activeSelf || !unitController.m_MeshComponent.IsLoadComplete())
				{
					return false;
				}
				UnitIcon2DView unitIcon2DView = FormManager.Instance.GetForm(FormType.FORM_TYPE_UNITICON2D) as UnitIcon2DView;
				if (unitIcon2DView == null)
				{
					return false;
				}
				unitIcon2DView.OnShowTalkPaoPao(unitController.m_Entity.guid, value);
			}
			else
			{
				NpcChatView npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
				if (component.entity != null && component.entity is NpcEntity && funcParams.GetToken(1, ref tok2) && tok2.number == 1f)
				{
					npcChatView.SetNpcIdUseName(component.entity.guid, useNpcName: true);
				}
				npcChatView.ShowNpcTalk(id, 0L);
			}
			if (!WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(id))
			{
				WorldManager.Instance.m_PlayerEntity.m_SocialManager.AddPlayerAutoTalk(id);
			}
		}
		return true;
	}

	public bool Script_PopDialogPlotJieYi(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		new AutomatToken(AutomatToken.Token.INVALID);
		long id = tok.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, Dialoguelist.IsModReserve);
		Dialoguelist value = null;
		Dialoguelist.mTemplateList.TryGetValue(id, out value);
		if (value != null)
		{
			if (value.chattype == 4)
			{
				UnitController unitController = component.entity.m_Controller as UnitController;
				if (unitController == null || !unitController.gameObject.activeSelf || !unitController.m_MeshComponent.IsLoadComplete())
				{
					return false;
				}
				UnitIcon2DView unitIcon2DView = FormManager.Instance.GetForm(FormType.FORM_TYPE_UNITICON2D) as UnitIcon2DView;
				if (unitIcon2DView == null)
				{
					return false;
				}
				unitIcon2DView.OnShowTalkPaoPao(unitController.m_Entity.guid, value);
			}
			else
			{
				NpcChatView npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
				if (component.entity != null && component.entity is NpcEntity)
				{
					npcChatView.ShowNpcTalk(id, component.entity.guid);
				}
			}
			if (!WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(id))
			{
				WorldManager.Instance.m_PlayerEntity.m_SocialManager.AddPlayerAutoTalk(id);
			}
		}
		return true;
	}

	public bool Script_PopDialogByHugeNum(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		int num = CombineNum((int)tok.number, (int)tok2.number);
		Dialoguelist value = null;
		if (Dialoguelist.mTemplateList.TryGetValue(num, out value))
		{
			if (value.chattype == 4)
			{
				long cameratarget = value.cameratarget;
				UnitController unit = WorldManager.Instance.GetUnit(cameratarget);
				if (unit == null || !unit.gameObject.activeSelf || !unit.m_MeshComponent.IsLoadComplete())
				{
					return false;
				}
				if (FormManager.Instance.FindStack("UnitIcon2DView") as UnitIcon2DView == null)
				{
					return false;
				}
			}
			else
			{
				(MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView).ShowNpcTalk(num, 0L);
			}
		}
		return true;
	}

	public bool Script_PopPaopaoSelf(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_PopDialogByDefine(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		int num = 0;
		num = (funcParams.GetToken(4, ref tok5) ? CombineNum((int)tok4.number, (int)tok5.number) : ((int)tok4.number));
		Dialoguelist dialoguelist = new Dialoguelist();
		long num2 = (int)tok.number;
		if (num2 == 2)
		{
			num2 = component.entity.guid;
		}
		dialoguelist.id = Dialoguelist.virtualDialogueId++;
		dialoguelist.chattype = (byte)tok2.number;
		dialoguelist.chatsubtype = (Dialoguelist.ChatSubType)tok3.number;
		dialoguelist.chatlangid = num;
		dialoguelist.cameratarget = num2;
		if (WorldManager.Instance.IsPlayer(num2))
		{
			dialoguelist.nameid = 0L;
		}
		else if (WorldManager.Instance.m_PlayerEntity.heroineId == num2)
		{
			dialoguelist.nameid = 1L;
		}
		else
		{
			NpcPrototype infoById = NpcPrototype.GetInfoById(num2);
			if (infoById == null)
			{
				return false;
			}
			dialoguelist.nameid = infoById.nameId;
			NpcPrototypeBase npcBaseByGuid = NpcPrototypeBase.GetNpcBaseByGuid(num2);
			if (npcBaseByGuid != null)
			{
				dialoguelist.moduleId = npcBaseByGuid.modelid;
			}
		}
		if (dialoguelist.chattype == 4)
		{
			UnitController unitController = component.entity.m_Controller as UnitController;
			if (unitController == null || !unitController.gameObject.activeSelf || !unitController.m_MeshComponent.IsLoadComplete())
			{
				return false;
			}
			if (FormManager.Instance.FindStack("UnitIcon2DView") as UnitIcon2DView == null)
			{
				return false;
			}
		}
		else if (dialoguelist.chattype == 5)
		{
			UnitController unit = WorldManager.Instance.GetUnit(num2);
			if (unit == null || !unit.gameObject.activeSelf || !unit.m_MeshComponent.IsLoadComplete())
			{
				return false;
			}
			if (FormManager.Instance.FindStack("UnitIcon2DView") as UnitIcon2DView == null)
			{
				return false;
			}
		}
		else
		{
			(MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView).ShowNpcTalk(dialoguelist);
		}
		return true;
	}

	public bool Script_IsClosePaoPao(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_IsCloseMusicView(AutomatScript component, CallFunc funcParams)
	{
		if (MainUILayer.Instance.IsTopmostFormByName("MusicView"))
		{
			component.PushNumber(0);
		}
		else
		{
			component.PushNumber(1);
		}
		return true;
	}

	public bool Script_IsCloseShopView(AutomatScript component, CallFunc funcParams)
	{
		if (FormManager.Instance.GetForm(FormType.FORM_TYPE_SHOP_STORE_VIEW_NEW) != null)
		{
			component.PushNumber(0);
		}
		else
		{
			component.PushNumber(1);
		}
		return true;
	}

	public bool Script_IsCloseDialog(AutomatScript component, CallFunc funcParams)
	{
		if (MainUILayer.Instance.IsTopmostFormByName("NpcChatView"))
		{
			component.PushNumber(0);
		}
		else
		{
			component.PushNumber(1);
		}
		return true;
	}

	public bool Script_IsYesDialog(AutomatScript component, CallFunc funcParams)
	{
		if (NpcChatView.m_bClickYes)
		{
			component.PushNumber(1);
			NpcChatView npcChatView = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
			if (npcChatView != null)
			{
				npcChatView.OnClickClose();
			}
		}
		else
		{
			component.PushNumber(0);
		}
		return false;
	}

	public bool Script_StopPaoPao(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as UnitController != null)
		{
			MainUILayer.Instance.PushForm("UnitIcon2DView");
		}
		return true;
	}

	public bool Script_PopConditionDialog(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_Randoms(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		m_random[(int)tok.number] = UnityEngine.Random.Range(0, 10000);
		return false;
	}

	public bool Script_GetRandoms(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		component.PushNumber(m_random[(int)tok.number]);
		return false;
	}

	public bool Script_GetMenpaiHaogan(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		if (num < 0 || num >= 75)
		{
			component.PushNumber(0);
			return false;
		}
		int sectHaoganToPlayer = Singleton<SectSystem>.Instance.GetSectHaoganToPlayer(num);
		component.PushNumber(sectHaoganToPlayer);
		return true;
	}

	public bool Script_AddMenpaiHaogan(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		int num = (int)tok.number;
		switch (num)
		{
		default:
			component.PushNumber(0);
			return false;
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
		case 16:
		case 17:
		case 18:
		case 19:
		case 20:
		case 21:
		case 22:
		case 23:
		case 24:
		case 25:
		case 26:
		case 27:
		case 28:
		case 29:
		case 30:
		case 31:
		case 32:
		case 33:
		case 34:
		case 35:
		case 36:
		case 37:
		case 38:
		case 39:
		case 40:
		case 41:
		case 42:
		case 43:
		case 44:
		case 45:
		case 46:
		case 47:
		case 48:
		case 49:
		case 50:
		case 51:
		case 52:
		case 53:
		case 54:
		case 55:
		case 56:
		case 57:
		case 58:
		case 59:
		case 60:
		case 61:
		case 62:
		case 63:
		case 64:
		case 65:
		case 66:
		case 67:
		case 68:
		case 69:
		case 70:
		case 71:
		case 72:
		case 73:
		case 74:
			Singleton<MenPaiManager>.Instance.NpcAddMenPaiHaoGan(PlayerController.Instance.guid, num, tok2.numberInt);
			break;
		case 0:
			break;
		}
		return true;
	}

	public bool Script_AddUnitAttri(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		long id = tok.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		UnitEntity entity = WorldManager.Instance.GetEntity(id);
		NpcEntity npcEntity = entity as NpcEntity;
		if (entity == null)
		{
			return false;
		}
		int num = (int)tok2.number;
		int num2 = (int)tok3.number;
		switch ((AttriType)num)
		{
		case AttriType.FieldJingLi:
			npcEntity.m_UnitController.OnVigorChanged((int)tok3.number);
			break;
		case AttriType.Money:
			if (num2 < 0)
			{
				int attriResult = npcEntity.m_AttriManager.GetAttriResult(AttriType.Money);
				num2 = ((num2 + attriResult < 0) ? (-attriResult) : num2);
			}
			if (funcParams.GetToken(3, ref tok4))
			{
				npcEntity.m_AttriManager.ModAttriField((AttriType)num, num2, tok4.number == 1f);
			}
			else
			{
				npcEntity.m_AttriManager.ModAttriField((AttriType)num, num2);
			}
			break;
		default:
			if (funcParams.GetToken(3, ref tok4))
			{
				npcEntity.m_AttriManager.ModAttriField((AttriType)num, (int)tok3.number, tok4.number == 1f);
			}
			else
			{
				npcEntity.m_AttriManager.ModAttriField((AttriType)num, (int)tok3.number);
			}
			break;
		case AttriType.FieldHp:
		case AttriType.FieldMp:
			break;
		}
		return false;
	}

	public bool Script_AddUnitAttriTemp(AutomatScript component, CallFunc funcParams)
	{
		return false;
	}

	public bool Script_AddUnitGongLiRatio(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		int num = (int)tok.number;
		if (!(WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity))
		{
			return false;
		}
		int num2 = (int)(tok2.number / 100f);
		npcEntity.m_AttriManager.gongliRate += num2;
		npcEntity.m_AttriManager.SetDirty(-2049, recoverHpMp: true);
		if (npcEntity.m_UnitController != null && npcEntity.m_UnitController.m_UnitHead != null)
		{
			int attriResult = npcEntity.m_AttriManager.GetAttriResult(AttriType.FieldHp);
			int attriResult2 = npcEntity.m_AttriManager.GetAttriResult(AttriType.HpMax);
			npcEntity.m_UnitController.m_UnitHead.RefreshHp(mbShow: true, (float)attriResult / (float)attriResult2);
		}
		return false;
	}

	public bool Script_AddFactionGongLiRatio(AutomatScript component, CallFunc funcParams)
	{
		return false;
	}

	public bool Script_IsUnitAttri(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitEntity unitEntity = null;
		int attritype;
		if (!funcParams.GetToken(1, ref tok2))
		{
			UnitController unitController = component.entity.m_Controller as UnitController;
			if (unitController == null)
			{
				return false;
			}
			unitEntity = unitController.m_Entity;
			attritype = (int)tok.number;
		}
		else
		{
			long id = tok.Integer;
			DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
			unitEntity = WorldManager.Instance.GetEntity(id);
			attritype = (int)tok2.number;
		}
		if (!(unitEntity is NpcEntity npcEntity))
		{
			return false;
		}
		int attriResult = npcEntity.m_AttriManager.GetAttriResult((AttriType)attritype);
		component.PushNumber(attriResult);
		return false;
	}

	public bool Script_GetUnitAttri(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		int num = (int)tok.number;
		int num2 = (int)tok2.number;
		UnitEntity entity = WorldManager.Instance.GetEntity(num);
		NpcEntity npcEntity = entity as NpcEntity;
		if (entity == null)
		{
			return false;
		}
		int attritype = num2;
		int attriResult = npcEntity.m_AttriManager.GetAttriResult((AttriType)attritype);
		component.PushNumber(attriResult);
		return false;
	}

	public bool Script_GetInteractNpcId(AutomatScript component, CallFunc funcParams)
	{
		if (RoleInteract.Instance == null || RoleInteract.Instance.Npc == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("当前没有在交互的Npc");
			}
			return false;
		}
		long guid = RoleInteract.Instance.Npc.guid;
		component.PushNumber(guid);
		return true;
	}

	public bool Script_GetUnitAttriFly(AutomatScript component, CallFunc funcParams)
	{
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldQingGong);
		component.PushNumber(attriResult);
		return false;
	}

	public bool Script_SetAttackTarget(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		PlayerController.Instance.SetAttackTarget((int)tok.number);
		return false;
	}

	public bool Script_CinematicResume(AutomatScript component, CallFunc funcParams)
	{
		CinematicManager.Instance.Resume();
		return false;
	}

	public bool Script_UnFinishedQuest(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(1, ref tok2))
		{
			num = int.Parse(num.ToString() + (int)tok2.number);
		}
		if (WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(num))
		{
			component.PushNumber(0);
			return false;
		}
		component.PushNumber(1);
		return true;
	}

	public bool Script_HasUnFinishedQuest(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(1, ref tok2))
		{
			num = int.Parse(num.ToString() + (int)tok2.number);
		}
		if (WorldManager.Instance.m_PlayerEntity.m_Quest.GetDoingQuestLogById(num) == null)
		{
			component.PushNumber(0);
			return false;
		}
		component.PushNumber(1);
		return true;
	}

	public bool Script_IsConditionsFinished(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(1, ref tok2))
		{
			num = int.Parse(num.ToString() + (int)tok2.number);
		}
		if (WorldManager.Instance.m_PlayerEntity.m_Quest.CanFinishQuest(num))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_HasFinishedQuest(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(1, ref tok2))
		{
			num = int.Parse(num.ToString() + (int)tok2.number);
		}
		if (WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(num))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_SubtractTriggerCount(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			if (component == null)
			{
				return false;
			}
			if (component.entity == null)
			{
				return false;
			}
			AreaTriggerObject areaTriggerObject = component.entity.m_Controller as AreaTriggerObject;
			if (areaTriggerObject != null)
			{
				areaTriggerObject.SubtractCount();
			}
		}
		else
		{
			int num = (int)tok.number;
			UnitEntity unitEntity = WorldManager.Instance.FindEntityInDir(num);
			if (unitEntity != null)
			{
				(unitEntity as AreaTriggerEntity).count--;
			}
			else
			{
				DebugManager.ExDebugLogError("not find AreaTriggerEntity triggerId =" + num);
			}
		}
		return true;
	}

	public bool Script_PopRandomAnswer(AutomatScript component, CallFunc funcParams)
	{
		new List<int>();
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2) || !funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		(MainUILayer.Instance.PushForm("AnswerView") as AnswerView).ShowMutiAnswer((int)tok.number, (int)tok2.number, (int)tok3.number);
		return true;
	}

	public bool Script_PopStringDlg(AutomatScript component, CallFunc funcParams)
	{
		List<int> list = new List<int>();
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		for (int i = 0; i < 7 && funcParams.GetToken(i, ref tok); i++)
		{
			list.Add((int)tok.number);
		}
		(MainUILayer.Instance.PushForm("AnswerView") as AnswerView).ShowSingleAnswer(list);
		return true;
	}

	public bool Script_StartDongChaView(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			int num = (int)tok.number;
			UnitController unit = WorldManager.Instance.GetUnit(num, needCreate: true);
			npcController = ((!(unit != null)) ? null : (unit as NpcController));
			if (npcController == null)
			{
				npcController = WorldManager.Instance.CreateNPCById(num, num).GetComponent<NpcController>();
			}
		}
		if (npcController != null)
		{
			NpcCharacterView obj = MainUILayer.Instance.PushForm("NpcCharacterView") as NpcCharacterView;
			obj.CurNpc = npcController;
			obj.OnShowView();
		}
		return true;
	}

	public bool Script_StartSteal(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController != null)
		{
			if (npcController.m_Entity.m_itemStorage.GetAllItems(IncEqu: true).Count == 0)
			{
				HintUILayer.Instance.PopMsgBox("没有东西可以偷窃");
				return false;
			}
			(MainUILayer.Instance.PushForm("PharmacyView") as PharmacyView).Entiy = npcController.m_Entity;
		}
		return true;
	}

	public bool Script_StealItemFromInteractNpc(AutomatScript component, CallFunc funcParams)
	{
		if (!(WorldManager.Instance.GetEntity(component.scriptNpcId) is NpcEntity npcEntity) || WorldManager.Instance.IsPlayer(npcEntity.guid))
		{
			return false;
		}
		ItemStorage itemStorage = npcEntity.m_itemStorage;
		List<Item> allItemsAsItem = itemStorage.GetAllItemsAsItem(IncEqu: true);
		allItemsAsItem = allItemsAsItem.Where((Item e) => !e.IsEquiped_NOS).ToList();
		for (int num = allItemsAsItem.Count - 1; num >= 0; num--)
		{
			allItemsAsItem[num].InitFilterType();
			if (allItemsAsItem[num].filterType == 6)
			{
				allItemsAsItem.Remove(allItemsAsItem[num]);
			}
		}
		if (allItemsAsItem.Count == 0)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.hisbagisempty);
			return false;
		}
		int index = UnityEngine.Random.Range(0, allItemsAsItem.Count);
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(allItemsAsItem[index].GetItemPro().itemId, 1, mbPopMsgBox: true, allItemsAsItem[index].weaponWeiLi, allItemsAsItem[index].m_Quality)?.CreateData(allItemsAsItem[index]);
		itemStorage.RemoveItem(allItemsAsItem[index], 1);
		return true;
	}

	public bool Script_RefreshXiaYunBangAndTongZhiPlayer(AutomatScript component, CallFunc funcParams)
	{
		Singleton<XiaYunLuManager>.Instance.RefreshXiaYunBang();
		Singleton<XiaYunLuManager>.Instance.FeiGeTongZhiPlayerCanJia();
		return true;
	}

	public bool Script_RefreshShenBingBang(AutomatScript component, CallFunc funcParams)
	{
		Singleton<XiaYunLuManager>.Instance.RefreshShenBingBang();
		return true;
	}

	public bool Script_PopMsgBox(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		if (funcParams.GetToken(1, ref tok2))
		{
			num = CombineNum((int)tok.number, (int)tok2.number);
		}
		HintUILayer.Instance.PopMsgBox(DataManager.GetStringLangById(num));
		return true;
	}

	public bool Script_AddMailRole(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		long npcGuid;
		if (!funcParams.GetToken(0, ref tok))
		{
			if (!(component.entity is NpcEntity npcEntity))
			{
				return false;
			}
			npcGuid = npcEntity.guid;
		}
		else
		{
			npcGuid = (int)tok.number;
		}
		WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMailRole(npcGuid);
		return true;
	}

	public bool Script_AddMail(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		int num = (int)tok.number;
		MailCondition infoById = MailCondition.GetInfoById((int)tok2.number);
		if (infoById == null)
		{
			return false;
		}
		WorldManager.Instance.m_PlayerEntity.m_MailManager.AddMail(num, infoById);
		return true;
	}

	public bool Script_PickoutQuestFollowNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int id = (int)tok.number;
		if (funcParams.GetToken(1, ref tok2))
		{
			id = CombineNum((int)tok.number, (int)tok2.number);
		}
		WorldManager.Instance.m_PlayerEntity.m_Team.PickQuestFollwNpc(id);
		return true;
	}

	public bool Script_SetQuestFollowNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		WorldManager.Instance.m_PlayerEntity.m_Team.SetQuestFollowNpc((int)tok.number);
		return true;
	}

	public bool Script_EnterRandBattle(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_EnterRandBattleSelf(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		new AutomatToken(AutomatToken.Token.INVALID);
		WorldManager.Instance.m_PlayerEntity.m_Team.GetPlayers();
		List<long> list = new List<long>();
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		int num = (int)tok.number;
		NpcController npcController = component.entity.m_Controller as NpcController;
		for (int i = 0; i < num; i++)
		{
			list.Add(npcController.m_NpcEntity.m_NpcPrototype.id);
		}
		_ = tok2.number;
		return true;
	}

	public bool Script_EnterYunBiaoBattle(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_EnterBossRandBattle(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		new AutomatToken(AutomatToken.Token.INVALID);
		new AutomatToken(AutomatToken.Token.INVALID);
		new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		List<int> list = new List<int>();
		WorldManager.Instance.m_PlayerEntity.m_Team.GetPlayers();
		if (PlayerController.Instance != null)
		{
			string[] array = tok.str.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				list.Add(int.Parse(array[i]));
			}
		}
		_ = tok2.number;
		return true;
	}

	public bool Script_ShowMenpaiHaogan(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		if (num < 0 || num >= 75)
		{
			return false;
		}
		int sectHaoganToPlayer = Singleton<SectSystem>.Instance.GetSectHaoganToPlayer(num);
		HintUILayer.Instance.PopMsgBox(string.Format(LocalString.haoganwithmenpai, sectHaoganToPlayer));
		return true;
	}

	public bool Script_ModifyMenPaiHaogan(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		int num = (int)tok.number;
		if (num < 0 || num >= 75)
		{
			return false;
		}
		Singleton<SectSystem>.Instance.ModifySetctHaoganToPlayer(num, (int)tok2.number);
		return true;
	}

	public bool Script_PopMusicView(AutomatScript component, CallFunc funcParams)
	{
		MusicView musicView = MainUILayer.Instance.PushForm("MusicView") as MusicView;
		if (musicView == null)
		{
			return false;
		}
		musicView.InitMusicView();
		return true;
	}

	public bool Script_StartAnswer(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		long id = tok.Integer;
		if (funcParams.GetToken(2, ref tok3))
		{
			id = int.Parse(tok3.str);
		}
		DataMgr.ConditionMakeInt64(component.ModId, ref id, Dialoguelist.IsModReserve);
		Dialoguelist value = null;
		if (Dialoguelist.mTemplateList.TryGetValue(id, out value))
		{
			if (value.chattype == 4)
			{
				UnitController unitController = component.entity.m_Controller as UnitController;
				if (unitController == null || !unitController.gameObject.activeSelf || !unitController.m_MeshComponent.IsLoadComplete())
				{
					return false;
				}
				if (FormManager.Instance.GetForm(FormType.FORM_TYPE_UNITICON2D) as UnitIcon2DView == null)
				{
					return false;
				}
			}
			else
			{
				NpcChatView npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
				if (component.entity != null && component.entity is NpcEntity && funcParams.GetToken(1, ref tok2) && tok2.number == 1f)
				{
					npcChatView.SetNpcIdUseName(component.entity.guid, useNpcName: true);
				}
				npcChatView.ShowNpcTalk(id, 0L);
				npcChatView.isstartanswer = true;
			}
			if (!WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(id))
			{
				WorldManager.Instance.m_PlayerEntity.m_SocialManager.AddPlayerAutoTalk(id);
			}
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("Script_StartAnswer taklID:{0} 找不到", (int)id);
		}
		return true;
	}

	public bool Script_StartAnswerCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			int[] array = Tools.SplitToIntArray(scriptParam, '|');
			int num = array[0];
			if (array.Length >= 3)
			{
				num = array[2];
			}
			Dialoguelist value = null;
			if (Dialoguelist.mTemplateList.TryGetValue(num, out value))
			{
				if (value.chattype == 4)
				{
					UnitController unitController = component.entity.m_Controller as UnitController;
					if (unitController == null || !unitController.gameObject.activeSelf || !unitController.m_MeshComponent.IsLoadComplete())
					{
						return false;
					}
					if (FormManager.Instance.GetForm(FormType.FORM_TYPE_UNITICON2D) as UnitIcon2DView == null)
					{
						return false;
					}
				}
				else
				{
					NpcChatView npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
					if (component.entity != null && component.entity is NpcEntity && array.Length >= 2 && scriptParam[1] == '\u0001')
					{
						npcChatView.SetNpcIdUseName(component.entity.guid, useNpcName: true);
					}
					npcChatView.ShowNpcTalk(num, 0L);
					npcChatView.isstartanswer = true;
				}
				if (!WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(num))
				{
					WorldManager.Instance.m_PlayerEntity.m_SocialManager.AddPlayerAutoTalk(num);
				}
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("Script_StartAnswer taklID:{0} 找不到", num);
			}
			return true;
		}
		}
	}

	public bool Script_InitAnswerMod(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		AnswerViewNew answerViewNew = FormManager.Instance.Find("AnswerViewNew") as AnswerViewNew;
		if (answerViewNew == null)
		{
			return false;
		}
		long id = tok2.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, Stringlang.IsModReserve);
		bool flag = false;
		string strConditions = "";
		if (!funcParams.GetToken(4, ref tok5))
		{
			flag = true;
			strConditions = null;
		}
		else if (!string.IsNullOrEmpty(tok5.str))
		{
			flag = true;
			strConditions = tok5.str;
		}
		if (flag)
		{
			answerViewNew.InitAnswerNew((int)tok.number, id, (int)tok3.number, (int)tok4.number, strConditions);
		}
		else
		{
			answerViewNew.InitAnswerOld((int)tok.number, id, (int)tok3.number, (int)tok4.number, (int)tok5.number);
		}
		return true;
	}

	public bool Script_InitAnswer(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok6 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		if (!funcParams.GetToken(4, ref tok5))
		{
			return false;
		}
		AnswerViewNew answerViewNew = FormManager.Instance.Find("AnswerViewNew") as AnswerViewNew;
		if (answerViewNew == null)
		{
			return false;
		}
		int num = CombineNum((int)tok2.number, (int)tok3.number);
		bool flag = false;
		string strConditions = "";
		if (!funcParams.GetToken(5, ref tok6))
		{
			flag = true;
			strConditions = null;
		}
		else if (!string.IsNullOrEmpty(tok6.str))
		{
			flag = true;
			strConditions = tok6.str;
		}
		if (flag)
		{
			answerViewNew.InitAnswerNew((int)tok.number, num, (int)tok4.number, (int)tok5.number, strConditions);
		}
		else
		{
			answerViewNew.InitAnswerOld((int)tok.number, num, (int)tok4.number, (int)tok5.number, (int)tok6.number);
		}
		return true;
	}

	public bool Script_InitAnswerCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				AnswerViewNew answerViewNew = FormManager.Instance.Find("AnswerViewNew") as AnswerViewNew;
				if (answerViewNew == null)
				{
					return false;
				}
				int num = CombineNum(int.Parse(array2[1]), int.Parse(array2[2]));
				bool flag = false;
				string strConditions = "";
				if (array2.Length >= 5)
				{
					flag = true;
					strConditions = null;
				}
				else if (!string.IsNullOrEmpty(array2[5]))
				{
					flag = true;
					strConditions = array2[5];
				}
				if (flag)
				{
					answerViewNew.InitAnswerNew(int.Parse(array2[0]), num, int.Parse(array2[3]), int.Parse(array2[4]), strConditions);
				}
				else
				{
					answerViewNew.InitAnswerOld(int.Parse(array2[0]), num, int.Parse(array2[3]), int.Parse(array2[4]), int.Parse(array2[5]));
				}
			}
			return true;
		}
		}
	}

	public bool Script_InitAnswerExtra(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok6 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		if (!funcParams.GetToken(4, ref tok5))
		{
			return false;
		}
		AnswerViewNew answerViewNew = FormManager.Instance.Find("AnswerViewNew") as AnswerViewNew;
		if (answerViewNew == null)
		{
			return false;
		}
		int chatStrId = CombineNum((int)tok2.number, (int)tok3.number);
		if (funcParams.GetToken(5, ref tok6))
		{
			answerViewNew.InitAnswerExtra((int)tok.number, chatStrId, (int)tok4.number, (int)tok5.number, tok6.str);
		}
		else
		{
			answerViewNew.InitAnswerExtra((int)tok.number, chatStrId, (int)tok4.number, (int)tok5.number);
		}
		return true;
	}

	public bool Script_InitAnswerNew(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok6 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		if (!funcParams.GetToken(4, ref tok5))
		{
			return false;
		}
		NpcChatView npcChatView = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
		if (npcChatView == null)
		{
			return false;
		}
		int chatStrId = CombineNum((int)tok2.number, (int)tok3.number);
		if (funcParams.GetToken(5, ref tok6))
		{
			npcChatView.InitAnswer((int)tok.number, chatStrId, (int)tok4.number, (int)tok5.number, tok6.str);
		}
		else
		{
			npcChatView.InitAnswer((int)tok.number, chatStrId, (int)tok4.number, (int)tok5.number);
		}
		return true;
	}

	public bool Script_PopAnswer(AutomatScript component, CallFunc funcParams)
	{
		AnswerViewNew answerViewNew = FormManager.Instance.Find("AnswerViewNew") as AnswerViewNew;
		if (answerViewNew == null)
		{
			answerViewNew = MainUILayer.Instance.PushForm("AnswerViewNew") as AnswerViewNew;
		}
		answerViewNew.PopAnswer();
		if (component.entity != null && component.entity.m_Controller != null && component.entity.m_Controller is UnitController unitController && unitController != null)
		{
			answerViewNew.m_FromScriptNpc = unitController.guid;
		}
		return true;
	}

	public bool Script_PopAnswerNew(AutomatScript component, CallFunc funcParams)
	{
		NpcChatView npcChatView = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
		if (npcChatView == null)
		{
			return false;
		}
		npcChatView.ShowAnswer(show: true);
		return true;
	}

	public bool Script_IsGang(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INTEGER);
		if (funcParams.GetToken(0, ref tok))
		{
			int num = (int)tok.number;
			component.PushNumber((WorldManager.Instance.m_PlayerEntity.m_gang == (GangType)num) ? 1 : 0);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_IsAnswerDialogFinish(AutomatScript component, CallFunc funcParams)
	{
		NpcChatView npcChatView = FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_CHAT) as NpcChatView;
		if (npcChatView == null || (npcChatView != null && npcChatView.isstartanswer && npcChatView.m_lstDlg.nextid == 0L && npcChatView.unshowdialogs.Count < 1))
		{
			if (npcChatView != null)
			{
				npcChatView.isstartanswer = false;
			}
			(MainUILayer.Instance.PushForm("AnswerViewNew") as AnswerViewNew).StartView();
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsAnswerDialogFinishNew(AutomatScript component, CallFunc funcParams)
	{
		NpcChatView npcChatView = FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_CHAT) as NpcChatView;
		if (npcChatView != null && npcChatView.isstartanswer && npcChatView.m_lstDlg.nextid == 0L && npcChatView.unshowdialogs.Count < 1)
		{
			npcChatView.isstartanswer = false;
			npcChatView.StartAnswer();
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsAnswerSelected(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			int num = (int)tok.number;
			if (AnswerViewNew.m_answerSelectId == num)
			{
				component.PushNumber(1);
				(FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_CHAT) as NpcChatView)?.OnClickClose();
			}
			else
			{
				component.PushNumber(0);
			}
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_IsAnswerSelectedNew(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			int num = (int)tok.number;
			if (NpcChatView.answerSelectedID == num)
			{
				component.PushNumber(1);
				NpcChatView npcChatView = FormManager.Instance.GetForm(FormType.FORM_TYPE_NPC_CHAT) as NpcChatView;
				if (npcChatView != null)
				{
					npcChatView.OnClickClose();
				}
			}
			else
			{
				component.PushNumber(0);
			}
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_HasMassage(AutomatScript component, CallFunc funcParams)
	{
		return false;
	}

	public bool Script_IsAnswerExtraSelected(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			int num = (int)tok.number;
			component.PushNumber((AnswerViewNew.m_extraSelectId == num) ? 1 : 0);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_IsRandomAnswerComplete(AutomatScript component, CallFunc funcParams)
	{
		if (AnswerView.m_MutiAnswerIndex >= AnswerView.m_MutiAnswerList.Count)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsRandomAnswerAllRight(AutomatScript component, CallFunc funcParams)
	{
		if (AnswerView.m_MutiAnswerRightCount >= AnswerView.m_MutiAnswerList.Count)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_StrDlgSelect(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			int num = (int)tok.number;
			if (AnswerView.SelectId == num)
			{
				component.PushNumber(1);
			}
			else
			{
				component.PushNumber(0);
			}
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_IsTeamUnit(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			int num = (int)tok.number;
			if (num != 0 && WorldManager.Instance.m_PlayerEntity.m_Team.GetPlayers().Contains(num))
			{
				component.PushNumber(1);
				return true;
			}
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_KickFromTeam(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			int num = (int)tok.number;
			if (num != 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_Team.RemovePlayer(num);
				component.PushNumber(1);
				return true;
			}
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_SetAsHeroine(AutomatScript component, CallFunc funcParams)
	{
		long num = 0L;
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			NpcController npcController = component.entity.m_Controller as NpcController;
			if (npcController != null)
			{
				num = npcController.m_Entity.guid;
			}
		}
		else
		{
			num = (int)tok.number;
		}
		if (num != 0L)
		{
			WorldManager.Instance.m_PlayerEntity.heroineId = num;
			WorldManager.Instance.m_PlayerEntity.m_Team.AddPlayer(num);
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_InviteToTeam(AutomatScript component, CallFunc funcParams)
	{
		long num = 0L;
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			NpcController npcController = component.entity.m_Controller as NpcController;
			if (npcController != null)
			{
				num = npcController.m_Entity.guid;
			}
		}
		else
		{
			num = (int)tok.number;
		}
		if (num != 0L && WorldManager.Instance.m_PlayerEntity.m_Team.AddPlayer(num))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_CanInviteToTeam(AutomatScript component, CallFunc funcParams)
	{
		long num = 0L;
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			NpcController npcController = component.entity.m_Controller as NpcController;
			if (npcController != null)
			{
				num = npcController.m_Entity.guid;
			}
		}
		else
		{
			num = (int)tok.number;
		}
		if (num != 0L)
		{
			bool flag = WorldManager.Instance.m_PlayerEntity.m_Team.HavePlayer(num);
			bool flag2 = WorldManager.Instance.m_PlayerEntity.m_Team.GetTeamMember() < 7;
			if (flag)
			{
				HintUILayer.Instance.PopMsgBox(LocalString.inteam);
			}
			if (!flag2)
			{
				HintUILayer.Instance.PopMsgBox(LocalString.teamfull);
			}
			component.PushNumber((!flag && flag2) ? 1 : 0);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_AddFailedQuest(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			long id = (int)tok.number;
			if (funcParams.GetToken(1, ref tok2))
			{
				id = CombineNum((int)tok.number, (int)tok2.number);
			}
			DataMgr.ConditionMakeInt64(component.ModId, ref id, QuestPrototype.IsModReserve);
			WorldManager.Instance.m_PlayerEntity.m_Quest.FailQuest(id);
			return true;
		}
		return false;
	}

	public static int CombineNum(int num1, int num2)
	{
		return int.Parse(num1.ToString() + num2);
	}

	public bool Script_AcceptQuestById(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			long id = tok.Integer;
			if (funcParams.GetToken(1, ref tok2))
			{
				id = CombineNum((int)tok.number, (int)tok2.number);
			}
			DataMgr.ConditionMakeInt64(component.ModId, ref id, QuestPrototype.IsModReserve);
			if (Debuger.EnableLog)
			{
				Debuger.Log("Script_AcceptQuestById:" + id);
			}
			WorldManager.Instance.m_PlayerEntity.m_Quest.AcceptQuest(id);
			return true;
		}
		return false;
	}

	public bool Script_AcceptQuestByIdCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			int[] array = Tools.SplitToIntArray(scriptParam, '|');
			int num = array[0];
			if (array.Length >= 2)
			{
				num = CombineNum(array[0], array[1]);
			}
			if (Debuger.EnableLog)
			{
				Debuger.Log("Script_AcceptQuestById:" + num);
			}
			WorldManager.Instance.m_PlayerEntity.m_Quest.AcceptQuest(num);
			return true;
		}
		}
	}

	public bool Script_AcceptQuestByIdDialogCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.DialogList == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.DialogList.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			int[] array = Tools.SplitToIntArray(scriptParam, '|');
			int num = array[0];
			if (array.Length >= 2)
			{
				num = CombineNum(array[0], array[1]);
			}
			if (Debuger.EnableLog)
			{
				Debuger.Log("Script_AcceptQuestById:" + num);
			}
			WorldManager.Instance.m_PlayerEntity.m_Quest.AcceptQuest(num);
			return true;
		}
		}
	}

	public bool Script_OpenEquipUpView(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController != null)
		{
			MainUILayer.Instance.PushForm("UpEquipView");
		}
		return true;
	}

	public bool Script_OpenWineView(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController != null)
		{
			MainUILayer.Instance.PushForm("UpWineView");
		}
		return true;
	}

	public bool Script_OpenMedicineView(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController != null)
		{
			MainUILayer.Instance.PushForm("UpMedicineView");
		}
		return true;
	}

	public bool Script_OpenWashIntensifyView(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		if (num != 9 && num != 10)
		{
			return false;
		}
		(MainUILayer.Instance.PushForm("WashIntensifyView") as WashIntensifyView).Show((LivingType)num);
		return true;
	}

	public bool Script_JoinGang(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			short sectid = (short)tok.number;
			Singleton<SectSystem>.Instance.ModifySectMember(sectid, PlayerController.Instance.m_Entity);
			return true;
		}
		return false;
	}

	public bool Script_IsGangMember(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		int guid = (int)tok.number;
		int type = (int)tok2.number;
		if (GangMgr.Instance.IsGangMember(guid, (GangType)type))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_QuitGang(AutomatScript component, CallFunc funcParams)
	{
		GangMgr.Instance.QuitGag();
		return true;
	}

	public bool Script_SetSpeed(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			int num = (int)tok.number;
			if (num != 0)
			{
				NpcController npcController = component.entity.m_Controller as NpcController;
				if (npcController != null)
				{
					npcController.m_MoveComponent.speed = num;
				}
			}
			return true;
		}
		return false;
	}

	public bool Script_OpenForm(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			string str = tok.str;
			MainUILayer.Instance.PushForm(str);
			return true;
		}
		return false;
	}

	public bool Script_IsCloseForm(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			string str = tok.str;
			if (FormManager.Instance.Find(str) != null)
			{
				component.PushNumber(0);
			}
			else
			{
				component.PushNumber(1);
			}
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_SetNpcTalked(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (funcParams.GetToken(1, ref tok2))
		{
			if (WorldManager.Instance.m_PlayerEntity.m_SocialManager.m_talkedUnitId.Contains((int)tok.number))
			{
				WorldManager.Instance.m_PlayerEntity.m_SocialManager.m_talkedUnitId.Remove((int)tok.number);
			}
		}
		else if (!WorldManager.Instance.m_PlayerEntity.m_SocialManager.m_talkedUnitId.Contains((int)tok.number))
		{
			WorldManager.Instance.m_PlayerEntity.m_SocialManager.m_talkedUnitId.Add((int)tok.number);
		}
		return true;
	}

	public static bool Script_IsNpcTalked(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_SocialManager.m_talkedUnitId.Contains((int)tok.number))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public static bool Script_DeleteAutoNpcTalked(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			int talkid = (int)tok.number;
			WorldManager.Instance.m_PlayerEntity.m_SocialManager.DeletePlayerAutoTalk(talkid);
		}
		return true;
	}

	public static bool Script_IsAutoNpcTalked(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		long id = tok.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, Dialoguelist.IsModReserve);
		if (WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(id))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_SetNpcClick(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		NpcController npcController = null;
		npcController = ((!funcParams.GetToken(1, ref tok2)) ? (component.entity.m_Controller as NpcController) : WorldManager.Instance.GetNpc((int)tok2.number));
		if (funcParams.GetToken(0, ref tok))
		{
			int num = (int)tok.number;
			if (npcController != null)
			{
				if (num == 1)
				{
					npcController.m_bCanClick = true;
				}
				else
				{
					npcController.m_bCanClick = false;
				}
				return true;
			}
		}
		return false;
	}

	public static bool Script_BlackScreen(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			if (AppGame.Instance != null)
			{
				AppGame.Instance.StartCoroutine(CameraControllerNew.Instance.WaitBeginAnim(tok.number / 1000f));
			}
			return true;
		}
		return false;
	}

	public static bool Script_WhiteScreen(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			switch ((int)tok.number)
			{
			case 1:
			{
				MainView obj = FormManager.Instance.GetForm(FormType.FORM_TYPE_MAINVIEW) as MainView;
				obj.transform.Find("white").GetComponent<Image>().color = Color.white;
				obj.transform.Find("white").gameObject.SetActive(value: true);
				break;
			}
			case 0:
				(FormManager.Instance.GetForm(FormType.FORM_TYPE_MAINVIEW) as MainView).transform.Find("white").gameObject.SetActive(value: false);
				break;
			}
		}
		return false;
	}

	public static bool Script_BeginCinematic(AutomatScript component, CallFunc funcParams)
	{
		if (AppGame.Instance != null)
		{
			AppGame.Instance.StartCoroutine(CameraController.Instance.WaitBeginAnim(1f));
		}
		return true;
	}

	public static bool Script_EndCinematic(AutomatScript component, CallFunc funcParams)
	{
		if (AppGame.Instance != null)
		{
			AppGame.Instance.StartCoroutine(CameraController.Instance.WaitEndAnim(1f));
		}
		return true;
	}

	public static bool Script_FinishQuestById(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			int num = (int)tok.number;
			if (funcParams.GetToken(1, ref tok2))
			{
				num = CombineNum((int)tok.number, (int)tok2.number);
			}
			WorldManager.Instance.m_PlayerEntity.m_Quest.FinishQuest(num);
			return true;
		}
		return false;
	}

	public static bool Script_QuestTriggerChuanWen(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			(HintUILayer.Instance.PushForm("NewChuanWenView") as NewChuanWenView).OnAddChuanWen((int)tok.number);
		}
		return true;
	}

	public static bool Script_CloseLearnViewNew(AutomatScript component, CallFunc funcParams)
	{
		LearnViewNew.Instance.OnClickClose();
		return true;
	}

	public static bool Script_PopMassageView(AutomatScript component, CallFunc funcParams)
	{
		new AutomatToken(AutomatToken.Token.INVALID);
		MainUILayer.Instance.PushForm("MassageView");
		MassageView.instance.ShowLockedMsg();
		return true;
	}

	public bool Script_SetCameraCinematicFollowNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int cinematicCode2FollowNpc = (int)tok.number;
		CameraController.Instance.SetCinematicCode2FollowNpc(cinematicCode2FollowNpc);
		return true;
	}

	public bool Script_SetCameraCinematic2FixCurrentPos(AutomatScript component, CallFunc funcParams)
	{
		CameraController.Instance.SetCameraCtrlType(CameraCtrlType.Camera_Anim);
		CameraController.Instance.SetCameraCinematic2FixCurrentPos();
		return true;
	}

	public bool Script_SetCameraCinematic2Target(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		Vector3 cTargetPos = new Vector3(tok.number, tok2.number, tok3.number);
		float number = tok4.number;
		CameraController.Instance.SetCinematicCode2TargetPos(cTargetPos, number);
		return true;
	}

	public bool Script_TeleportFromCinematicMap2LastMap(AutomatScript component, CallFunc funcParams)
	{
		WorldManager.Instance.TeleportFromCinematicMap2LastMap();
		return true;
	}

	public bool Script_BeginCameraCinematic2(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok6 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok7 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok8 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok9 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		if (!funcParams.GetToken(4, ref tok5))
		{
			return false;
		}
		if (!funcParams.GetToken(5, ref tok6))
		{
			return false;
		}
		if (!funcParams.GetToken(6, ref tok7))
		{
			return false;
		}
		if (!funcParams.GetToken(7, ref tok8))
		{
			return false;
		}
		if (!funcParams.GetToken(8, ref tok9))
		{
			return false;
		}
		int mapid = (int)tok.number;
		Vector3 cameraPos = new Vector3(tok2.number, tok3.number, tok4.number);
		Vector3 cameraRot = new Vector3(tok5.number, tok6.number, tok7.number);
		float number = tok8.number;
		WorldManager.Instance.TeleportToCinematicMap(mapid, cameraPos, cameraRot, number);
		string[] array = tok9.str.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result))
			{
				WorldManager.Instance.m_MapInitInfo.npcList.Add(result);
			}
		}
		return true;
	}

	public bool Script_ActivateCameraBrain(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		CameraControllerNew.Instance.ActivateCameraBrain(tok.number == 1f);
		return true;
	}

	public bool Script_SetCameraCinematicMove(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok6 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok7 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok8 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		if (!funcParams.GetToken(4, ref tok5))
		{
			return false;
		}
		if (!funcParams.GetToken(5, ref tok6))
		{
			return false;
		}
		if (!funcParams.GetToken(6, ref tok7))
		{
			return false;
		}
		if (!funcParams.GetToken(7, ref tok8))
		{
			return false;
		}
		Vector3 newCameraPos = new Vector3(tok.number, tok2.number, tok3.number);
		Vector3 newCameraEularAngle = new Vector3(tok4.number, tok5.number, tok6.number);
		float newCamerafov = tok7.number;
		float lerpTime = tok8.number;
		if (CameraControllerNew.Instance == null)
		{
			return false;
		}
		CameraControllerNew.Instance.SetCameraCtrlType(CameraCtrlType.Camera_Anim);
		CameraControllerNew.Instance.SetCameraMove(newCameraPos, newCameraEularAngle, newCamerafov, lerpTime);
		return true;
	}

	public bool Script_SetCameraRotateAroundPoint(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		if (!funcParams.GetToken(4, ref tok5))
		{
			return false;
		}
		Vector3 vector = GetPos(tok.str);
		if (vector == Vector3.one * -1f)
		{
			return false;
		}
		Vector3 vector2 = GetPos(tok2.str);
		if (vector2 == Vector3.one * -1f)
		{
			return false;
		}
		Vector3 vector3 = GetPos(tok3.str);
		if (vector3 == Vector3.one * -1f)
		{
			return false;
		}
		float fov = tok4.number;
		float lerpTime = tok5.number;
		if (CameraControllerNew.Instance == null)
		{
			return false;
		}
		CameraControllerNew.Instance.SetCameraCtrlType(CameraCtrlType.Camera_Anim);
		CameraControllerNew.Instance.CameraRotateAroundPoint(vector, vector2, vector3, fov, lerpTime);
		return true;
		static Vector3 GetPos(string vecStr)
		{
			string[] array = vecStr.Split('|');
			if (array.Length != 3)
			{
				return Vector3.one * -1f;
			}
			return new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
		}
	}

	public bool Script_SetCameraCinematicMoveCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('&');
			Vector3 newCameraPos = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
			Vector3 newCameraEularAngle = new Vector3(float.Parse(array[3]), float.Parse(array[4]), float.Parse(array[5]));
			float newCamerafov = float.Parse(array[6]);
			float lerpTime = float.Parse(array[7]);
			if (CameraControllerNew.Instance == null)
			{
				return false;
			}
			CameraControllerNew.Instance.SetCameraCtrlType(CameraCtrlType.Camera_Anim);
			CameraControllerNew.Instance.SetCameraMove(newCameraPos, newCameraEularAngle, newCamerafov, lerpTime);
			return true;
		}
		}
	}

	public bool Script_SetCameraCinematicMoveDialogCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.DialogList == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.DialogList.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			string[] array = scriptParam.Split('&');
			Vector3 newCameraPos = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
			Vector3 newCameraEularAngle = new Vector3(float.Parse(array[3]), float.Parse(array[4]), float.Parse(array[5]));
			float newCamerafov = float.Parse(array[6]);
			float lerpTime = float.Parse(array[7]);
			if (CameraControllerNew.Instance == null)
			{
				return false;
			}
			CameraControllerNew.Instance.SetCameraCtrlType(CameraCtrlType.Camera_Anim);
			CameraControllerNew.Instance.SetCameraMove(newCameraPos, newCameraEularAngle, newCamerafov, lerpTime);
			return true;
		}
		}
	}

	public static bool Script_SetFollowTarget(AutomatScript component, CallFunc funcParams)
	{
		CameraControllerNew.Instance.SetCameraCtrlType(CameraCtrlType.Camera_Follow);
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (tok.Integer == 1)
		{
			CameraControllerNew.Instance.ActivateCameraBrain(enable: true);
		}
		return true;
	}

	public static bool Script_SetFollowTarget2(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unit = WorldManager.Instance.GetUnit((int)tok.number);
		if (unit != null)
		{
			CameraControllerNew.Instance.SetCameraCtrlType(CameraCtrlType.Camera_Follow);
			CameraControllerNew.Instance.InitFromTarget(unit.transform);
		}
		return true;
	}

	public static bool Script_SetFollowTarget2Condition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			UnitController unit = WorldManager.Instance.GetUnit(int.Parse(scriptParam));
			if (unit != null)
			{
				CameraControllerNew.Instance.SetCameraCtrlType(CameraCtrlType.Camera_Follow);
				CameraControllerNew.Instance.InitFromTarget(unit.transform);
			}
			return true;
		}
		}
	}

	public static bool Script_SetFollowTarget2DialogCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.DialogList == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.DialogList.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			UnitController unit = WorldManager.Instance.GetUnit(int.Parse(scriptParam));
			if (unit != null)
			{
				CameraControllerNew.Instance.SetCameraCtrlType(CameraCtrlType.Camera_Follow);
				CameraControllerNew.Instance.InitFromTarget(unit.transform);
			}
			return true;
		}
		}
	}

	public static bool Script_CameraLookAtUnit(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		UnitController unit = WorldManager.Instance.GetUnit((int)tok.number);
		if (unit != null)
		{
			CameraControllerNew.Instance.transform.DOLookAt(unit.Position, tok2.number);
		}
		return true;
	}

	public static bool Script_ShowBlackScreenCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
		{
			int[] array = Tools.SplitToIntArray(scriptParam, '|');
			int num = CombineNum(array[1], array[2]);
			(HintUILayer.Instance.PushForm("BlackScreenView") as BlackScreenView).SetShowTimeAndText((float)array[0] / 1000f, DataManager.ParseString(null, num));
			return true;
		}
		}
	}

	public static bool Script_ShowBlackScreen(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		long id = tok2.Integer;
		if (funcParams.GetToken(2, ref tok3))
		{
			id = CombineNum((int)tok2.number, (int)tok3.number);
		}
		DataMgr.ConditionMakeInt64(component.ModId, ref id, Stringlang.IsModReserve);
		(HintUILayer.Instance.PushForm("BlackScreenView") as BlackScreenView).SetShowTimeAndText(tok.number / 1000f, DataManager.ParseString(null, id));
		return true;
	}

	public bool Script_ForceFinishBlackScreen(AutomatScript component, CallFunc funcParams)
	{
		BlackScreenView blackScreenView = FormManager.Instance.Find("BlackScreenView") as BlackScreenView;
		if (blackScreenView != null && blackScreenView.m_time > 0f && blackScreenView.m_showTime > 0f)
		{
			blackScreenView.m_time = blackScreenView.m_showTime - blackScreenView.m_alphaTime;
		}
		return true;
	}

	public bool Script_StartBlackScreen(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		long id = 0L;
		if (funcParams.GetToken(0, ref tok) && funcParams.GetToken(1, ref tok2))
		{
			id = CombineNum((int)tok.number, (int)tok2.number);
		}
		else if (funcParams.GetToken(0, ref tok))
		{
			id = tok.Integer;
		}
		DataMgr.ConditionMakeInt64(component.ModId, ref id, Stringlang.IsModReserve);
		(HintUILayer.Instance.FindOrElsePushForm("BlackScreenView") as BlackScreenView).ShowBlackScreen(DataManager.ParseString(null, id));
		return true;
	}

	public bool Script_StartBlackScreenNew(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		long id = 0L;
		if (funcParams.GetToken(0, ref tok) && funcParams.GetToken(1, ref tok2))
		{
			id = CombineNum((int)tok.number, (int)tok2.number);
		}
		if (funcParams.GetToken(0, ref tok) && !funcParams.GetToken(1, ref tok2))
		{
			id = tok.Integer;
		}
		DataMgr.ConditionMakeInt64(component.ModId, ref id, Stringlang.IsModReserve);
		(MainUILayer.Instance.FindOrElsePushForm("BlackScreenView") as BlackScreenView).ShowBlackScreen(DataManager.ParseString(null, id));
		return true;
	}

	public bool Script_IsBlackScreenShowFaded(AutomatScript component, CallFunc funcParams)
	{
		BlackScreenView blackScreenView = FormManager.Instance.Find("BlackScreenView") as BlackScreenView;
		if (blackScreenView != null && !blackScreenView.m_IsInShowBlackScreen)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_HideBlackScreen(AutomatScript component, CallFunc funcParams)
	{
		(FormManager.Instance.Find("BlackScreenView") as BlackScreenView)?.HideBlackScreen();
		return true;
	}

	public bool Script_IsHideBlackScreenFinished(AutomatScript component, CallFunc funcParams)
	{
		BlackScreenView blackScreenView = FormManager.Instance.Find("BlackScreenView") as BlackScreenView;
		if (blackScreenView != null)
		{
			if (blackScreenView.m_IsInHideBlackScreen)
			{
				component.PushNumber(0);
			}
			else
			{
				component.PushNumber(1);
			}
		}
		else
		{
			component.PushNumber(1);
		}
		return true;
	}

	public static bool Script_IsMove2CinematicCode(AutomatScript component, CallFunc funcParams)
	{
		if (CameraController.Instance != null && !CameraController.Instance.m_IsMove2CinematicCode)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public static bool Script_IsCameraActivityFinish(AutomatScript component, CallFunc funcParams)
	{
		if (CameraControllerNew.Instance == null)
		{
			return false;
		}
		if (CameraControllerNew.Instance.IsCameraActivityFinish())
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_PopHireView(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return false;
		}
		NpcEntity entity = unitController.m_Entity;
		if (entity == null)
		{
			return false;
		}
		if (entity.m_NpcPrototype == null)
		{
			return false;
		}
		(MainUILayer.Instance.PushForm("UnitListViewNew") as UnitListView).ShowHireDetail(entity.m_NpcPrototype.shopID);
		return true;
	}

	public bool Script_SetShopPriceBuy(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2) || !funcParams.GetToken(2, ref tok3) || !funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		int numberInt = tok.numberInt;
		if (WorldManager.Instance.GetEntity(numberInt) is NpcEntity npcEntity)
		{
			long itemid = tok2.numberInt;
			int numberInt2 = tok3.numberInt;
			int numberInt3 = tok4.numberInt;
			npcEntity.SetShopItemPriceBuy(itemid, numberInt2, numberInt3);
		}
		return true;
	}

	public bool Script_SetShopPriceSell(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2) || !funcParams.GetToken(2, ref tok3) || !funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		int numberInt = tok.numberInt;
		if (WorldManager.Instance.GetEntity(numberInt) is NpcEntity npcEntity)
		{
			long itemid = tok2.numberInt;
			int numberInt2 = tok3.numberInt;
			int numberInt3 = tok4.numberInt;
			npcEntity.SetShopItemPriceSell(itemid, numberInt2, numberInt3);
		}
		return true;
	}

	public bool Script_SetLianZhaoConfig(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2) || !funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		LianZhao_node infoById = LianZhao_node.GetInfoById((int)tok3.number);
		if (infoById != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.UpGradeNode(infoById.groupId, bCheck: false, bForceUpdate: true, bCost: false);
			WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.EquipLianZhao((TAOLU_TYPE)tok.number, (int)tok2.number, (int)tok3.number);
		}
		return true;
	}

	public bool Script_LearnMiJi(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		int num2 = (int)tok2.number;
		if (WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity)
		{
			Item item = npcEntity.m_itemStorage.CreateAndAddByItemId(num2, 1);
			if (npcEntity.m_itemStorage.UseItem(item))
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item, 1);
			}
		}
		return true;
	}

	public bool Script_ForceMiJiLingWu(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		int num2 = (int)tok2.number;
		MiJiNodeInfo miJiNodeInfo = MiJi_graph.allNodeInfoDic[num][num2];
		WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.UpGradeNode(miJiNodeInfo.graphGroupId, miJiNodeInfo.nodeGroupId);
		long nodeId = WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.GetNodeId(miJiNodeInfo.nodeGroupId);
		if (num2 == 0)
		{
			WorldManager.Instance.m_PlayerEntity.m_SpellManager.LearnSpell(num);
		}
		WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.UpGradeNodeAddEffect(num, nodeId);
		return true;
	}

	public bool Script_MiJiLingWu(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		int num2 = (int)tok2.number;
		MiJiNodeInfo miJiNodeInfo = MiJi_graph.allNodeInfoDic[num][num2];
		if (WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.UpGradeNode(miJiNodeInfo.graphGroupId, miJiNodeInfo.nodeGroupId))
		{
			long nodeId = WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.GetNodeId(miJiNodeInfo.nodeGroupId);
			if (num2 == 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_SpellManager.LearnSpell(num);
			}
			WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.UpGradeNodeAddEffect(num, nodeId);
			return true;
		}
		return true;
	}

	public bool Script_MiJiLingWuAndRefresh(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		int num2 = (int)tok2.number;
		MiJiNodeInfo miJiNodeInfo = MiJi_graph.allNodeInfoDic[num][num2];
		if (WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.UpGradeNode(miJiNodeInfo.graphGroupId, miJiNodeInfo.nodeGroupId))
		{
			if (num2 == 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_SpellManager.LearnSpell(num);
			}
			for (int i = 0; i < MiJi_graph.allNodeInfoDic[num].Count; i++)
			{
				MiJiNodeInfo miJiNodeInfo2 = MiJi_graph.allNodeInfoDic[num][i];
				long nodeId = WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.GetNodeId(miJiNodeInfo2.nodeGroupId);
				WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.UpGradeNodeAddEffect(num, nodeId);
			}
			return true;
		}
		return true;
	}

	public bool Script_MiJiNodeIsActive(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		if (WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.IsNodeActive(num))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_LearnSpell(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		int num2 = (int)tok2.number;
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(num) as NpcEntity;
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(num2);
		if (npcEntity != null && spellProtype != null)
		{
			npcEntity.m_SpellManager.LearnSpell(num2);
		}
		MiJi_graph.OnLearnSpell(num, num2);
		return true;
	}

	public bool Script_EquipSpell(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		int num = (int)tok.number;
		int num2 = (int)tok2.number;
		int slotIndex = (int)tok3.number;
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(num) as NpcEntity;
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(num2);
		if (npcEntity != null && spellProtype != null)
		{
			npcEntity.m_SpellManager.EquipSpell((SpellType)spellProtype.spellType, (TAOLU_TYPE)spellProtype.taoluType, slotIndex, num2);
		}
		return true;
	}

	public bool Script_UnEquipSpell(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		long num2 = (int)tok2.number;
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(num) as NpcEntity;
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(num2);
		if (npcEntity != null && spellProtype != null)
		{
			npcEntity.m_SpellManager.UnEquipSpell(num2);
		}
		return true;
	}

	public bool Script_EquipItem(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId((int)tok.number, 1);
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItem(item, bOn: true, (int)ItemStorage.GetEquipSlotByPart(item.GetEquip().partTypeId, (int)item.GetEquip().subTypeId), mbRemove: false, 0L);
		return true;
	}

	public bool Script_RemoveItem(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		ItemEquip entry = ItemEquip.GetEntry((int)tok.number);
		Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItem((int)ItemStorage.GetEquipSlotByPart(entry.partTypeId, (int)entry.subTypeId));
		if (item != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItem(item, bOn: false, -1, mbRemove: true, 0L);
		}
		return true;
	}

	public bool Script_PlayerAttriResetFieldFull(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		switch ((AttriType)(int)tok.number)
		{
		case AttriType.FieldHp:
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetAttriField(AttriType.FieldHp, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.HpMax));
			break;
		case AttriType.FieldMp:
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetAttriField(AttriType.FieldMp, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.MpMax));
			break;
		case AttriType.FieldJingLi:
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetAttriField(AttriType.FieldJingLi, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.JingliMax));
			break;
		case AttriType.FieldQingGong:
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetAttriField(AttriType.FieldQingGong, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax));
			break;
		}
		return true;
	}

	public bool Script_AllowPlayerAction(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		funcParams.GetToken(1, ref tok2);
		if ((int)tok.number == 1)
		{
			PlayerController.Instance.m_AllowPlayerAction = true;
			PlayerController.Instance.canInteract = true;
			PlayerController.Instance.m_bBanMoveByScript = false;
			MainView.instance?.m_ActionMask.SetActivate(active: false);
			PlayerController.Instance.RemoveScriptFlag(PlayerController.PlayerActionFlag.NPC_Script);
		}
		else
		{
			PlayerController.Instance.m_AllowPlayerAction = false;
			PlayerController.Instance.canInteract = false;
			PlayerController.Instance.m_bBanMoveByScript = true;
			MainView.instance?.m_ActionMask.SetActivate(active: true);
			PlayerController.Instance.SetScriptFlag(PlayerController.PlayerActionFlag.NPC_Script);
			if ((int)tok2.number != 1)
			{
				List<long> list = new List<long>();
				for (int i = 0; i < WorldManager.Instance.m_DirList.Count; i++)
				{
					LocatableController locatableController = WorldManager.Instance.m_DirList[i];
					NpcController npcController = locatableController as NpcController;
					if (!(npcController == null) && npcController.m_NpcEntity != null && npcController.m_NpcEntity.IsRandomNpc())
					{
						if (locatableController.m_DistanceSqr2Player > (float)WorldManager.Instance.loaddis)
						{
							break;
						}
						list.Add(locatableController.guid);
					}
				}
				foreach (long item in list)
				{
					WorldManager.Instance.RemoveObject(item);
				}
			}
		}
		return true;
	}

	public bool Script_IsClickNpcFollow(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = (component.entity.m_Controller as UnitController) as NpcController;
		if (npcController == null)
		{
			return false;
		}
		if (npcController.m_NpcFollowComponent.m_bFollowClick)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsTriggerNpcFollow(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = (component.entity.m_Controller as UnitController) as NpcController;
		if (npcController == null)
		{
			return false;
		}
		if (npcController.m_NpcFollowComponent.m_bFollowTrigger)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsNpcInPlayerTeam(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		if (WorldManager.Instance.m_PlayerEntity.m_Team.HavePlayer(num))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsTriggerActived(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		if (WorldManager.Instance.HasEntity(num) && (WorldManager.Instance.FindEntityInDir(num) as AreaTriggerEntity).count == 0)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_GetHuBiaoValue(AutomatScript component, CallFunc funcParams)
	{
		component.PushNumber(WorldManager.Instance.m_PlayerEntity.m_nHuBiao);
		return true;
	}

	public bool Script_IsInHuBiao(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		if (WorldManager.Instance.m_PlayerEntity.m_nHuBiao == num)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsInMap(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		if (WorldManager.Instance.m_CurMapinfo.id == num)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_ActiveDianTi(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		_ = PlayerController.Instance != null;
		return true;
	}

	public bool Script_IsInTutorial(AutomatScript component, CallFunc funcParams)
	{
		if (TutorialManager.Instance.isinTuto)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_ActiveTutorial(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		TutorialManager.Instance.ActiveTuto(tok.str, tok2.str);
		return true;
	}

	public bool Script_ExitNpcFollowScript(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = (component.entity.m_Controller as UnitController) as NpcController;
		if (npcController == null)
		{
			return false;
		}
		UnityEngine.Object.Destroy(npcController.GetComponent<NpcFollowComponent>());
		return true;
	}

	public bool Script_ShowAllFollowNpc(AutomatScript component, CallFunc funcParams)
	{
		if (WorldManager.Instance.m_PlayerEntity == null)
		{
			return false;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_Team == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		bool mbShow = (int)tok.number != 0;
		WorldManager.Instance.m_PlayerEntity.m_Team.ShowFollowNpc(mbShow);
		WorldManager.Instance.m_PlayerEntity.m_Team.ShowQuestFollowNpc(mbShow);
		return true;
	}

	public bool Script_IsTeamFightPower(AutomatScript component, CallFunc funcParams)
	{
		if (WorldManager.Instance.m_PlayerEntity == null)
		{
			return false;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_Team == null)
		{
			return false;
		}
		int teamFightPower = WorldManager.Instance.m_PlayerEntity.m_Team.GetTeamFightPower();
		component.PushNumber(teamFightPower);
		return false;
	}

	public bool Script_IsUnitOwnedSingleItemCount(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		long id = tok.Integer;
		long id2 = tok2.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		DataMgr.ConditionMakeInt64(component.ModId, ref id2, ItemPrototype.IsModReserve);
		if (!(WorldManager.Instance.GetEntity(id) is NpcEntity npcEntity))
		{
			return false;
		}
		component.PushNumber(npcEntity.m_itemStorage.GetItemCount(id2));
		return true;
	}

	public bool Script_IsUnitOwnedSingleItemCountWithCurNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		long scriptNpcId = component.scriptNpcId;
		long id = tok.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, ItemPrototype.IsModReserve);
		if (!(WorldManager.Instance.GetEntity(scriptNpcId) is NpcEntity npcEntity))
		{
			return false;
		}
		component.PushNumber(npcEntity.m_itemStorage.GetItemCount(id));
		return true;
	}

	public bool Script_HasSingleItemByType(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		int skilltype = -1;
		if (funcParams.GetToken(4, ref tok5))
		{
			skilltype = (int)tok5.number;
		}
		int num = (int)tok.number;
		int quality = (int)tok2.number;
		int type = (int)tok3.number;
		int subtype = (int)tok4.number;
		UnitEntity entity = WorldManager.Instance.GetEntity(num);
		NpcEntity npcEntity = entity as NpcEntity;
		if (entity == null)
		{
			return false;
		}
		component.PushNumber(npcEntity.m_itemStorage.HasItemByType(quality, type, subtype, skilltype));
		return true;
	}

	public bool Script_GetUseItemCount(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		WorldManager.Instance.m_PlayerEntity.m_PlayerUsedItemCount.TryGetValue(num, out var value);
		component.PushNumber(value);
		return true;
	}

	public bool Script_GetUseBookItemCount(AutomatScript component, CallFunc funcParams)
	{
		int num = 0;
		foreach (KeyValuePair<long, int> item in WorldManager.Instance.m_PlayerEntity.m_PlayerUsedItemCount)
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(item.Key);
			if (itemPrototype != null && itemPrototype.type == 4 && itemPrototype.subType == 8)
			{
				num += item.Value;
			}
		}
		component.PushNumber(num);
		return true;
	}

	public bool Script_ForceActiveQingGongNode(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		QingGong_node infoById = QingGong_node.GetInfoById((int)tok.number);
		if (infoById == null)
		{
			return false;
		}
		WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.UpGradeNode(infoById.groupId, bCheck: false, bForceUpdate: true, bForceFromScript: true);
		return true;
	}

	public bool Script_ForceActiveJingMaiNode(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		JingMai_node infoById = JingMai_node.GetInfoById((int)tok.number);
		if (infoById == null)
		{
			return false;
		}
		WorldManager.Instance.m_PlayerEntity.m_JingMaiGraphMgr.UpGradeNode(infoById.group, bForceUpdate: true, mbInit: true, 0L);
		return true;
	}

	public bool Script_ClearUseItemCount(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		WorldManager.Instance.m_PlayerEntity.m_PlayerUsedItemCount[num] = 0;
		return true;
	}

	public bool Script_IsUnitOwnEnoughItemsCount(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		UnitEntity entity = WorldManager.Instance.GetEntity((int)tok.number);
		NpcEntity npcEntity = entity as NpcEntity;
		if (entity == null)
		{
			return false;
		}
		bool flag = false;
		if (funcParams.GetToken(2, ref tok3))
		{
			flag = true;
		}
		bool flag2 = true;
		string[] array = tok2.str.Split('&');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('|');
			if (array2.Length != 2)
			{
				DebugManager.ExDebugLogErrorFormat("脚本中参数配置有问题！");
				continue;
			}
			int num = int.Parse(array2[0]);
			int num2 = int.Parse(array2[1]);
			if (npcEntity.m_itemStorage.GetItemCount(num) >= num2)
			{
				flag2 = true;
				if (flag)
				{
					break;
				}
			}
			else
			{
				flag2 = false;
				if (!flag)
				{
					break;
				}
			}
		}
		if (flag2)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsUnitOwnedTypeItem(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		int num = (int)tok.number;
		int type = (int)tok2.number;
		int subType = (int)tok3.number;
		if (!(WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity))
		{
			return false;
		}
		if (npcEntity.m_itemStorage.HasTypeItem(type, subType))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_UnitUseItemWithCount(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		long id = tok.Integer;
		long id2 = tok2.Integer;
		int integer = tok3.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		DataMgr.ConditionMakeInt64(component.ModId, ref id2, ItemPrototype.IsModReserve);
		UnitEntity entity = WorldManager.Instance.GetEntity(id);
		NpcEntity npcEntity = entity as NpcEntity;
		if (entity == null)
		{
			return false;
		}
		Item firstItem = npcEntity.m_itemStorage.GetFirstItem(id2);
		if (firstItem == null)
		{
			return false;
		}
		npcEntity.m_itemStorage.RemoveItem(id2, integer);
		npcEntity.m_itemStorage.OnUseItemSuccess(firstItem, mbPopMsg: false);
		return true;
	}

	public bool Script_UnitUseItemWithCountEx(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		int num = (int)tok.number;
		int itemId = (int)tok2.number;
		int num2 = (int)tok3.number;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit == null)
		{
			return false;
		}
		for (int i = 0; i < num2; i++)
		{
			unit.m_Entity.m_itemStorage.UseItem(itemId);
		}
		return true;
	}

	public bool Script_UnitUseItemImmediately(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		int num = (int)tok.number;
		int itemId = (int)tok2.number;
		if (!(WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity))
		{
			return false;
		}
		npcEntity.m_itemStorage.UseItemImmediately(itemId);
		return true;
	}

	public bool Script_AddNpcSocialValue(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		_ = tok.number;
		if (funcParams.GetToken(3, ref tok4))
		{
			_ = (component.entity.m_Controller as UnitController).m_Entity.guid;
		}
		return true;
	}

	public bool Script_IsNpcSocialValue(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		long targetguid = (int)tok.number;
		if (funcParams.GetToken(2, ref tok3))
		{
			targetguid = (component.entity.m_Controller as UnitController).m_Entity.guid;
		}
		int haoganValue = RelationShipManager.Instance.GetHaoganValue(PlayerController.Instance.guid, targetguid);
		component.PushNumber(haoganValue);
		return true;
	}

	public bool Script_SetNpcShowHideRange(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		long id = tok.Integer;
		long id2 = tok2.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		DataMgr.ConditionMakeInt64(component.ModId, ref id2, NpcPrototype.IsModReserve);
		bool bShow = (int)tok3.number == 1;
		if (id > id2)
		{
			return false;
		}
		for (long num = id; num <= id2; num++)
		{
			SetNpcShow(num, bShow);
		}
		return true;
	}

	public bool Script_SetNpcSocialTalkData(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		CombineNum((int)tok2.number, (int)tok3.number);
		return true;
	}

	public bool Script_IsNpcSocialTalkData(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		CombineNum((int)tok2.number, (int)tok3.number);
		return true;
	}

	public bool Script_TeleportToTeleportController(AutomatScript component, CallFunc funcParams)
	{
		TeleportController teleportController = (TeleportController)component.entity.m_Controller;
		if (teleportController != null)
		{
			teleportController.DoAction();
		}
		return true;
	}

	public bool Script_TeleportToPosition(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		new AutomatToken(AutomatToken.Token.INVALID);
		new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		WorldManager.Instance.TeleportToPos(new Vector3(tok.number, tok2.number, tok3.number));
		return true;
	}

	public bool Script_TeleportToBornPoint(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		int mapid = (int)tok.number;
		int bornid = (int)tok2.number;
		if (funcParams.GetToken(2, ref tok3))
		{
			bornid = CombineNum((int)tok2.number, (int)tok3.number);
		}
		WorldManager.Instance.TeleportToBornPoint(mapid, bornid);
		return true;
	}

	public bool Script_SetNotTriggerNextTime(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AreaTriggerObject.m_triggerId = (int)tok.number;
		return true;
	}

	public static bool Script_HasNotFinishQuestSection(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished((int)tok.number))
		{
			if (!WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestDoing((int)tok2.number) && !WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished((int)tok2.number) && !WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFailed((int)tok2.number))
			{
				component.PushNumber(1);
			}
			else
			{
				component.PushNumber(0);
			}
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_GameOver(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int gameEndId = (int)tok.number;
		if (AppGame.Instance != null)
		{
			AppGame.Instance.GameOver(gameEndId);
		}
		return true;
	}

	public bool Script_FindAttackTarget(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		unitController.FindAttackTarget(tok.number);
		return true;
	}

	public bool Script_BanMove(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if ((int)tok.number == 1)
		{
			PlayerController.Instance.m_bBanMoveByScript = true;
			PlayerController.Instance.m_AllowPlayerAction = false;
			PlayerController.Instance.canInteract = false;
			MainView.instance?.m_ActionMask.SetActivate(active: true);
			PlayerController.Instance.SetScriptFlag(PlayerController.PlayerActionFlag.NPC_Script);
		}
		else
		{
			PlayerController.Instance.m_bBanMoveByScript = false;
			PlayerController.Instance.m_AllowPlayerAction = true;
			PlayerController.Instance.canInteract = true;
			MainView.instance?.m_ActionMask.SetActivate(active: false);
			PlayerController.Instance.RemoveScriptFlag(PlayerController.PlayerActionFlag.NPC_Script);
		}
		return true;
	}

	public bool Script_CrossAttackerAnim2Target(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2) || !funcParams.GetToken(2, ref tok3) || !funcParams.GetToken(3, ref tok4) || !funcParams.GetToken(4, ref tok5))
		{
			return true;
		}
		string[] anim = tok.str.Split('|');
		float number = tok2.number;
		float number2 = tok3.number;
		_ = tok4.number;
		bool flag = true;
		Vector3 targetPos = Vector3.zero;
		float number3 = tok5.number;
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController == null)
		{
			flag = false;
		}
		else
		{
			Vector3 vector = unitController.transform.position - attackTargetController.transform.position;
			if (vector.magnitude < number && Vector3.Dot(unitController.transform.forward, attackTargetController.transform.forward) < 0f)
			{
				targetPos = unitController.transform.position;
				unitController.SetLastAttackTarget(0);
			}
			else
			{
				vector.Normalize();
				targetPos = attackTargetController.transform.position + number * vector;
			}
		}
		unitController.StopMove(playAnim: false);
		if (flag && PlayerController.Instance.m_NextSpellRotation == Quaternion.identity)
		{
			unitController.CrossAnim2Target(anim, targetPos, number2, 0f, number3);
		}
		else
		{
			targetPos = unitController.transform.position + unitController.transform.forward * tok4.number;
			int layerMask = 1 << LayerManager.layerDefault;
			if (Physics.Raycast(targetPos + Vector3.up * 2f, -Vector3.up, out var hitInfo, 3f, layerMask))
			{
				targetPos.y = hitInfo.point.y;
			}
			unitController.CrossAnim2Target(anim, targetPos, 0.99f, 0f, number3);
		}
		return true;
	}

	public bool Script_CrossVictimAnim2Target(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string str = tok.str;
		bool flag = false;
		if (funcParams.GetToken(1, ref tok2))
		{
			flag = true;
		}
		for (int i = 0; i < unitController.m_Victim.Count; i++)
		{
			long guid = unitController.m_Victim[i];
			UnitController unit = WorldManager.Instance.GetUnit(guid);
			if (unit != null && !unit.IsCastingSpellAnim() && unit != null && !unit.IsDead())
			{
				Vector3 vector = unitController.transform.position - unit.transform.position;
				vector.y = 0f;
				if (flag)
				{
					vector = -vector;
				}
				unit.Rotation = Quaternion.LookRotation(vector);
				unit.CrossAnim(str.Split('|'));
				unit.AddBeingComboCount();
			}
		}
		return true;
	}

	public bool Script_HasAttackTarget(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController != null && (attackTargetController.transform.position - unitController.transform.position).magnitude < 10f)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_GetBeingComboCount(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		component.PushNumber(unitController.GetBeingComboCount());
		return true;
	}

	public bool Script_ResetComboCount(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		unitController.ResetBeingComboCount();
		return true;
	}

	public bool Script_HasVictim(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (unitController.m_Victim.Count > 0)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_HasVictimByGuid(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		UnitController unit = WorldManager.Instance.GetUnit(1L);
		if (unit == null)
		{
			component.PushNumber(0);
			return true;
		}
		if (unit.m_Victim.Count > 0 && unit.m_Victim.Contains(num))
		{
			if ((int)tok2.number == 1)
			{
				unit.m_Victim.Remove(num);
			}
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsAnimPlayType(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string str = tok.str;
		if (unitController.m_AnimationComponent.GetCurAnim().Contains(str))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsPlayerAnimPlayType(AutomatScript component, CallFunc funcParams)
	{
		if (PlayerController.Instance == null || PlayerController.Instance.m_AnimationComponent == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string str = tok.str;
		if (PlayerController.Instance.m_AnimationComponent.GetCurAnim().Contains(str))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsPlayerInCombat(AutomatScript component, CallFunc funcParams)
	{
		if (PlayerController.Instance.m_IsInCombat)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_RemoveAnimToObject(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		Animator component2 = GameObject.Find(tok.str).GetComponent<Animator>();
		if (component2 != null)
		{
			UnityEngine.Object.DestroyImmediate(component2);
		}
		return true;
	}

	public bool Script_LoadAnimToObject(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		GameObject gameObject = GameObject.Find(tok.str);
		if (gameObject == null)
		{
			WorldManager.Instance.StartCoroutine(LoadAnimToObjectAsync(tok.str, tok2.str));
			return false;
		}
		Animator animator = gameObject.GetComponent<Animator>();
		RuntimeAnimatorController runtimeAnimatorController = (RuntimeAnimatorController)Resources.Load("Anim/SceneAction/" + tok2.str);
		if (animator == null)
		{
			animator = gameObject.AddComponent<Animator>();
		}
		animator.runtimeAnimatorController = runtimeAnimatorController;
		return true;
	}

	private IEnumerator LoadAnimToObjectAsync(string objName, string assetName)
	{
		int num = 0;
		while (num++ < 200)
		{
			GameObject gameObject = GameObject.Find(objName);
			if (gameObject == null)
			{
				yield return new WaitForFixedUpdate();
				continue;
			}
			Animator animator = gameObject.GetComponent<Animator>();
			RuntimeAnimatorController runtimeAnimatorController = (RuntimeAnimatorController)Resources.Load("Anim/SceneAction/" + assetName);
			if (animator == null)
			{
				animator = gameObject.AddComponent<Animator>();
			}
			animator.runtimeAnimatorController = runtimeAnimatorController;
			break;
		}
		yield return null;
	}

	public bool Script_PlayerCanAttack(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		PlayerController.Instance.m_CanCastSpell = (int)tok.number == 1;
		return true;
	}

	public bool Script_IsAnimPlayProgress(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (funcParams.GetToken(2, ref tok3))
		{
			int num = (int)tok3.number;
			unitController = WorldManager.Instance.GetUnit(num);
			if (unitController == null)
			{
				return true;
			}
		}
		string str = tok.str;
		float number = tok2.number;
		if (unitController.m_AnimationComponent.IsAnimPlayProgressByScript(str, number))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsTargetInWarnRange(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController == null)
		{
			component.PushNumber(0);
			return true;
		}
		if ((attackTargetController.transform.position - unitController.transform.position).magnitude < unitController.m_Entity.m_NpcFight.WarnRangeFront && unitController.IsFacing(attackTargetController, 180f))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_HasEnemyInSight(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (unitController.HasEnemyInSight())
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_BeingAttacked(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (unitController.BeingAttacked())
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsMoveInControl(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (!unitController.IsOutOfControl())
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsNpcWined(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		long id = tok.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		if (funcParams.GetToken(1, ref tok2))
		{
			if (WorldManager.Instance.m_PlayerEntity.m_KilledNpc.Contains(id))
			{
				component.PushNumber(1);
				return true;
			}
			component.PushNumber(0);
			return true;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_WinedNpc.Contains(id))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsNpcRangeWin(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2) || !funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		long id = tok.Integer;
		long id2 = tok2.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		DataMgr.ConditionMakeInt64(component.ModId, ref id2, NpcPrototype.IsModReserve);
		bool flag = false;
		for (long num = id; num <= id2; num++)
		{
			if ((int)tok3.number == 1)
			{
				if (!WorldManager.Instance.m_PlayerEntity.m_KilledNpc.Contains(num))
				{
					flag = true;
				}
			}
			else if (!WorldManager.Instance.m_PlayerEntity.m_WinedNpc.Contains(num))
			{
				flag = true;
			}
		}
		if (flag)
		{
			component.PushNumber(0);
			return true;
		}
		component.PushNumber(1);
		return true;
	}

	public bool Script_MoveToPlayer(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return true;
		}
		float speed = npcController.GetSpeed();
		npcController.TryMoveToPos(PlayerController.Instance.transform.position, 0.1f, speed);
		return true;
	}

	public bool Script_MoveToEnterCombatPos(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return true;
		}
		new AutomatToken(AutomatToken.Token.INVALID);
		float speed = npcController.GetSpeed();
		Vector3 enterFighgPos = npcController.m_Entity.m_EnterFighgPos;
		if (Vector3.Distance(enterFighgPos, npcController.m_DelayPosition) > 0.1f)
		{
			npcController.TryMoveToPos(enterFighgPos, 0.1f, speed);
		}
		npcController.SetInSightCombat(set: false);
		npcController.m_LastFindEnemyTime = 0.0;
		PlayerController.Instance.ResetAttackTarget(npcController.m_Entity.guid);
		if (npcController.m_Entity.m_CompareWithPlayer && npcController.GetAttackTarget() == WorldManager.Instance.m_PlayerEntity.guid)
		{
			npcController.ExitFightScript();
			npcController.m_Entity.m_nHostileColor = HOSTILE_COLOR.HOS_COLOR_NO;
			if (npcController.m_UnitHead != null)
			{
				npcController.m_UnitHead.ShowName(mbShow: true);
			}
			npcController.LeaveCompare(pkResult: true);
			npcController.m_Entity.m_CanInteract = true;
		}
		else if (npcController.m_Entity.m_RobbedByPlayer && npcController.GetAttackTarget() == WorldManager.Instance.m_PlayerEntity.guid)
		{
			npcController.ExitFightScript();
			npcController.m_Entity.m_nHostileColor = HOSTILE_COLOR.HOS_COLOR_NO;
			if (npcController.m_UnitHead != null)
			{
				npcController.m_UnitHead.ShowName(mbShow: true);
			}
			npcController.m_Entity.m_RobbedByPlayer = false;
			if (npcController.m_AutomatAIScript.m_nScriptID > 0)
			{
				npcController.m_AutomatAIScript.JumpState(npcController.m_LastScriptName);
				npcController.m_MoveComponent.StartFindWay();
			}
			npcController.m_AutomatAIScript.m_bUpdateable = true;
			PlayerController.Instance.compareTarget = null;
			npcController.m_Entity.m_CanInteract = true;
		}
		return true;
	}

	public bool Script_ResetHPMP(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		unitController.m_Entity.m_AttriManager.ResetFieldFull();
		unitController.m_UnitHead.RefreshHp();
		return true;
	}

	public bool Script_SlopeMove(AutomatScript component, CallFunc funcParams)
	{
		if (Debuger.EnableLog)
		{
			Debuger.Log("Script_SlopeMove");
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		float number = tok.number;
		float num = tok2.number;
		float speed = 2f;
		if (funcParams.GetToken(2, ref tok3))
		{
			speed = tok3.number;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController == null)
		{
			return true;
		}
		Vector3 position = unitController.transform.position;
		Vector3 vector = attackTargetController.transform.position - position;
		if (num > vector.magnitude)
		{
			num = vector.magnitude;
		}
		Vector3 des = Tools.RotatePointAroundPivot(position + (attackTargetController.transform.position - position).normalized * num, position, number);
		unitController.AutoFindWay(des, 0.1f, speed);
		unitController.m_SlopMove = true;
		return true;
	}

	public bool Script_SlopeMoveAuto(AutomatScript component, CallFunc funcParams)
	{
		if (Debuger.EnableLog)
		{
			Debuger.Log("Script_SlopeMove");
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		float angle = 30f;
		if (m_gSlopeDirectionLeft)
		{
			angle = -30f;
		}
		m_gSlopeDirectionLeft = !m_gSlopeDirectionLeft;
		float speed = 2f;
		if (funcParams.GetToken(0, ref tok))
		{
			speed = tok.number;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController == null)
		{
			return true;
		}
		Vector3 position = unitController.transform.position;
		float magnitude = (attackTargetController.transform.position - position).magnitude;
		float num = magnitude / 2f;
		if (num < 1f)
		{
			num = magnitude;
		}
		Vector3 des = Tools.RotatePointAroundPivot(position + (attackTargetController.transform.position - position).normalized * num, position, angle);
		unitController.AutoFindWay(des, 0.1f, speed);
		unitController.m_SlopMove = true;
		return true;
	}

	public bool Script_HasFightState(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (unitController.HasFlag((int)tok.number))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_AddFightState(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		unitController.SetFlag((int)tok.number);
		return true;
	}

	public bool Script_RemoveFightState(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		unitController.RemoveFlag((int)tok.number);
		return true;
	}

	public bool Script_IsInTargetAttackRange(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			component.PushNumber(0);
			return true;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController == null)
		{
			component.PushNumber(0);
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2) || !funcParams.GetToken(2, ref tok3))
		{
			component.PushNumber(0);
			return true;
		}
		int num = (int)tok.number;
		int num2 = (int)tok2.number;
		int num3 = (int)tok3.number;
		bool flag = false;
		if (funcParams.GetToken(3, ref tok4))
		{
			flag = (int)tok4.number == 1;
		}
		if ((unitController.transform.position - attackTargetController.transform.position).magnitude > (float)num2)
		{
			component.PushNumber(0);
			return true;
		}
		switch (num)
		{
		case 1:
		{
			Vector3 vector = attackTargetController.transform.forward;
			if (flag)
			{
				vector = -vector;
			}
			if (attackTargetController.IsFacingDir(unitController, vector, num3))
			{
				component.PushNumber(1);
				return true;
			}
			break;
		}
		case 2:
		{
			Vector3 forward = attackTargetController.transform.forward;
			forward.y = 0f;
			forward.Normalize();
			Vector3 p = attackTargetController.transform.position + forward * -100000f;
			Vector3 p2 = attackTargetController.transform.position + forward * 100000f;
			float num4 = Tools.DisPoint2Line(unitController.transform.position, p, p2);
			float num5 = num3;
			if (num4 <= num5 / 2f)
			{
				component.PushNumber(1);
				return true;
			}
			break;
		}
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsFriendBeAttack(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		float number = tok.number;
		float number2 = tok2.number;
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController == null)
		{
			return true;
		}
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			NpcController npcController = item.Value as NpcController;
			if (!(npcController == null) && !(npcController == unitController) && Time.realtimeSinceStartup - npcController.m_LastBeAttackTime < number2 && (npcController.transform.position - attackTargetController.transform.position).magnitude < number)
			{
				component.PushNumber(1);
				return true;
			}
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsPlayerOnWater(AutomatScript component, CallFunc funcParams)
	{
		if (PlayerController.Instance.m_PlayerStateComponent.IsPlayerOnWater())
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsTargetNotOnNav(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController != null && MoveComponent.GetPositionOnNavMesh(attackTargetController.transform.position, out var _))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsOnWater(AutomatScript component, CallFunc funcParams)
	{
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsNeedSlopeMove(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		float number = tok.number;
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController == null)
		{
			return true;
		}
		Vector3 position = attackTargetController.transform.position;
		Vector3 position2 = unitController.transform.position;
		if ((position2 - position).magnitude < 2f)
		{
			return true;
		}
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			NpcController npcController = item.Value as NpcController;
			if (!(npcController == null) && !(npcController == unitController) && !npcController.m_SlopMove && !(npcController.m_AnimationComponent.GetCurAnim() == "idle") && !(npcController.m_AnimationComponent.GetCurAnim() == "") && Tools.GetPointToLineDistance(npcController.transform.position, position2, position) < number)
			{
				component.PushNumber(1);
				return true;
			}
		}
		return true;
	}

	public bool Script_MoveFootBack(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		float num = unitController.m_Entity.m_NpcFight.CombatRange - 0.2f;
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController == null)
		{
			return true;
		}
		num = UnityEngine.Random.Range(tok.number, tok2.number);
		float speed = 3.2f;
		if (funcParams.GetToken(2, ref tok3))
		{
			speed = tok3.number;
		}
		Vector3 des = unitController.transform.position + (unitController.transform.position - attackTargetController.transform.position).normalized * num;
		unitController.AutoFindWay(des, 0.1f, speed, null, STATE_ID.ACTION_STATE_COMBATRUN_BACK, frontFace: false);
		return true;
	}

	public bool Script_MoveTargetBase(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (unitController.HasFlag(13))
		{
			return true;
		}
		float num = unitController.m_Entity.m_NpcFight.CombatRange - 0.2f;
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		num = UnityEngine.Random.Range(tok.number, tok2.number);
		float speed = unitController.GetSpeed();
		if (funcParams.GetToken(2, ref tok3))
		{
			speed = tok3.number;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController != null)
		{
			Vector3 des = attackTargetController.transform.position + (unitController.transform.position - attackTargetController.transform.position).normalized * num;
			if ((unitController.transform.position - attackTargetController.transform.position).magnitude > num)
			{
				unitController.AutoFindWay(des, 0.1f, speed);
			}
			else
			{
				unitController.AutoFindWay(des, 0.1f, speed, null, STATE_ID.ACTION_STATE_COMBATRUN_BACK, frontFace: false);
			}
			unitController.ResetBeingComboCount();
		}
		return true;
	}

	public bool Script_MoveFootBackTargetBase(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		float num = unitController.m_Entity.m_NpcFight.CombatRange - 0.2f;
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController == null)
		{
			return true;
		}
		num = UnityEngine.Random.Range(tok.number, tok2.number);
		float speed = 3.2f;
		if (funcParams.GetToken(2, ref tok3))
		{
			speed = tok3.number;
		}
		Vector3 des = attackTargetController.transform.position + (unitController.transform.position - attackTargetController.transform.position).normalized * num;
		unitController.AutoFindWay(des, 0.1f, speed, null, STATE_ID.ACTION_STATE_COMBATRUN_BACK, frontFace: false);
		return true;
	}

	public bool Script_IsClimingTree(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return true;
		}
		if (npcController.m_bIsClimingTree)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_ClimeTree(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok6 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2) || !funcParams.GetToken(2, ref tok3) || !funcParams.GetToken(3, ref tok4) || !funcParams.GetToken(4, ref tok5) || !funcParams.GetToken(5, ref tok6))
		{
			return true;
		}
		Vector3 startPos = new Vector3(tok.number, tok2.number, tok3.number);
		float number = tok4.number;
		float number2 = tok5.number;
		GameObject tree = GameObject.Find(tok6.str);
		npcController.ClimeTree(tree, startPos, number, number2);
		return true;
	}

	public bool Script_ResetTree(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		GameObject.Find(tok.str).GetComponent<Animator>().Play("wan_back");
		return true;
	}

	public bool Script_TryMoveToTarget(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (unitController.HasFlag(13))
		{
			return true;
		}
		float num = unitController.m_Entity.m_NpcFight.CombatRange - 0.2f;
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		new AutomatToken(AutomatToken.Token.INVALID);
		new AutomatToken(AutomatToken.Token.INVALID);
		new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		num = tok.number;
		float speed = unitController.GetSpeed();
		unitController.HasEnemyInSight();
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController != null)
		{
			if (!MoveComponent.GetPositionOnNavMesh(attackTargetController.transform.position, out var _))
			{
				return true;
			}
			Vector3 vector = unitController.transform.position - attackTargetController.transform.position;
			int slot = attackTargetController.GetSlot(unitController.m_Entity.guid);
			vector = Quaternion.AngleAxis(-45 * slot, Vector3.up) * vector;
			vector.Normalize();
			Vector3 dest = attackTargetController.transform.position + vector * num;
			unitController.TryMoveToPos(dest, 0.1f, speed, STATE_ID.ACTION_STATE_RUN, forceMove: false, speed == 0f);
		}
		return true;
	}

	public bool Script_MoveToTarget(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (unitController.HasFlag(13))
		{
			return true;
		}
		float num = unitController.m_Entity.m_NpcFight.CombatRange - 0.2f;
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		num = UnityEngine.Random.Range(tok.number, tok2.number);
		float speed = unitController.GetSpeed();
		if (funcParams.GetToken(2, ref tok3))
		{
			speed = tok3.number;
		}
		bool playAnim = true;
		if (funcParams.GetToken(3, ref tok4) && (int)tok4.number == 0)
		{
			playAnim = false;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController != null)
		{
			Vector3 vector = unitController.transform.position - attackTargetController.transform.position;
			vector.Normalize();
			Vector3 des = attackTargetController.transform.position + vector * num;
			unitController.AutoFindWay(des, 0.1f, speed, null, STATE_ID.ACTION_STATE_RUN, frontFace: true, "", playAnim);
			unitController.ResetBeingComboCount();
		}
		return true;
	}

	public bool Script_IsRotateFinish(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (!unitController.m_MoveComponent.m_IsMoveRotate)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_PrepareAttack(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		unitController.m_PrepareAttack = (int)tok.number == 1;
		return true;
	}

	public bool Script_HasFriendPrepareAttack(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			UnitController unitController2 = item.Value as UnitController;
			if (!(unitController2 == null) && !(unitController2 == unitController) && unitController2.m_PrepareAttack)
			{
				component.PushNumber(1);
				return true;
			}
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_EnableRootMove(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		if (num == 0)
		{
			PlayerController.Instance.m_EnableRootMove = false;
		}
		else
		{
			PlayerController.Instance.m_EnableRootMove = true;
			if (num == 1)
			{
				PlayerController.Instance.m_EnableRootMoveGravity = true;
			}
			else
			{
				PlayerController.Instance.m_EnableRootMoveGravity = false;
			}
		}
		return true;
	}

	public bool Script_EnableNpcRootMove(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		NpcController npcController = WorldManager.Instance.GetUnit(num) as NpcController;
		if (npcController != null)
		{
			if ((int)tok2.number == 1)
			{
				npcController.m_EnableRootMove = true;
			}
			else
			{
				npcController.m_EnableRootMove = false;
			}
		}
		return true;
	}

	public bool Script_EnableTargetRootMove(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController != null)
		{
			int num = (int)tok.number;
			if (num == 0)
			{
				attackTargetController.m_EnableRootMove = false;
			}
			else
			{
				attackTargetController.m_EnableRootMove = true;
				if (num == 1)
				{
					attackTargetController.m_EnableRootMoveGravity = true;
				}
				else
				{
					attackTargetController.m_EnableRootMoveGravity = false;
				}
			}
		}
		return true;
	}

	public bool Script_HasFriendInDis(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		float number = tok.number;
		int num = (int)tok2.number;
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		Vector3 dest = unitController.transform.position;
		if (funcParams.GetToken(2, ref tok3))
		{
			unitController.m_MoveComponent.GetDestination(ref dest);
		}
		int num2 = 0;
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			NpcController npcController = item.Value as NpcController;
			if (!(npcController == null) && !(npcController == unitController) && (npcController.transform.position - dest).magnitude < number)
			{
				num2++;
				if (num2 >= num)
				{
					component.PushNumber(1);
					return true;
				}
			}
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_HasFriendInDisIgnoreMove(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		float number = tok.number;
		int num = (int)tok2.number;
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		Vector3 dest = unitController.transform.position;
		if (funcParams.GetToken(2, ref tok3))
		{
			unitController.m_MoveComponent.GetDestination(ref dest);
		}
		int num2 = 0;
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			UnitController unitController2 = item.Value as UnitController;
			if (!(unitController2 == null) && unitController2.m_MoveComponent.IsNavStop() && !unitController2.m_MoveComponent.m_IsMoveRotate && (unitController2.transform.position - dest).magnitude < number)
			{
				num2++;
				if (num2 >= num)
				{
					component.PushNumber(1);
					return true;
				}
			}
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_SetInWarnCombat(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if ((int)tok.number == 1)
		{
			unitController.SetInWarnCombat(set: true);
		}
		else
		{
			unitController.SetInWarnCombat(set: false);
		}
		return true;
	}

	public bool Script_IsFriendInCombat(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			UnitController unitController2 = item.Value as UnitController;
			if (!(unitController2 == null) && unitController2.IsInSightCombat() && (unitController2.transform.position - unitController.transform.position).magnitude < tok.number)
			{
				component.PushNumber(1);
				return true;
			}
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_MoveToTargetRotateAuto2(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		float number = tok.number;
		float minInclusive = 1f;
		float maxInclusive = 1f;
		if (funcParams.GetToken(1, ref tok2) && funcParams.GetToken(2, ref tok3))
		{
			minInclusive = tok2.number;
			maxInclusive = tok3.number;
		}
		float num = UnityEngine.Random.Range(minInclusive, maxInclusive);
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController != null)
		{
			Vector3 vector = attackTargetController.transform.position;
			Vector3 position = unitController.transform.position;
			float num2 = UnityEngine.Random.Range(-90f, 90f);
			if (num != 0f)
			{
				Vector3 vector2 = Quaternion.AngleAxis(-90f, Vector3.up) * (position - vector);
				vector2.Normalize();
				vector = ((!(num2 >= 0f)) ? (attackTargetController.transform.position - vector2 * num) : (attackTargetController.transform.position + vector2 * num));
			}
			Vector3 vector3 = Quaternion.AngleAxis(num2, Vector3.up) * (position - vector);
			vector3.Normalize();
			Vector3 targetPoint = vector + vector3 * (position - vector).magnitude;
			unitController.m_MoveComponent.MoveToTargetRotate(vector, targetPoint, number);
		}
		return true;
	}

	public bool Script_MoveToTargetRotateAuto(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		float number = tok.number;
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController != null)
		{
			List<int> list = new List<int>();
			foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
			{
				UnitController unitController2 = item.Value as UnitController;
				if (!(unitController2 == null) && unitController2.GetAttackTarget() == unitController.GetAttackTarget())
				{
					list.Add(unitController2.m_MoveComponent.m_nTargetSlot);
				}
			}
			int num = 0;
			bool flag = false;
			for (num = 2; num < 8; num += 2)
			{
				if (!list.Contains(num))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				for (num = 1; num < 8; num += 2)
				{
					if (!list.Contains(num))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				num = UnityEngine.Random.Range(0, 8);
			}
			Vector3 targetPoint = (Quaternion.AngleAxis(num * 45, Vector3.up) * attackTargetController.transform.forward).normalized * (attackTargetController.transform.position - unitController.transform.position).magnitude + attackTargetController.transform.position;
			unitController.m_MoveComponent.MoveToTargetRotate(attackTargetController.transform.position, targetPoint, number);
			unitController.m_MoveComponent.m_nTargetSlot = num;
		}
		return true;
	}

	public bool Script_MoveToTargetRotateAuto3(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		float number = tok.number;
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController == null)
		{
			return true;
		}
		Vector3 position = unitController.transform.position;
		Vector3 position2 = attackTargetController.transform.position;
		for (int i = 0; i < g_nNearByAngle.Length; i++)
		{
			float angle = g_nNearByAngle[i];
			Vector3 vector = Tools.RotatePointAroundPivot(position, position2, angle);
			bool flag = false;
			foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
			{
				NpcController npcController = item.Value as NpcController;
				if (!(npcController == null) && !(npcController == unitController) && (double)(npcController.transform.position - vector).magnitude < 0.6)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				unitController.m_MoveComponent.MoveToTargetRotate(position2, vector, number);
				return true;
			}
		}
		return true;
	}

	public bool Script_MoveToTargetRotate(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		float number = tok2.number;
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController != null)
		{
			Vector3 vector = Quaternion.AngleAxis(num * 45, Vector3.up) * attackTargetController.transform.forward;
			Vector3 positionOnNavMesh = MoveComponent.GetPositionOnNavMesh(attackTargetController.transform.position);
			Vector3 targetPoint = vector.normalized * (positionOnNavMesh - unitController.transform.position).magnitude + positionOnNavMesh;
			unitController.m_MoveComponent.MoveToTargetRotate(positionOnNavMesh, targetPoint, number);
			unitController.m_MoveComponent.m_nTargetSlot = num;
		}
		return true;
	}

	public bool Script_GetRotateToTargetDis(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController != null)
		{
			component.PushNumber((attackTargetController.transform.position - unitController.m_MoveComponent.m_PivotPoint).magnitude);
			return true;
		}
		component.PushNumber(9999);
		return true;
	}

	public bool Script_StopRotateToTarget(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		unitController.m_MoveComponent.StopMoveRotate();
		return true;
	}

	public bool Script_GetDisToTarget(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController != null)
		{
			component.PushNumber((unitController.transform.position - attackTargetController.transform.position).magnitude);
			return true;
		}
		component.PushNumber(9999);
		return true;
	}

	public bool Script_ShouldRefreshMoveToTarget(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (unitController.m_MoveComponent.IsNavStop() && unitController.CanMove() && unitController.HasEnemyInSight() && !unitController.IsAttackInRange())
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsAttackInRange(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (unitController.IsAttackInRange())
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsOutOfAttackInRange(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (!unitController.IsAttackInRange())
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsCastingSpell(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			int num = (int)tok.number;
			unitController = WorldManager.Instance.GetUnit(num);
			if (unitController == null)
			{
				component.PushNumber(0);
				return true;
			}
		}
		if (unitController.IsCastingSpellAnim() || unitController.m_ChargingSpell != null || unitController.m_CurSpellList.Count > 0)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsCastingSpell2(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			int num = (int)tok.number;
			unitController = WorldManager.Instance.GetUnit(num);
			if (unitController == null)
			{
				component.PushNumber(0);
				return true;
			}
		}
		if (unitController.IsCastingSpellAnim() || unitController.m_ChargingSpell != null || unitController.m_CurSpellList.Count > 0 || EffectManager.Instance.GetEffectTransform(unitController.m_nSpellSfx) != null)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsCastingSpell3(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			int num = (int)tok.number;
			unitController = WorldManager.Instance.GetUnit(num);
			if (unitController == null)
			{
				component.PushNumber(0);
				return true;
			}
		}
		if (unitController.m_ChargingSpell != null || unitController.m_CurSpellList.Count > 0)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_Attack(AutomatScript component, CallFunc funcParams)
	{
		return true;
	}

	public bool Script_IsInChaos(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (unitController.HasFlag(15))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsFightRandomSuc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (funcParams.GetToken(0, ref tok))
		{
			unitController = WorldManager.Instance.GetUnit(tok.numberInt);
		}
		if (unitController == null)
		{
			return true;
		}
		float num = (unitController.m_Entity.GetZhanLi() - PlayerController.Instance.m_Entity.GetZhanLi()) / 1000f / 425f;
		float num2 = (0.2f + num * num) * (1f + (float)unitController.m_Entity.m_AttriManager.GetAttriResult(AttriType.WuXing) / 100f * 0.05f) * 100f;
		if ((float)UnityEngine.Random.Range(0, 100) < num2)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsInCoolDown(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (funcParams.GetToken(1, ref tok2))
		{
			unitController = WorldManager.Instance.GetUnit(tok2.numberInt);
		}
		if (unitController == null)
		{
			return true;
		}
		if (unitController.IsInCoolDown(tok.numberInt))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsInSpellRange(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController == null)
		{
			return true;
		}
		float magnitude = (unitController.transform.position - attackTargetController.transform.position).magnitude;
		long[] spellList = NpcFight.GetSpellList(unitController.m_Entity.m_NpcFight);
		if (spellList != null)
		{
			for (int i = 0; i < spellList.Length; i++)
			{
				SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(spellList[i]);
				if (spellProtype != null && SpellEffect.mTemplateList.TryGetValue(spellProtype.effectValue[0], out var value) && magnitude < value.effectRange)
				{
					component.PushNumber(1);
					return true;
				}
			}
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_HasSpellByDesignType(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (unitController.GetAllDesignTypeSpell((int)tok.number).Count > 0)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_SetForceNotCull(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		UnitController unit = WorldManager.Instance.GetUnit((int)tok.number);
		if (unit == null)
		{
			return true;
		}
		unit.m_ForceShow = (int)tok2.number == 1;
		return true;
	}

	public bool Script_CastSpellByDesignType(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (unitController.IsOutOfControl())
		{
			return true;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		long num = 0L;
		List<long> allDesignTypeSpell = unitController.GetAllDesignTypeSpell((int)tok.number);
		num = ((allDesignTypeSpell.Count != 0) ? allDesignTypeSpell[UnityEngine.Random.Range(0, allDesignTypeSpell.Count)] : (-1));
		if (unitController.m_SilencedSpellList.Contains(num))
		{
			return true;
		}
		if (num != -1)
		{
			if (attackTargetController != null)
			{
				unitController.LookAtTarget(attackTargetController);
			}
			unitController.CastSpellDirect(num, 0L, doEffect: false, null, changePianXiang: true);
		}
		return true;
	}

	public bool Script_CastInRangeSpell(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (unitController.IsOutOfControl())
		{
			return true;
		}
		UnitController attackTargetController = unitController.GetAttackTargetController();
		if (attackTargetController == null)
		{
			return true;
		}
		List<long> list = new List<long>();
		float magnitude = (unitController.transform.position - attackTargetController.transform.position).magnitude;
		long[] spellList = NpcFight.GetSpellList(unitController.m_Entity.m_NpcFight);
		if (spellList != null)
		{
			foreach (long num in spellList)
			{
				SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(num);
				if (spellProtype != null && SpellEffect.mTemplateList.TryGetValue(spellProtype.effectValue[0], out var value) && (magnitude < value.effectRange || (int)tok.number == 999) && !unitController.IsInCoolDown(num))
				{
					list.Add(num);
				}
			}
		}
		if (list.Count > 0)
		{
			long num2 = list[UnityEngine.Random.Range(0, list.Count)];
			if (unitController.m_SilencedSpellList.Contains(num2))
			{
				return true;
			}
			unitController.LookAtTarget(attackTargetController);
			unitController.CastSpellDirect(num2, 0L, doEffect: false, null, changePianXiang: true);
		}
		return true;
	}

	public bool Script_CastSpellFromList(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		long[] spellList = NpcFight.GetSpellList(unitController.m_Entity.m_NpcFight);
		List<long> list = new List<long>();
		if (spellList != null)
		{
			foreach (long num in spellList)
			{
				if (SpellPrototype.GetSpellProtype(num) != null)
				{
					list.Add(num);
				}
			}
		}
		if (list.Count > 0)
		{
			long num2 = list[UnityEngine.Random.Range(0, list.Count)];
			if (unitController.m_SilencedSpellList.Contains(num2))
			{
				return true;
			}
			UnitController attackTargetController = unitController.GetAttackTargetController();
			if (attackTargetController != null)
			{
				unitController.LookAtTarget(attackTargetController);
			}
			unitController.CastSpellDirect(num2, 0L, doEffect: false, null, changePianXiang: true);
		}
		return true;
	}

	public bool Script_IsPostCastDelay(AutomatScript component, CallFunc funcParams)
	{
		if (PlayerController.Instance.PostCastDelay())
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_CastSpellRootMove(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		int num = (int)tok.number;
		if (PlayerController.Instance.m_NextSpellRotation != Quaternion.identity)
		{
			PlayerController.Instance.Rotation = PlayerController.Instance.m_NextSpellRotation;
		}
		else
		{
			unitController.LookAtTarget(unitController.GetAttackTargetController());
		}
		unitController.CastSpellDirect(num, unitController.GetAttackTarget(), doEffect: false, null, changePianXiang: true);
		return true;
	}

	public bool Script_CastSpell(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		int num = (int)tok.number;
		unitController.LookAtTarget(unitController.GetAttackTargetController());
		unitController.CastSpellDirect(num, unitController.GetAttackTarget(), doEffect: false, null, changePianXiang: true);
		return true;
	}

	public bool isIgnoreNpcAttack(UnitController battleUnit)
	{
		return battleUnit.m_entity.m_EntityType != EntityType.P_PLAYER;
	}

	public bool Script_PrintLog(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		funcParams.GetToken(0, ref tok);
		return true;
	}

	public bool Script_ClearSpellRotation(AutomatScript component, CallFunc funcParams)
	{
		PlayerController.Instance.m_NextSpellRotation = Quaternion.identity;
		return true;
	}

	public bool Script_CastAttackEffect(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		int num = 0;
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			num = (int)tok.number;
		}
		if (funcParams.GetToken(1, ref tok2))
		{
			unitController = WorldManager.Instance.GetUnit((int)tok2.number);
		}
		if (unitController == null)
		{
			return true;
		}
		unitController.CastEffect(num, null, 0L);
		return true;
	}

	public bool Script_RemoveAttackEffect(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		int num = 0;
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			num = (int)tok.number;
		}
		if (funcParams.GetToken(1, ref tok2))
		{
			unitController = WorldManager.Instance.GetUnit((int)tok2.number);
		}
		if (unitController == null)
		{
			return true;
		}
		unitController.RemoveSpellAuraBySpellEffectId(num, unitController, forceRemove: true);
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetDirty();
		return true;
	}

	public bool Script_RotateToInputOrTarget(AutomatScript component, CallFunc funcParams)
	{
		if (WorldManager.Instance.IsPlayer(component.entity.guid))
		{
			if (PlayerController.Instance.m_NextSpellRotation != Quaternion.identity)
			{
				PlayerController.Instance.Rotation = PlayerController.Instance.m_NextSpellRotation;
			}
			else
			{
				UnitController attackTargetController = PlayerController.Instance.GetAttackTargetController();
				if (attackTargetController != null)
				{
					PlayerController.Instance.LookAtTarget(attackTargetController);
				}
			}
		}
		return true;
	}

	public bool Script_SetComsumeQingGong(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		PlayerController.Instance.m_PlayerStateComponent.m_ComsumeQingGong = (int)tok.number == 1;
		return true;
	}

	public bool Script_OutOfPlayerRange(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if ((unitController.transform.position - PlayerController.Instance.transform.position).sqrMagnitude > tok.number * tok.number)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_OutOfYRange(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (unitController.OutOfYRange((int)tok.number))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_OutOfTrackingRange(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		if (unitController.OutOfTrackingRange())
		{
			if (unitController.m_OutOfTrackingRangeTime > 0f)
			{
				if (Time.time - unitController.m_OutOfTrackingRangeTime > 6f)
				{
					unitController.m_OutOfTrackingRangeTime = 0f;
					unitController.m_UnitHead.ShowOrHideOutOfCombatIcon(isShow: false);
					component.PushNumber(1);
					return true;
				}
				component.PushNumber(0);
				return true;
			}
			unitController.m_OutOfTrackingRangeTime = Time.time;
			unitController.m_UnitHead.ShowOrHideOutOfCombatIcon(isShow: true);
			component.PushNumber(0);
			return true;
		}
		if (unitController.m_UnitHead == null)
		{
			return true;
		}
		unitController.m_UnitHead.ShowOrHideOutOfCombatIcon(isShow: false);
		unitController.m_OutOfTrackingRangeTime = 0f;
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsAnimPlaying(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string str = tok.str;
		if (unitController.m_AnimationComponent.GetCurAnim() == str)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsAnimatorPlayingNotTransation(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string str = tok.str;
		if (!unitController.m_AnimationComponent.IsAnimName(str))
		{
			component.PushNumber(0);
			return true;
		}
		if (unitController.m_AnimationComponent.IsInTransition())
		{
			component.PushNumber(0);
			return true;
		}
		component.PushNumber(1);
		return true;
	}

	public bool Script_IsAnimNotPlaying(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string str = tok.str;
		if (unitController.m_AnimationComponent.GetCurAnim() == str)
		{
			component.PushNumber(0);
			return true;
		}
		component.PushNumber(1);
		return true;
	}

	public bool Script_Freeze(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		float waitTime = 0f;
		float freezeTime = 0.1f;
		if (funcParams.GetToken(0, ref tok))
		{
			waitTime = tok.number;
			if (funcParams.GetToken(1, ref tok2))
			{
				freezeTime = tok2.number;
			}
		}
		PlayerController.Instance.WaitFreeze(waitTime, freezeTime);
		return true;
	}

	public bool Script_PlayVictimSfx(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string str = tok.str;
		funcParams.GetToken(1, ref tok2);
		for (int i = 0; i < unitController.m_Victim.Count; i++)
		{
			long guid = unitController.m_Victim[i];
			UnitController unit = WorldManager.Instance.GetUnit(guid);
			if (unit != null)
			{
				GameObject gameObject = UnityHelper.FindContain(unit.gameObject, "Bip001 Spine2");
				if (gameObject != null && !unit.m_Entity.m_hideVictimSfx && unit.m_Entity.m_NpcPrototype.NpcSubType != NpcPrototype.NPC_SUB_TYPE.NST_ARCHITECTURE)
				{
					EffectManager.Instance.PlayEffect(unit, str, unit.gameObject, follow: false, gameObject.transform.position, unit.gameObject.transform.rotation, Vector3.one);
				}
			}
		}
		return true;
	}

	public bool Script_PlayAttackerSfx(AutomatScript component, CallFunc funcParams)
	{
		UnitController unitController = component.entity.m_Controller as UnitController;
		if (unitController == null)
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string str = tok.str;
		bool follow = true;
		if (funcParams.GetToken(1, ref tok2))
		{
			follow = false;
		}
		unitController.m_nAttackSfx = EffectManager.Instance.PlayEffect(unitController, str, unitController.gameObject, follow);
		return true;
	}

	public bool Script_RemoveNpcSfx(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		UnitController unit = WorldManager.Instance.GetUnit((int)tok.number);
		if (unit == null)
		{
			return true;
		}
		EffectManager.Instance.RemoveEffect(unit.m_nAttackSfx);
		return true;
	}

	public bool Script_PlayNpcSfx(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		UnitController unit = WorldManager.Instance.GetUnit((int)tok.number);
		if (unit == null)
		{
			return true;
		}
		string str = tok2.str;
		bool follow = true;
		if (funcParams.GetToken(2, ref tok3))
		{
			follow = false;
		}
		if (funcParams.GetToken(3, ref tok4))
		{
			float number = tok4.number;
			unit.m_nAttackSfx = EffectManager.Instance.PlayEffect(unit, str, unit.gameObject, follow: true, unit.gameObject.transform.position, Quaternion.identity, Vector3.one, isFlush: false, null, isUI: false, number);
		}
		else
		{
			unit.m_nAttackSfx = EffectManager.Instance.PlayEffect(unit, str, unit.gameObject, follow);
		}
		if (funcParams.GetToken(4, ref tok5))
		{
			EffectManager.Instance.SetEffectFixedRotation(unit.m_nAttackSfx);
		}
		return true;
	}

	public bool Script_IsRecodeInput(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			int item = (int)tok.number;
			if (PlayerController.Instance.m_RecodedInput.Contains(item))
			{
				component.PushNumber(1);
				return true;
			}
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsPlayerCanCombo(AutomatScript component, CallFunc funcParams)
	{
		if (PlayerController.Instance != null && PlayerController.Instance.m_CanCombo)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_DisableCanCombo(AutomatScript component, CallFunc funcParams)
	{
		PlayerController.Instance.m_CanCombo = false;
		return true;
	}

	public bool Script_ClearRecodeInput(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			float number = tok.number;
			PlayerController.Instance.WaitClearRecodeInput(number);
		}
		else
		{
			PlayerController.Instance.ClearRecodeInput();
		}
		return true;
	}

	public bool Script_IsChessOver(AutomatScript component, CallFunc funcParams)
	{
		if (ChessView.m_game != null && ChessView.m_game.gameStatus != GameModel.GameStatus.PLAYING)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsChessPlayerWin(AutomatScript component, CallFunc funcParams)
	{
		if (ChessView.m_game == null || ChessView.m_game.gameStatus == GameModel.GameStatus.WIN)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsBeingAttacked(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		int num = (int)tok.number;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit != null && unit.m_AnimationComponent != null && unit.m_AnimationComponent.IsMatchCurState(STATE_ID.ACTION_STATE_HURT))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_IsMatchCondition(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (ConditionCheck.IsMatchConditions(tok.str))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_OpenSelectQuestReward(AutomatScript component, CallFunc funcParams)
	{
		QuestPrototype infoById = QuestPrototype.GetInfoById(101001L);
		if (infoById == null)
		{
			return false;
		}
		long rewardid = infoById.rewardid;
		if (rewardid == 0L)
		{
			return false;
		}
		List<Loot_items> infoByGroupID = Loot_items.GetInfoByGroupID(rewardid);
		if (infoByGroupID.Count <= 0)
		{
			return false;
		}
		QuestRewardSelectView questRewardSelectView = MainUILayer.Instance.PushForm("QuestRewardSelectView") as QuestRewardSelectView;
		if (questRewardSelectView == null)
		{
			return false;
		}
		List<RewardItemData> list = new List<RewardItemData>();
		for (int i = 0; i < infoByGroupID.Count; i++)
		{
			RewardItemData rewardItemData = new RewardItemData();
			sbyte loottype = infoByGroupID[i].loottype;
			if (loottype == 0)
			{
				rewardItemData.itemId = infoByGroupID[i].lootItemid;
			}
			else
			{
				rewardItemData.specialItem = loottype;
			}
			rewardItemData.itemCount = UnityEngine.Random.Range(infoByGroupID[i].countMin, infoByGroupID[i].countMax + 1);
			list.Add(rewardItemData);
		}
		questRewardSelectView.Init(list, infoById.questRewardType);
		return true;
	}

	public bool Script_ControlToPositionThenPlayAnim(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken token4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken token5 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref token4))
		{
			return false;
		}
		if (!funcParams.GetToken(4, ref token5))
		{
			return false;
		}
		Vector3 destPos = new Vector3(tok.number, tok2.number, tok3.number);
		PlayerController.Instance.AutoFindWay(destPos, 0.1f, 2f, delegate
		{
			PlayerController.Instance.SetDirectionY(token4.number);
			PlayerController.Instance.m_Entity.savePos = destPos;
			PlayerController.Instance.m_AnimationComponent.PlayAnimByScript(token5.str);
		}, STATE_ID.ACTION_STATE_WALK);
		return true;
	}

	public bool Script_CheckState(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			component.PushNumber(0);
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			component.PushNumber(0);
			return false;
		}
		if (WorldManager.Instance.m_PlayerEntity.CheckTmpState(tok.str, tok2.str))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_IsAnimComplete(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			component.PushNumber(0);
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			component.PushNumber(0);
			return false;
		}
		Animator component2 = GameObject.Find(tok.str).GetComponent<Animator>();
		if (component2 == null)
		{
			component.PushNumber(0);
			return false;
		}
		AnimatorStateInfo currentAnimatorStateInfo = component2.GetCurrentAnimatorStateInfo(0);
		string str = tok2.str;
		if (Debuger.EnableLog)
		{
			Debuger.Log($"Animation: {str}, AnimatorStateInfo.normalizedTime = {currentAnimatorStateInfo.normalizedTime}");
		}
		if (currentAnimatorStateInfo.IsName(str) && currentAnimatorStateInfo.normalizedTime >= 0.99f)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_PlayMouldAnim(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			component.PushNumber(0);
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			component.PushNumber(0);
			return false;
		}
		Animator component2 = GameObject.Find(tok.str).GetComponent<Animator>();
		string str = tok2.str;
		if (component2 != null && !string.IsNullOrEmpty(str))
		{
			component2.Play(str);
		}
		return true;
	}

	public bool Script_ChangeSceneState(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		WorldManager.Instance.m_PlayerEntity.ChangeSceneState(tok.str, (int)tok2.number);
		return true;
	}

	public bool Script_DisToPlayer(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		UnitController unitController = (funcParams.GetToken(0, ref tok) ? WorldManager.Instance.GetUnit((int)tok.number, needCreate: true) : (component.entity.m_Controller as UnitController));
		if (unitController == null)
		{
			return true;
		}
		float val = Vector3.Distance(unitController.transform.position, PlayerController.Instance.transform.position);
		component.PushNumber(val);
		return true;
	}

	public bool Script_ShowKeyTip(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string text = tok.str;
		switch (text)
		{
		case "shangxiang":
			text = "上香";
			break;
		case "guibai":
			text = "跪拜";
			break;
		case "jiguan":
			text = "机关";
			break;
		}
		MainView.instance.InteractTip(sure: true, PlayerController.Instance.transform.position, text, isMainCharacter: true);
		return true;
	}

	public bool Script_AddSceneState(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		WorldManager.Instance.m_PlayerEntity.AddSceneState(tok.str, (int)tok2.number);
		return true;
	}

	public bool Script_ClearTmpState(AutomatScript component, CallFunc funcParams)
	{
		WorldManager.Instance.m_PlayerEntity.ClearSceneTmpState();
		return true;
	}

	public bool Script_AddTmpState(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(tok.str) && !WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState.ContainsKey(tok.str))
		{
			WorldManager.Instance.m_PlayerEntity.AddSceneTmpState(tok.str, (int)tok2.number);
		}
		return true;
	}

	public bool Script_CloseView(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		funcParams.GetToken(0, ref tok);
		funcParams.GetToken(1, ref tok2);
		if (!string.IsNullOrEmpty(tok.str))
		{
			Tools.CloseTartgetView(tok.str);
		}
		if (!string.IsNullOrEmpty(tok2.str))
		{
			Tools.CloseTartgetView(tok2.str);
		}
		return true;
	}

	public bool Script_CloseViewNew(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		funcParams.GetToken(0, ref tok);
		if (Tools.IsStrAvailable(tok.str))
		{
			Form form = FormManager.Instance.Find(tok.str);
			if (form == null)
			{
				return true;
			}
			form.Close();
		}
		return true;
	}

	public bool Script_ViewOpened(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		UILayerStack.FormDecs[] allForm = MainUILayer.Instance.GetAllForm();
		for (int i = 0; i < allForm.Length; i++)
		{
			if (allForm[i].form.name.Equals(tok.str))
			{
				component.PushNumber(1);
				return true;
			}
		}
		return true;
	}

	public bool Script_OpenBox(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		float number = tok2.number;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		NpcController npcController = ((unit == null) ? null : (unit as NpcController));
		if (npcController != null)
		{
			MainView.instance.DoAction(1f, LocalString.kaiqiing, "caiji", null, npcController.OpenBox, number);
			MainView.instance.actionExecuter.canCancle = false;
		}
		else
		{
			DebugManager.ExDebugLogErrorFormat("世界中未找到id为{0}的箱子", num);
		}
		return true;
	}

	public bool Script_OpenBoxSelf(AutomatScript component, CallFunc funcParams)
	{
		NpcController boxUnit = component.entity.m_Controller as NpcController;
		if (boxUnit != null)
		{
			MainView.instance.DoAction(1f, LocalString.kaiqiing, "caiji", null, delegate
			{
				if (boxUnit != null)
				{
					boxUnit.OpenBox();
				}
			}, 10000f);
			MainView.instance.actionExecuter.canCancle = false;
		}
		else
		{
			DebugManager.ExDebugLogErrorFormat("世界中未找到id为{0}的箱子", component.entity.guid);
		}
		return true;
	}

	public bool Script_WandingOnly(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		float number = tok.number;
		string empty = string.Empty;
		empty = (int)tok2.number switch
		{
			0 => LocalString.caijiing, 
			1 => LocalString.kaiqiing, 
			2 => LocalString.canwuing, 
			_ => LocalString.dutiaoing, 
		};
		_ = tok3.str;
		MainView.instance.DoAction(number, empty, tok3.str, delegate
		{
		});
		MainView.instance.actionExecuter.finishToIdel = false;
		MainView.instance.actionExecuter.canCancle = false;
		return true;
	}

	public bool Script_PopMsgsInAction(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string str = tok.str;
		MainView.instance.PopMessage(str, withPortrait: true);
		return true;
	}

	public bool Script_PreLoadMainSprite(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string str = tok.str;
		MainView.instance.PreLoadSprites(str);
		return true;
	}

	public bool Script_Fade(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		float stayTime = 0f;
		if (funcParams.GetToken(2, ref tok3))
		{
			stayTime = tok3.number;
		}
		int index = (int)tok.number;
		bool transition = (int)tok2.number == 1;
		(HintUILayer.Instance.PushForm("MiniFuncView") as MiniFuncView).InitTransition(index, transition, stayTime);
		return true;
	}

	public bool Script_ChangeFadeSprite(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int index = (int)tok.number;
		MainView.instance.ChangeSprite(index);
		return true;
	}

	public bool Script_FadeIn(AutomatScript component, CallFunc funcParams)
	{
		(HintUILayer.Instance.PushForm("MiniFuncView") as MiniFuncView).StartFadeIn();
		return true;
	}

	public bool Script_HasFadeInFinished(AutomatScript component, CallFunc funcParams)
	{
		MiniFuncView miniFuncView = HintUILayer.Instance.PushForm("MiniFuncView") as MiniFuncView;
		if (miniFuncView != null && miniFuncView.GetAlpha() >= 1f)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_HasFadeOutFinished(AutomatScript component, CallFunc funcParams)
	{
		if (HintUILayer.Instance.PushForm("MiniFuncView") as MiniFuncView == null)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_FadeOut(AutomatScript component, CallFunc funcParams)
	{
		(HintUILayer.Instance.PushForm("MiniFuncView") as MiniFuncView).StartFadeOut();
		return true;
	}

	public bool Script_ClearPreSprites(AutomatScript component, CallFunc funcParams)
	{
		MainView.instance.ClearSprites();
		return true;
	}

	public bool Script_CheckTask(AutomatScript component, CallFunc funcParams)
	{
		Singleton<NpcInteractionSystem>.Instance.InteractNPC.CheckQuest();
		return true;
	}

	public bool Script_ShowPaopao(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		CombineNum((int)tok2.number, (int)tok3.number);
		return true;
	}

	public bool Script_InitMurenzhuang(AutomatScript component, CallFunc funcParams)
	{
		int num = 0;
		List<GameObject> list = new List<GameObject>();
		for (num = 1; num <= 4; num++)
		{
			GameObject gameObject = GameObject.Find($"pinglumurenzhuang_skin({num})");
			if (gameObject == null)
			{
				break;
			}
			gameObject.name = $"pinglumurenzhuang_skin ({num + 1})";
			list.Add(gameObject);
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("Change Gameobject name {0} -> {1}", "pinglumurenzhuang_skin", gameObject.name);
			}
		}
		List<int> list2 = new List<int> { 30306, 30305, 30304, 30307 };
		if (list.Count > 0)
		{
			for (int i = 0; i < 4; i++)
			{
				int num2 = list2[i];
				if (WorldManager.Instance.GetEntity(num2) == null)
				{
					WorldManager.Instance.CreateNPCById(num2, num2);
				}
				Vector3 savePos = WorldManager.Instance.GetEntity(num2).savePos;
				GameObject gameObject2 = list.First();
				foreach (GameObject item in list)
				{
					if (Vector3.Distance(item.transform.position, savePos) < Vector3.Distance(gameObject2.transform.position, savePos))
					{
						gameObject2 = item;
					}
				}
				if (gameObject2 != null)
				{
					gameObject2.name = $"pinglumurenzhuang_skin ({i + 1})";
				}
			}
		}
		if (GameObject.Find("pinglumurenzhuang_skin (1)") != null)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber((list.Count >= 4) ? 1 : 0);
		return true;
	}

	public bool Script_HideNpcHpBar(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		string[] array = tok.str.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			int num = int.Parse(array[i]);
			UnitController unit = WorldManager.Instance.GetUnit(num);
			if (unit == null)
			{
				continue;
			}
			if ((int)tok2.number == 1)
			{
				if (unit.m_UnitHead == null)
				{
					unit.StartCoroutine(WaitUnitHeadSetHideHpBar(unit, hideHpBar: true));
				}
				else
				{
					unit.m_UnitHead.SetHideHpBarByScript(hideHpbar: true);
				}
			}
			else if (unit.m_UnitHead == null)
			{
				unit.StartCoroutine(WaitUnitHeadSetHideHpBar(unit, hideHpBar: false));
			}
			else
			{
				unit.m_UnitHead.SetHideHpBarByScript(hideHpbar: false);
			}
		}
		return true;
	}

	private IEnumerator WaitUnitHeadSetHideHpBar(UnitController unitController, bool hideHpBar)
	{
		while (unitController.m_UnitHead == null)
		{
			yield return new WaitForFixedUpdate();
		}
		unitController.m_UnitHead.SetHideHpBarByScript(hideHpBar);
		yield return new WaitForFixedUpdate();
	}

	public bool Script_SetNpcsTipType(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		string[] array = tok.str.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			int num = int.Parse(array[i]);
			UnitController unit = WorldManager.Instance.GetUnit(num);
			if (!(unit == null))
			{
				unit.m_tipType = (TipType)tok2.number;
			}
		}
		return true;
	}

	public bool Script_SetNpcsHpLock(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		string[] array = tok.str.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			int num = int.Parse(array[i]);
			UnitController unit = WorldManager.Instance.GetUnit(num);
			if (!(unit == null))
			{
				unit.m_Entity.m_lockHp = (int)tok2.number == 1;
			}
		}
		return true;
	}

	public bool Script_GetGuidHp(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = int.Parse(tok.str);
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit == null)
		{
			return false;
		}
		component.PushNumber(unit.m_Entity.m_AttriManager.GetAttriResult(AttriType.FieldHp));
		return true;
	}

	public bool Script_IsWeaponType(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItem(0);
		if (item == null)
		{
			if (num == 3)
			{
				component.PushNumber(1);
				return true;
			}
			component.PushNumber(0);
			return true;
		}
		if (item.GetEquip() != null && item.GetEquip().subTypeId == num)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_ClearPlayerAttackCount(AutomatScript component, CallFunc funcParams)
	{
		WorldManager.Instance.m_PlayerEntity.m_AttackCount = 0;
		return false;
	}

	public bool Script_IsLianZhaoNodeEquip(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		LianZhao_node infoById = LianZhao_node.GetInfoById(num);
		if (infoById != null && infoById.taoluType == (int)WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType && WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.GetEquipLianZhaoIndex(num) != -1)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_ChangeLianwumuzhuangState(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return true;
		}
		if (!funcParams.GetToken(4, ref tok5))
		{
			return true;
		}
		int num = (int)tok.number;
		string str = tok2.str;
		int num2 = (int)tok3.number;
		int num3 = (int)tok4.number;
		float number = tok5.number;
		UnitController unitController = WorldManager.Instance.GetUnit(num);
		if (unitController == null)
		{
			DebugManager.ExDebugLogErrorFormat("没有找到guid为{0}的UnitController", num);
			return true;
		}
		GameObject go = GameObject.Find(str);
		if (go == null)
		{
			DebugManager.ExDebugLogErrorFormat("没有找到物体 {0}", str);
			return true;
		}
		Quaternion quaternion;
		if (num2 != 4)
		{
			quaternion = go.transform.rotation * Quaternion.Euler(0f, 45f, 0f);
			unitController.m_Entity.isInTheInteract = true;
			go.transform.DORotateQuaternion(quaternion, number).SetEase(Ease.Linear).OnComplete(delegate
			{
				unitController.m_Entity.isInTheInteract = false;
				go.transform.rotation = quaternion;
			});
		}
		else
		{
			quaternion = Quaternion.Euler(0f, 45 * num3 - 90, 0f);
			go.transform.rotation = quaternion;
		}
		WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState[str] = num2;
		component.PushNumber(1);
		return true;
	}

	public bool Script_ChangeNpcSubType(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		int num = (int)tok.number;
		int npcSubType = (int)tok2.number;
		int num2 = (int)tok3.number;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit == null || unit.m_Entity == null || unit.m_Entity.m_NpcPrototype == null)
		{
			return false;
		}
		unit.m_Entity.m_NpcPrototype.NpcSubType = (NpcPrototype.NPC_SUB_TYPE)npcSubType;
		unit.m_Entity.m_NpcPrototype.npcAttribute = (ushort)num2;
		return true;
	}

	public bool Script_PlayAnimBySceneInteractiveState(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return true;
		}
		string str = tok.str;
		string str2 = tok2.str;
		string[] array = tok3.str.Split(',');
		float number = tok4.number;
		if (!WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState.TryGetValue(str2, out var value))
		{
			value = 0;
		}
		GameObject gameObject = GameObject.Find(str);
		if (gameObject == null || array.Length < value + 1)
		{
			return false;
		}
		Animator component2 = gameObject.GetComponent<Animator>();
		if (component2 == null)
		{
			return false;
		}
		component2.Play(array[value], 0, number);
		return true;
	}

	public bool Script_PlayAnimBySceneInteractiveState2(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		string str = tok.str;
		string str2 = tok2.str;
		string str3 = tok3.str;
		if (!WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState.TryGetValue(str2, out var value))
		{
			return false;
		}
		GameObject gameObject = GameObject.Find(str);
		if (gameObject == null)
		{
			return false;
		}
		Animator component2 = gameObject.GetComponent<Animator>();
		if (component2 == null)
		{
			return false;
		}
		component2.SetFloat(str3, value);
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat($"{str} animator.SetFloat({str3}, {value})");
		}
		return true;
	}

	public bool Script_GameObjectAnimatorSetBool(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		string str = tok.str;
		string str2 = tok2.str;
		bool value = (int)tok3.number == 1;
		GameObject gameObject = GameObject.Find(str);
		if (gameObject == null)
		{
			return false;
		}
		Animator component2 = gameObject.GetComponent<Animator>();
		if (component2 == null)
		{
			return false;
		}
		component2.SetBool(str2, value);
		return true;
	}

	public bool Script_GetGameObjectCurrentAnimatorStateProgress(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string str = tok.str;
		GameObject gameObject = GameObject.Find(str);
		if (gameObject == null)
		{
			return false;
		}
		Animator component2 = gameObject.GetComponent<Animator>();
		if (component2 == null)
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(1, ref tok2))
		{
			string str2 = tok2.str;
			if (component2.GetCurrentAnimatorStateInfo(0).IsName(str2))
			{
				component.PushNumber(component2.GetCurrentAnimatorStateInfo(0).normalizedTime);
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("Script_GetGameObjectCurrentAnimatorStateProgress {0} {1}", str, component2.GetCurrentAnimatorStateInfo(0).normalizedTime);
				}
			}
			else
			{
				component.PushNumber(0);
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("Script_GetGameObjectCurrentAnimatorStateProgress {0} {1}", str, 0);
				}
			}
		}
		else
		{
			component.PushNumber(component2.GetCurrentAnimatorStateInfo(0).normalizedTime);
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("Script_GetGameObjectCurrentAnimatorStateProgress {0} {1}", str, component2.GetCurrentAnimatorStateInfo(0).normalizedTime);
			}
		}
		return true;
	}

	public bool Script_GameObjectPlayAnim(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		string str = tok.str;
		string str2 = tok2.str;
		float number = tok3.number;
		GameObject gameObject = GameObject.Find(str);
		if (gameObject == null)
		{
			return false;
		}
		Animator component2 = gameObject.GetComponent<Animator>();
		if (component2 == null)
		{
			return false;
		}
		component2.Play(str2, 0, number);
		return true;
	}

	public bool Script_SetGameObjectAnimatorLayerWeight(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		string str = tok.str;
		int layerIndex = (int)tok2.number;
		float number = tok3.number;
		GameObject gameObject = GameObject.Find(str);
		if (gameObject == null)
		{
			return false;
		}
		Animator component2 = gameObject.GetComponent<Animator>();
		if (component2 == null)
		{
			return false;
		}
		component2.SetLayerWeight(layerIndex, number);
		return true;
	}

	public bool Script_CheckSceneInteractiveState(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string[] array = tok.str.Split('&');
		bool flag = true;
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('|');
			string key = array2[0];
			string[] array3 = array2[1].Split(',');
			if (WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState.ContainsKey(key))
			{
				bool flag2 = false;
				for (int j = 0; j < array3.Length; j++)
				{
					if (WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState[key] == int.Parse(array3[j].Trim()))
					{
						flag2 = true;
						break;
					}
				}
				flag = flag2;
				if (!flag)
				{
					break;
				}
				continue;
			}
			bool flag3 = false;
			for (int k = 0; k < array3.Length; k++)
			{
				if (int.Parse(array3[k].Trim()) == 0)
				{
					flag3 = true;
					break;
				}
			}
			flag = flag3;
			if (!flag)
			{
				break;
			}
		}
		component.PushNumber(flag ? 1 : 0);
		return true;
	}

	public bool Script_SaveSceneObjectAnim(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(3, ref tok4))
		{
			return true;
		}
		List<string> list = new List<string>();
		list.Add(tok2.str);
		list.Add(tok3.str);
		list.AddRange(tok4.str.Split(","));
		WorldManager.Instance.m_PlayerEntity.m_SceneObjectAnimDic[tok.str] = list;
		component.PushNumber(1);
		return true;
	}

	public bool Script_IsInTheInteract(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit == null)
		{
			DebugManager.ExDebugLogErrorFormat("没有找到guid为{0}的UnitController", num);
			return true;
		}
		component.PushNumber((!unit.m_Entity.isInTheInteract) ? 1 : 0);
		return true;
	}

	public bool Script_AddRandomItems(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok2.number;
		string[] array = tok.str.Split('&');
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('|');
			int key = int.Parse(array2[0]);
			int value = int.Parse(array2[1]);
			dictionary[key] = value;
		}
		Item item = null;
		for (int j = 0; j < num; j++)
		{
			int num2 = Tools.RandomOne(dictionary);
			Item item2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num2, 1);
			item2?.CreateData();
			if (item == null)
			{
				item = item2;
			}
		}
		component.PushString("last is AddRandomItems");
		if (funcParams.GetToken(2, ref tok3) && item != null)
		{
			(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(string.Format(LocalString.youget, item.Name_NOS));
		}
		return true;
	}

	public bool Script_CheckBagFreeSlot(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFreeBagSlotCount() >= num)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_CheckJustNowGetItemId(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		string[] array = tok.str.Split('|');
		int num = (int)tok2.number;
		List<long> list = new List<long>();
		foreach (string text in array)
		{
			if (text.Contains("-"))
			{
				string[] array2 = text.Split('-');
				int num2 = int.Parse(array2[0]);
				int num3 = int.Parse(array2[1]);
				if (num2 > num3)
				{
					int num4 = num2;
					num2 = num3;
					num3 = num4;
				}
				for (int j = num2; j <= num3; j++)
				{
					list.Add(j);
				}
			}
			else
			{
				list.Add(int.Parse(text));
			}
		}
		if (WorldManager.Instance.m_PlayerEntity.m_GetItemIdTemp.Count <= 0)
		{
			component.PushNumber(0);
			return false;
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log(WorldManager.Instance.m_PlayerEntity.m_GetItemIdTemp.Peek());
		}
		if (list.Contains(WorldManager.Instance.m_PlayerEntity.m_GetItemIdTemp.Peek()))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		if (num == 1)
		{
			WorldManager.Instance.m_PlayerEntity.m_GetItemIdTemp.Clear();
		}
		return true;
	}

	public bool Script_ChangeSceneInteractiveState(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		string str = tok.str;
		int num = (int)tok2.number;
		switch (tok3.str)
		{
		case "add":
			if (WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState.ContainsKey(str))
			{
				WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState[str] += num;
			}
			else
			{
				WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState[str] = num;
			}
			break;
		case "sub":
			if (WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState.ContainsKey(str))
			{
				WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState[str] -= num;
			}
			break;
		case "eq":
			WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState[str] = num;
			break;
		default:
			return false;
		}
		MPEventManager.Instance.AddNewEvent(MPETypes.SceneStateChanged);
		return true;
	}

	public bool Script_CheckSceneInteractiveStateWithOpt(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		string str = tok.str;
		int num = (int)tok2.number;
		string text = tok3.str.Trim();
		if (!WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState.ContainsKey(str))
		{
			component.PushNumber((num == 0) ? 1 : 0);
			return false;
		}
		switch (text)
		{
		case ">":
			component.PushNumber((WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState[str] > num) ? 1 : 0);
			break;
		case "<":
			component.PushNumber((WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState[str] < num) ? 1 : 0);
			break;
		case "=":
			component.PushNumber((WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState[str] == num) ? 1 : 0);
			break;
		case ">=":
			component.PushNumber((WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState[str] >= num) ? 1 : 0);
			break;
		case "<=":
			component.PushNumber((WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState[str] <= num) ? 1 : 0);
			break;
		default:
			component.PushNumber(0);
			break;
		}
		return true;
	}

	public bool Script_CastSpellByGuid(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		int num = (int)tok.number;
		int num2 = (int)tok2.number;
		int num3 = (int)tok3.number;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit == null)
		{
			return true;
		}
		unit.CastSpellDirect(num2, num3, doEffect: false, null, changePianXiang: true);
		return true;
	}

	public bool Script_InitRigui(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		Transform transform = GameObject.Find(tok.str).transform;
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("Prefab/Scene/rigui/6_daoju_rizhen") as GameObject);
		GameObject gameObject2 = UnityEngine.Object.Instantiate(Resources.Load("Prefab/Scene/rigui/6_daoju_rizhen_1") as GameObject);
		GameObject gameObject3 = UnityEngine.Object.Instantiate(Resources.Load("Prefab/Scene/rigui/sfx_juqing_rimian") as GameObject);
		gameObject.transform.SetParent(transform, worldPositionStays: false);
		gameObject2.transform.SetParent(transform.parent, worldPositionStays: false);
		gameObject3.transform.SetParent(transform, worldPositionStays: false);
		WorldManager.Instance.m_WorldGameObjects[gameObject.name] = gameObject;
		WorldManager.Instance.m_WorldGameObjects[gameObject2.name] = gameObject2;
		WorldManager.Instance.m_WorldGameObjects[gameObject3.name] = gameObject3;
		return true;
	}

	public bool Script_SetGameObjectAnimProgressByGameTime(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		float number = tok.number;
		string str = tok2.str;
		string str2 = tok3.str;
		float normalizedTime = (float)(PlayerQuest.mainQuestTimeSecond % (double)number) / number;
		GameObject gameObject = GameObject.Find(str);
		if (gameObject == null)
		{
			component.PushNumber(0);
			return false;
		}
		Animator animator = gameObject.GetComponent<Animator>();
		if (animator == null)
		{
			animator = gameObject.GetComponentInChildren<Animator>();
			if (animator == null)
			{
				component.PushNumber(0);
				return false;
			}
		}
		animator.Play(str2, 0, normalizedTime);
		component.PushNumber(1);
		return true;
	}

	public bool Script_CheckGameTime(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		float number = tok.number;
		string[] array = tok2.str.Split('-');
		int num = int.Parse(array[0]);
		int num2 = int.Parse(array[1]);
		float num3 = (int)(PlayerQuest.mainQuestTimeSecond % (double)number);
		if (num3 >= (float)num && num3 <= (float)num2)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_ShowHideBattleWall(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		string str = tok.str;
		bool active = (int)tok2.number == 1;
		if (WorldManager.Instance.m_SceneCustomObjDic.TryGetValue(str, out var value))
		{
			value.SetActivate(active);
		}
		return true;
	}

	public bool Script_ShowOrHideGameObject(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		string gameObjectName = tok.str;
		bool flag = (int)tok2.number == 1;
		GameObject gameObject = GameObject.Find(gameObjectName);
		if (gameObject == null && WorldManager.Instance.m_WorldGameObjects.ContainsKey(gameObjectName))
		{
			gameObject = WorldManager.Instance.m_WorldGameObjects[gameObjectName];
		}
		if (gameObject == null)
		{
			gameObject = (from e in UnityEngine.Object.FindObjectsOfType<GameObject>()
				where e.gameObject.name.Equals(gameObjectName)
				select e).FirstOrDefault();
		}
		if (gameObject != null)
		{
			gameObject.SetActive(flag);
			WorldManager.Instance.m_WorldGameObjects[gameObjectName] = gameObject;
			if (!flag && !WorldManager.Instance.m_PlayerEntity.m_NeedHideGameObjects2.Contains(gameObjectName))
			{
				WorldManager.Instance.m_PlayerEntity.m_NeedHideGameObjects2.Add(gameObjectName);
			}
			if (flag && WorldManager.Instance.m_PlayerEntity.m_NeedHideGameObjects2.Contains(gameObjectName))
			{
				WorldManager.Instance.m_PlayerEntity.m_NeedHideGameObjects2.Remove(gameObjectName);
			}
		}
		return true;
	}

	public bool Script_ShowOrHideGameObjectByPrefab(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		Scene sceneByName = SceneManager.GetSceneByName("art_6_world");
		if (!sceneByName.IsValid())
		{
			return false;
		}
		string str = tok.str;
		GameObject gameObject = null;
		if (WorldManager.Instance.m_WorldGameObjects.ContainsKey(str))
		{
			gameObject = WorldManager.Instance.m_WorldGameObjects[str];
		}
		if (gameObject == null)
		{
			GameObject[] rootGameObjects = sceneByName.GetRootGameObjects();
			foreach (GameObject gameObject2 in rootGameObjects)
			{
				if (gameObject2.name.Equals(str))
				{
					gameObject = gameObject2;
					WorldManager.Instance.m_WorldGameObjects[str] = gameObject2;
					break;
				}
			}
		}
		bool flag = tok2.Integer == 1;
		Vector3 position = Vector3.zero;
		if (funcParams.GetToken(2, ref tok3))
		{
			string[] array = tok3.str.Split("|");
			if (array.Length == 3)
			{
				position = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
			}
		}
		if (gameObject != null)
		{
			gameObject.SetActivate(flag);
			gameObject.transform.position = position;
		}
		else if (flag)
		{
			string text = "Prefab/Other/" + str;
			AssetObjectRefHolder assetObjectRefHolder = ResourceManager.Instance.SyncLoadAssetExt("Prefab/prefabs_merger", text);
			if (assetObjectRefHolder == null || assetObjectRefHolder.gameObject == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("没有找到" + text + "文件夹下的prefab");
				}
				return false;
			}
			gameObject = UnityEngine.Object.Instantiate(assetObjectRefHolder.gameObject).gameObject;
			WorldManager.Instance.m_WorldGameObjects[str] = gameObject;
			gameObject.name = str;
			gameObject.SetActivate(active: true);
			gameObject.transform.position = position;
		}
		return true;
	}

	public bool Script_CheckEntityIsInArea(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		string[] array = tok2.str.Split(',');
		if (array.Length != 4)
		{
			return false;
		}
		float x = float.Parse(array[0]);
		float y = float.Parse(array[1]);
		float z = float.Parse(array[2]);
		float num2 = float.Parse(array[3]);
		Vector3 unitPosition = WorldManager.Instance.GetUnitPosition(num);
		component.PushNumber((Vector3.Distance(unitPosition, new Vector3(x, y, z)) <= num2) ? 1 : 0);
		return true;
	}

	public bool Script_CreateEffect(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return true;
		}
		if (!funcParams.GetToken(4, ref tok5))
		{
			return true;
		}
		int num = (int)tok.number;
		_ = tok2.str;
		string str = tok3.str;
		string str2 = tok4.str;
		string str3 = tok5.str;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		string[] array = tok2.str.Split(',');
		if (array.Length != 3 || unit == null)
		{
			return false;
		}
		float x = float.Parse(array[0]);
		float y = float.Parse(array[1]);
		float z = float.Parse(array[2]);
		long num2 = EffectManager.Instance.PlayEffect(unit, str, null, follow: false, new Vector3(x, y, z), Quaternion.identity, Vector3.one);
		if (!string.IsNullOrEmpty(str3))
		{
			GameObject gameObject = GameObject.Find(str3);
			if (gameObject == null)
			{
				unit.StartCoroutine(EffectFollow(num2, str3));
			}
			else
			{
				EffectManager.Instance.GetEffectTransform(num2).position = gameObject.transform.position;
				EffectManager.Instance.GetEffectTransform(num2).rotation = gameObject.transform.rotation;
			}
		}
		if (!unit.m_playEffects.ContainsKey(str2))
		{
			unit.m_playEffects[str2] = new List<long>();
		}
		unit.m_playEffects[str2].Add(num2);
		return true;
	}

	private IEnumerator EffectFollow(long effectId, string followName)
	{
		GameObject gameObject;
		while (true)
		{
			gameObject = GameObject.Find(followName);
			if (gameObject != null)
			{
				break;
			}
			yield return new WaitForFixedUpdate();
		}
		EffectManager.Instance.GetEffectTransform(effectId).position = gameObject.transform.position;
		EffectManager.Instance.GetEffectTransform(effectId).rotation = gameObject.transform.rotation;
		yield return null;
	}

	public bool Script_DestroyEffect(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		string str = tok2.str;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit == null || !unit.m_playEffects.ContainsKey(str))
		{
			return false;
		}
		List<long> list = unit.m_playEffects[str];
		if (list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				EffectManager.Instance.RemoveEffect(list[i]);
			}
		}
		unit.m_playEffects[str].Clear();
		return true;
	}

	public bool Script_InstantiateGameobject(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		string str = tok.str;
		string str2 = tok2.str;
		string[] array = tok3.str.Split("|");
		List<Vector4> list = new List<Vector4>();
		string[] array2 = array;
		foreach (string obj in array2)
		{
			float x = float.Parse(obj.Split(",")[0]);
			float y = float.Parse(obj.Split(",")[1]);
			float z = float.Parse(obj.Split(",")[2]);
			float w = float.Parse(obj.Split(",")[3]);
			list.Add(new Vector4(x, y, z, w));
		}
		GameObject gameObject = GameObject.Find(str);
		if (gameObject == null && WorldManager.Instance.m_WorldGameObjects.ContainsKey(str))
		{
			gameObject = WorldManager.Instance.m_WorldGameObjects[str];
		}
		if (gameObject == null)
		{
			return false;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, gameObject.transform.position, gameObject.transform.rotation, gameObject.transform.parent);
		gameObject2.gameObject.SetActive(value: true);
		gameObject2.name = str2;
		if (!WorldManager.Instance.m_WorldGameObjectsWithTag.ContainsKey(str2))
		{
			WorldManager.Instance.m_WorldGameObjectsWithTag[str2] = new List<GameObject>();
		}
		WorldManager.Instance.m_WorldGameObjectsWithTag[str2].Add(gameObject2);
		if (funcParams.GetToken(3, ref tok4) && (int)tok4.number == 1)
		{
			gameObject2.transform.position = WorldManager.Instance.GetUnitPosition((int)tok4.number);
		}
		foreach (Vector4 item in list)
		{
			if (funcParams.GetToken(3, ref tok4) && (int)tok4.number == 0)
			{
				gameObject2.transform.position = new Vector3(item.x, item.y, item.z);
			}
			else if (Vector3.Distance(gameObject2.transform.position, new Vector3(item.x, item.y, item.z)) <= item.w)
			{
				gameObject2.transform.position = new Vector3(item.x, item.y, item.z);
			}
		}
		if (funcParams.GetToken(4, ref tok5))
		{
			if (!WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState.ContainsKey(tok5.str))
			{
				WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState[tok5.str] = 0;
			}
			int num = WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState[tok5.str];
			WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveStatePosStr[tok5.str + num] = $"{gameObject2.transform.position.x},{gameObject2.transform.position.y},{gameObject2.transform.position.z}";
		}
		return true;
	}

	public bool Script_InstantiateGameobjectToStatePos(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		string str = tok.str;
		string str2 = tok2.str;
		string str3 = tok3.str;
		if (!WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState.ContainsKey(str3))
		{
			return false;
		}
		int num = WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState[str3];
		for (int i = 0; i <= num; i++)
		{
			if (WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveStatePosStr.ContainsKey(str3 + i))
			{
				string[] array = WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveStatePosStr[str3 + i].Split(",");
				float x = float.Parse(array[0]);
				float y = float.Parse(array[1]);
				float z = float.Parse(array[2]);
				GameObject gameObject = GameObject.Find(str);
				if (gameObject == null && WorldManager.Instance.m_WorldGameObjects.ContainsKey(str))
				{
					gameObject = WorldManager.Instance.m_WorldGameObjects[str];
				}
				if (gameObject == null)
				{
					return false;
				}
				GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, gameObject.transform.position, gameObject.transform.rotation, gameObject.transform.parent);
				gameObject2.name = str2;
				gameObject2.SetActive(value: true);
				if (!WorldManager.Instance.m_WorldGameObjectsWithTag.ContainsKey(str2))
				{
					WorldManager.Instance.m_WorldGameObjectsWithTag[str2] = new List<GameObject>();
				}
				WorldManager.Instance.m_WorldGameObjectsWithTag[str2].Add(gameObject2);
				gameObject2.transform.position = new Vector3(x, y, z);
			}
		}
		return true;
	}

	public bool Script_GameObjectCopyMaterial(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		GameObject gameObject = GameObject.Find(tok.str);
		if (gameObject == null)
		{
			return false;
		}
		Renderer component2 = gameObject.GetComponent<Renderer>();
		if (component2 == null)
		{
			return false;
		}
		Material material = new Material(component2.material.shader);
		material.CopyPropertiesFromMaterial(component2.material);
		component2.material = material;
		return true;
	}

	public bool Script_SetGameObjectMaterialFloat(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		string str = tok.str;
		string str2 = tok2.str;
		float number = tok3.number;
		GameObject gameObject = GameObject.Find(str);
		if (gameObject == null)
		{
			return false;
		}
		MeshRenderer component2 = gameObject.GetComponent<MeshRenderer>();
		if (component2 == null)
		{
			return false;
		}
		component2.material.DOFloat(number, str2, 1f);
		return true;
	}

	public bool Script_SetGameObjectEmissiveIntensity(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		string str = tok.str;
		string[] array = tok2.str.Split(",");
		float r = float.Parse(array[0]);
		float g = float.Parse(array[1]);
		float b = float.Parse(array[2]);
		float a = float.Parse(array[3]);
		float number = tok3.number;
		GameObject gameObject = GameObject.Find(str);
		if (gameObject == null)
		{
			return false;
		}
		Renderer component2 = gameObject.GetComponent<Renderer>();
		if (component2 == null)
		{
			return false;
		}
		ShortcutExtensions.DOColor(endValue: new Color(r, g, b, a), target: component2.material, property: "_EmissiveColor", duration: number);
		return true;
	}

	public bool Script_CheckPlayerIsOnGround(AutomatScript component, CallFunc funcParams)
	{
		PlayerController playerController = WorldManager.Instance.m_PlayerEntity.m_Controller as PlayerController;
		if (playerController == null)
		{
			return false;
		}
		component.PushNumber(playerController.m_PlayerStateComponent.IsOnGround(playerController.Position, 0.3f) ? 1 : 0);
		return true;
	}

	public bool Script_GetUnitLastBeDamageValue(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		int num2 = (int)tok2.number;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit == null)
		{
			return false;
		}
		HpChangeInfo result = null;
		unit.m_HpChangeInfoStack.TryPeek(out result);
		if (result == null)
		{
			component.PushNumber(0);
		}
		else
		{
			component.PushNumber(result._change);
		}
		if (num2 == 1)
		{
			unit.m_HpChangeInfoStack.Clear();
		}
		return true;
	}

	public bool Script_LootItemByGroupId(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		int num = (int)tok.number;
		int lootGroupId = (int)tok2.number;
		int count = (int)tok3.number;
		if (WorldManager.Instance.GetUnit(num) == null)
		{
			return false;
		}
		LootMgr.Instance.LootItemsByGroupIdFromScript(lootGroupId, count);
		return true;
	}

	public bool Script_MoveUnitToAnotherUnitFront(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		int num2 = (int)tok2.number;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		UnitController unit2 = WorldManager.Instance.GetUnit(num2);
		if (unit == null || unit2 == null)
		{
			return false;
		}
		unit.transform.position = unit2.transform.position + unit2.transform.forward * 0.5f;
		unit.transform.rotation = unit2.transform.rotation * Quaternion.Euler(0f, 180f, 0f);
		return true;
	}

	public bool Script_MoveUnitToPos(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		string[] array = tok2.str.Split(",");
		float x = float.Parse(array[0]);
		float y = float.Parse(array[1]);
		float z = float.Parse(array[2]);
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit == null)
		{
			return false;
		}
		unit.transform.position = new Vector3(x, y, z);
		return true;
	}

	public bool Script_InitJianChi(AutomatScript component, CallFunc funcParams)
	{
		if (WorldManager.Instance.m_WorldGameObjects.ContainsKey("tqc_jujian_2"))
		{
			return true;
		}
		GameObject gameObject = GameObject.Find("tqc_jujian_2");
		MeshCollider componentInChildren = gameObject.GetComponentInChildren<MeshCollider>();
		for (int i = 1; i < 200; i++)
		{
			string text = $"tqc_jujian_2 ({i})";
			gameObject = GameObject.Find(text);
			if (gameObject == null)
			{
				continue;
			}
			if (WorldManager.Instance.m_WorldGameObjects.ContainsKey(text) && WorldManager.Instance.m_WorldGameObjects[text] != null)
			{
				float num = Vector3.Distance(PlayerController.Instance.Position, WorldManager.Instance.m_WorldGameObjects[text].transform.position);
				float num2 = Vector3.Distance(PlayerController.Instance.Position, gameObject.transform.position);
				if (num < num2)
				{
					gameObject = WorldManager.Instance.m_WorldGameObjects[text];
				}
			}
			WorldManager.Instance.m_WorldGameObjects[text] = gameObject;
			componentInChildren = gameObject.GetComponentInChildren<MeshCollider>();
			if (componentInChildren != null)
			{
				componentInChildren.enabled = false;
			}
		}
		return true;
	}

	public bool Script_NavMoveUnitToCloseGameObjectFront(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(3, ref tok4))
		{
			return true;
		}
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(4, ref tok5))
		{
			return true;
		}
		int num = (int)tok.number;
		string str = tok2.str;
		float number = tok3.number;
		int needHideGameObject = (int)tok4.number;
		float interval = tok5.number;
		UnitController uc = WorldManager.Instance.GetUnit(num);
		if (uc == null)
		{
			return false;
		}
		GameObject closeObj = null;
		foreach (KeyValuePair<string, GameObject> worldGameObject in WorldManager.Instance.m_WorldGameObjects)
		{
			if (worldGameObject.Value != null && worldGameObject.Key.Contains(str) && worldGameObject.Value.activeSelf)
			{
				if (closeObj == null)
				{
					closeObj = worldGameObject.Value;
				}
				if (Vector3.Distance(uc.transform.position, closeObj.transform.position) > Vector3.Distance(uc.transform.position, worldGameObject.Value.transform.position))
				{
					closeObj = worldGameObject.Value;
				}
			}
		}
		if (closeObj == null)
		{
			closeObj = GameObject.Find(str);
		}
		if (closeObj == null)
		{
			return false;
		}
		Vector3 des = closeObj.transform.position + closeObj.transform.forward * number;
		uc.AutoFindWay(des, 0.01f, 1f, delegate
		{
			Vector3 vector = closeObj.transform.position - uc.transform.position;
			vector.y = 0f;
			uc.transform.rotation = Quaternion.LookRotation(vector.normalized);
			if (needHideGameObject == 1)
			{
				DOTween.Sequence().SetUpdate(isIndependentUpdate: true).AppendInterval(interval)
					.AppendCallback(delegate
					{
						closeObj.SetActive(value: false);
						if (!WorldManager.Instance.m_PlayerEntity.m_NeedHideGameObjects.Contains(closeObj.name))
						{
							WorldManager.Instance.m_PlayerEntity.m_NeedHideGameObjects.Add(closeObj.name);
						}
					});
			}
		}, STATE_ID.ACTION_STATE_WALK);
		return true;
	}

	public bool Script_HideSavedGameObject(AutomatScript component, CallFunc funcParams)
	{
		WorldManager.Instance.HideSavedGameObject();
		return true;
	}

	public bool Script_HasGameObject(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string[] array = tok.str.Split("|");
		bool flag = true;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (GameObject.Find(array2[i]) == null)
			{
				flag = false;
				break;
			}
		}
		component.PushNumber((flag && MySceneManager.Instance.m_SceneLoadingCount <= 0) ? 1 : 0);
		return true;
	}

	public bool Script_AllNotHaveGameObject(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string[] array = tok.str.Split("|");
		bool flag = true;
		string[] array2 = array;
		foreach (string text in array2)
		{
			GameObject gameObject = WorldManager.Instance.m_WorldGameObjects[text];
			if (gameObject == null)
			{
				gameObject = GameObject.Find(text);
			}
			if (gameObject != null && gameObject.activeSelf)
			{
				flag = false;
				break;
			}
		}
		component.PushNumber((flag && MySceneManager.Instance.m_SceneLoadingCount == 0) ? 1 : 0);
		return true;
	}

	public bool Script_CheckNpcIsActive(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit == null)
		{
			component.PushNumber(0);
			return true;
		}
		if (unit.m_Entity.isActive)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsChatToNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		if (component.entity != null && component.entity is NpcEntity)
		{
			NpcEntity obj = component.entity as NpcEntity;
			if (obj != null && obj.m_NpcPrototype?.id == num)
			{
				component.PushNumber(1);
			}
			else
			{
				component.PushNumber(0);
			}
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_SetGameObjectMaterialColor(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(3, ref tok4))
		{
			return true;
		}
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		string str = tok.str;
		string[] array = tok2.str.Split(",");
		float num = float.Parse(array[0]);
		float num2 = float.Parse(array[1]);
		float num3 = float.Parse(array[2]);
		float num4 = float.Parse(array[3]);
		float number = tok3.number;
		string str2 = tok4.str;
		GameObject gameObject = GameObject.Find(str);
		if (gameObject == null)
		{
			return false;
		}
		Renderer component2 = gameObject.GetComponent<Renderer>();
		if (component2 == null)
		{
			return false;
		}
		if (!funcParams.GetToken(4, ref tok5))
		{
			ShortcutExtensions.DOColor(endValue: new Color(num / 255f, num2 / 255f, num3 / 255f, num4 / 255f), target: component2.material, property: str2, duration: number);
		}
		else
		{
			float num5 = Mathf.Pow(2f, tok5.number);
			ShortcutExtensions.DOColor(endValue: new Color(num / 255f * num5, num2 / 255f * num5, num3 / 255f * num5, num4 / 255f), target: component2.material, property: str2, duration: number);
		}
		return true;
	}

	public bool Script_InitBagua(AutomatScript component, CallFunc funcParams)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("Prefab/Scene/sfx_bagua_Light_group") as GameObject);
		Transform transform = GameObject.Find("longmaibagua").transform;
		gameObject.transform.SetParent(transform, worldPositionStays: false);
		gameObject.transform.position = transform.position;
		Transform transform2 = gameObject.transform.Find("sfx_bagua_Light(Clone)").Find("Effect_Plane");
		transform2.name = "Effect_Plane(Clone)";
		float num = Mathf.Pow(2f, 4.5f);
		Color endValue = new Color(191f * num / 255f, num * 82f / 255f, num * 0f, 0f);
		if (!WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState.ContainsKey(transform2.name) || WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState[transform2.name] == 0)
		{
			Material material = new Material(transform2.GetComponent<Renderer>().material.shader);
			material.CopyPropertiesFromMaterial(transform2.GetComponent<Renderer>().material);
			transform2.GetComponent<Renderer>().material = material;
			transform2.GetComponent<Renderer>().material.DOColor(endValue, "_MainColor", 0f);
		}
		for (int i = 1; i <= 8; i++)
		{
			transform2 = gameObject.transform.Find($"sfx_bagua_Light ({i})").Find("Effect_Plane");
			transform2.name = $"Effect_Plane({i})";
			if (!WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState.ContainsKey(transform2.name) || WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState[transform2.name] == 0)
			{
				Material material2 = new Material(transform2.GetComponent<Renderer>().material.shader);
				material2.CopyPropertiesFromMaterial(transform2.GetComponent<Renderer>().material);
				transform2.GetComponent<Renderer>().material = material2;
				transform2.GetComponent<Renderer>().material.DOColor(endValue, "_MainColor", 0f);
			}
		}
		gameObject.SetActivate(active: false);
		return true;
	}

	public bool Script_AddList(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int key = (int)tok.number;
		int item = (int)tok2.number;
		if (component.m_ListDic == null)
		{
			component.m_ListDic = new Dictionary<int, List<int>>();
		}
		if (!component.m_ListDic.ContainsKey(key))
		{
			component.m_ListDic[key] = new List<int>();
		}
		component.m_ListDic[key].Add(item);
		return true;
	}

	public bool Script_CheckList(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		int key = (int)tok.number;
		string str = tok2.str;
		if (component.m_ListDic == null)
		{
			component.m_ListDic = new Dictionary<int, List<int>>();
		}
		if (!component.m_ListDic.ContainsKey(key))
		{
			component.PushNumber(0);
			return false;
		}
		List<int> list = component.m_ListDic[key];
		string[] array = str.Split(",");
		bool flag = true;
		for (int i = 0; i < list.Count; i++)
		{
			if (int.Parse(array[i]) != list[i])
			{
				flag = false;
				break;
			}
		}
		if (funcParams.GetToken(3, ref tok4) && list.Count < array.Length)
		{
			component.PushNumber(0);
			return true;
		}
		component.PushNumber(flag ? 1 : 0);
		if ((int)tok3.number == 1)
		{
			component.m_ListDic[key].Clear();
		}
		return true;
	}

	public bool Script_SetPlayerChatDistance(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		(WorldManager.Instance.m_PlayerEntity.m_UnitController as PlayerController).m_NpcChatDistance = tok.number;
		return true;
	}

	public bool Script_SetPlayerFarChatNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		PlayerController playerController = WorldManager.Instance.m_PlayerEntity.m_UnitController as PlayerController;
		if ((int)tok2.number == 1)
		{
			playerController.m_FarChatNpcIds.Add((int)tok.number);
		}
		else
		{
			playerController.m_FarChatNpcIds.Remove((int)tok.number);
		}
		return true;
	}

	public bool Script_MoveGameobjectToUnitPosition(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		GameObject gameObject = GameObject.Find(tok.str);
		if (gameObject == null)
		{
			return false;
		}
		if (funcParams.GetToken(2, ref tok3))
		{
			gameObject.transform.DOMove(WorldManager.Instance.GetUnitPosition((int)tok2.number), tok3.number);
		}
		else
		{
			gameObject.transform.position = WorldManager.Instance.GetUnitPosition((int)tok2.number);
		}
		return true;
	}

	public bool Script_CheckAreaHaveTagGameObject(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken t1 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref t1))
		{
			return true;
		}
		string[] array = tok.str.Split(",");
		float x = float.Parse(array[0]);
		float y = float.Parse(array[1]);
		float z = float.Parse(array[2]);
		float num = float.Parse(array[3]);
		List<GameObject> list = (from e in WorldManager.Instance.m_WorldGameObjectsWithTag
			where e.Key.Contains(t1.str)
			select e.Value.Where((GameObject gameObject) => gameObject != null).ToList()).FirstOrDefault();
		if (list == null || list.Count == 0)
		{
			component.PushNumber(0);
			return false;
		}
		foreach (GameObject item in list)
		{
			if (Vector3.Distance(item.transform.position, new Vector3(x, y, z)) <= num)
			{
				component.PushNumber(1);
				return true;
			}
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_FixTagGameobjectPositionToMeshPoint(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken t2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref t2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(3, ref tok3))
		{
			return true;
		}
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		List<GameObject> list = (from e in WorldManager.Instance.m_WorldGameObjectsWithTag
			where e.Key.Contains(t2.str)
			select e.Value.Where((GameObject gameObject) => gameObject != null).ToList()).FirstOrDefault();
		if (list == null || list.Count == 0)
		{
			return false;
		}
		UnitController unit = WorldManager.Instance.GetUnit((int)tok.number);
		UnitController unit2 = WorldManager.Instance.GetUnit((int)tok2.number);
		if (unit == null || unit2 == null)
		{
			return false;
		}
		Vector3 position = unit.transform.position;
		Vector3 position2 = unit2.transform.position;
		float num = 1f / tok3.number;
		foreach (GameObject item in list)
		{
			Vector3 position3 = item.transform.position;
			float num2 = float.MaxValue;
			float t3 = 0f;
			for (float num3 = 0f; num3 <= 1f; num3 += num)
			{
				float num4 = Mathf.Lerp(position.x, position2.x, num3);
				if (Mathf.Abs(position3.x - num4) < num2)
				{
					num2 = Mathf.Abs(position3.x - num4);
					t3 = num3;
				}
			}
			position3.x = Mathf.Lerp(position.x, position2.x, t3);
			if (funcParams.GetToken(4, ref tok4))
			{
				position3.y = tok4.number;
			}
			float num5 = float.MaxValue;
			float t4 = 0f;
			for (float num6 = 0f; num6 <= 1f; num6 += num)
			{
				float num7 = Mathf.Lerp(position.z, position2.z, num6);
				if (Mathf.Abs(position3.z - num7) < num5)
				{
					num5 = Mathf.Abs(position3.z - num7);
					t4 = num6;
				}
			}
			position3.z = Mathf.Lerp(position.z, position2.z, t4);
			item.transform.position = position3;
		}
		return true;
	}

	public bool Script_DestryObjByTag(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string tag = tok.str;
		List<GameObject> list = (from e in WorldManager.Instance.m_WorldGameObjectsWithTag
			where e.Key.Contains(tag)
			select e.Value.Where((GameObject gameObject) => gameObject != null).ToList()).FirstOrDefault();
		if (list != null && list.Count > 0)
		{
			foreach (GameObject item in list)
			{
				if (item != null)
				{
					UnityEngine.Object.Destroy(item);
				}
			}
		}
		return true;
	}

	public bool Script_InitGuanYinChi(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string[] array = tok.str.Split("|");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(",");
			for (int j = 0; j <= int.Parse(array2[1]); j++)
			{
				string text = string.Format((j != 0) ? "{0} ({1})" : "{0}", array2[0], j);
				GameObject gameObject = GameObject.Find(text);
				if (gameObject != null)
				{
					WorldManager.Instance.m_WorldGameObjects[text] = gameObject;
				}
			}
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		foreach (KeyValuePair<string, GameObject> worldGameObject in WorldManager.Instance.m_WorldGameObjects)
		{
			if (worldGameObject.Key.Contains(tok2.str))
			{
				if (worldGameObject.Value.GetComponent<Rigidbody>() == null)
				{
					Rigidbody rigidbody = worldGameObject.Value.AddComponent<Rigidbody>();
					rigidbody.useGravity = false;
					rigidbody.constraints = (RigidbodyConstraints)116;
					rigidbody.angularDrag = 0.9f;
					rigidbody.drag = 1f;
					rigidbody.mass = 10f;
				}
				if (worldGameObject.Value.GetComponent<BoxCollider>() == null)
				{
					BoxCollider boxCollider = worldGameObject.Value.AddComponent<BoxCollider>();
					boxCollider.center = new Vector3(-0.3f, 1f, 0f);
					boxCollider.size = new Vector3(2f, 2f, 2f);
				}
				if (worldGameObject.Value.GetComponent<Hehua>() == null)
				{
					worldGameObject.Value.AddComponent<Hehua>();
				}
			}
		}
		return true;
	}

	public bool Script_SaveGameobjectPos(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string str = tok.str;
		GameObject gameObject = null;
		if (WorldManager.Instance.m_WorldGameObjects.ContainsKey(str))
		{
			gameObject = WorldManager.Instance.m_WorldGameObjects[str];
		}
		if (gameObject == null)
		{
			gameObject = GameObject.Find(str);
		}
		if (gameObject == null)
		{
			component.PushNumber(0);
			return false;
		}
		WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveStatePosStr[str] = $"{gameObject.transform.position.x},{gameObject.transform.position.y},{gameObject.transform.position.z}";
		return true;
	}

	public bool Script_SetGameobjectFromSavePos(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string str = tok.str;
		string value = "";
		if (WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveStatePosStr.TryGetValue(str, out value))
		{
			float x = float.Parse(value.Split(",")[0]);
			float y = float.Parse(value.Split(",")[1]);
			float z = float.Parse(value.Split(",")[2]);
			GameObject gameObject = null;
			if (WorldManager.Instance.m_WorldGameObjects.ContainsKey(str))
			{
				gameObject = WorldManager.Instance.m_WorldGameObjects[str];
			}
			if (gameObject == null)
			{
				gameObject = GameObject.Find(str);
			}
			if (gameObject == null)
			{
				return false;
			}
			gameObject.transform.position = new Vector3(x, y, z);
		}
		return true;
	}

	public bool Script_SceneIsLoaded(AutomatScript component, CallFunc funcParams)
	{
		if (!MySceneManager.Instance.IsLoading())
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_PlayerPushForwardUnit(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		UnitController unit = WorldManager.Instance.GetUnit((int)tok.number);
		if (unit == null)
		{
			return false;
		}
		unit.transform.position = PlayerController.Instance.transform.position + PlayerController.Instance.transform.forward * tok2.number;
		return true;
	}

	public bool Script_MoveGameobjectToPosition(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		GameObject gameObject = GameObject.Find(tok.str);
		if (gameObject == null)
		{
			return false;
		}
		string[] array = tok2.str.Split(",");
		float x = float.Parse(array[0]);
		float y = float.Parse(array[1]);
		float z = float.Parse(array[2]);
		float.Parse(array[3]);
		if (funcParams.GetToken(2, ref tok3))
		{
			gameObject.transform.DOMove(new Vector3(x, y, z), tok3.number);
		}
		else
		{
			gameObject.transform.position = new Vector3(x, y, z);
		}
		return true;
	}

	public bool Script_GetUnitCloseGameObjDistance(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		UnitController unit = WorldManager.Instance.GetUnit((int)tok2.number);
		if (unit == null)
		{
			component.PushNumber(float.MaxValue);
			return false;
		}
		float num = float.MaxValue;
		foreach (KeyValuePair<string, GameObject> worldGameObject in WorldManager.Instance.m_WorldGameObjects)
		{
			if (worldGameObject.Key.Contains(tok.str) && Vector3.Distance(unit.transform.position, worldGameObject.Value.transform.position) < num)
			{
				_ = worldGameObject.Value;
				num = Vector3.Distance(unit.transform.position, worldGameObject.Value.transform.position);
			}
		}
		component.PushNumber(num);
		return true;
	}

	public bool Script_AddGameObjectPosition(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		string str = tok.str;
		string[] array = tok2.str.Split(",");
		float number = tok3.number;
		float x = float.Parse(array[0]);
		float y = float.Parse(array[1]);
		float z = float.Parse(array[2]);
		Vector3 vector = new Vector3(x, y, z);
		GameObject gameObject = null;
		if (WorldManager.Instance.m_WorldGameObjects.ContainsKey(str))
		{
			gameObject = WorldManager.Instance.m_WorldGameObjects[str];
		}
		if (gameObject == null)
		{
			gameObject = GameObject.Find(str);
		}
		if (gameObject == null)
		{
			return false;
		}
		Vector3 endValue = gameObject.transform.position + vector;
		gameObject.transform.DOMove(endValue, number);
		return true;
	}

	public bool Script_RemoveComponentByName(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		string str = tok.str;
		GameObject gameObject = null;
		if (WorldManager.Instance.m_WorldGameObjects.ContainsKey(str))
		{
			gameObject = WorldManager.Instance.m_WorldGameObjects[str];
		}
		if (gameObject == null)
		{
			gameObject = GameObject.Find(str);
		}
		if (gameObject == null)
		{
			return false;
		}
		Component component2 = gameObject.GetComponent(Type.GetType(tok2.str));
		if (component2 != null)
		{
			UnityEngine.Object.Destroy(component2);
		}
		return true;
	}

	public bool Script_GameObjectDoRotate(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		string[] array = tok2.str.Split(",");
		float number = tok3.number;
		float x = float.Parse(array[0]);
		float y = float.Parse(array[1]);
		float z = float.Parse(array[2]);
		GameObject gameObject = GameObject.Find(tok.str);
		if (gameObject == null)
		{
			return false;
		}
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(3, ref tok4))
		{
			gameObject.transform.DOLocalRotate(new Vector3(x, y, z), number);
		}
		else
		{
			gameObject.transform.DOLocalRotateQuaternion(Quaternion.Euler(new Vector3(x, y, z)), number);
		}
		return true;
	}

	public bool Script_GameObjectDoScale(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		string[] array = tok2.str.Split(",");
		float number = tok3.number;
		float x = float.Parse(array[0]);
		float y = float.Parse(array[1]);
		float z = float.Parse(array[2]);
		GameObject gameObject = GameObject.Find(tok.str);
		if (gameObject == null)
		{
			return false;
		}
		gameObject.transform.DOScale(new Vector3(x, y, z), number);
		return true;
	}

	public bool Script_GameObjectDoLocalPosition(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		string[] array = tok2.str.Split(",");
		float x = float.Parse(array[0]);
		float y = float.Parse(array[1]);
		float z = float.Parse(array[2]);
		GameObject gameObject = GameObject.Find(tok.str);
		if (gameObject == null)
		{
			return false;
		}
		_ = gameObject.transform.rotation;
		List<string> list = new List<string>();
		list.Add(x.ToString());
		list.Add(y.ToString());
		list.Add(z.ToString());
		WorldManager.Instance.m_PlayerEntity.m_SceneObjectPosDic[tok.str] = list;
		gameObject.transform.DOLocalMove(new Vector3(x, y, z), tok3.number).OnComplete(delegate
		{
		});
		return true;
	}

	private bool Script_ShowDoingXiulianActionPanel(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		MainView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAINVIEW, "MainView") as MainView;
		obj.actionExecuter.SetupActionState(tok.number, "修炼中......", "", noAnim: true, canCancle: false, finishToIdel: false);
		obj.actionExecuter.DoPlayerAction();
		return true;
	}

	private bool Script_IsPlayerDead(AutomatScript component, CallFunc funcParams)
	{
		if (WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.IsDead())
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	private bool Script_AddUnitStunt(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		int num2 = (int)tok2.number;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit == null)
		{
			return false;
		}
		unit.m_Entity.m_StuntManager.AddStunt(num2);
		return true;
	}

	private bool Script_RemoveUnitStunt(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		int stuntId = (int)tok2.number;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit == null)
		{
			return false;
		}
		unit.m_Entity.m_StuntManager.RemoveStunt(stuntId);
		return true;
	}

	private bool Script_UnitHaveStunt(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		int num2 = (int)tok2.number;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit == null)
		{
			return false;
		}
		if (unit.m_Entity.m_StuntManager.HaveStunt(num2))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	private bool Script_NavMoveUnitToUnit(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		UnitController unit1 = WorldManager.Instance.GetUnit((int)tok.number);
		UnitController unit2 = WorldManager.Instance.GetUnit((int)tok2.number);
		if (unit1 == null || unit2 == null)
		{
			return false;
		}
		float number = tok3.number;
		Vector3 des = unit2.Position + unit2.transform.forward * number;
		unit1.AutoFindWay(des, 0f, 0f, delegate
		{
			Vector3 vector = unit2.transform.position - unit1.transform.position;
			vector.y = 0f;
			unit1.transform.rotation = Quaternion.LookRotation(vector.normalized);
		});
		return true;
	}

	private bool Script_PlayerNavToSelfFront(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		bool flag = false;
		float num = 0f;
		if (funcParams.GetToken(1, ref tok2))
		{
			flag = true;
			num = tok2.number;
		}
		if (component.entity == null)
		{
			return false;
		}
		Vector3 pos = component.entity.savePos;
		Vector3 vector = Vector3.zero;
		if (component.entity.m_Controller != null)
		{
			pos = component.entity.m_Controller.Position;
			vector = component.entity.m_Controller.transform.forward;
		}
		if (flag)
		{
			Vector3 des = pos + vector * num;
			PlayerController.Instance.AutoFindWay(des, 0.1f, 2f, delegate
			{
				PlayerController.Instance.FaceTarget(pos);
			}, STATE_ID.ACTION_STATE_WALK);
		}
		else
		{
			Vector3 normalized = (pos - PlayerController.Instance.Position).normalized;
			Vector3 des2 = pos + normalized * tok.number;
			PlayerController.Instance.AutoFindWay(des2, 0.1f, 2f, null, STATE_ID.ACTION_STATE_WALK);
		}
		return true;
	}

	private bool Script_GetUnitToUnitDistance(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		UnitController unit = WorldManager.Instance.GetUnit((int)tok.number);
		UnitController unit2 = WorldManager.Instance.GetUnit((int)tok2.number);
		if (unit == null || unit2 == null)
		{
			component.PushNumber(int.MaxValue);
			return false;
		}
		component.PushNumber(Vector3.Distance(unit.Position, unit2.Position));
		return true;
	}

	private bool Script_GetPlayerToSelfDistance(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity == null)
		{
			component.PushNumber(0);
			return false;
		}
		Vector3 a = component.entity.savePos;
		if (component.entity.m_Controller != null)
		{
			a = component.entity.m_Controller.Position;
		}
		a.y = 0f;
		Vector3 position = PlayerController.Instance.Position;
		position.y = 0f;
		component.PushNumber(Vector3.Distance(a, position));
		return true;
	}

	public bool Script_UnitOnHPChanged(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		UnitController unit = WorldManager.Instance.GetUnit((int)tok.number);
		UnitController unit2 = WorldManager.Instance.GetUnit((int)tok2.number);
		if (unit == null || unit2 == null)
		{
			return false;
		}
		unit2.OnHPChanged((int)tok3.number, unit);
		return true;
	}

	public bool Script_HaveUnit(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (WorldManager.Instance.GetUnit((int)tok.number) != null)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_UnitLearnPeiFang(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		long id = tok.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		UnitController unit = WorldManager.Instance.GetUnit(id);
		if (unit != null)
		{
			long id2 = tok2.Integer;
			DataMgr.ConditionMakeInt64(component.ModId, ref id2, ItemPrototype.IsModReserve);
			unit.m_Entity.LearnPeifang(id2, showTip: false);
		}
		return true;
	}

	public bool Script_UnitAddEnemyDamageLimit(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		long id = tok.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		UnitController unit = WorldManager.Instance.GetUnit(id);
		if (unit != null)
		{
			unit.m_EnemyDamageLimits.Add(new EnemyDamageLimit
			{
				enemyUnitId = (int)tok2.number,
				minHp = (int)tok3.number
			});
		}
		return true;
	}

	public bool Script_UnitRemoveEnemyDamageLimit(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken t1 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref t1))
		{
			return true;
		}
		UnitController unit = WorldManager.Instance.GetUnit((int)tok.number);
		if (unit != null)
		{
			EnemyDamageLimit enemyDamageLimit = unit.m_EnemyDamageLimits.Where((EnemyDamageLimit e) => e.enemyUnitId == (int)t1.number).FirstOrDefault();
			if (enemyDamageLimit != null)
			{
				unit.m_EnemyDamageLimits.Remove(enemyDamageLimit);
			}
		}
		return true;
	}

	private bool Script_IsPingTuSuccess(AutomatScript component, CallFunc funcParams)
	{
		component.PushNumber(PingTuView.PingTuSuccess ? 1 : 0);
		return true;
	}

	private bool Script_IsFormClosed(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		Form form = FormManager.Instance.Find(tok.str);
		component.PushNumber((form == null) ? 1 : 0);
		return true;
	}

	private bool Script_OpenFormView(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		MainUILayer.Instance.FindOrElsePushForm(tok.str);
		return true;
	}

	private bool Script_IsUnitInObjLocalRect(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		float number = tok3.number;
		UnitController unit = WorldManager.Instance.GetUnit((int)tok.number);
		if (unit == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (WorldManager.Instance.m_UnitInObjRectDic.ContainsKey(unit.guid))
		{
			WorldManager.Instance.m_UnitInObjRectDic[unit.guid].Clear();
		}
		bool flag = false;
		foreach (KeyValuePair<string, GameObject> worldGameObject in WorldManager.Instance.m_WorldGameObjects)
		{
			if (!worldGameObject.Key.Contains(tok2.str) || !(worldGameObject.Value != null))
			{
				continue;
			}
			GameObject value = worldGameObject.Value;
			Vector3 vector = value.transform.InverseTransformPoint(unit.Position);
			if (Mathf.Abs(vector.x) <= number && Mathf.Abs(vector.x) <= number)
			{
				flag = true;
				if (!WorldManager.Instance.m_UnitInObjRectDic.ContainsKey(unit.guid))
				{
					WorldManager.Instance.m_UnitInObjRectDic[unit.guid] = new List<GameObject>();
				}
				WorldManager.Instance.m_UnitInObjRectDic[unit.guid].Add(value);
			}
		}
		component.PushNumber(flag ? 1 : 0);
		return true;
	}

	private bool Script_ObjAddComponent(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		GameObject gameObject = GameObject.Find(tok.str);
		if (gameObject == null)
		{
			return false;
		}
		if (gameObject.GetComponent(tok2.str) == null)
		{
			gameObject.AddComponent(Type.GetType(tok2.str));
		}
		return true;
	}

	private bool Script_InitDici(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(3, ref tok4))
		{
			return true;
		}
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(4, ref tok5))
		{
			return true;
		}
		AutomatToken tok6 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(5, ref tok6))
		{
			return true;
		}
		AutomatToken tok7 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(6, ref tok7))
		{
			return true;
		}
		AutomatToken tok8 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(7, ref tok8))
		{
			return true;
		}
		GameObject gameObject = GameObject.Find(tok.str);
		if (gameObject == null)
		{
			return false;
		}
		Shaku_Dici component2 = gameObject.GetComponent<Shaku_Dici>();
		if (component2 == null)
		{
			return false;
		}
		component2.Init(tok4.str, (int)tok2.number, (int)tok3.number, tok5.number, tok6.number, tok7.number, tok8.number);
		return true;
	}

	private bool Script_IsBubbleFinised(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		long groupId = Dialoguelist.mTemplateList[num].groupId;
		if (Singleton<NpcBubbleChatRegulator>.Instance.ChatHasHappened(groupId))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_SetPlayerStateQiju(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if ((int)tok.number == 1)
		{
			PlayerController.Instance.m_PlayerStateComponent.m_isQiju = true;
		}
		else
		{
			PlayerController.Instance.m_PlayerStateComponent.m_isQiju = false;
		}
		PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
		component.PushNumber(0);
		return true;
	}

	public bool Script_ShowPlayerQizi(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		string str = tok.str;
		bool isShow = (int)tok2.number == 1;
		string str2 = tok3.str;
		GameObject gameObject = GameObject.Find(str);
		if (gameObject == null)
		{
			return false;
		}
		QiYuQipan component2 = gameObject.GetComponent<QiYuQipan>();
		if (component2 == null)
		{
			return false;
		}
		component2.ShowPlayerQizi(str2, isShow);
		return true;
	}

	public bool Script_SetNpcCanChat(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		if (tok2.number == 0f)
		{
			if (!PlayerController.Instance.m_CantChatNpcIds.Contains(num))
			{
				PlayerController.Instance.m_CantChatNpcIds.Add(num);
			}
			if (WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity)
			{
				npcEntity.m_CanInteract = false;
			}
		}
		else
		{
			PlayerController.Instance.m_CantChatNpcIds.Remove(num);
			if (WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity2)
			{
				npcEntity2.m_CanInteract = true;
			}
		}
		return true;
	}

	public bool Script_SetSelfCanChat(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		bool flag = tok.number == 0f;
		if (component.entity == null || !(component.entity is NpcEntity))
		{
			return false;
		}
		NpcEntity npcEntity = component.entity as NpcEntity;
		if (flag)
		{
			if (!PlayerController.Instance.m_CantChatNpcIds.Contains(npcEntity.guid))
			{
				PlayerController.Instance.m_CantChatNpcIds.Add(npcEntity.guid);
			}
		}
		else
		{
			PlayerController.Instance.m_CantChatNpcIds.Remove(npcEntity.guid);
		}
		return true;
	}

	public bool Script_PlayerEnterIdleState(AutomatScript component, CallFunc funcParams)
	{
		PlayerController.Instance.m_AnimationComponent.BreakPrimAnm();
		PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
		return true;
	}

	public bool Script_SetGBVisible(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int type = (int)tok.number;
		int state = (int)tok2.number;
		Singleton<SystemState>.Instance.UpdateState(type, state);
		return true;
	}

	public bool Script_CheckNpcLiWu(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		int num = (int)tok.number;
		int num2 = (int)tok2.number;
		bool token = funcParams.GetToken(2, ref tok3);
		if (RelationShipManager.Instance.m_NpcLiWu.ContainsKey(num))
		{
			if (RelationShipManager.Instance.m_NpcLiWu[num].ContainsKey(num2))
			{
				component.PushNumber(RelationShipManager.Instance.m_NpcLiWu[num][num2]);
			}
			else
			{
				component.PushNumber(0);
			}
			if (token)
			{
				RelationShipManager.Instance.m_NpcLiWu[num].Remove(num2);
			}
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_CheckInteractNpcJieYuanOrJieYi(AutomatScript component, CallFunc funcParams)
	{
		if (RoleInteract.Instance == null || RoleInteract.Instance.Npc == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("当前没有交互对象");
			}
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		bool flag = false;
		if ((int)tok.number == -1)
		{
			flag = RelationShipManager.Instance.CheckPlayerExpWithNpc(EXPERIENCE_TYPE.RT_JIEYUAN, RoleInteract.Instance.Npc.guid) == RoleInteract.Instance.Npc.guid || RelationShipManager.Instance.CheckPlayerExpWithNpc(EXPERIENCE_TYPE.RT_JIEYI, RoleInteract.Instance.Npc.guid) == RoleInteract.Instance.Npc.guid;
		}
		else
		{
			EXPERIENCE_TYPE eXPERIENCE_TYPE = (EXPERIENCE_TYPE)tok.number;
			if (eXPERIENCE_TYPE == EXPERIENCE_TYPE.RT_JIEYUAN || eXPERIENCE_TYPE == EXPERIENCE_TYPE.RT_JIEYI)
			{
				flag = RelationShipManager.Instance.CheckPlayerExpWithNpc(eXPERIENCE_TYPE, RoleInteract.Instance.Npc.guid) == RoleInteract.Instance.Npc.guid;
			}
		}
		if (flag)
		{
			component.PushNumber(1);
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogError("此函数只能用于判定玩家与Npc是否结缘或者结义");
		}
		return false;
	}

	public bool Script_CheckNpcIsInCameraView(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit == null)
		{
			component.PushNumber(0);
			return true;
		}
		MeshRenderer meshRenderer = unit.gameObject.GetComponent<MeshRenderer>();
		if (meshRenderer == null)
		{
			meshRenderer = unit.gameObject.GetComponentInChildren<MeshRenderer>();
		}
		if (meshRenderer != null && meshRenderer.isVisible)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_NavSelfToPatrolPoint(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken t0 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref t0))
		{
			return true;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok))
		{
			return true;
		}
		AutomatToken t2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref t2))
		{
			return true;
		}
		if (component.entity == null || component.entity.m_Controller == null)
		{
			component.PushNumber(0);
			return true;
		}
		Vector3 selfPos = component.entity.m_Controller.Position;
		if (EntrustEventPointPrototype.mTemplateListByType.TryGetValue((int)tok.number, out var value))
		{
			if (value.Count <= 0)
			{
				component.PushNumber(0);
				return true;
			}
			value = (from e in value
				where Vector3.Distance(selfPos, e.GetPos()) <= t0.number
				where MapManager.Instance.CheckPointIsInAreaGroup(e.GetPos(), (int)t2.number)
				select e).ToList();
			if (value.Count <= 0)
			{
				component.PushNumber(0);
				return true;
			}
			Vector3 pos = value[UnityEngine.Random.Range(0, value.Count)].GetPos();
			NpcController npcController = component.entity.m_Controller as NpcController;
			if (npcController != null)
			{
				npcController.AutoFindWay(pos, UnityEngine.Random.Range(1f, 5f), 1f, null, STATE_ID.ACTION_STATE_WALK);
				component.PushNumber(1);
				return true;
			}
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_EnableOrDisableNpcPatrol(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return true;
		}
		if (npcController.canPatrol = (int)tok.number == 1)
		{
			npcController.m_NpcPatrolComponent?.EnterPatrol();
		}
		return true;
	}

	public bool Script_PopAutoDialog(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		string str = tok.str;
		(HintUILayer.Instance.FindOrElsePushForm("NpcAutoChatView") as NpcAutoChatView).ShowAutoDialog(int.Parse(str));
		return true;
	}

	public bool Script_PopAutoDialogByNpcId(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int npcId = (int)tok.number;
		string str = tok2.str;
		(HintUILayer.Instance.FindOrElsePushForm("NpcAutoChatView") as NpcAutoChatView).ShowAutoDialogByNpcStringLang(npcId, int.Parse(str));
		return true;
	}

	public bool Script_IsNpcAutoChatFinished(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = int.Parse(tok.str);
		if (WorldManager.Instance.m_PlayerEntity.m_NpcAutoChatFinishDialogIds.Contains(num))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_CompleteCondition(AutomatScript component, CallFunc funcParams)
	{
		if (!(component.entity is NpcEntity npcEntity))
		{
			return false;
		}
		foreach (QuestLog item in WorldManager.Instance.m_PlayerEntity.m_Quest.GetDoingMainBranchQuest())
		{
			foreach (ConditionPrototype item2 in (from e in item.GetFinishGroupConditions()
				where e.type == conditiontype.talktonpc
				select e).ToList())
			{
				if (item2.conditionData.npcIdData.npcId == npcEntity.guid)
				{
					item2.ForceAchieve();
				}
			}
		}
		return true;
	}

	public bool Script_RobAssignItemFormNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (WorldManager.Instance.GetEntity((int)tok.number) is NpcEntity npcEntity)
		{
			Item firstItem = npcEntity.m_itemStorage.GetFirstItem((int)tok2.number);
			if (firstItem != null)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(firstItem.m_pProtoId, firstItem.GetOverlap()).CreateData(firstItem);
				npcEntity.m_itemStorage.RemoveItem(firstItem, firstItem.GetOverlap());
			}
			else
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId((int)tok2.number, 1).CreateData();
				npcEntity.m_itemStorage.RemoveItem((int)tok2.number, 1);
			}
		}
		return true;
	}

	public bool Script_ShowItemUsePop(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(tok.str);
		return true;
	}

	public bool Script_Interactable(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		int num = 0;
		if (funcParams.GetToken(0, ref tok))
		{
			num = (int)tok.number;
		}
		PlayerController.Instance.canInteract = num == 1;
		return true;
	}

	public bool Script_SetNpcInteractable(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		NpcEntity npcEntity = component.entity as NpcEntity;
		bool flag = tok.number == 1f;
		if (funcParams.GetToken(1, ref tok2))
		{
			npcEntity = WorldManager.Instance.GetEntity((int)tok.number) as NpcEntity;
			flag = tok2.number == 1f;
		}
		if (npcEntity == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("Entity不存在");
			}
			return false;
		}
		if (WorldManager.Instance.IsPlayer(npcEntity.guid))
		{
			PlayerController.Instance.canInteract = flag;
			return true;
		}
		if (flag)
		{
			PlayerController.Instance.m_CantChatNpcIds.Remove(npcEntity.guid);
			npcEntity.m_CanInteract = true;
		}
		else
		{
			if (!PlayerController.Instance.m_CantChatNpcIds.Contains(npcEntity.guid))
			{
				PlayerController.Instance.m_CantChatNpcIds.Add(npcEntity.guid);
			}
			npcEntity.m_CanInteract = false;
		}
		return true;
	}

	public bool Script_AddPlayerPlayTime(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		WorldManager.Instance.m_PlayerEntity.m_GamePlayedSecond += tok.number;
		PlayerQuest.mainQuestTimeSecond += tok.number;
		AppGame.Instance.ForceAddMgrRefreshTime(tok.number);
		return true;
	}

	public bool Script_AddQuestTime(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		PlayerQuest.mainQuestTimeSecond += tok.number * 60f;
		AppGame.Instance.ForceAddMgrRefreshTime(tok.number * 60f);
		if (funcParams.GetToken(1, ref tok2))
		{
			PlayerQuest.mainQuestTimeSecond += tok2.number * 60f * 24f / 2f;
			AppGame.Instance.ForceAddMgrRefreshTime(tok2.number * 60f * 24f);
		}
		return true;
	}

	public bool Script_AddQuestTimeNotAddXiuWei(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		PlayerQuest.mainQuestTimeSecond += tok.number * 60f;
		AppGame.Instance.ForceAddMgrRefreshTime(tok.number * 60f);
		if (funcParams.GetToken(1, ref tok2))
		{
			PlayerQuest.mainQuestTimeSecond += tok2.number * 60f * 24f;
			AppGame.Instance.ForceAddMgrRefreshTime(tok2.number * 60f * 24f);
		}
		AppGame.Instance.StartCoroutine(AddQuestTimeNotAddXiuWei());
		return true;
	}

	private IEnumerator AddQuestTimeNotAddXiuWei()
	{
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.m_SkipGetXiuWei = true;
		}
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.m_SkipGetXiuWei = false;
		}
	}

	public bool Script_IsTeamMember(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		long id = tok.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		bool flag = TeamManager.Instance.HasTeamMember(id);
		component.PushNumber(flag ? 1 : 0);
		return true;
	}

	public bool Script_AddTeamMember(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		long id = tok2.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		TeamManager.Instance.AddTeamMember(tok.Integer, id);
		return true;
	}

	public bool Script_RemoveTeamMember(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		long id = tok2.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		TeamManager.Instance.RemoveTeamMember(tok.Integer, id);
		return true;
	}

	public bool Script_DeployMember(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		long id = tok.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		TeamManager.Instance.DeployMember(id);
		return true;
	}

	public bool Script_UnDeployMember(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		long id = tok.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		TeamManager.Instance.UnDeployMember(id);
		return true;
	}

	public bool Script_IsPlayerMemberDead(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		return TeamManager.Instance.IsPlayerMemberDead(tok.numberInt);
	}

	public bool Script_AddHostility(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		TeamManager.Instance.AddHostility(tok.numberInt, tok2.numberInt);
		return true;
	}

	public bool Script_RemoveHostility(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		TeamManager.Instance.RemoveHostility(tok.numberInt, tok2.numberInt);
		return true;
	}

	public bool Script_AddNeutrality(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		TeamManager.Instance.AddNeutrality(tok.numberInt);
		return true;
	}

	public bool Script_RemoveNeutrality(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		TeamManager.Instance.RemoveNeutrality(tok.numberInt);
		return true;
	}

	public bool Script_TuneNeutrality2Hostility(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		TeamManager.Instance.TurnNeutrality2Hostility(tok.numberInt);
		return true;
	}

	public bool Script_TuneHostility2Neutrality(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		TeamManager.Instance.TurnHostility2Neutrality(tok.numberInt);
		return true;
	}

	public bool Script_NpcFollowStart(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		long id = tok.Integer;
		int integer = tok2.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		NpcController npcController = WorldManager.Instance.GetUnit(id) as NpcController;
		if (npcController != null)
		{
			npcController.FollowNpc(integer);
		}
		return true;
	}

	public bool Script_NpcFollowStop(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		long id = tok.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
		if (WorldManager.Instance.GetEntity(id) is NpcEntity npcEntity)
		{
			if (npcEntity.m_UnitController != null)
			{
				(npcEntity.m_UnitController as NpcController).ExitTeamFight();
			}
			npcEntity.FollowNpc(0L, follow: false);
		}
		return true;
	}

	public bool Script_AddItemToShotCut(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		tok3.number = 0f;
		funcParams.GetToken(2, ref tok3);
		int num = (int)tok3.number;
		ItemPrototype itemPrototype = null;
		if (num > 0)
		{
			itemPrototype = ItemPrototype.GetItemPrototype(num);
		}
		if (itemPrototype == null || itemPrototype.type != 4 || itemPrototype.subType < 4 || itemPrototype.subType > 6)
		{
			return false;
		}
		int itemCount = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(num);
		int num2 = (int)tok.number - 1;
		int num3 = (int)tok2.number - 1;
		num = ((itemCount > 0) ? num : 0);
		if (MonoSingleton<ShotcutExecuter>.Instance != null && MonoSingleton<ShotcutExecuter>.Instance.Manager != null && num2 < MonoSingleton<ShotcutExecuter>.Instance.Manager.Length && num3 < MonoSingleton<ShotcutExecuter>.Instance.Manager[num2].Length)
		{
			MonoSingleton<ShotcutExecuter>.Instance.Manager[num2][num3] = num;
		}
		MonoSingleton<ShotcutExecuter>.Instance.RefresSlotUI();
		return true;
	}

	public bool Script_CheckTimeIsHour(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if ((int)tok.number == WorldManager.Instance.m_PlayerEntity.m_GameTimeHour)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_PaiMaiHangPopBubbleDialogue(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		string str = tok.str;
		string str2 = tok2.str;
		List<int> npcIds = (from e in str.Split("|")
			select int.Parse(e)).ToList();
		List<int> popIds = (from e in str2.Split("|")
			select int.Parse(e)).ToList();
		Singleton<BuYeJingManager>.Instance.SetNpcPopBubbleDialogue(npcIds, popIds, (int)tok3.number == 1);
		return true;
	}

	public bool Script_CloseJieMiView(AutomatScript component, CallFunc funcParams)
	{
		JieMiView jieMiView = JieMiQuestView.Instance?.jieMiView;
		if (jieMiView != null)
		{
			jieMiView.OnCloseClick();
		}
		return true;
	}

	public bool Script_CloseJieMiQuestView(AutomatScript component, CallFunc funcParams)
	{
		JieMiQuestView jieMiQuestView = FormManager.Instance.GetForm(FormType.FORM_TYPE_MAP_JIEMIQUESTVIEW) as JieMiQuestView;
		if (jieMiQuestView != null)
		{
			jieMiQuestView.OnCloseClick();
		}
		return true;
	}

	public bool Script_IsQingGongNodeActived(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int nodeId = (int)tok.number;
		if (WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.IsNodeActive(nodeId))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_ShowOrHideCustomGameObject(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		string str = tok.str;
		bool show = tok2.number == 1f;
		WorldManager.Instance.ShowOrHideCustomGameObject(str, show);
		return true;
	}

	public bool Script_ForceTanPaoPao(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (NpcBubbleChatView.Instance != null)
		{
			NpcBubbleChatView.Instance.forceShow = tok.number == 1f;
		}
		return true;
	}

	public bool Script_NpcTanPaoPao(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		int popid = (int)tok2.number;
		Singleton<NpcBubbleChatRegulator>.Instance.AddRandomNpcBubbleDialogue(num, popid, RandomTalk.RANDOMTALKTYPE.RT_Quest);
		return true;
	}

	public bool Script_NpcTanPaoPaoByStringLang(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int numberInt = tok.numberInt;
		int stringlangid = int.Parse(tok2.str);
		Singleton<NpcBubbleChatRegulator>.Instance.AddNpcBubbleDialogue(numberInt, stringlangid);
		return true;
	}

	public bool Script_IsNpcPaoPaoTanWan(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		if (Singleton<NpcBubbleChatRegulator>.Instance.BubbleView.HasRandomNpcTalkCompleted(num) && Singleton<NpcBubbleChatRegulator>.Instance.BubbleView.HasRandomNpcTemporaryTalkCompleted(num))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsPlayerWanZhongGongJiLe(AutomatScript component, CallFunc funcParams)
	{
		if (WorldManager.Instance.m_PlayerEntity.m_IsWanZhongGongJiLe)
		{
			WorldManager.Instance.m_PlayerEntity.m_IsWanZhongGongJiLe = false;
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_GameObjectDemolish(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		NpcController npc = WorldManager.Instance.GetNpc((int)tok.number);
		if (npc != null)
		{
			Demolish demolish = npc.transform.FindChildCustom<Demolish>();
			if (demolish != null)
			{
				demolish.DirectDemolish();
			}
		}
		return true;
	}

	public bool Script_SetUnitHeadHide(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		NpcController npc = WorldManager.Instance.GetNpc((int)tok.number);
		if (npc != null)
		{
			npc.m_UnitHead.parent.SetActivate((int)tok2.number == 0);
		}
		return true;
	}

	public bool Script_ForceKillEntrust(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		Singleton<EntrustGlobalManager>.Instance.ForceKillEntrust((int)tok.number);
		return true;
	}

	public bool Script_IsAcceptOrFinishEntrustXuanShang(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(3, ref tok4))
		{
			return true;
		}
		int num = (int)tok.number;
		int num2 = (int)tok2.number;
		int num3 = (int)tok3.number;
		bool flag = (int)tok4.number == 1;
		switch (num)
		{
		case 0:
			switch (num3)
			{
			case 0:
				if (Singleton<EntrustGlobalManager>.Instance.IsEntrustIdAccepted(num2) == flag)
				{
					component.PushNumber(1);
					return true;
				}
				component.PushNumber(0);
				return true;
			case 1:
				if ((Singleton<EntrustGlobalManager>.Instance.IsEntrustIdFinished(num2) || Singleton<EntrustGlobalManager>.Instance.IsEntrustIdClosed(num2)) == flag)
				{
					component.PushNumber(1);
					return true;
				}
				component.PushNumber(0);
				return true;
			}
			break;
		case 1:
			switch (num3)
			{
			case 0:
				if (Singleton<XuanShangManager>.Instance.IsAccepted(num2) == flag)
				{
					component.PushNumber(1);
					return true;
				}
				component.PushNumber(0);
				return true;
			case 1:
				if (Singleton<XuanShangManager>.Instance.IsFinished(num2) == flag)
				{
					component.PushNumber(1);
					return true;
				}
				component.PushNumber(0);
				return true;
			}
			break;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_CommonTipViewCounter(AutomatScript component, CallFunc funcParams)
	{
		CommonTipView.Instance.Counter(delegate
		{
		});
		return true;
	}

	public bool Script_CommonTipViewCounterFinish(AutomatScript component, CallFunc funcParams)
	{
		if (CommonTipView.Instance.IsCounterFinished())
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_CheckDemolishObject(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(1, ref tok2))
		{
			int num = (int)tok2.number;
			if (WorldManager.Instance.m_PlayerEntity.m_DesdroyedObjectNpcId.Contains(num))
			{
				component.PushNumber(1);
			}
			else
			{
				component.PushNumber(0);
			}
			return true;
		}
		int item = (int)tok.number;
		if (WorldManager.Instance.m_PlayerEntity.m_DesdroyedObject.Contains(item))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_NpcLeaveCompareMoveToOriginPos(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(1, ref tok2))
		{
			NpcEntity npcEntity = component.entity as NpcEntity;
			if (npcEntity.m_UnitController != null && npcEntity.m_UnitController is NpcController npcController)
			{
				npcController.MoveToComparerOriginPos();
			}
			return true;
		}
		int num = (int)tok.number;
		NpcController npc = WorldManager.Instance.GetNpc(num);
		if (npc != null)
		{
			npc.MoveToComparerOriginPos();
		}
		return true;
	}

	public bool Script_IsNpcNeedMoveToCompareOriginPos(AutomatScript component, CallFunc funcParams)
	{
		NpcController npc = WorldManager.Instance.GetNpc(component.entity.guid);
		if (npc != null && Vector3.Distance(npc.Position, npc.m_comparerob_origin_pos) > 0.2f)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_NpcIsCompareWithPlayer(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(1, ref tok2))
		{
			NpcEntity npcEntity = component.entity as NpcEntity;
			if (npcEntity.m_UnitController != null && npcEntity.m_UnitController is NpcController npcController)
			{
				if (npcController.IsCompareWithPlayer())
				{
					component.PushNumber(1);
					return true;
				}
				component.PushNumber(0);
				return true;
			}
		}
		int num = (int)tok.number;
		NpcController npc = WorldManager.Instance.GetNpc(num);
		if (npc != null && npc.IsCompareWithPlayer())
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsNpcCanBeKill(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(1, ref tok2) && component.entity is NpcEntity npcEntity)
		{
			if (npcEntity.m_CanDead && npcEntity.m_nHostileColor == HOSTILE_COLOR.HOS_COLOR_RED)
			{
				component.PushNumber(1);
				return true;
			}
			component.PushNumber(0);
			return true;
		}
		int num = (int)tok.number;
		if (WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity2)
		{
			if (npcEntity2.m_CanDead && npcEntity2.m_nHostileColor == HOSTILE_COLOR.HOS_COLOR_RED)
			{
				component.PushNumber(1);
				return true;
			}
			component.PushNumber(0);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsPlayerMoveState(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (Enum.TryParse<PlayerStateComponent.MoveState>(tok.str, out var result) && PlayerController.Instance.m_PlayerStateComponent.m_MoveState == result)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_AddNotCheckBubbleDisNpcId(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		PlayerController.Instance.m_BubbleNotCheckDis.Add(num);
		return true;
	}

	public bool Script_OpenSheepView(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int numberInt = tok.numberInt;
		int numberInt2 = tok2.numberInt;
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_SHEEPVIEW, "SheepView") as SheepView).OpenSheepView(numberInt, numberInt2);
		return true;
	}

	public bool Script_OpenShuangXiuViewWithInteractNpc(AutomatScript component, CallFunc funcParams)
	{
		if (component.m_holder == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("脚本持有者未赋值");
			}
			return false;
		}
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_SHUANGXIU, "ShuangXiuView") as ShuangXiuView).Open(component.m_holder.guid);
		return true;
	}

	public bool Script_IsSheepGameFinished(AutomatScript component, CallFunc funcParams)
	{
		component.PushNumber(SheepView.Instance.IsSheepGameFinished() ? 1 : 0);
		return true;
	}

	public bool Script_GetSheepResult(AutomatScript component, CallFunc funcParams)
	{
		component.PushNumber(SheepView.Instance.GetResult() ? 1 : 0);
		return true;
	}

	public bool Script_LoadTmpScene(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		ForceSceneCollection forceSceneCollection = Resources.Load<ForceSceneCollection>("MyAssets/" + tok.str);
		MySceneManager.Instance.AddTmpLoadScene(forceSceneCollection.sceneNames.ToList());
		return true;
	}

	public bool Script_ClearTmpScene(AutomatScript component, CallFunc funcParams)
	{
		MySceneManager.Instance.ClearTmpLoadScene();
		return true;
	}

	public bool Script_OpenGeZiGame(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int numberInt = tok.numberInt;
		int numberInt2 = tok2.numberInt;
		int gameid = UnityEngine.Random.Range(numberInt, numberInt2 + 1);
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_GEZIVIEW, "GeZiView") as GeZiView).LoadGame(gameid);
		return true;
	}

	public bool Script_IsGeZiGameFinished(AutomatScript component, CallFunc funcParams)
	{
		if (GeZiGame.Instance == null)
		{
			component.PushNumber(1);
			return true;
		}
		if (FormManager.Instance.GetForm(FormType.FORM_TYPE_GEZIVIEW) == null)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsGeZiGameSuccess(AutomatScript component, CallFunc funcParams)
	{
		if (GeZiGame.Instance == null)
		{
			component.PushNumber(0);
			return true;
		}
		if (FormManager.Instance.GetForm(FormType.FORM_TYPE_GEZIVIEW) == null && GeZiGame.Instance.m_LastGameSuccess)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_AudioPreloadMusic(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AudioController.PreLoadSound("Music", tok.str);
		return true;
	}

	public bool Script_AudioPlayMusic(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		WorldManager.Instance.mbPlayMusicByJuQing = true;
		AudioController.PlayMusic(tok.str);
		return true;
	}

	public bool Script_SetPlayMusicYouYin(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		WorldManager.Instance.mbPlayYouYinMusic = tok.numberInt == 1;
		return true;
	}

	public bool Script_AudioStopSpecialMusic(AutomatScript component, CallFunc funcParams)
	{
		WorldManager.Instance.mbPlaySpecialMusic = false;
		return true;
	}

	public bool Script_AudioPlaySfx(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		bool flag = false;
		if (funcParams.GetToken(1, ref tok2) && tok2.numberInt == 1)
		{
			flag = true;
		}
		AudioObject checkAudioObj = AudioController.Play(tok.str);
		if (flag)
		{
			SingletonMonoBehaviour<AudioController>.Instance.SetCheckAudioObj(checkAudioObj);
		}
		return true;
	}

	public bool Script_IsAudioEnd(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			component.PushNumber(0);
			return false;
		}
		component.PushNumber(SingletonMonoBehaviour<AudioController>.Instance.CheckAudioIsEnd(tok.str) ? 1 : 0);
		return true;
	}

	public bool Script_AudioPlayPlayerAreaMusic(AutomatScript component, CallFunc funcParams)
	{
		WorldManager.Instance.mbPlayFightMusic = false;
		WorldManager.Instance.mbPlayMusicByJuQing = false;
		if (MapAreaPrototype.mTemplateListByGroupId.ContainsKey(MapManager.Instance.m_CurrentInsedeAreaGroupId))
		{
			MapAreaPrototype mapAreaPrototype = MapAreaPrototype.mTemplateListByGroupId[MapManager.Instance.m_CurrentInsedeAreaGroupId].FirstOrDefault();
			if (mapAreaPrototype != null)
			{
				MapManager.Instance.PlayMapAreaMusic(mapAreaPrototype);
			}
		}
		return true;
	}

	public bool Script_SetEnterMap(AutomatScript component, CallFunc funcParams)
	{
		WorldManager.Instance.m_bEnteredMap = true;
		return true;
	}

	public bool Script_ShowTelepoterLoadingView(AutomatScript component, CallFunc funcParams)
	{
		LoadingView.m_LoadTeleport = true;
		HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_LOADING, "LoadingView");
		return true;
	}

	public bool Script_IsTelepoterLoadingViewClosed(AutomatScript component, CallFunc funcParams)
	{
		if (FormManager.Instance.GetForm(FormType.FORM_TYPE_LOADING) != null)
		{
			component.PushNumber(0);
		}
		else
		{
			component.PushNumber(1);
		}
		return true;
	}

	public bool Script_CloseWineGame(AutomatScript component, CallFunc funcParams)
	{
		WineGameView.Instance?.Close();
		return true;
	}

	public bool Script_CheckWineGameIsClose(AutomatScript component, CallFunc funcParams)
	{
		if (WineGameView.Instance == null)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_OpenWineGame(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		(MainUILayer.Instance.FindOrElsePushForm("WineGameView") as WineGameView).OnInitByScript(tok.numberInt, tok2.numberInt, tok3.numberInt);
		return true;
	}

	public bool Script_OpenGambleGame(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		(MainUILayer.Instance.FindOrElsePushForm("WineGameView") as WineGameView).OnInitByScript(tok.numberInt, tok2.numberInt, tok3.numberInt, isGamble: true);
		return true;
	}

	public bool Script_OpenDiceGameView(AutomatScript component, CallFunc funcParams)
	{
		if (component.m_holder == null)
		{
			return false;
		}
		DiceGameView diceGameView = MainUILayer.Instance.FindOrElsePushForm("DiceGameView") as DiceGameView;
		if (diceGameView == null)
		{
			return false;
		}
		diceGameView.OpenPanel(component.m_holder.guid);
		return true;
	}

	public bool Script_CheckDiceGameIsClose(AutomatScript component, CallFunc funcParams)
	{
		if (DiceGameView.Instance == null)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_CloseDiceGameView(AutomatScript component, CallFunc funcParams)
	{
		DiceGameView.Instance?.ClosePanel();
		return true;
	}

	public bool Script_CheckWineResult(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (WineGameView.Instance?.result == tok.numberInt)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_CheckActionType(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_ItemActionType == (ItemActionType)tok.numberInt)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsHuaYuanFinish(AutomatScript component, CallFunc funcParams)
	{
		if (WorldManager.Instance.m_PlayerEntity.m_ItemActionType == ItemActionType.HuaYuan)
		{
			component.PushNumber(0);
		}
		else
		{
			component.PushNumber(1);
		}
		return true;
	}

	public bool Script_IsHuaYuan(AutomatScript component, CallFunc funcParams)
	{
		if (WorldManager.Instance.m_PlayerEntity.m_ItemActionType == ItemActionType.HuaYuan)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_HuaYuanCount(AutomatScript component, CallFunc funcParams)
	{
		component.PushNumber(WorldManager.Instance.m_PlayerEntity.m_KetouCount);
		return false;
	}

	public bool Script_ShowOrHideButtons(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons = tok.number == 1f;
		MainView.instance?.RefreshShowOrHideButtons();
		return true;
	}

	public bool Script_OpenQieHuanMoShiView(AutomatScript component, CallFunc funcParams)
	{
		if (!WorldManager.Instance.IsShouBing() && !AppGame.Instance.m_MobileTest)
		{
			MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_QieHuanMoShiView, "QieHuanMoShiView");
		}
		else
		{
			AppGame.Instance.m_LockCameraView = true;
			GameSaving.Instance.m_LockCameraView = AppGame.Instance.m_LockCameraView;
			if (AppGame.Instance.m_LockCameraView)
			{
				WorldManager.Instance?.ShowOrHideCursor(show: false);
				WorldManager.Instance?.m_PlayerVMFreeCamera?.SetEnable(enable: true);
				WorldManager.Instance?.m_PlayerVMFreeCamera?.SetFollowTarget(PlayerController.Instance.transform);
				WorldManager.Instance?.m_PlayerVMFreeCamera?.InitCameraDistance();
			}
			else
			{
				WorldManager.Instance?.ShowOrHideCursor(show: true);
				WorldManager.Instance?.m_PlayerVMFreeCamera?.SetEnable(enable: false);
			}
			if (MainView.instance != null)
			{
				MainView.instance?.m_MainKeyTip.OnRefresh();
			}
		}
		return true;
	}

	public bool Script_LearnMiShuMiFa(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		if (Mystique.GetInfo(num) != null)
		{
			string text = ((Mystique.GetInfo(num).type == 1) ? LocalString.mishu : LocalString.title_mifa);
			text = text + ": " + Stringlang.GetStr(Mystique.GetInfo(num).name);
			if (PlayerController.Instance.m_Entity.AddMystiques(num))
			{
				HintUILayer.Instance.PopGetItemMsg(text ?? "", LocalString.learnt4);
				Tools.ShowItemUsedPop(string.Format(LocalString.learnt6, text));
			}
			else
			{
				Tools.ShowItemUsedPop(string.Format(LocalString.learnt3, text));
			}
		}
		return true;
	}

	public bool Script_RemoveLearnedMiShuMiFa(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		string text = ((Mystique.GetInfo(num).type == 1) ? LocalString.mishu : LocalString.title_mifa);
		text = text + ": " + Stringlang.GetStr(Mystique.GetInfo(num).name);
		if (PlayerController.Instance.m_Entity.RemoveMystiques(num))
		{
			HintUILayer.Instance.PopGetItemMsg(text ?? "", LocalString.forget);
			Tools.ShowItemUsedPop(string.Format(LocalString.forget2, text));
		}
		return true;
	}

	public bool Script_AddYinDaoValue(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!WorldManager.Instance.m_PlayerEntity.m_Yindao.Contains(tok.numberInt))
		{
			WorldManager.Instance.m_PlayerEntity.m_Yindao.Add(tok.numberInt);
		}
		return true;
	}

	public bool Script_OpenYinDaoForm(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int numberInt = tok.numberInt;
		int numberInt2 = tok2.numberInt;
		FabricationView.Instance.OpenFabrication(numberInt, (LivingType)numberInt2);
		return true;
	}

	public bool Script_OpenTelePortMap(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		LearnViewNew.Instance?.OnClickClose();
		BagView_mobile.Instance?.Close();
		int numberInt = tok.numberInt;
		MapViewNew mapViewNew = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAP_VIEW_NEW, "MapView") as MapViewNew;
		if (mapViewNew != null)
		{
			mapViewNew.OpenTelePortByItem(numberInt);
		}
		return true;
	}

	public bool Script_ShowFaceView(AutomatScript component, CallFunc funcParams)
	{
		FaceSetView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FaceSetView, "FaceSetView") as FaceSetView;
		obj.SetName = true;
		obj.Show();
		return true;
	}

	public bool Script_OpenDiaoYuForm(AutomatScript component, CallFunc funcParams)
	{
		Singleton<ArtistrySystem>.Instance.OpenFish(50029L);
		return true;
	}

	public bool Script_CheckYinDaoFinish(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_Yindao.Contains(tok.numberInt))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_OpenJingMaiYinDao(AutomatScript component, CallFunc funcParams)
	{
		MainViewSettings.X_Instance?.OpenJingMaiYinDao();
		return true;
	}

	public bool Script_OpenCharacterYinDao(AutomatScript component, CallFunc funcParams)
	{
		MainViewSettings.X_Instance?.OpenCharacterYinDao();
		return true;
	}

	public bool Script_OpenSpellYinDao(AutomatScript component, CallFunc funcParams)
	{
		MainViewSettings.X_Instance?.OpenSpellYinDao();
		return true;
	}

	public bool Script_OpenWanZongYinDao(AutomatScript component, CallFunc funcParams)
	{
		MainViewSettings.X_Instance?.OpenWanZongYinDao();
		return true;
	}

	public bool Script_CheckFeiGeFinish(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (AnswerViewNew.IsMatchAnswerExtraConditions(tok.str, component.ModId))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("飞鸽检测测试：{0} 返回 1", tok.str);
			}
			component.PushNumber(1);
		}
		else
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("飞鸽检测测试：{0} 返回 0", tok.str);
			}
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_StartGuanQia(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		Singleton<GuanQiaManager>.Instance.InitGuanQia(tok.numberInt);
		return true;
	}

	public bool Script_OpenMusicGame(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		MainView.instance.OpenMusicGameView(tok.numberInt);
		return true;
	}

	public bool Script_CheckMusicGameState(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (MusicGameView.Instance == null || MusicGameView.Instance.m_State == (MusicGameState)(int)tok.number)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_CheckMusicGameSuc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!(MusicGameView.Instance == null) && (float)MusicGameView.Instance.GetSucRatio() >= tok.number)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_CheckMusicGameCombo(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if ((float)MusicGameView.Instance.maxCombo >= tok.number)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_NpcJoinMenPai(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		Singleton<MenPaiManager>.Instance.NpcJoinMenPaiByScript(tok.numberInt, tok2.numberInt);
		return true;
	}

	public bool Script_NpcLeaveMenPai(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int numberInt = tok.numberInt;
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(numberInt);
		if (npcMenPai == null || npcMenPai.m_MenPaiId == 0)
		{
			return true;
		}
		Singleton<MenPaiManager>.Instance.NpcLeaveMenPai(numberInt, npcMenPai.m_MenPaiId);
		return true;
	}

	public bool Script_SetMenPaiRelation(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int numberInt = tok.numberInt;
		int numberInt2 = tok2.numberInt;
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(numberInt2);
		MenPaiEntity npcMenPai2 = Singleton<MenPaiManager>.Instance.GetNpcMenPai(numberInt);
		if (npcMenPai == null || npcMenPai2 == null)
		{
			return true;
		}
		if (npcMenPai.MainMenPaiId == npcMenPai.m_MenPaiId)
		{
			npcMenPai2.MainMenPaiId = npcMenPai.m_MenPaiId;
		}
		return true;
	}

	public bool Script_SetMenPaiName(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int numberInt = tok.numberInt;
		int numberInt2 = tok2.numberInt;
		MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(numberInt);
		if (menPaiEntity == null || menPaiEntity.m_MenPaiId == 0)
		{
			return true;
		}
		string str = Stringlang.GetStr(numberInt2);
		menPaiEntity.SetMenPaiName(str);
		return true;
	}

	public bool Script_NpcMenPaiShenFenLevelUp(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int numberInt = tok.numberInt;
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(numberInt);
		if (npcMenPai == null || npcMenPai.m_MenPaiId == 0)
		{
			return true;
		}
		Singleton<MenPaiManager>.Instance.NpcMenPaiShenFenLevelUp(numberInt);
		return true;
	}

	public bool Script_SetMenPaiQuest(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int numberInt = tok.numberInt;
		PlayerController.Instance.m_PlayerEntity.m_HaveMenPaiQuest = numberInt == 0;
		return true;
	}

	public bool Script_SetXuanShangQuestState(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int numberInt = tok.numberInt;
		foreach (XuanShangQuest acceptedXuanShangQuest in Singleton<XuanShangManager>.Instance.m_AcceptedXuanShangQuests)
		{
			if (acceptedXuanShangQuest.Prototype.acceptScript == component.m_nScriptID)
			{
				switch (numberInt)
				{
				case 0:
					acceptedXuanShangQuest.DoFail();
					break;
				case 1:
					acceptedXuanShangQuest.DoFinish();
					break;
				}
				return true;
			}
		}
		return true;
	}

	public bool Script_FinishOrFailXuanShang(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(2, ref tok3))
		{
			List<long> list = new List<long>();
			for (int i = tok.numberInt; i <= tok2.numberInt; i++)
			{
				list.Add(i);
			}
			int numberInt = tok3.numberInt;
			foreach (XuanShangQuest acceptedXuanShangQuest in Singleton<XuanShangManager>.Instance.m_AcceptedXuanShangQuests)
			{
				if (list.Contains(acceptedXuanShangQuest.Prototype.id))
				{
					switch (numberInt)
					{
					case 0:
						acceptedXuanShangQuest.DoFail();
						break;
					case 1:
						acceptedXuanShangQuest.DoFinish();
						break;
					}
					return true;
				}
			}
		}
		else
		{
			int numberInt2 = tok.numberInt;
			int numberInt3 = tok2.numberInt;
			foreach (XuanShangQuest acceptedXuanShangQuest2 in Singleton<XuanShangManager>.Instance.m_AcceptedXuanShangQuests)
			{
				if (acceptedXuanShangQuest2.Prototype.id == numberInt2)
				{
					switch (numberInt3)
					{
					case 0:
						acceptedXuanShangQuest2.DoFail();
						break;
					case 1:
						acceptedXuanShangQuest2.DoFinish();
						break;
					}
					return true;
				}
			}
		}
		return true;
	}

	public bool Script_SetCanContinueWayPointEvent(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		PlayerController.Instance.m_PlayerEntity.m_CanContinueWayPointEvent = tok.numberInt == 0;
		return true;
	}

	public bool Script_ChangeXiaYunLuRank(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (PlayerController.Instance != null)
		{
			Singleton<XiaYunLuManager>.Instance.m_ForcePlayerRank = tok.numberInt;
		}
		return true;
	}

	public bool Script_SetLeftItemTipShow(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		MainView.instance.hideLeftItemTip = tok.numberInt == 0;
		return true;
	}

	public bool Script_ShowOrHideMainView(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (tok.number == 0f)
		{
			if (MainView.instance != null)
			{
				MainView.instance.ShowAll();
			}
		}
		else if (tok.number == 1f && MainView.instance != null)
		{
			MainView.instance.HideAll();
		}
		return true;
	}

	public bool Script_ShowOrHideNpcChat(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		NpcChatView npcChatView = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
		if (npcChatView == null)
		{
			return true;
		}
		if (tok.number == 0f)
		{
			npcChatView.ShowOrHideBlackMask(res: true);
		}
		else if (tok.number == 1f)
		{
			npcChatView.ShowOrHideBlackMask(res: false);
		}
		return true;
	}

	public bool Script_ShowOrHideNpcModel(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (tok.number == 0f)
		{
			WorldManager.Instance.m_HideNpc = false;
			PlayerController.Instance.ShowMesh();
		}
		else if (tok.number == 1f)
		{
			WorldManager.Instance.m_HideNpc = true;
			PlayerController.Instance.HideMesh();
		}
		return true;
	}

	public bool Script_CheckDay(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if ((float)WorldManager.Instance.m_PlayerEntity.m_GameTimeDay >= tok.number && (float)WorldManager.Instance.m_PlayerEntity.m_GameTimeDay <= tok2.number)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return false;
	}

	public bool Script_Addmeigeyueqingzhuangtai(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		WorldManager.Instance.m_PlayerEntity.m_meigeyueqingzhuangtai.Add(tok.str);
		return false;
	}

	public bool Script_IsHavemeigeyueqingzhuangtai(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_meigeyueqingzhuangtai.Contains(tok.str))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return false;
	}

	public bool Script_Addmeige10tianqingzhuangtai(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		WorldManager.Instance.m_PlayerEntity.m_meige10tianqingzhuangtai.Add(tok.str);
		return false;
	}

	public bool Script_IsHavemeige10tianqingzhuangtai(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_meige10tianqingzhuangtai.Contains(tok.str))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return false;
	}

	public bool Script_PlayerShiQu(AutomatScript component, CallFunc funcParams)
	{
		PlayerController.Instance.forceShiQuFromScript = true;
		return false;
	}

	public bool Script_CheckLiveCount(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (WorldManager.Instance.m_PlayerEntity.livingAddSkillUseTimes.ContainsKey(tok.numberInt) && WorldManager.Instance.m_PlayerEntity.livingAddSkillUseTimes[tok.numberInt] >= tok2.numberInt)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_CheckCondition(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (AnswerViewNew.IsMatchAnswerExtraConditions(tok.str, component.ModId))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_MoveToBack(AutomatScript component, CallFunc funcParams)
	{
		Vector3 position = PlayerController.Instance.Position;
		PlayerController.Instance.AutoFindWay(position + -PlayerController.Instance.transform.forward * 2f);
		return true;
	}

	public bool Script_IsFollowPlayer(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity is NpcEntity npcEntity && WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_Team != null && WorldManager.Instance.m_PlayerEntity.m_Team.IsFollowPlayer(npcEntity.guid))
		{
			component.PushNumber(1);
			return true;
		}
		if (component.entity is NpcEntity { m_Following: not false } npcEntity2 && npcEntity2.m_FollowNpcId == WorldManager.Instance.m_PlayerEntity.guid)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsNpcFollowPlayer(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		UnitEntity entity = WorldManager.Instance.GetEntity(tok.numberInt);
		if (entity is NpcEntity npcEntity && WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_Team != null && WorldManager.Instance.m_PlayerEntity.m_Team.IsFollowPlayer(npcEntity.guid))
		{
			component.PushNumber(1);
			return true;
		}
		if (entity is NpcEntity { m_Following: not false } npcEntity2 && npcEntity2.m_FollowNpcId == WorldManager.Instance.m_PlayerEntity.guid)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_IsHaveNpcFollowPlayer(AutomatScript component, CallFunc funcParams)
	{
		if (WorldManager.Instance.m_PlayerEntity.m_FollowNpcDir.Count > 0)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_NpcAddBuff(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		int num2 = (int)tok2.number;
		foreach (LocatableController dir in WorldManager.Instance.m_DirList)
		{
			if (dir is NpcController { m_NpcEntity: not null } npcController && npcController.m_NpcEntity.m_NpcPrototype != null && npcController.m_NpcEntity.m_NpcPrototype.id == num)
			{
				npcController.CastEffect(num2, null, 0L);
			}
		}
		return true;
	}

	public bool Script_NpcAddBuffStr(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		int num2 = int.Parse(tok2.str);
		foreach (LocatableController dir in WorldManager.Instance.m_DirList)
		{
			if (dir is NpcController { m_NpcEntity: not null } npcController && npcController.m_NpcEntity.m_NpcPrototype != null && npcController.m_NpcEntity.m_NpcPrototype.id == num)
			{
				npcController.CastEffect(num2, null, 0L);
			}
		}
		return true;
	}

	public bool Script_NpcAddShuanMingBuff(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		int num2 = (int)tok2.number;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit != null)
		{
			unit.CastEffect(num2, null, 0L);
			if (unit is NpcController npcController)
			{
				npcController.m_NpcEntity.AddShuanMingBuffId(num2);
			}
			else if (unit is PlayerController playerController)
			{
				playerController.m_PlayerEntity.AddShuanMingBuffId(num2);
			}
		}
		return true;
	}

	public bool Script_NpcHaveShuanMingBuff(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		UnitController unit = WorldManager.Instance.GetUnit(num);
		if (unit != null)
		{
			if (unit is NpcController npcController)
			{
				if (npcController.m_NpcEntity.HaveShuanMingBuffId())
				{
					component.PushNumber(1);
					return true;
				}
			}
			else if (unit is PlayerController playerController && playerController.m_PlayerEntity.HaveShuanMingBuffId())
			{
				component.PushNumber(1);
				return true;
			}
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_ClearSpawnPoint(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		RefreshManager.Instance.m_SpawnPointEntityDir.TryGetValue(num, out var _);
		return true;
	}

	public bool Script_ForceShowTips(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		BattleTipView.forceShowTips = (int)tok.number == 1;
		return true;
	}

	public bool Script_ActiveSpawnPoint(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok) || !funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int num = (int)tok.number;
		bool flag = (int)tok2.number == 1;
		if (RefreshManager.Instance.m_SpawnPointEntityDir.TryGetValue(num, out var value))
		{
			value.isActive = flag;
		}
		if (flag)
		{
			SpawnPointPrototype infoById = SpawnPointPrototype.GetInfoById(num);
			if (infoById != null && infoById.isActive == 0)
			{
				SpawnPointEntity spawnPointEntity = new SpawnPointEntity();
				spawnPointEntity.m_SpawnPointPrototype = infoById;
				spawnPointEntity.Init();
				spawnPointEntity.isActive = flag;
				spawnPointEntity.Refresh();
				RefreshManager.Instance.m_SpawnPointEntityDir.Add(num, spawnPointEntity);
			}
		}
		return true;
	}

	public bool Script_RefreshSpawnPoint(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		if (!RefreshManager.Instance.m_SpawnPointEntityDir.TryGetValue(num, out var value))
		{
			return true;
		}
		value.Refresh();
		return true;
	}

	public bool Script_ForceRefreshSpawnPointAllChild(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		if (!RefreshManager.Instance.m_SpawnPointEntityDir.TryGetValue(num, out var value))
		{
			return true;
		}
		value.Refresh();
		value.ForceCreatAllChild();
		return true;
	}

	public bool Script_CheckAllDeadRefreshSpawnPoint(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		if (!RefreshManager.Instance.m_SpawnPointEntityDir.TryGetValue(num, out var value))
		{
			return true;
		}
		bool flag = true;
		for (int i = 0; i < value.m_SpawnPointChildList.Count; i++)
		{
			if (WorldManager.Instance.GetEntity(value.m_SpawnPointChildList[i].guid) is NpcEntity npcEntity && !npcEntity.IsDead())
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_ShowWuXueBtn(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		WorldManager.Instance.m_PlayerEntity.m_ShowWuXueButton = tok.number == 1f;
		return true;
	}

	public bool Script_OpenBagYingDao(AutomatScript component, CallFunc funcParams)
	{
		LearnViewNew obj = MainUILayer.Instance.FindOrElsePushForm("LearnViewNew") as LearnViewNew;
		obj.OnClickBag();
		obj.m_RoleBag.StartBagYinDaoTip();
		return true;
	}

	public bool Script_OpenBagTianGongTuYinDaoTip(AutomatScript component, CallFunc funcParams)
	{
		LearnViewNew obj = MainUILayer.Instance.FindOrElsePushForm("LearnViewNew") as LearnViewNew;
		obj.OnClickBag();
		obj.m_RoleBag.StartBagTianGongTuYinDaoTip();
		return true;
	}

	public bool Script_CheckMijiTipUnShow(AutomatScript component, CallFunc funcParams)
	{
		if (CommonTipView.Instance.MiJiTipView.showing)
		{
			component.PushNumber(0);
		}
		else
		{
			component.PushNumber(1);
		}
		return true;
	}

	public bool Script_OpenGeZiYinDaoTip(AutomatScript component, CallFunc funcParams)
	{
		GeZiView geZiView = FormManager.Instance.GetForm(FormType.FORM_TYPE_GEZIVIEW) as GeZiView;
		if (geZiView != null)
		{
			geZiView.StartGeZiYingDaoTip();
		}
		return true;
	}

	public bool Script_DistanceToPlayer(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity is NpcEntity npcEntity)
		{
			if (npcEntity.m_UnitController != null)
			{
				component.PushNumber(Vector3.Distance(npcEntity.m_UnitController.Position, PlayerController.Instance.transform.position));
			}
			else
			{
				component.PushNumber(Vector3.Distance(npcEntity.savePos, PlayerController.Instance.transform.position));
			}
		}
		return true;
	}

	public bool Script_DistanceToDBPos(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity is NpcEntity npcEntity)
		{
			if (npcEntity.m_UnitController != null)
			{
				component.PushNumber(Vector3.Distance(npcEntity.m_UnitController.Position, new Vector3(npcEntity.m_NpcPrototype.x, npcEntity.m_NpcPrototype.y, npcEntity.m_NpcPrototype.z)));
			}
			else
			{
				component.PushNumber(Vector3.Distance(npcEntity.savePos, new Vector3(npcEntity.m_NpcPrototype.x, npcEntity.m_NpcPrototype.y, npcEntity.m_NpcPrototype.z)));
			}
		}
		return true;
	}

	public bool Script_ForceAcceptEntrust(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		int numberInt = tok.numberInt;
		int numberInt2 = tok2.numberInt;
		if (WorldManager.Instance.GetEntity(numberInt) is NpcEntity { m_EntrustManager: not null } npcEntity)
		{
			Singleton<EntrustGlobalManager>.Instance.ForceSetNpcWaitingAcceptEntrustId(numberInt, numberInt2);
			npcEntity.m_EntrustManager.OnNpcChatEntrust();
		}
		return true;
	}

	public bool Script_SetSceneLoadDistance(AutomatScript component, CallFunc funcParams)
	{
		WorldManager.Instance?.SetSceneLoadDistance();
		return false;
	}

	public bool Script_UnSetSceneLoadDistance(AutomatScript component, CallFunc funcParams)
	{
		WorldManager.Instance?.UnSetSceneLoadDistance();
		return false;
	}

	public bool Script_RefreshRankShouBang(AutomatScript component, CallFunc funcParams)
	{
		Singleton<XiaYunLuManager>.Instance.shoubangId++;
		return true;
	}

	public bool Script_UnLockXiaYunLu(AutomatScript component, CallFunc funcParams)
	{
		MainView.instance.UnLockXiaYunLu();
		return true;
	}

	public bool Script_CheckXiaYunLuRank(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = (int)tok.number;
		if (Singleton<XiaYunLuManager>.Instance.m_ForcePlayerRank >= num)
		{
			component.PushNumber(0);
		}
		else
		{
			component.PushNumber(1);
		}
		return true;
	}

	public bool Script_NaQiQiZiByObjName(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		GameObject gameObject = GameObject.Find(tok.str);
		if (gameObject != null)
		{
			gameObject.GetOrAddComponent<QiZi>().NaQi();
		}
		return false;
	}

	public bool Script_FangXiaQiZiByObjName(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		GameObject gameObject = GameObject.Find(tok.str);
		if (gameObject != null)
		{
			gameObject.GetOrAddComponent<QiZi>().FangXia();
		}
		return false;
	}

	public bool Script_IsQiZiDoingActionByObjName(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		GameObject gameObject = GameObject.Find(tok.str);
		if (gameObject != null)
		{
			if (gameObject.GetOrAddComponent<QiZi>().isDoingAction)
			{
				component.PushNumber(1);
			}
			else
			{
				component.PushNumber(0);
			}
		}
		return false;
	}

	public bool Script_IsPlayerNotHoldQiZi(AutomatScript component, CallFunc funcParams)
	{
		if (PlayerController.Instance.m_HoldQiZi == null)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return false;
	}

	public bool Script_IsGameObjectPositionInPosArea(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return true;
		}
		Vector3 a = Tools.StringToVector3(tok.str);
		float number = tok2.number;
		GameObject gameObject = GameObject.Find(tok3.str);
		if (Vector3.Distance(a, gameObject.transform.position) <= number)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return false;
	}

	public bool Script_NpcDeleteTalent(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (WorldManager.Instance.GetEntity(tok.numberInt) is NpcEntity npcEntity)
		{
			npcEntity.RemoveTalent(tok2.numberInt);
		}
		return false;
	}

	public bool Script_NpcAddTalent(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (WorldManager.Instance.GetEntity(tok.numberInt) is NpcEntity npcEntity)
		{
			npcEntity.AddTalent(tok2.numberInt);
		}
		return false;
	}

	public bool Script_IsNpcLearntTalent(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (WorldManager.Instance.GetEntity(tok.numberInt) is NpcEntity npcEntity)
		{
			if (npcEntity.GetNpcTalents() != null && npcEntity.GetNpcTalents().Contains(tok2.numberInt))
			{
				component.PushNumber(1);
			}
			else
			{
				component.PushNumber(0);
			}
		}
		return false;
	}

	public bool Script_NpcSetRemoveDis(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		if (WorldManager.Instance.GetEntity(tok.numberInt) is NpcEntity npcEntity)
		{
			int numberInt = tok2.numberInt;
			if (numberInt > 0)
			{
				npcEntity.m_RemoveDis = numberInt * numberInt;
			}
			else
			{
				npcEntity.m_RemoveDis = WorldManager.Instance.removedis;
			}
		}
		return false;
	}

	private bool Script_HidePlayerBuffSfx(AutomatScript component, CallFunc callfunc)
	{
		PlayerController.Instance.HideBuffSfx();
		return true;
	}

	private bool Script_HideNpcBuffSfx(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		WorldManager.Instance.GetUnit(tok.numberInt)?.HideBuffSfx();
		return true;
	}

	private bool Script_HideAllNpcBuffSfx(AutomatScript component, CallFunc funcParams)
	{
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			(item.Value as UnitController)?.HideBuffSfx();
		}
		return true;
	}

	private bool Script_StopBuKuaiZhuaBu(AutomatScript component, CallFunc funcParams)
	{
		if (WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_UnitController != null)
		{
			(WorldManager.Instance.m_PlayerEntity.m_UnitController as PlayerController).StopBuKuaiJiSha();
		}
		return true;
	}

	private bool Script_StopBuKuaiZhuaBuTouXiang(AutomatScript component, CallFunc funcParams)
	{
		if (WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_UnitController != null)
		{
			(WorldManager.Instance.m_PlayerEntity.m_UnitController as PlayerController).StopBuKuaiJiShaTouXiang();
		}
		return true;
	}

	private bool Script_StopBuKuaiZhuaBu_BianHongMing(AutomatScript component, CallFunc funcParams)
	{
		if (WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_UnitController != null)
		{
			(WorldManager.Instance.m_PlayerEntity.m_UnitController as PlayerController).StopBuKuaiJiSha_BianHongMing();
		}
		return true;
	}

	private bool Script_StartAutoSave(AutomatScript component, CallFunc funcParams)
	{
		if (WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_UnitController != null)
		{
			AppGame.Instance.StartCoroutine(WorldManager.Instance.m_PlayerEntity.m_Quest.StartAutoSave(force: true));
		}
		return true;
	}

	public bool Script_LoadSceneByPos(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		bool flag = (int)tok.number > 0;
		Vector3 pos = Vector3.zero;
		int extRange = 0;
		if (flag)
		{
			AutomatToken tok2 = AutomatToken.ZeroAutomatToken;
			AutomatToken tok3 = AutomatToken.ZeroAutomatToken;
			AutomatToken tok4 = AutomatToken.ZeroAutomatToken;
			AutomatToken tok5 = AutomatToken.ZeroAutomatToken;
			if (!funcParams.GetToken(1, ref tok2))
			{
				return false;
			}
			if (!funcParams.GetToken(2, ref tok3))
			{
				return false;
			}
			if (!funcParams.GetToken(3, ref tok4))
			{
				return false;
			}
			if (!funcParams.GetToken(4, ref tok5))
			{
				return false;
			}
			extRange = tok5.numberInt;
			pos = new Vector3(tok2.number, tok3.number, tok4.number);
		}
		MySceneManager.Instance.LoadSceneByPos(flag, pos, extRange);
		return true;
	}

	public bool Script_SetLoginVirtulCamera(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		LoadComplete.SetLoginVirtulCamera(tok.numberInt > 0);
		return true;
	}

	public bool Script_AchievedConditionGroup(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		ConditionPrototype infoById = ConditionPrototype.GetInfoById((int)tok.number);
		if (infoById == null)
		{
			return true;
		}
		infoById.OnAchieved();
		return true;
	}

	public bool Script_IsNullCondition(AutomatScript component, CallFunc funcParams)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		switch (component.ConditionProto.GetScriptParam(tok.str))
		{
		case null:
		case "":
		case "0":
			component.PushNumber(1);
			return true;
		default:
			component.PushNumber(0);
			return true;
		}
	}

	public bool Script_FieldEventReject(AutomatScript component, CallFunc funcParams)
	{
		Singleton<MapAreaEventManager>.Instance.RejectEvent(component.entity);
		return true;
	}

	public bool Script_FieldEventSetNpcsCanBeKill(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			Singleton<MapAreaEventManager>.Instance.FieldEventSetNpcsCanBeKill(component.entity, (int)tok.number);
		}
		else
		{
			Singleton<MapAreaEventManager>.Instance.FieldEventSetNpcsCanBeKill(component.entity);
		}
		return true;
	}

	public bool Script_FieldEventSetNpcsCanBeWin(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(0, ref tok))
		{
			Singleton<MapAreaEventManager>.Instance.FieldEventSetNpcsCanBeWin(component.entity, (int)tok.number);
		}
		else
		{
			Singleton<MapAreaEventManager>.Instance.FieldEventSetNpcsCanBeWin(component.entity);
		}
		return true;
	}

	public bool Script_FieldEventCheckGroupNpcBeWin(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			component.PushNumber(0);
			return true;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return true;
		}
		if (mapAreaEvent.FieldEventCheckGroupNpcBeWin((int)tok.number))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	private bool Script_SwapEventRandomNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(1, ref tok2))
		{
			_ = tok2.number;
		}
		Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity)?.SwapEventRandomNpc(tok.str);
		return true;
	}

	private bool Script_FieldEventSetScriptSwapNpcsCanBeKillOrWin(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity)?.FieldEventSetScriptSwapNpcsCanBeKillOrWin((int)tok.number, tok2.number == 1f);
		return true;
	}

	private bool Script_MarkScriptNeedSave(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity == null)
		{
			return false;
		}
		if (!component.entity.m_NeedSaveScript.ContainsKey((int)component.m_nScriptID))
		{
			component.entity.m_NeedSaveScript.Add((int)component.m_nScriptID, "");
		}
		return true;
	}

	private bool Script_MarkConditionScriptNeedSave(AutomatScript component, CallFunc funcParams)
	{
		if (!WorldManager.Instance.m_PlayerEntity.m_ConditionSavedScript.ContainsKey((int)component.m_nScriptID))
		{
			WorldManager.Instance.m_PlayerEntity.m_ConditionSavedScript.Add((int)component.m_nScriptID, "");
		}
		return true;
	}

	public bool Script_FieldEventNpcGroupAutoFindPath(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok5 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok6 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		bool token = funcParams.GetToken(4, ref tok5);
		bool token2 = funcParams.GetToken(5, ref tok6);
		int key = (int)tok6.number;
		Vector3 vector = new Vector3(tok2.number, tok3.number, tok4.number);
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			return false;
		}
		if (token2)
		{
			List<EntrustEventPointPrototype> list = EntrustEventPointPrototype.mTemplateListByType[key];
			Vector3 vector2 = Vector3.zero;
			foreach (EntrustEventPointPrototype item in list)
			{
				Vector3 vector3 = new Vector3(item.x, item.y, item.z) + vector;
				if (Vector3.Distance(vector3, WorldManager.Instance.m_PlayerEntity.m_Controller.Position) <= Vector3.Distance(vector2, WorldManager.Instance.m_PlayerEntity.m_Controller.Position))
				{
					vector2 = vector3;
				}
			}
			mapAreaEvent.GroupRandomNpcsFindWay((int)tok.number, vector2);
			return true;
		}
		if (token)
		{
			UnitController unit = WorldManager.Instance.GetUnit((int)tok5.number);
			if (unit == null)
			{
				return false;
			}
			vector = unit.Position + unit.transform.forward + vector;
			mapAreaEvent.GroupRandomNpcsFindWay((int)tok.number, vector);
			return true;
		}
		mapAreaEvent.GroupRandomNpcsFindWay((int)tok.number, vector);
		return true;
	}

	public bool Script_FieldEventNpcGroupSetPosToAnotherNpcGroupFront(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		int key = (int)tok.number;
		int key2 = (int)tok2.number;
		float number = tok3.number;
		bool flag = tok4.number == 1f;
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey(key))
		{
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey(key2))
		{
			return false;
		}
		int num = mapAreaEvent.m_RandomSwapPointNpcGuidsDic[key2].FirstOrDefault();
		if (!(WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity) || npcEntity.m_UnitController == null)
		{
			return false;
		}
		NpcController npcController = npcEntity.m_UnitController as NpcController;
		Vector3 pos = npcController.transform.position + npcController.transform.forward * number;
		pos = MoveComponent.GetPositionOnNavMesh(pos);
		foreach (int item in mapAreaEvent.m_RandomSwapPointNpcGuidsDic[key])
		{
			if (WorldManager.Instance.GetEntity(item) is NpcEntity npcEntity2 && !(npcEntity2.m_UnitController == null))
			{
				NpcController npcController2 = npcEntity2.m_UnitController as NpcController;
				npcController2.SetPosition(pos, findFhy: true, savePos: true);
				if (flag)
				{
					npcController2.LookAtTarget(npcController);
				}
			}
		}
		return true;
	}

	public bool Script_FieldEventNpcGroupAutoFindPathFinished(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		if (mapAreaEvent.GroupRandomNpcsFindWayFinished((int)tok.number))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_FieldEventNpcGroupStopFindPath(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			return false;
		}
		mapAreaEvent.GroupRandomNpcsStopFindWay((int)tok.number);
		return true;
	}

	public bool Script_FieldEventNpcGroupFaceToUnit(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (WorldManager.Instance.GetUnit((int)tok2.number) == null)
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		if (mapAreaEvent.GroupRandomNpcsFaceToUnit((int)tok.number, (int)tok2.number))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_FieldEventSetDialogNpcIdUseName(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		int num = mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number].FirstOrDefault();
		if (WorldManager.Instance.GetEntity(num) == null)
		{
			component.PushNumber(0);
			return false;
		}
		(MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView).SetNpcIdUseName(num, useNpcName: true);
		return true;
	}

	public bool Script_FieldEventSetDialogReplaceE(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(1, ref tok2))
		{
			if (!(WorldManager.Instance.GetEntity((int)tok2.number) is NpcEntity npcEntity))
			{
				component.PushNumber(0);
				return false;
			}
			(MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView).SetReplaceParamsE(npcEntity.guid);
			component.PushNumber(1);
			return true;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		int num = mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number].FirstOrDefault();
		if (WorldManager.Instance.GetEntity(num) == null)
		{
			component.PushNumber(0);
			return false;
		}
		(MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView).SetReplaceParamsE(num);
		component.PushNumber(1);
		return true;
	}

	public bool Script_FieldEventGetGroupNpcToPlayerDis(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		int num = mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number].FirstOrDefault();
		if (!(WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity) || npcEntity.m_UnitController == null)
		{
			component.PushNumber(0);
			return false;
		}
		Vector3 position = npcEntity.m_UnitController.Position;
		position.y = 0f;
		Vector3 position2 = PlayerController.Instance.Position;
		position2.y = 0f;
		component.PushNumber(Vector3.Distance(position, position2));
		return true;
	}

	public bool Script_FieldEventSetGroupNpcPos(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		mapAreaEvent.SetGroupNpcsPos((int)tok.number, tok2.str);
		return true;
	}

	public bool Script_FieldEventGroupNpcLoadComplete(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		if (mapAreaEvent.CheckGroupNpcLoadComplete((int)tok.number))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_FieldEventSetItemDesReplaceToGroupNpcPos(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		if (!Singleton<MapAreaEventManager>.Instance.m_MapAreaEvent_Item_Temp.ContainsKey(mapAreaEvent))
		{
			component.PushNumber(0);
			return false;
		}
		int num = mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number].FirstOrDefault();
		if (!(WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity))
		{
			component.PushNumber(0);
			return false;
		}
		if (npcEntity.m_UnitController != null)
		{
			Vector3 position = npcEntity.m_UnitController.Position;
			Singleton<MapAreaEventManager>.Instance.m_MapAreaEvent_Item_Temp[mapAreaEvent].m_DesReplaceKV[tok2.str] = $"{position.x:f0},{position.y:f0},{position.z:f0}";
		}
		else
		{
			Vector3 savePos = npcEntity.savePos;
			Singleton<MapAreaEventManager>.Instance.m_MapAreaEvent_Item_Temp[mapAreaEvent].m_DesReplaceKV[tok2.str] = $"{savePos.x:f0},{savePos.y:f0},{savePos.z:f0}";
		}
		component.PushNumber(1);
		return true;
	}

	public bool Script_FieldEventSetItemCorrelationToNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		if (!Singleton<MapAreaEventManager>.Instance.m_MapAreaEvent_Item_Temp.ContainsKey(mapAreaEvent))
		{
			component.PushNumber(0);
			return false;
		}
		foreach (int item in mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number])
		{
			if (!Singleton<MapAreaEventManager>.Instance.m_MapAreaEvent_Item_Temp[mapAreaEvent].m_Correlation_NpcIds.Contains(item))
			{
				Singleton<MapAreaEventManager>.Instance.m_MapAreaEvent_Item_Temp[mapAreaEvent].m_Correlation_NpcIds.Add(item);
			}
		}
		return true;
	}

	private bool Script_RemoveNpcCorrelationItems(AutomatScript component, CallFunc funcParams)
	{
		if (!(component.entity is NpcEntity { guid: var guid }))
		{
			component.PushNumber(0);
			return false;
		}
		List<Item> list = new List<Item>();
		foreach (Item item in WorldManager.Instance.m_PlayerEntity.m_itemStorage.m_ItemLocker.Where((Item e) => e != null))
		{
			if (item.m_Correlation_NpcIds.Contains(guid))
			{
				list.Add(item);
			}
		}
		foreach (Item item2 in list)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item2, 1);
		}
		component.PushNumber(1);
		return true;
	}

	private bool Script_FieldEventCheckHaveRandomHighOrLowPos(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		float rangeMin = float.Parse(tok.str.Split(",")[0]);
		float rangeMax = float.Parse(tok.str.Split(",")[1]);
		float minHigh = float.Parse(tok.str.Split(",")[2]);
		float maxHigh = float.Parse(tok.str.Split(",")[3]);
		if (mapAreaEvent.GetPlayerCantSeeHighOrLowPos(rangeMin, rangeMax, minHigh, maxHigh) != Vector3.zero)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_FieldEventSetCameraCinematicMove(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		UnitEntity unitEntity = null;
		if (mapAreaEvent.m_RandomSwapPointNpcGuidsDic.TryGetValue((int)tok.number, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				unitEntity = WorldManager.Instance.GetEntity(value[i]);
				if (unitEntity != null)
				{
					break;
				}
			}
		}
		if (unitEntity == null)
		{
			component.PushNumber(0);
			return false;
		}
		Vector3 vector = ((unitEntity.m_Controller != null) ? unitEntity.m_Controller.Position : unitEntity.savePos);
		Vector3 vector2 = vector - PlayerController.Instance.Position;
		vector2.y = 0f;
		vector2 = vector2.normalized;
		Vector3 eulerAngles = Quaternion.LookRotation(vector + Vector3.up * 2f - (vector + Vector3.up * 3f + vector2 * 4f)).eulerAngles;
		float newCamerafov = tok2.number;
		float lerpTime = tok3.number;
		if (CameraControllerNew.Instance == null)
		{
			return false;
		}
		CameraControllerNew.Instance.SetCameraCtrlType(CameraCtrlType.Camera_Anim);
		CameraControllerNew.Instance.SetCameraMove(vector + Vector3.up * 3f + vector2 * 4f, eulerAngles, newCamerafov, lerpTime);
		component.PushNumber(1);
		return true;
	}

	public bool Script_FieldEventCheckHaveAvailableEventPoint(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		float number = tok.number;
		int type = (int)tok2.number;
		bool flag = Singleton<MapAreaEventManager>.Instance.CheckHaveAvailableEventPoint(type, number);
		component.PushNumber(flag ? 1 : 0);
		return true;
	}

	public bool Script_FieldEventForceRefreshOneEvent(AutomatScript component, CallFunc funcParams)
	{
		Singleton<MapAreaEventManager>.Instance.ForceRefreshOneEvent();
		return true;
	}

	public bool Script_FieldEventSetGroupNpcPosToPoint(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		mapAreaEvent.SetGroupNpcsPosToRandomEventPoint((int)tok.number);
		component.PushNumber(0);
		return true;
	}

	public bool Script_FieldEventRandomOneEventPoint(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (mapAreaEvent.RandomOneEventPoint((int)tok.number, tok2.number))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_FieldEventSetEventPointUsed(AutomatScript component, CallFunc funcParams)
	{
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (mapAreaEvent.m_RandonEventPointId > 0 && !Singleton<MapAreaEventManager>.Instance.m_UsedEventPoints.Contains(mapAreaEvent.m_RandonEventPointId))
		{
			Singleton<MapAreaEventManager>.Instance.m_UsedEventPoints.Add(mapAreaEvent.m_RandonEventPointId);
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_FieldEventRemoveClosedUsedEventPoint(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (component.entity == null)
		{
			component.PushNumber(0);
			return false;
		}
		Vector3 pos = component.entity.savePos;
		if (component.entity.m_Controller != null)
		{
			pos = component.entity.m_Controller.Position;
		}
		if (Singleton<MapAreaEventManager>.Instance.RemoveClosedUsedEventPoint(pos, tok.number))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_FieldEventRemoveUsedEventPoint(AutomatScript component, CallFunc funcParams)
	{
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (mapAreaEvent.m_RandonEventPointId > 0)
		{
			Singleton<MapAreaEventManager>.Instance.RemoveUsedEventPoint(mapAreaEvent.m_RandonEventPointId);
		}
		component.PushNumber(1);
		return false;
	}

	public bool Script_FieldEventRandomGroupNpcRunScript(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		List<int> source = mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number];
		if (!(WorldManager.Instance.GetEntity(source.First()) is NpcEntity holder))
		{
			component.PushNumber(0);
			return false;
		}
		long id = tok2.Integer;
		DataMgr.ConditionMakeInt64(component.ModId, ref id, ClientScriptsDef.IsModReserve);
		AutomatScript automatScript = AutomatScriptManager.Instance.ExeScript(id, holder, AutomatScript.ScriptType.ST_SUB_SCRIPT);
		if (automatScript != null)
		{
			automatScript.m_pParentScript = component;
		}
		component.PushNumber(1);
		return true;
	}

	public bool Script_FieldEventRandomGroupNpcRemoveScript(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		List<int> source = mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number];
		if (!(WorldManager.Instance.GetEntity(source.First()) is NpcEntity entity))
		{
			component.PushNumber(0);
			return false;
		}
		AutomatScriptManager.Instance.RemoveScript((uint)tok2.number, entity);
		component.PushNumber(1);
		return true;
	}

	public bool Script_SelfIsInSightCombat(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity == null || component.entity.m_Controller == null)
		{
			component.PushNumber(0);
			return false;
		}
		if ((component.entity.m_Controller as UnitController).IsInSightCombat())
		{
			component.PushNumber(1);
			return false;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_IsInSightCombat(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unit = WorldManager.Instance.GetUnit(tok.numberInt);
		if (unit == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (unit.IsInSightCombat())
		{
			component.PushNumber(1);
			return false;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_XiaoDiFollowMe(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity == null || !(component.entity is NpcEntity) || component.entity.m_Controller == null)
		{
			component.PushNumber(0);
			return false;
		}
		Vector3 position = component.entity.m_Controller.Position;
		NpcEntity npcEntity = component.entity as NpcEntity;
		if (npcEntity.spawnPointChild == null || npcEntity.spawnPointChild.m_SpawnPointEntity_NOS == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (npcEntity.spawnPointChild.m_SpawnPointEntity_NOS.m_SpawnPointChildList.IndexOf(npcEntity.spawnPointChild) != 0)
		{
			component.PushNumber(0);
			return false;
		}
		List<SpawnPointChild> spawnPointChildList = npcEntity.spawnPointChild.m_SpawnPointEntity_NOS.m_SpawnPointChildList;
		for (int i = 1; i < spawnPointChildList.Count; i++)
		{
			SpawnPointChild spawnPointChild = spawnPointChildList[i];
			if (spawnPointChild.guid > 0 && WorldManager.Instance.GetEntity(spawnPointChild.guid) is NpcEntity npcEntity2 && !(npcEntity2.m_UnitController == null))
			{
				NpcController npcController = npcEntity2.m_UnitController as NpcController;
				if (!(npcController == null))
				{
					npcController.AutoFindWay(position, UnityEngine.Random.Range(1f, 3f), 2f, null, STATE_ID.ACTION_STATE_WALK);
				}
			}
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_FollowDaGe(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity == null || !(component.entity is NpcEntity) || component.entity.m_Controller == null)
		{
			component.PushNumber(0);
			return false;
		}
		_ = component.entity.m_Controller.Position;
		NpcEntity npcEntity = component.entity as NpcEntity;
		if (npcEntity.spawnPointChild == null || npcEntity.spawnPointChild.m_SpawnPointEntity_NOS == null)
		{
			component.PushNumber(0);
			return false;
		}
		NpcController npcController = npcEntity.m_UnitController as NpcController;
		if (npcController != null)
		{
			List<SpawnPointChild> spawnPointChildList = npcEntity.spawnPointChild.m_SpawnPointEntity_NOS.m_SpawnPointChildList;
			if (spawnPointChildList.Count > 0)
			{
				SpawnPointChild spawnPointChild = spawnPointChildList.Where(delegate(SpawnPointChild e)
				{
					NpcEntity npcEntity3 = WorldManager.Instance.GetEntity(e.guid) as NpcEntity;
					if (npcEntity3.m_UnitController != null && npcEntity3.m_UnitController is NpcController)
					{
						NpcController npcController3 = npcEntity3.m_UnitController as NpcController;
						if (npcController3.m_AutomatPatroScript != null && npcController3.m_AutomatPatroScript.m_nScriptID == 2493)
						{
							return true;
						}
					}
					return false;
				})?.FirstOrDefault();
				if (spawnPointChild == null || spawnPointChild.guid <= 0)
				{
					component.PushNumber(0);
					return false;
				}
				if (!(WorldManager.Instance.GetEntity(spawnPointChild.guid) is NpcEntity npcEntity2))
				{
					component.PushNumber(0);
					return false;
				}
				NpcController npcController2 = npcEntity2.m_UnitController as NpcController;
				if (npcController2 == null)
				{
					component.PushNumber(0);
					return false;
				}
				Vector3 des = npcController2.Position + new Vector3(UnityEngine.Random.Range(1f, 3f), 0f, UnityEngine.Random.Range(1f, 3f));
				npcController.AutoFindWay(des, 0.1f, 1f, null, STATE_ID.ACTION_STATE_WALK);
				component.PushNumber(1);
				return false;
			}
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_CheckKilledSpawnPointCount(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		PlayerEntity playerEntity = PlayerController.Instance.m_Entity as PlayerEntity;
		if (playerEntity.m_KilledSpwanPointNpcCount.ContainsKey((int)tok.number))
		{
			component.PushNumber(playerEntity.m_KilledSpwanPointNpcCount[(int)tok.number]);
			return true;
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_SetCurrentNpcScriptKeepRun(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		npcEntity.AddKeepRunScript(component.m_nScriptID);
		return true;
	}

	public bool Script_FieldEventSelfNpcRemoveCorrelateNpcGroup(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (component.entity == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		Singleton<MapAreaEventManager>.Instance.RemoveNpcCorrelateGroupNpcs(npcEntity.guid, (int)tok.number);
		return true;
	}

	public bool Script_FieldEventSelfNpcSetCorrelateNpcCanBeAttackOrWin(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (component.entity == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		Singleton<MapAreaEventManager>.Instance.SetCorrelateNpcCanBeAttackOrWin(npcEntity.guid, (int)tok.number, (int)tok2.number == 1);
		return true;
	}

	private bool Script_FieldEventSetGroupNpcPosToWoDianChildPos(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		if (component.entity == null)
		{
			component.PushNumber(0);
			return true;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok2.number))
		{
			component.PushNumber(0);
			return false;
		}
		bool flag = mapAreaEvent.FieldEventSetGroupNpcPosToWoDianChildPos((int)tok.number, (int)tok2.number, tok3.str);
		component.PushNumber(flag ? 1 : 0);
		return true;
	}

	public bool Script_FieldEventSelfNpcCheckCorrelateNpcGroupIsDead(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (component.entity == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		bool flag = Singleton<MapAreaEventManager>.Instance.CheckNpcCorrelateGroupNpcsIsDead(npcEntity.guid, (int)tok.number);
		component.PushNumber(flag ? 1 : 0);
		return true;
	}

	public bool Script_FieldEventCheckNpcGroupIsDead(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		bool flag = true;
		foreach (int item in mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number])
		{
			if (WorldManager.Instance.GetEntity(item) is NpcEntity npcEntity && !npcEntity.IsDead())
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_FieldEventRemoveNpcGroup(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		foreach (int item in mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number])
		{
			WorldManager.Instance.RemoveEntity(item);
		}
		component.PushNumber(1);
		return true;
	}

	public bool Script_FieldEventRandomOneItem(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		string str = tok.str;
		string str2 = tok2.str;
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		mapAreaEvent.FieldEventRandomOneItem(str, str2);
		return true;
	}

	public bool Script_FieldEventRandomOnePlayerExistItem(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string str = tok.str;
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (mapAreaEvent.FieldEventRandomOneNpcExistItem(str, 1))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_FieldEventRandomOneNpcExistItem(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		string str = tok.str;
		int groupId = (int)tok2.number;
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (mapAreaEvent.FieldEventRandomOneGroupNpcExistItem(str, groupId))
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_FieldEventSetDialogItemNameReplaceI(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string str = tok.str;
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_EventRandomItems.ContainsKey(str))
		{
			component.PushNumber(0);
			return false;
		}
		long replaceParamsI = mapAreaEvent.m_EventRandomItems[str];
		(MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView).SetReplaceParamsI(replaceParamsI);
		component.PushNumber(1);
		return true;
	}

	public bool Script_FieldEventSetDialogItemNameReplaceO(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		string str = tok.str;
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_EventRandomItems.ContainsKey(str))
		{
			component.PushNumber(0);
			return false;
		}
		long replaceParamsO = mapAreaEvent.m_EventRandomItems[str];
		(MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView).SetReplaceParamsO(replaceParamsO);
		component.PushNumber(1);
		return true;
	}

	public bool Script_FieldEventRandomItemAddToGroupNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		string str = tok.str;
		_ = tok2.number;
		bool flag = false;
		int num = 0;
		if (funcParams.GetToken(2, ref tok3))
		{
			flag = true;
			num = (int)tok3.number;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_EventRandomItems.ContainsKey(str))
		{
			component.PushNumber(0);
			return false;
		}
		long itemid = mapAreaEvent.m_EventRandomItems[str];
		if (flag)
		{
			if (WorldManager.Instance.GetEntity(num) is NpcEntity { m_itemStorage: not null } npcEntity)
			{
				npcEntity.m_itemStorage.CreateAndAddByItemId(itemid, 1);
			}
			component.PushNumber(1);
			return true;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		foreach (int item in mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number])
		{
			if (WorldManager.Instance.GetEntity(item) is NpcEntity { m_itemStorage: not null } npcEntity2)
			{
				npcEntity2.m_itemStorage.CreateAndAddByItemId(itemid, 1);
			}
		}
		component.PushNumber(1);
		return true;
	}

	public bool Script_FieldEventRandomItemRemoveToGroupNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		string str = tok.str;
		_ = tok2.number;
		bool flag = false;
		int num = 0;
		if (funcParams.GetToken(2, ref tok3))
		{
			flag = true;
			num = (int)tok3.number;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_EventRandomItems.ContainsKey(str))
		{
			component.PushNumber(0);
			return false;
		}
		long itemId = mapAreaEvent.m_EventRandomItems[str];
		if (flag)
		{
			if (WorldManager.Instance.GetEntity(num) is NpcEntity { m_itemStorage: not null } npcEntity)
			{
				npcEntity.m_itemStorage.RemoveItem(itemId, 1);
			}
			component.PushNumber(1);
			return true;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		foreach (int item in mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number])
		{
			if (WorldManager.Instance.GetEntity(item) is NpcEntity { m_itemStorage: not null } npcEntity2)
			{
				npcEntity2.m_itemStorage.RemoveItem(itemId, 1);
			}
		}
		component.PushNumber(1);
		return true;
	}

	public bool Script_FieldEventRandomItemMoneyAddToGroupNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		string str = tok.str;
		_ = tok2.number;
		bool flag = false;
		int num = 0;
		if (funcParams.GetToken(2, ref tok3))
		{
			flag = true;
			num = (int)tok3.number;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_EventRandomItems.ContainsKey(str))
		{
			component.PushNumber(0);
			return false;
		}
		long key = mapAreaEvent.m_EventRandomItems[str];
		ItemPrototype.mTemplateList.TryGetValue(key, out var value);
		if (value == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (flag)
		{
			if (WorldManager.Instance.GetEntity(num) is NpcEntity { m_AttriManager: not null } npcEntity)
			{
				npcEntity.m_AttriManager.ModAttriField(AttriType.Money, value.cost * 2);
			}
			component.PushNumber(1);
			return true;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		foreach (int item in mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number])
		{
			if (WorldManager.Instance.GetEntity(item) is NpcEntity { m_itemStorage: not null } npcEntity2)
			{
				npcEntity2.m_AttriManager.ModAttriField(AttriType.Money, value.cost * 2);
			}
		}
		component.PushNumber(1);
		return true;
	}

	public bool Script_FieldEventPlayerNavToGroupNpc(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		AutomatToken tok3 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(2, ref tok3))
		{
			return false;
		}
		AutomatToken tok4 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(3, ref tok4))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		List<int> source = mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number];
		if (!(WorldManager.Instance.GetEntity(source.First()) is NpcEntity npcEntity))
		{
			component.PushNumber(0);
			return false;
		}
		Vector3 pos = npcEntity.savePos;
		Vector3 vector = Vector3.zero;
		if (npcEntity.m_UnitController != null)
		{
			pos = npcEntity.m_UnitController.Position;
			vector = (PlayerController.Instance.transform.position - pos).normalized;
		}
		Vector3 des = pos + vector * tok2.number;
		PlayerController.Instance.AutoFindWay(des, 0.1f, tok3.number, delegate
		{
			PlayerController.Instance.FaceTarget(pos);
		}, (STATE_ID)Enum.Parse(typeof(STATE_ID), tok4.str));
		component.PushNumber(1);
		return true;
	}

	public bool Script_FieldEventPGroupNpcFaceToUnit(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		NpcEntity npcEntity = WorldManager.Instance.GetEntity((int)tok2.number) as NpcEntity;
		Vector3 vector = npcEntity.savePos;
		if (npcEntity.m_UnitController != null)
		{
			vector = npcEntity.m_UnitController.Position;
		}
		foreach (int item in mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number])
		{
			if (WorldManager.Instance.GetEntity(item) is NpcEntity npcEntity2 && npcEntity2.m_UnitController != null && npcEntity2.m_UnitController is NpcController)
			{
				NpcController npcController = npcEntity2.m_UnitController as NpcController;
				npcController.SetDirection(vector - npcController.Position, isImmi: true);
			}
		}
		return true;
	}

	private bool Script_FieldEventCheckHasFoe(AutomatScript component, CallFunc callfunc)
	{
		if (RelationShipManager.Instance.GetRelationShipByNpcId(WorldManager.Instance.m_PlayerEntity.guid, RELATION_TYPE.RT_ENEMY).Count > 0)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	private bool Script_FieldEventRandomOneFoeNpcToGroup(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		List<uint> relationShipByNpcId = RelationShipManager.Instance.GetRelationShipByNpcId(WorldManager.Instance.m_PlayerEntity.guid, RELATION_TYPE.RT_ENEMY);
		if (relationShipByNpcId.Count <= 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("Script_FieldEventRandomOneFoeNpcToGroup 玩家没有仇人");
			}
			component.PushNumber(0);
			return false;
		}
		uint num = relationShipByNpcId[UnityEngine.Random.Range(0, relationShipByNpcId.Count)];
		if (!(WorldManager.Instance.GetEntity((int)num) is NpcEntity))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("Script_FieldEventRandomOneFoeNpcToGroup npcId为{}的entity不存在", num);
			}
			component.PushNumber(0);
			return false;
		}
		mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number] = new List<int> { (int)num };
		return true;
	}

	private bool Script_FieldEventCheckHasFirend(AutomatScript component, CallFunc callfunc)
	{
		if (RelationShipManager.Instance.GetRelationShipByNpcId(WorldManager.Instance.m_PlayerEntity.guid, RELATION_TYPE.RT_FRIEND).Count > 0)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	private bool Script_FieldEventRandomOneFirendNpcToGroup(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		List<uint> relationShipByNpcId = RelationShipManager.Instance.GetRelationShipByNpcId(WorldManager.Instance.m_PlayerEntity.guid, RELATION_TYPE.RT_FRIEND);
		if (relationShipByNpcId.Count <= 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("Script_FieldEventRandomOneFoeNpcToGroup 玩家没有好友");
			}
			component.PushNumber(0);
			return false;
		}
		uint num = relationShipByNpcId[UnityEngine.Random.Range(0, relationShipByNpcId.Count)];
		if (!(WorldManager.Instance.GetEntity((int)num) is NpcEntity))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("Script_FieldEventRandomOneFoeNpcToGroup npcId为{}的entity不存在", num);
			}
			component.PushNumber(0);
			return false;
		}
		mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number] = new List<int> { (int)num };
		return true;
	}

	private bool Script_FieldEventSetGroupNpcToPlayerBack(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		foreach (int item in mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number])
		{
			if (WorldManager.Instance.GetEntity(item) is NpcEntity npcEntity)
			{
				mapAreaEvent.SetNpcEntityPosOnPlayerBackS(npcEntity);
			}
		}
		return true;
	}

	private bool Script_FieldEventSetGroupNpcJueDou(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		foreach (int item in mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number])
		{
			if (WorldManager.Instance.GetEntity(item) is NpcEntity npcEntity && npcEntity.m_UnitController is NpcController)
			{
				(npcEntity.m_UnitController as NpcController).EnterRevenge(hideBubble: true, revengeChangeHaoGan: false, playerForceRevenge: true);
			}
		}
		return true;
	}

	private bool Script_FieldEventSetGroupNpcPlayAnim(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(1, ref tok2))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		foreach (int item in mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number])
		{
			if (WorldManager.Instance.GetEntity(item) is NpcEntity npcEntity && npcEntity.m_UnitController is NpcController)
			{
				(npcEntity.m_UnitController as NpcController).m_AnimationComponent.BreakPrimAnm();
				(npcEntity.m_UnitController as NpcController).m_AnimationComponent.PlayAnim(tok2.str);
			}
		}
		return true;
	}

	private bool Script_FieldEventSetGroupNpcPlayAnimFnished(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(1, ref tok2))
		{
			return false;
		}
		MapAreaEvent mapAreaEvent = Singleton<MapAreaEventManager>.Instance.FindFirstEventByEntity(component.entity);
		if (mapAreaEvent == null)
		{
			component.PushNumber(0);
			return false;
		}
		if (!mapAreaEvent.m_RandomSwapPointNpcGuidsDic.ContainsKey((int)tok.number))
		{
			component.PushNumber(0);
			return false;
		}
		List<int> list = mapAreaEvent.m_RandomSwapPointNpcGuidsDic[(int)tok.number];
		bool flag = true;
		foreach (int item in list)
		{
			if (WorldManager.Instance.GetEntity(item) is NpcEntity npcEntity && npcEntity.m_UnitController is NpcController && !(npcEntity.m_UnitController as NpcController).m_AnimationComponent.IsSomeOneAnimFinish(tok2.str))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			component.PushNumber(1);
			return false;
		}
		component.PushNumber(0);
		return true;
	}

	private bool Script_ZDL_CheckCurrentMonthZhengDuoLeiDid(AutomatScript component, CallFunc callfunc)
	{
		if (component.entity == null)
		{
			component.PushNumber(0);
			return true;
		}
		if (Singleton<BuYeJingManager>.Instance.CheckCurrentMonthZhengDuoLeiDid())
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	private bool Script_ZDL_CheckIsCanDoZhengDuoLei(AutomatScript component, CallFunc callfunc)
	{
		if (component.entity == null)
		{
			component.PushNumber(0);
			return true;
		}
		if (Singleton<BuYeJingManager>.Instance.CheckIsCanDoZhengDuoLei())
		{
			component.PushNumber(1);
			return true;
		}
		component.PushNumber(0);
		return true;
	}

	private bool Script_ZDL_StartZhengDuoLei(AutomatScript component, CallFunc callfunc)
	{
		if (component.entity == null)
		{
			component.PushNumber(0);
			return true;
		}
		Singleton<BuYeJingManager>.Instance.StartZhengDuoLei();
		component.PushNumber(1);
		return true;
	}

	private bool Script_ZDL_FinishZhengDuoLei(AutomatScript component, CallFunc callfunc)
	{
		if (component.entity == null)
		{
			component.PushNumber(0);
			return true;
		}
		Singleton<BuYeJingManager>.Instance.FinishZhengDuoLei();
		component.PushNumber(1);
		return true;
	}

	private bool Script_ZDL_CreateLeiTaiNpc(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(1, ref tok2))
		{
			return false;
		}
		if (component.entity == null)
		{
			return true;
		}
		Singleton<BuYeJingManager>.Instance.CreateLeiTaiNpc((int)tok.number, (int)tok2.number);
		return true;
	}

	private bool Script_ZDL_SetLeiTaiNpcPos(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(1, ref tok2))
		{
			return false;
		}
		if (component.entity == null)
		{
			return true;
		}
		string[] array = tok2.str.Split(",");
		float x = float.Parse(array[0]);
		float y = float.Parse(array[1]);
		float z = float.Parse(array[2]);
		float angleY = 0f;
		if (array.Length >= 4)
		{
			angleY = float.Parse(array[3]);
		}
		Singleton<BuYeJingManager>.Instance.SetLeiTaiNpcPos((int)tok.number, new Vector3(x, y, z), angleY);
		return true;
	}

	private bool Script_ZDL_SetLeiTaiNpcCanBeAttack(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(1, ref tok2))
		{
			return false;
		}
		if (component.entity == null)
		{
			return true;
		}
		Singleton<BuYeJingManager>.Instance.SetLeiTaiNpcCanBeAttack((int)tok.number, tok2.number == 1f);
		return true;
	}

	private bool Script_ZDL_SetLeiTaiNpcCanNotBeAttack(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		if (component.entity == null)
		{
			return true;
		}
		Singleton<BuYeJingManager>.Instance.SetLeiTaiNpcCanNotBeAttack((int)tok.number);
		return true;
	}

	private bool Script_ZDL_CheckLeiTaiNpcIsDead(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		if (component.entity == null)
		{
			return true;
		}
		if (Singleton<BuYeJingManager>.Instance.CheckLeiTaiNpcIsDead((int)tok.number))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	private bool Script_ZDL_CheckLeiTaiPlayerIsDead(AutomatScript component, CallFunc callfunc)
	{
		if (Singleton<BuYeJingManager>.Instance.CheckLeiTaiPlayerIsDead())
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	private bool Script_ZDL_ZhengDuoLeiShengLiYiBa(AutomatScript component, CallFunc callfunc)
	{
		if (component.entity == null)
		{
			return true;
		}
		Singleton<BuYeJingManager>.Instance.ZhengDuoLeiShengLiYiBa();
		return true;
	}

	private bool Script_ZDL_GetZhengDuoLeiShengLiCiShu(AutomatScript component, CallFunc callfunc)
	{
		if (component.entity == null)
		{
			return true;
		}
		component.PushNumber(Singleton<BuYeJingManager>.Instance.m_ZhengDuoLeiShengLi);
		return true;
	}

	private bool Script_ZDL_CheckLeiTaiNpcIsLoadComplete(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		if (component.entity == null)
		{
			return true;
		}
		if (Singleton<BuYeJingManager>.Instance.CheckLeiTaiNpcIsLoadComplete((int)tok.number))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	private bool Script_ZDL_OpenLeiTaiPKView(AutomatScript component, CallFunc callfunc)
	{
		if (component.entity == null)
		{
			return true;
		}
		Singleton<BuYeJingManager>.Instance.OpenLeiTaiPKView(component);
		return true;
	}

	private bool Script_ZDL_CloseLeiTaiPKView(AutomatScript component, CallFunc callfunc)
	{
		if (FormManager.Instance.Find("LeiTaiPKView") != null)
		{
			(FormManager.Instance.Find("LeiTaiPKView") as LeiTaiPKView).OnClickClose();
		}
		return true;
	}

	private bool Script_ZDL_IsLeiTaiPKViewClosed(AutomatScript component, CallFunc callfunc)
	{
		if (component.entity == null)
		{
			return true;
		}
		if (FormManager.Instance.Find("LeiTaiPKView") == null)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	private bool Script_ZDL_IsLeiTaiPKContinue(AutomatScript component, CallFunc callfunc)
	{
		if (component.entity == null)
		{
			return true;
		}
		if (Singleton<BuYeJingManager>.Instance.m_PKViewContinue)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	private bool Script_ZDL_RemoveLeiTaiNpc(AutomatScript component, CallFunc callfunc)
	{
		if (component.entity == null)
		{
			return true;
		}
		Singleton<BuYeJingManager>.Instance.RemoveLeiTaiNpc();
		return true;
	}

	private bool Script_ZDL_OpenRewardSelectView(AutomatScript component, CallFunc callfunc)
	{
		if (component.entity == null)
		{
			return true;
		}
		Singleton<BuYeJingManager>.Instance.OpenLeiTaiRewardSelectView();
		return true;
	}

	private bool Script_ZDL_IsRewardSelectViewClose(AutomatScript component, CallFunc callfunc)
	{
		if (component.entity == null)
		{
			return true;
		}
		Form form = FormManager.Instance.GetForm(FormType.FORM_TYPE_QuestRewardSelectViewNew);
		if (form == null || form.IsClosed())
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	private bool Script_OpenJingYuZhuXuanZe(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		JingYuZhuXuanZeView jingYuZhuXuanZeView = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_JINGYUZHUXUANZE, "JingYuZhuXuanZeView") as JingYuZhuXuanZeView;
		if ((int)tok.number == 0)
		{
			jingYuZhuXuanZeView.ShowXuanWu(show: true);
		}
		else
		{
			jingYuZhuXuanZeView.ShowXuanRen(show: true);
		}
		return true;
	}

	private bool Script_IsJingYuZhuEventDoing(AutomatScript component, CallFunc callfunc)
	{
		if (Singleton<BuYeJingManager>.Instance.m_IsJingYuZhuEventRuning)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	private bool Script_CheckJingYuZhuXuanZeNpc(AutomatScript component, CallFunc callfunc)
	{
		List<long> allNpcWithPositivaOrNegative = RelationShipManager.Instance.GetAllNpcWithPositivaOrNegative(WorldManager.Instance.m_PlayerEntity.guid, positive: false);
		List<NpcEntity> list = new List<NpcEntity>();
		foreach (long item in allNpcWithPositivaOrNegative)
		{
			if (WorldManager.Instance.GetEntity(item) is NpcEntity npcEntity && npcEntity.IsRandomNpc())
			{
				list.Add(npcEntity);
			}
		}
		component.PushNumber((list.Count > 0) ? 1 : 0);
		return true;
	}

	private bool Script_OpenJueYingLouXuanZe(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		JingYuZhuXuanZeView jingYuZhuXuanZeView = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_JINGYUZHUXUANZE, "JingYuZhuXuanZeView") as JingYuZhuXuanZeView;
		if ((int)tok.number == 0)
		{
			jingYuZhuXuanZeView.ShowXuanWu(show: true);
		}
		else
		{
			jingYuZhuXuanZeView.ShowXuanRen(show: true, isJueYinLou: true);
		}
		return true;
	}

	private bool Script_AddJueYingLouShaShouGuYongCiShu(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		int numberInt = tok.numberInt;
		Dictionary<int, int> jueYingLouShaShouGuYongCiShu = Singleton<BuYeJingManager>.Instance.m_JueYingLouShaShouGuYongCiShu;
		if (!jueYingLouShaShouGuYongCiShu.ContainsKey(numberInt))
		{
			jueYingLouShaShouGuYongCiShu[numberInt] = 0;
		}
		jueYingLouShaShouGuYongCiShu[numberInt]++;
		return true;
	}

	private bool Script_LoadTimeline(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		MonoSingleton<TimelineManager>.Instance.LoadTimeLine(tok.str, blackScreen: true);
		Script_ShowSkipTLBtn(component, callfunc);
		return true;
	}

	private bool Script_ShowSkipTLBtn(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		string str = tok.str;
		switch (str)
		{
		case "Prefab/TL_01_3001_qianjinOP":
		case "Prefab/TL_01_4001_ShuShengOp":
		case "Prefab/TL_01_5000_LangZiOp_Pre":
		case "Prefab/TL_01_5001_LangZiOp_Main":
			AppGame.Instance.StartCoroutine(TimelineSkipIE(str));
			break;
		}
		return true;
	}

	private IEnumerator TimelineSkipIE(string timelinePath)
	{
		while (MySceneManager.Instance.IsLoading())
		{
			yield return null;
		}
		while (MonoSingleton<TimelineManager>.Instance.GetMyTimeLine(timelinePath) == null)
		{
			yield return null;
		}
		string path = "Timeline/Prefab/SkipTL";
		GameObject timelineObj = null;
		yield return ResourceManager.Instance.AsyncLoadAsset("Timeline/timeline", path, delegate(GameObject go)
		{
			timelineObj = go;
		});
		if (timelineObj == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("Resources {0} not exist", path);
			}
			yield break;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(timelineObj, MonoSingleton<TimelineManager>.Instance.m_TimeLineRoot.transform);
		gameObject.name = timelineObj.name;
		SkipTL component = gameObject.GetComponent<SkipTL>();
		if (component != null)
		{
			component.Show(MonoSingleton<TimelineManager>.Instance.GetMyTimeLine(timelinePath));
		}
	}

	private bool Script_LoadTimelineCondition(AutomatScript component, CallFunc callfunc)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		switch (component.ConditionProto.GetScriptParam(tok.str))
		{
		case null:
		case "":
		case "0":
			return true;
		default:
			MonoSingleton<TimelineManager>.Instance.LoadTimeLine(component.ConditionProto.GetScriptParam(tok.str), blackScreen: true);
			return true;
		}
	}

	private bool Script_IsTimelineFinishedCondition(AutomatScript component, CallFunc callfunc)
	{
		if (component.ConditionProto == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		string scriptParam = component.ConditionProto.GetScriptParam(tok.str);
		switch (scriptParam)
		{
		case null:
		case "":
		case "0":
			return true;
		default:
			if (MonoSingleton<TimelineManager>.Instance.IsTimelineFinished(scriptParam))
			{
				component.PushNumber(1);
			}
			else
			{
				component.PushNumber(0);
			}
			return true;
		}
	}

	private bool Script_IsTimelineFinished(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		if (MonoSingleton<TimelineManager>.Instance.IsTimelineFinished(tok.str))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	private bool Script_IsTimelineLoadFinished(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		if (MonoSingleton<TimelineManager>.Instance.IsTimeLineLoadFinished(tok.str))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	private bool Script_PauseTimeLine(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		MonoSingleton<TimelineManager>.Instance.PauseTimeLine(tok.str);
		return true;
	}

	private bool Script_ResumeTimeLine(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		MonoSingleton<TimelineManager>.Instance.ResumeTimeLine(tok.str);
		return true;
	}

	private bool Script_StopTimeLine(AutomatScript component, CallFunc callfunc)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!callfunc.GetToken(0, ref tok))
		{
			return false;
		}
		MonoSingleton<TimelineManager>.Instance.StopTimeline(tok.str);
		return true;
	}

	public bool Script_HasWayPointEventTargetNpcBubbleStarted(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		NpcController npcController = null;
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid))
		{
			WayPointEventEntity wayPointEventEntity = WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid];
			if (wayPointEventEntity != null)
			{
				npcController = WorldManager.Instance.GetNpc(wayPointEventEntity.scriptUseTargetNpcGuid);
			}
		}
		if (npcController != null)
		{
			int val = ((!Singleton<NpcBubbleChatRegulator>.Instance.BubbleView.HasRandomNpcTalkCompleted(npcController.guid)) ? 1 : 0);
			component.PushNumber(val);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_HasWayPointEventTargetNpcBubbleCompleted(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		NpcController npcController = null;
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid))
		{
			WayPointEventEntity wayPointEventEntity = WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid];
			if (wayPointEventEntity != null)
			{
				npcController = WorldManager.Instance.GetNpc(wayPointEventEntity.scriptUseTargetNpcGuid);
			}
		}
		if (npcController != null)
		{
			int val = (Singleton<NpcBubbleChatRegulator>.Instance.BubbleView.HasRandomNpcTalkCompleted(npcController.guid) ? 1 : 0);
			component.PushNumber(val);
		}
		else
		{
			component.PushNumber(1);
		}
		return true;
	}

	public bool Script_WayPointEventMoveToTargetNpc(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return true;
		}
		NpcEntity entity = component.entity as NpcEntity;
		if (entity == null)
		{
			return true;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(entity.guid))
		{
			WayPointEventEntity wayPointEventEntity = WayPointEventManager.Instance.m_WayPointEventEntityDir[entity.guid];
			if (wayPointEventEntity != null)
			{
				NpcController targetNpc = WorldManager.Instance.GetNpc(wayPointEventEntity.scriptUseTargetNpcGuid);
				if (targetNpc != null)
				{
					float num = 1f;
					Vector3 endPos = targetNpc.Position + targetNpc.transform.forward * num;
					List<Vector3> pathPiontPos = Singleton<FloydManager>.Instance.GetPathPiontPos(npcController.Position, endPos, endRandom: false);
					npcController.MoveAlongPoint(pathPiontPos, delegate
					{
						if (entity.m_Controller != null && targetNpc != null)
						{
							Vector3 position = targetNpc.transform.position;
							position.y = npcController.transform.position.y;
							npcController.transform.LookAt(position);
						}
					});
				}
			}
		}
		return true;
	}

	public bool Script_WayPointEventMoveToPlayer(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return true;
		}
		NpcEntity entity = component.entity as NpcEntity;
		if (entity == null)
		{
			return true;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(entity.guid) && WayPointEventManager.Instance.m_WayPointEventEntityDir[entity.guid] != null && PlayerController.Instance != null)
		{
			float num = UnityEngine.Random.Range(0.8f, 1.5f);
			Vector3 des = PlayerController.Instance.Position + (npcController.Position - PlayerController.Instance.Position).normalized * num;
			npcController.AutoFindWay(des, 0f, 0f, delegate
			{
				if (entity.m_Controller != null && PlayerController.Instance != null)
				{
					Vector3 position = PlayerController.Instance.Position;
					position.y = npcController.transform.position.y;
					npcController.transform.LookAt(position);
				}
			}, STATE_ID.ACTION_STATE_WALK);
		}
		return true;
	}

	public bool Script_WayPointEventPlayAnim(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid))
		{
			WayPointEventEntity wayPointEventEntity = WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid];
			if (wayPointEventEntity != null && Tools.IsStrAvailable(wayPointEventEntity.scriptUseAnim))
			{
				npcController.m_AnimationComponent.PlayAnim(wayPointEventEntity.scriptUseAnim);
			}
		}
		return true;
	}

	public bool Script_WayPointEventTargetNpcPlayAnim(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid))
		{
			WayPointEventEntity wayPointEventEntity = WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid];
			if (wayPointEventEntity != null && Tools.IsStrAvailable(wayPointEventEntity.scriptUseTargetNpcAnim))
			{
				NpcController npc = WorldManager.Instance.GetNpc(wayPointEventEntity.scriptUseTargetNpcGuid);
				if (npc != null)
				{
					npc.m_AnimationComponent.PlayAnim(wayPointEventEntity.scriptUseTargetNpcAnim);
				}
			}
		}
		return true;
	}

	public bool Script_WayPointEventTargetNpcPlayAnimIdle(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid))
		{
			WayPointEventEntity wayPointEventEntity = WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid];
			if (wayPointEventEntity != null && Tools.IsStrAvailable(wayPointEventEntity.scriptUseTargetNpcAnim))
			{
				NpcController npc = WorldManager.Instance.GetNpc(wayPointEventEntity.scriptUseTargetNpcGuid);
				if (npc != null)
				{
					npc.m_AnimationComponent.ClearPrimAnm();
					npc.m_AnimationComponent.ClearSecondAnm();
					npc.m_AnimationComponent.PlayAnim("idle");
				}
			}
		}
		return true;
	}

	public bool Script_WayPointEventPlayAnimRefresh(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid))
		{
			WayPointEventEntity wayPointEventEntity = WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid];
			if (wayPointEventEntity != null)
			{
				WayPointEvent infoById = WayPointEvent.GetInfoById(wayPointEventEntity.wayPointEventId);
				if (infoById != null)
				{
					wayPointEventEntity.SetWayPointNpcAnim(infoById);
					if (Tools.IsStrAvailable(wayPointEventEntity.scriptUseAnim))
					{
						npcController.m_AnimationComponent.PlayAnim(wayPointEventEntity.scriptUseAnim);
					}
				}
			}
		}
		return true;
	}

	public bool Script_WayPointEventTargetNpcPlayAnimRefresh(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid))
		{
			WayPointEventEntity wayPointEventEntity = WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid];
			if (wayPointEventEntity != null && WayPointEvent.GetInfoById(wayPointEventEntity.wayPointEventId) != null)
			{
				wayPointEventEntity.SetWayPointTargetNpcAnim(wayPointEventEntity.scriptUseTargetNpcGuid);
				if (Tools.IsStrAvailable(wayPointEventEntity.scriptUseTargetNpcAnim))
				{
					NpcController npc = WorldManager.Instance.GetNpc(wayPointEventEntity.scriptUseTargetNpcGuid);
					if (npc != null)
					{
						npc.m_AnimationComponent.PlayAnim(wayPointEventEntity.scriptUseTargetNpcAnim);
					}
				}
			}
		}
		return true;
	}

	public bool Script_WayPointEventPopBubbleDialogue(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int interactType = (int)tok.number;
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid))
		{
			WayPointEventEntity wayPointEventEntity = WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid];
			if (wayPointEventEntity != null)
			{
				Singleton<NpcBubbleChatRegulator>.Instance.AddRandomNpcBubbleDialogue(npcEntity.guid, wayPointEventEntity.scriptUsePopId, (RandomTalk.RANDOMTALKTYPE)interactType);
			}
		}
		return true;
	}

	public bool Script_WayPointEventAcceptWeiTuo(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid))
		{
			WayPointEventEntity wayPointEventEntity = WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid];
			if (wayPointEventEntity != null)
			{
				Singleton<EntrustGlobalManager>.Instance.ForceSetNpcWaitingAcceptEntrustId(npcEntity.guid, wayPointEventEntity.scriptUseTargetNpcGuid);
			}
		}
		return true;
	}

	public bool Script_WayPointEventNpcChatView(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid))
		{
			WayPointEventEntity wayPointEventEntity = WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid];
			if (wayPointEventEntity != null)
			{
				int scriptUseChatId = wayPointEventEntity.scriptUseChatId;
				Dialoguelist value = null;
				if (Dialoguelist.mTemplateList.TryGetValue(scriptUseChatId, out value))
				{
					if (value.chattype == 4)
					{
						UnitController unitController = component.entity.m_Controller as UnitController;
						if (unitController == null || !unitController.gameObject.activeSelf || !unitController.m_MeshComponent.IsLoadComplete())
						{
							return false;
						}
						if (FormManager.Instance.GetForm(FormType.FORM_TYPE_UNITICON2D) as UnitIcon2DView == null)
						{
							return false;
						}
					}
					else
					{
						NpcChatView npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
						if (component.entity != null && component.entity is NpcEntity)
						{
							npcChatView.SetNpcIdUseName(component.entity.guid, useNpcName: true);
						}
						npcChatView.ShowNpcTalk(scriptUseChatId, 0L);
						npcChatView.isstartanswer = true;
					}
					if (!WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(scriptUseChatId))
					{
						WorldManager.Instance.m_PlayerEntity.m_SocialManager.AddPlayerAutoTalk(scriptUseChatId);
					}
				}
				return true;
			}
		}
		return true;
	}

	public bool Script_WayPointEventNpcChatView1(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid))
		{
			WayPointEventEntity wayPointEventEntity = WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid];
			if (wayPointEventEntity != null)
			{
				int scriptUseChatId = wayPointEventEntity.scriptUseChatId1;
				Dialoguelist value = null;
				if (Dialoguelist.mTemplateList.TryGetValue(scriptUseChatId, out value))
				{
					if (value.chattype == 4)
					{
						UnitController unitController = component.entity.m_Controller as UnitController;
						if (unitController == null || !unitController.gameObject.activeSelf || !unitController.m_MeshComponent.IsLoadComplete())
						{
							return false;
						}
						if (FormManager.Instance.GetForm(FormType.FORM_TYPE_UNITICON2D) as UnitIcon2DView == null)
						{
							return false;
						}
					}
					else
					{
						NpcChatView npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
						if (component.entity != null && component.entity is NpcEntity)
						{
							npcChatView.SetNpcIdUseName(component.entity.guid, useNpcName: true);
						}
						npcChatView.ShowNpcTalk(scriptUseChatId, 0L);
						npcChatView.isstartanswer = true;
					}
					if (!WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(scriptUseChatId))
					{
						WorldManager.Instance.m_PlayerEntity.m_SocialManager.AddPlayerAutoTalk(scriptUseChatId);
					}
				}
				return true;
			}
		}
		return true;
	}

	public bool Script_WayPointEventNpcChatView2(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid))
		{
			WayPointEventEntity wayPointEventEntity = WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid];
			if (wayPointEventEntity != null)
			{
				int scriptUseChatId = wayPointEventEntity.scriptUseChatId2;
				Dialoguelist value = null;
				if (Dialoguelist.mTemplateList.TryGetValue(scriptUseChatId, out value))
				{
					if (value.chattype == 4)
					{
						UnitController unitController = component.entity.m_Controller as UnitController;
						if (unitController == null || !unitController.gameObject.activeSelf || !unitController.m_MeshComponent.IsLoadComplete())
						{
							return false;
						}
						if (FormManager.Instance.GetForm(FormType.FORM_TYPE_UNITICON2D) as UnitIcon2DView == null)
						{
							return false;
						}
					}
					else
					{
						NpcChatView npcChatView = MainUILayer.Instance.PushForm("NpcChatView") as NpcChatView;
						if (component.entity != null && component.entity is NpcEntity)
						{
							npcChatView.SetNpcIdUseName(component.entity.guid, useNpcName: true);
						}
						npcChatView.ShowNpcTalk(scriptUseChatId, 0L);
						npcChatView.isstartanswer = true;
					}
					if (!WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(scriptUseChatId))
					{
						WorldManager.Instance.m_PlayerEntity.m_SocialManager.AddPlayerAutoTalk(scriptUseChatId);
					}
				}
				return true;
			}
		}
		return true;
	}

	public bool Script_AddPlayerAutoTalk(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		int num = int.Parse(tok.str);
		if (!WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(num))
		{
			WorldManager.Instance.m_PlayerEntity.m_SocialManager.AddPlayerAutoTalk(num);
		}
		return true;
	}

	public bool Script_IsNpcHaveEntrust(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity))
		{
			return true;
		}
		if (Singleton<EntrustGlobalManager>.Instance.IsNpcHaveEntrust(npcController.guid))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsWayPointEventTypeMatch(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid))
		{
			WayPointEventEntity wayPointEventEntity = WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid];
			if (wayPointEventEntity != null)
			{
				WayPointEvent infoById = WayPointEvent.GetInfoById(wayPointEventEntity.wayPointEventId);
				if (infoById != null && infoById.type == (int)tok.number)
				{
					component.PushNumber(1);
					return true;
				}
			}
		}
		component.PushNumber(0);
		return true;
	}

	public bool Script_WayPointEventFaBuWeiTuo(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid) && WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid] != null)
		{
			npcEntity.m_EntrustManager.OnNpcChatEntrust();
		}
		return true;
	}

	public bool Script_WayPointEventQieCuo(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid) && WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid] != null)
		{
			PlayerController.Instance.EnterCompareState(WorldManager.Instance.GetUnit(npcEntity.guid) as NpcController);
		}
		return true;
	}

	public bool Script_IsWayPointEventNpcChatViewClose(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity))
		{
			return true;
		}
		if (FormManager.Instance.FindStack("NpcChatView") as NpcChatView != null)
		{
			component.PushNumber(0);
		}
		else
		{
			component.PushNumber(1);
		}
		return true;
	}

	public bool Script_IsWayPointEventForceRemove(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity))
		{
			return true;
		}
		if (WayPointEventManager.Instance.CanContinueWayPointEvent())
		{
			component.PushNumber(0);
		}
		else
		{
			component.PushNumber(1);
		}
		return true;
	}

	public bool Script_IsWayPointEventQuestAcceptViewClose(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity))
		{
			return true;
		}
		QuestAcceptView questAcceptView = FormManager.Instance.Find("QuestAcceptView") as QuestAcceptView;
		if (questAcceptView != null && !questAcceptView.IsClosed())
		{
			component.PushNumber(0);
		}
		else
		{
			component.PushNumber(1);
		}
		return true;
	}

	public bool Script_IsNpcQieCuoFinish(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		if (!npcEntity.m_CompareWithPlayer)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsNpcBiDouQingJiaoFinish(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity))
		{
			return true;
		}
		ArtistryView artistryView = FormManager.Instance.Find("ArtistryView") as ArtistryView;
		if (artistryView != null && !artistryView.IsClosed())
		{
			component.PushNumber(0);
		}
		else
		{
			component.PushNumber(1);
		}
		return true;
	}

	public bool Script_IsPlayerNpcHaoGanValue(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity))
		{
			return true;
		}
		long guid = component.entity.guid;
		int haoganValue = RelationShipManager.Instance.GetHaoganValue(PlayerController.Instance.guid, guid);
		component.PushNumber(haoganValue);
		return true;
	}

	public bool Script_IsPlayerHasNpcEntrust(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		if (Singleton<EntrustGlobalManager>.Instance.IsPlayerHasNpcEntrust(npcEntity.guid))
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_WayPointEventBiDou(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid) && WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid] != null)
		{
			Singleton<ArtistrySystem>.Instance.OpenArtistryCompare(ArtistryLearnType.Compare, Gift.GetNpcTendencyAttri(npcEntity.guid), npcEntity);
		}
		return true;
	}

	public bool Script_WayPointEventQingJiao(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid) && WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid] != null)
		{
			Singleton<ArtistrySystem>.Instance.OpenArtistryCompare(ArtistryLearnType.Consult, Gift.GetNpcTendencyAttri(npcEntity.guid), npcEntity);
		}
		return true;
	}

	public bool Script_WayPointEventRemove(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		WayPointEventManager.Instance.Remove(npcEntity.guid);
		return true;
	}

	public bool Script_WayPointEventIsAnimComplete(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController != null && component.entity is NpcEntity npcEntity && WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid))
		{
			WayPointEventEntity wayPointEventEntity = WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid];
			if (wayPointEventEntity == null)
			{
				component.PushNumber(1);
				return true;
			}
			string scriptUseAnim = wayPointEventEntity.scriptUseAnim;
			if (npcController.m_AnimationComponent.IsAnimName(scriptUseAnim) && npcController.m_AnimationComponent.IsFinishedCurAnim())
			{
				component.PushNumber(1);
				return true;
			}
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_WayPointEventTargetNpcIsAnimComplete(AutomatScript component, CallFunc funcParams)
	{
		if (component.entity.m_Controller as NpcController != null && component.entity is NpcEntity npcEntity && WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid))
		{
			WayPointEventEntity wayPointEventEntity = WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid];
			if (wayPointEventEntity == null)
			{
				component.PushNumber(1);
				return true;
			}
			NpcController npc = WorldManager.Instance.GetNpc(wayPointEventEntity.scriptUseTargetNpcGuid);
			if (npc != null)
			{
				string scriptUseTargetNpcAnim = wayPointEventEntity.scriptUseTargetNpcAnim;
				if (npc.m_AnimationComponent.IsAnimName(scriptUseTargetNpcAnim) && npc.m_AnimationComponent.IsFinishedCurAnim())
				{
					component.PushNumber(1);
					return true;
				}
			}
		}
		component.PushNumber(0);
		return false;
	}

	public bool Script_WayPointEventGiveMoney(AutomatScript component, CallFunc funcParams)
	{
		NpcController npcController = component.entity.m_Controller as NpcController;
		if (npcController == null)
		{
			return true;
		}
		if (!(component.entity is NpcEntity npcEntity))
		{
			return true;
		}
		if (WayPointEventManager.Instance.m_WayPointEventEntityDir.ContainsKey(npcEntity.guid) && WayPointEventManager.Instance.m_WayPointEventEntityDir[npcEntity.guid] != null && ActionItemManager.Instance != null)
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(ActionItemManager.Instance.itemId);
			int result = 0;
			if (itemPrototype != null)
			{
				int.TryParse(itemPrototype.miscvalue2, out result);
			}
			if ((float)UnityEngine.Random.Range(0, 10000) < (float)result + ActionItemManager.Instance.speed * 500f)
			{
				npcController.m_AnimationComponent.PlayAnim("shaoxiang");
				LootMgr.Instance.NpcLootItemsByBag(npcEntity.guid, 0L);
			}
		}
		return true;
	}

	public bool Script_NpcLootItem(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitEntity unitEntity = null;
		int num = (int)tok.number;
		if (!funcParams.GetToken(1, ref tok2))
		{
			UnitController unitController = component.entity.m_Controller as UnitController;
			if (unitController == null)
			{
				return false;
			}
			unitEntity = unitController.m_Entity;
		}
		else
		{
			int num2 = (int)tok2.number;
			unitEntity = WorldManager.Instance.GetEntity(num2);
		}
		if (!(unitEntity is NpcEntity))
		{
			return false;
		}
		LootMgr.Instance.NpcLootItemsByBag(unitEntity.guid, num);
		return true;
	}

	public bool Script_ForceShowNode(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		if (WorldManager.Instance.m_PlayerEntity != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.ForceShowNode((int)tok.number, (int)tok2.number);
		}
		return false;
	}

	private bool Script_OpenAnqiView(AutomatScript component, CallFunc funcParams)
	{
		MainUILayer.Instance.PushForm("AnqiResearchView");
		return true;
	}

	public bool Script_ZhuaBuGuiAn(AutomatScript component, CallFunc funcParams)
	{
		NpcEntity npcEntity = component.m_holder as NpcEntity;
		if (npcEntity == null)
		{
			return true;
		}
		XuanShangQuest quest = Singleton<XuanShangManager>.Instance.GetXuanShangQestByTargetNpc(npcEntity);
		if (quest == null)
		{
			return true;
		}
		(HintUILayer.Instance.PushForm("BlackScreenView") as BlackScreenView).ShowBlackScreen(LocalString.imprisoning);
		AppGame.Instance.WaitTimeDo(4f, delegate
		{
			BlackScreenView.Instance.OnClickClose();
			PlayerController.Instance.compareTarget = null;
			npcEntity.m_JailPos = npcEntity._savePos;
			if (Singleton<JailManager>.Instance.EnterJailByGroup(npcEntity.guid, Singleton<JailManager>.Instance.GetJailGroupIdByNpcId(quest.m_NpcId)))
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.guanjinnaofang);
			}
			else
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.noemptynaofang);
			}
			quest.m_IsCapture = true;
		});
		return true;
	}

	public bool Script_FangQiTaoYi(AutomatScript component, CallFunc funcParams)
	{
		if (!(component.m_holder is NpcEntity npcEntity))
		{
			return true;
		}
		XuanShangQuest quest = Singleton<XuanShangManager>.Instance.GetXuanShangQestByTargetNpc(npcEntity);
		if (quest == null)
		{
			return true;
		}
		AutomatToken token0 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref token0))
		{
			return false;
		}
		(HintUILayer.Instance.PushForm("BlackScreenView") as BlackScreenView).ShowBlackScreen(LocalString.runningout);
		AppGame.Instance.WaitTimeDo(4f, delegate
		{
			BlackScreenView.Instance.OnClickClose();
			PlayerController.Instance.compareTarget = null;
			quest.DoFail();
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, (int)token0.number);
		});
		return true;
	}

	public bool Script_MoveAlongBiaoPoint(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		UnitController unitController = (component.m_holder as NpcEntity).m_UnitController;
		if (unitController == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"{component.m_holder.guid}物体没有控制器，不能进行运镖寻路");
			}
			return false;
		}
		long closestPointIndex = WayPoint.GetClosestPointIndex(unitController.Position);
		if (closestPointIndex == -1)
		{
			closestPointIndex = WayPoint.GetClosestPointIndex(unitController.Position, 3);
		}
		if (closestPointIndex == -1)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"{component.m_holder.guid}物体附近没有可以寻找到的WayPoint，不能进行运镖寻路");
			}
			return false;
		}
		unitController.MoveAlongBiaoPoint(closestPointIndex, tok.number);
		return true;
	}

	public bool Script_CreateBiaoTeam(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (tok.numberInt != 1 && tok.numberInt != 2)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"{component.m_holder.guid}创建运镖劫镖队伍错误，创建队伍时的队伍类型只能为1或2");
			}
			return false;
		}
		Singleton<YunBiaoManager>.Instance.CreateBiaoTeam(component.m_holder.guid, tok.numberInt);
		return true;
	}

	public bool Script_IsBiaoTeamAlive(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		bool flag = Singleton<YunBiaoManager>.Instance.IsBiaoTeamAlive(component.m_holder.guid, tok.numberInt);
		component.PushNumber(flag ? 1 : 0);
		return true;
	}

	public bool Script_ClearBiaoTeam(AutomatScript component, CallFunc funcParams)
	{
		Singleton<YunBiaoManager>.Instance.ClearBiaoTeam(component.entity.guid);
		return true;
	}

	public bool Script_GetHolderToPlayerDistance(AutomatScript component, CallFunc funcParams)
	{
		float val = -1f;
		LocatableController controller = component.m_holder.m_Controller;
		if (controller == null || PlayerController.Instance == null)
		{
			component.PushNumber(val);
			return false;
		}
		val = Vector3.Distance(controller.Position, PlayerController.Instance.Position);
		component.PushNumber(val);
		return true;
	}

	public bool Script_IsBiaoTeamDuiZhi(AutomatScript component, CallFunc funcParams)
	{
		bool flag = Singleton<YunBiaoManager>.Instance.IsBiaoTeamDuiZhi(component.m_holder.guid);
		component.PushNumber(flag ? 1 : 0);
		return true;
	}

	public bool Script_IsChatToBiaoSelf(AutomatScript component, CallFunc funcParams)
	{
		bool flag = Singleton<YunBiaoManager>.Instance != null && Singleton<YunBiaoManager>.Instance.interactNpc == component.m_holder.guid;
		component.PushNumber(flag ? 1 : 0);
		return true;
	}

	public bool Script_SelectBiaoTeamBattleState(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		Singleton<YunBiaoManager>.Instance.PlayerInteract(component.m_holder.guid, tok.numberInt);
		return true;
	}

	public bool Script_IsBiaoTeamBattle(AutomatScript component, CallFunc funcParams)
	{
		bool flag = Singleton<YunBiaoManager>.Instance.IsBiaoTeamBattle(component.m_holder.guid);
		component.PushNumber(flag ? 1 : 0);
		return true;
	}

	public bool Script_IsBiaoTeamBattleOver(AutomatScript component, CallFunc funcParams)
	{
		bool flag = Singleton<YunBiaoManager>.Instance.IsBiaoTeamBattleOver(component.m_holder.guid);
		component.PushNumber(flag ? 1 : 0);
		return true;
	}

	public bool Script_IsPlayerInteractWithBiaoTeam(AutomatScript component, CallFunc funcParams)
	{
		bool flag = Singleton<YunBiaoManager>.Instance.IsPlayerInteractWithBiaoTeam(component.m_holder.guid);
		component.PushNumber(flag ? 1 : 0);
		return true;
	}

	public bool Script_GetPlayerBiaoTeam(AutomatScript component, CallFunc funcParams)
	{
		component.PushNumber(Singleton<YunBiaoManager>.Instance.GetPlayerBiaoTeam(component.m_holder.guid));
		return true;
	}

	public bool Script_GuidToClosestDaZuoPoint(AutomatScript component, CallFunc funcParams)
	{
		Singleton<XiangShi>.Instance?.GetClosestDaZuoPoint();
		return true;
	}

	public bool Script_ActiveQianXing(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.CanQianXing = tok.numberInt == 1;
		}
		return true;
	}

	public bool Script_SetNpcReactToQianXing(AutomatScript component, CallFunc funcParams)
	{
		if (Singleton<QianXingManager>.Instance == null)
		{
			return false;
		}
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		bool flag = tok2.numberInt == 1;
		string[] array = tok.str.Split("|");
		long num = 0L;
		UnitEntity unitEntity = null;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			num = long.Parse(array2[i]);
			unitEntity = WorldManager.Instance.GetEntity(num);
			if (unitEntity == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"潜行--添加的npcid{num}实体不存在");
				}
			}
			else if (unitEntity != WorldManager.Instance.m_PlayerEntity)
			{
				if (flag)
				{
					Singleton<QianXingManager>.Instance.AddAlertNpc(num);
				}
				else
				{
					Singleton<QianXingManager>.Instance.RemoveAlertNpc(num);
				}
			}
		}
		return true;
	}

	public bool Script_IsPlayerBeFound(AutomatScript component, CallFunc funcParams)
	{
		if (PlayerController.Instance == null)
		{
			component.PushNumber(0);
			return false;
		}
		component.PushNumber(PlayerController.Instance.BeFound ? 1 : 0);
		return true;
	}

	public bool Script_IsPlayerInQianXingState(AutomatScript component, CallFunc funcParams)
	{
		if (PlayerController.Instance == null)
		{
			component.PushNumber(0);
			return false;
		}
		component.PushNumber(PlayerController.Instance.IsQianXing ? 1 : 0);
		return true;
	}

	public bool Script_RelationShipAddMate(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		long guid = tok.numberInt;
		long npcid = tok2.numberInt;
		RelationShipManager.Instance.AddMate(guid, npcid);
		return true;
	}

	public bool Script_JingJieUp(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		long guid = tok.numberInt;
		int numberInt = tok2.numberInt;
		(WorldManager.Instance.GetEntity(guid) as NpcEntity).m_JingJieGraphMgr.ActiveByGangLevel(numberInt);
		return true;
	}

	public bool Script_SetShiZhuang(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		long shiZhuangByAutomat = tok.numberInt;
		WorldManager.Instance.m_PlayerEntity.SetShiZhuangByAutomat(shiZhuangByAutomat);
		return true;
	}

	public bool Script_Tutorial(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		TutorialView tutorialView = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_TUTORIAL, "TutorialView") as TutorialView;
		if (tutorialView != null)
		{
			tutorialView.ShowTutorial((int)tok.number);
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogError("TutorialView is null!  Expect: not null.");
		}
		return true;
	}

	public bool Script_QingLouDeploy(AutomatScript component, CallFunc funcParams)
	{
		Singleton<QingLouManager>.Instance.Deploy(component.entity.guid);
		return true;
	}

	public bool Script_CreateEntityByGM(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (funcParams.GetToken(1, ref tok2))
		{
			long id = tok.Integer;
			long id2 = tok.Integer;
			DataMgr.ConditionMakeInt64(component.ModId, ref id, NpcPrototype.IsModReserve);
			DataMgr.ConditionMakeInt64(component.ModId, ref id2, NpcPrototype.IsModReserve);
			for (long num = id; num < id2; num++)
			{
				WorldManager.Instance.CreateEntityByGM(num);
			}
		}
		else
		{
			long id3 = tok.Integer;
			DataMgr.ConditionMakeInt64(component.ModId, ref id3, NpcPrototype.IsModReserve);
			WorldManager.Instance.CreateEntityByGM(id3);
		}
		return true;
	}

	public bool Script_OpenQingLou(AutomatScript component, CallFunc funcParams)
	{
		MainUILayer.Instance.PushForm("QingLouView");
		return true;
	}

	public bool Script_OpenDaTi(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return true;
		}
		(MainUILayer.Instance.PushForm("PreachViewNew") as PreachViewNew).InitPreach((AttriType)tok.number, tok2.numberInt);
		return true;
	}

	public bool Script_IsDaTiComplete(AutomatScript component, CallFunc funcParams)
	{
		if (PreachViewNew.complete)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsDaTiAllRight(AutomatScript component, CallFunc funcParams)
	{
		if (PreachViewNew.success)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_IsCloseDaTi(AutomatScript component, CallFunc funcParams)
	{
		if (MainUILayer.Instance.IsTopmostFormByName("PreachViewNew"))
		{
			component.PushNumber(0);
		}
		else
		{
			component.PushNumber(1);
		}
		return true;
	}

	public bool Script_OpenStealView(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return true;
		}
		NpcEntity obj = component.entity as NpcEntity;
		Vector3 forward = obj.m_Controller.Position - PlayerController.Instance.transform.position;
		forward.y = 0f;
		obj.m_Controller.Rotation = Quaternion.LookRotation(forward);
		(MainUILayer.Instance.PushForm("StealView") as StealView).SetSpeed(tok.numberInt);
		return true;
	}

	public bool Script_CloseStealView(AutomatScript component, CallFunc funcParams)
	{
		StealView stealView = FormManager.Instance.Find("StealView") as StealView;
		if (stealView != null)
		{
			stealView.Close();
		}
		return true;
	}

	public bool Script_CheckStealSuccess(AutomatScript component, CallFunc funcParams)
	{
		if (StealView.Success)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		StealView.Success = false;
		return false;
	}

	public bool Script_CheckStealFail(AutomatScript component, CallFunc funcParams)
	{
		if (StealView.Fail)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		StealView.Fail = false;
		return false;
	}

	public bool Script_RemovePlayerMiJi(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		long itemId = long.Parse(tok.str);
		if (WorldManager.Instance.m_PlayerEntity != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.RemoveMiJi(itemId);
		}
		return true;
	}

	public bool Script_OpenScratchCardView(AutomatScript component, CallFunc funcParams)
	{
		MainUILayer.Instance.PushForm("ScratchCardView");
		return true;
	}

	public bool Script_CheckPlatform(AutomatScript component, CallFunc funcParams)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}

	public bool Script_CheckPCPlatform(AutomatScript component, CallFunc funcParams)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			component.PushNumber(0);
		}
		else
		{
			component.PushNumber(1);
		}
		return true;
	}

	public bool Script_AddTalentPoint(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		GameSaving.Instance.addTalentPoint += tok.Integer;
		GameSaving.Instance.addTalentPoint = Mathf.Clamp(GameSaving.Instance.addTalentPoint, 0, 2000);
		GameSaving.Instance.SaveLocalFile();
		return true;
	}

	public bool Script_PlayEpilogue(AutomatScript component, CallFunc funcParams)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		AutomatToken tok2 = new AutomatToken(AutomatToken.Token.INVALID);
		if (!funcParams.GetToken(0, ref tok))
		{
			return false;
		}
		if (!funcParams.GetToken(1, ref tok2))
		{
			return false;
		}
		EpilogueView epilogueView = MainUILayer.Instance.FindOrElsePushForm("EpilogueView") as EpilogueView;
		if (epilogueView == null)
		{
			return false;
		}
		epilogueView.Open(tok.Integer, tok2.number);
		return true;
	}

	public bool Script_IsPlayEpilogue(AutomatScript component, CallFunc funcParams)
	{
		EpilogueView epilogueView = FormManager.Instance.Find("EpilogueView") as EpilogueView;
		if (epilogueView != null && epilogueView.IsPlaying)
		{
			component.PushNumber(1);
		}
		else
		{
			component.PushNumber(0);
		}
		return true;
	}
}
