using UnityEngine;
using UnityEngine.InputSystem;
public class LevelSaveTester : MonoBehaviour
{
    private void Update()
    {
        //Space - print save data
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Debug.Log("Current Score: " + SaveManager.Instance.ActiveSaveData.Score);
        }
        
        // Q key - Save
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            SaveManager.Instance.Save();
        }
        // W key - Load
        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            SaveManager.Instance.Load();

        }
        // E key - increase score
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            SaveManager.Instance.ActiveSaveData.Score += 1;

        }
        // R key - reset score
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            SaveManager.Instance.ResetSave();
            Debug.Log("Score Reset");
        }
    }
}
