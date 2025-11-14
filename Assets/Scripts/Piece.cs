using UnityEngine;

// 현재 플레이어가 조작하는 테트로미노 피스를 관리하는 클래스
public class Piece : MonoBehaviour
{
    // 이 피스가 속한 게임 보드 참조
    public Board board { get; private set; }
    
    // 이 피스의 테트로미노 데이터 (타입, 타일, 셀 위치 등)
    public TetrominoData data { get; private set; }
    
    // 피스를 구성하는 셀들의 상대 위치 배열
    public Vector3Int[] cells { get; private set; }
    
    // 피스의 현재 절대 위치 (보드 상의 좌표)
    public Vector3Int position { get; private set; }
    
    // 현재 회전 상태 인덱스 (0, 1, 2, 3 = 0도, 90도, 180도, 270도)
    public int rotationIndex { get; private set; }

    // 피스가 자동으로 한 칸 아래로 이동하는 시간 간격 (초)
    public float stepDelay = 1f;
    
    // 이동 입력이 처리되는 최소 시간 간격 (초) - 너무 빠른 이동 방지
    public float moveDelay = 0.1f;
    
    // 피스가 고정되기까지의 대기 시간 (초) - 플레이어가 마지막 조정을 할 수 있는 시간
    public float lockDelay = 0.5f;

    // 다음 자동 이동(Step)이 발생할 시간
    private float stepTime;
    
    // 다음 이동 입력이 처리될 수 있는 시간
    private float moveTime;
    
    // 피스가 마지막으로 움직인 후 경과한 시간 (고정 타이머)
    private float lockTime;

    // 피스를 초기화하는 메서드
    public void Initialize(Board board, Vector3Int position, TetrominoData data)
    {
        // 피스의 데이터, 보드, 위치 설정
        this.data = data;
        this.board = board;
        this.position = position;

        // 회전 상태를 0 (초기 상태)로 설정
        rotationIndex = 0;
        // 다음 자동 이동 시간을 현재 시간 + stepDelay로 설정
        stepTime = Time.time + stepDelay;
        // 다음 이동 입력 처리 시간을 현재 시간 + moveDelay로 설정
        moveTime = Time.time + moveDelay;
        // 고정 타이머 초기화
        lockTime = 0f;

        // 셀 배열이 아직 생성되지 않았으면 생성
        if (cells == null) {
            cells = new Vector3Int[data.cells.Length];
        }

        // 데이터의 셀 위치를 피스의 셀 배열에 복사
        for (int i = 0; i < cells.Length; i++) {
            cells[i] = (Vector3Int)data.cells[i];
        }
    }

    // 매 프레임 호출되는 업데이트 메서드
    private void Update()
    {
        // 보드에서 현재 피스 제거 (이동/회전 전에 지우기)
        board.Clear(this);

        // 플레이어가 피스를 조정할 수 있는 시간을 측정
        // 피스가 움직이지 않으면 lockTime이 증가하여 일정 시간 후 고정됨
        lockTime += Time.deltaTime;

        // 회전 입력 처리
        // Q 키: 반시계 방향 회전
        if (Input.GetKeyDown(KeyCode.Q)) {
            Rotate(-1);
        // E 키: 시계 방향 회전
        } else if (Input.GetKeyDown(KeyCode.E)) {
            Rotate(1);
        }

        // 하드 드롭 입력 처리 (스페이스바: 즉시 바닥까지 떨어뜨림)
        if (Input.GetKeyDown(KeyCode.Space)) {
            HardDrop();
        }

        // 이동 입력 처리 (moveDelay 시간이 지나야 다음 이동 처리)
        // 이렇게 하면 키를 누르고 있어도 너무 빠르게 이동하지 않음
        if (Time.time > moveTime) {
            HandleMoveInputs();
        }

        // 자동으로 피스를 한 칸 아래로 이동 (stepDelay 시간마다)
        if (Time.time > stepTime) {
            Step();
        }

        // 보드에 현재 피스 배치 (이동/회전 후 다시 그리기)
        board.Set(this);
    }

    // 이동 입력을 처리하는 메서드
    private void HandleMoveInputs()
    {
        // 소프트 드롭 (S 키: 빠르게 아래로 이동)
        if (Input.GetKey(KeyCode.S))
        {
            // 아래로 이동 시도
            if (Move(Vector2Int.down)) {
                // 이동 성공 시 자동 이동 시간을 갱신하여 중복 이동 방지
                stepTime = Time.time + stepDelay;
            }
        }

        // 좌우 이동 입력 처리
        // A 키: 왼쪽으로 이동
        if (Input.GetKey(KeyCode.A)) {
            Move(Vector2Int.left);
        // D 키: 오른쪽으로 이동
        } else if (Input.GetKey(KeyCode.D)) {
            Move(Vector2Int.right);
        }
    }

    // 피스를 자동으로 한 칸 아래로 이동시키는 메서드
    private void Step()
    {
        // 다음 자동 이동 시간 갱신
        stepTime = Time.time + stepDelay;

        // 아래로 한 칸 이동 시도
        Move(Vector2Int.down);

        // 피스가 일정 시간 동안 움직이지 않았으면 고정
        if (lockTime >= lockDelay) {
            Lock();
        }
    }

    // 하드 드롭: 피스를 즉시 바닥까지 떨어뜨리는 메서드
    private void HardDrop()
    {
        // 더 이상 아래로 이동할 수 없을 때까지 반복
        while (Move(Vector2Int.down)) {
            continue;
        }

        // 바닥에 도달하면 즉시 고정
        Lock();
    }

    // 피스를 보드에 고정시키는 메서드
    private void Lock()
    {
        // 피스를 보드에 배치
        board.Set(this);
        // 가득 찬 줄이 있는지 확인하고 제거
        board.ClearLines();
        // 새로운 피스 생성
        board.SpawnPiece();
    }

    // 피스를 주어진 방향으로 이동시키는 메서드
    private bool Move(Vector2Int translation)
    {
        // 현재 위치를 복사
        Vector3Int newPosition = position;
        // X, Y 좌표에 이동량 추가
        newPosition.x += translation.x;
        newPosition.y += translation.y;

        // 새 위치가 유효한지 확인
        bool valid = board.IsValidPosition(this, newPosition);

        // 새 위치가 유효한 경우에만 이동
        if (valid)
        {
            // 위치 업데이트
            position = newPosition;
            // 다음 이동 입력 처리 시간 갱신
            moveTime = Time.time + moveDelay;
            // 피스가 움직였으므로 고정 타이머 초기화
            lockTime = 0f;
        }

        // 이동 성공 여부 반환
        return valid;
    }

    // 피스를 회전시키는 메서드
    private void Rotate(int direction)
    {
        // 회전 실패 시 되돌리기 위해 현재 회전 상태 저장
        int originalRotation = rotationIndex;

        // 회전 행렬을 사용하여 모든 셀 회전
        // 회전 인덱스 업데이트 (0-3 사이에서 순환)
        rotationIndex = Wrap(rotationIndex + direction, 0, 4);
        // 회전 행렬 적용
        ApplyRotationMatrix(direction);

        // 월킥 테스트 실패 시 회전 취소
        if (!TestWallKicks(rotationIndex, direction))
        {
            // 원래 회전 상태로 복원
            rotationIndex = originalRotation;
            // 반대 방향으로 회전하여 원래 상태로 되돌림
            ApplyRotationMatrix(-direction);
        }
    }

    // 회전 행렬을 사용하여 셀들을 회전시키는 메서드
    private void ApplyRotationMatrix(int direction)
    {
        // Data 클래스에서 회전 행렬 가져오기
        float[] matrix = Data.RotationMatrix;

        // 모든 셀에 회전 행렬 적용
        for (int i = 0; i < cells.Length; i++)
        {
            // 현재 셀의 위치를 Vector3로 변환
            Vector3 cell = cells[i];

            int x, y;

            // 테트로미노 타입에 따라 다른 회전 방식 적용
            switch (data.tetromino)
            {
                case Tetromino.I:
                case Tetromino.O:
                    // I와 O 피스는 오프셋 중심점(0.5, 0.5)에서 회전
                    // 정확한 회전을 위해 0.5를 빼고 회전 후 다시 올림
                    cell.x -= 0.5f;
                    cell.y -= 0.5f;
                    // 회전 행렬 적용 (올림 함수 사용)
                    x = Mathf.CeilToInt((cell.x * matrix[0] * direction) + (cell.y * matrix[1] * direction));
                    y = Mathf.CeilToInt((cell.x * matrix[2] * direction) + (cell.y * matrix[3] * direction));
                    break;

                default:
                    // 다른 피스들은 일반적인 회전 행렬 적용 (반올림 사용)
                    x = Mathf.RoundToInt((cell.x * matrix[0] * direction) + (cell.y * matrix[1] * direction));
                    y = Mathf.RoundToInt((cell.x * matrix[2] * direction) + (cell.y * matrix[3] * direction));
                    break;
            }

            // 회전된 좌표로 셀 위치 업데이트
            cells[i] = new Vector3Int(x, y, 0);
        }
    }

    // 월킥 테스트를 수행하는 메서드
    // 회전 시 벽에 부딪히면 피스를 이동시켜 회전을 가능하게 함
    private bool TestWallKicks(int rotationIndex, int rotationDirection)
    {
        // 현재 회전 상태와 방향에 맞는 월킥 인덱스 계산
        int wallKickIndex = GetWallKickIndex(rotationIndex, rotationDirection);

        // 월킥 데이터의 모든 오프셋을 순서대로 테스트
        for (int i = 0; i < data.wallKicks.GetLength(1); i++)
        {
            // 월킥 오프셋 가져오기
            Vector2Int translation = data.wallKicks[wallKickIndex, i];

            // 이 오프셋으로 이동이 가능하면 성공
            if (Move(translation)) {
                return true;
            }
        }

        // 모든 월킥 시도 실패
        return false;
    }

    // 월킥 데이터 배열의 인덱스를 계산하는 메서드
    private int GetWallKickIndex(int rotationIndex, int rotationDirection)
    {
        // 기본 인덱스는 회전 인덱스 * 2
        int wallKickIndex = rotationIndex * 2;

        // 반시계 방향 회전인 경우 인덱스 감소
        if (rotationDirection < 0) {
            wallKickIndex--;
        }

        // 인덱스를 배열 범위 내로 래핑
        return Wrap(wallKickIndex, 0, data.wallKicks.GetLength(0));
    }

    // 값을 주어진 범위 내로 래핑하는 메서드 (순환)
    private int Wrap(int input, int min, int max)
    {
        // 최소값보다 작으면 최대값 쪽으로 래핑
        if (input < min) {
            return max - (min - input) % (max - min);
        // 최대값보다 크거나 같으면 최소값 쪽으로 래핑
        } else {
            return min + (input - min) % (max - min);
        }
    }

}
