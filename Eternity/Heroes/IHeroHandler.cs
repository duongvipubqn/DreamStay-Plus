using System.Collections.Generic;
using DreamStay.Eternity.Models.Combat;
using DreamStay.Eternity.Models.Grid;

namespace DreamStay.Eternity.Heroes
{
    public interface IHeroHandler
    {
        string HeroCode { get; }

        void InitializeState(CombatantState self);

        void OnTurnStart(CombatantState self, List<CombatantState> allCombatants);

        void OnTurnEnd(CombatantState self, List<CombatantState> allCombatants);

        SkillExecutionResult HandleSkillAction(
            SkillActionRequest request,
            CombatantState caster,
            List<CombatantState> allCombatants,
            Dictionary<HexCoordinates, TerrainTile> mapTiles);
    }
}
