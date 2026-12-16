using System.Collections.Generic;

namespace LudoGrade.Rogueliter
{
    /// <summary>The player's build: a limited number of modifier slots, in the order they were bought.</summary>
    public sealed class ModifierSlots
    {
        private readonly List<IScoreModifier> _modifiers = new();

        public ModifierSlots(int capacity) => Capacity = capacity < 0 ? 0 : capacity;

        public int Capacity { get; private set; }
        public int Count => _modifiers.Count;
        public bool IsFull => _modifiers.Count >= Capacity;
        public IReadOnlyList<IScoreModifier> Modifiers => _modifiers;

        public bool TryAdd(IScoreModifier modifier)
        {
            if (modifier == null || IsFull)
                return false;

            _modifiers.Add(modifier);
            return true;
        }

        public bool Remove(IScoreModifier modifier) => _modifiers.Remove(modifier);

        /// <summary>Raises or lowers the slot limit. Modifiers beyond a lowered limit stay until removed.</summary>
        public void SetCapacity(int capacity) => Capacity = capacity < 0 ? 0 : capacity;

        public int CountTag(string tag)
        {
            int count = 0;
            foreach (IScoreModifier modifier in _modifiers)
                if (modifier.Tags != null && Contains(modifier.Tags, tag))
                    count++;

            return count;
        }

        public List<string> Ids()
        {
            List<string> ids = new();
            foreach (IScoreModifier modifier in _modifiers)
                ids.Add(modifier.Id);

            return ids;
        }

        private static bool Contains(IReadOnlyList<string> tags, string tag)
        {
            foreach (string each in tags)
                if (each == tag)
                    return true;

            return false;
        }
    }
}
