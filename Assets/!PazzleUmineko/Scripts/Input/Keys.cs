using NaughtyAttributes;
using UnityEngine;
using UnityEngine.InputSystem;

public class Keys : MonoBehaviour, IService
{
    public InputAction LeftButtonMouse;
    public InputAction MiddleButtonMouse;
    public InputAction RightButtonMouse;

    public InputAction Esc;
    public InputAction Tab;
    public InputAction Shift;
    public InputAction Ctrl;
    public InputAction Alt;

    public InputAction Q;
    public InputAction W;
    public InputAction E;
    public InputAction R;
    public InputAction T;
    public InputAction Y;
    public InputAction U;
    public InputAction I;
    public InputAction O;
    public InputAction P;
    public InputAction A;
    public InputAction S;
    public InputAction D;
    public InputAction F;
    public InputAction G;
    public InputAction H;
    public InputAction J;
    public InputAction K;
    public InputAction L;
    public InputAction Z;
    public InputAction X;
    public InputAction C;
    public InputAction V;
    public InputAction B;
    public InputAction N;
    public InputAction M;

    [Space(25)]

    [BoxGroup("Toggle")]
    public InputAction ToggleQuickMenu;
    [BoxGroup("Toggle")]
    public InputAction TogglePoolPazzle;
    [BoxGroup("Toggle")]
    public InputAction ToggleTip;

    [Space(25)]

    [BoxGroup("DragAndDrop")]
    public InputAction ActionSelect;
    [BoxGroup("DragAndDrop")]
    public InputAction ActionUnselect;
    [BoxGroup("DragAndDrop")]
    public InputAction ActionCancel;
    [BoxGroup("DragAndDrop")]
    public InputAction ActionReturnToPool;
    [BoxGroup("DragAndDrop")]
    public InputAction ActionTip;

    [Space(25)]

    [BoxGroup("FPS Controller")]
    public InputAction VelocityPlayer;
    [BoxGroup("FPS Controller")]
    public InputAction ActionZoom;

    [Space(25)]

    [BoxGroup("Debug")]
    public InputAction DebugActionEnd;

    public void Initialize() 
    {
        LeftButtonMouse.Enable();
        MiddleButtonMouse.Enable();
        RightButtonMouse.Enable();

        Esc.Enable();
        Tab.Enable();
        Shift.Enable();
        Ctrl.Enable();
        Alt.Enable();

        Q.Enable();
        W.Enable();
        E.Enable();
        R.Enable();
        T.Enable();
        Y.Enable();
        U.Enable();
        I.Enable();
        O.Enable();
        P.Enable();
        A.Enable();
        S.Enable();
        D.Enable();
        F.Enable();
        G.Enable();
        H.Enable();
        J.Enable();
        K.Enable();
        L.Enable();
        Z.Enable();
        X.Enable();
        C.Enable();
        V.Enable();
        B.Enable();
        N.Enable();
        M.Enable();
    }

    public void Dispose()
    {

    }
}
