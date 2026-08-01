using System;
using UnityEngine;

public class Resource : MonoBehaviour
{
    public bool IsAvailable { get; private set; } = true;
    public int ID { get; private set; }

    public event Action<Resource> Delivered;

    private void OnDestroy()
    {
        Delivered = null;
    }

    public void SetID(int ID)
    {
        this.ID = ID;
    }

    public void ReportDelivery()
    {
        Delivered?.Invoke(this);
    }

    public void MakeUnavailable()
    {
        IsAvailable = false;
    }

    public void MakeAvailable()
    {
        IsAvailable = true;
    }
}