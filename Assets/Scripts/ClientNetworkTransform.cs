using Unity.Netcode;
using UnityEngine;

public class ClientNetworkTransform : NetworkBehaviour
{
    [SerializeField] private float velocityExtrapolationSpeed;
    [SerializeField] private float positionErrorThreshhold;
    [SerializeField] private float positionErrorCorrectionLerp;

    private Rigidbody2D rb;

    private Vector2 estimatedPosition;
    private Vector2 networkPosition;
    private Vector2 networkVelocity;
    private float lastUpdateTime;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (IsOwner)
        {
            SendPositionToServerRpc(rb.position, rb.velocity);
        }
        else
        {
            ExtrapolateMovementFromPreviousData();
        }
    }

    private void ExtrapolateMovementFromPreviousData()
    {
        estimatedPosition = networkPosition + networkVelocity * (NetworkTime() - lastUpdateTime);

        Vector2 positionError = estimatedPosition - rb.position;
        if(positionError.magnitude > positionErrorThreshhold)
        {
            rb.position = Vector3.Lerp(rb.position, networkPosition, positionErrorCorrectionLerp);
        }
        positionError = estimatedPosition - rb.position;
        rb.velocity = networkVelocity + positionError * velocityExtrapolationSpeed;
    }

    private float NetworkTime()
    {
        return NetworkManager.Singleton.ServerTime.TimeAsFloat;
    }

    [ServerRpc(RequireOwnership = true)]
    private void SendPositionToServerRpc(Vector2 position, Vector2 velocity)
    {
        networkPosition = position;
        networkVelocity = velocity;
        SendPositionToClientRpc(position, velocity, NetworkTime());
    }

    [ClientRpc]
    private void SendPositionToClientRpc(Vector2 position, Vector2 velocity, float serverTime)
    {
        if (IsOwner)
        {
            return;
        }

        networkPosition = position;
        networkVelocity = velocity;
        lastUpdateTime = serverTime;
    }

    [ServerRpc(RequireOwnership = true)]
    public void TeleportPositionToServerRpc(Vector2 position)
    {
        TeleportPositionToClientRpc(position);
    }

    [ClientRpc]
    private void TeleportPositionToClientRpc(Vector2 position)
    {
        if (IsOwner)
        {
            return;
        }

        rb.position = position;
        rb.velocity = Vector2.zero;

        networkPosition = position;
        networkVelocity = Vector2.zero;
    }
}
