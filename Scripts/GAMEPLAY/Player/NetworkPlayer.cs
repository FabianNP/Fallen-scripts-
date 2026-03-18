using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Unity.Netcode;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Unity.Netcode.Components;
using System;
using System.Globalization;

public class NetworkPlayer : NetworkBehaviour
{
    //public NetworkVariable<NetworkGuid> AvatarGuid = new NetworkVariable<NetworkGuid>();
    //-------------SIMULATED PHYSICS
    //public float moveSpeed = 5f;
    //public float jumpForce = 10f;
    //public float gravity = 20f;


    //[SerializeField] private Transform spawnedObjectPrefab;
    [SerializeField] private LayerMask capaSuelo;
    [SerializeField] private Button jumpButton;
    [SerializeField] private float fuerzaSalto;
    [SerializeField] private float fuerzaSaltoSecundario;

    [SerializeField] private float tiempoEsperaSuelo = 0.1f;
    private float tiempoUltimoSalto; // Guarda el tiempo del �ltimo salto

    // Velocidad reducida al girar
    public float turnSpeed = 3f;
    public float normalSpeed = 5f;      // Velocidad normal
    public float jumpSpeed = 4.5f;      // Velocidad reducida al brincar
    public float accelerationTime;
    public float decelerationTime;
    public float gravityAcceleration;
    public float gravityScale;
    public int saltosMaximos;

    private Vector2 velocity;
    private float movementSpeed;
    private float currentSpeed;
    private bool isTurning = false;
    private float accelerationTimer = 0f;

    private Rigidbody2D rigidbody;
    private CapsuleCollider2D capsuleCollider;

    public Transform groundCheck;
    public LineRenderer lineRenderer;
    public CharacterDatabase characterDatabase;
    public bool isJoystick;
    //private Transform spawnedObjectTransform; 
    //private PlayerAnimation playerAnimation;

    private bool facingLeft = false;
    private int saltosRestantes;
    private bool mirandoDerecha = true;
    private Vector2 movementDirection;

    public float friccionPared = 0.5f; // Fuerza de fricci�n al pegarse a la pared
    public float velocidadPegado = 2f; // Velocidad reducida al pegarse a la pared
    private bool estaPegado = false;
    private Vector2 direccionPared;

    private VariableJoystick joystickLeft;
    private VariableJoystick joystickRight;
    private Canvas inputCanvas;
    private CameraToFollow cameraToFollow;
    private bool estaEnSuelo;
    private bool jumping = false;

    private Vector2 shootDirection;

    private void Awake()
    {
        cameraToFollow = FindFirstObjectByType<CameraToFollow>();
        inputCanvas = FindFirstObjectByType<Canvas>();
        joystickLeft = GameObject.Find("JoystickMovement").GetComponent<VariableJoystick>();
        joystickRight = GameObject.Find("JoystickAttack").GetComponent<VariableJoystick>();
        rigidbody = GetComponent<Rigidbody2D>();
        //boxCollider = GetComponent<BoxCollider2D>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        jumpButton.onClick.AddListener(() => Jump());
        //transform = GetComponent<Transform>();

        //playerAnimation = rigidbody.GetComponent<PlayerAnimation>();
    }
    private void Start()
    {
        //saltosRestantes = saltosMaximos;
        EnableJoystickInput();
        cameraToFollow.SetObjectTransform(transform);
        saltosRestantes = saltosMaximos;
    }

    //private void Update()
    //{
        
    //}

    private void FixedUpdate()
    {
        PlayerMovement();

    }

    private void EnableJoystickInput()
    {
        isJoystick = true;
        inputCanvas.gameObject.SetActive(true); // creo innecesario 
    }

    void DetectGroundCollisions()
    {
        //RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, new Vector2(boxCollider.bounds.size.x - 0.400f, boxCollider.bounds.size.y - 0.500f), 0, Vector2.down, 0.3f, capaSuelo);
        //return raycastHit.collider != null;


        RaycastHit2D raycastHitGround = Physics2D.CapsuleCast(capsuleCollider.bounds.center, new Vector2(capsuleCollider.bounds.size.x - 0.4f, capsuleCollider.bounds.size.y - 0.5f), CapsuleDirection2D.Vertical, 0, Vector2.down, 0.3f, capaSuelo);
        estaEnSuelo = raycastHitGround.collider != null;
        //if (estaEnSuelo && (Time.time - tiempoUltimoSalto > tiempoEsperaSuelo))
        if (estaEnSuelo)
        {
            Debug.Log("Suelo");
            jumping = false;
            saltosRestantes = saltosMaximos;
        }
        else
        {
            Debug.Log(raycastHitGround.collider);  
        }

        RaycastHit2D raycastHitWall = Physics2D.CapsuleCast(capsuleCollider.bounds.center, new Vector2(capsuleCollider.bounds.size.x - 0.2f, capsuleCollider.bounds.size.y - 1f), CapsuleDirection2D.Horizontal, 0, Vector2.zero, 0.1f, capaSuelo);
        if (raycastHitWall.collider != null)
        {
            // Colisi�n con la pared detectada
            estaPegado = true;
            direccionPared = raycastHitWall.normal;

            // Aplicamos fricci�n para simular que el jugador se pega a la pared
            //AplicarFriccion(direccionPared);
        }
        else
        {
            // No hay colisi�n, el jugador puede moverse normalmente
            estaPegado = false;
            //rigidbody.linearVelocity = new Vector2(movementDirection.x * normalSpeed, rigidbody.linearVelocity.y);
        }

        RaycastHit2D raycastHitRoof = Physics2D.CapsuleCast(capsuleCollider.bounds.center, new Vector2(capsuleCollider.bounds.size.x, capsuleCollider.bounds.size.y - 0.4f), CapsuleDirection2D.Vertical, 0, Vector2.up, 0.3f, capaSuelo);
        if(raycastHitRoof.collider != null)
        {
            //raycastHitRoof.collider.GetComponent<collider>.isTrigger = true
        }


    }

    public void Jump()
    {
        Debug.Log("clickedJump" + saltosRestantes);

        //if (Input.GetKeyDown(KeyCode.Space) && saltosRestantes > 0)
        if (saltosRestantes > 0)
        {
            Debug.Log("clickedJump" + saltosRestantes);

            float fuerzaAplicada = (saltosRestantes == 1 && !estaPegado) ? fuerzaSaltoSecundario : fuerzaSalto;
      
            rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, 0f);
            rigidbody.AddForce(Vector2.up * fuerzaAplicada, ForceMode2D.Impulse);
            saltosRestantes--;
            jumping = true;
        }

        tiempoUltimoSalto = Time.time;
    }

    void PlayerMovement()
    {
        //float inputMovimiento = Input.GetAxis("Horizontal");
        //bool jumpBar = Input.GetKeyDown(KeyCode.Space);

        //if (jumpBar)
        //{
        //    Debug.Log("JUMP SPACE");
        //    Jump();
        //}

        //GestionarOrientacion(inputMovimiento);


        if (isJoystick)
        {
            movementDirection = new Vector2(joystickLeft.Direction.x, joystickLeft.Direction.y).normalized;
            //Debug.Log("TURNING " + movementDirection.x);


            GestionarOrientacion(movementDirection.x);

            if ((movementDirection.x != 0f || isTurning) && !jumping)
            {

                accelerationTimer += Time.deltaTime;
                movementSpeed = Mathf.Lerp(turnSpeed, normalSpeed, accelerationTimer / accelerationTime);
                //Debug.Log("ACCELERATING " + movementSpeed);

                if (accelerationTimer >= accelerationTime)
                {
                    isTurning = false;
                    movementSpeed = normalSpeed;
                }

            }
            else
            {
                accelerationTimer = 0f;
                movementSpeed = normalSpeed;
            }

        }

        DetectGroundCollisions();

        if(rigidbody.linearVelocity.y < -0.5f)
        {
            rigidbody.gravityScale = gravityScale * gravityAcceleration;
        }
        else
        {
            rigidbody.gravityScale = gravityScale;
        }


        if (jumping)
        {
            movementSpeed = jumpSpeed;
            //Debug.Log(movementSpeed);
        }
        else
        {
            movementSpeed = normalSpeed;
        }

        if(estaPegado && jumping && rigidbody.linearVelocity.y < -0.5f)
        {
            rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x, Mathf.Clamp(rigidbody.linearVelocity.y, -velocidadPegado, float.MaxValue));
            saltosRestantes = 1;
            
        }

        //rigidbody.linearVelocity = new Vector2(inputMovimiento * movementSpeed, rigidbody.linearVelocity.y);

        rigidbody.linearVelocity = new Vector2(movementDirection.x * movementSpeed, rigidbody.linearVelocity.y);

    }

    void GestionarOrientacion(float inputMovimiento)
    {
        if (mirandoDerecha && (inputMovimiento < 0) || !mirandoDerecha && (inputMovimiento > 0))
        {
            isTurning = true;
            accelerationTimer = 0f;
            mirandoDerecha = (inputMovimiento > 0);
            transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);

        }
    }


    void AplicarFriccion(Vector2 direccion)
    {
        if (Mathf.Sign(direccion.x) == Mathf.Sign(rigidbody.linearVelocity.x) || Mathf.Sign(direccion.x) == 0f)
        {
            // Si la direcci�n es la misma que la velocidad actual, aplicamos fricci�n
            Debug.Log(direccion + " " + "PEGADO");
            rigidbody.linearVelocity = new Vector2(rigidbody.linearVelocity.x * friccionPared, rigidbody.linearVelocity.y);
            //Debug.Log(movementSpeed + " " + "MOVEMENT");

        }
        //else
        //{
        //    // Si la direcci�n cambia (se mueve en direcci�n contraria a la pared), se libera
        //    rigidbody.linearVelocity = new Vector2(0f, rigidbody.linearVelocity.y); // Detenemos la velocidad horizontal
        //}
    }

    void PlayerMovement1()
    {

        if (isJoystick)
        {
            movementDirection = new Vector2(joystickLeft.Direction.x, joystickLeft.Direction.y).normalized;

            GestionarOrientacion(movementDirection.x);

            if (movementDirection.x != 0.5f)
            {
                velocity.x = Mathf.Lerp(velocity.x, normalSpeed, accelerationTime * Time.deltaTime);
            }
            else
            {
                velocity.x = Mathf.Lerp(velocity.x, 0, decelerationTime * Time.deltaTime);
            }

        }
        DetectGroundCollisions();


        if (jumping)
        {
            movementSpeed = jumpSpeed;
        }
        else
        {
            movementSpeed = normalSpeed;
        }


        //Debug.Log("Velocidad Y: " + velocity.y);
        //if (IsServer) // Solo el servidor mueve el personaje
        //    }
        //    {
        transform.position += (Vector3)velocity * Time.deltaTime;
    }

    public void Jump1()
    {
        //Debug.Log("clickedJump" + saltosRestantes);

        if (saltosRestantes > 0)
        {
            float fuerzaAplicada = (saltosRestantes == 1) ? fuerzaSaltoSecundario : fuerzaSalto;

            // Aplicar impulso de salto
            velocity.y = fuerzaAplicada;

            // Evitar que la detecci�n del suelo lo cancele inmediatamente
            estaEnSuelo = false;

            saltosRestantes--;
            jumping = true;
            tiempoUltimoSalto = Time.time;
        }
    }

    void EstaEnSuelo1()
    {
        RaycastHit2D raycastHit = Physics2D.CapsuleCast(
            capsuleCollider.bounds.center,
            new Vector2(capsuleCollider.bounds.size.x - 0.2f, capsuleCollider.bounds.size.y - 0.1f),
            CapsuleDirection2D.Vertical,
            0,
            Vector2.down,
            0.1f, // Aumenta la distancia del Raycast para detectar mejor el suelo
            capaSuelo
        );

        estaEnSuelo = raycastHit.collider != null;

        if (estaEnSuelo)
        {
            // Corrige la posici�n del jugador para evitar que atraviese el suelo
            transform.position = new Vector2(transform.position.x, raycastHit.point.y + (capsuleCollider.bounds.size.y / 2f));

            // Detiene completamente la velocidad vertical
            //velocity.y = 0;
            jumping = false;
            saltosRestantes = saltosMaximos;
        }
        if (estaEnSuelo && velocity.y <= 0)
        {
            velocity.y = 0; // Solo cancelar velocidad si est� cayendo
        }
    }



}

