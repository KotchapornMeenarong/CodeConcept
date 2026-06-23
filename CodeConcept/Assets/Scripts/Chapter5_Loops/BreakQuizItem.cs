using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BreakQuizItem : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI statusText;
    public Button btnAttack;
    public Button btnBreak;

    [Header("Enemy Slots — ลาก Image 5 ช่อง")]
    public Image[] entitySlots;

    [Header("Sprites")]
    public Sprite spriteEnemy;
    public Sprite spriteHostage;
    public Sprite spriteHostageHappy;
    public Sprite spriteHostageCry;
    public Sprite spriteDefeated;

    [Header("Colors")]
    public Color colorNormal = Color.white;
    public Color colorCorrect = Color.green;
    public Color colorWrong = Color.red;

    [Header("Manager")]
    public GameManager gameManager;

    private int hostageIndex;
    private int currentIndex = 0;

    private bool finished = false;
    private bool scored = false;

    private Image hostageImage;

    void Start()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        GenerateQuestion();

        btnAttack.onClick.AddListener(OnAttack);
        btnBreak.onClick.AddListener(OnBreak);
    }
    void GenerateQuestion()
    {
        hostageIndex = Random.Range(0, 5);

        questionText.text =
        "Attack enemies, then Break!" + "\n" +
        "Enemies ahead: 5" + "\n" +
        "Hostage at position " + (hostageIndex + 1) + "!";

        for (int i = 0; i < entitySlots.Length; i++)
        {
            entitySlots[i].gameObject.SetActive(true);
            entitySlots[i].color = colorNormal;

            if (i == hostageIndex)
            {
                entitySlots[i].sprite = spriteHostage;

                hostageImage = entitySlots[i];
            }
            else
            {
                entitySlots[i].sprite = spriteEnemy;
            }
        }

        UpdateStatus();
    }
    void OnAttack()
    {
        if (finished) return;

        if (currentIndex == hostageIndex)
        {
            finished = true;

            btnAttack.interactable = false;
            btnBreak.interactable = false;

            if (hostageImage != null &&
                spriteHostageCry != null)
            {
                hostageImage.sprite =
                    spriteHostageCry;
            }

            for (int i = hostageIndex + 1;
                 i < entitySlots.Length;
                 i++)
            {
                entitySlots[i].color = colorWrong;
            }

            btnAttack.image.color = colorWrong;

            if (statusText != null)
            {
                statusText.text =
                    "You attacked the hostage!";
            }

            if (!scored)
            {
                scored = true;

                gameManager.LoseHeart(gameObject);
            }

            return;
        }

        if (spriteDefeated != null)
        {
            entitySlots[currentIndex].sprite =
                spriteDefeated;
        }

        entitySlots[currentIndex].color =
            new Color(0.5f, 0.5f, 0.5f);

        currentIndex++;

        UpdateStatus();
    }
    void OnBreak()
    {
        if (finished) return;

        finished = true;

        btnAttack.interactable = false;
        btnBreak.interactable = false;

        if (currentIndex == hostageIndex)
        {
            if (hostageImage != null &&
                spriteHostageHappy != null)
            {
                hostageImage.sprite =
                    spriteHostageHappy;
            }

            btnBreak.image.color = colorCorrect;

            if (statusText != null)
            {
                statusText.text =
                    "Hostage rescued successfully!";
            }

            if (!scored)
            {
                scored = true;

                gameManager.CheckAnswerCorrect(gameObject);
            }
        }
        else
        {
            if (hostageImage != null &&
                spriteHostageCry != null)
            {
                hostageImage.sprite =
                    spriteHostageCry;
            }

            btnBreak.image.color = colorWrong;

            for (int i = currentIndex;
                 i < entitySlots.Length;
                 i++)
            {
                if (i != hostageIndex)
                    entitySlots[i].color =
                        colorWrong;
            }

            if (statusText != null)
            {
                statusText.text =
                    "Broke too early!";
            }

            if (!scored)
            {
                scored = true;

                gameManager.LoseHeart(gameObject);
            }
        }
    }
    void UpdateStatus()
    {
        if (statusText == null) return;

        statusText.text =
            "Current Position : " + currentIndex;
    }
}