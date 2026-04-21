using Photon.Pun;
using UnityEngine;
using UnityEngine.EventSystems;

public class Draw_Line : MonoBehaviourPun
{
    public GameConfig gameConfig;
    public Camera m_Cam;
    public GameObject brush;
    LineRenderer lineRenderer;
    Vector2 lastPos;
    private int strokeId;
    private float sendCooldown;
    Transform parentRef;
    DrawingController drawingController;

    public void Init(DrawingController controller)
    {
        drawingController = controller;
        parentRef = controller.strokeParent;
    }


    void Update()
    {
        if (!CanDraw()) return;
        Draw();
    }

    void Draw()
    {
        if (InputUtil.PressedThisFrame())
        {
            CreateStroke();
        }
        else if (InputUtil.IsHeld() && lineRenderer != null)
        {
            Vector2 pos = m_Cam.ScreenToWorldPoint(InputUtil.Position());
            if (Vector2.Distance(lastPos, pos) > gameConfig.lineSmoothness && sendCooldown <= 0f)
            {
                AddPoint(pos);
                lastPos = pos;
                sendCooldown = gameConfig.sendRate;
            }
        }
        else if (InputUtil.ReleasedThisFrame())
        {
            EndStroke();
        }
        if (sendCooldown > 0f)
            sendCooldown -= Time.deltaTime;
    }

    bool CanDraw()
    {
        //return true;
        if (GameManager.Instance == null) return false;
        return GameManager.Instance.drawerPlayer == PhotonNetwork.LocalPlayer;
    }
    void CreateStroke()
    {
        strokeId = PhotonNetwork.ServerTimestamp;
        GameObject strokeInstance = Instantiate(brush, parentRef);
        lineRenderer = strokeInstance.GetComponent<LineRenderer>();
        Vector2 startPos = m_Cam.ScreenToWorldPoint(InputUtil.Position());
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, startPos);
        lastPos = startPos;
        drawingController.photonView.RPC(nameof(RPC_StartStroke), RpcTarget.Others, strokeId, startPos);

        //Vector2 mousePos = m_Cam.ScreenToWorldPoint(Input.mousePosition);
        //lineRenderer.SetPosition(0, mousePos);
        //lineRenderer.SetPosition(1, mousePos);
    }

    void AddPoint(Vector2 pointPos)
    {
        lineRenderer.positionCount++;
        int positionIndex = lineRenderer.positionCount - 1;
        lineRenderer.SetPosition(positionIndex, pointPos);
        drawingController.photonView.RPC(nameof(RPC_AddPoint), RpcTarget.Others, strokeId, pointPos);
    }

    void EndStroke()
    {
        if (lineRenderer == null) return;
        drawingController.photonView.RPC(nameof(RPC_EndStroke), RpcTarget.Others, strokeId);
        lineRenderer = null;
    }
    public void ForceStopStroke()
    {
        lineRenderer = null;
    }

    [PunRPC]
    void RPC_StartStroke(int strokeId, Vector2 startPos)
    {
        drawingController.RPC_StartStroke(strokeId, startPos);
    }

    [PunRPC]
    void RPC_AddPoint(int strokeId, Vector2 point)
    {
        drawingController.RPC_AddPoint(strokeId, point);
    }

    [PunRPC]
    void RPC_EndStroke(int strokeId)
    {
        drawingController.RPC_EndStroke(strokeId);
    }
}
