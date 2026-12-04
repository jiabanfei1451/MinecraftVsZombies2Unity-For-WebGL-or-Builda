#nullable enable

namespace MVZ2
{
    /// <summary>
    /// 记录当前是否真的运行在 Builda 宿主环境里。
    /// 由启动时 LandingSceneController 调用的 BuildaSDK.RuntimeReady 结果决定：
    /// 本地浏览器 / 没有 builda-sdk.js 时 Available 为 false，
    /// 所有平台能力（原生命名输入面板、退出、KV 等）都应直接回落到本地实现。
    /// </summary>
    public static class BuildaEnv
    {
        public static bool Available { get; private set; }
        public static void SetAvailable(bool value)
        {
            if (Available != value)
                UnityEngine.Debug.Log("[BuildaEnv] 宿主环境可用 = " + value);
            Available = value;
        }
    }
}
