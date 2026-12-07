using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Tracks carried and deposited scrap. Carried scrap slows the player; Space drops it all.
[RequireComponent(typeof(PlayerController))]
public class PlayerInventory : MonoBehaviour
{
    [SerializeField] int maxCarry = 5;
    [SerializeField] float slowPerPiece = 0.1f;     // 5 pieces = 50% speed
    [SerializeField] Scrap scrapPrefab;             // spawned when scrap is dropped
    [SerializeField] GameObject carriedVisualPrefab; // small piece stacked on the player's back

    public int Carried { get; private set; }
    public int Deposited { get; private set; }
    public int MaxCarry => maxCarry;

    // Fired whenever Carried or Deposited changes (the HUD listens in Phase 4).
    public event Action Changed;
    // Fired with the number of pieces deposited at the station.
    public event Action<int> ScrapDeposited;

    PlayerController controller;
    InputAction dropAction;
    GameObject[] carriedVisuals;
    readonly System.Collections.Generic.List<int> carriedKinds = new(); // which scrap model each carried piece is

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        // The template's "Jump" action is bound to Space; we use it as the drop key.
        dropAction = InputSystem.actions.FindAction("Player/Jump", throwIfNotFound: true);

        carriedVisuals = new GameObject[maxCarry];
        for (int i = 0; i < maxCarry; i++)
        {
            carriedVisuals[i] = Instantiate(carriedVisualPrefab, transform);
            carriedVisuals[i].transform.localPosition = new Vector3(0f, 1.2f + i * 0.3f, -0.2f);
            carriedVisuals[i].SetActive(false);
        }
    }

    void Update()
    {
        if (dropAction.WasPressedThisFrame()) DropAll();
    }

    public bool TryPickUp(int kind = 0)
    {
        if (Carried >= maxCarry) return false;
        carriedKinds.Add(kind);
        Carried++;
        OnCarriedChanged();
        return true;
    }

    public void DepositAll()
    {
        if (Carried == 0) return;
        int amount = Carried;
        Deposited += amount;
        Carried = 0;
        carriedKinds.Clear();
        OnCarriedChanged();
        ScrapDeposited?.Invoke(amount);
    }

    public void DropAll()
    {
        if (Carried == 0) return;
        for (int i = 0; i < Carried; i++)
        {
            // Scatter the pieces in a small arc behind the player.
            float angle = (i - (Carried - 1) / 2f) * 35f;
            Vector3 dir = Quaternion.Euler(0f, angle, 0f) * -transform.forward;
            Vector3 pos = transform.position + dir * 1.8f;
            pos.y = scrapPrefab.transform.position.y;
            Scrap s = Instantiate(scrapPrefab, pos, Quaternion.identity);
            if (s.TryGetComponent(out RandomVariant v)) v.Show(carriedKinds[i]); // drops the same model it was
            s.BlockPickupFor(1f); // so it isn't re-collected the instant it lands
        }
        Carried = 0;
        carriedKinds.Clear();
        OnCarriedChanged();
    }

    void OnCarriedChanged()
    {
        controller.SpeedMultiplier = Mathf.Max(0.1f, 1f - slowPerPiece * Carried);
        for (int i = 0; i < carriedVisuals.Length; i++)
        {
            carriedVisuals[i].SetActive(i < Carried);
            if (i < Carried && carriedVisuals[i].TryGetComponent(out RandomVariant v)) v.Show(carriedKinds[i]);
        }
        Changed?.Invoke();
    }
}
