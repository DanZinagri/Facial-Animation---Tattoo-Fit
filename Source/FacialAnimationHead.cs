using System;
using System.Collections.Generic;
using System.Reflection;
using FacialAnimation;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace FATattooFit;

// What Facial Animation draws for a pawn's head: whether it draws one at all, and which texture.
public static class FacialAnimationHead
{
	// Facial Animation's own "am I drawing this pawn" test (gender and xenotype settings, dessicated
	// corpses). It is internal, so it is bound once by name. It reads a flag Facial Animation sets
	// while the render tree is being built, which is before any node's GraphicFor or MeshSetFor runs.
	private static readonly Func<Pawn, bool> shouldDrawPawn = BindShouldDrawPawn();

	// Head texture path -> itself when the texture exists, null when it does not.
	private static readonly Dictionary<string, string> cache = new Dictionary<string, string>();

	public static bool Draws(Pawn pawn)
	{
		return shouldDrawPawn(pawn);
	}

	// The head Facial Animation draws is "<texPath>/<Male|Female|Unisex>/<shape>". "normal" is the
	// resting shape and the one every other shape falls back to, so it is used as the silhouette.
	public static bool TryGetTexturePath(Pawn pawn, out string path)
	{
		path = null;
		FacialAnimation.HeadTypeDef faceType =pawn.GetComp<HeadControllerComp>()?.FaceType;
		if (faceType == null)
		{
			return false;
		}
		string candidate = string.Format(GraphicHelper.GetTexPathPrefix(faceType, pawn.gender), "normal");
		if (!cache.TryGetValue(candidate, out path))
		{
			if (ContentFinder<Texture2D>.Get(candidate + "_south", reportFailure: false) != null)
			{
				path = candidate;
			}
			cache[candidate] = path;
		}
		return path != null;
	}

	private static Func<Pawn, bool> BindShouldDrawPawn()
	{
		MethodInfo method = AccessTools.Method("FacialAnimation.FAHelper:ShouldDrawPawn", new[] { typeof(Pawn) });
		if (method != null)
		{
			return AccessTools.MethodDelegate<Func<Pawn, bool>>(method);
		}
		Log.Warning("[Facial Animation - Tattoo Fit] FacialAnimation.FAHelper.ShouldDrawPawn not found; assuming every pawn with a Facial Animation head is drawn by it.");
		return pawn => pawn.GetComp<HeadControllerComp>() != null;
	}
}
