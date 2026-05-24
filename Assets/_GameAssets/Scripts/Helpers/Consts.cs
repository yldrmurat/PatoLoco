using UnityEngine;
public static class Consts
{
    public struct SceneNames
    {
      public const string GAME_SCENE = "SampleScene";
    } 
    public static class PlayerAnimations
    {
        public const string IS_MOVING = "IsMoving";
        public const string IS_JUMPING = "IsJumping";
        public const string IS_SLIDING = "IsSliding";
        public const string IS_SLIDING_ACTIVE = "IsSlidingActive";
    }

    public static class OtherAnimations
    {
        public const string IS_Spatula_Jumping = "IsSpatulaJumping";
    }

    public static class WheatTypes
    {
        public const string GOLD_WHEAT = "GoldWheat";
        public const string HOLY_WHEAT = "HolyWheat";
        public const string ROTTEN_WHEAT = "RottenWheat";
    }
}
