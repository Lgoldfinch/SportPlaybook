using UnityEngine;

/// <summary>
/// Runs very early (see .meta executionOrder) so <see cref="InputSystemUiEnsure.Apply"/> strips
/// legacy StandaloneInputModule before any module with default order calls Awake.
/// </summary>
[DefaultExecutionOrder(-32000)]
[DisallowMultipleComponent]
public sealed class EventSystemInputModuleBootstrap : MonoBehaviour
{
    void Awake()
    {
        InputSystemUiEnsure.Apply();
    }
}
