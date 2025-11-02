const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chathub")
    .build();

let currentRoom = null;
let userName = null;
let userRole = null;

const messagesEl = document.getElementById("messages");
const roomTitle = document.getElementById("roomTitle");
const roomSubtitle = document.getElementById("roomSubtitle");
const connectionState = document.getElementById("connectionState");

// 🔄 Preencher nome e papel com dados da sessão
fetch("/Account/GetSessionUser")
    .then(res => res.json())
    .then(data => {
        if (data.username) {
            document.getElementById("inputName").value = data.username;
            document.getElementById("inputName").readOnly = true;
            userName = data.username;
        }
        if (data.role) {
            document.getElementById("inputRole").value = data.role;
            document.getElementById("inputRole").disabled = true;
            userRole = data.role;
        }
    });

document.getElementById("btnJoin").addEventListener("click", async () => {
    // Se os dados já vieram da sessão, não precisa pegar de novo
    if (!userName) userName = document.getElementById("inputName").value.trim();
    if (!userRole) userRole = document.getElementById("inputRole").value;
    currentRoom = document.getElementById("selectRoom").value;

    if (!userName || !currentRoom) return alert("Preencha nome e escolha uma sala");

    if (connection.state === "Disconnected") {
        await connection.start();
    }

    await connection.invoke("JoinRoom", currentRoom);

    roomTitle.innerText = currentRoom;
    roomTitle.innerText = currentRoom;
    roomSubtitle.innerText = `${userName} (${userRole}) conectado`;
    connectionState.innerText = "conectado";

    document.getElementById("btnJoin").disabled = true;
    document.getElementById("btnLeave").disabled = false;
});

document.getElementById("btnLeave").addEventListener("click", async () => {
    await connection.invoke("LeaveRoom", currentRoom);
    await connection.stop();

    roomTitle.innerText = "Nenhuma sala";
    roomSubtitle.innerText = "Escolha uma sala e clique em Entrar";
    connectionState.innerText = "desconectado";

    document.getElementById("btnJoin").disabled = false;
    document.getElementById("btnLeave").disabled = true;
    messagesEl.innerHTML = "";
});

document.getElementById("sendBtn").addEventListener("click", async () => {
    const msgInput = document.getElementById("messageInput");
    const message = msgInput.value.trim();
    if (!message) return;

    await connection.invoke("SendMessage", currentRoom, userName, userRole, message);
    msgInput.value = "";
});

document.getElementById("btnCalendar").addEventListener("click", () => {
    window.location.href = "/Lesson/Index";
});


connection.on("ReceiveMessage", (user, role, message) => {
    const msgEl = document.createElement("div");
    msgEl.innerHTML = `<strong>${user} (${role}):</strong> ${message}`;
    messagesEl.appendChild(msgEl);
    messagesEl.scrollTop = messagesEl.scrollHeight;
});
