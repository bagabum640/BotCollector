using System;
using UnityEngine;

[RequireComponent(typeof(Mover),
                  typeof(ResourcePicker))]
public class Unit : MonoBehaviour, IPoolable<Unit>
{
    private Base _base;
    private Mover _mover;
    private ResourcePicker _picker;
    private UnitStateMachine _stateMachine;

    public event Action<Unit> Released;

    [field: SerializeField] public Resource AssignedResource { get; private set; }
    [field: SerializeField] public bool IsBusy { get; private set; }
    public Vector3 BasePosition => _base.transform.position;
    public float InteractDistance { get; private set; } = 4f;

    private void Awake()
    {
        _mover = GetComponent<Mover>();
        _picker = GetComponent<ResourcePicker>();

        _stateMachine = new(this, _mover, _picker);
    }

    private void OnEnable() =>
        _stateMachine.SetState<IdleState>();

    private void Update() =>
        _stateMachine.Update();

    private void OnDisable() =>
        Released?.Invoke(this);

    public void SetStartPosition(Vector3 position) =>
        _mover.Warp(position);

    public void SetBase(Base @base) =>
        _base = @base;

    public void AssignResource(Resource resource)
    {
        AssignedResource = resource;
        IsBusy = true;
    }

    public void DeliverResource()
    {
        _base.CollectResource(AssignedResource);
        ClearResource();
    }

    public bool ReadyToConstruction()
    {
        if ((transform.position - _base.Flag.transform.position).sqrMagnitude < 1f)
        {
            return true;
        }
        else
        {
            _mover.MoveTo(_base.Flag.transform.position);
            return false;
        }
    }

    private void ClearResource()
    {
        _picker.DropResource();
        AssignedResource = null;
        IsBusy = false;
    }
}