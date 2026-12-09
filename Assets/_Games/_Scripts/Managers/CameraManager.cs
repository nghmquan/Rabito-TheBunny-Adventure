using System;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : Singleton<CameraManager>
{
    [SerializeField] private Camera cam;
    [SerializeField] private Player player;
    [SerializeField] private Camera uICamera;

    [Header("Camera zone setting")]
    [SerializeField] private List<Collider2D> zones = new List<Collider2D>();
    [SerializeField] private float smoothTime = 0.15f;
    
    [Header("Camera zoom setting")]
    [SerializeField] private float desiredSize = 5f;
    [SerializeField, Range(0f, 0.5f)] private float uiHeightRatio = 0.38f;
    private Collider2D currentZone;
    private Vector3 velocity;
    private bool isFirstFrame;

    protected override void Awake()
    {
        base.Awake();
        if(Instance != this)
        {
            return;
        }

        InitializeCameraZone();
    }

    void LateUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsPaused)
        {
            return;
        }

        if (player == null || currentZone == null)
        {
            return;
        }

        CameraFollowPlayer();
    }

    public void SetTarget(Player _player)
    {
        player = _player;
        InitializeCameraZone();
    }

    public void ClearTarget()
    {
        player = null;
        cam = null;
        currentZone = null;
        zones.Clear();
        velocity = Vector3.zero;
    }
    
    public void SnapToTarget()
    {
        isFirstFrame = true;
        velocity = Vector3.zero;
    }

    private void InitializeCameraZone()
    {
        if(cam == null)
        {
            cam = Camera.main;
        }

        if(cam != null)
        {
            cam.rect = new Rect(0f, 0f, 1f, 1f - uiHeightRatio);
        }

        if (uICamera != null)
        {
            uICamera.rect = new Rect(0f, 1f - uiHeightRatio, 1f, uiHeightRatio);
        }        

        LoadMapZones();
        SnapToTarget();
    }

    private void LoadMapZones()
    {
        zones.Clear();
        currentZone = null;

        foreach (MapZone mapZone in MapZone.ActiveZones)
        {
            if (mapZone != null && mapZone.ZoneCollider != null)
            {
                zones.Add(mapZone.ZoneCollider);
            }
        }

        if (zones.Count > 0)
        {
            currentZone = zones[0];
        }
    }

    private void CameraFollowPlayer()
    {
        UpdateCameraZone();

        Bounds bounds = currentZone.bounds;

        float maxSizeByHeight = bounds.size.y * 0.5f;
        float maxSizeByWidth = bounds.size.x * 0.5f / cam.aspect;
        cam.orthographicSize = Mathf.Min(desiredSize, maxSizeByHeight, maxSizeByWidth);

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float positionX = Mathf.Clamp(player.transform.position.x, bounds.min.x + halfWidth, bounds.max.x - halfWidth);
        float positionY = Mathf.Clamp(player.transform.position.y, bounds.min.y + halfHeight, bounds.max.y - halfHeight);
    
        Vector3 desized = new Vector3(positionX, positionY, -10f);

        if (isFirstFrame)
        {
            cam.transform.position = desized;
            velocity = Vector3.zero;
            isFirstFrame = false;
            return;
        }

        Vector3 smoothed = Vector3.SmoothDamp(cam.transform.position, desized, ref velocity, smoothTime);

        smoothed.x = Mathf.Clamp(smoothed.x, bounds.min.x + halfWidth, bounds.max.x - halfWidth);
        smoothed.y = Mathf.Clamp(smoothed.y, bounds.min.y + halfHeight, bounds.max.y - halfHeight);
        smoothed.z = -10f;

        cam.transform.position = smoothed;
    }

    private void UpdateCameraZone()
    {
        foreach(Collider2D zone in zones)
        {
            if (zone.OverlapPoint(player.transform.position))
            {
                currentZone = zone;
                break;
            }
        }
    }
}
