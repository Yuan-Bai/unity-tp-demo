namespace BattleFramework.Lua
{
    public interface ILuaSkillProxy
    {
        void ExecuteSkillLogic(int casterId, int targetId, string skillKey);
    }
}
