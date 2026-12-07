using UnityEngine;


[ExecuteAlways]
[RequireComponent(typeof(Renderer))]
public class TextureTiler : MonoBehaviour
{
    public enum Axes { XY, XZ }

    [Tooltip("XY for front faces and backgrounds. XZ for the top of a floor.")]
    [SerializeField] private Axes _axes = Axes.XY;

    [Tooltip("How many world units ONE copy of the texture covers (1,1 = one tile per unit)")]
    [SerializeField] private Vector2 _tileWorldSize = Vector2.one;

    private static readonly int BaseMapST = Shader.PropertyToID("_BaseMap_ST");
    private Renderer _renderer;
    private MaterialPropertyBlock _block;

    private void OnEnable() => Apply();
    private void OnValidate() => Apply();

    private void Update()
    {
        if (!Application.isPlaying && transform.hasChanged)
        {
            Apply();
            transform.hasChanged = false;
        }
    }

    private void Apply()
    {
        if (_renderer == null) _renderer = GetComponent<Renderer>();
        if (_block == null) _block = new MaterialPropertyBlock();
        if (_tileWorldSize.x <= 0f || _tileWorldSize.y <= 0f) return;

        Vector3 size = transform.lossyScale;
        float x = size.x / _tileWorldSize.x;
        float y = (_axes == Axes.XY ? size.y : size.z) / _tileWorldSize.y;

        _renderer.GetPropertyBlock(_block);
        _block.SetVector(BaseMapST, new Vector4(x, y, 0f, 0f));
        _renderer.SetPropertyBlock(_block);
    }
}