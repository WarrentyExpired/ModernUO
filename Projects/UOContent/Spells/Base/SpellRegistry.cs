using System;
using System.Collections.Generic;

namespace Server.Spells
{
    public static class SpellRegistry
    {
        private static readonly Type[] m_Types = new Type[700];
        private static int m_Count;

        private static readonly Dictionary<Type, int> m_IDsFromTypes = new(m_Types.Length);

        private static readonly object[] m_Params = new object[2];

        private static readonly string[] m_CircleNames =
        {
            "First",
            "Second",
            "Third",
            "Fourth",
            "Fifth",
            "Sixth",
            "Seventh",
            "Eighth",
            "Necromancy",
            "Chivalry",
            "Bushido",
            "Ninjitsu",
            "Spellweaving"
        };

        public static Type[] Types
        {
            get
            {
                m_Count = -1;
                return m_Types;
            }
        }

        // What IS this used for anyways.
        public static int Count
        {
            get
            {
                if (m_Count == -1)
                {
                    m_Count = 0;

                    for (var i = 0; i < m_Types.Length; ++i)
                    {
                        if (m_Types[i] != null)
                        {
                            ++m_Count;
                        }
                    }
                }

                return m_Count;
            }
        }


        public static int GetRegistryNumber(ISpell s) => GetRegistryNumber(s.GetType());

        public static int GetRegistryNumber(Type type) => m_IDsFromTypes.GetValueOrDefault(type, -1);

        public static void Register(int spellID, Type type)
        {
            if (spellID < 0 || spellID >= m_Types.Length)
            {
                return;
            }

            if (m_Types[spellID] == null)
            {
                ++m_Count;
            }

            m_Types[spellID] = type;

            m_IDsFromTypes.TryAdd(type, spellID);

        }

        public static Spell NewSpell(int spellID, Mobile caster, Item scroll)
        {
            if (spellID < 0 || spellID >= m_Types.Length)
            {
                return null;
            }

            var t = m_Types[spellID];

            return null;
        }

        public static Spell NewSpell(string name, Mobile caster, Item scroll)
        {
            name = name.RemoveOrdinal(" ");

            for (var i = 0; i < m_CircleNames.Length; ++i)
            {
                var t = name.InsensitiveEndsWith("spell") ?
                    AssemblyHandler.FindTypeByFullName($"Server.Spells.{m_CircleNames[i]}.{name}") :
                    AssemblyHandler.FindTypeByFullName($"Server.Spells.{m_CircleNames[i]}.{name}Spell");
            }

            return null;
        }
    }
}
