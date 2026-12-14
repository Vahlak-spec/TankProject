using System;
using UnityEngine;

public abstract class EnemyStateBase : MonoBehaviour
{
    public abstract void Launch();
    public abstract void OnUpdate();
    public abstract bool CanLaunch();
    public abstract bool CanByStoped();
    public abstract void DrawGizmos();
}
