using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Base : MonoBehaviour, IPoolable<Base>
{
    private const int UnitCost = 3;

    [SerializeField] private List<Unit> _units;
    [SerializeField] private Scanner _scanner;
    [SerializeField] private ConstructionService _constructionService;
    [SerializeField] private ResourceContainer _resourceContainer;
    [SerializeField] private ResourceCounter _resourceCounter;
    [SerializeField] private SelectionIndicator _selection;
    [SerializeField] private float _assingnUnitDelay = 0.5f;

    public event Action<Base> Released;
    public event Action Spawned;

    [field: SerializeField] public Flag Flag { get; private set; }
    public SelectionIndicator Selection => _selection;
    public ResourceCounter ResourceCounter => _resourceCounter;
    public int AmountUnits => _units.Count;
    public bool FlagIsActive => Flag.gameObject.activeInHierarchy;

    public void Init(ConstructionService constructionService)
    {
        _constructionService = constructionService;       
    }

    private void Start()
    {
        _scanner.ResourceFound += _resourceContainer.AddResource;

        _constructionService.ResetConstructionState();
        Flag.gameObject.SetActive(false);

        StartCoroutine(WorkCoroutine());
    }

    public void AddUnit(Unit unit) =>
        _units.Add(unit);

    public void CollectResource(Resource resource)
    {
        resource.Release();
        _resourceContainer.Remove(resource);
        _resourceCounter.AddScore();
    }

    private IEnumerator WorkCoroutine()
    {
        WaitForSeconds wait = new(_assingnUnitDelay);

        while (enabled)
        {
            if (_scanner.IsScanning == false)
                _scanner.StartScan();

            AssignTasksToUnits();
            TrySpawnNewUnit();

            yield return wait;
        }
    }

    private void AssignTasksToUnits()
    {
        if (FlagIsActive && _constructionService.CanBuildNewBase(this))
            AssignUnitToCreateNewBase();
        else
            AssignResourceToUnit();
    }

    private void TrySpawnNewUnit()
    {
        if (_units.Count == Constants.MinAmountUnit || (_units.Count < Constants.MaxAmoutUnit && FlagIsActive == false))
        {
            if (_resourceCounter.ResourceAmount >= UnitCost)
            {
                _resourceCounter.RemoveScore(UnitCost);
                Spawned?.Invoke();
            }
        }
    }

    private void AssignResourceToUnit()
    {
        foreach (Unit unit in _units.Where(unit => unit.IsBusy == false))
        {
            Resource resource = _resourceContainer.FindResource(unit.transform.position);
            bool isReseved = _resourceContainer.TryReserve(resource);

            if (resource != null && isReseved)
                unit.AssignResource(resource);
        }
    }

    private void AssignUnitToCreateNewBase()
    {
        foreach (Unit unit in _units.Where(unit => unit.IsBusy == false))
        {
            if (unit.ReadyToConstruction())
            {
                _constructionService.CreateNewBase(unit, Flag.transform.position);
                _units.Remove(unit);
            }

            return;
        }
    }

    private void OnDisable()
    {
        _scanner.ResourceFound -= _resourceContainer.AddResource;
        Released?.Invoke(this);
    }
}