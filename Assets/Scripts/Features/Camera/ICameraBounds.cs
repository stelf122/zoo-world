using UnityEngine;

namespace ZooWorld.Features.Camera
{
    public interface ICameraBounds
    {
        Rect GetWorldRect(float planeY = 0f);
    }
}