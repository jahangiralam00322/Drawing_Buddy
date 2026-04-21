using Photon.Pun;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DrawingController : MonoBehaviourPun
{
    public static DrawingController Instance;
    public GameConfig gameConfig;
    public Draw_Line drawLine;
    public GameObject brushPrefab;
    public Transform strokeParent;
    private Dictionary<int, LineRenderer> activeStrokes = new Dictionary<int, LineRenderer>();

    private void Awake()
    {
        Instance = this;
        drawLine.Init(this);
    }

    [PunRPC]
    public void RPC_StartStroke(int strokeId, Vector2 startPos)
    {
        GameObject stroke = Instantiate(brushPrefab, strokeParent);
        LineRenderer lr = stroke.GetComponent<LineRenderer>();

        lr.positionCount = 2;
        lr.SetPosition(0, startPos);
        lr.SetPosition(1, startPos);

        activeStrokes.Add(strokeId, lr);
    }

    [PunRPC]
    public void RPC_AddPoint(int strokeId, Vector2 point)
    {
        if (!activeStrokes.TryGetValue(strokeId, out LineRenderer lr)) return;

        lr.positionCount++;
        int index = lr.positionCount - 1;
        lr.SetPosition(index, point);
    }

    [PunRPC]
    public void RPC_EndStroke(int strokeId)
    {
        if (activeStrokes.ContainsKey(strokeId))
            activeStrokes.Remove(strokeId);
    }

    [PunRPC]
    public void RPC_ClearBoard()
    {
        for (int i = strokeParent.childCount - 1; i >= 0; i--)
        {
            Transform child = strokeParent.GetChild(i);
            Destroy(child.gameObject);
        }
        activeStrokes.Clear();

        drawLine.ForceStopStroke();
    }
    public void ClearBoardNetworked()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        photonView.RPC("RPC_ClearBoard", RpcTarget.All);
    }
}
