using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FillSceneWithAssets : MonoBehaviour
{
    public RawImage imageUI;
    public TextMeshProUGUI messageText;
    
    [System.Serializable]
    public class Config
    {
        public string message;
    }

    void Start()
    {
        StartCoroutine(LoadContent());
    }

    IEnumerator LoadContent()
    {
        // Load JSON config
        string configPath = Path.Combine(Application.streamingAssetsPath, "config.json");
        string json;

#if UNITY_ANDROID && !UNITY_EDITOR
        using (var request = UnityEngine.Networking.UnityWebRequest.Get(configPath))
        {
            yield return request.SendWebRequest();
            json = request.downloadHandler.text;
        }
#else
        json = File.ReadAllText(configPath);
        yield return null; // brief yield for consistency
#endif

        var config = JsonUtility.FromJson<Config>(json);
        messageText.text = config.message;

        // Load the image
        string imagePath = Path.Combine(Application.streamingAssetsPath, "picture.png");
        Texture2D tex = new Texture2D(2, 2);

#if UNITY_ANDROID && !UNITY_EDITOR
        using (var request = UnityEngine.Networking.UnityWebRequestTexture.GetTexture(imagePath))
        {
            yield return request.SendWebRequest();
            tex = ((UnityEngine.Networking.DownloadHandlerTexture)request.downloadHandler).texture;
        }
#else
        byte[] bytes = File.ReadAllBytes(imagePath);
        tex.LoadImage(bytes);
        yield return null;
#endif

        imageUI.texture = tex;

        // ✅ explicit end for IEnumerator
        yield break;
    }
}
