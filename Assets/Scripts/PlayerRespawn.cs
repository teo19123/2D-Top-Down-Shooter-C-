using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

[RequireComponent(typeof(PlayerMovement), typeof(Rigidbody2D))]
public class PlayerRespawn : MonoBehaviour
{
    public Text counter;
    public CinemachineCamera playerCamera;
    [Min(0)] public float delay = 0.3f;
    public int Deaths { get; private set; }
    public bool IsDead { get; private set; }
    public Vector3 SpawnPoint { get; private set; }
    Rigidbody2D body;
    PlayerMovement movement;
    PlayerInput input;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();
        input = GetComponent<PlayerInput>();
        SpawnPoint = transform.position;
        UpdateCounter();
    }

    public void SetCheckpoint(Vector3 point)
    {
        if (!IsDead) SpawnPoint = point;
    }

    void UpdateCounter()
    {
        if (counter) counter.text = $"Deaths: {Deaths}";
    }

    public void Die()
    {
        if (IsDead) return;
        IsDead = true;
        Deaths++;
        UpdateCounter();
        StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        if (input) input.DeactivateInput();
        movement.enabled = false;
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0;
        body.simulated = false;
        yield return new WaitForSeconds(delay);
        transform.position = SpawnPoint;
        body.position = SpawnPoint;
        body.simulated = true;
        if (playerCamera) playerCamera.PreviousStateIsValid = false;
        movement.enabled = true;
        IsDead = false;
        if (input) input.ActivateInput();
    }
}
