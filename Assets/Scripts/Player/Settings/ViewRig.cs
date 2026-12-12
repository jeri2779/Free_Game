using CameraControl;
using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.Animations;

namespace Player
{
    [System.Serializable]
    public sealed class ViewRig
    {
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Transform bodyTransform;
        [SerializeField] private CinemachineOrbitalFollow cameraOrbit;
        [SerializeField] private CinemachineCamera firstCamera;
        [SerializeField] private CinemachineCamera thirdCamera;
        [SerializeField] private GainSetup firstGain;
        [SerializeField] private GainSetup thirdGain;
        [SerializeField] private Renderer bodyRenderer;
        [SerializeField] private RotationConstraint bodyFollow;
        [SerializeField] private Transform smoothTarget;
        [SerializeField] private Transform eyeTransform;

        public Transform CameraTransform => cameraTransform;
        public Transform BodyTransform => bodyTransform;
        public CinemachineOrbitalFollow CameraOrbit => cameraOrbit;
        public CinemachineCamera FirstCamera => firstCamera;
        public CinemachineCamera ThirdCamera => thirdCamera;
        public GainSetup FirstGain => firstGain;
        public GainSetup ThirdGain => thirdGain;
        public Renderer BodyRenderer => bodyRenderer;
        public RotationConstraint BodyFollow => bodyFollow;
        public Transform SmoothTarget => smoothTarget;
        public Transform EyeTransform => eyeTransform;
    }
}
