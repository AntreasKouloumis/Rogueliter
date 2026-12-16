using System.Collections.Generic;

namespace LudoGrade.Rogueliter
{
    /// <summary>Per-modifier numbers from many runs.</summary>
    public sealed class ModifierStat
    {
        public string Id = string.Empty;
        public int Offered;
        public int Picked;
        public int InWinningBuilds;
        public int InLosingBuilds;

        public double PickRate => Offered > 0 ? (double)Picked / Offered : 0.0;
        public double WinRateWhenPicked => InWinningBuilds + InLosingBuilds > 0 ? (double)InWinningBuilds / (InWinningBuilds + InLosingBuilds) : 0.0;
    }

    /// <summary>
    /// Collects run results to find dominant and dead modifiers, after Mega Crit's pick-rate and win-rate checks for
    /// Slay the Spire.
    /// </summary>
    public sealed class BuildStats
    {
        private readonly Dictionary<string, ModifierStat> _stats = new();

        public int Runs { get; private set; }
        public int Wins { get; private set; }

        public void RecordOffer(string id, bool picked)
        {
            ModifierStat stat = Get(id);
            stat.Offered++;
            if (picked)
                stat.Picked++;
        }

        public void RecordRun(IEnumerable<string> finalBuild, bool won)
        {
            Runs++;
            if (won)
                Wins++;

            HashSet<string> seen = new();
            foreach (string id in finalBuild)
            {
                if (!seen.Add(id))
                    continue;

                ModifierStat stat = Get(id);
                if (won)
                    stat.InWinningBuilds++;
                else
                    stat.InLosingBuilds++;
            }
        }

        /// <summary>Share of winning builds that contain this modifier.</summary>
        public double ShareOfWins(string id) => Wins > 0 && _stats.TryGetValue(id, out ModifierStat stat) ? (double)stat.InWinningBuilds / Wins : 0.0;

        /// <summary>Modifiers in more than this share of winning builds (default 60%).</summary>
        public List<string> Dominant(double share = 0.6)
        {
            List<string> ids = new();
            foreach (ModifierStat stat in _stats.Values)
                if (ShareOfWins(stat.Id) > share)
                    ids.Add(stat.Id);

            ids.Sort(string.CompareOrdinal);
            return ids;
        }

        /// <summary>Modifiers picked less often than this when offered, with at least minOffers offers.</summary>
        public List<string> Dead(double maxPickRate = 0.1, int minOffers = 20)
        {
            List<string> ids = new();
            foreach (ModifierStat stat in _stats.Values)
                if (stat.Offered >= minOffers && stat.PickRate < maxPickRate)
                    ids.Add(stat.Id);

            ids.Sort(string.CompareOrdinal);
            return ids;
        }

        public IReadOnlyCollection<ModifierStat> All => _stats.Values;

        private ModifierStat Get(string id)
        {
            if (!_stats.TryGetValue(id, out ModifierStat stat))
            {
                stat = new ModifierStat { Id = id };
                _stats.Add(id, stat);
            }

            return stat;
        }
    }
}
