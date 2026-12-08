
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
        GameStage_00,
        CutScene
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

    #region SoundType

    public enum SFX
    {
        SmallGlass, 
        BigGlass, 
        Landing, 
        Jump, 
        MouseClick, 
        Teleport,
        dash, 
        PressurePlate, 
        Damaged, 
        Menu_open, 
        Menu_close, 
        Error,
        sign_click,
        BoxDrop,
        Del, 
        Charging, 
        Tool_open, 
        Tool_close,
        Lazer, 
        Portal_in, 
        DashWall, 
        Linker_Insert, 
        Tutorialopen, 
        Tutorial_close, 
        item_drop_01,
        item_pick_up_02, 
        Cool_Full, 
        Grabity,
        bokjae, 
        Skillcor, 
        skillal,
        polder,
        CorrectFolder
    }

    public enum BGS
    {
        Background,
        Map_01
    }
    #endregion
}