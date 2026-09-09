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

        EquipGun(0);
    }

    private void EquipGun(int index)
    {
        if (_guns == null || _guns.Length == 0) return;

        // Envuelve el indice para que ciclar sea circular (-1 -> ultima, Length -> primera)
        _gunIndex = ((index % _guns.Length) + _guns.Length) % _guns.Length;

        for (int i = 0; i < _guns.Length; i++)
        {
            if (_guns[i] == null) continue;
            if (i == _gunIndex) _guns[i].Equip();
            else _guns[i].Unequip();
        }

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


        if(Input.GetKeyDown(_nextWeapon)) EquipGun(_gunIndex + 1);
        if(Input.GetKeyDown(_previousWeapon)) EquipGun(_gunIndex - 1);

        // Rueda del mouse
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if(scroll > 0f) EquipGun(_gunIndex + 1);
        if(scroll < 0f) EquipGun(_gunIndex - 1);

        // Teclas numericas 1..9 para seleccion directa
        for (int i = 0; i < _guns.Length && i < 9; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) EquipGun(i);

        if (_gun == null) return;
        if (Input.GetMouseButtonDown(0)) _gun.Attack();
        if(Input.GetKeyDown(_reload)) _gun.Reload();
    }
}
