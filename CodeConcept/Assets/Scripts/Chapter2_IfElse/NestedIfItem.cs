using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NestedIfItem : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI questionText;
    public Button btnHeal;
    public Button btnAttack;
    public Button btnFlee;

    [Header("Character")]
    public Image characterImage;
    public Sprite spriteIdle;
    public Sprite spriteHeal;
    public Sprite spriteAttack;
    public Sprite spriteFlee;

    [Header("Mode")]
    public bool useMultiCondition = false;

    [Header("Feedback Colors")]
    public Color colorCorrect = Color.green;
    public Color colorWrong = Color.red;
    public Color colorHint = Color.black;

    private enum Result { Heal, Attack, Flee }
    private Result correctResult;

    private int manaVal, manaThreshold;
    private int hpVal, hpThreshold;
    private string manaOp, hpOp;
    private string logicOp;

    private bool answered = false;
    private GameManager gameManager;

    public void Setup(GameManager gm)
    {
        gameManager = gm;
        GenerateQuestion();
        ResetVisual();

        btnHeal.onClick.RemoveAllListeners();
        btnAttack.onClick.RemoveAllListeners();
        btnFlee.onClick.RemoveAllListeners();

        btnHeal.onClick.AddListener(() => Answer(Result.Heal));
        btnAttack.onClick.AddListener(() => Answer(Result.Attack));
        btnFlee.onClick.AddListener(() => Answer(Result.Flee));
    }
    void GenerateQuestion()
    {
        manaVal = Random.Range(1, 15);
        hpVal = Random.Range(1, 15);
        manaThreshold = Random.Range(1, 15);
        hpThreshold = Random.Range(1, 15);

        string[] compOps = { ">", ">=", "<", "<=" };
        manaOp = compOps[Random.Range(0, compOps.Length)];
        hpOp = compOps[Random.Range(0, compOps.Length)];

        bool manaPass = Evaluate(manaVal, manaThreshold, manaOp);
        bool hpPass = Evaluate(hpVal, hpThreshold, hpOp);

        if (useMultiCondition)
        {
            logicOp = Random.value > 0.5f ? "&&" : "||";

            bool condResult = logicOp == "&&"
                ? (manaPass && hpPass)
                : (manaPass || hpPass);

            Result[] allResults = { Result.Heal, Result.Attack, Result.Flee };

            Result ifResult = allResults[Random.Range(0, allResults.Length)];

            Result elseResult;
            do { elseResult = allResults[Random.Range(0, allResults.Length)]; }
            while (elseResult == ifResult);

            correctResult = condResult ? ifResult : elseResult;

            questionText.text =
                "mana = " + manaVal + ",  hp = " + hpVal + "\n\n" +
                "if (mana " + manaOp + " " + manaThreshold +
                " " + logicOp + " hp " + hpOp + " " + hpThreshold + ")\n" +
                "    → " + GetResultText(ifResult) + "\n" +
                "else\n" +
                "    → " + GetResultText(elseResult);
        }
        else
        {
            if (manaPass)
                correctResult = hpPass ? Result.Heal : Result.Attack;
            else
                correctResult = Result.Flee;

            questionText.text =
                "mana = " + manaVal + ",  hp = " + hpVal + "\n" +
                "if (mana " + manaOp + " " + manaThreshold + ")\n" +
                "    if (hp " + hpOp + " " + hpThreshold + ")\n" +
                "        → Heal\n" +
                "    else\n" +
                "        → Attack\n" +
                "else\n" +
                "    → Run away!";
        }
    }
    string GetResultText(Result r)
    {
        switch (r)
        {
            case Result.Heal: return "Heal";
            case Result.Attack: return "Attack";
            case Result.Flee: return "Run away!";
        }
        return "";
    }
    bool Evaluate(int a, int b, string op)
    {
        switch (op)
        {
            case ">": return a > b;
            case ">=": return a >= b;
            case "<": return a < b;
            case "<=": return a <= b;
            case "==": return a == b;
        }
        return false;
    }
    void Answer(Result chosen)
    {
        if (answered) return;
        answered = true;

        btnHeal.interactable = false;
        btnAttack.interactable = false;
        btnFlee.interactable = false;

        ChangeCharacterSprite(correctResult);

        Button chosenBtn = GetButton(chosen);
        Button correctBtn = GetButton(correctResult);

        if (chosen == correctResult)
        {
            chosenBtn.image.color = colorCorrect;
            gameManager.CheckAnswerCorrect(gameObject);
        }
        else
        {
            chosenBtn.image.color = colorWrong;
            correctBtn.image.color = colorHint;
            gameManager.LoseHeart(gameObject);
        }
    }
    void ChangeCharacterSprite(Result result)
    {
        if (characterImage == null) return;

        switch (result)
        {
            case Result.Heal:
                if (spriteHeal != null) characterImage.sprite = spriteHeal; break;
            case Result.Attack:
                if (spriteAttack != null) characterImage.sprite = spriteAttack; break;
            case Result.Flee:
                if (spriteFlee != null) characterImage.sprite = spriteFlee; break;
        }
    }

    Button GetButton(Result r)
    {
        switch (r)
        {
            case Result.Heal: return btnHeal;
            case Result.Attack: return btnAttack;
            case Result.Flee: return btnFlee;
        }
        return btnHeal;
    }

    void ResetVisual()
    {
        btnHeal.interactable = true;
        btnAttack.interactable = true;
        btnFlee.interactable = true;

        btnHeal.image.color = Color.white;
        btnAttack.image.color = Color.white;
        btnFlee.image.color = Color.white;

        if (characterImage != null && spriteIdle != null)
            characterImage.sprite = spriteIdle;

        answered = false;
    }
    public string GetHint()
    {
        bool manaPass = Evaluate(manaVal, manaThreshold, manaOp);
        bool hpPass = Evaluate(hpVal, hpThreshold, hpOp);

        if (useMultiCondition)
        {
            string manaStr = "mana " + manaOp + " " + manaThreshold + " = " + (manaPass);
            string hpStr = "hp " + hpOp + " " + hpThreshold + " = " + (hpPass);

            bool result = logicOp == "&&"
                ? (manaPass && hpPass)
                : (manaPass || hpPass);

            return manaStr + "  " + logicOp + "  " + hpStr +
                   "  →  " + GetResultText(correctResult);
        }
        else
        {
            if (!manaPass)
                return "mana " + manaOp + " " + manaThreshold + " → Run away!";

            return "mana →  hp " + hpOp + " " + hpThreshold +
                   " → " + (hpPass) +
                   "  →  " + GetResultText(correctResult);
        }
    }

    public bool IsAnswered() => answered;
}