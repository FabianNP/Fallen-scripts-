using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class JoystickAttack : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    public Transform firePoint;
    public LineRenderer lineRenderer;
    
    private VariableJoystick joystick;  // Movimiento
    private Vector2 shootDirection;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        joystick = GetComponent<VariableJoystick>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    
    public void OnPointerUp(PointerEventData eventData)
    {
        lineRenderer.enabled = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        JoystickAttackMove();
    }
    
    public void OnPointerDown(PointerEventData eventData)
    {
    }

    private void JoystickAttackMove()
    {
        shootDirection = new Vector2(joystick.Horizontal, joystick.Vertical).normalized;
            //lineRenderer.positionCount = 2;
            lineRenderer.enabled = true;
            UpdateAimLine();
            //DrawLaser(transform.position, transform.right);
        
    }

    private void UpdateAimLine()
    {
        //shootDirection = new Vector2(joystick.Horizontal, joystick.Vertical).normalized;
        
            Vector3 start = firePoint.position;
            Vector3 end = start + (Vector3)shootDirection * 3f;

            lineRenderer.SetPosition(0, start);
            lineRenderer.SetPosition(1, end);
    }
}
