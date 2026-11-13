using UnityEngine;
using UnityEngine.Rendering;
namespace Games.ScrapToSkyline.Gameplay
{
    /// <summary>Pure visual mapping from published objective state; never owns progression.</summary>
    public sealed class RestorationPresentation : MonoBehaviour
    {
        [SerializeField] private GameObject[] _damagedPrefabs;
        [SerializeField] private GameObject[] _restoredPrefabs;
        [SerializeField] private Material _classic, _milestone;
        private readonly GameObject[] _damaged = new GameObject[3];
        private readonly GameObject[] _restored = new GameObject[3];
        public static RestorationPresentation Create(Transform owner, Transform[] pads, Transform[] structures)
        {
            var prefab = Resources.Load<GameObject>("RestorationVisuals");
            var asset = prefab != null ? prefab.GetComponent<RestorationPresentation>() : null;
            if (asset == null) throw new System.InvalidOperationException("Restoration visual asset is missing.");
            var view = Instantiate(asset, owner);
            // ReturnPad is a flattened 2.4 x .08 x 2.4 primitive. Visual assets use metres.
            // Cancel the owner's scale while retaining its scene/lifetime ownership.
            var scale = owner.lossyScale;
            view.transform.localScale = new Vector3(1f/scale.x,1f/scale.y,1f/scale.z);
            for (int j=0;j<3;j++)
            {
                // Keep legacy collision, names and accent contracts; replace only their renderers.
                foreach(var r in structures[j].GetComponentsInChildren<MeshRenderer>(true)) r.enabled=false;
                view._damaged[j]=Instantiate(view._damagedPrefabs[j],view.transform);
                view._damaged[j].name="Damaged "+j;
                view._damaged[j].transform.position=pads[j].position;
                view._restored[j]=Instantiate(view._restoredPrefabs[j],structures[j]);
                view._restored[j].name="Restored "+j;
                view._restored[j].transform.position=pads[j].position;
                foreach(var r in view._damaged[j].GetComponentsInChildren<Renderer>()) {r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;}
                foreach(var r in view._restored[j].GetComponentsInChildren<Renderer>()) {r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;}
            }
            return view;
        }
        public void SetPublishedState(bool bench, bool awning, bool pavilion)
        {
            _damaged[0].SetActive(!bench);_damaged[1].SetActive(!awning);_damaged[2].SetActive(!pavilion);
        }
        public bool DamagedVisible(int job) => _damaged[job].activeInHierarchy;
        public bool RestoredVisible(int job) => _restored[job].activeInHierarchy;
        public void ApplyAccent(string accent)
        {
            if(_restored[2]==null)return;
            foreach(var r in _restored[2].GetComponentsInChildren<Renderer>(true))
                r.sharedMaterial=accent==AccentRegistry.MilestoneId?_milestone:_classic;
        }
    }
}
