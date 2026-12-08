document.addEventListener("DOMContentLoaded", function () {
    const SVG_NS = "http://www.w3.org/2000/svg";
    const HEX_R = 26;

    let appState = null;
    let activeAction = "MOVE"; // MOVE, BASIC, SKILL_1, ULTIMATE
    let hoverCoord = null;
    let studioCore = null;
    let studioBoot = {
        Category: "standard",
        Name: "Bốt Hành Quân DreamStay",
        Tier: "Rare",
        Icon: "🥾",
        Stat1: "PATK",
        Stat2: "SPD"
    };

    async function callApi(method, payload = {}) {
        const res = await fetch(`Eternity.aspx/${method}`, {
            method: "POST",
            headers: { "Content-Type": "application/json; charset=utf-8" },
            body: JSON.stringify(payload)
        });
        if (!res.ok) throw new Error(`HTTP ${res.status}`);
        const json = await res.json();
        return json.d;
    }

    function axialToPixel(q, r) {
        const x = HEX_R * Math.sqrt(3) * (q + r / 2);
        const y = HEX_R * 1.5 * r;
        return { x, y };
    }

    function hexDistance(a, b) {
        return (Math.abs(a.Q - b.Q) + Math.abs(a.R - b.R) + Math.abs((-a.Q - a.R) - (-b.Q - b.R))) / 2;
    }

    function hexPoints(cx, cy, r) {
        const pts = [];
        for (let i = 0; i < 6; i++) {
            const angle = (Math.PI / 180) * (60 * i - 30);
            pts.push(`${(cx + r * Math.cos(angle)).toFixed(1)},${(cy + r * Math.sin(angle)).toFixed(1)}`);
        }
        return pts.join(" ");
    }

    function getTerrainLabel(t) {
        switch (t) {
            case 0: return { cls: "FloorStone", icon: "", name: "Sàn Đá" };
            case 1: return { cls: "FloorGrass", icon: "", name: "Thảm Cỏ" };
            case 2: return { cls: "CoverLow", icon: "🛡️", name: "Vật Cản Thấp" };
            case 3: return { cls: "WallHigh", icon: "🧱", name: "Tường Cao (Chắn tầm)" };
            case 4: return { cls: "Void", icon: "🕳️", name: "Vực Sâu" };
            case 5: return { cls: "Brush", icon: "🌿", name: "Bụi Rậm (+25 EVA)" };
            case 6: return { cls: "SpikeTrap", icon: "✴️", name: "Bẫy Gai (-70 HP)" };
            default: return { cls: "FloorStone", icon: "", name: "Sàn" };
        }
    }

    function getPlayer() {
        return appState?.match?.Combatants?.find(c => c.Side === "Ally");
    }

    function getSelectedSkill() {
        if (activeAction === "MOVE") return null;
        return appState?.skills?.find(s => s.Code === activeAction) || null;
    }

    function renderTopControls() {
        const selHero = document.getElementById("selHero");
        if (selHero.options.length === 0 && appState.heroes) {
            appState.heroes.forEach(h => {
                const opt = document.createElement("option");
                opt.value = h.Code;
                opt.textContent = `${h.Avatar} ${h.Name}`;
                selHero.appendChild(opt);
            });
        }
        selHero.value = appState.match.HeroCode;
        document.getElementById("selMap").value = appState.match.MapId;

        const player = getPlayer();
        const ap = player ? player.CurrentAP : 0;
        const maxAp = player ? player.MaxAP : 20;
        document.getElementById("apText").textContent = `${ap}/${maxAp}`;

        const dots = document.getElementById("apDots");
        dots.innerHTML = "";
        for (let i = 0; i < 10; i++) {
            const d = document.createElement("div");
            d.className = "et-ap-dot" + (i < Math.ceil(ap / 2) ? " on" : "");
            dots.appendChild(d);
        }
    }

    function renderStatGrid(containerId, stats) {
        const el = document.getElementById(containerId);
        if (!el || !stats) return;
        const items = [
            ["HP", Math.round(stats.HP)], ["MP", Math.round(stats.MP)],
            ["PATK", Math.round(stats.PATK)], ["MATK", Math.round(stats.MATK)],
            ["PDEF", Math.round(stats.PDEF)], ["MDEF", Math.round(stats.MDEF)],
            ["PPEN", Math.round(stats.PPEN)], ["MPEN", Math.round(stats.MPEN)],
            ["CRT", `${stats.CRT.toFixed(0)}%`], ["CDMG", `${stats.CDMG.toFixed(0)}%`],
            ["ACC", Math.round(stats.ACC)], ["EVA", Math.round(stats.EVA)],
            ["FOR", Math.round(stats.FOR)], ["MAS", Math.round(stats.MAS)],
            ["IMP", Math.round(stats.IMP)], ["TEN", Math.round(stats.TEN)],
            ["MOV", stats.MOV], ["RAN", stats.RAN],
            ["SPD", Math.round(stats.SPD)], ["TPG", stats.TPG.toFixed(1)]
        ];
        el.innerHTML = items.map(([k, v]) => `<div class="et-stat-item"><span>${k}</span><span>${v}</span></div>`).join("");
    }

    function renderLeftPanel() {
        const player = getPlayer();
        if (!player) return;
        const preset = appState.heroes.find(h => h.Code === player.CharacterCode);
        document.getElementById("heroAvatar").textContent = player.Avatar;
        document.getElementById("heroName").textContent = player.Name;
        document.getElementById("heroRole").textContent = preset ? preset.Role : "";

        const hpPct = Math.max(0, Math.min(100, (player.CurrentHP / player.MaxHP) * 100));
        const mpPct = Math.max(0, Math.min(100, (player.CurrentMP / player.MaxMP) * 100));
        const tpPct = Math.max(0, Math.min(100, (player.CurrentTP / player.MaxTP) * 100));

        document.getElementById("heroBars").innerHTML = `
            <div class="et-bar-row">
                <div class="et-bar-label"><span>HP ${player.Shield > 0 ? `(+${Math.round(player.Shield)} 🛡️)` : ""}</span><span>${Math.round(player.CurrentHP)} / ${Math.round(player.MaxHP)}</span></div>
                <div class="et-bar-track"><div class="et-bar-fill fill-hp" style="width:${hpPct}%"></div></div>
            </div>
            <div class="et-bar-row">
                <div class="et-bar-label"><span>MP (Mana)</span><span>${Math.round(player.CurrentMP)} / ${Math.round(player.MaxMP)}</span></div>
                <div class="et-bar-track"><div class="et-bar-fill fill-mp" style="width:${mpPct}%"></div></div>
            </div>
            <div class="et-bar-row">
                <div class="et-bar-label"><span>TP (Nộ Tuyệt Kỹ)</span><span>${Math.round(player.CurrentTP)} / ${Math.round(player.MaxTP)}</span></div>
                <div class="et-bar-track"><div class="et-bar-fill fill-tp" style="width:${tpPct}%"></div></div>
            </div>
        `;

        const b = appState.match.Boots;
        if (b) {
            document.getElementById("bootSummary").textContent = `${b.Icon} ${b.Name}`;
        }
        renderStatGrid("statGrid", player.Stats);
    }

    function renderTimeline() {
        document.getElementById("turnBadge").textContent = `Lượt ${appState.match.TurnNumber}`;
        const box = document.getElementById("timelineItems");
        box.innerHTML = (appState.actionOrder || []).map(item => `
            <div class="et-tl-chip ${item.side === "Ally" ? "ally" : "enemy"}">
                <span>${item.avatar}</span>
                <span>${item.name.split("–")[0].trim()}</span>
                <span style="color:#c5a059;">AV ${item.actionValue}</span>
            </div>
        `).join("");
    }

    function renderActionDock() {
        const player = getPlayer();
        const dock = document.getElementById("actionDock");
        if (!player) return;

        const isPlaying = appState.match.Status === "Playing";
        let html = `
            <button type="button" class="et-action-btn ${activeAction === "MOVE" ? "active" : ""}" data-act="MOVE" ${!isPlaying ? "disabled" : ""}>
                <div class="et-act-top"><span>🚶 Di Chuyển</span><span class="et-act-cost">MOV ${player.Stats.MOV}</span></div>
                <div class="et-act-desc">Trong tầm MOV: 0 AP • Vượt tầm: 1-2 AP/ô</div>
            </button>
        `;

        (appState.skills || []).forEach(sk => {
            const enough = isPlaying && player.CurrentAP >= sk.ApCost && player.CurrentMP >= sk.MpCost && player.CurrentTP >= sk.TpCost;
            const costs = [`${sk.ApCost} AP`];
            if (sk.MpCost > 0) costs.push(`${sk.MpCost} MP`);
            if (sk.TpCost > 0) costs.push(`${sk.TpCost} TP`);
            html += `
                <button type="button" class="et-action-btn ${activeAction === sk.Code ? "active" : ""}" data-act="${sk.Code}" ${!enough ? "disabled" : ""}>
                    <div class="et-act-top"><span>${sk.Icon} ${sk.Name}</span><span class="et-act-cost">${costs.join(" • ")}</span></div>
                    <div class="et-act-desc">${sk.Description}</div>
                </button>
            `;
        });

        dock.innerHTML = html;
        dock.querySelectorAll(".et-action-btn").forEach(btn => {
            btn.addEventListener("click", async () => {
                const act = btn.getAttribute("data-act");
                const sk = (appState.skills || []).find(s => s.Code === act);
                if (sk && sk.SelfTarget) {
                    const p = getPlayer();
                    await executeSkillOn(sk.Code, p.Coordinates.Q, p.Coordinates.R);
                    return;
                }
                activeAction = act;
                renderActionDock();
                renderBoard();
            });
        });

        document.getElementById("btnEndTurn").disabled = !isPlaying;
    }

    function renderBoard() {
        const svg = document.getElementById("hexBoardSvg");
        svg.innerHTML = "";
        const player = getPlayer();
        const skill = getSelectedSkill();
        const reachable = appState.reachable || {};

        let aoeSet = new Set();
        if (skill && hoverCoord && skill.AoeRadius > 0) {
            appState.match.Tiles.forEach(t => {
                if (hexDistance(t.Coordinates, hoverCoord) <= skill.AoeRadius) {
                    aoeSet.add(`${t.Coordinates.Q},${t.Coordinates.R}`);
                }
            });
        }

        // Draw tiles
        appState.match.Tiles.forEach(tile => {
            const c = tile.Coordinates;
            const key = `${c.Q},${c.R}`;
            const { x, y } = axialToPixel(c.Q, c.R);
            const info = getTerrainLabel(tile.Type);

            const poly = document.createElementNS(SVG_NS, "polygon");
            poly.setAttribute("points", hexPoints(x, y, HEX_R - 1.5));

            let cls = `hex-poly terrain-${info.cls}`;
            if (activeAction === "MOVE" && reachable[key] !== undefined) {
                const cost = reachable[key];
                cls += cost === 0 ? " reach-free" : (cost <= player.Stats.MOV ? " reach-mid" : " reach-far");
            } else if (skill && player && hexDistance(player.Coordinates, c) <= skill.Range) {
                cls += " skill-range";
            }
            if (aoeSet.has(key)) {
                cls += " skill-aoe";
            }

            poly.setAttribute("class", cls);

            poly.addEventListener("mouseenter", () => handleTileHover(c, info, reachable[key]));
            poly.addEventListener("click", () => handleTileClick(c));
            svg.appendChild(poly);

            if (info.icon) {
                const txt = document.createElementNS(SVG_NS, "text");
                txt.setAttribute("x", x);
                txt.setAttribute("y", y + 5);
                txt.setAttribute("text-anchor", "middle");
                txt.setAttribute("font-size", "15");
                txt.setAttribute("pointer-events", "none");
                txt.textContent = info.icon;
                svg.appendChild(txt);
            }
        });

        // Draw combatants
        appState.match.Combatants.filter(u => u.CurrentHP > 0).forEach(unit => {
            const { x, y } = axialToPixel(unit.Coordinates.Q, unit.Coordinates.R);
            const g = document.createElementNS(SVG_NS, "g");
            g.setAttribute("pointer-events", "none");

            const ring = document.createElementNS(SVG_NS, "circle");
            ring.setAttribute("cx", x);
            ring.setAttribute("cy", y - 1);
            ring.setAttribute("r", 15);
            ring.setAttribute("fill", unit.Side === "Ally" ? "rgba(197,160,89,0.28)" : "rgba(231,76,60,0.28)");
            ring.setAttribute("stroke", unit.Side === "Ally" ? "#c5a059" : "#e74c3c");
            ring.setAttribute("stroke-width", "2.2");
            g.appendChild(ring);

            const ico = document.createElementNS(SVG_NS, "text");
            ico.setAttribute("x", x);
            ico.setAttribute("y", y + 5);
            ico.setAttribute("text-anchor", "middle");
            ico.setAttribute("font-size", "17");
            ico.textContent = unit.Avatar;
            g.appendChild(ico);

            const hpPct = Math.max(0, Math.min(1, unit.CurrentHP / unit.MaxHP));
            const bgBar = document.createElementNS(SVG_NS, "rect");
            bgBar.setAttribute("x", x - 14);
            bgBar.setAttribute("y", y + 14);
            bgBar.setAttribute("width", 28);
            bgBar.setAttribute("height", 4);
            bgBar.setAttribute("rx", 2);
            bgBar.setAttribute("fill", "#111");
            g.appendChild(bgBar);

            const fgBar = document.createElementNS(SVG_NS, "rect");
            fgBar.setAttribute("x", x - 14);
            fgBar.setAttribute("y", y + 14);
            fgBar.setAttribute("width", (28 * hpPct).toFixed(1));
            fgBar.setAttribute("height", 4);
            fgBar.setAttribute("rx", 2);
            fgBar.setAttribute("fill", unit.Side === "Ally" ? "#2ecc71" : "#e74c3c");
            g.appendChild(fgBar);

            svg.appendChild(g);
        });
    }

    async function handleTileHover(c, info, moveCost) {
        hoverCoord = c;
        let text = `[Q:${c.Q}, R:${c.R}] ${info.name}`;
        if (activeAction === "MOVE" && moveCost !== undefined) {
            text += ` • Chi phí: ${moveCost} AP`;
        }
        document.getElementById("coordHover").textContent = text;

        const skill = getSelectedSkill();
        if (skill) {
            renderBoard();
            const enemy = appState.match.Combatants.find(u => u.CurrentHP > 0 && u.Side === "Enemy" && u.Coordinates.Q === c.Q && u.Coordinates.R === c.R);
            if (enemy) {
                const prev = await callApi("PreviewDamage", { skillCode: skill.Code, q: c.Q, r: c.R });
                if (prev) {
                    document.getElementById("damagePreviewBox").innerHTML = `
                        <div><strong>${prev.skillName}</strong> → <span style="color:#e74c3c;">${prev.targetName}</span></div>
                        <div>Sát thương dự kiến: <strong style="color:#c5a059;">~${prev.estimatedDamage}</strong> (${prev.damageType})</div>
                        <div>Tỉ lệ trúng: <strong>${prev.hitRate}%</strong> • Chí mạng: <strong>${prev.critChance}%</strong></div>
                        <div>Xuyên giáp: <strong>${prev.penetrationRate}%</strong> (DEF hiệu dụng: ${prev.effectiveDefense})</div>
                    `;
                }
            }
        }
    }

    async function handleTileClick(c) {
        if (appState.match.Status !== "Playing") return;
        if (activeAction === "MOVE") {
            const key = `${c.Q},${c.R}`;
            if (appState.reachable && appState.reachable[key] !== undefined) {
                const res = await callApi("MovePlayer", { q: c.Q, r: c.R });
                appState = res.state;
                renderAll();
            }
        } else {
            await executeSkillOn(activeAction, c.Q, c.R);
        }
    }

    async function executeSkillOn(skillCode, q, r) {
        const res = await callApi("CastSkill", { skillCode, q, r });
        appState = res.state;
        if (res.action && !res.action.success) {
            document.getElementById("coordHover").textContent = `⚠️ ${res.action.message}`;
        } else {
            activeAction = "MOVE";
        }
        renderAll();
    }

    function renderRightPanel() {
        const vitals = document.getElementById("vitalsList");
        vitals.innerHTML = appState.match.Combatants.map(u => {
            const pct = Math.max(0, Math.min(100, (u.CurrentHP / u.MaxHP) * 100));
            const tags = [];
            if (u.IsStunned) tags.push("💫 Choáng");
            if (u.IsRooted) tags.push("⛓️ Trói");
            if (u.Shield > 0) tags.push(`🛡️ ${Math.round(u.Shield)}`);
            return `
                <div class="et-vital-card ${u.CurrentHP <= 0 ? "dead" : ""}">
                    <div style="display:flex; justify-content:space-between; font-size:12px; font-weight:700; margin-bottom:4px;">
                        <span>${u.Avatar} ${u.Name}</span>
                        <span style="color:${u.Side === "Ally" ? "#c5a059" : "#e74c3c"};">${Math.round(u.CurrentHP)}/${Math.round(u.MaxHP)}</span>
                    </div>
                    <div class="et-bar-track"><div class="et-bar-fill" style="width:${pct}%; background:${u.Side === "Ally" ? "#2ecc71" : "#e74c3c"};"></div></div>
                    ${tags.length ? `<div style="font-size:10px; color:#c5a059; margin-top:4px;">${tags.join(" • ")}</div>` : ""}
                </div>
            `;
        }).join("");

        const logBox = document.getElementById("combatLogList");
        logBox.innerHTML = (appState.match.Logs || []).map(l => `<div class="et-log-item">${l}</div>`).join("");

        const banner = document.getElementById("matchResultBanner");
        if (appState.match.Status === "Victory") {
            document.getElementById("resultIcon").textContent = "🏆";
            document.getElementById("resultTitle").textContent = "CHIẾN THẮNG ĐẤU TRƯỜNG!";
            document.getElementById("resultSub").textContent = `Bạn đã đánh bại toàn bộ kẻ địch trong ${appState.match.TurnNumber} lượt bằng chiến thuật chuẩn xác.`;
            banner.classList.add("show");
        } else if (appState.match.Status === "Defeat") {
            document.getElementById("resultIcon").textContent = "💀";
            document.getElementById("resultTitle").textContent = "THẤT BẠI";
            document.getElementById("resultSub").textContent = "Hãy thử tùy chỉnh CoreStats hoặc chế tác Giày mới trong Studio để phản công!";
            banner.classList.add("show");
        } else {
            banner.classList.remove("show");
        }
    }

    function renderStudio() {
        if (!studioCore && appState.match.CustomCore) {
            studioCore = { ...appState.match.CustomCore };
        }
        const total = studioCore.STR + studioCore.CON + studioCore.DEX + studioCore.INT + studioCore.WIS + studioCore.CHA;
        const budgetEl = document.getElementById("coreBudgetBadge");
        budgetEl.textContent = `${total} / 60`;
        budgetEl.style.color = total === 60 ? "#2ecc71" : "#e74c3c";

        const keys = [
            ["STR", "Sức mạnh (HP, PATK, FOR)"],
            ["CON", "Thể chất (HP, PDEF, MAS)"],
            ["DEX", "Khéo léo (PATK, EVA, SPD)"],
            ["INT", "Trí tuệ (MP, MATK, ACC)"],
            ["WIS", "Minh mẫn (MATK, MDEF, TEN)"],
            ["CHA", "Uy lực (PPEN, MPEN, IMP)"]
        ];

        const alloc = document.getElementById("coreAllocator");
        alloc.innerHTML = keys.map(([k, desc]) => `
            <div class="et-core-row">
                <div>
                    <div style="font-size:13px; font-weight:700; color:#c5a059;">${k}</div>
                    <div style="font-size:10px; color:#aaa;">${desc}</div>
                </div>
                <div style="display:flex; align-items:center; gap:10px;">
                    <button type="button" class="et-step-btn" data-stat="${k}" data-delta="-1">-</button>
                    <span style="min-width:24px; text-align:center; font-weight:700;">${studioCore[k]}</span>
                    <button type="button" class="et-step-btn" data-stat="${k}" data-delta="1">+</button>
                </div>
            </div>
        `).join("");

        alloc.querySelectorAll(".et-step-btn").forEach(btn => {
            btn.addEventListener("click", async () => {
                const k = btn.getAttribute("data-stat");
                const d = parseInt(btn.getAttribute("data-delta"), 10);
                const curTotal = studioCore.STR + studioCore.CON + studioCore.DEX + studioCore.INT + studioCore.WIS + studioCore.CHA;
                if (d > 0 && curTotal >= 60) return;
                if (d < 0 && studioCore[k] <= 1) return;
                studioCore[k] += d;
                renderStudio();
                await refreshStudioPreview();
            });
        });
    }

    async function refreshStudioPreview() {
        const stats = await callApi("PreviewBuildStats", {
            heroCode: document.getElementById("selHero").value,
            customCore: studioCore,
            boots: studioBoot
        });
        renderStatGrid("studioStatPreview", stats);
    }

    function renderAll() {
        renderTopControls();
        renderLeftPanel();
        renderTimeline();
        renderActionDock();
        renderBoard();
        renderRightPanel();
    }

    function switchTab(mode) {
        const isArena = mode === "arena";
        document.getElementById("arenaView").style.display = isArena ? "grid" : "none";
        document.getElementById("studioView").classList.toggle("active", !isArena);
        document.getElementById("tabArenaBtn").classList.toggle("active", isArena);
        document.getElementById("tabStudioBtn").classList.toggle("active", !isArena);
        if (!isArena) {
            renderStudio();
            refreshStudioPreview();
        }
    }

    document.getElementById("tabArenaBtn").addEventListener("click", () => switchTab("arena"));
    document.getElementById("tabStudioBtn").addEventListener("click", () => switchTab("studio"));
    document.getElementById("btnQuickForge").addEventListener("click", () => switchTab("studio"));

    document.getElementById("selHero").addEventListener("change", async () => {
        const code = document.getElementById("selHero").value;
        const preset = appState.heroes.find(h => h.Code === code);
        studioCore = preset ? { ...preset.CoreStats } : null;
        activeAction = "MOVE";
        appState = await callApi("StartNewMatch", { heroCode: code, mapId: document.getElementById("selMap").value, customCore: studioCore, boots: studioBoot });
        renderAll();
    });

    document.getElementById("selMap").addEventListener("change", async () => {
        activeAction = "MOVE";
        appState = await callApi("StartNewMatch", { heroCode: document.getElementById("selHero").value, mapId: document.getElementById("selMap").value, customCore: studioCore, boots: studioBoot });
        renderAll();
    });

    async function resetCurrentMatch() {
        activeAction = "MOVE";
        appState = await callApi("StartNewMatch", { heroCode: document.getElementById("selHero").value, mapId: document.getElementById("selMap").value, customCore: studioCore, boots: studioBoot });
        renderAll();
    }

    document.getElementById("btnResetMatch").addEventListener("click", resetCurrentMatch);
    document.getElementById("btnBannerReset").addEventListener("click", resetCurrentMatch);

    document.getElementById("btnEndTurn").addEventListener("click", async () => {
        activeAction = "MOVE";
        appState = await callApi("EndTurn", {});
        renderAll();
    });

    document.getElementById("btnResetCore").addEventListener("click", async () => {
        const code = document.getElementById("selHero").value;
        const preset = appState.heroes.find(h => h.Code === code);
        if (preset) studioCore = { ...preset.CoreStats };
        renderStudio();
        await refreshStudioPreview();
    });

    document.querySelectorAll("#bootCatSelector .et-cat-card").forEach(card => {
        card.addEventListener("click", async () => {
            document.querySelectorAll("#bootCatSelector .et-cat-card").forEach(c => c.classList.remove("active"));
            card.classList.add("active");
            studioBoot.Category = card.getAttribute("data-cat");
            document.getElementById("wrapStat1").style.display = studioBoot.Category === "mobility" ? "none" : "block";
            document.getElementById("wrapStat2").style.display = studioBoot.Category === "specialized" ? "block" : "none";
            await refreshStudioPreview();
        });
    });

    document.getElementById("selBootStat1").addEventListener("change", async (e) => {
        studioBoot.Stat1 = e.target.value;
        await refreshStudioPreview();
    });
    document.getElementById("selBootStat2").addEventListener("change", async (e) => {
        studioBoot.Stat2 = e.target.value;
        await refreshStudioPreview();
    });
    document.getElementById("inpBootName").addEventListener("input", (e) => {
        studioBoot.Name = e.target.value.trim() || "Bốt DreamStay";
    });
    document.getElementById("selBootIcon").addEventListener("change", (e) => {
        studioBoot.Icon = e.target.value;
    });

    document.getElementById("btnApplyBuild").addEventListener("click", async () => {
        studioBoot.Name = document.getElementById("inpBootName").value.trim() || "Bốt DreamStay";
        studioBoot.Icon = document.getElementById("selBootIcon").value;
        studioBoot.Stat1 = document.getElementById("selBootStat1").value;
        studioBoot.Stat2 = document.getElementById("selBootStat2").value;
        activeAction = "MOVE";
        appState = await callApi("StartNewMatch", {
            heroCode: document.getElementById("selHero").value,
            mapId: document.getElementById("selMap").value,
            customCore: studioCore,
            boots: studioBoot
        });
        switchTab("arena");
        renderAll();
    });

    callApi("InitOrGetState", {}).then(data => {
        appState = data;
        if (appState.match && appState.match.CustomCore) {
            studioCore = { ...appState.match.CustomCore };
        }
        renderAll();
    });
});
