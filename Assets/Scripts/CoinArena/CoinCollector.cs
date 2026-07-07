using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NetworkStudy.Gameplay
{
    public class CoinCollector : NetworkBehaviour
    {
        [SerializeField]
        private float m_PickupSearchRadius = 2f;

        public override void OnNetworkSpawn()
        {
            if (IsOwner)
            {
                transform.position = new Vector3(Random.Range(-2f, 2f), 0.5f, Random.Range(-2, 2f));
            }
        }

        private void Update()
        {
            if (!IsOwner)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;

            if (keyboard == null)
            {
                return;
            }

            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                ArenaCoin coin = FindNearestCoin();
                if (coin == null)
                {
                    return;
                }

                coin.RequestPickupRpc();
            }
        }

        public LayerMask coinLayer;

        private ArenaCoin FindNearestCoin()
        {
            var coinsGos = Physics.OverlapSphere(transform.position, m_PickupSearchRadius, coinLayer);

            if (coinsGos.Length == 0)
            {
                return null;
            }

            var minDistance = Vector3.Distance(transform.position, coinsGos[0].transform.position);
            var minIndex = 0;

            for (int i = 0; i < coinsGos.Length; ++i)
            {
                var distance = Vector3.Distance(transform.position, coinsGos[i].transform.position);
                if (minDistance > distance)
                {
                    minDistance = distance;
                    minIndex = i;
                }
            }

            return coinsGos[minIndex].GetComponent<ArenaCoin>();
        }
    }
}