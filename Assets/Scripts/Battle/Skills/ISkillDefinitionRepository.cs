namespace BattleFramework.Battle.Skills
{
    public interface ISkillDefinitionRepository
    {
        bool TryGet(SkillId skillId, out SkillDefinition definition);
    }
}
