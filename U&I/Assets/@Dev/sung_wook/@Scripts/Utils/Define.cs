
public static class Define
{
    #region FileSystem
    public enum FileType
    {
        World,
        System,
    }

    #endregion
    #region FolderSystem
    public enum FolderType
    {
        World,
        System,
        GameSetting,
        Entity,
        Ability,
        Prob,
        Data,
        Temp
    }
    #endregion
    #region Scenes
    public enum SceneNames
    {
        Intro,
        Level_01,
        GameStage_01
    }

    #endregion
    #region Probs
    #region FileObject


    public enum FileObjectType
    {
        File,
        ZipFile,
    }

    public enum FileObjectColor
    {
        Blue,
        Green,
        Pink,
        White,
        Yellow
    }

    #endregion
    #endregion
}