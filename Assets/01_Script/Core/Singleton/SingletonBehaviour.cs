using UnityEngine;

// 씬에 하나만 두는 매니저가 상속하는 싱글톤 공통 클래스.
// T에는 상속하는 클래스 자신을 넣는다. 예: public class UpgradeManager : SingletonBehaviour<UpgradeManager>
public abstract class SingletonBehaviour<T> : MonoBehaviour
    where T : SingletonBehaviour<T>
{
    private static T _instance;

    public static T Instance => _instance;

    private void Awake()
    {
        // 자신을 인스턴스로 등록한다.
        RegisterInstance();
    }

    private void OnDestroy()
    {
        // 등록된 인스턴스가 자신이면 비운다.
        UnregisterInstance();
    }

    private void RegisterInstance()
    {
        // 이미 다른 인스턴스가 있으면 자기 오브젝트를 파괴하고 끝낸다.
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 비어 있으면 자신을 넣는다.
        _instance = (T)this;

        // 상속한 클래스의 초기화를 부른다.
        OnAwake();
    }

    private void UnregisterInstance()
    {
        // 등록된 인스턴스가 자신일 때만 비운다.
        if (_instance == this)
        {
            _instance = null;
        }
    }

    // 상속한 클래스가 Awake 대신 초기화를 넣는 자리.
    protected virtual void OnAwake()
    {
    }
}
