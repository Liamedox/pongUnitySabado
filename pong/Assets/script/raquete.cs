using UnityEngine;
using UnityEngine.InputSystem;

public class raquete : MonoBehaviour
{

    [SerializeField] private InputActionReference moveAction;

        [SerializeField] private float speed = 5f; //velocidade da raquete
    [SerializeField] private float limitY = 3.7f; //limite de movimento da raquete no eixo Y

        private float myY;//Y da raquete

    private void OnEnable()
    {
        moveAction.action.Enable();
    }
    private void OnDisable()
    {
        moveAction.action.Disable();
    }    
           
        private void Start()

    {
        myY = transform.position.y;//Pegar posiçao Y
    }

    private void Update()
    {
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        myY += input.y * speed * Time.deltaTime;//Ganho
        myY = Mathf.Clamp(myY, -limitY, limitY);//Limite

        //Movimentação
        Vector3 pos = transform.position;//Pega posição atual
        pos.y = myY;//atribui a nova posição
        transform.position = pos;//move a raquete

    }


}
