using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using DreamStay.Eternity.Heroes;
using DreamStay.Eternity.Models.Stats;
using DreamStay.Eternity.Services;
using DreamStay.Eternity.Services.Turn;

namespace DreamStay
{
    public partial class EternityPage : Page
    {
        private const string MatchSessionKey = "EternityMatch";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        private static EternityMatchState GetOrCreateMatch()
        {
            var session = HttpContext.Current.Session;
            var match = session[MatchSessionKey] as EternityMatchState;
            if (match == null)
            {
                match = EternityArenaService.CreateNewMatch("hero-vergo", "sanctum");
                session[MatchSessionKey] = match;
            }
            return match;
        }

        private static object BuildClientPayload(EternityMatchState match, string feedback = null)
        {
            var player = match.Combatants.FirstOrDefault(c => c.Side == "Ally");
            var skills = player != null
                ? EternityArenaService.GetSkillsForHero(player.CharacterCode, player.Stats.RAN)
                : new List<SkillMetadata>();

            var actionOrder = match.Combatants
                .Where(c => c.CurrentHP > 0)
                .Select(c => new
                {
                    unitId = c.UnitId,
                    name = c.Name,
                    avatar = c.Avatar,
                    side = c.Side,
                    actionValue = TurnManager.CalculateActionValue(c.Stats.SPD)
                })
                .OrderBy(x => x.actionValue)
                .ToList();

            return new
            {
                heroes = EternityArenaService.GetHeroPresets(),
                match,
                skills,
                reachable = EternityArenaService.GetReachableForPlayer(match),
                actionOrder,
                feedback
            };
        }

        [WebMethod(EnableSession = true)]
        public static object InitOrGetState()
        {
            var match = GetOrCreateMatch();
            return BuildClientPayload(match);
        }

        [WebMethod(EnableSession = true)]
        public static object StartNewMatch(string heroCode, string mapId, CoreStats customCore, BootSpec boots)
        {
            var match = EternityArenaService.CreateNewMatch(heroCode, mapId, customCore, boots);
            HttpContext.Current.Session[MatchSessionKey] = match;
            return BuildClientPayload(match, "Đã khởi tạo ván đấu mới!");
        }

        [WebMethod(EnableSession = true)]
        public static object MovePlayer(int q, int r)
        {
            var match = GetOrCreateMatch();
            var res = EternityArenaService.MovePlayer(match, q, r);
            return new { state = BuildClientPayload(match), action = res };
        }

        [WebMethod(EnableSession = true)]
        public static object CastSkill(string skillCode, int q, int r)
        {
            var match = GetOrCreateMatch();
            var res = EternityArenaService.CastPlayerSkill(match, skillCode, q, r);
            return new { state = BuildClientPayload(match), action = res };
        }

        [WebMethod(EnableSession = true)]
        public static object PreviewDamage(string skillCode, int q, int r)
        {
            var match = GetOrCreateMatch();
            return EternityArenaService.PreviewDamage(match, skillCode, q, r);
        }

        [WebMethod(EnableSession = true)]
        public static object EndTurn()
        {
            var match = GetOrCreateMatch();
            EternityArenaService.EndPlayerTurn(match);
            return BuildClientPayload(match);
        }

        [WebMethod(EnableSession = true)]
        public static object PreviewBuildStats(string heroCode, CoreStats customCore, BootSpec boots)
        {
            return EternityArenaService.BuildEffectiveStats(heroCode, customCore, boots);
        }
    }
}
