using System.Collections.Generic;
using NUnit.Framework;

namespace LudoGrade.Rogueliter.Tests
{
    public sealed class RogueliterTests
    {
        private sealed class TestModifier : IScoreModifier
        {
            private readonly System.Action<ScoreContext> _apply;

            public TestModifier(string id, ScoreStage stage, System.Action<ScoreContext> apply, params string[] tags)
            {
                Id = id;
                Stage = stage;
                Tags = tags;
                _apply = apply;
            }

            public string Id { get; }
            public ScoreStage Stage { get; }
            public IReadOnlyList<string> Tags { get; }
            public void Apply(ScoreContext context) => _apply(context);
        }

        [Test]
        public void Score_IsBasePlusAddTimesMultiplier()
        {
            ScorePipeline pipeline = new();
            List<IScoreModifier> modifiers = new()
            {
                new TestModifier("x2", ScoreStage.Multiply, c => c.Multiplier *= 2),
                new TestModifier("+5", ScoreStage.Add, c => c.Add += 5),
                new TestModifier("base+1", ScoreStage.Base, c => c.Base += 1),
            };

            Assert.AreEqual((10 + 1 + 5) * 2.0, pipeline.Score(new ScoringEvent("tile", 10), modifiers), 0.0001);
        }

        [Test]
        public void Stages_ResolveInFixedOrder_WhateverTheSlotOrder()
        {
            ScorePipeline pipeline = new();
            List<ScoreStage> order = new();
            pipeline.StageResolved += (stage, _) => order.Add(stage);
            List<IScoreModifier> modifiers = new()
            {
                new TestModifier("m", ScoreStage.Multiply, c => c.Multiplier *= 3),
                new TestModifier("a", ScoreStage.Add, c => c.Add += 1),
            };

            pipeline.Score(new ScoringEvent("tile", 1), modifiers);

            CollectionAssert.AreEqual(new[] { ScoreStage.Base, ScoreStage.Add, ScoreStage.Multiply }, order);
        }

        [Test]
        public void Multiplier_SeesTheAddsBeforeIt()
        {
            ScorePipeline pipeline = new();
            double seenAdd = -1;
            List<IScoreModifier> modifiers = new()
            {
                new TestModifier("peek", ScoreStage.Multiply, c => seenAdd = c.Add),
                new TestModifier("a", ScoreStage.Add, c => c.Add += 7),
            };

            pipeline.Score(new ScoringEvent("tile", 1), modifiers);

            Assert.AreEqual(7.0, seenAdd, 0.0001);
        }

        [Test]
        public void Score_WithNoModifiers_IsTheBase()
        {
            Assert.AreEqual(12.0, new ScorePipeline().Score(new ScoringEvent("tile", 12), null), 0.0001);
        }

        [Test]
        public void SameSeed_SameSequence()
        {
            SeededRandom a = new(42);
            SeededRandom b = new(42);

            for (int i = 0; i < 100; i++)
                Assert.AreEqual(a.NextULong(), b.NextULong());
        }

        [Test]
        public void DifferentSeeds_Differ()
        {
            Assert.AreNotEqual(new SeededRandom(1).NextULong(), new SeededRandom(2).NextULong());
        }

        [Test]
        public void Range_StaysInBounds()
        {
            SeededRandom random = new(7);
            for (int i = 0; i < 1000; i++)
            {
                int value = random.Range(3, 9);
                Assert.GreaterOrEqual(value, 3);
                Assert.Less(value, 9);
            }
        }

        [Test]
        public void NextDouble_IsInUnitInterval()
        {
            SeededRandom random = new(99);
            for (int i = 0; i < 1000; i++)
            {
                double value = random.NextDouble();
                Assert.GreaterOrEqual(value, 0.0);
                Assert.Less(value, 1.0);
            }
        }

        [Test]
        public void Shuffle_IsAPermutation()
        {
            List<int> items = new() { 1, 2, 3, 4, 5, 6, 7, 8 };
            new SeededRandom(5).Shuffle(items);

            CollectionAssert.AreEquivalent(new[] { 1, 2, 3, 4, 5, 6, 7, 8 }, items);
        }

        [Test]
        public void Slots_RespectCapacity()
        {
            ModifierSlots slots = new(2);
            Assert.IsTrue(slots.TryAdd(new TestModifier("a", ScoreStage.Add, _ => { }, "fire")));
            Assert.IsTrue(slots.TryAdd(new TestModifier("b", ScoreStage.Add, _ => { }, "fire", "ice")));
            Assert.IsFalse(slots.TryAdd(new TestModifier("c", ScoreStage.Add, _ => { })));

            Assert.AreEqual(2, slots.CountTag("fire"));
            Assert.AreEqual(1, slots.CountTag("ice"));
        }

        [Test]
        public void Run_AdvancesWinsAndLoses()
        {
            RunState run = new(new[] { 100.0, 200.0 });
            run.AddScore(120);
            run.EndRound();
            Assert.AreEqual(1, run.Round);
            Assert.AreEqual(0.0, run.RoundScore, 0.0001);

            run.AddScore(250);
            run.EndRound();
            Assert.IsTrue(run.Won);

            RunState lost = new(new[] { 100.0 });
            lost.AddScore(50);
            lost.EndRound();
            Assert.IsTrue(lost.Lost);
        }

        [Test]
        public void Currency_CannotGoNegative()
        {
            RunState run = new(new[] { 1.0 }, startingCurrency: 5);
            Assert.IsFalse(run.TrySpend(6));
            Assert.IsTrue(run.TrySpend(5));
            run.AddCurrency(-10);
            Assert.AreEqual(0, run.Currency);
        }

        [Test]
        public void TargetCurve_GrowsGeometrically()
        {
            CollectionAssert.AreEqual(new[] { 100.0, 150.0, 225.0, 338.0 }, TargetCurve.Geometric(100, 1.5, 4));
        }

        [Test]
        public void BuildStats_FlagsDominantAndDead()
        {
            BuildStats stats = new();
            for (int i = 0; i < 10; i++)
                stats.RecordRun(i < 7 ? new[] { "mirror", "spark" } : new[] { "spark" }, won: true);
            stats.RecordRun(new[] { "anchor" }, won: false);

            for (int i = 0; i < 30; i++)
                stats.RecordOffer("anchor", picked: i == 0);

            CollectionAssert.AreEqual(new[] { "mirror", "spark" }, stats.Dominant(0.6));
            CollectionAssert.AreEqual(new[] { "anchor" }, stats.Dead(0.1, 20));
            Assert.AreEqual(0.7, stats.ShareOfWins("mirror"), 0.0001);
        }
    }
}
