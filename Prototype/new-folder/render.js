(function () {
  "use strict";

  const W = 1152;
  const H = 528;
  const C = {
    paper: "#f6f4e9", grid: "#e7e6da", ink: "#2c3938", muted: "#6f7a70",
    mint: "#9ec9ab", teal: "#337d70", paleTeal: "#e1ecdf", yellow: "#f4ca55",
    yellowLight: "#ffe28a", brass: "#ac8742", coral: "#d87358", red: "#b95745",
    platform: "#374641", platformSide: "#46534a", white: "#fffdf3"
  };
  const font = '"Segoe UI", "Malgun Gothic", sans-serif';

  function rounded(ctx, x, y, w, h, r) {
    r = Math.max(0, Math.min(r, Math.abs(w) / 2, Math.abs(h) / 2));
    ctx.beginPath();
    ctx.moveTo(x + r, y);
    ctx.lineTo(x + w - r, y);
    ctx.quadraticCurveTo(x + w, y, x + w, y + r);
    ctx.lineTo(x + w, y + h - r);
    ctx.quadraticCurveTo(x + w, y + h, x + w - r, y + h);
    ctx.lineTo(x + r, y + h);
    ctx.quadraticCurveTo(x, y + h, x, y + h - r);
    ctx.lineTo(x, y + r);
    ctx.quadraticCurveTo(x, y, x + r, y);
    ctx.closePath();
  }

  function box(ctx, x, y, w, h, fill, stroke, radius, lineWidth) {
    rounded(ctx, x, y, w, h, radius == null ? 4 : radius);
    if (fill) { ctx.fillStyle = fill; ctx.fill(); }
    if (stroke) {
      ctx.strokeStyle = stroke;
      ctx.lineWidth = lineWidth || 1.5;
      ctx.stroke();
    }
  }

  function line(ctx, x1, y1, x2, y2, color, width) {
    ctx.beginPath();
    ctx.moveTo(x1, y1); ctx.lineTo(x2, y2);
    ctx.strokeStyle = color; ctx.lineWidth = width || 1.5; ctx.stroke();
  }

  function text(ctx, value, x, y, size, color, align, weight) {
    ctx.font = `${weight || 600} ${size || 18}px ${font}`;
    ctx.fillStyle = color || C.ink;
    ctx.textAlign = align || "left";
    ctx.textBaseline = "middle";
    ctx.fillText(String(value), x, y);
  }

  function circle(ctx, x, y, r, fill, stroke, width) {
    ctx.beginPath(); ctx.arc(x, y, r, 0, Math.PI * 2);
    if (fill) { ctx.fillStyle = fill; ctx.fill(); }
    if (stroke) { ctx.strokeStyle = stroke; ctx.lineWidth = width || 1.5; ctx.stroke(); }
  }

  function pill(ctx, label, x, y, fill, color) {
    ctx.font = `650 18px ${font}`;
    const width = ctx.measureText(label).width + 20;
    box(ctx, x - width / 2, y - 13, width, 26, fill || C.paper, null, 5);
    text(ctx, label, x, y, 18, color || C.ink, "center");
  }

  function drawBackground(ctx) {
    ctx.fillStyle = C.paper;
    ctx.fillRect(0, 0, W, H);
    ctx.beginPath();
    for (let x = 0.5; x < W; x += 24) {
      ctx.moveTo(x, 0); ctx.lineTo(x, H);
    }
    for (let y = 0.5; y < H; y += 24) {
      ctx.moveTo(0, y); ctx.lineTo(W, y);
    }
    ctx.strokeStyle = C.grid; ctx.lineWidth = 0.65; ctx.stroke();
    // A quiet edge treatment keeps the room feeling like a paper workspace.
    ctx.fillStyle = "rgba(246,244,233,.45)";
    ctx.fillRect(0, 0, W, 12);
  }

  function drawConnections(ctx, state) {
    const level = state.level || {};
    const buttons = level.buttons || [];
    const targets = (level.gates || []).slice();
    if (level.core) targets.push(level.core);
    ctx.save();
    ctx.setLineDash([3, 7]);
    targets.forEach(function (target) {
      const ids = Array.isArray(target.buttons) ? target.buttons : [];
      if (ids.length > 3) return;
      ids.forEach(function (id, index) {
        const b = buttons.find(function (item) { return item.id === id; });
        if (!b) return;
        const active = !!(state.buttonStates && state.buttonStates[id]);
        const x1 = b.x + (b.w || 72) / 2;
        const x2 = target.x + target.w / 2;
        const midY = Math.max(30, Math.min(b.y, target.y) - 30 - index * 9);
        ctx.beginPath();
        ctx.moveTo(x1, b.y - 4); ctx.lineTo(x1, midY);
        ctx.lineTo(x2, midY); ctx.lineTo(x2, target.y - 8);
        ctx.strokeStyle = active ? "rgba(51,125,112,.43)" : "rgba(111,122,112,.24)";
        ctx.lineWidth = 1.5; ctx.stroke();
      });
    });
    ctx.restore();
  }

  function drawPlatform(ctx, p) {
    if (!(p.w > 0 && p.h > 0)) return;
    box(ctx, p.x + 2, p.y + 5, p.w, p.h, "rgba(44,57,56,.12)", null, 1);
    ctx.fillStyle = C.platform;
    ctx.fillRect(p.x, p.y, p.w, p.h);
    ctx.fillStyle = C.mint;
    ctx.fillRect(p.x, p.y, p.w, Math.min(4, p.h));
    ctx.fillStyle = C.platformSide;
    if (p.h > 18) ctx.fillRect(p.x, p.y + 10, p.w, p.h - 10);
    ctx.save();
    ctx.beginPath(); ctx.rect(p.x, p.y + 12, p.w, Math.max(0, p.h - 12)); ctx.clip();
    ctx.strokeStyle = "rgba(246,244,233,.065)"; ctx.lineWidth = 1;
    for (let x = p.x - p.h; x < p.x + p.w; x += 18) {
      ctx.beginPath(); ctx.moveTo(x, p.y + p.h); ctx.lineTo(x + p.h, p.y + 12); ctx.stroke();
    }
    ctx.restore();
  }

  function drawWall(ctx, wall, state) {
    if ((state.broken || []).includes(wall.id)) return;
    if (!wall.breakable) { drawPlatform(ctx, wall); return; }
    const x = wall.x, y = wall.y, w = wall.w, h = wall.h;
    box(ctx, x + 3, y + 4, w, h, "rgba(185,87,69,.11)", null, 2);
    box(ctx, x, y, w, h, "#f7dfce", C.red, 2, 2);
    ctx.save();
    ctx.beginPath(); ctx.rect(x + 2, y + 2, w - 4, h - 4); ctx.clip();
    for (let offset = -h; offset < w + h; offset += 16) {
      line(ctx, x + offset, y + h, x + offset + h, y, "rgba(185,87,69,.23)", 5);
    }
    ctx.restore();
    const cx = x + w / 2, cy = y + h / 2;
    if (w >= 22 && h >= 34) {
      box(ctx, cx - 12, cy - 17, 24, 34, C.paper, C.red, 3, 1.5);
      ctx.beginPath();
      ctx.moveTo(cx + 3, cy - 11); ctx.lineTo(cx - 6, cy + 1);
      ctx.lineTo(cx, cy + 1); ctx.lineTo(cx - 2, cy + 11);
      ctx.lineTo(cx + 7, cy - 2); ctx.lineTo(cx + 1, cy - 2);
      ctx.closePath(); ctx.fillStyle = C.red; ctx.fill();
    }
  }

  function drawButton(ctx, b, state) {
    const active = !!(state.buttonStates && state.buttonStates[b.id]);
    const w = b.w || 72;
    const y = b.y + (active ? 4 : 0);
    box(ctx, b.x - 4, b.y + 7, w + 8, 9, C.ink, null, 2);
    box(ctx, b.x, y - 1, w, active ? 9 : 13,
      active ? C.mint : C.yellow, C.ink, 3, 1.5);
    const count = Number(b.weight) > 1 ? 3 : 1;
    for (let i = 0; i < count; i++) {
      const dx = b.x + w / 2 + (i - (count - 1) / 2) * 8;
      line(ctx, dx, y + 2, dx, y + 6, active ? C.teal : C.brass, 2);
    }
    text(ctx, active ? "ON" : (Number(b.weight) > 1 ? "HEAVY" : "PRESS"),
      b.x + w / 2, b.y - 18, 18, active ? C.teal : C.muted, "center", 650);
  }

  function lock(ctx, x, y, color) {
    ctx.strokeStyle = color; ctx.lineWidth = 2.5;
    ctx.beginPath(); ctx.arc(x, y - 2, 6, Math.PI, 0); ctx.stroke();
    box(ctx, x - 9, y - 2, 18, 14, color, null, 2);
    circle(ctx, x, y + 3, 1.6, C.paper);
    line(ctx, x, y + 3, x, y + 7, C.paper, 1.5);
  }

  function drawGate(ctx, gate, state, t) {
    const data = (state.gateStates && state.gateStates[gate.id]) || {};
    const open = !!data.open;
    const x = gate.x, y = gate.y, w = gate.w, h = gate.h;
    const keyLocked = !!gate.key && !data.unlocked;
    const accent = keyLocked ? C.brass : C.teal;
    ctx.save();
    if (open) {
      ctx.fillStyle = "rgba(158,201,171,.12)"; ctx.fillRect(x, y, w, h);
      ctx.setLineDash([5, 5]);
      box(ctx, x + 2, y + 2, w - 4, h - 2, null, "rgba(51,125,112,.48)", 2, 1.5);
      ctx.setLineDash([]);
      line(ctx, x + 2, y + 3, x + w - 2, y + 3, C.teal, 5);
    } else {
      box(ctx, x + 3, y + 4, w, h, "rgba(44,57,56,.12)", null, 3);
      box(ctx, x, y, w, h, "#dddccb", accent, 3, 2);
      ctx.fillStyle = "#e9e5d6"; ctx.fillRect(x + 5, y + 6, Math.max(0, w - 10), h - 10);
      for (let gy = y + 18; gy < y + h - 7; gy += 14) {
        line(ctx, x + 6, gy, x + w - 6, gy, "rgba(111,122,112,.21)", 1);
      }
      lock(ctx, x + w / 2, y + h / 2 - 4, accent);
      circle(ctx, x + w / 2, y + 11, 3, C.yellow);
    }
    ctx.restore();
    const timer = Number(data.timer) || 0;
    if (open && gate.pulse && timer > 0) {
      pill(ctx, timer.toFixed(1) + "s", x + w / 2, y - 22, C.paleTeal, C.teal);
    } else if (open) {
      pill(ctx, "OPEN", x + w / 2, y - 22, C.paleTeal, C.teal);
    } else if (keyLocked) {
      pill(ctx, "KEY", x + w / 2, y - 22, C.paper, C.brass);
    }
  }

  function drawExit(ctx, exit, complete, t) {
    if (!exit) return;
    const x = exit.x, y = exit.y, w = exit.w, h = exit.h;
    ctx.save();
    ctx.fillStyle = "rgba(51,125,112,.07)";
    ctx.fillRect(x - 9, y - 9, w + 18, h + 14);
    box(ctx, x, y + 7, w, h - 7, C.paleTeal, C.teal, 5, 2);
    box(ctx, x + 3, y, w * 0.48, 12, C.mint, C.teal, 3, 2);
    box(ctx, x + 7, y + 17, w - 14, h - 24, "#c2ddc0", null, 3);
    const cx = x + w / 2, cy = y + h * 0.57;
    line(ctx, cx - 11, cy, cx + 10, cy, C.teal, 3);
    line(ctx, cx + 3, cy - 7, cx + 10, cy, C.teal, 3);
    line(ctx, cx + 3, cy + 7, cx + 10, cy, C.teal, 3);
    pill(ctx, complete ? "CLEAR" : "EXIT", cx, y - 20, C.paper, C.teal);
    ctx.restore();
  }

  function drawPickup(ctx, item, t) {
    const kind = String(item.file || "").replace(/^\./, "").toLowerCase();
    const colors = { zip: C.brass, exe: C.coral, lnk: C.teal, key: "#aa8134", dll: "#8c7997" };
    const color = colors[kind] || C.teal;
    const x = item.x - 19, y = item.y - 23 + Math.sin(t * 2.4 + item.x * 0.018) * 2;
    box(ctx, x + 3, y + 4, 38, 44, "rgba(44,57,56,.1)", null, 3);
    ctx.beginPath();
    ctx.moveTo(x + 3, y); ctx.lineTo(x + 27, y); ctx.lineTo(x + 38, y + 11);
    ctx.lineTo(x + 38, y + 42); ctx.quadraticCurveTo(x + 38, y + 45, x + 35, y + 45);
    ctx.lineTo(x + 3, y + 45); ctx.quadraticCurveTo(x, y + 45, x, y + 42);
    ctx.lineTo(x, y + 3); ctx.quadraticCurveTo(x, y, x + 3, y);
    ctx.closePath(); ctx.fillStyle = C.white; ctx.fill();
    ctx.strokeStyle = color; ctx.lineWidth = 1.75; ctx.stroke();
    ctx.beginPath(); ctx.moveTo(x + 27, y + 1); ctx.lineTo(x + 27, y + 11);
    ctx.lineTo(x + 37, y + 11); ctx.stroke();
    box(ctx, x + 3, y + 21, 32, 21, color, null, 2);
    text(ctx, kind.toUpperCase() || "FILE", x + 19, y + 31, 18, C.white, "center", 650);
    if (kind === "key") {
      circle(ctx, x + 11, y + 11, 3, null, color, 1.8);
      line(ctx, x + 14, y + 11, x + 22, y + 11, color, 2);
      line(ctx, x + 20, y + 11, x + 20, y + 15, color, 2);
    } else {
      line(ctx, x + 7, y + 10, x + 18, y + 10, color, 2);
      line(ctx, x + 7, y + 15, x + 23, y + 15, color, 1.5);
    }
  }

  function drawMarker(ctx, marker, t) {
    if (!marker) return;
    const x = marker.x, y = marker.feet;
    ctx.save();
    ctx.setLineDash([5, 4]);
    box(ctx, x - 24, y - 48, 48, 48, "rgba(244,202,85,.09)", C.brass, 5, 2);
    ctx.setLineDash([]);
    line(ctx, x - 31, y, x + 31, y, C.brass, 2);
    line(ctx, x, y - 29, x, y - 13, C.brass, 2);
    line(ctx, x - 8, y - 21, x + 8, y - 21, C.brass, 2);
    pill(ctx, "LNK", x, y - 65, C.paper, C.brass);
    ctx.restore();
  }

  function drawAvatar(ctx, p, isClone, state, t) {
    if (!p || !(p.w > 0 && p.h > 0)) return;
    const x = p.x, y = p.y, w = p.w, h = p.h;
    const titleHeight = Math.min(12, Math.max(8, h * 0.25));
    const dash = !isClone && p.dashTime > 0;
    ctx.save();
    if (dash) {
      const direction = p.facing || 1;
      for (let i = 3; i >= 1; i--) {
        ctx.globalAlpha = 0.06 + (3 - i) * 0.045;
        box(ctx, x - direction * i * 15, y + 2, w, h - 4, C.yellow, null, 4);
      }
      ctx.globalAlpha = 1;
    }
    if (isClone) {
      ctx.setLineDash([6, 4]);
      box(ctx, x, y, w, h, "rgba(158,201,171,.24)", C.teal, 4, 2);
      ctx.setLineDash([]);
      ctx.fillStyle = "rgba(51,125,112,.13)"; ctx.fillRect(x + 2, y + 2, w - 4, titleHeight);
      line(ctx, x + 3, y + titleHeight, x + w - 3, y + titleHeight, "rgba(51,125,112,.4)", 1);
    } else {
      box(ctx, x + 2, y + 3, w, h, "rgba(44,57,56,.16)", null, 4);
      box(ctx, x, y, w, h, p.compressed ? C.yellowLight : C.yellow, C.ink, 4, 2);
      ctx.save(); rounded(ctx, x + 1, y + 1, w - 2, h - 2, 3); ctx.clip();
      ctx.fillStyle = "#e4b543"; ctx.fillRect(x, y, w, titleHeight);
      ctx.restore();
      line(ctx, x + 1, y + titleHeight, x + w - 1, y + titleHeight, C.brass, 1);
      if (w >= 36) {
        for (let i = 0; i < 3; i++) {
          const bx = x + w - 7 - i * 7;
          box(ctx, bx - 2, y + 4, 4, 4, "rgba(44,57,56,.48)", null, 0);
        }
      } else {
        line(ctx, x + w - 8, y + 4, x + w - 4, y + 4, C.ink, 1.5);
      }
    }
    const faceY = y + titleHeight + (h - titleHeight) * 0.4;
    const eyeGap = Math.min(19, Math.max(9, w * 0.23));
    const eyeX = x + w / 2 + (isClone ? 0 : (p.facing || 1) * Math.min(2, w / 20));
    const eyeHeight = Math.min(8, Math.max(4, h * 0.13));
    const eyeColor = isClone ? C.teal : C.ink;
    box(ctx, eyeX - eyeGap / 2 - 1.5, faceY - eyeHeight / 2, 3, eyeHeight, eyeColor, null, 1.5);
    box(ctx, eyeX + eyeGap / 2 - 1.5, faceY - eyeHeight / 2, 3, eyeHeight, eyeColor, null, 1.5);
    if (h >= 40) {
      ctx.beginPath(); ctx.arc(eyeX, faceY + 6, 3.5, 0.15, Math.PI - 0.15);
      ctx.strokeStyle = eyeColor; ctx.lineWidth = 1.5; ctx.stroke();
      if (!isClone) {
        const n = Math.min(3, (state.inventory || []).length);
        for (let i = 0; i < n; i++) {
          box(ctx, x + w / 2 - n * 4 + i * 8 + 1, y + h - 8, 5, 2, C.brass, null, 1);
        }
      }
    }
    ctx.restore();
  }

  function drawCore(ctx, core, state, t) {
    if (!core) return;
    const x = core.x, y = core.y, w = core.w, h = core.h;
    const open = !!state.coreOpen;
    const cx = x + w / 2, cy = y + h / 2;
    const accent = open ? C.coral : C.teal;
    box(ctx, x - 8, y - 8, w + 16, h + 16, open ? "#f6e2ce" : C.paleTeal, null, 10);
    box(ctx, x + 2, y + 4, w, h, "rgba(44,57,56,.13)", null, 6);
    box(ctx, x, y, w, h, C.white, C.ink, 6, 2);
    box(ctx, x + 8, y + 8, w - 16, h - 16, open ? "#f4c694" : "#c4d6c1", accent, 4, 1.5);
    const radius = Math.max(8, Math.min(w, h) * 0.22);
    circle(ctx, cx, cy, radius + 5, null, accent, 1.5);
    circle(ctx, cx, cy, radius, open ? C.coral : C.teal);
    line(ctx, cx, cy - radius * 0.6, cx, cy + radius * 0.35, C.white, 3);
    circle(ctx, cx, cy + radius * 0.65, 1.7, C.white);
    if (!open) {
      ctx.save(); ctx.setLineDash([5, 5]);
      box(ctx, x - 3, y - 3, w + 6, h + 6, "rgba(246,244,233,.24)", C.teal, 7, 2);
      ctx.restore();
    }
    pill(ctx, open ? "DASH!" : "CORE", cx, y - 28, C.paper, accent);
    if (typeof state.coreHits === "number") {
      for (let i = 0; i < 3; i++) circle(ctx, cx + (i - 1) * 13, y + h + 18, 3.5,
        i < state.coreHits ? C.coral : "#d9dace");
    }
  }

  function drawLabels(ctx, labels) {
    (labels || []).forEach(function (label) {
      if (!label.text) return;
      const lines = String(label.text).split("\n");
      lines.forEach(function (value, index) {
        ctx.font = `500 18px ${font}`;
        const width = ctx.measureText(value).width;
        const x = label.align === "center" ? label.x - width / 2 : label.x;
        box(ctx, x - 5, label.y + index * 25 - 12, width + 10, 24, "rgba(246,244,233,.9)", null, 3);
        text(ctx, value, label.x, label.y + index * 25, 18, label.color || C.muted, label.align || "left", 500);
      });
    });
  }

  function drawFlash(ctx, flash) {
    if (!flash || flash.ttl <= 0) return;
    ctx.save();
    ctx.globalAlpha = Math.min(1, Math.max(0.25, flash.ttl * 2));
    if (flash.w > 0 && flash.h > 0) {
      ctx.setLineDash([5, 4]);
      box(ctx, flash.x, flash.y, flash.w, flash.h, "rgba(185,87,69,.09)", C.red, 4, 2);
      ctx.setLineDash([]);
    }
    if (flash.text) {
      ctx.font = `600 18px ${font}`;
      const labelWidth = ctx.measureText(flash.text).width + 20;
      const x = Math.max(labelWidth / 2 + 8, Math.min(W - labelWidth / 2 - 8, flash.x + (flash.w || 0) / 2));
      pill(ctx, flash.text, x, Math.max(20, flash.y - 20), "#f7e3d8", C.red);
    }
    ctx.restore();
  }

  function drawParticles(ctx, particles) {
    (particles || []).forEach(function (p) {
      if (p.ttl != null && p.ttl <= 0) return;
      ctx.save();
      ctx.globalAlpha = p.alpha == null ? Math.min(1, p.ttl == null ? 1 : p.ttl * 2) : p.alpha;
      ctx.fillStyle = p.color || C.yellow;
      const size = p.size || 4;
      ctx.translate(p.x, p.y); ctx.rotate(p.rotation || 0);
      ctx.fillRect(-size / 2, -size / 2, size, size);
      ctx.restore();
    });
  }

  function draw(ctx, state, now) {
    if (!ctx || !state) return;
    const level = state.level || {};
    const t = (Number(now) || 0) / 1000;
    ctx.save();
    ctx.setTransform(1, 0, 0, 1, 0, 0);
    ctx.globalAlpha = 1;
    ctx.setLineDash([]);
    drawBackground(ctx);
    drawConnections(ctx, state);
    drawExit(ctx, level.exit, !!state.complete, t);
    (level.platforms || []).forEach(function (p) { drawPlatform(ctx, p); });
    (level.walls || []).forEach(function (wall) { drawWall(ctx, wall, state); });
    (level.gates || []).forEach(function (gate) { drawGate(ctx, gate, state, t); });
    drawCore(ctx, level.core, state, t);
    (level.buttons || []).forEach(function (b) { drawButton(ctx, b, state); });
    drawMarker(ctx, state.marker, t);
    (state.pickups || []).forEach(function (item) { drawPickup(ctx, item, t); });
    drawLabels(ctx, level.labels);
    drawAvatar(ctx, state.clone, true, state, t);
    drawAvatar(ctx, state.player, false, state, t);
    drawParticles(ctx, state.particles);
    drawFlash(ctx, state.flash);
    ctx.restore();
  }

  window.NFRender = Object.freeze({ draw: draw });
})();
