using UnityEngine;

// ゲーム開始時に、全シーン共通の設定を行う（シーンに置く必要はない）
public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        // モバイルでは、初期状態で 30fps になることがあるため、60fps を指定する
        Application.targetFrameRate = 60;
    }
}
