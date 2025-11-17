using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ConstructionService : MonoBehaviour
{
    private const int BaseCost = 1;

    [SerializeField] private BaseSpawner _baseSpawner;
    [SerializeField] private BaseSelector _baseSelector;

    private Base _currentBase;

    private bool _isBaseConstructionInProgress = false;

    public void ResetConstructionState()
    {
        _isBaseConstructionInProgress = false;
    }

    public bool CanBuildNewBase(Base @base)
    {
        if (_isBaseConstructionInProgress == false && (@base.ResourceCounter.ResourceAmount >= BaseCost && @base.AmountUnits > Constants.MinAmountUnit))
        {
            _currentBase = @base;
            return true;
        }

        return false;
    }

    public void CreateNewBase(Unit unit, Vector3 flagPosition)
    {       
            _isBaseConstructionInProgress = true;
            _currentBase.ResourceCounter.RemoveScore(BaseCost);
            StartCoroutine(_baseSpawner.Create(unit, flagPosition));
            _baseSelector.DeactiveFlag();
            return;      
    }
}