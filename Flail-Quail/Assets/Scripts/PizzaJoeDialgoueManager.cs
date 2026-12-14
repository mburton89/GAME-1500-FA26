using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PizzaJoeDialgoueManager : MonoBehaviour
{
    [Header("Head Animation")]
    public SpriteRenderer headSpriteRenderer;
    public List<Sprite> headSprites;
    public float spriteChangeInterval = 0.5f;

    private float spriteTimer;
    private int currentSpriteIndex = 0;

    [Header("Timed GameObject")]
    public GameObject timedGameObject;
    public float activationDelay = 5f;
    public float secondActivationDelay = 5f;
    public float deactivationDelay = 5f;

    private float gameObjectTimer;
    private bool gameObjectActivated = false;
    private bool gameObjectDeactivated = false;

    [Header("Scene Transition")]
    public float sceneTransitionDelay = 32f;
    private float sceneTimer;


    void Start()
    {
        if (timedGameObject != null)
            timedGameObject.SetActive(false);

        if (headSprites.Count > 0)
            headSpriteRenderer.sprite = headSprites[0];
    }

    void Update()
    {
        AnimateHeadSprites();
        UpdateTimedGameObject();

        // Load next scene when screen is clicked
        if (Input.GetMouseButtonDown(0))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

        sceneTimer += Time.deltaTime;

        if (sceneTimer >= sceneTransitionDelay)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    void AnimateHeadSprites()
    {
        if (headSpriteRenderer == null || headSprites.Count == 0)
            return;

        spriteTimer += Time.deltaTime;

        if (spriteTimer >= spriteChangeInterval)
        {
            spriteTimer = 0f;

            currentSpriteIndex++;

            if (currentSpriteIndex >= headSprites.Count)
                currentSpriteIndex = 0;

            headSpriteRenderer.sprite = headSprites[currentSpriteIndex];
        }
    }

    void UpdateTimedGameObject()
    {
        gameObjectTimer += Time.deltaTime;

        // First appearance
        if (gameObjectTimer >= activationDelay &&
            gameObjectTimer < activationDelay + deactivationDelay)
        {
            timedGameObject.SetActive(true);
        }
        // Second appearance
        else if (gameObjectTimer >= activationDelay + deactivationDelay + secondActivationDelay &&
                 gameObjectTimer < activationDelay + deactivationDelay + secondActivationDelay + deactivationDelay)
        {
            timedGameObject.SetActive(true);
        }
        else
        {
            timedGameObject.SetActive(false);
        }
    }
}