public enum PatchState
{
	PatchStateNone,
	PatchStateInit,
	PatchStateCheckPatchInfo,
	PatchStateLoadPatchList,
	PatchStateCheckLocalDownloadFile,
	PatchStateDownloadFileList,
	PatchStateApplyPatch,
	PatchStateClean,
	PatchStateFinish,
	PatchStateDone,
	PatchStateError
}
