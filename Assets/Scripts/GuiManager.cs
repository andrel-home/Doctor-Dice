using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GuiManager : MonoBehaviour
{
    // Start is called before the first frame update
    public Texture2D[] dieFaces;
    [SerializeField] RawImage roundDie;
    [SerializeField] RawImage healthDie;
    public RectTransform dashFill;
    public CanvasGroup dashBar;
    public TextMeshProUGUI enemiesLeft;
    [SerializeField]   

    public void SetAmmo(int ammo){
        roundDie.texture = dieFaces[ammo];
    }

    public void SetHealth(int health) {
        print(health);
        healthDie.texture = dieFaces[health];
    }

    public void LerpDashBar(float time){
        LeanTween.cancel(dashBar.gameObject);
        dashBar.alpha = 0.5f;
        LeanTween.value(dashFill.gameObject, 0, 1, time)
        .setEaseLinear().setOnUpdate(
            (value) => {
                dashFill.anchorMax = new Vector2(value, 1);
            }
        );
    }

    public IEnumerator DashBarInactive (){
        LeanTween.alphaCanvas(dashBar, 0f, 2f);
        yield return null;
    }

    public void EnemiesLeft(int enemies){
        enemiesLeft.text = $"Enemies Left:\n{enemies}";
    }

    public void PauseGame() {

    }

}
