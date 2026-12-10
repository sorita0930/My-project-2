using UnityEngine;

public class ItemClick : MonoBehaviour
{
    public StageManager stageManager;

    private void Start()
    {
        Debug.Log("ItemClickが起動");
    }
    
    private void OnMouseDown()
    {
        Debug.Log("faceがクリックされた");

        //次のステージに進む
        //見つけたアイテムをStageManagerに伝える
        stageManager.FoundItem(gameObject);
    }

}
