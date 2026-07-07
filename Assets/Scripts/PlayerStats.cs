using Unity.Netcode;
using UnityEngine;
using Unity.Collections;
using UnityEngine.InputSystem;

public class PlayerStats : NetworkBehaviour
{
    public int m_ScorePerPress = 1;
    public int m_StartHealth = 100;

    

    private readonly NetworkVariable<int> m_Score = new(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner);
    private readonly NetworkVariable<int> m_Hp = new(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    private readonly NetworkVariable<FixedString32Bytes> m_DisplayName = new(
        default,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner);

    private void Update()
    {
        if (!IsOwner)
            return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        // if (keyboard.spaceKey.wasPressedThisFrame)
        //     m_Score.Value += m_ScorePerPress;
        // if (keyboard.hKey.wasPressedThisFrame)
        //     m_Hp.Value -= 5;
    }

    public override void OnNetworkSpawn()
    {
        m_Score.OnValueChanged += HandleScoreChanged;
        m_Hp.OnValueChanged += HandleHealthChanged;
        m_DisplayName.OnValueChanged += HandleNameChanged;

        ApplyScore(m_Score.Value);
        ApplyHealth(m_Hp.Value);
        ApplyName(m_DisplayName.Value);

        if (IsServer)
        {
            m_Hp.Value = m_StartHealth;
        }
        if (IsOwner && m_DisplayName.Value.Length == 0)
        {
            m_DisplayName.Value = new($"Player {OwnerClientId}");
        }
    }

    public override void OnNetworkDespawn()
    {
        m_Score.OnValueChanged -= HandleScoreChanged;
        m_Hp.OnValueChanged -= HandleHealthChanged;
        m_DisplayName.OnValueChanged -= HandleNameChanged;
    }

    private void HandleScoreChanged(int prev, int current)
    {
        ApplyScore(current);
        Debug.Log($"[PlayerStats] {OwnerClientId}: 점수 변경 {prev} -> {current}");
    }

    private void HandleHealthChanged(int prev, int current)
    {
        ApplyHealth(current);
        Debug.Log($"[PlayerStats] {OwnerClientId}: 체력 변경 {prev} -> {current}");
    }

    private void HandleNameChanged(FixedString32Bytes prev, FixedString32Bytes current)
    {
        ApplyName(current);
        Debug.Log($"[PlayerStats] {OwnerClientId}: 이름 변경 {prev} -> {current}");
    }

    private void ApplyScore(int value)
    {

    }

    private void ApplyHealth(int value)
    {

    }

    private void ApplyName(FixedString32Bytes value)
    {

    }
}