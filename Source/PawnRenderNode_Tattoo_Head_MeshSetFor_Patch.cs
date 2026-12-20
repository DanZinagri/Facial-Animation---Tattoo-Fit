using FacialAnimation;
using HarmonyLib;
using Verse;

namespace FATattooFit;

// Draws the face tattoo on the same quad as the Facial Animation head, so the head texture used
// as its mask lines up with the head on screen.
//
// The tattoo node uses the hair mesh set, which Facial Animation already swaps for its head mesh
// while its "ignore hair mesh params" setting is on (the default). This covers the setting being
// off, where the tattoo would otherwise keep the vanilla hair mesh. MeshSetFor only runs when the
// pawn's render tree is rebuilt, never per frame.
[HarmonyPatch(typeof(PawnRenderNode_Tattoo_Head), nameof(PawnRenderNode_Tattoo_Head.MeshSetFor))]
public static class PawnRenderNode_Tattoo_Head_MeshSetFor_Patch
{
	public static void Postfix(Pawn pawn, ref GraphicMeshSet __result)
	{
		if (__result == null || !FacialAnimationHead.Draws(pawn))
		{
			return;
		}
		__result = MeshPool.GetMeshSetForSize(GraphicHelper.GetHeadMeshSet(pawn));
	}
}
