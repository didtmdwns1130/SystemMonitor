using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

public static class Server
{
    // 서버 리스너 객체 (클라이언트 접속 대기용)
    private static TcpListener? listener;

    public static void Start()
    {
        // 모든 IP(Any) + 포트 9000에서 TCP 리스너 생성
        listener = new TcpListener(IPAddress.Any, 9000);

        // 서버 시작
        listener.Start();
        Console.WriteLine("[HOST] Server started on port 9000");

        // 비동기 태스크로 클라이언트 접속 감지 루프 실행
        Task.Run(async () =>
        {
            while (true)
            {
                // 클라이언트 접속 대기 (await 방식)
                var client = await listener.AcceptTcpClientAsync();
                Console.WriteLine("[HOST] Client Connected");

                // 클라이언트 처리 메서드 호출 (fire-and-forget)
                _ = HandleClient(client);
            }
        });
    }

    // 클라이언트 1명을 전담 처리하는 메서드
    private static async Task HandleClient(TcpClient client)
    {
        // 네트워크 스트림 가져오기 (using으로 자동 정리됨)
        using var stream = client.GetStream();

        // 읽기 버퍼 크기 1024바이트
        var buffer = new byte[1024];

        // 클라이언트 연결이 유지되는 동안 메시지 반복 수신
        while (client.Connected)
        {
            // 스트림에서 데이터 읽기 (bytes = 읽은 바이트 수)
            int bytes = await stream.ReadAsync(buffer, 0, buffer.Length);

            // 0 이하이면 연결이 끊긴 것 → 루프 탈출
            if (bytes <= 0) break;

            // UTF8 문자열로 변환
            string msg = Encoding.UTF8.GetString(buffer, 0, bytes);

            // 서버 콘솔 출력
            Console.WriteLine("[HOST] Received: " + msg);
        }
    }
}
