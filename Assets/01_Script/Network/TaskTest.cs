using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public class TaskTest : MonoBehaviour
{
    public Transform Cube;

    private void Start()
    {
        //Debug.Log("1. 주문 받기");
        //MakeCoffee(); // 연산량이 많아서 완료되어야 한다.
        //Debug.Log("2. 다음 손님 받기");
        Debug.Log("스타벅스에 오신 것을 환영합니다.");
    }

    private async void Update()
    {
        Cube.Rotate(new Vector3(0f, 0f, 90f * Time.deltaTime));

        if (Pointer.current.press.wasReleasedThisFrame)
        {
            // MakeCoffee(); // 동기 : 이 작업이 완료되어야 아래가 진행
            // 비동기 : 작업이 완료되지 않아도 진행
            //StartCoroutine(MakeCoffee_Coroutine());

            // 코루틴은 유니티에서 지원하는 비동기 함수 실행 방식
            // 1. 여러 프레임에 걸쳐서 뭔가 연출할 때 (지금까지 우리가 주로 사용한 이유)
            // 2. 시간이 오래 걸리는 작업이 끝날 때까지 게임을 멈추지 않기 위해
            //  - 시간 복잡도가 높은 연산 (반복문이 많다.)
            //  - 씬 전환같은 리소스 로딩
            //  - IO 작업 (파일 입출력)
            //  - 네트워크 통신 (인증, 데이터, 로직 등등)

            // 그러나 코루틴의 한계
            // 1. 함수의 결과값을 반환 받을 수 없다. (대안으로 콜백을 사용한다.)
            // 2. 콜백 지옥이 생긴다. -> 실행이 복잡해진다.
            // 3. 코루틴은 MonoBehaviour를 상속하는 클래스 내부에서만 쓸 수 있다.

            // ------------------------------------------------------------

            // Task : "비동기로 실행할 작업(함수)"을 나타내는 클래스
            // Task    - 반환값이 없는 작업
            // Task<T> - T를 반환하는 작업

            // 태스크 실행 방식 1
            //Task<long> task1 = new Task<long>(MakeCoffee);
            //task1.Start(); // 실행을 비동기로 한다. -> 미래에 완료될 내용

            // 태스크 실행 방식 2
            // 태스크의 장점은 비동기 함수를 동기 함수처럼 쓸 수 있다.
            long result = await Task.Run(MakeCoffee);
            Debug.Log("--------------------------------------------------");
            Debug.Log(result);

            // 콜백 방식을 이용해 데이터를 받을 수도 있다. (실행 방식 1의 task1이 있어야 한다.)
            //task1.ContinueWith((Task<long> t) => { Debug.Log($"결과값 : {t.Result}"); });

            // Task의 장점
            // - 비동기를 동기처럼 실행할 수 있다.
            // - 결과값을 반환받을 수 있다.
            // 단점
            // - Task 실행 내부에서 MonoBehaviour를 건들면 안된다.
            // - 이유: MonoBehaivour는 유니티의 메인 쓰레드에서 실행되는 이벤트 루프 내에서만
            // -      안전하게 조작되도록 설계 되었기 때문에 ..
        }
    }

    private long MakeCoffee()
    {
        long sum = 0;

        for (long i = 0; i < 10000000000; i++)
        {
            sum += i;
        }

        return sum;
    }

    private IEnumerator MakeCoffee_Coroutine()
    {
        long sum = 0;

        for (long i = 0; i < 1000; i++)
        {
            sum += i;
        }

        yield return new WaitForSeconds(2f);

        Debug.Log("2. 커피가 완성됐습니다!");
    }
}
