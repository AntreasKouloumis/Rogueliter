using System.Collections.Generic;
using UnityEngine;

namespace LudoGrade.Rogueliter
{
    /// <summary>
    /// A data-only modifier for the common cases: add to the base, add to the sum, or multiply, optionally only for one kind
    /// of scoring event. Write a class implementing IScoreModifier for anything that needs logic.
    /// </summary>
    [CreateAssetMenu(fileName = "Modifier", menuName = "LudoGrade/Rogueliter/Simple Modifier")]
    public sealed class SimpleModifier : ScriptableObject, IScoreModifier
    {
        [SerializeField] private string _id = "modifier";
        [SerializeField] private ScoreStage _stage = ScoreStage.Add;
        [SerializeField] private double _amount = 1.0;
        [Tooltip("Only apply to scoring events of this kind. Empty applies to all.")]
        [SerializeField] private string _eventKind = "";
        [SerializeField] private string[] _tags = new string[0];
        [SerializeField] private int _price = 4;
        [SerializeField] private int _rarity = 1;

        public string Id => _id;
        public ScoreStage Stage => _stage;
        public IReadOnlyList<string> Tags => _tags;
        public int Price => _price;
        public int Rarity => _rarity;

        public void Apply(ScoreContext context)
        {
            if (!string.IsNullOrEmpty(_eventKind) && context.Event.Kind != _eventKind)
                return;

            switch (_stage)
            {
                case ScoreStage.Base: context.Base += _amount; break;
                case ScoreStage.Add: context.Add += _amount; break;
                case ScoreStage.Multiply: context.Multiplier *= _amount; break;
            }
        }
    }
}
