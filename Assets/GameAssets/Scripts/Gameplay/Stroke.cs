using Photon.Pun;
using System.Collections.Generic;
using UnityEngine;

public class Stroke : MonoBehaviourPun, IPunObservable
{
    [SerializeField] private float minPointDistance = 0.02f;
    private LineRenderer lineRenderer;
    private readonly List<Vector3> points = new List<Vector3>();
    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 0;
    }
    public void AddPoint(Vector3 worldPos)
    {
        if (points.Count == 0)
        {
            points.Add(worldPos);
            lineRenderer.positionCount = 1;
            lineRenderer.SetPosition(0, worldPos);
        }
        else
        {
            var lastPoint = points[points.Count - 1];
            if (Vector3.Distance(lastPoint, worldPos) >= minPointDistance)
            {
                points.Add(worldPos);
                lineRenderer.positionCount = points.Count;
                lineRenderer.SetPosition(points.Count - 1, worldPos);
            }
        }

    }

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(points.Count);
            for (int i = 0; i < points.Count; i++)
            {
                stream.SendNext(points[i]);
            }
        }
        else
        {
            int count = (int)stream.ReceiveNext();
            points.Clear();
            lineRenderer.positionCount = count;

            for (int i = 0; i < count; i++)
            {
                Vector3 point = (Vector3)stream.ReceiveNext();
                points.Add(point);
                lineRenderer.SetPosition(i, point);
            }
        }
    }
}
