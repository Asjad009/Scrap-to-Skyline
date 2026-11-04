using Studio.Core.Inventory;
using UnityEngine;

namespace Studio.Runtime.Collection
{
    public sealed class InventoryStackPresenter : MonoBehaviour
    {
        [SerializeField] private CollectService _collector;
        [SerializeField] private Transform _stackRoot;
        [SerializeField] private int _maxVisible = InventoryModel.DefaultCapacity;
        private int _lastTotal = -1;

        public void Configure(CollectService collector, Transform stackRoot)
        {
            _collector = collector;
            _stackRoot = stackRoot;
        }

        private void Update()
        {
            if (_collector == null || _collector.Inventory == null)
                return;
            int total = _collector.Inventory.Total;
            if (total == _lastTotal)
                return;
            _lastTotal = total;
            Refresh(total);
        }

        private void Refresh(int total)
        {
            if (_stackRoot == null)
                return;
            while (_stackRoot.childCount < total && _stackRoot.childCount < _maxVisible)
            {
                GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
                visual.name = "HeldMaterialVisual";
                visual.transform.SetParent(_stackRoot, false);
                visual.transform.localScale = new Vector3(0.18f, 0.12f, 0.28f);
                Destroy(visual.GetComponent<Collider>());
            }
            int excess = _stackRoot.childCount - total;
            for (int i = 0; i < excess; i++)
                Destroy(_stackRoot.GetChild(_stackRoot.childCount - 1 - i).gameObject);
            for (int i = 0; i < _stackRoot.childCount; i++)
                _stackRoot.GetChild(i).localPosition = new Vector3(0f, i * 0.14f, 0f);
        }
    }
}
