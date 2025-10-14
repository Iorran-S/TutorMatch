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

document.getElementById("btnJoin").addEventListener("click", async () => {
    userName = document.getElementById("inputName").value.trim();
    userRole = document.getElementById("inputRole").value;
    currentRoom = document.getElementById("selectRoom").value;

    if (!userName || !currentRoom) return alert("Preencha nome e escolha uma sala");

    if (connection.state === "Disconnected") {
        await connection.start();
    }

    await connection.invoke("JoinRoom", currentRoom);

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

connection.on("ReceiveMessage", (user, role, message) => {
    const msgEl = document.createElement("div");
    msgEl.innerHTML = `<strong>${user} (${role}):</strong> ${message}`;
    messagesEl.appendChild(msgEl);
    messagesEl.scrollTop = messagesEl.scrollHeight;
});
