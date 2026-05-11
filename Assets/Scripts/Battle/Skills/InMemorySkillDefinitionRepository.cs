using System.Collections.Generic;

namespace BattleFramework.Battle.Skills
{
    public sealed class InMemorySkillDefinitionRepository : ISkillDefinitionRepository
    {
        private readonly Dictionary<SkillId, SkillDefinition> _definitions =
            new Dictionary<SkillId, SkillDefinition>();

        public InMemorySkillDefinitionRepository()
        {
        }

        public InMemorySkillDefinitionRepository(IEnumerable<SkillDefinition> definitions)
        {
            foreach (var definition in definitions)
            {
                Register(definition);
            }
        }

        public bool TryGet(SkillId skillId, out SkillDefinition definition)
        {
            return _definitions.TryGetValue(skillId, out definition);
        }

        public void Register(SkillDefinition definition)
        {
            _definitions[definition.Id] = definition;
        }
    }
}
