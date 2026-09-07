using UnityEngine;

public class PlayerInputManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Walk _walk;
    private Run _run;
    private Turn _turn;
    private IMovable _walkAndRun;

    private Gun _gun;
    [SerializeField] private Gun[] _guns;
    private int _gunIndex;


    [SerializeField] private KeyCode _moveForward=KeyCode.W;
    [SerializeField] private KeyCode _moveBack=KeyCode.S;
    [SerializeField] private KeyCode _moveLeft=KeyCode.A;
    [SerializeField] private KeyCode _moveRight=KeyCode.D;
    [SerializeField] private KeyCode _shiftRun=KeyCode.LeftShift;

    [SerializeField] private KeyCode _reload = KeyCode.R;
    [SerializeField] private KeyCode _attack = KeyCode.Mouse0;
    [SerializeField] private KeyCode _store = KeyCode.T;
    [SerializeField] private KeyCode _nextWeapon = KeyCode.E;
    [SerializeField] private KeyCode _previousWeapon = KeyCode.Q;


    void Start(){
        _walk=GetComponent<Walk>();
        _run=GetComponent<Run>();
        _turn=GetComponent<Turn>();
        _walkAndRun=_walk;

        _gunIndex = 0;
        _gun = _guns[_gunIndex];
    }
    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(_moveForward)) _walkAndRun.Move(Vector3.forward);
        if(Input.GetKey(_moveBack)) _walkAndRun.Move(-Vector3.forward);
        if(Input.GetKey(_moveRight)) _turn.Move(Vector3.up);
        if(Input.GetKey(_moveLeft)) _turn.Move(-Vector3.up);

        if(Input.GetKeyDown(_shiftRun)) _walkAndRun=_run;
        if(Input.GetKeyUp(_shiftRun)) _walkAndRun=_walk;


        if (Input.GetMouseButtonDown(0)) _gun.Attack();
        if(Input.GetKeyDown(_reload)) _gun.Reload();
    }
}
