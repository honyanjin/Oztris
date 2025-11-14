using UnityEngine;
using UnityEngine.Tilemaps;

// 고스트 피스: 현재 피스가 떨어질 예상 위치를 반투명하게 표시하는 클래스
public class Ghost : MonoBehaviour
{
    // 고스트 피스를 표시할 타일 (반투명한 타일)
    public Tile tile;
    
    // 메인 게임 보드 참조
    public Board mainBoard;
    
    // 추적할 피스 (현재 활성화된 피스)
    public Piece trackingPiece;

    // 고스트 피스의 타일맵 컴포넌트
    public Tilemap tilemap { get; private set; }
    
    // 고스트 피스의 셀 위치 배열
    public Vector3Int[] cells { get; private set; }
    
    // 고스트 피스의 위치
    public Vector3Int position { get; private set; }

    // 게임 오브젝트가 활성화될 때 호출되는 초기화 메서드
    private void Awake()
    {
        // 자식 오브젝트에서 Tilemap 컴포넌트 가져오기
        tilemap = GetComponentInChildren<Tilemap>();
        // 테트로미노는 항상 4개의 셀로 구성되므로 배열 크기를 4로 설정
        cells = new Vector3Int[4];
    }

    // 모든 Update 메서드가 실행된 후 호출되는 메서드
    // 피스의 위치가 결정된 후에 고스트 위치를 계산하기 위해 LateUpdate 사용
    private void LateUpdate()
    {
        // 이전 프레임의 고스트 타일 제거
        Clear();
        // 추적 중인 피스의 셀 위치 복사
        Copy();
        // 피스가 떨어질 위치 계산
        Drop();
        // 계산된 위치에 고스트 타일 배치
        Set();
    }

    // 이전 프레임에 그려진 고스트 타일을 제거하는 메서드
    private void Clear()
    {
        // 모든 고스트 셀에 대해 반복
        for (int i = 0; i < cells.Length; i++)
        {
            // 셀의 상대 위치 + 고스트의 절대 위치 = 실제 타일 위치
            Vector3Int tilePosition = cells[i] + position;
            // 해당 위치의 타일을 null로 설정하여 제거
            tilemap.SetTile(tilePosition, null);
        }
    }

    // 추적 중인 피스의 셀 위치를 고스트에 복사하는 메서드
    private void Copy()
    {
        // 피스의 모든 셀 위치를 고스트 셀 배열에 복사
        for (int i = 0; i < cells.Length; i++) {
            cells[i] = trackingPiece.cells[i];
        }
    }

    // 피스가 떨어질 수 있는 가장 아래 위치를 계산하는 메서드
    private void Drop()
    {
        // 추적 중인 피스의 현재 위치 가져오기
        Vector3Int position = trackingPiece.position;

        // 현재 피스의 Y 좌표
        int current = position.y;
        // 보드의 가장 아래쪽 위치 (보드 높이의 절반만큼 아래)
        int bottom = -mainBoard.boardSize.y / 2 - 1;

        // 피스의 위치를 확인하기 위해 임시로 보드에서 제거
        mainBoard.Clear(trackingPiece);

        // 현재 위치부터 보드 바닥까지 아래로 이동하며 유효한 위치 찾기
        for (int row = current; row >= bottom; row--)
        {
            // Y 좌표를 현재 행으로 설정
            position.y = row;

            // 이 위치가 유효한지 확인
            if (mainBoard.IsValidPosition(trackingPiece, position)) {
                // 유효하면 고스트 위치를 이 위치로 설정
                this.position = position;
            } else {
                // 유효하지 않으면 더 이상 아래로 내려갈 수 없으므로 중단
                break;
            }
        }

        // 피스를 다시 보드에 배치
        mainBoard.Set(trackingPiece);
    }

    // 계산된 위치에 고스트 타일을 배치하는 메서드
    private void Set()
    {
        // 모든 고스트 셀에 대해 반복
        for (int i = 0; i < cells.Length; i++)
        {
            // 셀의 상대 위치 + 고스트의 절대 위치 = 실제 타일 위치
            Vector3Int tilePosition = cells[i] + position;
            // 해당 위치에 고스트 타일 배치
            tilemap.SetTile(tilePosition, tile);
        }
    }

}
