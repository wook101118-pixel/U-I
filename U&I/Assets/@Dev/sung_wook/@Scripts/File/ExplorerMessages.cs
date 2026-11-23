public static class ExplorerMessages
{
    public static string LockedHint(string keyName)  => $"잠긴 파일입니다. {keyName}을(를) 이 파일 위에 놓으면 열립니다";
    public const  string CorruptInSlot               = "손상된 파일은 동작하지 않습니다. 먼저 복구 폴더에서 고치세요";
    public const  string FolderFull                  = "폴더가 가득 찼습니다";
    public static string Unlocked(string fileName)   => $"잠금 해제: {fileName}";
    public const  string NoRecoveryFolder            = "복구 폴더가 없습니다";
    public const  string SentToRecovery              = "복구 중... 다 고쳐질 때까지 복구 폴더에 두세요";
    public const  string StillRepairing              = "복구 중입니다. 다 고쳐질 때까지 기다리세요";
    public static string Repaired(string fileName)   => $"복구 완료: {fileName}";
    public const  string DefaultKeyName              = "열쇠";

    public const  string SkillFolderOnly             = "Skill 폴더에는 스킬 파일(.agent)만 넣을 수 있습니다";
    public static string SkillOn(string skillName)   => $"스킬 켜짐: {skillName}";
    public static string SkillOff(string skillName)  => $"스킬 꺼짐: {skillName}. 다시 쓰려면 Skill 폴더에 넣으세요";

    public const  string MenuExtractAll              = "모두 압축 풀기...";
    public const  string MenuRunAsAdmin              = "관리자 권한으로 실행";
    public const  string MenuSendToRecovery          = "복구 폴더로 보내기";
    public const  string MenuRepairing               = "복구 중...";
    public const  string MenuDropToWorld             = "월드로 꺼내기";
    public static string MenuPasswordNeeded(string key) => $"암호: {key} 필요";
    public static string MenuUnlockZipWith(string key)  => $"{key}로 암호 풀기";
    public static string MenuLockedNeeded(string key)   => $"잠김: {key} 필요";
    public static string MenuUnlockWith(string key)     => $"{key}로 잠금 해제";
    public static string MenuPutInZip(string zipName)   => $"{zipName}에 넣기";

    public const  string ZipNotFound                 = "압축 파일을 찾을 수 없습니다";
    public const  string ZipEmpty                    = "압축 파일이 비어 있습니다";
    public static string ZipPassword(string keyName) => $"암호가 걸려 있습니다. {keyName}을(를) 압축 파일 위에 놓아 푸세요";
    public const  string ZipFolderFull               = "폴더에 공간이 부족합니다";
    public const  string ZipDriveFull                = "드라이브 공간이 부족합니다";

    public const  string KindFile                    = "파일";
    public const  string KindLocked                  = "잠김";
    public const  string KindCorrupted               = "손상됨";
    public const  string KindExecutable              = "실행 파일";
    public static string KindRepairing(int percent)  => $"복구 중 {percent}%";
    public static string KindZip(bool locked, int count, int capacity) =>
        (locked ? "암호 " : "") + (capacity > 0 ? $"압축 {count}/{capacity}" : $"압축 {count}");
}
