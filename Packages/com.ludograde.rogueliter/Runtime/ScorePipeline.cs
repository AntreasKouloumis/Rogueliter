using System;
using System.Collections.Generic;

namespace LudoGrade.Rogueliter
{
    /// <summary>The fixed order every scoring event resolves in.</summary>
    public enum ScoreStage
    {
        Base = 0,
        Add = 1,
        Multiply = 2,
    }

    /// <summary>One instance of the source game's core action, ready to score.</summary>
    public readonly struct ScoringEvent
    {
        public readonly string Kind;
        public readonly double BaseValue;

        public ScoringEvent(string kind, double baseValue)
        {
            Kind = kind ?? string.Empty;
            BaseValue = baseValue;
        }
    }

    /// <summary>The running values while an event resolves. Score = (Base + Add) x Multiplier.</summary>
    public sealed class ScoreContext
    {
        public ScoringEvent Event { get; internal set; }
        public double Base;
        public double Add;
        public double Multiplier = 1.0;

        public double Total => (Base + Add) * Multiplier;
    }

    /// <summary>Anything that changes scoring: a modifier, an upgrade, a boss rule.</summary>
    public interface IScoreModifier
    {
        string Id { get; }
        ScoreStage Stage { get; }
        IReadOnlyList<string> Tags { get; }

        /// <summary>Changes the context for its own stage. Called once per event, in slot order within the stage.</summary>
        void Apply(ScoreContext context);
    }

    /// <summary>
    /// Resolves scoring events through base, add and multiply stages in that fixed order, and raises an event after each
    /// stage so feedback (JuicePack) can show the score building up.
    /// </summary>
    public sealed class ScorePipeline
    {
        private readonly ScoreContext _context = new();

        /// <summary>Raised after each stage resolves, with the context as it stands.</summary>
        public event Action<ScoreStage, ScoreContext> StageResolved;

        /// <summary>Raised once per event with the final score.</summary>
        public event Action<ScoringEvent, double> Scored;

        public double Score(ScoringEvent scoringEvent, IReadOnlyList<IScoreModifier> modifiers)
        {
            _context.Event = scoringEvent;
            _context.Base = scoringEvent.BaseValue;
            _context.Add = 0.0;
            _context.Multiplier = 1.0;

            RunStage(ScoreStage.Base, modifiers);
            RunStage(ScoreStage.Add, modifiers);
            RunStage(ScoreStage.Multiply, modifiers);

            double total = _context.Total;
            if (double.IsNaN(total) || double.IsInfinity(total))
                total = double.MaxValue;

            Scored?.Invoke(scoringEvent, total);
            return total;
        }

        private void RunStage(ScoreStage stage, IReadOnlyList<IScoreModifier> modifiers)
        {
            if (modifiers != null)
            {
                foreach (IScoreModifier modifier in modifiers)
                    if (modifier != null && modifier.Stage == stage)
                        modifier.Apply(_context);
            }

            StageResolved?.Invoke(stage, _context);
        }
    }
}
