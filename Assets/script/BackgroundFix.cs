using UnityEngine;

public class BackgroundFit : MonoBehaviour
{
    public Camera cam;
    public bool keepAspect = true;   // true = fill the screen and crop the extra, false = stretch

    private void Update()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;
        transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y, transform.position.z);

        // Size of the camera's view at the background's distance
        float dist = Mathf.Abs(transform.position.z - cam.transform.position.z);
        float viewH = cam.orthographic
            ? cam.orthographicSize * 2f
            : 2f * dist * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float viewW = viewH * cam.aspect;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Texture tex = null;

        if (sr == null)
        {
            Renderer r = GetComponent<Renderer>();
            if (r != null && r.sharedMaterial != null)
                tex = r.sharedMaterial.mainTexture;
        }

        // The picture's own width / height
        float imgAspect = viewW / viewH;
        if (sr != null && sr.sprite != null)
            imgAspect = sr.sprite.bounds.size.x / sr.sprite.bounds.size.y;
        else if (tex != null)
            imgAspect = (float)tex.width / tex.height;

        float w = viewW;
        float h = viewH;

        if (keepAspect)
        {
            if (viewW / viewH > imgAspect) h = viewW / imgAspect;   // screen is wider
            else w = viewH * imgAspect;                              // screen is taller
        }

        if (sr != null && sr.sprite != null)
            transform.localScale = new Vector3(w / sr.sprite.bounds.size.x, h / sr.sprite.bounds.size.y, 1f);
        else
            transform.localScale = new Vector3(w, h, 1f);   // a Quad is 1 x 1
    }
}