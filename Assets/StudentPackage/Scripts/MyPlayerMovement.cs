using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NetworkStudy.Student
{
    public class MyPlayerMovement : NetworkBehaviour
    {
        [Tooltip("초당 이동 속도(월드 유닛).")]
        [SerializeField]
        private float m_MoveSpeed = 5f;

        [Tooltip("초당 회전 속도(도).")]
        [SerializeField]
        private float m_RotateSpeed = 120f;

        public override void OnNetworkSpawn()
        {
            if (IsOwner)
            {
                Debug.Log($"[MyPlayerMovement] 내 플레이어 스폰 {OwnerClientId}");
            }
        }

        private void Update()
        {
            if (!IsOwner)
                return;

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            float move = 0f;
            float turn = 0f;
            if (keyboard.wKey.isPressed)
                move += 1f;
            if (keyboard.sKey.isPressed)
                move += -1f;
            if (keyboard.dKey.isPressed)
                turn += 1f;
            if (keyboard.aKey.isPressed)
                turn += -1f;

            transform.Rotate(0f, turn * m_RotateSpeed * Time.deltaTime, 0f);
            transform.Translate(0f, 0f, move * m_MoveSpeed * Time.deltaTime);
        }
    }
}
