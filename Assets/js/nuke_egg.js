(function () {
    if (window.__dsNukeLoaded) return;
    window.__dsNukeLoaded = true;

    const seq = [0, 100, 0, 100];
    let step = 0;
    let lastEdge = null;
    let coverOpen = false;
    let active = false;
    let lastActivity = Date.now();
    const AFK_THRESHOLD_MS = 30 * 1000;

    function injectStyles() {
        if (document.getElementById("dsNukeStyles")) return;
        const style = document.createElement("style");
        style.id = "dsNukeStyles";
        style.textContent = `
            @keyframes dsNukeShake {
                0%,100% { transform: translate(0, 0) rotate(0); }
                15% { transform: translate(-8px, 5px) rotate(-0.8deg); }
                30% { transform: translate(9px, -6px) rotate(0.9deg); }
                45% { transform: translate(-7px, -4px) rotate(-0.6deg); }
                60% { transform: translate(6px, 7px) rotate(0.7deg); }
                75% { transform: translate(-5px, 3px) rotate(-0.4deg); }
                90% { transform: translate(4px, -5px) rotate(0.4deg); }
            }
            @keyframes dsStripeMove {
                from { background-position: 0 0; }
                to { background-position: 48px 0; }
            }
            @keyframes dsFlashFade {
                0% { opacity: 0; }
                15% { opacity: 1; }
                100% { opacity: 0; }
            }
            @keyframes dsHolyReveal {
                0% { opacity: 0; transform: scale(0.95); }
                24% { opacity: 1; transform: scale(1.04); }
                52% { opacity: 0.96; transform: scale(1.02); }
                100% { opacity: 0; transform: scale(1.12); }
            }
            @keyframes dsFloatIn {
                from { opacity: 0; transform: translateY(16px) scale(0.85); }
                to { opacity: 1; transform: translateY(0) scale(1); }
            }
            .ds-nuke-shaking { animation: dsNukeShake 0.22s infinite; }
            #dsNukeDock {
                position: fixed;
                left: 18px;
                bottom: 18px;
                z-index: 99990;
                display: flex;
                align-items: center;
                gap: 10px;
                animation: dsFloatIn 0.28s ease-out;
                font-family: Montserrat, system-ui, sans-serif;
            }
            #dsNukeBox {
                position: relative;
                width: 62px;
                height: 62px;
                border-radius: 14px;
                background: #1b1b28;
                border: 2px solid #f1c40f;
                box-shadow: 0 8px 24px rgba(0,0,0,0.45);
                display: flex;
                align-items: center;
                justify-content: center;
                overflow: visible;
            }
            #dsNukeCore {
                width: 44px;
                height: 44px;
                border-radius: 50%;
                border: 2px solid #7f1d1d;
                background: radial-gradient(circle at 35% 30%, #ff6b6b, #c0392b 70%, #7f1d1d);
                color: #fff;
                font-size: 20px;
                font-weight: 700;
                cursor: pointer;
                display: flex;
                align-items: center;
                justify-content: center;
                box-shadow: 0 0 12px rgba(231,76,60,0.65);
            }
            #dsNukeCover {
                position: absolute;
                inset: 0;
                border-radius: 12px;
                background: rgba(255,255,255,0.22);
                border: 1px solid rgba(255,255,255,0.55);
                backdrop-filter: blur(2px);
                cursor: pointer;
                transform-origin: top center;
                transition: transform 0.3s cubic-bezier(.2,.8,.2,1), opacity 0.25s;
                display: flex;
                align-items: center;
                justify-content: center;
                color: #f1c40f;
                font-size: 11px;
                font-weight: 700;
            }
            #dsNukeCover.open {
                transform: rotateX(115deg) translateY(-6px);
                opacity: 0.25;
                pointer-events: none;
            }
            #dsNukeTip {
                background: rgba(27,27,40,0.95);
                color: #f1c40f;
                border: 1px solid #f1c40f;
                border-radius: 10px;
                padding: 8px 12px;
                font-size: 12px;
                font-weight: 600;
                box-shadow: 0 8px 20px rgba(0,0,0,0.35);
                display: none;
                white-space: nowrap;
            }
            #dsNukeOverlay {
                position: fixed;
                inset: 0;
                z-index: 99999;
                pointer-events: auto;
            }
            .ds-hazard-bar {
                position: fixed;
                left: 0;
                right: 0;
                height: 22px;
                z-index: 100001;
                background: repeating-linear-gradient(-45deg, #f1c40f, #f1c40f 12px, #111 12px, #111 24px);
                background-size: 48px 48px;
                animation: dsStripeMove 0.6s linear infinite;
            }
            .ds-hazard-top { top: 0; }
            .ds-hazard-bottom { bottom: 0; }
            #dsNukeFlash {
                position: fixed;
                inset: 0;
                background: #fff;
                z-index: 100003;
                pointer-events: none;
                animation: dsFlashFade 1.2s ease-out forwards;
            }
            #dsRestoreFlash {
                position: fixed;
                inset: 0;
                background: radial-gradient(circle at 50% 45%, #ffffff 0%, #fff9db 38%, #fde68a 70%, #ffffff 100%);
                z-index: 100005;
                pointer-events: none;
                animation: dsHolyReveal 1.35s ease-out forwards;
            }
            #dsNukeCanvas {
                position: fixed;
                inset: 0;
                z-index: 100002;
                pointer-events: none;
            }
            #dsBuildScene {
                position: fixed;
                inset: 0;
                z-index: 100000;
                background: radial-gradient(circle at 50% 25%, #232742, #10121e 78%);
                color: #fff;
                display: flex;
                flex-direction: column;
                align-items: center;
                justify-content: center;
                gap: 12px;
                padding: 28px 18px;
                opacity: 0;
                transition: opacity 0.55s ease;
                text-align: center;
                font-family: Montserrat, system-ui, sans-serif;
            }
            .ds-pixel-frame {
                position: relative;
                width: min(1020px, 95vw);
                max-height: 68vh;
                aspect-ratio: 2 / 1;
                border-radius: 14px;
                overflow: hidden;
                border: 3px solid #334155;
                box-shadow: 0 20px 48px rgba(0,0,0,0.58), inset 0 0 0 2px rgba(241,196,15,0.22);
                background: #0f172a;
            }
            #dsPixelCanvas {
                width: 100%;
                height: 100%;
                display: block;
                image-rendering: pixelated;
                image-rendering: crisp-edges;
            }
            .ds-bubble {
                position: absolute;
                top: 10px;
                left: 16px;
                background: rgba(255,255,255,0.96);
                color: #131324;
                font-size: 12px;
                font-weight: 700;
                padding: 6px 14px;
                border-radius: 10px;
                border: 2px solid #1e293b;
                box-shadow: 0 4px 0 rgba(15,23,42,0.45);
                white-space: nowrap;
                z-index: 6;
                pointer-events: none;
            }
            .ds-progress-wrap {
                width: min(520px, 86vw);
                height: 14px;
                background: #1b1e30;
                border-radius: 6px;
                overflow: hidden;
                border: 2px solid #475569;
                box-shadow: inset 0 2px 4px rgba(0,0,0,0.5);
            }
            #dsBuildBar {
                width: 0%;
                height: 100%;
                background: repeating-linear-gradient(-45deg, #f1c40f, #f1c40f 10px, #d99b1e 10px, #d99b1e 20px);
                transition: width 0.25s steps(8, end);
            }
            .ds-build-btn {
                border: 2px solid #1e293b;
                border-radius: 10px;
                padding: 10px 22px;
                font-size: 13px;
                font-weight: 700;
                cursor: pointer;
                background: #f1c40f;
                color: #131324;
                box-shadow: 0 4px 0 #92400e;
                transition: transform 0.1s ease, box-shadow 0.1s ease;
            }
            .ds-build-btn:active {
                transform: translateY(3px);
                box-shadow: 0 1px 0 #92400e;
            }
            #dsRestoreBtn {
                background: #22c55e;
                color: #fff;
                box-shadow: 0 4px 0 #14532d;
            }
            #dsRestoreBtn:active {
                box-shadow: 0 1px 0 #14532d;
            }
        `;
        document.head.appendChild(style);
    }

    function playSiren() {
        try {
            const ctx = new (window.AudioContext || window.webkitAudioContext)();
            const osc = ctx.createOscillator();
            const gain = ctx.createGain();
            osc.type = "sawtooth";
            osc.frequency.setValueAtTime(520, ctx.currentTime);
            osc.frequency.linearRampToValueAtTime(880, ctx.currentTime + 0.4);
            osc.frequency.linearRampToValueAtTime(520, ctx.currentTime + 0.8);
            osc.frequency.linearRampToValueAtTime(920, ctx.currentTime + 1.15);
            gain.gain.setValueAtTime(0.08, ctx.currentTime);
            gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + 1.2);
            osc.connect(gain);
            gain.connect(ctx.destination);
            osc.start();
            osc.stop(ctx.currentTime + 1.2);
        } catch (e) {}
    }

    function playBoom() {
        try {
            const ctx = new (window.AudioContext || window.webkitAudioContext)();
            const len = ctx.sampleRate * 1.5;
            const buf = ctx.createBuffer(1, len, ctx.sampleRate);
            const data = buf.getChannelData(0);
            for (let i = 0; i < len; i++) {
                data[i] = (Math.random() * 2 - 1) * Math.pow(1 - i / len, 1.8);
            }
            const src = ctx.createBufferSource();
            src.buffer = buf;
            const filter = ctx.createBiquadFilter();
            filter.type = "lowpass";
            filter.frequency.setValueAtTime(220, ctx.currentTime);
            filter.frequency.exponentialRampToValueAtTime(45, ctx.currentTime + 1.4);
            const gain = ctx.createGain();
            gain.gain.setValueAtTime(0.45, ctx.currentTime);
            gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + 1.5);
            src.connect(filter);
            filter.connect(gain);
            gain.connect(ctx.destination);
            src.start();
        } catch (e) {}
    }

    function playWhistle() {
        try {
            const ctx = new (window.AudioContext || window.webkitAudioContext)();
            const osc = ctx.createOscillator();
            const gain = ctx.createGain();
            osc.type = "sine";
            osc.frequency.setValueAtTime(1650, ctx.currentTime);
            osc.frequency.linearRampToValueAtTime(2200, ctx.currentTime + 0.08);
            osc.frequency.linearRampToValueAtTime(1820, ctx.currentTime + 0.16);
            gain.gain.setValueAtTime(0.05, ctx.currentTime);
            gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + 0.22);
            osc.connect(gain);
            gain.connect(ctx.destination);
            osc.start();
            osc.stop(ctx.currentTime + 0.24);
        } catch (e) {}
    }

    function playPoliceBlip() {
        try {
            const ctx = new (window.AudioContext || window.webkitAudioContext)();
            const osc = ctx.createOscillator();
            const gain = ctx.createGain();
            osc.type = "triangle";
            osc.frequency.setValueAtTime(760, ctx.currentTime);
            osc.frequency.setValueAtTime(1040, ctx.currentTime + 0.13);
            osc.frequency.setValueAtTime(760, ctx.currentTime + 0.26);
            osc.frequency.setValueAtTime(1040, ctx.currentTime + 0.39);
            gain.gain.setValueAtTime(0.03, ctx.currentTime);
            gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + 0.55);
            osc.connect(gain);
            gain.connect(ctx.destination);
            osc.start();
            osc.stop(ctx.currentTime + 0.58);
        } catch (e) {}
    }

    function playRestoreChime() {
        try {
            const ctx = new (window.AudioContext || window.webkitAudioContext)();
            const notes = [523.25, 659.25, 783.99, 1046.5];
            notes.forEach((freq, idx) => {
                const osc = ctx.createOscillator();
                const gain = ctx.createGain();
                osc.type = "triangle";
                const t = ctx.currentTime + idx * 0.08;
                osc.frequency.setValueAtTime(freq, t);
                gain.gain.setValueAtTime(0.001, t);
                gain.gain.linearRampToValueAtTime(0.11, t + 0.05);
                gain.gain.exponentialRampToValueAtTime(0.001, t + 0.85);
                osc.connect(gain);
                gain.connect(ctx.destination);
                osc.start(t);
                osc.stop(t + 0.9);
            });
        } catch (e) {}
    }

    function runExplosionCanvas(canvas) {
        const ctx = canvas.getContext("2d");
        canvas.width = window.innerWidth;
        canvas.height = window.innerHeight;
        const cx = canvas.width / 2;
        const cy = canvas.height * 0.62;
        const particles = [];
        for (let i = 0; i < 80; i++) {
            const angle = Math.random() * Math.PI * 2;
            const speed = 2 + Math.random() * 9;
            particles.push({
                x: cx,
                y: cy,
                vx: Math.cos(angle) * speed,
                vy: Math.sin(angle) * speed - 2.5,
                r: 3 + Math.random() * 8,
                color: ["#fff3b0", "#f1c40f", "#e67e22", "#e74c3c", "#555"][Math.floor(Math.random() * 5)],
                alpha: 1
            });
        }
        let frame = 0;
        function draw() {
            ctx.clearRect(0, 0, canvas.width, canvas.height);
            frame++;
            const stemH = Math.min(260, frame * 7.5);
            const capR = Math.min(135, frame * 4.2);
            const fade = Math.max(0, 1 - Math.max(0, frame - 55) / 45);
            if (fade > 0) {
                ctx.save();
                ctx.globalAlpha = fade;
                const grad = ctx.createRadialGradient(cx, cy - stemH, 10, cx, cy - stemH, capR);
                grad.addColorStop(0, "#fff8d6");
                grad.addColorStop(0.35, "#f39c12");
                grad.addColorStop(0.75, "#c0392b");
                grad.addColorStop(1, "rgba(40,40,40,0)");
                ctx.fillStyle = grad;
                ctx.beginPath();
                ctx.arc(cx, cy - stemH, capR, 0, Math.PI * 2);
                ctx.fill();

                ctx.fillStyle = "rgba(230,126,34,0.85)";
                ctx.fillRect(cx - 24, cy - stemH, 48, stemH);

                ctx.strokeStyle = `rgba(255,240,180,${fade * 0.8})`;
                ctx.lineWidth = 6;
                ctx.beginPath();
                ctx.arc(cx, cy, frame * 11, 0, Math.PI * 2);
                ctx.stroke();
                ctx.restore();
            }

            particles.forEach(p => {
                p.x += p.vx;
                p.y += p.vy;
                p.vy += 0.14;
                p.alpha = Math.max(0, p.alpha - 0.014);
                if (p.alpha > 0) {
                    ctx.save();
                    ctx.globalAlpha = p.alpha;
                    ctx.fillStyle = p.color;
                    ctx.beginPath();
                    ctx.arc(p.x, p.y, p.r, 0, Math.PI * 2);
                    ctx.fill();
                    ctx.restore();
                }
            });

            if (frame < 110) {
                requestAnimationFrame(draw);
            } else {
                canvas.remove();
            }
        }
        draw();
    }

    function lerp(a, b, t) {
        return a + (b - a) * t;
    }

    function lerpRgb(c1, c2, t) {
        return [
            Math.round(lerp(c1[0], c2[0], t)),
            Math.round(lerp(c1[1], c2[1], t)),
            Math.round(lerp(c1[2], c2[2], t))
        ];
    }

    function rgbStr(c) {
        return `rgb(${c[0]},${c[1]},${c[2]})`;
    }

    function startPixelScene(mode, canvas, barEl, bubbleEl, urgeBtn, restoreBtn) {
        const W = 420;
        const H = 210;
        const DPR = 1.25;
        canvas.width = Math.round(W * DPR);
        canvas.height = Math.round(H * DPR);
        const ctx = canvas.getContext("2d");
        ctx.setTransform(DPR, 0, 0, DPR, 0, 0);
        ctx.imageSmoothingEnabled = false;

        function pxRound(x, y, w, h, r, color) {
            ctx.fillStyle = color;
            const s = 1 / DPR;
            const rx = Math.round(x * DPR) * s;
            const ry = Math.round(y * DPR) * s;
            const rw = Math.max(s, Math.round(w * DPR) * s);
            const rh = Math.max(s, Math.round(h * DPR) * s);
            const cut = r >= 1.2 && rw >= 4 * s && rh >= 4 * s ? s : 0;
            if (cut > 0) {
                ctx.fillRect(rx + cut, ry, rw - cut * 2, rh);
                ctx.fillRect(rx, ry + cut, rw, rh - cut * 2);
            } else {
                ctx.fillRect(rx, ry, rw, rh);
            }
        }

        const isRepair = mode === "repair";
        const GROUND_Y = 148;
        const HOTEL_X = 282;
        const HOTEL_BASE_Y = 144;
        const FLOOR_H = 24;
        const LADDER_X = 270;

        let rafId = null;
        let tick = 0;
        let doneSteps = 0;
        const totalSteps = 20;
        let cementPile = isRepair ? 1 : 0;
        let finished = false;
        let bossBubbleShown = false;
        let rushTimer = 0;
        let alertPop = 0;
        let roadShockTimer = 0;
        let redCarpet = 0;

        const lines = isRepair
            ? [
                "Bạn treo máy lâu quá, khách sạn xuống cấp hết rồi!",
                "Thợ phụ đang bê xô vữa leo thang tiếp tế lên tầng!",
                "Tài xế cẩu đang đưa khung kính mới lên khớp vị trí!",
                "Chờ sửa xong bóng loáng rồi mới mở lại web nhé!",
                "Bấm Thúc giục nếu thấy đứa nào trốn đi ăn vặt!"
            ]
            : [
                "Lại ai bấm nút đỏ nữa rồi?",
                "Chỉ đạo: Nhấp miếng cà phê rồi triển khai tiếp!",
                "Quay trái xúc vữa, quay phải đổ đầy xe rùa!",
                "Thợ phụ bê xô vữa leo giàn giáo tiếp tế cho thợ xây!",
                "Database vẫn còn nguyên, cứ bình tĩnh!"
            ];
        const urgeLines = [
            "LÀM VIỆC ĐÊ! SẮP BẢO VỆ ĐỒ ÁN RỒI!",
            "ĐẶT HOT DOG XUỐNG, QUAY VỀ CHỖ NGAY!",
            "TĂNG TỐC X2! KHÁCH SẮP CHECK-IN RỒI!",
            "CẨU ĐÂU! GẠT CẦN ĐƯA VẬT LIỆU LÊN NHANH!"
        ];
        let lineIdx = 0;
        let urgeIdx = 0;

        const particles = [];
        const leaves = [];
        const rainDrops = [];
        const clouds = [
            { x: 30, y: 20, w: 34, sp: 0.07 },
            { x: 145, y: 14, w: 42, sp: 0.05 },
            { x: 250, y: 26, w: 30, sp: 0.08 },
            { x: 340, y: 16, w: 36, sp: 0.06 }
        ];
        const birds = [
            { x: 52, y: 42, sp: 0.25, phase: 0 },
            { x: 66, y: 48, sp: 0.25, phase: 1.5 },
            { x: 78, y: 40, sp: 0.25, phase: 2.8 }
        ];

        const weather = {
            wind: 0.35,
            windTarget: 0.35,
            rain: false,
            rainFade: 0,
            rainbow: 0,
            timer: 340
        };

        const supervisor = {
            x: 34,
            dir: 1,
            state: "walk",
            timer: 90,
            jumpY: 0,
            jumpVy: 0,
            bobaTimer: 0
        };

        const intern = {
            x: 72,
            y: GROUND_Y - 18,
            dir: 1,
            carrying: true,
            stumbleTimer: 0,
            slackState: null,
            slackTimer: 0,
            hasHotdog: false
        };

        const loader = {
            x: 112,
            dir: -1,
            state: "IDLE",
            timer: 0,
            hasMortar: false,
            slackTimer: 0
        };

        const hauler = {
            x: 132,
            dir: 1,
            state: "WAIT_LOAD",
            timer: 0,
            load: 0,
            dumpTilt: 0,
            wheelRot: 0
        };

        const carrier = {
            x: 248,
            y: GROUND_Y - 18,
            dir: -1,
            state: "IDLE",
            timer: 0,
            hasBucket: false,
            slackTimer: 0,
            hasHotdog: false
        };

        const builder = {
            x: HOTEL_X + 12,
            y: HOTEL_BASE_Y - 18,
            dir: 1,
            state: "WAIT_MORTAR",
            timer: 0,
            swing: 0,
            targetFloor: 0,
            targetX: HOTEL_X + 12,
            hasMortar: false
        };

        const crane = {
            state: "IDLE",
            trolleyX: 315,
            hookY: 54,
            targetX: 315,
            targetY: 54,
            carrying: false,
            cargoType: "wall",
            leverX: 0,
            leverY: 0,
            movingX: false,
            movingY: false
        };

        const boss = {
            state: "HIDDEN",
            carX: 448,
            doorOpen: 0,
            chibiOut: 0,
            thumbWave: 0
        };

        const streetEvent = {
            type: null,
            lastType: null,
            x: -60,
            dir: 1,
            timer: 300,
            state: "IDLE",
            police1X: -120,
            police2X: -185,
            stopTimer: 0,
            hotdogParked: false,
            dogSniff: 0,
            shipperDelivered: false
        };

        function px(x, y, w, h, color) {
            ctx.fillStyle = color;
            ctx.fillRect(Math.round(x), Math.round(y), Math.round(w), Math.round(h));
        }

        function spawnParticle(x, y, vx, vy, color, life, size, gravity) {
            particles.push({
                x, y, vx, vy, color, life, maxLife: life,
                size: size || 2,
                gravity: gravity === undefined ? 0.06 : gravity
            });
        }

        function spawnSparks(x, y, count, repairMode) {
            const cols = repairMode
                ? ["#bae6fd", "#38bdf8", "#ffffff", "#fde047"]
                : ["#fef08a", "#facc15", "#ffffff", "#fb923c"];
            for (let i = 0; i < count; i++) {
                spawnParticle(
                    x, y,
                    (Math.random() - 0.5) * 2.2,
                    -0.8 - Math.random() * 1.6,
                    cols[Math.floor(Math.random() * cols.length)],
                    18 + Math.random() * 14,
                    Math.random() > 0.5 ? 2 : 1,
                    0.06
                );
            }
        }

        function spawnMortarSplash(x, y, count) {
            const cols = ["#94a3b8", "#64748b", "#cbd5e1"];
            for (let i = 0; i < count; i++) {
                spawnParticle(
                    x, y,
                    (Math.random() - 0.5) * 1.4,
                    -0.6 - Math.random() * 1.1,
                    cols[Math.floor(Math.random() * cols.length)],
                    16 + Math.random() * 10,
                    2,
                    0.09
                );
            }
        }

        function spawnConfetti() {
            const cols = ["#facc15", "#ef4444", "#22c55e", "#38bdf8", "#f472b6", "#ffffff"];
            for (let i = 0; i < 56; i++) {
                spawnParticle(
                    HOTEL_X + Math.random() * 84,
                    28 + Math.random() * 44,
                    (Math.random() - 0.5) * 1.8,
                    -0.8 - Math.random() * 1.5,
                    cols[Math.floor(Math.random() * cols.length)],
                    68 + Math.random() * 45,
                    2,
                    0.03
                );
            }
        }

        function getStepTarget(stepIdx) {
            const f = Math.min(3, Math.floor(stepIdx / 5));
            const sub = stepIdx % 5;
            const floorY = HOTEL_BASE_Y - (f + 1) * FLOOR_H;
            const offsets = [16, 62, 40, 14, 66];
            const cargoTypes = ["wall", "wall", "door", "win", "win"];
            return {
                floor: f,
                x: HOTEL_X + offsets[sub],
                y: floorY + 8,
                walkY: HOTEL_BASE_Y - f * FLOOR_H - 18,
                cargo: cargoTypes[sub]
            };
        }

        function triggerUrge() {
            if (finished) return;
            playWhistle();
            rushTimer = 200;
            alertPop = 52;
            supervisor.state = "urge";
            supervisor.timer = 55;
            supervisor.jumpVy = -3.8;

            intern.slackState = null;
            intern.slackTimer = 0;
            intern.hasHotdog = false;
            intern.y = GROUND_Y - 18;
            loader.slackTimer = 0;
            carrier.slackTimer = 0;
            carrier.hasHotdog = false;
            if (carrier.state === "BUY_HOTDOG") {
                carrier.state = "RETURN_FROM_HOTDOG";
            }

            bubbleEl.textContent = urgeLines[urgeIdx % urgeLines.length];
            urgeIdx++;

            if (cementPile === 0) cementPile = 1;
            spawnSparks(supervisor.x + 6, GROUND_Y - 26, 8, false);
        }

        urgeBtn.addEventListener("click", triggerUrge);

        function advanceStep() {
            if (doneSteps >= totalSteps) return;
            const info = getStepTarget(doneSteps);
            doneSteps++;
            barEl.style.width = ((doneSteps / totalSteps) * 100) + "%";
            spawnSparks(info.x, info.y, 14, isRepair);

            if (doneSteps >= totalSteps && !finished) {
                finished = true;
                urgeBtn.style.display = "none";
                bubbleEl.textContent = isRepair
                    ? "Bảo trì xong! Đợi sếp chạy xe tới nghiệm thu..."
                    : "Khách sạn hoàn thiện! Đợi sếp chạy xe tới nghiệm thu...";
                spawnConfetti();
                boss.state = "DRIVING";
                crane.carrying = false;
                crane.state = "IDLE";
            }
        }

        function pickNextStreetEvent() {
            const pool = ["girl_dog", "hotdog", "old_man", "gta_chase", "shipper"];
            const filtered = pool.filter(t => t !== streetEvent.lastType);
            const chosen = filtered[Math.floor(Math.random() * filtered.length)];
            streetEvent.type = chosen;
            streetEvent.lastType = chosen;
            streetEvent.hotdogParked = false;
            streetEvent.shipperDelivered = false;
            streetEvent.state = "MOVE";

            if (chosen === "gta_chase") {
                streetEvent.dir = 1;
                streetEvent.x = -56;
                streetEvent.police1X = -118;
                streetEvent.police2X = -176;
                playPoliceBlip();
            } else if (chosen === "hotdog") {
                streetEvent.dir = 1;
                streetEvent.x = -46;
                streetEvent.stopTimer = 340;
            } else if (chosen === "old_man") {
                streetEvent.dir = Math.random() > 0.5 ? 1 : -1;
                streetEvent.x = streetEvent.dir > 0 ? -24 : W + 24;
                streetEvent.stopTimer = 115;
            } else if (chosen === "shipper") {
                streetEvent.dir = 1;
                streetEvent.x = -34;
                streetEvent.stopTimer = 58;
            } else {
                streetEvent.dir = Math.random() > 0.5 ? 1 : -1;
                streetEvent.x = streetEvent.dir > 0 ? -36 : W + 36;
                streetEvent.dogSniff = 0;
            }
        }

        function updateWeather() {
            weather.timer--;
            if (weather.timer <= 0) {
                const r = Math.random();
                if (r < 0.32 && !weather.rain) {
                    weather.rain = true;
                    weather.windTarget = 1.2;
                    weather.timer = 280 + Math.floor(Math.random() * 140);
                } else {
                    if (weather.rain) weather.rainbow = 320;
                    weather.rain = false;
                    weather.windTarget = 0.22 + Math.random() * 1.15;
                    weather.timer = 320 + Math.floor(Math.random() * 180);
                }
            }
            weather.wind = lerp(weather.wind, weather.windTarget, 0.02);
            weather.rainFade = lerp(weather.rainFade, weather.rain ? 1 : 0, 0.03);
            if (weather.rainbow > 0) weather.rainbow--;

            if (tick % (weather.wind > 0.85 ? 11 : 28) === 0) {
                leaves.push({
                    x: -6,
                    y: 16 + Math.random() * 130,
                    vx: 0.75 + weather.wind * 0.9 + Math.random() * 0.4,
                    vy: 0.25 + Math.random() * 0.35,
                    phase: Math.random() * Math.PI * 2,
                    color: Math.random() > 0.45 ? "#f59e0b" : "#4ade80"
                });
            }
            for (let i = leaves.length - 1; i >= 0; i--) {
                const lf = leaves[i];
                lf.x += lf.vx;
                lf.y += lf.vy + Math.sin(tick * 0.08 + lf.phase) * 0.32;
                if (lf.x > W + 10 || lf.y > 180) leaves.splice(i, 1);
            }

            if (weather.rainFade > 0.08) {
                for (let i = 0; i < 4; i++) {
                    rainDrops.push({
                        x: Math.random() * (W + 40) - 20,
                        y: -4,
                        vx: -0.9 - weather.wind * 0.65,
                        vy: 4.1 + Math.random() * 1.4
                    });
                }
            }
            for (let i = rainDrops.length - 1; i >= 0; i--) {
                const rd = rainDrops[i];
                rd.x += rd.vx;
                rd.y += rd.vy;
                if (rd.y > 176) {
                    if (Math.random() < 0.22) {
                        spawnParticle(rd.x, 176, (Math.random() - 0.5) * 0.8, -0.7, "#bae6fd", 8, 1, 0.12);
                    }
                    rainDrops.splice(i, 1);
                }
            }
        }

        function updateStreetEvents() {
            if (!streetEvent.type) {
                streetEvent.timer--;
                if (streetEvent.timer <= 0) pickNextStreetEvent();
                return;
            }

            if (streetEvent.type === "girl_dog") {
                if (streetEvent.dogSniff > 0) {
                    streetEvent.dogSniff--;
                } else {
                    streetEvent.x += streetEvent.dir * 0.58;
                    if (Math.abs(streetEvent.x - 216) < 1.0 && Math.random() < 0.6) {
                        streetEvent.dogSniff = 68;
                    }
                }
                if ((streetEvent.dir > 0 && streetEvent.x > W + 45) || (streetEvent.dir < 0 && streetEvent.x < -45)) {
                    streetEvent.type = null;
                    streetEvent.timer = 680 + Math.floor(Math.random() * 440);
                }
            } else if (streetEvent.type === "old_man") {
                if (streetEvent.state === "MOVE") {
                    streetEvent.x += streetEvent.dir * 0.3;
                    if (Math.abs(streetEvent.x - 244) < 1.2 && streetEvent.stopTimer > 0) {
                        streetEvent.state = "WATCH";
                    }
                } else {
                    streetEvent.stopTimer--;
                    if (streetEvent.stopTimer <= 0) streetEvent.state = "MOVE";
                }
                if ((streetEvent.dir > 0 && streetEvent.x > W + 30) || (streetEvent.dir < 0 && streetEvent.x < -30)) {
                    streetEvent.type = null;
                    streetEvent.timer = 680 + Math.floor(Math.random() * 440);
                }
            } else if (streetEvent.type === "hotdog") {
                if (streetEvent.state === "MOVE") {
                    streetEvent.x += 0.72;
                    if (streetEvent.x >= 172 && streetEvent.stopTimer > 0) {
                        streetEvent.state = "PARKED";
                        streetEvent.hotdogParked = true;
                        if (!finished && rushTimer <= 0 && intern.slackState === null && Math.random() < 0.8) {
                            intern.slackState = "GO_HOTDOG";
                            intern.slackTimer = 180;
                        }
                        if (!finished && rushTimer <= 0 && carrier.state === "IDLE" && Math.random() < 0.7) {
                            carrier.state = "BUY_HOTDOG";
                            carrier.slackTimer = 170;
                        }
                    }
                } else if (streetEvent.state === "PARKED") {
                    streetEvent.stopTimer--;
                    if (tick % 11 === 0) {
                        spawnParticle(streetEvent.x + 14, 152, 0.12 * weather.wind, -0.26, "rgba(255,255,255,0.82)", 24, 1, -0.003);
                    }
                    if (tick % 24 === 0) {
                        spawnParticle(streetEvent.x + 13, 154, (Math.random() - 0.5) * 0.5, -0.45, "#fb923c", 14, 1, 0.04);
                    }
                    if (streetEvent.stopTimer <= 0) {
                        streetEvent.hotdogParked = false;
                        streetEvent.state = "MOVE";
                    }
                }
                if (streetEvent.x > W + 55) {
                    streetEvent.type = null;
                    streetEvent.hotdogParked = false;
                    streetEvent.timer = 760 + Math.floor(Math.random() * 480);
                }
            } else if (streetEvent.type === "gta_chase") {
                streetEvent.x += 3.35;
                streetEvent.police1X += 3.25;
                streetEvent.police2X += 3.2;
                if (streetEvent.x > 60 && streetEvent.x < 340) {
                    roadShockTimer = 42;
                }
                if (tick % 3 === 0) {
                    spawnParticle(streetEvent.x, 187, -0.6, -0.22, "#cbd5e1", 15, 2, -0.01);
                }
                if (streetEvent.police2X > W + 75) {
                    streetEvent.type = null;
                    streetEvent.timer = 740 + Math.floor(Math.random() * 460);
                }
            } else if (streetEvent.type === "shipper") {
                if (streetEvent.state === "MOVE") {
                    streetEvent.x += 1.55;
                    if (tick % 8 === 0) {
                        spawnParticle(streetEvent.x - 2, 188, -0.35, -0.15, "#cbd5e1", 12, 1, -0.01);
                    }
                    if (!streetEvent.shipperDelivered && streetEvent.x >= 44) {
                        streetEvent.state = "DELIVER";
                    }
                } else if (streetEvent.state === "DELIVER") {
                    streetEvent.stopTimer--;
                    if (streetEvent.stopTimer === 25) {
                        streetEvent.shipperDelivered = true;
                        supervisor.bobaTimer = 240;
                        spawnSparks(supervisor.x + 6, GROUND_Y - 14, 6, true);
                    }
                    if (streetEvent.stopTimer <= 0) {
                        streetEvent.state = "MOVE";
                    }
                }
                if (streetEvent.x > W + 45) {
                    streetEvent.type = null;
                    streetEvent.timer = 680 + Math.floor(Math.random() * 440);
                }
            }
        }

        function updateCrane(speedMul) {
            if (finished) {
                crane.trolleyX = lerp(crane.trolleyX, 324, 0.03);
                crane.hookY = lerp(crane.hookY, 44, 0.03);
                crane.movingX = false;
                crane.movingY = false;
                return;
            }

            const info = getStepTarget(doneSteps);
            crane.cargoType = info.cargo;
            const prevTx = crane.trolleyX;
            const prevHy = crane.hookY;

            if (crane.state === "IDLE") {
                crane.targetX = 262;
                crane.targetY = 128;
                crane.carrying = false;
                crane.state = "TO_PICK";
            } else if (crane.state === "TO_PICK") {
                crane.trolleyX = lerp(crane.trolleyX, 262, 0.06 * speedMul);
                if (Math.abs(crane.trolleyX - 262) < 1.5) {
                    crane.hookY = lerp(crane.hookY, 128, 0.08 * speedMul);
                    if (Math.abs(crane.hookY - 128) < 1.5) {
                        crane.carrying = true;
                        crane.state = "LIFT_UP";
                    }
                }
            } else if (crane.state === "LIFT_UP") {
                const liftY = Math.max(38, info.y - 12);
                crane.hookY = lerp(crane.hookY, liftY, 0.07 * speedMul);
                if (Math.abs(crane.hookY - liftY) < 1.8) {
                    crane.state = "TO_TARGET";
                }
            } else if (crane.state === "TO_TARGET") {
                crane.trolleyX = lerp(crane.trolleyX, info.x, 0.06 * speedMul);
                crane.hookY = lerp(crane.hookY, info.y - 4, 0.06 * speedMul);
                if (Math.abs(crane.trolleyX - info.x) < 1.8) {
                    crane.state = "HOLD";
                }
            } else if (crane.state === "HOLD") {
                crane.trolleyX = lerp(crane.trolleyX, info.x, 0.1);
                crane.hookY = lerp(crane.hookY, info.y - 2, 0.1);
            }

            crane.movingX = Math.abs(crane.trolleyX - prevTx) > 0.06;
            crane.movingY = Math.abs(crane.hookY - prevHy) > 0.06;
            if (crane.movingX) crane.leverX = Math.sin(tick * 0.28 * speedMul);
            else crane.leverX = lerp(crane.leverX, 0, 0.2);
            if (crane.movingY) crane.leverY = Math.cos(tick * 0.28 * speedMul);
            else crane.leverY = lerp(crane.leverY, 0, 0.2);
        }

        function updateSimulation() {
            tick++;
            if (rushTimer > 0) rushTimer--;
            if (alertPop > 0) alertPop--;
            if (roadShockTimer > 0) roadShockTimer--;
            if (supervisor.bobaTimer > 0) supervisor.bobaTimer--;
            const speedMul = rushTimer > 0 ? 2 : 1;

            if (!finished && rushTimer <= 0 && tick % 230 === 0) {
                lineIdx = (lineIdx + 1) % lines.length;
                bubbleEl.textContent = lines[lineIdx];
            }

            clouds.forEach(c => {
                c.x += c.sp * (0.7 + weather.wind * 0.5);
                if (c.x > W + 24) c.x = -c.w - 14;
            });

            birds.forEach(b => {
                b.x += b.sp;
                if (b.x > W + 18) {
                    b.x = -24;
                    b.y = 26 + Math.random() * 30;
                }
            });

            updateWeather();
            updateStreetEvents();
            updateCrane(speedMul);

            if (supervisor.jumpVy !== 0 || supervisor.jumpY < 0) {
                supervisor.jumpY += supervisor.jumpVy;
                supervisor.jumpVy += 0.36;
                if (supervisor.jumpY >= 0) {
                    supervisor.jumpY = 0;
                    supervisor.jumpVy = 0;
                }
            }

            supervisor.timer--;
            if (supervisor.state === "walk") {
                supervisor.x += supervisor.dir * 0.28;
                if (supervisor.x >= 56) {
                    supervisor.x = 56;
                    supervisor.state = "sip";
                    supervisor.timer = 75;
                } else if (supervisor.x <= 22) {
                    supervisor.x = 22;
                    supervisor.state = "point";
                    supervisor.dir = 1;
                    supervisor.timer = 85;
                } else if (supervisor.timer <= 0) {
                    supervisor.state = Math.random() > 0.5 ? "sip" : "point";
                    supervisor.timer = 65;
                }
            } else {
                if (supervisor.timer <= 0) {
                    supervisor.state = "walk";
                    if (supervisor.x >= 52) supervisor.dir = -1;
                    else if (supervisor.x <= 26) supervisor.dir = 1;
                    else supervisor.dir = Math.random() > 0.5 ? 1 : -1;
                    supervisor.timer = 70 + Math.floor(Math.random() * 50);
                }
            }

            if (tick % 16 === 0 && supervisor.state !== "urge" && supervisor.bobaTimer <= 0) {
                const cupX = supervisor.dir > 0 ? supervisor.x + 9 : supervisor.x - 3;
                spawnParticle(cupX, GROUND_Y - 14 + supervisor.jumpY, 0.08 * weather.wind, -0.22, "rgba(255,255,255,0.75)", 26, 1, -0.003);
            }
            if (tick % 24 === 0) {
                spawnParticle(25, GROUND_Y - 16, 0.06 * weather.wind, -0.18, "rgba(255,255,255,0.65)", 22, 1, -0.002);
            }

            if (!finished) {
                if (intern.slackState === "GO_HOTDOG") {
                    const tx = streetEvent.x + 28;
                    const ty = 158;
                    if (Math.abs(intern.x - tx) > 2) {
                        intern.dir = tx > intern.x ? 1 : -1;
                        intern.x += intern.dir * 0.9;
                    } else if (Math.abs(intern.y - ty) > 1.5) {
                        intern.y += ty > intern.y ? 0.6 : -0.6;
                    } else {
                        intern.hasHotdog = true;
                        intern.slackState = "EAT_HOTDOG";
                    }
                    if (!streetEvent.hotdogParked) {
                        intern.slackState = "RETURN_YARD";
                    }
                } else if (intern.slackState === "EAT_HOTDOG") {
                    intern.slackTimer--;
                    if (intern.slackTimer <= 0 || !streetEvent.hotdogParked) {
                        intern.hasHotdog = false;
                        intern.slackState = "RETURN_YARD";
                    }
                } else if (intern.slackState === "RETURN_YARD") {
                    if (intern.y > GROUND_Y - 18) {
                        intern.y -= 0.7;
                    } else {
                        intern.y = GROUND_Y - 18;
                        intern.slackState = null;
                    }
                } else if (intern.slackTimer > 0) {
                    intern.slackTimer--;
                } else if (intern.stumbleTimer > 0) {
                    intern.stumbleTimer--;
                } else if (roadShockTimer <= 0) {
                    if (Math.random() < 0.0008 && rushTimer <= 0) {
                        intern.slackTimer = 90;
                    } else {
                        intern.x += intern.dir * 0.45 * speedMul;
                        if (intern.dir > 0 && intern.x >= 216) {
                            intern.carrying = false;
                            intern.dir = -1;
                        } else if (intern.dir < 0 && intern.x <= 68) {
                            intern.carrying = true;
                            intern.dir = 1;
                        } else if (intern.carrying && Math.random() < 0.002) {
                            intern.stumbleTimer = 38;
                            spawnMortarSplash(intern.x + 6, GROUND_Y - 3, 4);
                        }
                    }
                }
            } else {
                intern.y = lerp(intern.y, GROUND_Y - 18, 0.1);
                intern.hasHotdog = false;
                intern.slackState = null;
            }

            if (!finished) {
                if (loader.slackTimer > 0) {
                    loader.slackTimer--;
                } else if (loader.state === "IDLE") {
                    if (hauler.state === "WAIT_LOAD" && hauler.load < 2) {
                        loader.state = "TURN_LEFT";
                        loader.dir = -1;
                        loader.timer = Math.max(4, Math.round(14 / speedMul));
                    } else if (Math.random() < 0.001 && rushTimer <= 0) {
                        loader.slackTimer = 85;
                    }
                } else if (loader.state === "TURN_LEFT") {
                    loader.dir = -1;
                    loader.timer--;
                    if (loader.timer <= 0) {
                        loader.hasMortar = true;
                        spawnMortarSplash(104, GROUND_Y - 8, 4);
                        loader.state = "TURN_RIGHT";
                        loader.timer = Math.max(4, Math.round(14 / speedMul));
                    }
                } else if (loader.state === "TURN_RIGHT") {
                    loader.dir = 1;
                    loader.timer--;
                    if (loader.timer <= 0) {
                        loader.hasMortar = false;
                        hauler.load++;
                        spawnMortarSplash(128, GROUND_Y - 10, 5);
                        loader.state = "IDLE";
                    }
                }
            }

            if (!finished) {
                if (hauler.state === "WAIT_LOAD") {
                    hauler.dir = 1;
                    hauler.dumpTilt = 0;
                    if (hauler.load >= 2) hauler.state = "PUSH_RIGHT";
                } else if (hauler.state === "PUSH_RIGHT") {
                    hauler.dir = 1;
                    hauler.x += 1.05 * speedMul;
                    hauler.wheelRot += 0.25 * speedMul;
                    if (tick % 12 === 0) {
                        spawnParticle(hauler.x + 12, GROUND_Y - 1, -0.3, -0.25, "#cbd5e1", 16, 1, 0.02);
                    }
                    if (hauler.x >= 210) {
                        hauler.x = 210;
                        hauler.state = "WAIT_DUMP";
                    }
                } else if (hauler.state === "WAIT_DUMP") {
                    hauler.dir = 1;
                    if (cementPile === 0) {
                        hauler.state = "DUMPING";
                        hauler.timer = Math.max(6, Math.round(18 / speedMul));
                    }
                } else if (hauler.state === "DUMPING") {
                    hauler.dumpTilt = Math.min(1, hauler.dumpTilt + 0.16 * speedMul);
                    hauler.timer--;
                    if (hauler.timer === Math.max(3, Math.round(9 / speedMul))) {
                        cementPile = 2;
                        hauler.load = 0;
                        spawnMortarSplash(236, GROUND_Y - 3, 9);
                    }
                    if (hauler.timer <= 0) {
                        hauler.dumpTilt = 0;
                        hauler.state = "RETURN_LEFT";
                    }
                } else if (hauler.state === "RETURN_LEFT") {
                    hauler.dir = -1;
                    hauler.x -= 1.15 * speedMul;
                    hauler.wheelRot -= 0.28 * speedMul;
                    if (hauler.x <= 132) {
                        hauler.x = 132;
                        hauler.dir = 1;
                        hauler.state = "WAIT_LOAD";
                    }
                }
            } else {
                if (hauler.x > 132) {
                    hauler.dir = -1;
                    hauler.x -= 1.2;
                    hauler.wheelRot -= 0.28;
                    hauler.dumpTilt = 0;
                } else {
                    hauler.x = 132;
                    hauler.dir = 1;
                    hauler.state = "CHEER";
                }
            }

            if (!finished) {
                if (carrier.state === "BUY_HOTDOG") {
                    const tx = streetEvent.x + 36;
                    const ty = 158;
                    if (!streetEvent.hotdogParked || carrier.slackTimer <= 0) {
                        carrier.hasHotdog = false;
                        carrier.state = "RETURN_FROM_HOTDOG";
                    } else if (Math.abs(carrier.x - tx) > 2) {
                        carrier.dir = tx > carrier.x ? 1 : -1;
                        carrier.x += carrier.dir * 0.95;
                    } else if (Math.abs(carrier.y - ty) > 1.5) {
                        carrier.y += ty > carrier.y ? 0.65 : -0.65;
                    } else {
                        carrier.hasHotdog = true;
                        carrier.slackTimer--;
                    }
                } else if (carrier.state === "RETURN_FROM_HOTDOG") {
                    if (carrier.y > GROUND_Y - 18) {
                        carrier.y -= 0.85;
                    } else if (Math.abs(carrier.x - 248) > 2) {
                        carrier.dir = 248 > carrier.x ? 1 : -1;
                        carrier.x += carrier.dir * 1.1;
                    } else {
                        carrier.x = 248;
                        carrier.y = GROUND_Y - 18;
                        carrier.state = "IDLE";
                    }
                } else if (carrier.slackTimer > 0) {
                    carrier.slackTimer--;
                } else if (carrier.state === "IDLE") {
                    if (cementPile > 0 && !builder.hasMortar) {
                        carrier.state = "SCOOP";
                        carrier.dir = -1;
                        carrier.timer = Math.max(5, Math.round(14 / speedMul));
                    } else if (Math.random() < 0.0009 && rushTimer <= 0) {
                        carrier.slackTimer = 75;
                    }
                } else if (carrier.state === "SCOOP") {
                    carrier.timer--;
                    if (carrier.timer === Math.max(2, Math.round(6 / speedMul))) {
                        if (cementPile > 0) cementPile--;
                        carrier.hasBucket = true;
                        spawnMortarSplash(238, GROUND_Y - 4, 4);
                    }
                    if (carrier.timer <= 0) {
                        carrier.state = "TO_LADDER";
                    }
                } else if (carrier.state === "TO_LADDER") {
                    carrier.dir = 1;
                    carrier.x += 1.2 * speedMul;
                    if (carrier.x >= LADDER_X) {
                        carrier.x = LADDER_X;
                        carrier.state = "CLIMB_UP";
                    }
                } else if (carrier.state === "CLIMB_UP") {
                    const targetY = HOTEL_BASE_Y - builder.targetFloor * FLOOR_H - 18;
                    if (Math.abs(carrier.y - targetY) <= 1.6) {
                        carrier.y = targetY;
                        carrier.state = "DELIVER_TO_BUILDER";
                    } else {
                        carrier.y += (targetY < carrier.y ? -1 : 1) * 1.15 * speedMul;
                    }
                } else if (carrier.state === "DELIVER_TO_BUILDER") {
                    const handX = Math.max(LADDER_X + 2, builder.x - 12);
                    carrier.dir = handX >= carrier.x ? 1 : -1;
                    carrier.x += carrier.dir * 1.15 * speedMul;
                    if (Math.abs(carrier.x - handX) <= 2.2) {
                        carrier.x = handX;
                        carrier.dir = 1;
                        carrier.state = "HAND_OFF";
                        carrier.timer = Math.max(4, Math.round(10 / speedMul));
                    }
                } else if (carrier.state === "HAND_OFF") {
                    carrier.timer--;
                    if (carrier.timer === Math.max(2, Math.round(5 / speedMul))) {
                        carrier.hasBucket = false;
                        builder.hasMortar = true;
                        spawnMortarSplash(builder.x + 2, builder.y + 8, 4);
                    }
                    if (carrier.timer <= 0) {
                        carrier.state = "RETURN_LADDER";
                    }
                } else if (carrier.state === "RETURN_LADDER") {
                    carrier.dir = -1;
                    carrier.x -= 1.25 * speedMul;
                    if (carrier.x <= LADDER_X) {
                        carrier.x = LADDER_X;
                        carrier.state = carrier.y < GROUND_Y - 18 ? "CLIMB_DOWN" : "RETURN_BASE";
                    }
                } else if (carrier.state === "CLIMB_DOWN") {
                    carrier.y += 1.25 * speedMul;
                    if (carrier.y >= GROUND_Y - 18) {
                        carrier.y = GROUND_Y - 18;
                        carrier.state = "RETURN_BASE";
                    }
                } else if (carrier.state === "RETURN_BASE") {
                    carrier.dir = -1;
                    carrier.x -= 1.2 * speedMul;
                    if (carrier.x <= 248) {
                        carrier.x = 248;
                        carrier.state = "IDLE";
                    }
                }
            } else {
                carrier.y = lerp(carrier.y, GROUND_Y - 18, 0.12);
                carrier.x = lerp(carrier.x, 246, 0.08);
                carrier.hasBucket = false;
                carrier.hasHotdog = false;
                carrier.state = "CHEER";
            }

            if (!finished) {
                const info = getStepTarget(doneSteps);
                builder.targetFloor = info.floor;
                builder.targetX = Math.max(HOTEL_X + 2, info.x - 8);
                const targetY = HOTEL_BASE_Y - builder.targetFloor * FLOOR_H - 18;

                if (builder.state === "WAIT_MORTAR") {
                    if (Math.abs(builder.y - targetY) > 1.8) {
                        builder.state = "TO_LADDER_FOR_FLOOR";
                    } else if (Math.abs(builder.x - builder.targetX) > 2) {
                        builder.dir = builder.targetX > builder.x ? 1 : -1;
                        builder.x += builder.dir * 1.05 * speedMul;
                    } else {
                        builder.x = builder.targetX;
                        builder.dir = -1;
                        if (builder.hasMortar) {
                            builder.dir = 1;
                            builder.state = "HAMMER";
                            builder.timer = Math.max(8, Math.round(22 / speedMul));
                        }
                    }
                } else if (builder.state === "TO_LADDER_FOR_FLOOR") {
                    builder.dir = -1;
                    builder.x -= 1.15 * speedMul;
                    if (builder.x <= LADDER_X) {
                        builder.x = LADDER_X;
                        builder.state = "CHANGE_FLOOR";
                    }
                } else if (builder.state === "CHANGE_FLOOR") {
                    builder.y += (targetY < builder.y ? -1 : 1) * 1.1 * speedMul;
                    if (Math.abs(builder.y - targetY) <= 1.8) {
                        builder.y = targetY;
                        builder.state = "WAIT_MORTAR";
                    }
                } else if (builder.state === "HAMMER") {
                    builder.swing = Math.sin((22 - builder.timer) * 0.6);
                    builder.timer--;
                    if (builder.timer === Math.max(3, Math.round(9 / speedMul))) {
                        builder.hasMortar = false;
                        crane.carrying = false;
                        crane.state = "IDLE";
                        advanceStep();
                    }
                    if (builder.timer <= 0) {
                        builder.swing = 0;
                        builder.state = "WAIT_MORTAR";
                    }
                }
            } else {
                builder.y = lerp(builder.y, GROUND_Y - 18, 0.12);
                builder.x = lerp(builder.x, 264, 0.08);
                builder.state = "CHEER";
                builder.dir = 1;
                builder.swing = 0;
            }

            if (finished) {
                redCarpet = Math.min(1, redCarpet + 0.04);
            }

            if (boss.state === "DRIVING") {
                boss.carX -= 1.85;
                if (tick % 6 === 0) {
                    spawnParticle(boss.carX + 54, 198, 0.6, -0.25, "#cbd5e1", 18, 2, -0.01);
                }
                if (boss.carX <= 298) {
                    boss.carX = 298;
                    boss.state = "OPENING";
                }
            } else if (boss.state === "OPENING") {
                boss.doorOpen = Math.min(1, boss.doorOpen + 0.08);
                if (boss.doorOpen >= 1) boss.state = "STEPPING";
            } else if (boss.state === "STEPPING") {
                boss.chibiOut = Math.min(1, boss.chibiOut + 0.07);
                if (boss.chibiOut >= 1) {
                    boss.state = "APPROVE";
                    if (!bossBubbleShown) {
                        bossBubbleShown = true;
                        bubbleEl.textContent = isRepair
                            ? "Mới cóng như lúc mới xây, duyệt 10 điểm! 👍"
                            : "Xây xong rồi, duyệt 10 điểm! 👍";
                        restoreBtn.style.display = "inline-block";
                        spawnConfetti();
                    }
                }
            } else if (boss.state === "APPROVE") {
                boss.thumbWave += 0.14;
            }

            for (let i = particles.length - 1; i >= 0; i--) {
                const p = particles[i];
                p.x += p.vx;
                p.y += p.vy;
                p.vy += p.gravity;
                p.life--;
                if (p.life <= 0) particles.splice(i, 1);
            }
        }

        function drawSkyAndSun() {
            const prog = doneSteps / totalSteps;
            let topC = lerpRgb([30, 27, 75], [29, 78, 216], prog);
            let midC = lerpRgb([124, 45, 18], [56, 189, 248], prog);
            let lowC = lerpRgb([251, 146, 60], [254, 240, 138], prog);

            if (weather.rainFade > 0.05) {
                topC = lerpRgb(topC, [30, 41, 59], weather.rainFade * 0.68);
                midC = lerpRgb(midC, [71, 85, 105], weather.rainFade * 0.62);
                lowC = lerpRgb(lowC, [100, 116, 139], weather.rainFade * 0.58);
            }

            for (let y = 0; y < 148; y += 2) {
                const t = y / 148;
                const c = t < 0.55
                    ? lerpRgb(topC, midC, t / 0.55)
                    : lerpRgb(midC, lowC, (t - 0.55) / 0.45);
                px(0, y, W, 2, rgbStr(c));
            }

            if (weather.rainbow > 0) {
                const rbCols = ["#ef4444", "#f97316", "#facc15", "#22c55e", "#38bdf8", "#a855f7"];
                ctx.save();
                ctx.globalAlpha = Math.min(0.45, weather.rainbow / 90);
                rbCols.forEach((col, i) => {
                    ctx.strokeStyle = col;
                    ctx.lineWidth = 2;
                    ctx.beginPath();
                    ctx.arc(178, 138, 86 - i * 3, Math.PI, 0, false);
                    ctx.stroke();
                });
                ctx.restore();
            }

            const sunX = Math.round(lerp(66, 206, prog));
            const sunY = Math.round(lerp(76, 30, prog));
            if (weather.rainFade < 0.7) {
                ctx.save();
                ctx.globalAlpha = 1 - weather.rainFade * 0.85;
                const halo = ctx.createRadialGradient(sunX, sunY, 4, sunX, sunY, 28);
                halo.addColorStop(0, "rgba(255,255,255,0.95)");
                halo.addColorStop(0.32, "rgba(253,224,71,0.55)");
                halo.addColorStop(0.68, "rgba(251,146,60,0.18)");
                halo.addColorStop(1, "rgba(251,146,60,0)");
                ctx.fillStyle = halo;
                ctx.beginPath();
                ctx.arc(sunX, sunY, 28, 0, Math.PI * 2);
                ctx.fill();

                pxRound(sunX - 9, sunY - 9, 18, 18, 9, "#fde047");
                pxRound(sunX - 7, sunY - 7, 14, 14, 7, "#fef9c3");
                pxRound(sunX - 4.5, sunY - 4.5, 9, 9, 4.5, "#ffffff");
                ctx.restore();
            }

            clouds.forEach(c => {
                const cx = Math.round(c.x);
                const cy = Math.round(c.y);
                const cMain = weather.rainFade > 0.3 ? "rgba(148,163,184,0.92)" : "rgba(255,255,255,0.94)";
                const cShade = weather.rainFade > 0.3 ? "rgba(100,116,139,0.75)" : "rgba(226,232,240,0.8)";
                pxRound(cx, cy + 4, c.w, 6.5, 3.2, cShade);
                pxRound(cx, cy + 3, c.w, 6, 3, cMain);
                pxRound(cx + 4, cy, c.w * 0.42, 6, 3, cMain);
                pxRound(cx + c.w * 0.36, cy - 2, c.w * 0.38, 7.5, 3.5, cMain);
            });

            birds.forEach(b => {
                const bx = Math.round(b.x);
                const by = Math.round(b.y);
                const flap = Math.sin(tick * 0.22 + b.phase) * 1.4;
                ctx.strokeStyle = "#1e293b";
                ctx.lineWidth = 1;
                ctx.beginPath();
                ctx.moveTo(bx - 3, by + flap);
                ctx.quadraticCurveTo(bx - 1.5, by - 1, bx, by);
                ctx.quadraticCurveTo(bx + 1.5, by - 1, bx + 3, by + flap);
                ctx.stroke();
            });

            const farCol = rgbStr(lerpRgb([76, 71, 138], [100, 145, 195], prog));
            const farBldgs = [
                [0, 108, 18, 40], [22, 100, 20, 48], [48, 112, 16, 36], [70, 102, 22, 46],
                [102, 98, 24, 50], [134, 106, 20, 42], [160, 96, 24, 52], [192, 104, 22, 44],
                [222, 110, 18, 38], [246, 100, 22, 48], [274, 106, 18, 42]
            ];
            farBldgs.forEach(([bx, by, bw, bh]) => {
                pxRound(bx, by, bw, bh, 1.5, farCol);
            });

            const cityCol = rgbStr(lerpRgb([49, 46, 129], [58, 76, 98], prog));
            const cityShade = rgbStr(lerpRgb([30, 27, 75], [34, 46, 64], prog));
            const bldgs = [
                [10, 108, 18, 40], [34, 96, 21, 52], [62, 112, 16, 36],
                [88, 102, 24, 46], [122, 108, 19, 40], [150, 94, 23, 54],
                [182, 106, 19, 42], [208, 112, 18, 36], [234, 104, 17, 44]
            ];
            bldgs.forEach(([bx, by, bw, bh]) => {
                pxRound(bx, by, bw, bh, 1.5, cityCol);
                px(bx + bw - 4.5, by + 1, 4.5, bh - 1, cityShade);
                for (let wy = by + 4; wy < 138; wy += 5.5) {
                    for (let wx = bx + 2.5; wx < bx + bw - 6; wx += 4.5) {
                        pxRound(wx, wy, 2, 2.5, 0.5, prog > 0.65 ? "#bae6fd" : "#fef08a");
                    }
                }
            });

            px(0, 138, W, 10, "#15803d");
            px(0, 136, W, 3, "#16a34a");
            for (let tx = 14; tx < 268; tx += 36) {
                pxRound(tx, 129, 12, 9, 4, "#166534");
                pxRound(tx + 1.5, 127, 9, 5, 3, "#22c55e");
                pxRound(tx + 3, 127.5, 4, 2, 1.5, "#4ade80");
            }
        }

        function drawGroundSidewalkAndRoad() {
            px(0, GROUND_Y, W, 16, "#78716c");
            px(0, GROUND_Y, W, 2, "#a8a29e");
            for (let gx = 4; gx < W; gx += 16) {
                px(gx, GROUND_Y + 5, 5, 1, "#57534e");
                px(gx + 8, GROUND_Y + 10, 4, 1, "#57534e");
            }

            px(0, 164, W, 2, "#facc15");
            for (let fx = 0; fx < W; fx += 12) {
                if (fx > 165 && fx < 220) continue;
                if (fx > 304 && fx < 346) continue;
                px(fx, 164, 6, 2, "#1e293b");
            }

            px(0, 166, W, 12, "#94a3b8");
            px(0, 166, W, 2, "#e2e8f0");
            px(0, 176.5, W, 1.5, "#475569");
            ctx.strokeStyle = "#64748b";
            ctx.lineWidth = 0.8;
            for (let sx = -20; sx < W + 20; sx += 16) {
                const skew = (sx - W / 2) * 0.14;
                ctx.beginPath();
                ctx.moveTo(sx, 167);
                ctx.lineTo(sx + skew, 177);
                ctx.stroke();
            }

            [58, 222, 396].forEach(lx => {
                px(lx, 142, 2, 26, "#334155");
                pxRound(lx - 2.5, 140.5, 7, 2.5, 1, "#475569");
                pxRound(lx - 1.5, 143, 5, 2, 1, "#fef08a");
                if (doneSteps < 10) {
                    const g = ctx.createRadialGradient(lx + 1, 144, 1, lx + 1, 152, 14);
                    g.addColorStop(0, "rgba(254,240,138,0.34)");
                    g.addColorStop(1, "rgba(254,240,138,0)");
                    ctx.fillStyle = g;
                    ctx.beginPath();
                    ctx.arc(lx + 1, 150, 14, 0, Math.PI * 2);
                    ctx.fill();
                }
            });

            const roadGrad = ctx.createLinearGradient(0, 178, 0, 210);
            roadGrad.addColorStop(0, "#1e293b");
            roadGrad.addColorStop(0.55, "#192334");
            roadGrad.addColorStop(1, "#0f172a");
            ctx.fillStyle = roadGrad;
            ctx.fillRect(0, 178, W, 32);
            px(0, 178, W, 1.2, "#475569");
            for (let ax = 6; ax < W; ax += 19) {
                px(ax, 184 + (ax % 3), 1, 0.8, "rgba(148,163,184,0.22)");
                px(ax + 7, 202 + (ax % 2), 1.2, 0.8, "rgba(148,163,184,0.18)");
            }
            for (let z = 0; z < 4; z++) {
                const zy = 180 + z * 6.5;
                pxRound(HOTEL_X + 34 - z * 1.2, zy, 18 + z * 2.4, 3.2, 0.6, "rgba(226,232,240,0.45)");
            }
            for (let rx = 8; rx < W; rx += 26) {
                pxRound(rx, 193, 14, 2.2, 0.6, "#facc15");
            }

            if (redCarpet > 0) {
                const len = Math.round(redCarpet * 28);
                px(HOTEL_X + 36, HOTEL_BASE_Y + 6, 14, len, "#dc2626");
                px(HOTEL_X + 37, HOTEL_BASE_Y + 6, 1, len, "#facc15");
                px(HOTEL_X + 48, HOTEL_BASE_Y + 6, 1, len, "#facc15");
            }

            px(10, GROUND_Y - 10, 24, 2, "#92400e");
            px(12, GROUND_Y - 8, 2, 8, "#78350f");
            px(30, GROUND_Y - 8, 2, 8, "#78350f");
            px(12, GROUND_Y - 12, 11, 2, "#e0f2fe");
            px(14, GROUND_Y - 12, 7, 1, "#0284c7");
            px(24, GROUND_Y - 14, 4, 4, "#ffffff");
            px(25, GROUND_Y - 13, 2, 2, "#78350f");

            px(62, GROUND_Y - 6, 12, 6, "#b45309");
            px(64, GROUND_Y - 9, 8, 3, "#d97706");

            px(78, GROUND_Y - 6, 14, 6, "#94a3b8");
            px(80, GROUND_Y - 9, 10, 3, "#cbd5e1");

            px(94, GROUND_Y - 6, 14, 6, "#475569");
            px(96, GROUND_Y - 2, 4, 4, "#0f172a");
            px(104, GROUND_Y - 2, 4, 4, "#0f172a");
            const drumShift = Math.floor(tick / 6) % 2;
            px(95, GROUND_Y - 15, 12, 9, "#f59e0b");
            px(96, GROUND_Y - 14, 10, 7, "#fbbf24");
            px(97 + drumShift, GROUND_Y - 12, 8 - drumShift, 2, "#d97706");

            px(228, GROUND_Y - 1, 20, 2, "#78350f");
            if (cementPile === 1) {
                px(233, GROUND_Y - 4, 10, 3, "#94a3b8");
                px(235, GROUND_Y - 6, 6, 2, "#cbd5e1");
            } else if (cementPile >= 2) {
                px(230, GROUND_Y - 5, 16, 4, "#64748b");
                px(232, GROUND_Y - 8, 12, 4, "#94a3b8");
                px(234, GROUND_Y - 10, 8, 3, "#cbd5e1");
                px(236, GROUND_Y - 11, 4, 2, "#e2e8f0");
            }
            if (weather.rainFade > 0.35 && cementPile > 0) {
                px(229, GROUND_Y - 12, 18, 2, "#2563eb");
            }

            px(256, GROUND_Y - 6, 12, 6, "#64748b");
            px(258, GROUND_Y - 9, 8, 3, "#94a3b8");
        }

        function drawAlertMark(x, y, text, color) {
            px(x + 2, y - 9, 7, 7, "#ffffff");
            px(x + 3, y - 8, 5, 5, color || "#ef4444");
            ctx.fillStyle = "#ffffff";
            ctx.font = "bold 6px monospace";
            ctx.textAlign = "center";
            ctx.fillText(text, x + 5, y - 3);
        }

        function drawUmbrella(x, y, col) {
            px(x + 5, y - 9, 1, 10, "#e2e8f0");
            px(x - 1, y - 10, 13, 3, col);
            px(x + 1, y - 12, 9, 2, col);
        }

        function drawPixelChibi(x, y, opts) {
            const dir = opts.dir || 1;
            const walk = opts.walk ? Math.sin(tick * 0.35) : 0;
            const bob = opts.bob ? Math.sin(tick * 0.25) * 0.7 : 0;
            const sitOff = opts.sit ? 3 : 0;
            const nodOff = opts.nod ? Math.sin(tick * 0.16) * 0.7 : 0;
            const py = y - bob + sitOff;

            if (!opts.hideLegs) {
                ctx.fillStyle = "rgba(15,23,42,0.34)";
                ctx.beginPath();
                ctx.ellipse(x + 6, y + 18, opts.sit ? 6.5 : 5.5, 1.8, 0, 0, Math.PI * 2);
                ctx.fill();
            }

            const legL = walk > 0.2 ? -1 : (walk < -0.2 ? 1 : 0);
            const legR = -legL;
            const shadeX = dir > 0 ? 0 : 1;

            if (!opts.hideLegs) {
                if (opts.sit) {
                    pxRound(x + 1.5, py + 12.5, 4.5, 2.5, 1, "#1e293b");
                    pxRound(x + 6, py + 12.5, 4.5, 2.5, 1, "#1e293b");
                } else {
                    pxRound(x + 2 + legL, py + 13.5, 3.2, 4.2, 1, opts.pants || "#1e293b");
                    pxRound(x + 6.8 + legR, py + 13.5, 3.2, 4.2, 1, opts.pants || "#1e293b");
                    pxRound(x + 1.6 + legL, py + 16.5, 3.8, 1.8, 0.8, opts.shoes || "#0f172a");
                    pxRound(x + 6.6 + legR, py + 16.5, 3.8, 1.8, 0.8, opts.shoes || "#0f172a");
                }
            }

            if (opts.longHair) {
                const hx = dir > 0 ? x - 0.5 : x + 7.2;
                pxRound(hx, py + 2.5 + nodOff, 5.3, 9.5, 2.2, opts.longHair);
            }

            pxRound(x + 1.2, py + 7.6, 9.6, 6.8, 2.2, "#0f172a");
            pxRound(x + 1.7, py + 8, 8.6, 6, 1.8, opts.shirt || "#f97316");
            px(x + 1.7 + (dir > 0 ? 0 : 6.6), py + 8.6, 2, 4.8, "rgba(15,23,42,0.16)");

            if (opts.collar) {
                pxRound(x + 3.8, py + 8, 4.4, 2, 0.8, opts.collar);
            }
            if (opts.apron) {
                pxRound(x + 2.8, py + 8.8, 6.4, 5.2, 1, opts.apron);
                px(x + 2.8, py + 8.8, 6.4, 1.2, "#ef4444");
            }
            if (opts.vest) {
                pxRound(x + 2.6, py + 8, 6.8, 6, 1.2, opts.vest);
                px(x + 3.7, py + 8.5, 1.1, 4.8, "#fef08a");
                px(x + 7.2, py + 8.5, 1.1, 4.8, "#fef08a");
            }
            if (opts.tie) pxRound(x + 5.1, py + 8.6, 1.8, 4.6, 0.6, opts.tie);

            pxRound(x + 0.6, py + 0.6 + nodOff, 10.8, 8, 3.2, "#1e293b");
            pxRound(x + 1.2, py + 1.1 + nodOff, 9.6, 7, 2.8, "#fed7aa");
            px(x + 1.2 + shadeX * 7.6, py + 2.2 + nodOff, 2, 4.8, "rgba(217,119,6,0.14)");
            pxRound(x + 2.5, py + 1.5 + nodOff, 3.2, 1.2, 0.6, "rgba(255,255,255,0.45)");

            const eyeOff = dir > 0 ? 0.9 : -0.9;
            const blinking = (tick + opts.blinkSeed) % 150 > 144 || opts.sit;
            if (!blinking) {
                pxRound(x + 3.8 + eyeOff, py + 3.8 + nodOff, 1.4, 2.1, 0.6, "#0f172a");
                pxRound(x + 6.9 + eyeOff, py + 3.8 + nodOff, 1.4, 2.1, 0.6, "#0f172a");
                px(x + 4.1 + eyeOff, py + 4.0 + nodOff, 0.6, 0.6, "#ffffff");
                px(x + 7.2 + eyeOff, py + 4.0 + nodOff, 0.6, 0.6, "#ffffff");
            } else {
                pxRound(x + 3.6 + eyeOff, py + 4.9 + nodOff, 1.8, 0.8, 0.4, "#0f172a");
                pxRound(x + 6.7 + eyeOff, py + 4.9 + nodOff, 1.8, 0.8, 0.4, "#0f172a");
            }
            if (opts.glasses) {
                pxRound(x + 3 + eyeOff, py + 3.4 + nodOff, 2.9, 2.5, 0.8, "rgba(186,230,253,0.5)");
                pxRound(x + 6.2 + eyeOff, py + 3.4 + nodOff, 2.9, 2.5, 0.8, "rgba(186,230,253,0.5)");
                px(x + 5.7 + eyeOff, py + 4.4 + nodOff, 0.8, 0.6, "#475569");
            }
            if (opts.beard) {
                pxRound(x + 3 + eyeOff, py + 6.8 + nodOff, 6, 1.9, 0.8, opts.beard);
            }
            pxRound(x + 2.7 + eyeOff, py + 5.9 + nodOff, 1.5, 1, 0.5, "rgba(251,113,133,0.85)");
            pxRound(x + 7.8 + eyeOff, py + 5.9 + nodOff, 1.5, 1, 0.5, "rgba(251,113,133,0.85)");

            if (opts.hair) {
                pxRound(x + 0.8, py - 0.6 + nodOff, 10.4, 3, 1.5, opts.hair);
            }
            if (opts.chefHat) {
                pxRound(x + 1.8, py - 1.2 + nodOff, 8.4, 2.2, 0.8, "#e2e8f0");
                pxRound(x + 0.6, py - 5.2 + nodOff, 10.8, 4.4, 2.2, "#ffffff");
                pxRound(x + 2.2, py - 6.2 + nodOff, 7.6, 2.4, 1.2, "#ffffff");
            }
            if (opts.helmet) {
                pxRound(x + 0.8, py - 2.6 + nodOff, 10.4, 4, 2.2, "#1e293b");
                pxRound(x + 1.3, py - 2.1 + nodOff, 9.4, 3.2, 1.8, opts.helmet);
                pxRound(x + 2.6, py - 1.6 + nodOff, 3.5, 1.1, 0.5, "rgba(255,255,255,0.45)");
                pxRound(x + (dir > 0 ? 0.5 : -0.4), py + 0.6 + nodOff, 11.8, 1.3, 0.6, opts.helmetBrim || "#ca8a04");
            }
            if (weather.rainFade > 0.45 && opts.umbrella) {
                drawUmbrella(x, py, opts.umbrella);
            }
        }

        function drawCrane() {
            px(376, GROUND_Y - 5, 22, 7, "#475569");
            px(378, GROUND_Y - 7, 18, 2, "#64748b");

            px(382, 16, 2, 126, "#eab308");
            px(391, 16, 2, 126, "#ca8a04");
            for (let cy = 22; cy < 140; cy += 8) {
                px(384, cy, 7, 1, "#facc15");
                px(384, cy + 3, 3, 2, "#ca8a04");
                px(388, cy + 5, 3, 2, "#ca8a04");
            }

            const beaconOn = Math.floor(tick / 16) % 2 === 0;
            px(386, 11, 2, 5, "#475569");
            px(385, 9, 4, 3, beaconOn ? "#ef4444" : "#7f1d1d");
            if (beaconOn) px(384, 8, 6, 5, "rgba(239,68,68,0.28)");

            const cabX = 356;
            const cabY = 22;
            px(cabX - 1, cabY - 1, 34, 2, "#ca8a04");
            px(cabX, cabY, 32, 23, "#eab308");
            px(cabX + 2, cabY + 2, 24, 17, "#0f172a");
            px(cabX + 3, cabY + 3, 22, 15, "#1e293b");

            px(cabX + 19, cabY + 10, 4, 8, "#334155");
            px(cabX + 18, cabY + 15, 6, 3, "#475569");

            drawPixelChibi(cabX + 10, cabY + 4, {
                dir: -1,
                hideLegs: true,
                bob: crane.movingX || crane.movingY,
                shirt: "#ffffff",
                vest: "#f97316",
                helmet: "#ffffff",
                helmetBrim: "#cbd5e1",
                blinkSeed: 63
            });

            px(cabX + 3, cabY + 14, 7, 4, "#334155");
            px(cabX + 4, cabY + 15, 2, 1, Math.floor(tick / 12) % 2 === 0 ? "#22c55e" : "#15803d");
            px(cabX + 7, cabY + 15, 2, 1, crane.movingX || crane.movingY ? "#facc15" : "#ef4444");

            const lx = Math.round(crane.leverX * 2);
            const ly = Math.round(crane.leverY * 2);
            px(cabX + 5 + lx, cabY + 10, 1, 4, "#cbd5e1");
            px(cabX + 4 + lx, cabY + 9, 3, 2, "#ef4444");
            px(cabX + 8 + ly, cabY + 10, 1, 4, "#cbd5e1");
            px(cabX + 7 + ly, cabY + 9, 3, 2, "#38bdf8");

            px(cabX + 3, cabY + 3, 22, 15, "rgba(186,230,253,0.22)");
            px(cabX + 4, cabY + 4, 5, 2, "rgba(255,255,255,0.45)");
            px(cabX + 3, cabY + 6, 3, 2, "rgba(255,255,255,0.3)");

            if (alertPop > 0) drawAlertMark(cabX + 11, cabY - 2, "!", "#ef4444");

            px(252, 16, 158, 2, "#facc15");
            px(252, 20, 158, 2, "#ca8a04");
            for (let jx = 256; jx < 408; jx += 8) {
                px(jx, 18, 2, 2, "#eab308");
            }
            px(398, 14, 14, 9, "#334155");
            px(400, 16, 10, 5, "#475569");

            const trolleyX = Math.round(crane.trolleyX);
            px(trolleyX - 4, 21, 8, 3, "#ef4444");
            const sway = Math.round(Math.sin(tick * 0.05) * (1.2 + weather.wind * 1.6));
            const cableLen = Math.max(8, Math.round(crane.hookY - 24));
            for (let ly2 = 24; ly2 < 24 + cableLen; ly2 += 2) {
                const sx = trolleyX + Math.round(((ly2 - 24) / cableLen) * sway);
                px(sx, ly2, 1, 2, "#e2e8f0");
            }
            const hx = trolleyX + sway;
            const hy = 24 + cableLen;
            px(hx - 2, hy, 5, 3, "#f59e0b");
            px(hx, hy + 3, 2, 2, "#cbd5e1");

            if (crane.carrying && !finished) {
                if (crane.cargoType === "win") {
                    px(hx - 5, hy + 5, 11, 8, "#d4af37");
                    px(hx - 4, hy + 6, 9, 6, "#bae6fd");
                } else if (crane.cargoType === "door") {
                    px(hx - 5, hy + 5, 11, 10, "#d4af37");
                    px(hx - 4, hy + 6, 9, 8, "#1e293b");
                } else {
                    px(hx - 7, hy + 5, 15, 7, isRepair ? "#38bdf8" : "#475569");
                    px(hx - 6, hy + 6, 13, 5, isRepair ? "#bae6fd" : "#64748b");
                }
            }
        }

        function drawHotelAndScaffolding() {
            const x0 = HOTEL_X;
            const baseY = HOTEL_BASE_Y;
            const floorH = FLOOR_H;

            pxRound(x0 - 5, baseY + 2, 102, 5, 2, "rgba(0,0,0,0.34)");
            px(x0 - 4, baseY, 92, 6, "#475569");
            px(x0 - 4, baseY, 92, 2, "#64748b");

            if (doneSteps >= 2 || isRepair) {
                const builtFloors = isRepair ? 4 : Math.min(4, Math.floor((doneSteps + 3) / 5));
                const sideH = builtFloors * floorH;
                const sideTop = baseY - sideH;
                ctx.fillStyle = "#182234";
                ctx.beginPath();
                ctx.moveTo(x0 + 84, sideTop);
                ctx.lineTo(x0 + 91, sideTop + 4);
                ctx.lineTo(x0 + 91, baseY + 2);
                ctx.lineTo(x0 + 84, baseY);
                ctx.closePath();
                ctx.fill();
            }

            px(x0, 48, 2, 96, "#64748b");
            px(x0 + 41, 48, 2, 96, "#475569");
            px(x0 + 82, 48, 2, 96, "#64748b");
            for (let f = 0; f <= 4; f++) {
                const fy = baseY - f * floorH;
                px(x0, fy, 84, 2, "#64748b");
            }

            if (!isRepair) {
                for (let f = 0; f < 4; f++) {
                    const fy = baseY - (f + 1) * floorH;
                    for (let d = 0; d < 20; d += 4) {
                        px(x0 + 6 + d * 1.8, fy + 3 + d, 2, 1, "rgba(148,163,184,0.4)");
                    }
                }
            }

            for (let f = 0; f < 4; f++) {
                const y = baseY - (f + 1) * floorH;
                const sBase = f * 5;

                const hasL = isRepair || doneSteps >= sBase + 1;
                const fixedL = !isRepair || doneSteps >= sBase + 1;
                const hasR = isRepair || doneSteps >= sBase + 2;
                const fixedR = !isRepair || doneSteps >= sBase + 2;
                const hasC = isRepair || doneSteps >= sBase + 3;
                const fixedC = !isRepair || doneSteps >= sBase + 3;
                const hasWL = isRepair || doneSteps >= sBase + 4;
                const fixedWL = !isRepair || doneSteps >= sBase + 4;
                const hasWR = isRepair || doneSteps >= sBase + 5;
                const fixedWR = !isRepair || doneSteps >= sBase + 5;

                if (hasL) {
                    px(x0, y, 42, floorH, fixedL ? "#334155" : "#44403c");
                    px(x0, y, 2, floorH, fixedL ? "#475569" : "#292524");
                    if (!fixedL) {
                        px(x0 + 12, y + 4, 2, 6, "#1c1917");
                        px(x0 + 14, y + 9, 2, 5, "#1c1917");
                        px(x0 + 24, y + 15, 5, 2, "#78716c");
                    }
                }
                if (hasR) {
                    px(x0 + 42, y, 42, floorH, fixedR ? "#293548" : "#3f3b37");
                    px(x0 + 82, y, 2, floorH, "#1e293b");
                    px(x0 - 2, y - 1, 88, 2, fixedR ? "#d4af37" : "#78716c");
                    px(x0 - 2, y + 1, 88, 1, fixedR ? "#92400e" : "#44403c");
                    if (!fixedR) {
                        px(x0 + 54, y + 6, 3, 2, "#1c1917");
                        px(x0 + 56, y + 8, 2, 7, "#1c1917");
                    }
                }
                if (hasC) {
                    if (f === 0) {
                        px(x0 + 34, y + 6, 16, 18, fixedC ? "#d4af37" : "#78716c");
                        px(x0 + 36, y + 8, 12, 16, "#1e293b");
                        px(x0 + 41, y + 8, 2, 16, fixedC ? "#d4af37" : "#57534e");
                        px(x0 + 37, y + 10, 4, 8, fixedC ? "#fef08a" : "#64748b");
                        px(x0 + 43, y + 10, 4, 8, fixedC ? "#fef08a" : "#475569");
                    } else {
                        px(x0 + 35, y + 5, 14, 15, fixedC ? "#d4af37" : "#78716c");
                        px(x0 + 36, y + 6, 12, 13, fixedC ? "#bae6fd" : "#475569");
                        px(x0 + 41, y + 6, 2, 13, fixedC ? "#0284c7" : "#1e293b");
                        px(x0 + 33, y + 19, 18, 3, fixedC ? "#facc15" : "#57534e");
                    }
                }
                if (hasWL) {
                    px(x0 + 8, y + 6, 16, 12, fixedWL ? "#d4af37" : "#57534e");
                    px(x0 + 9, y + 7, 14, 10, fixedWL ? "#fef08a" : ((tick + f * 17) % 50 < 8 ? "#fde047" : "#334155"));
                    px(x0 + 15, y + 7, 2, 10, fixedWL ? "#b45309" : "#1e293b");
                    px(x0 + 9, y + 11, 14, 1, fixedWL ? "#b45309" : "#1e293b");
                    if (fixedWL) px(x0 + 10, y + 8, 3, 2, "#ffffff");
                }
                if (hasWR) {
                    px(x0 + 60, y + 6, 16, 12, fixedWR ? "#d4af37" : "#57534e");
                    px(x0 + 61, y + 7, 14, 10, fixedWR ? "#fef08a" : ((tick + f * 23) % 60 < 9 ? "#fde047" : "#334155"));
                    px(x0 + 67, y + 7, 2, 10, fixedWR ? "#b45309" : "#1e293b");
                    px(x0 + 61, y + 11, 14, 1, fixedWR ? "#b45309" : "#1e293b");
                    if (fixedWR) px(x0 + 62, y + 8, 3, 2, "#ffffff");
                }
            }

            if (!finished) {
                px(LADDER_X + 1, 52, 2, 96, "#94a3b8");
                px(LADDER_X + 7, 52, 2, 96, "#94a3b8");
                for (let ry = 56; ry < 146; ry += 6) {
                    px(LADDER_X + 3, ry, 4, 1, "#cbd5e1");
                }
                for (let f = 1; f <= 3; f++) {
                    const py = baseY - f * floorH;
                    px(LADDER_X + 7, py, 82, 2, "#b45309");
                    px(LADDER_X + 7, py - 1, 82, 1, "#d97706");
                }
            }

            if (doneSteps >= totalSteps || isRepair) {
                const signOn = doneSteps >= totalSteps || (tick % 32 > 10);
                px(x0 + 10, 32, 64, 13, "#0f172a");
                px(x0 + 10, 32, 64, 1, signOn ? "#facc15" : "#78716c");
                px(x0 + 10, 44, 64, 1, signOn ? "#facc15" : "#78716c");
                px(x0 + 10, 32, 1, 13, signOn ? "#facc15" : "#78716c");
                px(x0 + 73, 32, 1, 13, signOn ? "#facc15" : "#78716c");
                ctx.fillStyle = signOn ? "#fde047" : "#64748b";
                ctx.font = "bold 8px monospace";
                ctx.textAlign = "center";
                ctx.fillText("DREAMSTAY", x0 + 42, 41);
            }
        }

        function drawSupervisor() {
            const sx = Math.round(supervisor.x);
            const sy = Math.round(GROUND_Y - 18 + supervisor.jumpY);
            drawPixelChibi(sx, sy, {
                dir: supervisor.dir,
                walk: supervisor.state === "walk",
                bob: supervisor.state !== "walk" || finished,
                shirt: "#ffffff",
                vest: "#16a34a",
                helmet: "#facc15",
                helmetBrim: "#ca8a04",
                umbrella: "#22c55e",
                blinkSeed: 10
            });

            if (supervisor.state === "urge") {
                px(sx + 9, sy + 6, 5, 4, "#ef4444");
                px(sx + 13, sy + 5, 2, 6, "#facc15");
                drawAlertMark(sx + 2, sy - 2, "!", "#ef4444");
            } else if (supervisor.bobaTimer > 0) {
                const hx = supervisor.dir > 0 ? sx + 9 : sx - 3;
                px(hx, sy + 7, 4, 5, "#fde68a");
                px(hx + 1, sy + 10, 2, 1, "#1e293b");
                px(hx + 2, sy + 4, 1, 3, "#f472b6");
            } else if (supervisor.state === "sip") {
                const hx = supervisor.dir > 0 ? sx + 9 : sx - 2;
                px(hx, sy + 6, 4, 4, "#ffffff");
                px(hx + 1, sy + 7, 2, 2, "#78350f");
            } else if (supervisor.state === "point") {
                px(sx + 10, sy + 9, 5, 2, "#fed7aa");
                px(sx - 2, sy + 10, 4, 3, "#ffffff");
                px(sx - 1, sy + 10, 2, 2, "#78350f");
            } else {
                const cupX = supervisor.dir > 0 ? sx + 9 : sx - 3;
                px(cupX, sy + 9, 4, 4, "#ffffff");
                px(cupX + 1, sy + 10, 2, 2, "#78350f");
            }
        }

        function drawIntern() {
            const ix = Math.round(intern.x);
            const iy = Math.round(intern.y);
            const slacking = intern.slackTimer > 0 && intern.slackState === null;
            const moving = intern.slackState === "GO_HOTDOG" || intern.slackState === "RETURN_YARD" || (!slacking && intern.stumbleTimer <= 0 && !finished && intern.slackState === null);
            drawPixelChibi(ix, iy, {
                dir: intern.dir,
                walk: moving,
                sit: slacking,
                bob: finished,
                shirt: "#a855f7",
                vest: "#7c3aed",
                helmet: "#e9d5ff",
                helmetBrim: "#a855f7",
                umbrella: "#c084fc",
                blinkSeed: 28
            });
            if (intern.hasHotdog) {
                px(ix + 8, iy + 9, 5, 2, "#d97706");
                px(ix + 9, iy + 8, 3, 1, "#ef4444");
                drawAlertMark(ix, iy - 2, "♥", "#f43f5e");
            } else if (slacking) {
                drawAlertMark(ix, iy - 1, "Z", "#38bdf8");
            } else if (intern.stumbleTimer > 0) {
                drawAlertMark(ix, iy - 1, "?", "#f59e0b");
            } else if (intern.carrying && intern.slackState === null && !finished) {
                px(ix + 2, iy - 6, 8, 3, "#b45309");
                px(ix + 2, iy - 9, 8, 3, "#d97706");
            }
            if (alertPop > 0) drawAlertMark(ix, iy - 2, "!", "#ef4444");
            else if (roadShockTimer > 0) drawAlertMark(ix, iy - 2, "?!", "#f59e0b");
        }

        function drawLoader() {
            const lx = loader.x;
            const ly = GROUND_Y - 18;
            const slacking = loader.slackTimer > 0;
            drawPixelChibi(lx, ly, {
                dir: loader.dir,
                walk: false,
                sit: slacking,
                bob: (loader.state !== "IDLE" && !slacking) || finished,
                shirt: "#0284c7",
                vest: "#0ea5e9",
                helmet: "#f59e0b",
                helmetBrim: "#b45309",
                blinkSeed: 45
            });
            if (slacking) {
                drawAlertMark(lx, ly - 1, "Z", "#38bdf8");
            } else if (loader.dir < 0) {
                px(lx - 5, ly + 10, 6, 2, "#78350f");
                px(lx - 8, ly + 9, 4, 3, loader.hasMortar ? "#94a3b8" : "#cbd5e1");
            } else {
                px(lx + 9, ly + 10, 6, 2, "#78350f");
                px(lx + 14, ly + 8, 4, 3, loader.hasMortar ? "#94a3b8" : "#cbd5e1");
            }
            if (alertPop > 0) drawAlertMark(lx, ly - 2, "!", "#ef4444");
        }

        function drawHauler() {
            const hx = Math.round(hauler.x);
            const hy = GROUND_Y - 18;
            const moving = hauler.state === "PUSH_RIGHT" || hauler.state === "RETURN_LEFT";
            drawPixelChibi(hx, hy, {
                dir: hauler.dir,
                walk: moving,
                bob: hauler.state === "CHEER",
                shirt: "#3b82f6",
                vest: "#2563eb",
                helmet: "#facc15",
                helmetBrim: "#ca8a04",
                blinkSeed: 80
            });

            const bx = hauler.dir > 0 ? hx + 10 : hx - 16;
            const by = hy + 9;
            const tilt = Math.round(hauler.dumpTilt * 3);
            px(hauler.dir > 0 ? hx + 8 : bx + 13, by + 2, 5, 2, "#78350f");
            px(bx, by + tilt, 14, 5, "#ef4444");
            px(bx + 1, by - 1 + tilt, 12, 2, "#dc2626");

            if (hauler.load === 1) {
                px(bx + 3, by - 2 + tilt, 8, 2, "#94a3b8");
            } else if (hauler.load >= 2) {
                px(bx + 2, by - 3 + tilt, 10, 3, "#94a3b8");
                px(bx + 4, by - 4 + tilt, 6, 2, "#cbd5e1");
            }

            const wx = hauler.dir > 0 ? bx + 10 : bx + 1;
            px(wx, by + 5, 4, 4, "#0f172a");
            const spoke = Math.floor(Math.abs(hauler.wheelRot)) % 2;
            px(wx + 1 + spoke, by + 6, 1, 2, "#cbd5e1");
            px(hauler.dir > 0 ? bx + 2 : bx + 10, by + 5, 2, 4, "#64748b");
            if (alertPop > 0) drawAlertMark(hx, hy - 2, "!", "#ef4444");
            else if (roadShockTimer > 0) drawAlertMark(hx, hy - 2, "?!", "#f59e0b");
        }

        function drawCarrier() {
            const cx = Math.round(carrier.x);
            const cy = Math.round(carrier.y);
            const slacking = carrier.slackTimer > 0 && carrier.state === "IDLE";
            const moving = carrier.state === "TO_LADDER" || carrier.state === "CLIMB_UP" || carrier.state === "DELIVER_TO_BUILDER" || carrier.state === "RETURN_LADDER" || carrier.state === "CLIMB_DOWN" || carrier.state === "RETURN_BASE" || (carrier.state === "BUY_HOTDOG" && !carrier.hasHotdog) || carrier.state === "RETURN_FROM_HOTDOG";

            drawPixelChibi(cx, cy, {
                dir: carrier.dir,
                walk: moving,
                sit: slacking,
                bob: carrier.state === "CHEER",
                shirt: "#14b8a6",
                vest: "#0d9488",
                helmet: "#4ade80",
                helmetBrim: "#16a34a",
                blinkSeed: 95
            });

            if (carrier.hasHotdog) {
                px(cx + 8, cy + 9, 5, 2, "#d97706");
                px(cx + 9, cy + 8, 3, 1, "#ef4444");
                drawAlertMark(cx, cy - 2, "♥", "#f43f5e");
            } else if (slacking) {
                drawAlertMark(cx, cy - 1, "Z", "#38bdf8");
            } else if (carrier.hasBucket) {
                const bx = carrier.dir > 0 ? cx + 9 : cx - 4;
                px(bx, cy + 9, 6, 5, "#475569");
                px(bx + 1, cy + 8, 4, 2, "#cbd5e1");
                px(bx + 1, cy + 7, 4, 1, "#94a3b8");
            } else if (carrier.state === "SCOOP") {
                px(cx - 4, cy + 11, 5, 2, "#cbd5e1");
            }
            if (alertPop > 0) drawAlertMark(cx, cy - 2, "!", "#ef4444");
        }

        function drawBuilder() {
            const bx = Math.round(builder.x);
            const by = Math.round(builder.y);
            const walking = builder.state === "TO_LADDER_FOR_FLOOR" || builder.state === "CHANGE_FLOOR" || (builder.state === "WAIT_MORTAR" && Math.abs(builder.x - builder.targetX) > 2);

            drawPixelChibi(bx, by, {
                dir: builder.dir,
                walk: walking,
                bob: builder.state === "CHEER",
                shirt: "#f97316",
                vest: "#ea580c",
                helmet: "#facc15",
                helmetBrim: "#ca8a04",
                blinkSeed: 120
            });

            if (builder.state === "HAMMER") {
                const up = builder.swing > 0;
                px(bx + 10, by + (up ? 5 : 9), 4, 2, "#fed7aa");
                px(bx + 13, by + (up ? 1 : 7), 2, 6, "#78350f");
                px(bx + 12, by + (up ? 0 : 7), 5, 3, isRepair ? "#38bdf8" : "#cbd5e1");
            } else if (builder.state === "CHEER") {
                px(bx - 1, by + 5, 2, 5, "#fed7aa");
                px(bx + 11, by + 5, 2, 5, "#fed7aa");
            }
            if (alertPop > 0) drawAlertMark(bx, by - 2, "!", "#ef4444");
        }

        function drawStreetEvent() {
            if (!streetEvent.type) return;
            const ex = Math.round(streetEvent.x);
            const swY = 158;
            const roadTopY = 176;

            if (streetEvent.type === "girl_dog") {
                const moving = streetEvent.dogSniff <= 0;
                drawPixelChibi(ex, swY, {
                    dir: streetEvent.dir,
                    walk: moving,
                    shirt: "#f472b6",
                    collar: "#ffffff",
                    pants: "#db2777",
                    shoes: "#831843",
                    hair: "#78350f",
                    longHair: "#78350f",
                    umbrella: "#f472b6",
                    blinkSeed: 33
                });

                const dx = streetEvent.dir > 0 ? ex + 16 : ex - 14;
                const dStep = moving ? (Math.floor(tick / 6) % 2) : 0;
                const tailWag = Math.floor(tick / (moving ? 5 : 3)) % 2;
                const sniffDrop = moving ? 0 : 2;

                const leashX = streetEvent.dir > 0 ? ex + 10 : dx + 8;
                px(leashX, swY + 11, 7, 1, "#ef4444");
                px(leashX + (streetEvent.dir > 0 ? 5 : 1), swY + 12, 2, 1, "#ef4444");

                px(dx, swY + 12, 9, 4, "#d97706");
                px(dx + 1, swY + 13, 7, 2, "#f59e0b");
                const tailX = streetEvent.dir > 0 ? dx - 2 : dx + 9;
                px(tailX, swY + 10 - tailWag, 2, 2, "#b45309");
                const headX = streetEvent.dir > 0 ? dx + 7 : dx - 3;
                px(headX, swY + 9 + sniffDrop, 5, 4, "#d97706");
                px(headX + (streetEvent.dir > 0 ? 1 : 2), swY + 8 + sniffDrop, 2, 2, "#92400e");
                px(headX + (streetEvent.dir > 0 ? 4 : 0), swY + 11 + sniffDrop, 1, 1, "#0f172a");
                px(headX + (streetEvent.dir > 0 ? 3 : 1), swY + 10 + sniffDrop, 1, 1, "#0f172a");
                px(dx + 1 + dStep, swY + 16, 2, 2, "#92400e");
                px(dx + 6 - dStep, swY + 16, 2, 2, "#92400e");

                if (tick % 56 < 14) {
                    px(dx - 3, swY + 1, 17, 7, "#ffffff");
                    px(dx - 3, swY + 1, 17, 1, "#1e293b");
                    px(dx - 3, swY + 7, 17, 1, "#1e293b");
                    ctx.fillStyle = "#1e293b";
                    ctx.font = "bold 5px monospace";
                    ctx.textAlign = "center";
                    ctx.fillText("gâu!", dx + 5, swY + 6);
                }
            } else if (streetEvent.type === "old_man") {
                const moving = streetEvent.state === "MOVE";
                drawPixelChibi(ex, swY, {
                    dir: streetEvent.dir,
                    walk: moving,
                    nod: !moving,
                    shirt: "#94a3b8",
                    collar: "#cbd5e1",
                    pants: "#334155",
                    hair: "#e2e8f0",
                    beard: "#f1f5f9",
                    glasses: true,
                    umbrella: "#64748b",
                    blinkSeed: 77
                });
                const caneX = streetEvent.dir > 0 ? ex + 11 : ex - 1;
                px(caneX, swY + 10, 1, 8, "#78350f");
                px(caneX - (streetEvent.dir > 0 ? 1 : 0), swY + 9, 2, 1, "#78350f");
            } else if (streetEvent.type === "hotdog") {
                const vx = ex - 12;
                const moving = streetEvent.state === "MOVE";
                drawPixelChibi(vx, swY, {
                    dir: 1,
                    walk: moving,
                    bob: !moving,
                    shirt: "#ffffff",
                    apron: "#f8fafc",
                    chefHat: true,
                    blinkSeed: 52
                });
                if (!moving) {
                    const flip = Math.floor(tick / 10) % 2;
                    px(vx + 10, swY + 8 - flip, 5, 1, "#cbd5e1");
                    px(vx + 14, swY + 7 - flip, 3, 2, "#ef4444");
                }

                px(ex, swY + 5, 26, 10, "#dc2626");
                px(ex + 1, swY + 2, 24, 4, "#fef08a");
                px(ex + 2, swY - 6, 22, 3, "#ef4444");
                px(ex + 6, swY - 6, 4, 3, "#ffffff");
                px(ex + 16, swY - 6, 4, 3, "#ffffff");
                px(ex + 2, swY - 3, 1, 5, "#cbd5e1");
                px(ex + 23, swY - 3, 1, 5, "#cbd5e1");
                px(ex + 4, swY + 14, 5, 4, "#0f172a");
                px(ex + 17, swY + 14, 5, 4, "#0f172a");
                ctx.fillStyle = "#1e293b";
                ctx.font = "bold 5px monospace";
                ctx.textAlign = "center";
                ctx.fillText("HOTDOG", ex + 13, swY + 11);
            } else if (streetEvent.type === "gta_chase") {
                const spin = Math.floor(tick / 2) % 2;
                const vib = Math.floor(tick / 3) % 2;
                const gy = roadTopY + vib;

                ctx.fillStyle = "rgba(0,0,0,0.42)";
                ctx.beginPath();
                ctx.ellipse(ex + 22, roadTopY + 18, 24, 2.8, 0, 0, Math.PI * 2);
                ctx.fill();

                pxRound(ex - 9 - spin * 3, gy + 9.5, 10 + spin * 3, 3.2, 1.5, "#f97316");
                pxRound(ex - 5 - spin * 2, gy + 10.3, 6 + spin * 2, 1.5, 0.7, "#38bdf8");

                px(ex, gy + 2, 2.2, 6, "#7f1d1d");
                pxRound(ex - 2.5, gy + 0.5, 6.5, 2.5, 1, "#991b1b");

                pxRound(ex + 8.5, gy - 2, 24, 9, 4.5, "#1e293b");
                pxRound(ex + 9.5, gy - 1, 22, 7.5, 3.8, "#b91c1c");
                pxRound(ex + 11, gy + 0.5, 18.5, 5, 2, "#38bdf8");
                pxRound(ex + 12, gy + 0.8, 4.5, 1.8, 0.8, "#bae6fd");
                pxRound(ex + 19.5, gy + 0.4, 4.8, 4.8, 1.8, "#fed7aa");
                px(ex + 20.5, gy + 2.2, 3.5, 1.1, "#0f172a");
                pxRound(ex + 19.5, gy - 0.5, 4.8, 1.4, 0.6, "#1e293b");

                pxRound(ex + 0, gy + 5, 45, 11, 4, "#1e293b");
                pxRound(ex + 1, gy + 6, 43, 9, 3.2, "#ef4444");
                pxRound(ex + 2, gy + 6.2, 40, 2.2, 1, "#fca5a5");
                pxRound(ex + 1, gy + 12, 43, 3, 1.5, "#b91c1c");
                px(ex + 3, gy + 10.5, 39, 1.1, "#ffffff");

                pxRound(ex + 41, gy + 8, 3.5, 3.2, 1.2, "#fef08a");
                pxRound(ex + 1, gy + 8, 2.2, 3.2, 0.8, "#7f1d1d");
                const gBeam = ctx.createLinearGradient(ex + 44, gy + 9.5, ex + 64, gy + 9.5);
                gBeam.addColorStop(0, "rgba(254,240,138,0.4)");
                gBeam.addColorStop(1, "rgba(254,240,138,0)");
                ctx.fillStyle = gBeam;
                ctx.beginPath();
                ctx.moveTo(ex + 44, gy + 7.5);
                ctx.lineTo(ex + 64, gy + 5);
                ctx.lineTo(ex + 64, gy + 14);
                ctx.lineTo(ex + 44, gy + 11.5);
                ctx.closePath();
                ctx.fill();

                [ex + 10, ex + 34].forEach(wx => {
                    ctx.fillStyle = "#0f172a";
                    ctx.beginPath();
                    ctx.arc(wx, roadTopY + 15, 4.2, 0, Math.PI * 2);
                    ctx.fill();
                    ctx.fillStyle = "#cbd5e1";
                    ctx.beginPath();
                    ctx.arc(wx, roadTopY + 15, 2.2, 0, Math.PI * 2);
                    ctx.fill();
                    ctx.fillStyle = "#475569";
                    ctx.beginPath();
                    ctx.arc(wx + Math.cos(tick * 0.55) * 0.9, roadTopY + 15 + Math.sin(tick * 0.55) * 0.9, 0.8, 0, Math.PI * 2);
                    ctx.fill();
                });

                const starFlash = Math.floor(tick / 6) % 2 === 0;
                ctx.fillStyle = starFlash ? "#facc15" : "#ffffff";
                ctx.font = "bold 6px monospace";
                ctx.textAlign = "center";
                ctx.fillText("★★★★★", ex + 22, gy - 6);

                [streetEvent.police1X, streetEvent.police2X].forEach((pxPos, idx) => {
                    const p = Math.round(pxPos);
                    const py = roadTopY + ((tick + idx) % 4 < 2 ? 0 : 1);
                    const sirenRed = Math.floor((tick + idx * 4) / 4) % 2 === 0;

                    ctx.fillStyle = "rgba(0,0,0,0.42)";
                    ctx.beginPath();
                    ctx.ellipse(p + 22, roadTopY + 18, 24, 2.8, 0, 0, Math.PI * 2);
                    ctx.fill();

                    pxRound(p + 8.5, py - 3, 25, 9, 4, "#0f172a");
                    pxRound(p + 9.5, py - 2, 23, 7.5, 3.5, "#1e293b");
                    pxRound(p + 11, py - 0.5, 19.5, 5, 1.8, "#38bdf8");
                    px(p + 19.5, py - 0.5, 1.8, 5, "#0f172a");
                    pxRound(p + 22.2, py - 0.2, 4.6, 4.6, 1.8, "#fed7aa");
                    pxRound(p + 21.5, py - 1.5, 6.2, 2, 0.8, "#1d4ed8");
                    px(p + 25.2, py + 1.4, 0.9, 0.9, "#0f172a");

                    if (idx === 0) {
                        pxRound(p + 12, py - 8.5, 6, 5.2, 2, "#fed7aa");
                        pxRound(p + 11, py - 9.8, 8, 2.2, 1, "#1d4ed8");
                        px(p + 13.2, py - 6.2, 0.9, 0.9, "#0f172a");
                        px(p + 16, py - 6.2, 0.9, 0.9, "#0f172a");
                        pxRound(p + 12, py - 3.2, 6, 3.6, 1, "#1e3a8a");
                        pxRound(p + 18, py - 5.2, 4, 3, 1, "#facc15");
                        pxRound(p + 21, py - 6.2, 2, 5, 0.8, "#ef4444");
                    }

                    pxRound(p + 16, py - 5.2, 4, 2.2, 0.8, sirenRed ? "#ef4444" : "#3b82f6");
                    pxRound(p + 20, py - 5.2, 4, 2.2, 0.8, sirenRed ? "#3b82f6" : "#ef4444");
                    const sGlow = ctx.createRadialGradient(p + 20, py - 4, 1, p + 20, py - 4, 12);
                    sGlow.addColorStop(0, sirenRed ? "rgba(239,68,68,0.45)" : "rgba(59,130,246,0.45)");
                    sGlow.addColorStop(1, "rgba(0,0,0,0)");
                    ctx.fillStyle = sGlow;
                    ctx.beginPath();
                    ctx.arc(p + 20, py - 4, 12, 0, Math.PI * 2);
                    ctx.fill();

                    pxRound(p + 0, py + 4.5, 45, 11.5, 3.8, "#0f172a");
                    pxRound(p + 1, py + 5.5, 43, 9.5, 3.2, "#1e293b");
                    pxRound(p + 12.5, py + 5.5, 19.5, 9.5, 1, "#f8fafc");
                    px(p + 12.5, py + 12.5, 19.5, 2.5, "#cbd5e1");
                    pxRound(p + 43.5, py + 6.5, 3, 7, 1, "#64748b");

                    pxRound(p + 41, py + 7.5, 3, 3.5, 1, "#fef08a");
                    ctx.fillStyle = "#0f172a";
                    ctx.font = "bold 5px monospace";
                    ctx.textAlign = "center";
                    ctx.fillText("POL", p + 22, py + 11.5);

                    [p + 10, p + 34].forEach(wx => {
                        ctx.fillStyle = "#0f172a";
                        ctx.beginPath();
                        ctx.arc(wx, roadTopY + 15, 4.2, 0, Math.PI * 2);
                        ctx.fill();
                        ctx.fillStyle = "#cbd5e1";
                        ctx.beginPath();
                        ctx.arc(wx, roadTopY + 15, 2.2, 0, Math.PI * 2);
                        ctx.fill();
                        ctx.fillStyle = "#475569";
                        ctx.beginPath();
                        ctx.arc(wx + Math.cos(tick * 0.55) * 0.9, roadTopY + 15 + Math.sin(tick * 0.55) * 0.9, 0.8, 0, Math.PI * 2);
                        ctx.fill();
                    });
                });
            } else if (streetEvent.type === "shipper") {
                const spin = Math.floor(tick / 3) % 2;
                px(ex - 4, roadTopY + 2, 8, 6, "#facc15");
                px(ex - 3, roadTopY + 3, 6, 2, "#eab308");
                px(ex, roadTopY + 8, 20, 4, "#16a34a");
                px(ex + 16, roadTopY + 3, 3, 6, "#15803d");
                px(ex + 19, roadTopY + 5, 2, 2, "#fef08a");
                if (streetEvent.state === "MOVE") {
                    px(ex + 21, roadTopY + 4, 10, 4, "rgba(254,240,138,0.28)");
                }
                px(ex + 1, roadTopY + 11, 5, 5, "#0f172a");
                px(ex + 2 + spin, roadTopY + 12, 2, 2, "#94a3b8");
                px(ex + 14, roadTopY + 11, 5, 5, "#0f172a");
                px(ex + 15 + spin, roadTopY + 12, 2, 2, "#94a3b8");

                drawPixelChibi(ex + 4, roadTopY - 6, {
                    dir: 1,
                    hideLegs: true,
                    shirt: "#22c55e",
                    helmet: "#15803d",
                    helmetBrim: "#38bdf8",
                    blinkSeed: 88
                });
                if (streetEvent.state === "DELIVER") {
                    px(ex + 14, roadTopY - 1, 4, 5, "#fde68a");
                    px(ex + 16, roadTopY - 4, 1, 3, "#f472b6");
                }
            }
        }

        function drawBossAndCar() {
            if (boss.state === "HIDDEN") return;
            const cx = Math.round(boss.carX);
            const cy = 180;

            ctx.fillStyle = "rgba(0,0,0,0.42)";
            ctx.beginPath();
            ctx.ellipse(cx + 30, cy + 25.5, 31, 3.6, 0, 0, Math.PI * 2);
            ctx.fill();

            pxRound(cx + 10.5, cy + 0.5, 39, 12, 5.5, "#1e293b");
            pxRound(cx + 11.5, cy + 1.5, 37, 10.5, 4.8, "#ca8a04");
            pxRound(cx + 13.5, cy + 1.5, 33, 3.2, 1.5, "#fef08a");

            pxRound(cx + 14.5, cy + 4.2, 12.5, 6.2, 2, "#0ea5e9");
            pxRound(cx + 15.5, cy + 4.6, 5, 2.2, 1, "#bae6fd");
            px(cx + 27, cy + 4.2, 2, 6.2, "#92400e");
            pxRound(cx + 29, cy + 4.2, 15, 6.2, 2, "#38bdf8");
            pxRound(cx + 30.2, cy + 4.6, 5.5, 2.2, 1, "#e0f2fe");

            pxRound(cx + 0, cy + 10, 60, 13, 4.5, "#1e293b");
            pxRound(cx + 1, cy + 11, 58, 11, 3.8, "#eab308");
            pxRound(cx + 2.5, cy + 11.2, 55, 2.5, 1.2, "#fef08a");
            pxRound(cx + 1, cy + 18, 58, 4, 2, "#b45309");
            px(cx + 3, cy + 16.5, 54, 1, "#fef08a");

            pxRound(cx + 0.5, cy + 13.5, 4, 4, 1.5, boss.state === "DRIVING" ? "#fef08a" : "#fde047");
            if (boss.state === "DRIVING") {
                const beam = ctx.createLinearGradient(cx, cy + 15, cx - 22, cy + 15);
                beam.addColorStop(0, "rgba(254,240,138,0.42)");
                beam.addColorStop(1, "rgba(254,240,138,0)");
                ctx.fillStyle = beam;
                ctx.beginPath();
                ctx.moveTo(cx, cy + 13);
                ctx.lineTo(cx - 22, cy + 10);
                ctx.lineTo(cx - 22, cy + 20);
                ctx.lineTo(cx, cy + 18);
                ctx.closePath();
                ctx.fill();
            }
            pxRound(cx + 55.5, cy + 13.5, 3.5, 4, 1.2, "#ef4444");
            pxRound(cx + 24.5, cy + 14.2, 3.5, 1.2, 0.5, "#fef08a");
            pxRound(cx + 37.5, cy + 14.2, 3.5, 1.2, 0.5, "#fef08a");

            if (boss.doorOpen > 0.1) {
                const dw = Math.round(boss.doorOpen * 12);
                pxRound(cx + 20, cy + 11, dw, 10, 1.5, "#713f12");
                px(cx + 20 + dw - 1, cy + 11, 1.2, 10, "#fef08a");
            }

            const wRot = boss.state === "DRIVING" ? tick * 0.4 : 0;
            [cx + 13, cx + 47].forEach(wx => {
                pxRound(wx - 5.5, cy + 17.5, 11, 5.5, 5, "#0f172a");
                ctx.fillStyle = "#0f172a";
                ctx.beginPath();
                ctx.arc(wx, cy + 21.5, 4.8, 0, Math.PI * 2);
                ctx.fill();
                ctx.fillStyle = "#cbd5e1";
                ctx.beginPath();
                ctx.arc(wx, cy + 21.5, 2.7, 0, Math.PI * 2);
                ctx.fill();
                ctx.fillStyle = "#475569";
                ctx.beginPath();
                ctx.arc(wx + Math.cos(wRot) * 1.1, cy + 21.5 + Math.sin(wRot) * 1.1, 0.9, 0, Math.PI * 2);
                ctx.fill();
            });

            if (boss.chibiOut > 0.05) {
                const bx = Math.round(cx + 24 - boss.chibiOut * 16);
                const by = Math.round(cy - 17 * boss.chibiOut);
                drawPixelChibi(bx, by, {
                    dir: -1,
                    walk: boss.state === "STEPPING",
                    bob: boss.state === "APPROVE",
                    shirt: "#0f172a",
                    tie: "#ef4444",
                    helmet: "#ffffff",
                    helmetBrim: "#cbd5e1",
                    blinkSeed: 5
                });
                if (boss.state === "APPROVE") {
                    const lift = Math.round(Math.sin(boss.thumbWave) * 1.5);
                    const hy = by + 6 + lift;
                    px(bx - 1, hy + 1, 3, 3, "#0f172a");
                    px(bx - 2, hy + 1, 1, 3, "#ffffff");
                    px(bx - 6, hy, 4, 4, "#fed7aa");
                    px(bx - 6, hy + 1, 1, 1, "#d97706");
                    px(bx - 6, hy + 3, 1, 1, "#d97706");
                    px(bx - 4, hy - 3, 2, 3, "#fed7aa");
                    px(bx - 3, hy - 4, 1, 1, "#fed7aa");
                }
            }
        }

        function drawWeatherFX() {
            leaves.forEach(lf => {
                px(lf.x, lf.y, 2, 1, lf.color);
                px(lf.x + 1, lf.y + 1, 1, 1, lf.color);
            });
            rainDrops.forEach(rd => {
                px(rd.x, rd.y, 1, 3, "rgba(186,230,253,0.75)");
            });
        }

        function drawParticles() {
            particles.forEach(p => {
                ctx.save();
                ctx.globalAlpha = Math.max(0, p.life / p.maxLife);
                px(p.x, p.y, p.size, p.size, p.color);
                ctx.restore();
            });
        }

        function loop() {
            updateSimulation();
            drawSkyAndSun();
            drawGroundSidewalkAndRoad();
            drawCrane();
            drawHotelAndScaffolding();
            drawSupervisor();
            drawLoader();
            drawHauler();
            drawIntern();
            drawCarrier();
            drawBuilder();
            drawStreetEvent();
            drawBossAndCar();
            drawWeatherFX();
            drawParticles();
            rafId = requestAnimationFrame(loop);
        }

        loop();

        return function stop() {
            if (rafId) cancelAnimationFrame(rafId);
        };
    }

    function launchScene(mode) {
        if (active) return;
        active = true;
        const dock = document.getElementById("dsNukeDock");
        if (dock) dock.remove();

        const isRepair = mode === "repair";
        const overlay = document.createElement("div");
        overlay.id = "dsNukeOverlay";
        const topBar = document.createElement("div");
        topBar.className = "ds-hazard-bar ds-hazard-top";
        const botBar = document.createElement("div");
        botBar.className = "ds-hazard-bar ds-hazard-bottom";
        document.body.appendChild(overlay);
        document.body.appendChild(topBar);
        document.body.appendChild(botBar);

        const openConstructionUI = () => {
            const scene = document.createElement("div");
            scene.id = "dsBuildScene";
            scene.innerHTML = `
                <h1 style="margin:0; font-size:24px; color:#f1c40f; letter-spacing:0.8px;">${isRepair ? "KHÁCH SẠN ĐANG BẢO TRÌ" : "WEBSITE ĐANG THI CÔNG"}</h1>
                <p style="margin:0; font-size:13px; color:#cbd5e1;">${isRepair ? "Bạn treo máy hơi lâu nên đội kỹ thuật đang làm đẹp lại toàn bộ khách sạn..." : "Tổ đội công trường pixel đang khẩn trương xây lại khách sạn 4 tầng..."}</p>
                <div class="ds-pixel-frame">
                    <div id="dsChibiBubble" class="ds-bubble">${isRepair ? "Bạn treo máy lâu quá, khách sạn xuống cấp hết rồi!" : "Lại ai bấm nút đỏ nữa rồi?"}</div>
                    <canvas id="dsPixelCanvas"></canvas>
                </div>
                <div class="ds-progress-wrap"><div id="dsBuildBar"></div></div>
                <div style="display:flex; gap:10px;">
                    <button id="dsUrgeBtn" type="button" class="ds-build-btn">📢 Thúc giục</button>
                    <button id="dsRestoreBtn" type="button" class="ds-build-btn" style="display:none;">Mở lại Website</button>
                </div>
            `;
            document.body.appendChild(scene);
            requestAnimationFrame(() => { scene.style.opacity = "1"; });

            const pixelCanvas = document.getElementById("dsPixelCanvas");
            const barEl = document.getElementById("dsBuildBar");
            const bubbleEl = document.getElementById("dsChibiBubble");
            const urgeBtn = document.getElementById("dsUrgeBtn");
            const restoreBtn = document.getElementById("dsRestoreBtn");

            const stopLoop = startPixelScene(mode, pixelCanvas, barEl, bubbleEl, urgeBtn, restoreBtn);

            restoreBtn.addEventListener("click", () => {
                playRestoreChime();
                const holyFlash = document.createElement("div");
                holyFlash.id = "dsRestoreFlash";
                document.body.appendChild(holyFlash);
                setTimeout(() => {
                    stopLoop();
                    scene.remove();
                    topBar.remove();
                    botBar.remove();
                    overlay.remove();
                    active = false;
                    coverOpen = false;
                    step = 0;
                    lastEdge = null;
                    lastActivity = Date.now();
                }, 320);
                setTimeout(() => {
                    holyFlash.remove();
                }, 1400);
            });
        };

        if (isRepair) {
            openConstructionUI();
        } else {
            document.body.classList.add("ds-nuke-shaking");
            playSiren();
            setTimeout(() => {
                document.body.classList.remove("ds-nuke-shaking");
                playBoom();
                const flash = document.createElement("div");
                flash.id = "dsNukeFlash";
                document.body.appendChild(flash);
                setTimeout(() => flash.remove(), 1250);
                const canvas = document.createElement("canvas");
                canvas.id = "dsNukeCanvas";
                document.body.appendChild(canvas);
                runExplosionCanvas(canvas);
                openConstructionUI();
            }, 1200);
        }
    }

    function showNukeButton() {
        if (document.getElementById("dsNukeDock") || active) return;
        coverOpen = false;
        const dock = document.createElement("div");
        dock.id = "dsNukeDock";
        dock.innerHTML = `
            <div id="dsNukeBox">
                <button id="dsNukeCore" type="button" title="Nuke">☢</button>
                <div id="dsNukeCover">MỞ</div>
            </div>
            <div id="dsNukeTip">Đừng bấm, bay web đấy!</div>
        `;
        document.body.appendChild(dock);

        const cover = document.getElementById("dsNukeCover");
        const core = document.getElementById("dsNukeCore");
        const tip = document.getElementById("dsNukeTip");

        cover.addEventListener("click", () => {
            coverOpen = true;
            cover.classList.add("open");
            tip.style.display = "block";
        });

        core.addEventListener("click", () => {
            if (!coverOpen) return;
            launchScene("nuke");
        });
    }

    window.dsTriggerRepair = function () {
        launchScene("repair");
    };
    window.dsTriggerNuke = function () {
        launchScene("nuke");
    };

    function resetAfkTimer() {
        lastActivity = Date.now();
    }

    function bindActivityEvents(targetWin) {
        if (!targetWin) return;
        try {
            ["mousemove", "mousedown", "keydown", "scroll", "touchstart"].forEach(ev => {
                targetWin.addEventListener(ev, resetAfkTimer, { passive: true });
            });
        } catch (e) {}
    }

    bindActivityEvents(window);
    const frameEl = document.getElementById("contentFrame");
    if (frameEl) {
        frameEl.addEventListener("load", () => bindActivityEvents(frameEl.contentWindow));
        bindActivityEvents(frameEl.contentWindow);
    }

    setInterval(() => {
        if (active) return;
        const bgAudio = document.getElementById("bgAudioPlayer");
        const isMusicPlaying = !!(bgAudio && !bgAudio.paused && !bgAudio.ended);
        if (isMusicPlaying) {
            lastActivity = Date.now();
            return;
        }
        if (Date.now() - lastActivity >= AFK_THRESHOLD_MS) {
            launchScene("repair");
        }
    }, 1000);

    injectStyles();

    const slider = document.getElementById("volumeSlider");
    if (slider) {
        slider.addEventListener("input", () => {
            const v = Number(slider.value);
            let edge = null;
            if (v <= 0) edge = 0;
            else if (v >= 100) edge = 100;
            if (edge === null || edge === lastEdge) return;
            lastEdge = edge;
            if (edge === seq[step]) {
                step++;
                if (step === seq.length) {
                    step = 0;
                    showNukeButton();
                }
            } else {
                step = edge === 0 ? 1 : 0;
            }
        });
    }
})();