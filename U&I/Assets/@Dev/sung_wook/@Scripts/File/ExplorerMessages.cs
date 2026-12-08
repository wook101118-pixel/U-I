public static class ExplorerMessages
{
    public const  string SlotBlocked                 = "놓을 자리가 막혀 있습니다. 자리를 비우고 다시 넣으세요";

    public const  string SkillFolderOnly             = "Skill 폴더에는 스킬 파일(.agent)만 넣을 수 있습니다";
    public static string SkillOn(string skillName)   => $"스킬 켜짐: {skillName}";
    public static string SkillOff(string skillName)  => $"스킬 꺼짐: {skillName}. 다시 쓰려면 Skill 폴더에 넣으세요";

    public const  string MenuDropToWorld             = "월드로 꺼내기";

    public const  string KindFile                               = "파일";
}
