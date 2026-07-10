using System.Collections.Generic;
using UnityEngine;


namespace ZombieWar.Core
{
    /// <summary>
    /// Object Pool dùng chung cho toàn bộ game (Bullet, Zombie, VFX nổ, muzzle flash...).
    /// Singleton đơn giản, không destroy khi load scene.
    ///
    /// Cách dùng:
    ///   GameObject bullet = PoolManager.Instance.Get(bulletPrefab, position, rotation);
    ///   ... sau khi dùng xong ...
    ///   PoolManager.Instance.Release(bulletPrefab, bullet);
    ///
    /// Key pool được xác định theo GameObject prefab gốc (dùng InstanceID), nên không cần
    /// đăng ký thủ công từng loại prefab trước - gọi Get() lần đầu sẽ tự tạo pool mới.
    /// </summary>
    
    public class PoolManager : MonoBehaviour
    {
        public static PoolManager Instance { get; private set; }

        [Header("Pre-warm (tùy chọn)")]
        [Tooltip("Danh sách prefab muốn tạo sẵn 1 lượng object từ lúc Start để tránh giật khung hình đầu tiên khi bắn/spawn zombie")]
        [SerializeField] private List<PrewarmEntry> prewarmList = new List<PrewarmEntry>();

        [System.Serializable]
        public class PrewarmEntry
        {
            public GameObject prefab;
            public int count = 10;
        }

        private readonly Dictionary<int, Queue<GameObject>> _pools = new Dictionary<int, Queue<GameObject>>();
        // Lưu lại prefab gốc theo instanceID của object đã spawn, để Release() biết trả về đúng pool
        private readonly Dictionary<int, int> _instanceToPrefabKey = new Dictionary<int, int>();
        private Transform _poolRoot;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _poolRoot = new GameObject("PoolManager_Container").transform;
            _poolRoot.SetParent(transform);
        }

        private void Start()
        {
            foreach (var entry in prewarmList)
            {
                if (entry.prefab == null) continue;
                for (int i = 0; i < entry.count; i++)
                {
                    GameObject obj = CreateNewInstance(entry.prefab);
                    ReturnToPool(entry.prefab.GetInstanceID(), obj);
                }
            }
        }

        public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
        {
            int key = prefab.GetInstanceID();

            if (!_pools.TryGetValue(key, out Queue<GameObject> queue))
            {
                queue = new Queue<GameObject>();
                _pools[key] = queue;
            }

            GameObject obj = queue.Count > 0 ? queue.Dequeue() : CreateNewInstance(prefab);

            obj.transform.SetPositionAndRotation(position, rotation);
            obj.transform.SetParent(null);
            obj.SetActive(true);

            _instanceToPrefabKey[obj.GetInstanceID()] = key;

            var poolable = obj.GetComponent<IPoolable>();
            poolable?.OnSpawn();

            return obj;
        }

        public void Release(GameObject instance)
        {
            int instanceId = instance.GetInstanceID();

            if (!_instanceToPrefabKey.TryGetValue(instanceId, out int prefabKey))
            {
                // Object không phải do pool tạo ra -> destroy bình thường để tránh leak
                Destroy(instance);
                return;
            }

            var poolable = instance.GetComponent<IPoolable>();
            poolable?.OnDespawn();

            ReturnToPool(prefabKey, instance);
        }

        private void ReturnToPool(int prefabKey, GameObject instance)
        {
            instance.SetActive(false);
            instance.transform.SetParent(_poolRoot);

            if (!_pools.TryGetValue(prefabKey, out Queue<GameObject> queue))
            {
                queue = new Queue<GameObject>();
                _pools[prefabKey] = queue;
            }
            queue.Enqueue(instance);
        }

        private GameObject CreateNewInstance(GameObject prefab)
        {
            GameObject obj = Instantiate(prefab, _poolRoot);
            obj.SetActive(false);
            return obj;
        }
    }
}
