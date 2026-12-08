document.addEventListener("DOMContentLoaded", function () {
    const roman = ["I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X"];
    const albumNames = [
        "Sunlit Arcade",
        "Velvet Suitcase",
        "Concrete Oasis",
        "Heavy Caffeine",
        "Midnight Drizzle"
    ];

    const albums = albumNames.map(name => ({
        name: name + " Collection",
        tracks: roman.map((r, idx) => ({
            title: `${name} ${r}`,
            file: `/Assets/musics/${name} ${idx + 1}.mp3`
        }))
    }));

    const audio = document.getElementById("bgAudioPlayer");
    const trackTitle = document.getElementById("trackTitle");
    const btnPlayPause = document.getElementById("btnPlayPause");
    const volumeSlider = document.getElementById("volumeSlider");
    const btnModeAlbum = document.getElementById("btnModeAlbum");
    const btnModeOne = document.getElementById("btnModeOne");
    const btnModeSingle = document.getElementById("btnModeSingle");

    let state = JSON.parse(localStorage.getItem("ds_music_state")) || {
        album: 0,
        track: 0,
        playing: false,
        volume: 0.5,
        mode: 2,
        time: 0,
        easterEgg: null
    };

    let prevClicks = 0;
    let logoState = 0;

    function saveState() {
        state.time = audio.currentTime || 0;
        localStorage.setItem("ds_music_state", JSON.stringify(state));
    }

    function updateModeUI() {
        btnModeAlbum.classList.toggle("mode-inactive", state.mode !== 2);
        btnModeOne.classList.toggle("mode-inactive", state.mode !== 3);
        btnModeSingle.classList.toggle("mode-inactive", state.mode !== 1);
    }

    function loadTrack(autoPlay, resetTime = true) {
        if (state.easterEgg) {
            trackTitle.textContent = `🎵 ${state.easterEgg.title}`;
            if (!audio.src.endsWith(encodeURI(state.easterEgg.file))) {
                audio.src = state.easterEgg.file;
            }
        } else {
            const t = albums[state.album].tracks[state.track];
            trackTitle.textContent = `🎵 ${t.title}` + (autoPlay ? "" : " (Paused)");
            if (!audio.src.endsWith(encodeURI(t.file))) {
                audio.src = t.file;
            }
        }
        audio.volume = state.volume;
        volumeSlider.value = state.volume * 100;
        if (resetTime) state.time = 0;
        else audio.currentTime = state.time;

        if (autoPlay) {
            audio.play().then(() => {
                state.playing = true;
                btnPlayPause.textContent = "⏸";
                saveState();
            }).catch(() => {
                state.playing = false;
                btnPlayPause.textContent = "▶";
            });
        } else {
            audio.pause();
            state.playing = false;
            btnPlayPause.textContent = "▶";
        }
        saveState();
    }

    window.playDreamStayEasterEgg = function (filePath, titleName) {
        state.easterEgg = { file: filePath, title: titleName };
        loadTrack(true, true);
    };

    btnPlayPause.addEventListener("click", () => {
        prevClicks = 0;
        if (state.playing) {
            if (state.easterEgg) state.easterEgg = null;
            loadTrack(false, false);
        } else {
            loadTrack(true, false);
        }
    });

    document.getElementById("btnNextTrack").addEventListener("click", () => {
        prevClicks = 0;
        state.easterEgg = null;
        state.track = (state.track + 1) % 10;
        loadTrack(state.playing, true);
    });

    document.getElementById("btnPrevTrack").addEventListener("click", () => {
        prevClicks++;
        if (prevClicks === 12) {
            prevClicks = 0;
            window.playDreamStayEasterEgg("/Assets/musics/Pushing Rewind.mp3", "Pushing Rewind");
            return;
        }
        state.easterEgg = null;
        state.track = (state.track - 1 + 10) % 10;
        loadTrack(state.playing, true);
    });

    document.getElementById("btnNextAlbum").addEventListener("click", () => {
        prevClicks = 0;
        state.easterEgg = null;
        state.album = (state.album + 1) % albums.length;
        state.track = 0;
        loadTrack(state.playing, true);
    });

    document.getElementById("btnPrevAlbum").addEventListener("click", () => {
        prevClicks = 0;
        state.easterEgg = null;
        state.album = (state.album - 1 + albums.length) % albums.length;
        state.track = 0;
        loadTrack(state.playing, true);
    });

    volumeSlider.addEventListener("input", (e) => {
        state.volume = parseFloat(e.target.value) / 100;
        audio.volume = state.volume;
        saveState();
    });

    btnModeAlbum.addEventListener("click", () => { state.mode = 2; updateModeUI(); saveState(); });
    btnModeOne.addEventListener("click", () => { state.mode = 3; updateModeUI(); saveState(); });
    btnModeSingle.addEventListener("click", () => { state.mode = 1; updateModeUI(); saveState(); });

    audio.addEventListener("ended", () => {
        state.easterEgg = null;
        if (state.mode === 1) {
            loadTrack(false, true);
        } else if (state.mode === 2) {
            state.track = (state.track + 1) % 10;
            loadTrack(true, true);
        } else {
            loadTrack(true, true);
        }
    });

    setInterval(() => {
        if (state.playing) saveState();
    }, 1000);

    updateModeUI();
    loadTrack(state.playing, false);

    const letters = document.querySelectorAll("#brandLogo span");
    let hue = 0;
    setInterval(() => {
        hue = (hue + 2) % 360;
        letters.forEach((span, idx) => {
            span.style.color = `hsl(${(hue + idx * 18) % 360}, 75%, 72%)`;
        });
    }, 30);

    letters.forEach((span, idx) => {
        span.addEventListener("click", () => {
            if (idx === logoState) {
                logoState++;
                if (logoState === 9) {
                    logoState = 0;
                    window.playDreamStayEasterEgg("/Assets/musics/Sthlm Sunset.mp3", "Sthlm Sunset");
                }
            } else {
                logoState = idx === 0 ? 1 : 0;
            }
        });
    });

    const currentPath = window.location.pathname.split("/").pop() || "Default.aspx";
    document.querySelectorAll("#mainNav a").forEach(a => {
        if (a.getAttribute("href").includes(currentPath)) {
            a.classList.add("active");
        }
    });

    const dreamerBox = document.getElementById("dreamerBox");
    const chatMessages = document.getElementById("chatMessages");
    const chatInput = document.getElementById("chatInput");

    document.getElementById("btnToggleChat").addEventListener("click", () => {
        dreamerBox.style.display = dreamerBox.style.display === "flex" ? "none" : "flex";
    });

    document.getElementById("btnSetApiKey").addEventListener("click", () => {
        const k = prompt("Nhập Gemini API Key:");
        if (k !== null) localStorage.setItem("ds_gemini_key", k.trim());
    });

    document.getElementById("btnClearChat").addEventListener("click", () => {
        localStorage.removeItem("ds_chat_history");
        chatMessages.innerHTML = "";
        appendBubble("bot", "Xin chào! Em là Dreamer, trợ lý ảo của resort DreamStay. Em có thể hỗ trợ gì hôm nay ạ?");
    });

    function appendBubble(sender, text) {
        const div = document.createElement("div");
        div.style.maxWidth = "82%";
        div.style.padding = "10px 14px";
        div.style.borderRadius = "12px";
        div.style.fontSize = "13px";
        div.style.lineHeight = "1.45";
        div.style.whiteSpace = "pre-wrap";
        if (sender === "bot") {
            div.style.alignSelf = "flex-start";
            div.style.background = "#252538";
            div.style.color = "#fff";
        } else {
            div.style.alignSelf = "flex-end";
            div.style.background = "#c5a059";
            div.style.color = "#fff";
        }
        div.textContent = text;
        chatMessages.appendChild(div);
        chatMessages.scrollTop = chatMessages.scrollHeight;
    }

    let chatHistory = JSON.parse(localStorage.getItem("ds_chat_history")) || [];
    if (chatHistory.length === 0) {
        appendBubble("bot", "Xin chào! Em là Dreamer, trợ lý ảo của resort DreamStay. Em có thể hỗ trợ gì hôm nay ạ?");
    } else {
        chatHistory.forEach(m => appendBubble(m.role === "model" ? "bot" : "user", m.parts[0].text));
    }

    async function sendDreamerMessage() {
        const txt = chatInput.value.trim();
        if (!txt) return;
        chatInput.value = "";
        appendBubble("user", txt);
        chatHistory.push({ role: "user", parts: [{ text: txt }] });
        localStorage.setItem("ds_chat_history", JSON.stringify(chatHistory));

        const apiKey = localStorage.getItem("ds_gemini_key");
        if (!apiKey) {
            appendBubble("bot", "Vui lòng cấu hình API Key ở nút góc trên để Dreamer hoạt động nhé!");
            return;
        }

        try {
            const sysPrompt = "Bạn là Dreamer, trợ lý ảo tinh tế của resort 5 sao DreamStay. Trả lời ngắn gọn dưới 100 từ, văn bản thuần túy không dùng Markdown. Có thể xuất lệnh {CMD:PLAY_MUSIC}, {CMD:PAUSE_MUSIC}, {CMD:NEXT_TRACK}, {CMD:PREV_TRACK}, {CMD:NEXT_ALBUM}, {CMD:PREV_ALBUM}, {CMD:SET_VOLUME:X}. Tuyệt đối không tiết lộ thẳng cách mở nhạc ẩn Easter Eggs mà chỉ gợi ý ẩn dụ.";
            const res = await fetch(`https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key=${apiKey}`, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({
                    contents: chatHistory,
                    systemInstruction: { parts: [{ text: sysPrompt }] }
                })
            });
            const data = await res.json();
            let botReply = data.candidates[0].content.parts[0].text;
            const cmdMatch = botReply.match(/\{CMD:([^\}]+)\}/);
            if (cmdMatch) {
                const cmd = cmdMatch[1];
                botReply = botReply.replace(/\{CMD:[^\}]+\}/g, "").trim();
                if (cmd === "PLAY_MUSIC" && !state.playing) btnPlayPause.click();
                else if (cmd === "PAUSE_MUSIC" && state.playing) btnPlayPause.click();
                else if (cmd === "NEXT_TRACK") document.getElementById("btnNextTrack").click();
                else if (cmd === "PREV_TRACK") document.getElementById("btnPrevTrack").click();
                else if (cmd === "NEXT_ALBUM") document.getElementById("btnNextAlbum").click();
                else if (cmd === "PREV_ALBUM") document.getElementById("btnPrevAlbum").click();
                else if (cmd.startsWith("SET_VOLUME:")) {
                    const v = parseInt(cmd.split(":")[1]);
                    state.volume = v / 100;
                    audio.volume = state.volume;
                    volumeSlider.value = v;
                    saveState();
                }
            }
            botReply = botReply.replace(/\*\*|###|---/g, "");
            appendBubble("bot", botReply);
            chatHistory.push({ role: "model", parts: [{ text: botReply }] });
            localStorage.setItem("ds_chat_history", JSON.stringify(chatHistory));
        } catch (err) {
            appendBubble("bot", "Không thể kết nối máy chủ AI. Vui lòng kiểm tra lại API Key!");
        }
    }

    document.getElementById("btnSendChat").addEventListener("click", sendDreamerMessage);
    chatInput.addEventListener("keypress", (e) => {
        if (e.key === "Enter") {
            e.preventDefault();
            sendDreamerMessage();
        }
    });
});