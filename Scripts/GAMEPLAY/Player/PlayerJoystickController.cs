using UnityEngine;
using UnityEngine.EventSystems;
using Unity.Netcode;
using System.Collections.Generic;

public class PlayerJoystickController : NetworkBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public VariableJoystick joystickLeft;  // Movimiento
    public VariableJoystick joystickRight; // Ataque
    public LineRenderer lineRenderer;
    public GameObject projectilePrefab;

    public Transform firePoint;
    public int maxBounces = 5; // Número máximo de rebotes
    public float maxDistance = 100f; // Distancia máxima del láser
    public float movementSpeed = 8f;
    public float projectileSpeed = 10f;

    private Rigidbody2D rb;
    private Vector2 movementDirection;
    private Vector2 shootDirection;
    private bool isMoving = false;

    private Vector2 joystickAttackMove; 

    private void Awake()
    {
        joystickLeft = GameObject.Find("JoystickMovement").GetComponent<VariableJoystick>();
        joystickRight = GameObject.Find("JoystickAttack").GetComponent<VariableJoystick>();
        rb = GameObject.FindFirstObjectByType<NetworkPlayer>().GetComponent<Rigidbody2D>();
    }

    public void Start()
    {
        //lineRenderer.enabled = false;
    }

    private void Update()
    {
        JoystickAttackMove();
    }

    private void JoystickAttackMove()
    {
        shootDirection = new Vector2(joystickRight.Horizontal, joystickRight.Vertical).normalized;
        //Vector2 direction = new Vector2(joystickRight.Direction.x, joystickRight.Direction.y);
        if (shootDirection != Vector2.zero)
        {
            //Debug.Log("Hello");
            //Debug.Log(transform.position);
            //lineRenderer.positionCount = 2;
            lineRenderer.enabled = true;
            UpdateAimLine();
            //DrawLaser(transform.position, transform.right);
        }else
        {
            lineRenderer.enabled = false;
        }
    }

    // Detectar cu�ndo un joystick es presionado
    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log(eventData);
        //if (eventData.pointerEnter == joystickLeft.gameObject)
        //{
        //    isMoving = true;
        //}
        //else if (eventData.pointerEnter == joystickRight.gameObject)
        //{
        //    lineRenderer.enabled = true;
        //    UpdateAimLine();
        //}
    }

    // Actualizar mientras el joystick se mueve
    public void OnDrag(PointerEventData eventData)
    {


        Debug.Log(eventData);

        //UpdateAimLine();
        //if (eventData.pointerEnter == joystickLeft.gameObject)
        //{
        //    movementDirection = new Vector2(joystickLeft.Horizontal, joystickLeft.Vertical).normalized;
        //}
        //else if (eventData.pointerEnter == joystickRight.gameObject)
        //{
        //    UpdateAimLine();
        //}
    }

    // Cuando se suelta el joystick


    public void OnPointerUp(PointerEventData eventData)
    {

        //if (eventData.pointerEnter == joystickLeft.gameObject)
        //{
        //    isMoving = false;
        //    rb.linearVelocity = Vector2.zero; // Detener al jugador
        //}
            Debug.Log("Destroyed");
            //Debug.Log(eventData);
        if (eventData.rawPointerPress == joystickRight.gameObject)
        {
            lineRenderer.enabled = false;
            //ShootProjectile();
        }
    }

    // Mover al jugador usando el joystick izquierdo
    private void MovePlayer()
    {
        rb.linearVelocity = new Vector2(movementDirection.x * movementSpeed, rb.linearVelocity.y);
    }

    // Dibujar la l�nea de direcci�n del disparo
    private void UpdateAimLine()
    {
        shootDirection = new Vector2(joystickRight.Horizontal, joystickRight.Vertical).normalized;

        if (shootDirection != Vector2.zero)
        {
            Vector3 start = firePoint.position;
            Vector3 end = start + (Vector3)shootDirection * 3f;

            lineRenderer.SetPosition(0, start);
            lineRenderer.SetPosition(1, end);
        }
    }

    void DrawLaser(Vector2 startPosition, Vector2 direction)
    {
        List<Vector2> points = new List<Vector2>();
        points.Add(startPosition);

        Vector2 currentPosition = startPosition;
        Vector2 currentDirection = direction;

        for (int i = 0; i < maxBounces; i++)
        {
            RaycastHit2D hit = Physics2D.Raycast(currentPosition, currentDirection, maxDistance);
            if (hit.collider != null)
            {
                points.Add(hit.point);
                currentDirection = Vector2.Reflect(currentDirection, hit.normal);
                currentPosition = hit.point;
            }
            else
            {
                points.Add(currentPosition + currentDirection * maxDistance);
                break;
            }
        }

        lineRenderer.positionCount = points.Count;
        lineRenderer.SetPositions(points.ConvertAll(p => (Vector3)p).ToArray());
    }

    // Disparar el proyectil en la direcci�n del joystick derecho
    private void ShootProjectile()
    {
        if (shootDirection != Vector2.zero)
        {
            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
            Rigidbody2D rbProjectile = projectile.GetComponent<Rigidbody2D>();
            rbProjectile.linearVelocity = shootDirection * projectileSpeed;
        }
    }
}

//using UnityEngine;
//using UnityEngine.EventSystems;
//using Unity.Netcode;

//public class JoystickController : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
//{
//    public VariableJoystick joystickLeft;  // Movimiento
//    public VariableJoystick joystickRight; // Ataque
//    public LineRenderer lineRenderer;
//    public GameObject projectilePrefab;
//    public float movementSpeed = 8f;
//    public float projectileSpeed = 10f;

//    private NetworkPlayer localPlayer;  // Referencia al jugador local
//    private Rigidbody2D rb;
//    private Vector2 movementDirection;
//    private Vector2 shootDirection;
//    private bool isMoving = false;

//    private void Start()
//    {
//        joystickLeft = GameObject.Find("JoystickMovement").GetComponent<VariableJoystick>();
//        joystickRight = GameObject.Find("JoystickAttack").GetComponent<VariableJoystick>();

//        // Buscar al jugador local
//        foreach (var player in FindObjectsOfType<NetworkPlayer>())
//        {
//            if (player.IsOwner) // Solo tomamos al jugador local
//            {
//                localPlayer = player;
//                rb = player.GetComponent<Rigidbody2D>();
//                break;
//            }
//        }
//    }

//    private void Update()
//    {
//        if (isMoving && localPlayer != null)
//        {
//            MovePlayer();
//        }
//    }

//    // Detectar cu�ndo un joystick es presionado
//    public void OnPointerDown(PointerEventData eventData)
//    {
//        if (localPlayer == null) return;

//        if (eventData.pointerEnter == joystickLeft.gameObject)
//        {
//            isMoving = true;
//        }
//        else if (eventData.pointerEnter == joystickRight.gameObject)
//        {
//            lineRenderer.enabled = true;
//            UpdateAimLine();
//        }
//    }

//    // Actualizar mientras el joystick se mueve
//    public void OnDrag(PointerEventData eventData)
//    {
//        if (localPlayer == null) return;

//        if (eventData.pointerEnter == joystickLeft.gameObject)
//        {
//            movementDirection = new Vector2(joystickLeft.Horizontal, joystickLeft.Vertical).normalized;
//        }
//        else if (eventData.pointerEnter == joystickRight.gameObject)
//        {
//            UpdateAimLine();
//        }
//    }

//    // Cuando se suelta el joystick
//    public void OnPointerUp(PointerEventData eventData)
//    {
//        if (localPlayer == null) return;

//        if (eventData.pointerEnter == joystickLeft.gameObject)
//        {
//            isMoving = false;
//            rb.velocity = Vector2.zero; // Detener al jugador
//        }
//        else if (eventData.pointerEnter == joystickRight.gameObject)
//        {
//            lineRenderer.enabled = false;
//            ShootProjectile();
//        }
//    }

//    // Mover al jugador usando el joystick izquierdo
//    private void MovePlayer()
//    {
//        rb.velocity = new Vector2(movementDirection.x * movementSpeed, rb.velocity.y);
//    }

//    // Dibujar la l�nea de direcci�n del disparo
//    private void UpdateAimLine()
//    {
//        shootDirection = new Vector2(joystickRight.Horizontal, joystickRight.Vertical).normalized;

//        if (shootDirection != Vector2.zero)
//        {
//            Vector3 start = localPlayer.transform.position;
//            Vector3 end = start + (Vector3)shootDirection * 3f;

//            lineRenderer.SetPosition(0, start);
//            lineRenderer.SetPosition(1, end);
//        }
//    }

//    // Disparar el proyectil en la direcci�n del joystick derecho
//    private void ShootProjectile()
//    {
//        if (shootDirection != Vector2.zero && localPlayer.IsOwner)
//        {
//            GameObject projectile = Instantiate(projectilePrefab, localPlayer.transform.position, Quaternion.identity);
//            Rigidbody2D rbProjectile = projectile.GetComponent<Rigidbody2D>();
//            rbProjectile.velocity = shootDirection * projectileSpeed;
//        }
//    }
//}

