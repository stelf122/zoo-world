using UnityEngine;
using Zenject;

namespace ZooWorld.Features.Camera
{
    public class TopDownCameraBounds : ICameraBounds
    {
        private UnityEngine.Camera _camera;

        [Inject]
        private void InjectDependencies(UnityEngine.Camera camera)
        {
            _camera = camera;
        }

        public Rect GetWorldRect(float planeY = 0f)
        {
            Vector3 bottomLeft = ScreenToPlane(new Vector2(0, 0), planeY);
            Vector3 topRight = ScreenToPlane(new Vector2(Screen.width, Screen.height), planeY);

            float minX = Mathf.Min(bottomLeft.x, topRight.x);
            float maxX = Mathf.Max(bottomLeft.x, topRight.x);
            float minZ = Mathf.Min(bottomLeft.z, topRight.z);
            float maxZ = Mathf.Max(bottomLeft.z, topRight.z);

            return Rect.MinMaxRect(minX, minZ, maxX, maxZ);
        }

        private Vector3 ScreenToPlane(Vector2 screen, float planeY)
        {
            Ray ray = _camera.ScreenPointToRay(screen);
            Plane plane = new Plane(Vector3.up, new Vector3(0f, planeY, 0f));

            if (plane.Raycast(ray, out float enter))
            {
                return ray.GetPoint(enter);
            }

            return _camera.transform.position;
        }
    }
}