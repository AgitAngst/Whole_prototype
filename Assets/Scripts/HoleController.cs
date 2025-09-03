using UnityEngine;

public class HoleController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;          // скорость движения
    public float boundary = 5f;           // ограничение по полю

    [Header("Growth")]
    public float growthStep = 0.1f;       // насколько увеличивается при проглатывании
    public int objectsToGrow = 3;         // после скольких объектов рост
    private int eatenCount = 0;

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        MoveHole();
    }

    void MoveHole()
    {
#if UNITY_EDITOR
        // управление мышью в редакторе
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 dir = new Vector3(h, 0, v);
        transform.Translate(dir * moveSpeed * Time.deltaTime);
#else
        // управление тачем на телефоне
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            Vector3 pos = cam.ScreenToWorldPoint(new Vector3(t.position.x, t.position.y, 10f));
            Vector3 target = new Vector3(pos.x, transform.position.y, pos.z);
            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
        }
#endif

        // ограничиваем движение по полю
        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, -boundary, boundary);
        p.z = Mathf.Clamp(p.z, -boundary, boundary);
        transform.position = p;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Eatable"))
        {
            Destroy(other.gameObject);  // проглатываем объект
            eatenCount++;

            if (eatenCount >= objectsToGrow)
            {
                Grow();
                eatenCount = 0;
            }
        }
    }

    void Grow()
    {
        transform.localScale += Vector3.one * growthStep;
    }
}
