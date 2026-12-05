using UnityEngine;

public class EnvAnimScript : MonoBehaviour
{   
    private Animator _animator;

    public float timer;
    public float playingTime;

    /*
    public float counter = 0;
    public float fCounter;
    public float animCount;
    public float rndmNmbr;
    */

    public bool playing = false;
 
     // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Awake() 
    {
        _animator = GetComponent<Animator>();
        playingTime = UnityEngine.Random.Range(1,3);
        timer = UnityEngine.Random.Range(1, 15);
    }

    // Update is called once per frame
    void Update()
    {
        if(timer < 0)
        {
            playingTime -= Time.deltaTime;
            
            if(!playing)
            {
                _animator.Play("EnvAnimGrass1");
            }

            playing = true;

            if(playingTime < 0 && playing)
            {
                playing = false;
                _animator.Play("Base");
                playingTime = UnityEngine.Random.Range(2,5);
                timer = UnityEngine.Random.Range(1, 15);
            }
        }
        if(!playing)
        {
            _animator.Play("Base");
            timer -= Time.deltaTime;
        }
    }
}