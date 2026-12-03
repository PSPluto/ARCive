using UnityEngine;

public class RobotController : MonoBehaviour
{
    void Start()
    {
        MeshCollider[] childParts = GetComponentsInChildren<MeshCollider>();
        int ignoreCount = 0;

        for (int i = 0; i < childParts.Length; i++)
        {
            for (int j = i + 1; j < childParts.Length; j++)
            {
                Physics.IgnoreCollision(childParts[i], childParts[j]);

                // 実際に衝突無視が有効になっているか確認
                if (Physics.GetIgnoreCollision(childParts[i], childParts[j]))
                {
                    ignoreCount++;
                }
                else
                {
                    Debug.LogWarning($"[衝突無視失敗] {childParts[i].name} と {childParts[j].name}");
                }
            }
        }

        Debug.Log($"[衝突無視完了] 対象コライダー数: {childParts.Length}個 / 登録ペア数: {ignoreCount}組");
    }
}