using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    public static Enemy instance;
    [SerializeField] private GameObject panel;

    public Transform[] points;
    public float speed = 1f;

    public float speedIncrease = 0.5f;
    public int scoreInterval = 10;

    public Transform target;

    private int index = 0;
    private bool isChasing = false;
    private int currentLevel = 0;
    public AudioClip end;
    public AudioSource audioSource;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        target = points[index];
        panel.SetActive(false);
    }

    void Update()
    {
        if (scoremanger.instance != null)
        {
            int newLevel = scoremanger.instance.Score / scoreInterval;

            if (newLevel > currentLevel)
            {
                currentLevel = newLevel;
                speed += speedIncrease;
            }
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (!isChasing && Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            index++;

            if (index >= points.Length)
                index = 0;

            target = points[index];
        }
    }

    public void Chase(Transform player)
    {
        isChasing = true;
        target = player;
    }

    public void BackToPatrol()
    {
        isChasing = false;
        target = points[index];
    }

   async void OnCollisionEnter2D(Collision2D other)
{
    if (other.gameObject.CompareTag("Me"))
    {
        audioSource.PlayOneShot(end);
        panel.SetActive(true);

        await System.Threading.Tasks.Task.Delay(1000);
        audioSource.enabled = false;
    }
}
}