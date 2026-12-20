// 원본: Assets/Script/Game/Data/SpawnFormation.cs
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;
using UnityEditor;

public class SpawnFormation : MonoBehaviour
{
    [SerializeField] private List<Vector3> positions = new List<Vector3>();

    public Vector3 GetPosition(int idx, float angle = 0f) => Quaternion.Euler(0, 0, angle) * positions[idx];   // 쿼터니언이 포지션보다 앞에 들어가야 회전적용이 됨... 반대로 곱하면 오류;;
    public List<Vector3> Positions { get { return positions; } }
    public int Count => positions.Count;

#if UNITY_EDITOR

    private void OnDrawGizmos()
    {
        GUIStyle style = new GUIStyle(EditorStyles.helpBox);
        style.normal.textColor = Color.white;
        style.alignment = TextAnchor.MiddleCenter;

        Color oldBG = GUI.backgroundColor;
        GUI.backgroundColor = Color.green;

        for (int i = 0; i < positions.Count; i++)
        {
            var worldPosition = transform.TransformPoint(positions[i]);
            //Gizmos.DrawCube(position, 0.5f * Vector3.one);
            Handles.Label(worldPosition, $"{i + 1}", style);
        }

        GUI.backgroundColor = oldBG;
    }


    //private void OnDrawGizmosSelected()
    //{
    //    Handles.color = new Color(1f, 1f, 1f, 0.5f);

    //    for (int i = 0; i < positions.Count; i++)
    //    {
    //        Vector3 worldPosition = transform.TransformPoint(positions[i]);

    //        EditorGUI.BeginChangeCheck();

    //        worldPosition = Handles.PositionHandle(worldPosition, Quaternion.identity);

    //        if (EditorGUI.EndChangeCheck())
    //        {
    //            Undo.RecordObject(this, "Move Spawn Position");

    //            positions[i] = transform.InverseTransformPoint(worldPosition);

    //            EditorUtility.SetDirty(this);
    //        }
    //    }
    //}
#endif
}
