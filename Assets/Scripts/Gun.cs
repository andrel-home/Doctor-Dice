using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Gun : MonoBehaviour
{
    new Camera camera;
    [SerializeField] int maxRounds;
    [SerializeField] int minRounds;
    public int currentRounds;
    [SerializeField] float reloadTime = 3f;
    public Vector3 aimPosition;
    public Vector3 aimOrientation;
    private bool aiming = false;
    Player player;
    [SerializeField] new ParticleSystem particleSystem;
    public AudioClip shootClip;
    public AudioClip emptyClip;
    public AudioClip reloadClip;
    private Sound shootSound = new Sound();
    private Sound emptyClipSound = new Sound();
    private Sound reloadSound = new Sound();
    private AudioManager audioManager;
    private Vector3 startPosition;
    private Quaternion startOrientation;
    public float aimFov = 30f;
    private float targetFov;
    private Vector3 targetPosition;
    private Quaternion targetOrientation;
    public float roundsPerMinute = 80f;
    private bool cooldown = false;
    private bool reloading = false;
    GuiManager guiManager;
    public Quaternion[] dieOrientations;
    private Animator animator;

    public GameObject die;
    private Quaternion targetDieOrientation = Quaternion.Euler(0, 0, 0);
    public int gunDamage;
    public int critChance;
    private int critMultiplier;
    void Start()
    {
        animator = GetComponent<Animator>();
        guiManager = FindObjectOfType<GuiManager>();
        audioManager = FindObjectOfType<AudioManager>();
        player = FindObjectOfType<Player>();
        camera = FindObjectOfType<Camera>();
        shootSound.clip = shootClip;
        shootSound.volume = 0.1f;
        shootSound.audioObject = gameObject;
        shootSound.subtitle = "Gun.Boom";
        emptyClipSound.clip = emptyClip;
        emptyClipSound.volume = 0.1f;
        emptyClipSound.audioObject = gameObject;
        emptyClipSound.subtitle = "Player.EmptyClip";
        reloadSound.clip = reloadClip;
        reloadSound.volume = 0.2f;
        reloadSound.audioObject = gameObject;
        reloadSound.subtitle = "Gun.Reload";
        startPosition = gameObject.transform.localPosition;
        startOrientation = gameObject.transform.localRotation;
        targetPosition = startPosition;
        targetOrientation = startOrientation;
        currentRounds = Random.Range(minRounds, maxRounds);
        guiManager.SetAmmo(currentRounds);
        die.transform.localRotation = dieOrientations[currentRounds -1];
        targetDieOrientation = dieOrientations[currentRounds -1];
    }

    void Update(){
        die.transform.localRotation = Quaternion.Lerp(
            die.transform.localRotation,
            targetDieOrientation,
            Time.deltaTime * 5
        );
        // gameObject.transform.localPosition = aimPosition;
        // gameObject.transform.localRotation = Quaternion.Euler(aimOrientation);
        gameObject.transform.localPosition = Vector3.Lerp(
            gameObject.transform.localPosition,
            targetPosition,
            Time.deltaTime * 10f
        );
        gameObject.transform.localRotation = Quaternion.Lerp(
            gameObject.transform.localRotation,
            targetOrientation,
            Time.deltaTime * 10f
        );

        if (Input.GetButton("Fire1")){
            Shoot();
        }

        if (Input.GetButtonDown("Fire2")){
            SetAiming(!aiming);
        }

        if (Input.GetKeyDown(KeyCode.R)){
            if (currentRounds == maxRounds || reloading) return;
            StartCoroutine(Reload());
        }
    }

    void SetAiming(bool aim){
        aiming = aim;
        if (aiming){
            player.targetFov = aimFov;
            targetPosition = aimPosition;
            targetOrientation = Quaternion.Euler(aimOrientation);
        } else {
            player.targetFov = 70f;
            targetPosition = startPosition;
            targetOrientation = startOrientation;
        }
        
    }

    void Shoot(){
        if (cooldown || reloading) return;
        StartCoroutine(BulletCooldown());
        if (currentRounds <= 0) {
            audioManager.PlaySound(emptyClipSound);
            return;
        }

        int layerMask = 1 << 8;

        layerMask = ~layerMask;
        audioManager.PlaySound(shootSound);
        particleSystem.Play();
        currentRounds -= 1;
        animator.SetTrigger("Shoot");
        if (currentRounds <= 0) {
            die.SetActive(false);
        } else {
            targetDieOrientation = dieOrientations[currentRounds -1];
        }
        guiManager.SetAmmo(currentRounds);
        RaycastHit hit;
        Ray ray = camera.ScreenPointToRay(Input.mousePosition);
        // if (Physics.Raycast(camera.transform.position, transform.TransformDirection(Vector3.forward), out hit, Mathf.Infinity, layerMask))
        if (Physics.Raycast(ray, out hit))
        {
            if (hit.transform.gameObject.tag == "Enemy") {
                Enemy enemy = hit.transform.gameObject.GetComponent<Enemy>();
                enemy.Damage(1);
            }
        }
        else
        {
            Debug.Log("Did not Hit");
        }
    }

    IEnumerator Reload(){
        reloading = true;
        animator.SetTrigger("Reload");
        audioManager.PlaySound(reloadSound);
        yield return new WaitForSeconds(reloadTime);
        reloading = false;
        die.SetActive(true);
        currentRounds = Random.Range(minRounds, maxRounds);
        targetDieOrientation = dieOrientations[currentRounds -1];
        guiManager.SetAmmo(currentRounds);
    }

    IEnumerator BulletCooldown(){
        cooldown = true;
        yield return new WaitForSeconds(60 / roundsPerMinute);
        cooldown = false;
    }
}
