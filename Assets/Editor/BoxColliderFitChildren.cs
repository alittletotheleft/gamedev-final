// Because Unity hates me

using UnityEditor;
using UnityEngine;

public static class BoxColliderFitChildren
{
    [MenuItem("CONTEXT/BoxCollider/Fit to Children")]
    private static void FitToChildren(MenuCommand command)
    {
        BoxCollider boxCollider = (BoxCollider)command.context;
        Renderer[] renderers = boxCollider.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
        {
            Debug.LogWarning("[BoxCollider]: No Renderer components found on this GameObject or its children.");
            return;
        }

        Undo.RecordObject(boxCollider, "Fit BoxCollider to Children");

        Bounds combinedBounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            combinedBounds.Encapsulate(renderers[i].bounds);
        }

        Transform t = boxCollider.transform;
        boxCollider.center = t.InverseTransformPoint(combinedBounds.center);

        Vector3 worldSize = combinedBounds.size;
        Vector3 lossyScale = t.lossyScale;
        boxCollider.size = new Vector3(
            lossyScale.x != 0f ? worldSize.x / lossyScale.x : 0f,
            lossyScale.y != 0f ? worldSize.y / lossyScale.y : 0f,
            lossyScale.z != 0f ? worldSize.z / lossyScale.z : 0f
        );

        EditorUtility.SetDirty(boxCollider);
    }
}
