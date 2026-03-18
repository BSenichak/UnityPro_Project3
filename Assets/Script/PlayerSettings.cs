using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;
using Photon.Realtime;
using ExitGames.Client.Photon;
using TMPro;

public class PlayerSettings : MonoBehaviourPunCallbacks
{
    [SerializeField] int health = 100;
    int maxHealth;
    [SerializeField] Slider healthBar;
    PhotonView pv;
    [SerializeField] TMP_Text resultText;

    GameNetworkManager gameManager;

    const byte GAME_IS_WIN = 0;

    private void Awake()
    {
        pv = GetComponentInParent<PhotonView>();
        gameManager = GetComponentInParent<GameNetworkManager>();
    }

    void OnNetworkEventCome(EventData obj)
    {
        if(obj.Code == GAME_IS_WIN)
        {
            if (!pv.IsMine) return;
            gameManager.OnGameWin.Invoke();
        }
    }

    private void OnEnable()
    {
        PhotonNetwork.NetworkingClient.EventReceived += OnNetworkEventCome;
    }

    private void OnDisable()
    {
        PhotonNetwork.NetworkingClient.EventReceived -= OnNetworkEventCome;
    }

    void SendWinEvent()
    {
        object[] datas = null;
        PhotonNetwork.RaiseEvent(GAME_IS_WIN, datas, RaiseEventOptions.Default, SendOptions.SendUnreliable);
    }

    private void Start()
    {
        maxHealth = health;
        healthBar.maxValue = maxHealth;
        healthBar.value = health;
    }

    [PunRPC]
    public void UpdateHealth(int value)
    {
        health -= value;

        if(health <= 0 )
        {
            if (!pv.IsMine) return;
            SendWinEvent();
            gameManager.OnGameOver.Invoke();
            resultText.text = "You Looser!";
        }
        healthBar.value = health;
    }

    public void TakeDamage(int damage)
    {
        pv.RPC(nameof(UpdateHealth), RpcTarget.All, damage);
    }

}
