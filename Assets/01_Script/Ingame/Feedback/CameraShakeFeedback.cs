using DG.Tweening;
using UnityEngine;

// 카피바라를 손으로 클릭했을 때 메인 카메라를 흔드는 피드백.
public class CameraShakeFeedback : MonoBehaviour, IFeedback
{
    [Header("흔들기 (DOShakePosition)")]
    [SerializeField] private float _shakeDuration = 0.15f;
    [SerializeField] private float _shakeStrength = 0.15f;
    [SerializeField] private int _shakeVibrato = 20;
    [SerializeField] private float _shakeRandomness = 90f;

    private Transform _cameraTransform;
    private Vector3 _originalPosition;

    private void Awake()
    {
        // 흔들 카메라와 원래 위치를 찾아 둔다.
        FindCamera();
    }

    private void FindCamera()
    {
        // 메인 카메라가 없으면 오류로 알린다.
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("CameraShakeFeedback: MainCamera 태그가 붙은 카메라를 찾지 못했습니다.", this);
            return;
        }

        // 카메라 Transform과 흔들기 전 위치를 저장한다.
        _cameraTransform = mainCamera.transform;
        _originalPosition = _cameraTransform.localPosition;
    }

    public void Play(ClickInfo clickInfo)
    {
        // 손으로 클릭한 타격이 아니거나 카메라가 없으면 흔들지 않는다.
        if (clickInfo.ClickType != ClickType.Manul || _cameraTransform == null)
        {
            return;
        }

        // 이전 흔들기를 끊고 원래 위치에서 다시 흔든다.
        _cameraTransform.DOKill();
        _cameraTransform.localPosition = _originalPosition;
        _cameraTransform.DOShakePosition(_shakeDuration, _shakeStrength, _shakeVibrato, _shakeRandomness);
    }
}
