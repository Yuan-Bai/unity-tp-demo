namespace BattleFramework.Lua
{
    public sealed class NullLuaSkillProxy : ILuaSkillProxy
    {
        public void ExecuteSkillLogic(int casterId, int targetId, string skillKey)
        {
        }
    }
}
