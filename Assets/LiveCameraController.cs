using UnityEngine;
using UnityEngine.UI;

public class LiveCameraController : MonoBehaviour
{
    public RawImage liveView;
    public RawImage photoPreview;
    public AspectRatioFitter aspect;
    public bool useFrontCamera = false;

    private WebCamTexture camTexture;

    void Start()
    {
        StartCamera();
    }

    public void StartCamera()
    {
        if (WebCamTexture.devices.Length == 0)
        {
            Debug.Log("No camera detected.");
            return;
        }

        // pick camera
        int index = 0;
        if (useFrontCamera)
        {
            for (int i = 0; i < WebCamTexture.devices.Length; i++)
            {
                if (WebCamTexture.devices[i].isFrontFacing)
                {
                    index = i;
                    break;
                }
            }
        }

        camTexture = new WebCamTexture(WebCamTexture.devices[index].name, 1280, 720, 30);
        liveView.texture = camTexture;
        aspect.aspectRatio = (float)camTexture.width / camTexture.height;

        camTexture.Play();
    }

    public void TakePhoto()
    {
        if (camTexture == null || !camTexture.isPlaying) return;

        // Create a Texture2D with camera frame
        Texture2D snap = new Texture2D(camTexture.width, camTexture.height);
        snap.SetPixels(camTexture.GetPixels());
        snap.Apply();

        // Show in preview box
        photoPreview.texture = snap;
        photoPreview.gameObject.SetActive(true);
    }
}