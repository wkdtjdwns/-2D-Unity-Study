using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Roulette : MonoBehaviour
{
    [SerializeField] private Transform piecePrefab; // 룰렛에 표시되는 정보 프리펩
    [SerializeField] private Transform linePrefab; // 정보들을 구분하는 선 프리펩
    [SerializeField] private Transform pieceParent; // 정보들이 배치되는 부모 Transform
    [SerializeField] private Transform lineParent; // 선들이 배치되는 부모 Transform
    [SerializeField] private RoulettePieceData[] roulettePieceDatas; // 룰렛에 표시되는 정보 배열

    [SerializeField] private int spinDuration; // 회전 시간
    [SerializeField] private Transform spinningRoulette; // 실제 회전하는 회전판 Transform
    [SerializeField] private AnimationCurve spinningCurve; // 회전 속도 제어를 위한 그래프

    private float pieceAngle; // 정보 하나가 배치되는 각도
    private float halfPieceAngle; // 정보 하나가 배치되는 각도의 절반 크기
    private float halfPieceAngleWithPaddings; // 선의 굵기를 고려한 Padding이 포함된 절반 크기

    private int accumulatedWeight; // 가중치 계산을 위한 변수
    private bool isSpinning = false; // 현재 회전중인지
    private int selectedIndex = 0; // 룰렛에서 선택된 아이템

    private void Awake()
    {
        // 정보들의 각도와 절반 크기를 적절히 정해주고
        pieceAngle = 360 / roulettePieceDatas.Length;
        halfPieceAngle = pieceAngle * 0.5f;
        halfPieceAngleWithPaddings = halfPieceAngle - (halfPieceAngle * 0.25f);

        // 정보들과 선을 소환함.
        SpawnPiecesAndLines();
        CalculateWeightsAndIndices();

        // 디버그
        // Debug.Log($"Index: {GetRandomIndex()}");
    }

    private void SpawnPiecesAndLines()
    {
        for (int i = 0; i < roulettePieceDatas.Length; ++i)
        {
            // 룰렛 조각 생성
            Transform piece = Instantiate(piecePrefab, pieceParent.position, Quaternion.identity, pieceParent);

            // 생성한 룰렛 조각의 정보 설정 (아이콘, 설명)
            piece.GetComponent<RoulettePiece>().Setup(roulettePieceDatas[i]);

            // 생성한 룰렛 조각 회전
            piece.RotateAround(pieceParent.position, Vector3.back, (pieceAngle * i));

            // 룰렛 선 생성
            Transform line = Instantiate(linePrefab, lineParent.position, Quaternion.identity, lineParent);

            // 생성한 선 회전 (룰렛 조각들의 사이를 구분하는 용도임)
            line.RotateAround(lineParent.position, Vector3.back, (pieceAngle * i) + halfPieceAngle);
        }
    }

    // 정보들의 가중치를 설정하는 함수
    private void CalculateWeightsAndIndices()
    {
        for (int i = 0; i < roulettePieceDatas.Length; i++)
        {
            roulettePieceDatas[i].index = i;

            // 예외처리, 혹시라도 chance 값이 0 이하면 1로 설정함.
            if (roulettePieceDatas[i].chance <= 0)
            {
                roulettePieceDatas[i].chance = 1;
            }

            // 4개의 아이템이 있고, chance가 각각 100, 100, 60, 40일 때
            // 0번 weight: 100 (0 + 100)
            // 1번 weight: 200 (100 + 100)
            // 2번 weight: 260 (200 + 60)
            // 3번 weight: 300 (260 + 40)
            // accumulatedWeight: 300 (마지막 weight 값)
            accumulatedWeight += roulettePieceDatas[i].chance;
            roulettePieceDatas[i].weight = accumulatedWeight;

            Debug.Log($"({roulettePieceDatas[i].index}){roulettePieceDatas[i].description}: {roulettePieceDatas[i].weight}");
        }
    }

    // 룰렛에서 당첨될 정보를 고르는 함수
    private int GetRandomIndex()
    {
        int weight = Random.Range(0, accumulatedWeight);

        for (int i = 0; i < roulettePieceDatas.Length; ++i)
        {
            if (roulettePieceDatas[i].weight > weight)
            {
                return i;
            }
        }

        return 0;
    }

    // RoulettePieceData를 매개변수로 하는 델리게이트를 선언하고 초기화 함.
    
    // 델리게이트란?
        // - C#에서 메서드를 참조할 수 있는 형식 중 하나임.
        // - 델리게이트를 사용하면 메서드를 변수에 저장하고, 필요할 때 그 변수를 통해 메서드를 호출할 수 있음.

    // 델리게이트의 특징
        // - 메서드 참조: 델리게이트는 특정 시그니처(매개변수와 반환 타입)에 맞는 메서드를 참조할 수 있음.
        // - 타입 안정성: 델리게이트는 컴파일 시 타입 검사를 하므로, 잘못된 타입의 메서드를 할당할 수 없음.
        // - 멀티캐스트: 델리게이트는 여러 메서드를 동시에 참조할 수 있음. (이벤트 처리 시 유용함)
    public void Spin(UnityAction<RoulettePieceData> action=null)
    {
        if (isSpinning) return;

        // 룰렛의 결과 값 선택
        selectedIndex = GetRandomIndex();

        // 선택된 결과의 중심 각도
        float angle = pieceAngle * selectedIndex;

        // 정확히 중심이 아닌 결과 값 범위 안의 임의의 각도 선택
        float leftOffset = (angle - halfPieceAngleWithPaddings) % 360;
        float rightOffset = (angle + halfPieceAngleWithPaddings) % 360;
        float randomAngle = Random.Range(leftOffset, rightOffset);

        // 목표 각도(targetAngle) = 결과 각도 + 360 * 회전 시간 * 회전 속도
        int rotateSpeed = 2;
        float targetAngle = (randomAngle + 360 * spinDuration * rotateSpeed);

        Debug.Log($"SelectedIndex: {selectedIndex}, Angle: {angle}");
        Debug.Log($"left / right / random: {leftOffset} / {rightOffset} / {randomAngle}");
        Debug.Log($"targetAngle: {targetAngle}");

        isSpinning = true;
        StartCoroutine(OnSpin(targetAngle, action));
    }

    private IEnumerator OnSpin(float end, UnityAction<RoulettePieceData> action)
    {
        float current = 0;
        float percent = 0;

        while (percent < 1)
        {
            current += Time.deltaTime;
            percent = current / spinDuration;

            // AnimationCurve.Evaluate()
            // - 인자로 값을 입력하면 그 값의 '커브'값을 리턴 받음.
            // - Lerp()를 좀 더 부드럽게 해줌.
            float z = Mathf.Lerp(0, end, spinningCurve.Evaluate(percent));
            spinningRoulette.rotation = Quaternion.Euler(0, 0, z);

            yield return null;
        }

        isSpinning = false;

        // action이 null이 아니면 룰렛의 회전이 종료되었을 때 호출할 메서드를 호출함.
        if (action != null) action.Invoke(roulettePieceDatas[selectedIndex]);
    }
}