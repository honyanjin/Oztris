using UnityEngine;
using UnityEngine.Tilemaps;

// 테트로미노의 7가지 타입을 나타내는 열거형
public enum Tetromino
{
    I,  // I-피스: 가로로 긴 직선 모양
    J,  // J-피스: L자 모양
    L,  // L-피스: 반대 방향 L자 모양
    O,  // O-피스: 정사각형 모양
    S,  // S-피스: S자 모양
    T,  // T-피스: T자 모양
    Z   // Z-피스: Z자 모양
}

// 테트로미노의 데이터를 저장하는 구조체
// Unity Inspector에서 편집 가능하도록 Serializable 속성 추가
[System.Serializable]
public struct TetrominoData
{
    // 이 테트로미노를 표시할 타일 (스프라이트, 색상 등)
    public Tile tile;
    
    // 이 데이터가 나타내는 테트로미노 타입
    public Tetromino tetromino;

    // 이 테트로미노의 초기 셀 위치 배열 (상대 좌표)
    public Vector2Int[] cells { get; private set; }
    
    // 이 테트로미노의 월킥 데이터 (회전 시 벽 충돌 처리용)
    public Vector2Int[,] wallKicks { get; private set; }

    // 테트로미노 데이터를 초기화하는 메서드
    // Data 클래스에서 셀 위치와 월킥 데이터를 가져와 설정
    public void Initialize()
    {
        // Data 클래스의 딕셔너리에서 이 테트로미노 타입의 셀 위치 가져오기
        cells = Data.Cells[tetromino];
        // Data 클래스의 딕셔너리에서 이 테트로미노 타입의 월킥 데이터 가져오기
        wallKicks = Data.WallKicks[tetromino];
    }

}
