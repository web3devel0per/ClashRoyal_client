using UnityEngine;

[RequireComponent(typeof(UnitParameters), typeof(Health))]
public class Unit : MonoBehaviour, IHealth
{
    [field: SerializeField] public Health health { get; private set; }
    [field: SerializeField] public bool isEnemy { get; private set; } = false;
    [field: SerializeField] public UnitParameters parameters;
    [SerializeField] private UnitState _defoultStateS0;
    [SerializeField] private UnitState _chaseStateS0;
    [SerializeField] private UnitState _attackStateS0;

    private UnitState _defoultState;
    private UnitState _chaseState;
    private UnitState _attackState;

    private UnitState _currentState;

    private void Start()
    {
        _defoultState = Instantiate(_defoultStateS0);
        _defoultState.Constructor(this);

        _chaseState = Instantiate(_chaseStateS0);
        _chaseState.Constructor(this);

        _attackState = Instantiate(_attackStateS0);
        _attackState.Constructor(this);

        _currentState = _defoultState;
        _currentState.Init();
    }

    private void Update()
    {
        _currentState.Run();
    }

    public void SetState(UnitStateType type)
    {
        _currentState.Finish();

        switch (type)
        {
            case UnitStateType.Defoult:
                _currentState = _defoultState;
                break;
            case UnitStateType.Chase:
                _currentState = _chaseState;
                break;
            case UnitStateType.Attack:
                _currentState = _attackState;
                break;
            default:
                Debug.LogError("Не обрабатывается состояние " + type);
                break;
        }

        _currentState.Init();
    }

#if UNITY_EDITOR
    [Space(24)]
    [SerializeField] private bool _debug = false;
    private void OnDrawGizmos()
    {
        if (_debug == false) return;

        if (_chaseStateS0 != null) _chaseStateS0.DebugDrowDistance(this);
    }
#endif
}