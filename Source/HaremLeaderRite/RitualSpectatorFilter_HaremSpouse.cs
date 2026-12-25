using System.Collections.Generic;
using RimWorld;
using Verse;

namespace HaremLeaderRite
{
	[DefOf]
	public static class HaremRiteDefOf
	{
		// Defined in the required base mod (DanZinagri.HaremLeaderMeme).
		public static MemeDef LeadersHarem;
		public static IssueDef HaremLeaderMeme_HaremScope;
		public static PreceptDef HaremLeaderMeme_HaremScope_FirstLeader;

		static HaremRiteDefOf()
		{
			DefOfHelper.EnsureInitializedInCtor(typeof(HaremRiteDefOf));
		}
	}

	// Extends VE Memes' adult filter: participants must also be a living spouse of a
	// harem leader (or the harem leader themselves). Only evaluated when the ritual
	// UI/lord assembles participants - never ticked.
	public class RitualSpectatorFilter_HaremSpouse : VanillaMemesExpanded.RitualSpectatorFilter_Adult
	{
		public override bool Allowed(Pawn p)
		{
			if (!base.Allowed(p))
			{
				return false;
			}
			if (IsHaremLeader(p))
			{
				return true;
			}
			List<Pawn> spouses = p.GetSpouses(includeDead: false);
			for (int i = 0; i < spouses.Count; i++)
			{
				if (IsHaremLeader(spouses[i]))
				{
					return true;
				}
			}
			return false;
		}

		private static bool IsHaremLeader(Pawn pawn)
		{
			if (pawn == null || pawn.Dead)
			{
				return false;
			}
			Ideo ideo = pawn.Ideo;
			if (ideo == null || !ideo.HasMeme(HaremRiteDefOf.LeadersHarem))
			{
				return false;
			}
			Precept_Role role = ideo.GetRole(pawn);
			if (role == null)
			{
				return false;
			}
			// Every harem privilege setting covers the first leader.
			if (role.def.leaderRole)
			{
				return true;
			}
			// The rite's leader slot takes any role tagged "Leader" (e.g. VE Memes' triumvirs). They count here
			// under every setting but first leader only. Other roles can't lead the rite, so they never count.
			List<string> tags = role.def.roleTags;
			return tags != null && tags.Contains("Leader") && !IsFirstLeaderOnly(ideo);
		}

		// Ideos saved before the harem privilege issue existed have no precept for it; the base mod treats that as first leader only.
		private static bool IsFirstLeaderOnly(Ideo ideo)
		{
			List<Precept> precepts = ideo.PreceptsListForReading;
			for (int i = 0; i < precepts.Count; i++)
			{
				if (precepts[i].def.issue == HaremRiteDefOf.HaremLeaderMeme_HaremScope)
				{
					return precepts[i].def == HaremRiteDefOf.HaremLeaderMeme_HaremScope_FirstLeader;
				}
			}
			return true;
		}
	}
}
