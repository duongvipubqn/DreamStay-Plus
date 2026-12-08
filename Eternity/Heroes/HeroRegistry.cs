using System;
using System.Collections.Generic;
using DreamStay.Eternity.Models.Combat;
using DreamStay.Eternity.Models.Grid;

namespace DreamStay.Eternity.Heroes
{
    public static class HeroRegistry
    {
        private static readonly Dictionary<string, IHeroHandler> Handlers =
            new Dictionary<string, IHeroHandler>(StringComparer.OrdinalIgnoreCase);

        public static void RegisterHandler(IHeroHandler handler)
        {
            if (handler == null || string.IsNullOrWhiteSpace(handler.HeroCode)) return;
            Handlers[handler.HeroCode] = handler;
        }

        public static IHeroHandler GetHandler(string heroCode)
        {
            if (string.IsNullOrWhiteSpace(heroCode)) return null;
            Handlers.TryGetValue(heroCode, out var handler);
            return handler;
        }

        public static SkillExecutionResult ExecuteSkill(
            SkillActionRequest request,
            CombatantState caster,
            List<CombatantState> allCombatants,
            Dictionary<HexCoordinates, TerrainTile> mapTiles)
        {
            var handler = GetHandler(caster?.CharacterCode);
            if (handler != null)
            {
                return handler.HandleSkillAction(request, caster, allCombatants, mapTiles);
            }

            return new SkillExecutionResult
            {
                Success = false,
                Handled = false,
                LogMessage = "No custom handler registered for hero"
            };
        }
    }
}
