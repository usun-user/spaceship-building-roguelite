using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
//using UnityEngine.EventSystems;

public class MobileButtonManager : MonoBehaviour//, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] float thisHorizontalInput, thisVerticalInput;
    [SerializeField] PlayerManager playerScript;

    public void Down()
    {
        if (thisHorizontalInput == 1f)
        {
            playerScript.MoveRight();
        }
        else if (thisHorizontalInput == -1f)
        {
            playerScript.MoveLeft();
        }
        else if (thisVerticalInput == 1f)
        {
            playerScript.Jump();
        }
    }

    public void Up()
    {
        playerScript.StopMoving();
    }
}
