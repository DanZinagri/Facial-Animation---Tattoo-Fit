using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace FATattooFit;

// A face tattoo is clipped with the vanilla head texture as its mask. Facial Animation draws its
// own head instead of that one, so the tattoo is cut to an outline that is not on screen. This
// swaps the mask for the head texture Facial Animation is drawing.
// GraphicFor only runs when the pawn's render tree is rebuilt, never per frame.
[HarmonyPatch(typeof(TattooDef), nameof(TattooDef.GraphicFor))]
public static class TattooDef_GraphicFor_Patch
{
	public static void Postfix(TattooDef __instance, Pawn pawn, Color color, ref Graphic __result)
	{
		if (__result == null || __instance.tattooType != TattooType.Face || !FacialAnimationHead.Draws(pawn))
		{
			return;
		}
		// Only act when vanilla's mask is still in place, so a graphic another patch has already
		// rebuilt with its own mask is left alone.
		string basePath = pawn.story?.headType?.graphicPath;
		if (basePath == null || __result.maskPath != basePath)
		{
			return;
		}
		if (FacialAnimationHead.TryGetTexturePath(pawn, out string headPath))
		{
			__result = GraphicDatabase.Get<Graphic_Multi>(__instance.texPath, __result.Shader, Vector2.one, color, Color.white, null, headPath);
		}
	}
}
