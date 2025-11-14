using UnityEngine;
using UnityEngine.Tilemaps;
using TMPro;

// 게임 보드의 실행 순서를 -1로 설정하여 다른 스크립트보다 먼저 실행되도록 함
[DefaultExecutionOrder(-1)]
public class Board : MonoBehaviour
{
    // 타일맵 컴포넌트 (게임 보드의 타일을 표시하는 데 사용)
    public Tilemap tilemap { get; private set; }
    
    // 현재 활성화된 테트로미노 피스
    public Piece activePiece { get; private set; }

    // 사용 가능한 모든 테트로미노 데이터 배열
    public TetrominoData[] tetrominoes;
    
    // 보드의 크기 (가로 10, 세로 20)
    public Vector2Int boardSize = new Vector2Int(10, 20);
    
    // 새로운 피스가 생성될 위치
    public Vector3Int spawnPosition = new Vector3Int(-1, 8, 0);

    // 파이팅 메세지 TMP 컴포넌트
    public TMP_Text fightingMessage;

    // 파이팅 메세지 텍스트 배열
    public string[] fightingMessageText;

    // 현재 표시할 메시지의 인덱스
    private int currentMessageIndex = 0;

    // 보드의 경계 영역을 반환하는 프로퍼티
    public RectInt Bounds
    {
        get
        {
            // 보드의 왼쪽 하단 모서리 위치 계산 (보드 크기의 절반만큼 음수 방향으로 이동)
            Vector2Int position = new Vector2Int(-boardSize.x / 2, -boardSize.y / 2);
            // 계산된 위치와 크기로 경계 영역 반환
            return new RectInt(position, boardSize);
        }
    }

    // 게임 오브젝트가 활성화될 때 호출되는 초기화 메서드
    private void Awake()
    {
        // 자식 오브젝트에서 Tilemap 컴포넌트 가져오기
        tilemap = GetComponentInChildren<Tilemap>();
        // 자식 오브젝트에서 Piece 컴포넌트 가져오기
        activePiece = GetComponentInChildren<Piece>();

        // 모든 테트로미노 데이터 초기화 (셀과 월킥 데이터 설정)
        for (int i = 0; i < tetrominoes.Length; i++) {
            tetrominoes[i].Initialize();
        }
    }

    // 첫 프레임 업데이트 전에 호출되는 메서드
    private void Start()
    {
        // 게임 시작 시 첫 번째 피스 생성
        SpawnPiece();
    }

    // 새로운 테트로미노 피스를 생성하는 메서드
    public void SpawnPiece()
    {
        // 랜덤하게 테트로미노 선택 (0부터 tetrominoes 배열 길이까지)
        int random = Random.Range(0, tetrominoes.Length);
        TetrominoData data = tetrominoes[random];

        // 활성 피스를 초기화 (보드, 생성 위치, 데이터 전달)
        activePiece.Initialize(this, spawnPosition, data);

        // 생성 위치가 유효한지 확인
        if (IsValidPosition(activePiece, spawnPosition)) {
            // 유효하면 보드에 피스 배치
            Set(activePiece);
        } else {
            // 유효하지 않으면 게임 오버 (보드가 가득 찬 상태)
            GameOver();
        }
    }

    // 게임 오버 처리 메서드
    public void GameOver()
    {
        // 보드의 모든 타일 제거
        tilemap.ClearAllTiles();

        // 게임 오버 시 추가로 수행할 작업을 여기에 작성할 수 있습니다.
    }

    // 보드에 피스를 배치하는 메서드
    public void Set(Piece piece)
    {
        // 피스의 모든 셀에 대해 반복
        for (int i = 0; i < piece.cells.Length; i++)
        {
            // 셀의 상대 위치 + 피스의 절대 위치 = 실제 타일 위치
            Vector3Int tilePosition = piece.cells[i] + piece.position;
            // 해당 위치에 피스의 타일 설정
            tilemap.SetTile(tilePosition, piece.data.tile);
        }
    }

    // 보드에서 피스를 제거하는 메서드
    public void Clear(Piece piece)
    {
        // 피스의 모든 셀에 대해 반복
        for (int i = 0; i < piece.cells.Length; i++)
        {
            // 셀의 상대 위치 + 피스의 절대 위치 = 실제 타일 위치
            Vector3Int tilePosition = piece.cells[i] + piece.position;
            // 해당 위치의 타일을 null로 설정하여 제거
            tilemap.SetTile(tilePosition, null);
        }
    }

    // 주어진 위치에 피스를 배치할 수 있는지 확인하는 메서드
    public bool IsValidPosition(Piece piece, Vector3Int position)
    {
        // 보드의 경계 영역 가져오기
        RectInt bounds = Bounds;

        // 피스의 모든 셀이 유효한 위치에 있는지 확인
        for (int i = 0; i < piece.cells.Length; i++)
        {
            // 셀의 상대 위치 + 피스의 절대 위치 = 실제 타일 위치
            Vector3Int tilePosition = piece.cells[i] + position;

            // 보드 경계를 벗어난 타일은 유효하지 않음
            if (!bounds.Contains((Vector2Int)tilePosition)) {
                return false;
            }

            // 이미 타일이 존재하는 위치는 유효하지 않음 (다른 블록과 겹침)
            if (tilemap.HasTile(tilePosition)) {
                return false;
            }
        }

        // 모든 셀이 유효하면 true 반환
        return true;
    }

    // 가득 찬 줄을 모두 제거하는 메서드
    public void ClearLines()
    {
        // 보드의 경계 영역 가져오기
        RectInt bounds = Bounds;
        // 맨 아래 줄부터 시작
        int row = bounds.yMin;
        
        // 제거된 줄이 있는지 추적
        bool lineCleared = false;

        // 아래에서 위로 모든 줄을 확인
        while (row < bounds.yMax)
        {
            // 현재 줄이 가득 찬 경우
            if (IsLineFull(row)) {
                // 해당 줄을 제거하고 위의 블록들을 아래로 이동
                LineClear(row);
                lineCleared = true;
            } else {
                // 가득 차지 않았으면 다음 줄로 이동
                row++;
            }
            // 줄이 제거되면 row를 증가시키지 않음 (위의 블록이 내려왔으므로 같은 줄을 다시 확인)
        }
        
        // 줄이 제거되었으면 파이팅 메시지 업데이트
        if (lineCleared) {
            UpdateFightingMessage();
        }
    }

    // 파이팅 메세지 갱신
    public void UpdateFightingMessage()
    {
        // 메시지 배열과 TMP 컴포넌트가 유효한지 확인
        if (fightingMessage != null && fightingMessageText != null && fightingMessageText.Length > 0)
        {
            // 현재 인덱스의 메시지를 표시
            fightingMessage.text = fightingMessageText[currentMessageIndex];
            
            // 다음 메시지로 인덱스 증가 (배열 끝에 도달하면 0으로 리셋하여 순환)
            currentMessageIndex = (currentMessageIndex + 1) % fightingMessageText.Length;
        }
    }

    // 특정 줄이 가득 찼는지 확인하는 메서드
    public bool IsLineFull(int row)
    {
        // 보드의 경계 영역 가져오기
        RectInt bounds = Bounds;

        // 해당 줄의 모든 열을 확인
        for (int col = bounds.xMin; col < bounds.xMax; col++)
        {
            // 현재 열의 위치
            Vector3Int position = new Vector3Int(col, row, 0);

            // 하나라도 타일이 없으면 줄이 가득 차지 않음
            if (!tilemap.HasTile(position)) {
                return false;
            }
        }

        // 모든 열에 타일이 있으면 줄이 가득 참
        return true;
    }

    // 특정 줄을 제거하고 위의 블록들을 아래로 이동시키는 메서드
    public void LineClear(int row)
    {
        // 보드의 경계 영역 가져오기
        RectInt bounds = Bounds;

        // 해당 줄의 모든 타일 제거
        for (int col = bounds.xMin; col < bounds.xMax; col++)
        {
            Vector3Int position = new Vector3Int(col, row, 0);
            // 타일을 null로 설정하여 제거
            tilemap.SetTile(position, null);
        }

        // 제거된 줄 위의 모든 줄을 한 칸씩 아래로 이동
        while (row < bounds.yMax)
        {
            // 현재 줄의 모든 열에 대해
            for (int col = bounds.xMin; col < bounds.xMax; col++)
            {
                // 바로 위 줄의 타일 가져오기
                Vector3Int position = new Vector3Int(col, row + 1, 0);
                TileBase above = tilemap.GetTile(position);

                // 현재 줄에 위의 타일 복사
                position = new Vector3Int(col, row, 0);
                tilemap.SetTile(position, above);
            }

            // 다음 줄로 이동
            row++;
        }
    }

}
