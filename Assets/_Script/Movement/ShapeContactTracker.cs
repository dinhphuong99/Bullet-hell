using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(ShapeData))]
public sealed class ShapeContactTracker : MonoBehaviour
{
    [Serializable]
    public sealed class ShapeContact
    {
        public ShapeData shape;
        public EntityLayer layer;
    }

    [Header("Collision Mask")]
    [SerializeField]
    private EntityLayer collisionMask = ~EntityLayer.None;

    private readonly List<ShapeContact> _contacts = new();
    private readonly HashSet<ShapeData> _contactSet = new();

    private ShapeData _shapeData;

    public IReadOnlyList<ShapeContact> Contacts => _contacts;

    public event Action<ShapeData> OnShapeEnter;
    public event Action<ShapeData> OnShapeStay;
    public event Action<ShapeData> OnShapeExit;

    private void Awake()
    {
        _shapeData = GetComponent<ShapeData>();
    }

    private void Update()
    {
        RefreshContacts();
    }

    private void RefreshContacts()
    {
        ShapeData[] allShapes = FindObjectsByType<ShapeData>(FindObjectsSortMode.None);

        HashSet<ShapeData> currentFrame = new();

        for (int i = 0; i < allShapes.Length; i++)
        {
            ShapeData other = allShapes[i];

            if (other == null || other == _shapeData)
                continue;

            if ((collisionMask & other.Layer) == 0)
                continue;

            if (!IsColliding(_shapeData, other))
                continue;

            currentFrame.Add(other);

            if (_contactSet.Add(other))
            {
                _contacts.Add(new ShapeContact
                {
                    shape = other,
                    layer = other.Layer
                });

                OnShapeEnter?.Invoke(other);
            }
            else
            {
                OnShapeStay?.Invoke(other);
            }
        }

        for (int i = _contacts.Count - 1; i >= 0; i--)
        {
            ShapeData other = _contacts[i].shape;

            if (currentFrame.Contains(other))
                continue;

            _contactSet.Remove(other);
            _contacts.RemoveAt(i);

            OnShapeExit?.Invoke(other);
        }
    }

    private static bool IsColliding(ShapeData a, ShapeData b)
    {
        if (a.Type == ShapeData.ShapeType.Circle &&
            b.Type == ShapeData.ShapeType.Circle)
        {
            return Collision2DUtil.CircleVsCircle(
                a.GetWorldCenter(),
                a.GetWorldRadius(),
                b.GetWorldCenter(),
                b.GetWorldRadius()
            );
        }

        if (a.Type == ShapeData.ShapeType.Circle &&
            b.Type == ShapeData.ShapeType.ConvexPolygon)
        {
            return Collision2DUtil.CircleVsConvexPolygon(
                a.GetWorldCenter(),
                a.GetWorldRadius(),
                b.GetWorldVertices()
            );
        }

        if (a.Type == ShapeData.ShapeType.ConvexPolygon &&
            b.Type == ShapeData.ShapeType.Circle)
        {
            return Collision2DUtil.CircleVsConvexPolygon(
                b.GetWorldCenter(),
                b.GetWorldRadius(),
                a.GetWorldVertices()
            );
        }

        if (a.Type == ShapeData.ShapeType.ConvexPolygon &&
            b.Type == ShapeData.ShapeType.ConvexPolygon)
        {
            return Collision2DUtil.GetPolygonVsPolygonHit(
                a.GetWorldVertices(),
                b.GetWorldVertices(),
                out _
            );
        }

        return false;
    }

    public bool IsTouching(EntityLayer layer)
    {
        for (int i = 0; i < _contacts.Count; i++)
        {
            if ((_contacts[i].layer & layer) != 0)
                return true;
        }

        return false;
    }

    public bool IsTouching(ShapeData shape)
    {
        return _contactSet.Contains(shape);
    }

    public List<ShapeData> GetContacts(EntityLayer layer)
    {
        List<ShapeData> result = new();

        for (int i = 0; i < _contacts.Count; i++)
        {
            if ((_contacts[i].layer & layer) != 0)
                result.Add(_contacts[i].shape);
        }

        return result;
    }
}