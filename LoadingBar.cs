using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class LoadingBar : MonoBehaviour
{
    public Slider loadingBar;
    public float fillSpeed = 0.5f; // Adjust speed
    public GameObject mainMenuPanel; // Assign in Inspector
    public GameObject loadingPanel;  // Assign in Inspector

    private float targetProgress = 0f;

    void Start()
    {
        loadingBar.value = 0f;
        mainMenuPanel.SetActive(false);
        StartCoroutine(FillBar());
    }

    IEnumerator FillBar()
    {
        while (targetProgress < 1f)
        {
            targetProgress += Time.deltaTime * fillSpeed;
            loadingBar.value = targetProgress;
            yield return null;
        }

        // Loading finished → switch panels
        yield return new WaitForSeconds(0.5f); // small delay for effect
        loadingPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }
}
