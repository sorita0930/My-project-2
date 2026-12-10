using UnityEngine;
using TMPro;

public class StageManager : MonoBehaviour
{
    public Sprite[] stageImages;
    public SpriteRenderer background;

    public GameObject[] faces;

    public GameObject startPanel;
    public GameObject gameOverPanel;
    public GameObject clearPanel;
    public GameObject[] stageClearPanels;

    public Vector3[] facePositions;
    public Vector3[] faceRotations;

    public int currentStage = 0;
    public int roundNumber = 1;
    public int foundCount = 0;

    //制限時間の設定
    public float timeLimit = 60f;
    private float remainingTime;
    private bool isPlaying = false;

    //残り時間を表示
    public TMP_Text timerText;

    void Start()
    {
        startPanel.SetActive(true);
        gameOverPanel.SetActive(false);
        clearPanel.SetActive(false);

        //タイトル画面ではFaceを非表示
        foreach(GameObject face in faces)
        {
            face.SetActive(false);
        }

        foreach(GameObject panel in stageClearPanels)
        {
            panel.SetActive(false);
        }
    }

    private void Update()
    {
        if (!isPlaying)
        {
            return;
        }

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0)
        {
            remainingTime = 0;
            isPlaying = false;

            //時間切れになったらFaceを非表示
            foreach (GameObject face in faces) 
            {
                face.SetActive(false);
            }
            timerText.gameObject.SetActive(false);

            gameOverPanel.SetActive(true);
        }

        timerText.text = "" + Mathf.CeilToInt(remainingTime);
    }

    void SetupStage()
    {
        background.sprite = stageImages[currentStage];

        faces[0].transform.position = facePositions[currentStage];
        faces[0].transform.eulerAngles = faceRotations[currentStage];

        int faceCount = GetFaceCount();

        Debug.Log("周回数：" + roundNumber);
        Debug.Log("表示するFaseの数：" + faceCount);

        for(int i = 0; i < faces.Length; i++)
        {
            faces[i].SetActive(i < faceCount);

            Debug.Log(faces[i].name + "の状態：" + faces[i].activeSelf);
        }
        foundCount = 0;
    }

    int GetFaceCount()
    {
        if (roundNumber <= 3)
        {
            return roundNumber;
        }
        return 5 + currentStage;
    }

    public void NextStage()
    {
        currentStage++;

        //最後の画像まで進んだか確認
        if (currentStage >= stageImages.Length)
        {
            Debug.Log(roundNumber+"週目クリア！");

            if (roundNumber >= 4)
            {
                currentStage = stageImages.Length - 1;
                Debug.Log("全ステージクリア");
                return;
            }
            currentStage = 0;
            roundNumber++;

            Debug.Log("次は" + roundNumber + "週目");

            if (roundNumber >= 4)
            {
                isPlaying = false;
                timerText.gameObject.SetActive(false);
            }
            else
            {
                //1～3週目は制限時間をリセット
                remainingTime = timeLimit;
                timerText.text = "" + Mathf.CeilToInt(remainingTime);
                timerText.gameObject.SetActive(true);
            }
        }

        //4-6になったらタイマーを非表示
        if (roundNumber == 4 && currentStage == 5)
        {
            timerText.gameObject.SetActive(false);
        }

        SetupStage();
    }

    public void FoundItem(GameObject clickedItem)
    {
        clickedItem.SetActive(false);
        foundCount++;

        Debug.Log("見つけた数：" + foundCount);

        if (foundCount >= GetFaceCount())
        {
            if (roundNumber <= 3 && currentStage == 5) 
            {
                isPlaying = false;

                stageClearPanels[roundNumber - 1].SetActive(true);

                Debug.Log(roundNumber + "週目クリア");
                return;
            }

            if (roundNumber == 4 && currentStage == 5)
            {
                isPlaying = false;
                clearPanel.SetActive(true);

                Debug.Log("ゲームクリア");
                return;
            }

            NextStage();
        }
    }

    public void BeginGame()
    {
        startPanel.SetActive(false);

        currentStage = 0;
        roundNumber = 1;
        foundCount = 0;

        timerText.gameObject.SetActive(true);

        remainingTime = timeLimit;
        isPlaying = true;

        SetupStage();
    }

    public void ReturnToTitle()
    {
        gameOverPanel.SetActive(false);
        startPanel.SetActive(true);
    }

    public void ContinueAfterStageClear()
    {
        stageClearPanels[roundNumber - 1].SetActive(false);

        isPlaying = true;
        NextStage();
    }

}