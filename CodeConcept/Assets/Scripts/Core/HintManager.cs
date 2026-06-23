using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class HintManager : MonoBehaviour
{
    public GameObject hintPanel;
    public TextMeshProUGUI hintText;
    public GameObject[] runes;

    private int hintCount = 0;
    private int maxHint = 2;

    private int showFrame = -1;
    private int closeDelayFrame = 10;

    // =======================
    public void ShowHint()
    {
        if (hintCount >= maxHint)
        {
            ShowPanel("พลังเวทของข้าหมดแล้ว...");
            return;
        }

        GameObject currentRune = GetCurrentRune();

        if (currentRune == null)
        {
            ShowPanel("ไม่พบโจทย์ปัจจุบัน...");
            return;
        }

        if (IsAlreadyAnswered(currentRune))
        {
            ShowPanel("ข้อนี้เจ้าตอบไปแล้ว...");
            return;
        }

        ResetAllOutline();
        HighlightRune(currentRune);

        string hint = GetHintForRune(currentRune);

        ShowPanel(hint);

        hintCount++;
    }

    void ShowPanel(string text)
    {
        hintText.text = text;
        hintPanel.SetActive(true);
        showFrame = Time.frameCount;
    }

    void Update()
    {
        if (!hintPanel.activeSelf) return;

        if (Time.frameCount < showFrame + closeDelayFrame) return;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            CloseHint();
        }
    }

    public void CloseHint()
    {
        hintPanel.SetActive(false);
    }

    void HighlightRune(GameObject rune)
    {
        Outline o = rune.GetComponent<Outline>();
        if (o != null) o.enabled = true;
    }

    void ResetAllOutline()
    {
        foreach (GameObject rune in runes)
        {
            if (rune == null) continue;
            Outline o = rune.GetComponent<Outline>();
            if (o != null) o.enabled = false;
        }
    }
    string GetHintForRune(GameObject rune)
    {
        // บทที่ 1
        RuneData data = rune.GetComponent<RuneData>();
        if (data != null)
        {
            if (data.isPlaced) return "รูนนั้นถูกใช้งานแล้ว...";
            return GetHintByType(data.type);
        }

        RuneQuizCodeTF code = rune.GetComponent<RuneQuizCodeTF>();
        if (code != null)
            return hintCount == 0 ? code.GetHint() : code.GetSmartHint();

        RuneQuizAdvanced adv = rune.GetComponent<RuneQuizAdvanced>();
        if (adv != null) return adv.GetAdvancedHint();

        RuneQuiz quiz = rune.GetComponent<RuneQuiz>();
        if (quiz != null)
        {
            string type = quiz.GetCorrectType();
            return type == "float"
                ? "ข้อนี้มีทศนิยม → float"
                : "ข้อนี้เป็นจำนวนเต็ม → int";
        }

        // บทที่ 2
        DoorItem door = rune.GetComponent<DoorItem>();
        if (door != null) return door.GetHint();

        NestedIfItem nested = rune.GetComponent<NestedIfItem>();
        if (nested != null) return nested.GetHint();

        // บทที่ 3
        IndexQuizItem indexQuiz = rune.GetComponent<IndexQuizItem>();
        if (indexQuiz != null)
            return "ดูค่าที่ตำแหน่ง index ที่โจทย์บอก แล้วหาการ์ดที่มีชื่อตรงกัน";

        ListQuizItem listQuiz = rune.GetComponent<ListQuizItem>();
        if (listQuiz != null)
            return "อ่านโจทย์ว่า Remove อะไร และ Add อะไรที่ index ไหน";

        BugFindItem bugFind = rune.GetComponent<BugFindItem>();
        if (bugFind != null)
            return "เทียบค่าแต่ละบรรทัดกับ Array ที่แสดงอยู่ บรรทัดที่ค่าไม่ตรงคือตัวผิด";

        // บทที่ 4
        StepQuizItem stepQuiz = rune.GetComponent<StepQuizItem>();
        if (stepQuiz != null)
            return "คิดว่าขั้นตอนไหนต้องทำก่อนสุด แล้วกดเรียงตามลำดับ";

        BugStepQuizItem bugStep = rune.GetComponent<BugStepQuizItem>();
        if (bugStep != null)
            return "มี 2 ขั้นตอนที่สลับที่กัน ลองอ่านแล้วจินตนาการว่าลำดับที่ถูกควรเป็นอะไร";

        SortFixQuizItem sortFix = rune.GetComponent<SortFixQuizItem>();
        if (sortFix != null)
            return "กด ▲ หรือ ▼ เพื่อย้ายให้ถูกตำแหน่ง";

        VarTraceQuizItem varTrace = rune.GetComponent<VarTraceQuizItem>();
        if (varTrace != null)
            return "อ่านทีละบรรทัด ค่าจากบรรทัดก่อนส่งต่อมาเสมอ ลองคำนวณทีละขั้น";

        // บทที่ 5
        LoopQuizItem loopQuiz = rune.GetComponent<LoopQuizItem>();
        if (loopQuiz != null)
            return "จำนวนรอบ = HP ÷ Damage ต่อรอบ";

        ChargeQuizItem chargeQuiz = rune.GetComponent<ChargeQuizItem>();
        if (chargeQuiz != null)
            return "นับจำนวนรอบที่ loop จะทำงานจากเงื่อนไข แล้วกดให้ครบจำนวนนั้น";

        BreakQuizItem breakQuiz = rune.GetComponent<BreakQuizItem>();
        if (breakQuiz != null)
            return "กด Attack ให้ครบจำนวนศัตรู แล้วกด Break ก่อนถึงตัวประกัน";

        EnergyQuizItem energyQuiz = rune.GetComponent<EnergyQuizItem>();
        if (energyQuiz != null)
            return "คำนวณทีละบรรทัด: บรรทัดแรกกำหนดค่าเริ่มต้น แล้วค่อยบวกหรือลบตามลูป";

        return "ข้าไม่มีคำใบ้สำหรับข้อนี้...";
    }
    bool IsAlreadyAnswered(GameObject rune)
    {
        RuneData data = rune.GetComponent<RuneData>();
        if (data != null && data.isPlaced) return true;

        RuneQuiz quiz = rune.GetComponent<RuneQuiz>();
        if (quiz != null && quiz.IsAnswered()) return true;

        RuneQuizAdvanced adv = rune.GetComponent<RuneQuizAdvanced>();
        if (adv != null && adv.IsAnswered()) return true;

        RuneQuizCodeTF code = rune.GetComponent<RuneQuizCodeTF>();
        if (code != null && code.IsAnswered()) return true;

        DoorItem door = rune.GetComponent<DoorItem>();
        if (door != null && door.IsAnswered()) return true;

        NestedIfItem nested = rune.GetComponent<NestedIfItem>();
        if (nested != null && nested.IsAnswered()) return true;

        IndexQuizItem indexQuiz = rune.GetComponent<IndexQuizItem>();
        if (indexQuiz != null && indexQuiz.IsAnswered()) return true;

        BugFindItem bugFind = rune.GetComponent<BugFindItem>();
        if (bugFind != null && bugFind.IsAnswered()) return true;

        StepQuizItem stepQuiz = rune.GetComponent<StepQuizItem>();
        if (stepQuiz != null && stepQuiz.IsFinished()) return true;

        BugStepQuizItem bugStep = rune.GetComponent<BugStepQuizItem>();
        if (bugStep != null && bugStep.IsAnswered()) return true;

        SortFixQuizItem sortFix = rune.GetComponent<SortFixQuizItem>();
        if (sortFix != null && sortFix.IsAnswered()) return true;

        VarTraceQuizItem varTrace = rune.GetComponent<VarTraceQuizItem>();
        if (varTrace != null && varTrace.IsAnswered()) return true;

        LoopQuizItem loopQuiz = rune.GetComponent<LoopQuizItem>();
        if (loopQuiz != null && loopQuiz.IsAnswered()) return true;

        ChargeQuizItem chargeQuiz = rune.GetComponent<ChargeQuizItem>();
        if (chargeQuiz != null && chargeQuiz.IsFinished()) return true;

        EnergyQuizItem energyQuiz = rune.GetComponent<EnergyQuizItem>();
        if (energyQuiz != null && energyQuiz.IsAnswered()) return true;

        return false;
    }
    string GetHintByType(string type)
    {
        switch (type)
        {
            case "int": return "จำนวนเต็ม... ไม่มีเศษส่วน เช่น 1, 42, -5";
            case "float": return "พลังนี้มีจุดทศนิยม... เช่น 3.14, 9.5";
            case "char": return "ตัวอักษรเดี่ยวถูกล้อมด้วย ' ' เช่น 'A'";
            case "string": return "ข้อความจะถูกครอบด้วย \" \" เช่น \"Fire\"";
            case "bool": return "มีเพียง true หรือ false เท่านั้น...";
        }
        return "";
    }
    GameObject GetCurrentRune()
    {
        foreach (GameObject rune in runes)
        {
            if (rune == null) continue;

            if (!IsAlreadyAnswered(rune))
            {
                return rune;
            }
        }

        return null;
    }
}