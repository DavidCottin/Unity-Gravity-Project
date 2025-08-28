using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameConstants
{
    // Gameplay constants
    public const float DefaultGameDuration = 300.0f;
    public const float DestroyActorAtY = -8.0f;
    public const float BlackOverlayFadeInOutDuration = 0.7f;
    public const float BlackOverlayFadeHoldDuration = 0.1f;
    public const float BreakableBlockCoinSwitchDuration = 10.0f;
    public const float WinScreenWaitTime = 2.0f;

    // Camera constants
    public const float MaxCameraDelta = 32.0f;
    public const float CameraHeightOffset = 3.5f;

    // Donut Block Constants
    public const float DonutWaitTime = 3.0f;
    public const float DonutSpeed = 3.0f;

    // Gravity Constants
    public const float gravityWaitTime = 2.0f;

    // FlyingStar Constants
    public static readonly Vector2 StarForce = new Vector2(0.025f, 0.025f);

    public static readonly Vector2[] BreakableBlockBitOffsets = { new Vector2(-0.25f, 0.25f), new Vector2(-0.25f, -0.25f), new Vector2(0.25f, 0.25f), new Vector2(0.25f, -0.25f) };
    public static readonly Vector2[] BreakableBlockBitImpulses = { new Vector2(-4.6875f, 10.9375f), new Vector2(-4.6875f, 9.375f), new Vector2(4.6875f, 10.9375f), new Vector2(4.6875f, 9.375f) };
    public static readonly Vector2[] StarImpulses = { -StarForce, new Vector2(-StarForce.x, StarForce.y), new Vector2(0, StarForce.y), StarForce, new Vector2(StarForce.x, -StarForce.y) };

    public const float maxLifeTime = 5.0f;
    public const float flickerRate = 0.1f;

}
