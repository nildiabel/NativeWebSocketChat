using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;
using NativeWebSocket;

public class WebSocketClient : MonoBehaviour
{
    [Header("Configuració del WebSocket")]
    [SerializeField] private string websocketUrl = "wss://echo.websocket.org"; // Exemple de URL

    [Header("Tests des de l'editor")]
    [SerializeField] private string testMessage = "Hola des de Unity!";

    private TextElement messageDisplay;
    private WebSocket websocket;

    private async void Start()
    {
        await ConnectWebSocket();
    }

    private async Task ConnectWebSocket()
    {
        websocket = new WebSocket(websocketUrl);

        // Events del WebSocket
        websocket.OnOpen += () =>
        {
            Debug.Log("WebSocket connectat!");
        };

        websocket.OnError += (e) =>
        {
            Debug.LogError("WebSocket error: " + e);
        };

        websocket.OnClose += (e) =>
        {
            Debug.Log("WebSocket tancat!");
        };

        websocket.OnMessage += (bytes) =>
        {
            string message = Encoding.UTF8.GetString(bytes);
            Debug.Log("Missatge rebut: " + message);
        };

        await websocket.Connect();
    }

    public async void SendWebSocketMessage(string message)
    {
        if (websocket != null && websocket.State == WebSocketState.Open)
        {
            await websocket.SendText(message);
            Debug.Log("Missatge enviat: " + message);
        }
        else
        {
            Debug.LogWarning("No es pot enviar el missatge: connexió no oberta.");
        }
    }

    private void Update()
    {
        // Necessari per a WebGL i altres plataformes
        websocket?.DispatchMessageQueue();
    }

    private async void OnApplicationQuit()
    {
        if (websocket != null)
        {
            await websocket.Close();
        }
    }

    // Usa el camp serialitzat
    public void SendSerializedMessage()
    {
        if (string.IsNullOrEmpty(testMessage))
        {
            Debug.LogWarning("testMessage està buit, no envio res.");
            return;
        }

        SendWebSocketMessage(testMessage);
    }

    [ContextMenu("WebSocket/Enviar missatge de prova")]
    private void ContextSendTestMessage()
    {
        SendSerializedMessage();
    }
}
