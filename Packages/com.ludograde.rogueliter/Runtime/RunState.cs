using System;
using System.Collections.Generic;

namespace LudoGrade.Rogueliter
{
    /// <summary>Where a run stands: the round, its target, the score so far and the currency to spend.</summary>
    public sealed class RunState
    {
        private readonly double[] _targets;

        public RunState(IReadOnlyList<double> targets, int startingCurrency = 0)
        {
            if (targets == null || targets.Count == 0)
                throw new ArgumentException("A run needs at least one round target.", nameof(targets));

            _targets = new double[targets.Count];
            for (int i = 0; i < targets.Count; i++)
                _targets[i] = targets[i];

            Currency = startingCurrency;
        }

        public int Round { get; private set; }
        public int RoundCount => _targets.Length;
        public double Target => _targets[Math.Min(Round, _targets.Length - 1)];
        public double RoundScore { get; private set; }
        public int Currency { get; private set; }
        public bool Won { get; private set; }
        public bool Lost { get; private set; }
        public bool Over => Won || Lost;
        public bool RoundCleared => RoundScore >= Target;

        public void AddScore(double points)
        {
            if (!Over && points > 0)
                RoundScore += points;
        }

        public void AddCurrency(int amount) => Currency = Math.Max(0, Currency + amount);

        public bool TrySpend(int amount)
        {
            if (amount < 0 || amount > Currency)
                return false;

            Currency -= amount;
            return true;
        }

        /// <summary>Ends the round: advances on a cleared target (or wins on the last), otherwise loses the run.</summary>
        public void EndRound()
        {
            if (Over)
                return;

            if (!RoundCleared)
            {
                Lost = true;
                return;
            }

            if (Round >= _targets.Length - 1)
            {
                Won = true;
                return;
            }

            Round++;
            RoundScore = 0;
        }
    }

    public static class TargetCurve
    {
        /// <summary>first, first x growth, first x growth^2, ... rounded to whole points.</summary>
        public static double[] Geometric(double first, double growth, int rounds)
        {
            double[] targets = new double[Math.Max(0, rounds)];
            double value = first;
            for (int i = 0; i < targets.Length; i++)
            {
                targets[i] = Math.Round(value);
                value *= growth;
            }

            return targets;
        }
    }
}
