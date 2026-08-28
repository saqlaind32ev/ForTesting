using System.Collections.Generic;
using UnityEngine;

namespace EngineExtensions
{
    public class AddCameraToCanvas : MonoBehaviour
    {
        [SerializeField] private Canvas Canvas;
        [SerializeField] private CameraTagType CameraTag;
        [SerializeField] private float Distance = 100;

        private enum CameraTagType
        {
            MainCamera,
            UICamera
        }

        private static Dictionary<string, Camera> _cameras = new Dictionary<string, Camera>();
        private Camera Camera
        {
            get
            {
                var tag = CameraTag.ToString();
                if (!_cameras.ContainsKey(tag))
                {
                    var obj = GameObject.FindGameObjectWithTag(tag);
                    if (obj != null)
                    {
                        _cameras.Add(tag, obj.GetComponent<Camera>());
                    }
                }
                else if (!_cameras.ContainsKey(tag) || _cameras[tag] == null)
                {
                    var obj = GameObject.FindGameObjectWithTag(tag);
                    if (obj != null)
                    {
                        _cameras[tag] = obj.GetComponent<Camera>();
                    }
                }

                if (!_cameras.ContainsKey(tag) || _cameras[tag] == null) return null;

                return _cameras[tag];
            }
        }

        private void OnEnable()
        {
            if(Camera == null || Canvas == null) return;
            
            if (_cameras == null)
                _cameras = new Dictionary<string, Camera>();
            
            Canvas.worldCamera = Camera;
            Canvas.planeDistance = Distance;
        }
    }
}