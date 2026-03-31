using UnityEngine;

public class BladeTouch : MonoBehaviour
{
    public TrailRenderer bladeTrail;

    private float zOffset = 10f;

    private Collider2D bladeCollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bladeTrail.emitting = false;
        bladeCollider = GetComponent<Collider2D>();
        bladeCollider.enabled = false; // Inizialmente disattiviamo il collider per non tagliare quando non serve
    }

    // Update is called once per frame
    void Update()
    {
        if ( Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if ( touch.phase == TouchPhase.Began)
            {
                StartCutting(touch.position);
                bladeTrail.emitting = true;
            }
            else if (touch.phase == TouchPhase.Moved)
            {
                UpdateCutting(touch.position);
            }
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                StopCutting();
                bladeTrail.emitting = false;
            }
        }
        else if ( Input.GetMouseButtonDown(0))
        {
            StartCutting(Input.mousePosition);
        }
        else if (Input.GetMouseButton(0))
        {
            UpdateCutting(Input.mousePosition);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            StopCutting();
        }


    }

    void StartCutting(Vector2 touchPos)
    {
        bladeTrail.Clear(); // Pulisce linee vecchie rimaste a schermo
        bladeTrail.emitting = true;
        UpdateCutting(touchPos);
        bladeCollider.enabled = true; // Attiva il collider per iniziare a tagliare
    }

    void UpdateCutting(Vector2 touchPos)
    {
        // Magia! Convertiamo i pixel del touch in coordinate 3D/2D di Unity
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(touchPos.x, touchPos.y, zOffset));

        // Spostiamo il nostro GameObject (la lama) dove si trova il dito
        transform.position = worldPos;
    }

    void StopCutting()
    {
        // Quando alziamo il dito, smettiamo di disegnare la scia
        bladeTrail.emitting = false;
        bladeCollider.enabled = false; // Disattiva il collider per non tagliare quando non serve
    }
}
