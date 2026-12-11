using UnityEngine;

public class Hide : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public int hideCooldown = 3;

    private float deltaTime = 0f;
    private float blinkTimer = 0f;
    private bool isVisible = true;
    private bool isVisibleBliker = true;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        deltaTime += Time.deltaTime;
        if (deltaTime > hideCooldown - 1f)
        {
            blinkTimer += Time.deltaTime;

            // A hátralévő idő alapján egyre gyorsabb villogás
            float remainingTime = hideCooldown - deltaTime;
            float blinkInterval = Mathf.Max(0.05f, remainingTime * 0.3f);

            if (blinkTimer >= blinkInterval)
            {
                isVisibleBliker = !isVisibleBliker;
                BlinkObject(isVisibleBliker);
                blinkTimer = 0f;
            }
        }


        if (deltaTime >= hideCooldown)
        {
            isVisible = !isVisible;
            HideObject(isVisible);

            deltaTime = 0f;
            blinkTimer = 0f;
        }
    }
    private void HideObject(bool bEnable) {

        SpriteRenderer[] renderers = GetComponents<SpriteRenderer>();
        foreach (SpriteRenderer renderer in renderers){
            renderer.enabled = bEnable;
        }

        BoxCollider2D[] boxColliders = GetComponents<BoxCollider2D>();
        foreach (BoxCollider2D collider in boxColliders){
            collider.enabled = bEnable;
        }
    }

    private void BlinkObject(bool bEnable)
    {
        SpriteRenderer[] renderers = GetComponents<SpriteRenderer>();
        foreach (SpriteRenderer renderer in renderers)
        {
            renderer.enabled = bEnable;
        }
    }
}
