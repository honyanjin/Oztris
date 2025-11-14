using System.Collections.Generic;
using UnityEngine;

// 테트로미노의 셀 위치, 회전 행렬, 월킥 데이터를 저장하는 정적 데이터 클래스
public static class Data
{
    // 90도 회전을 위한 코사인 값 (π/2 = 90도)
    public static readonly float cos = Mathf.Cos(Mathf.PI / 2f);
    // 90도 회전을 위한 사인 값
    public static readonly float sin = Mathf.Sin(Mathf.PI / 2f);
    // 2D 회전 행렬 [cos, sin, -sin, cos] 형태로 저장
    // 이 행렬을 사용하여 벡터를 90도 회전시킴
    public static readonly float[] RotationMatrix = new float[] { cos, sin, -sin, cos };

    // 각 테트로미노 타입별 초기 셀 위치를 저장하는 딕셔너리
    // 셀 위치는 중심점(0,0)을 기준으로 한 상대 좌표
    public static readonly Dictionary<Tetromino, Vector2Int[]> Cells = new Dictionary<Tetromino, Vector2Int[]>()
    {
        // I-피스: 가로로 긴 직선 모양 (4개 셀)
        { Tetromino.I, new Vector2Int[] { new Vector2Int(-1, 1), new Vector2Int( 0, 1), new Vector2Int( 1, 1), new Vector2Int( 2, 1) } },
        // J-피스: L자 모양 (4개 셀)
        { Tetromino.J, new Vector2Int[] { new Vector2Int(-1, 1), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 1, 0) } },
        // L-피스: 반대 방향 L자 모양 (4개 셀)
        { Tetromino.L, new Vector2Int[] { new Vector2Int( 1, 1), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 1, 0) } },
        // O-피스: 정사각형 모양 (4개 셀)
        { Tetromino.O, new Vector2Int[] { new Vector2Int( 0, 1), new Vector2Int( 1, 1), new Vector2Int( 0, 0), new Vector2Int( 1, 0) } },
        // S-피스: S자 모양 (4개 셀)
        { Tetromino.S, new Vector2Int[] { new Vector2Int( 0, 1), new Vector2Int( 1, 1), new Vector2Int(-1, 0), new Vector2Int( 0, 0) } },
        // T-피스: T자 모양 (4개 셀)
        { Tetromino.T, new Vector2Int[] { new Vector2Int( 0, 1), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 1, 0) } },
        // Z-피스: Z자 모양 (4개 셀)
        { Tetromino.Z, new Vector2Int[] { new Vector2Int(-1, 1), new Vector2Int( 0, 1), new Vector2Int( 0, 0), new Vector2Int( 1, 0) } },
    };

    // I-피스 전용 월킥 데이터
    // 월킥: 회전 시 벽에 부딪혔을 때 피스를 이동시켜 회전을 가능하게 하는 기법
    // 각 행은 회전 상태와 방향에 따른 월킥 오프셋을 나타냄
    private static readonly Vector2Int[,] WallKicksI = new Vector2Int[,] {
        // 0→1 회전 (시계 방향)
        { new Vector2Int(0, 0), new Vector2Int(-2, 0), new Vector2Int( 1, 0), new Vector2Int(-2,-1), new Vector2Int( 1, 2) },
        // 1→0 회전 (반시계 방향)
        { new Vector2Int(0, 0), new Vector2Int( 2, 0), new Vector2Int(-1, 0), new Vector2Int( 2, 1), new Vector2Int(-1,-2) },
        // 1→2 회전 (시계 방향)
        { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int( 2, 0), new Vector2Int(-1, 2), new Vector2Int( 2,-1) },
        // 2→1 회전 (반시계 방향)
        { new Vector2Int(0, 0), new Vector2Int( 1, 0), new Vector2Int(-2, 0), new Vector2Int( 1,-2), new Vector2Int(-2, 1) },
        // 2→3 회전 (시계 방향)
        { new Vector2Int(0, 0), new Vector2Int( 2, 0), new Vector2Int(-1, 0), new Vector2Int( 2, 1), new Vector2Int(-1,-2) },
        // 3→2 회전 (반시계 방향)
        { new Vector2Int(0, 0), new Vector2Int(-2, 0), new Vector2Int( 1, 0), new Vector2Int(-2,-1), new Vector2Int( 1, 2) },
        // 3→0 회전 (시계 방향)
        { new Vector2Int(0, 0), new Vector2Int( 1, 0), new Vector2Int(-2, 0), new Vector2Int( 1,-2), new Vector2Int(-2, 1) },
        // 0→3 회전 (반시계 방향)
        { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int( 2, 0), new Vector2Int(-1, 2), new Vector2Int( 2,-1) },
    };

    // J, L, O, S, T, Z 피스용 월킥 데이터
    // I-피스와 다른 월킥 패턴을 사용
    private static readonly Vector2Int[,] WallKicksJLOSTZ = new Vector2Int[,] {
        // 0→1 회전 (시계 방향)
        { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(-1, 1), new Vector2Int(0,-2), new Vector2Int(-1,-2) },
        // 1→0 회전 (반시계 방향)
        { new Vector2Int(0, 0), new Vector2Int( 1, 0), new Vector2Int( 1,-1), new Vector2Int(0, 2), new Vector2Int( 1, 2) },
        // 1→2 회전 (시계 방향)
        { new Vector2Int(0, 0), new Vector2Int( 1, 0), new Vector2Int( 1,-1), new Vector2Int(0, 2), new Vector2Int( 1, 2) },
        // 2→1 회전 (반시계 방향)
        { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(-1, 1), new Vector2Int(0,-2), new Vector2Int(-1,-2) },
        // 2→3 회전 (시계 방향)
        { new Vector2Int(0, 0), new Vector2Int( 1, 0), new Vector2Int( 1, 1), new Vector2Int(0,-2), new Vector2Int( 1,-2) },
        // 3→2 회전 (반시계 방향)
        { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(-1,-1), new Vector2Int(0, 2), new Vector2Int(-1, 2) },
        // 3→0 회전 (시계 방향)
        { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(-1,-1), new Vector2Int(0, 2), new Vector2Int(-1, 2) },
        // 0→3 회전 (반시계 방향)
        { new Vector2Int(0, 0), new Vector2Int( 1, 0), new Vector2Int( 1, 1), new Vector2Int(0,-2), new Vector2Int( 1,-2) },
    };

    // 각 테트로미노 타입별 월킥 데이터를 매핑하는 딕셔너리
    public static readonly Dictionary<Tetromino, Vector2Int[,]> WallKicks = new Dictionary<Tetromino, Vector2Int[,]>()
    {
        { Tetromino.I, WallKicksI },           // I-피스는 전용 월킥 데이터 사용
        { Tetromino.J, WallKicksJLOSTZ },      // J-피스는 공통 월킥 데이터 사용
        { Tetromino.L, WallKicksJLOSTZ },      // L-피스는 공통 월킥 데이터 사용
        { Tetromino.O, WallKicksJLOSTZ },      // O-피스는 공통 월킥 데이터 사용
        { Tetromino.S, WallKicksJLOSTZ },      // S-피스는 공통 월킥 데이터 사용
        { Tetromino.T, WallKicksJLOSTZ },      // T-피스는 공통 월킥 데이터 사용
        { Tetromino.Z, WallKicksJLOSTZ },      // Z-피스는 공통 월킥 데이터 사용
    };

}
