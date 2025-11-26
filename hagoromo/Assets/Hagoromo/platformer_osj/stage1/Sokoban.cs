using UnityEngine;

public class Sokoban : MonoBehaviour
{
    int[,] map = new int[4, 3]{
        {4,3,3},
        {2,1,3},
        {0,2,3},
        {0,0,4}
    };

    int[,] state = new int[4, 3];
    //0 빔 1 플레이어 위치 2 짐 3 벽 4 목표위치
    int row = 1, col = 1;

    void Init()
    {
        state = map;
    }
    bool CheckClear()
    {
        bool flag = true;
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (state[i, j] == 4) flag = false;
            }
        }
        return flag;
    }
    void Move(Vector2Int dir)
    {
        var newPos = new Vector2Int(row, col) + dir;
        if (newPos.x < 0 || newPos.y < 0 || newPos.x >= 4 || newPos.y >= 3) return;
        if (state[newPos.x, newPos.y] == 2)//앞에 짐이 있으면
        {
            var n_newPos = newPos + dir;
            if (!(n_newPos.x < 0 || n_newPos.y < 0 || n_newPos.x >= 4 || n_newPos.y >= 3))
            {
                if (state[n_newPos.x, n_newPos.y] != 3)//벽이 아니면
                {
                    //짐 옮기기
                    state[row, col] = 0;
                    state[newPos.x, newPos.y] = 1;
                    state[n_newPos.x, n_newPos.y] = 2;
                    row = newPos.x;
                    col = newPos.y;
                    CheckClear();
                }
            }
        }
        else if (state[newPos.x, newPos.y] != 3 && state[newPos.x, newPos.y] != 4)
        {
            //플레이어 이동
            state[row, col] = 0;
            state[newPos.x, newPos.y] = 1;
            row = newPos.x;
            col = newPos.y;
        }
    }
}
