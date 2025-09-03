using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Prefabs to Spawn")]
    public GameObject[] eatablePrefabs; // сюда добавь префабы (кубы, стулья и т.п.)

    [Header("Spawn Settings")]
    public int objectCount = 20;        // сколько объектов спавнить
    public Vector2 spawnArea = new Vector2(8f, 8f); // размер поля

    [Header("Object Scale")]
    public Vector2 scaleRange = new Vector2(0.5f, 2f); // рандомный размер объектов

    void Start()
    {
        SpawnObjects();
    }

    void SpawnObjects()
    {
        for (int i = 0; i < objectCount; i++)
        {
            // выбираем случайный префаб
            GameObject prefab = eatablePrefabs[Random.Range(0, eatablePrefabs.Length)];

            // случайная позиция в пределах поля
            Vector3 pos = new Vector3(
                Random.Range(-spawnArea.x, spawnArea.x),
                0.5f, // чтобы стояло над плоскостью
                Random.Range(-spawnArea.y, spawnArea.y)
            );

            // создаём объект
            GameObject obj = Instantiate(prefab, pos, Quaternion.identity);

            // задаём случайный размер
            float scale = Random.Range(scaleRange.x, scaleRange.y);
            obj.transform.localScale = Vector3.one * scale;

            // даём тег, чтобы "дыра" могла съесть
            obj.tag = "Eatable";

            // добавляем коллайдер и rigidbody (если их нет)
            if (!obj.GetComponent<Collider>())
                obj.AddComponent<BoxCollider>();

            if (!obj.GetComponent<Rigidbody>())
            {
                Rigidbody rb = obj.AddComponent<Rigidbody>();
                rb.useGravity = true;
                rb.mass = scale; // масса зависит от размера
            }
        }
    }
}
