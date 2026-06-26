using UnityEngine;
using Unity.Netcode;
using Unity.VisualScripting;
using Unity.Collections;


public class Scoreboard : NetworkBehaviour
{
    private NetworkList<ScoreEntry> entries;


    private void Awake()
    {
        entries = new ();
    }

    public override void OnNetworkSpawn()
    {
        entries.OnListChanged += OnEntriesChanged;
    }

    public override void OnNetworkDespawn()
    {
        entries.OnListChanged -= OnEntriesChanged;
    }

    private void OnClientConnected(ulong clientId)
    {
        
    }

    private void AddEntryForClient(ulong clientId)
    {
        for( int i = 0; i < entries.Count; ++i)
        {
            if (entries[i].clientId == clientId)
                return;
        }

        var entry = new ScoreEntry
        {
            clientId = clientId,
            name = new FixedString32Bytes($"Player {clientId}"),
            score = 0
        };

        entries.Add(entry);
    }

    private void OnEntriesChanged(NetworkListEvent<ScoreEntry> changedEvent)
    {
        Debug.Log($"[Scoreboard] {changedEvent.Type} -> {entries.Count}");
        RedrawAll();
    }

    private void RedrawAll()
    {
        for (int i = 0; i <entries.Count; i++)
        {
            Debug.Log($"{entries[i].clientId} / {entries[i].name} / {entries[i].score}");
        }
    }

}


