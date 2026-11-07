(function (root) {
  'use strict';

  const W = 1152, H = 528, EPS = 0.05;
  const copy = value => JSON.parse(JSON.stringify(value));
  const overlaps = (a, b) => a.x < b.x + b.w - EPS && a.x + a.w > b.x + EPS && a.y < b.y + b.h - EPS && a.y + a.h > b.y + EPS;
  const distanceTo = (p, x, y) => Math.hypot(Math.max(p.x - x, 0, x - p.x - p.w), Math.max(p.y - y, 0, y - p.y - p.h));
  const weight = body => body.w >= 96 ? 2 : body.w >= 48 ? 1 : 0.5;
  const capacity = body => body.w < 48 ? 3 : 2;
  const FILES = {
    zip: {name: '.zip', label: '압축 파일', description: '1 · 몸을 절반으로. 1×1이면 슬롯 3칸.', color: 'zip'},
    exe: {name: '.exe', label: '실행 파일', description: '2 · 바라보는 쪽으로 대시. 줄무늬 벽 파괴.', color: 'exe'},
    lnk: {name: '.lnk', label: '바로가기', description: '3 · 위치 저장 / 다시 눌러 돌아오기.', color: 'lnk'},
    key: {name: '.key', label: '열쇠 파일', description: '잠금문에 다가가면 사용. 사용 후 슬롯 반환.', color: 'key'}
  };

  class Engine {
    constructor(levels, index = 0) {
      this.levels = levels;
      this.history = [];
      this.load(index);
    }

    load(index) {
      this.index = Math.max(0, Math.min(this.levels.length - 1, index));
      const level = this.levels[this.index];
      const size = level.startingSize || 48;
      this.history = [];
      this.state = {
        level, player: {x: level.start.x - size / 2, y: level.start.feet - size, w: size, h: size, baseSize: size, compressed: false, vx: 0, vy: 0, facing: 1, grounded: true, coyote: 0.1, dashTime: 0, dashCooldown: 0, airDashUsed: false},
        inventory: [...(level.inventory || [])], pickups: copy(level.pickups || []),
        clone: null, marker: null, broken: [], buttonStates: {}, gateStates: {},
        coreOpen: false, complete: false, flash: null, particles: [],
        elapsed: 0, message: level.objective, messageTone: 'info', revision: 0
      };
      for (const gate of level.gates || []) this.state.gateStates[gate.id] = {open: false, unlocked: !gate.key, timer: 0, latched: false, triggered: false};
      this.updateMechanisms(0);
      return this.state;
    }

    tell(text, tone = 'info') {
      this.state.message = text;
      this.state.messageTone = tone;
      this.state.revision++;
    }

    save() {
      this.history.push(copy(this.state));
      if (this.history.length > 80) this.history.shift();
    }

    undo() {
      if (!this.history.length) return this.tell('아직 되돌릴 퍼즐 행동이 없어요. R로 방을 처음부터 시작할 수 있어요.');
      this.state = this.history.pop();
      this.state.level = this.levels[this.index];
      this.state.flash = null;
      this.tell('직전 퍼즐 행동과 그때의 위치를 복구했어요.');
    }

    solids() {
      const s = this.state;
      const result = [...(s.level.platforms || [])];
      for (const wall of s.level.walls || []) if (!s.broken.includes(wall.id)) result.push(wall);
      for (const gate of s.level.gates || []) if (!s.gateStates[gate.id].open) result.push(gate);
      // The core is a hologram: its shield blocks damage, not passage.
      return result;
    }

    fits(rect) {
      return rect.x >= 0 && rect.x + rect.w <= W && rect.y >= 0 && !this.solids().some(solid => overlaps(rect, solid));
    }

    resized(baseSize, compressed) {
      const p = this.state.player;
      const size = baseSize * (compressed ? 0.5 : 1);
      return {x: p.x + p.w / 2 - size / 2, y: p.y + p.h - size, w: size, h: size};
    }

    rejectSize(rect, text) {
      this.state.flash = {...rect, ttl: 1.5, text};
      this.tell(text, 'warning');
    }

    changeSize(baseSize, compressed) {
      const s = this.state, p = s.player;
      if (p.baseSize === baseSize && p.compressed === compressed) return this.tell(compressed ? '이미 이 크기로 압축되어 있어요.' : baseSize === 96 ? '이미 큰 창이에요. Q로 기본 크기로 돌아갈 수 있어요.' : '기본 창은 2×2까지 줄어들어요. 더 작아지려면 .zip이 필요해요.');
      const next = this.resized(baseSize, compressed);
      if (s.inventory.length > capacity(next)) return this.rejectSize(next, '이 크기는 슬롯 2칸이에요. 오른쪽에서 파일 하나를 먼저 내려놓으세요.');
      if (!this.fits(next)) return this.rejectSize(next, '몸이 들어갈 공간이 부족해요. 열린 곳에서 크기를 바꿔 보세요.');
      this.save();
      Object.assign(p, next, {baseSize, compressed, dashTime: 0});
      this.tell(`${next.w / 24}×${next.h / 24} · 슬롯 ${capacity(p)}칸${weight(p) === 2 ? ' · 무거운 버튼을 누를 수 있어요.' : compressed ? ' · 압축 중이에요.' : ' · 기본 크기예요.'}`);
    }

    drop(file) {
      const s = this.state, p = s.player, index = s.inventory.indexOf(file);
      if (index < 0) return;
      let next = null;
      if (file === 'zip' && p.compressed) {
        next = this.resized(p.baseSize, false);
        if (!this.fits(next)) return this.rejectSize(next, '.zip을 내려놓으면 압축이 풀려요. 먼저 넓은 곳으로 나오세요.');
        if (s.inventory.length - 1 > capacity(next)) return this.tell('압축 해제 후 담을 공간이 부족해요.', 'warning');
      }
      this.save();
      s.inventory.splice(index, 1);
      if (next) Object.assign(p, next, {compressed: false, dashTime: 0});
      if (file === 'lnk') s.marker = null;
      s.pickups.push({id: `drop-${file}-${s.elapsed}-${s.revision}`, file, x: Math.max(20, Math.min(W - 20, p.x + p.w / 2)), y: p.y + p.h - 16});
      this.tell(`${FILES[file].name}을 내려놓았어요. 가까이에서 F를 누르면 다시 주울 수 있어요.`);
    }

    nearby() {
      return this.state.pickups.filter(item => distanceTo(this.state.player, item.x, item.y) <= 44);
    }

    pickup(id) {
      const s = this.state;
      const item = id ? this.nearby().find(i => i.id === id) : this.nearby()[0];
      if (!item) return this.tell('주울 파일에 가까이 다가가세요.');
      if (s.inventory.length >= capacity(s.player)) return this.tell('슬롯이 가득 찼어요. 파일을 내려놓거나 1×1로 압축해 보세요.', 'warning');
      this.save();
      s.inventory.push(item.file);
      s.pickups = s.pickups.filter(i => i.id !== item.id);
      this.tell(`${FILES[item.file].name}을 담았어요. 현재 ${s.inventory.length}/${capacity(s.player)}칸.`);
    }

    act(action, value) {
      const s = this.state, p = s.player;
      if (action === 'reset') { this.load(this.index); this.tell('방의 시작 상태로 돌아왔어요. 다른 방법을 시험해 보세요.'); return; }
      if (action === 'undo') return this.undo();
      if (s.complete) return;
      if (action === 'grow') return this.changeSize(96, p.compressed);
      if (action === 'shrink') return this.changeSize(48, p.compressed);
      if (action === 'zip') {
        if (!s.inventory.includes('zip')) return this.tell('.zip 파일을 담아야 압축할 수 있어요.');
        return this.changeSize(p.baseSize, !p.compressed);
      }
      if (action === 'drop') return this.drop(value);
      if (action === 'interact') return this.pickup(value);
      if (action === 'jump') {
        if (p.grounded || p.coyote > 0) {
          p.vy = -510; p.grounded = false; p.coyote = 0;
        }
        return;
      }
      if (action === 'dash') {
        if (!s.inventory.includes('exe')) return this.tell('.exe 파일을 담아야 대시할 수 있어요.');
        if (p.dashCooldown > 0.01) return this.tell('대시 충전 중이에요. 잠깐 기다려 주세요.');
        if (!p.grounded && p.airDashUsed) return this.tell('공중 대시는 한 번이에요. 바닥에 닿으면 다시 쓸 수 있어요.');
        this.save(); p.dashTime = 0.18; p.dashCooldown = 1; p.airDashUsed = true; p.vy = 0;
        this.tell('대시! 줄무늬 벽에 부딪히면 벽을 부술 수 있어요.');
        return;
      }
      if (action === 'clone') {
        if (!p.grounded) return this.tell('복사본은 발을 디딘 상태에서 만들 수 있어요.');
        this.save();
        s.clone = {x: p.x, y: p.y, w: p.w, h: p.h};
        this.tell(`현재 몸을 복사했어요. ${weight(p) === 2 ? '무거운 버튼을 누를 수 있고, ' : ''}위에 올라설 수도 있어요. 이전 복사본은 교체돼요.`);
        return;
      }
      if (action === 'swap') {
        if (!s.clone) return this.tell('C로 복사본을 먼저 만들어 주세요.');
        const c = s.clone;
        const toPlayer = {x: c.x + c.w / 2 - p.w / 2, y: c.y + c.h - p.h, w: p.w, h: p.h};
        const toClone = {x: p.x + p.w / 2 - c.w / 2, y: p.y + p.h - c.h, w: c.w, h: c.h};
        if (!this.fits(toPlayer) || !this.fits(toClone)) return this.tell('바뀔 위치에 몸이 들어갈 공간이 부족해요.', 'warning');
        this.save(); Object.assign(p, toPlayer, {vx: 0, vy: 0, dashTime: 0}); s.clone = toClone;
        this.tell('복사본과 자리를 바꿨어요. 크기와 담은 파일은 그대로예요.');
        this.updateMechanisms(0);
        return;
      }
      if (action === 'lnk') {
        if (!s.inventory.includes('lnk')) return this.tell('.lnk 파일을 담아야 바로가기를 쓸 수 있어요.');
        if (!s.marker) {
          this.save(); s.marker = {x: p.x + p.w / 2, feet: p.y + p.h};
          this.tell('돌아올 위치를 저장했어요. 3을 다시 누르면 복사본을 그대로 두고 돌아와요.');
        } else {
          const next = {x: s.marker.x - p.w / 2, y: s.marker.feet - p.h, w: p.w, h: p.h};
          if (!this.fits(next)) return this.rejectSize(next, '저장한 위치에 지금 몸이 들어가지 않아요. 크기를 줄여 보세요.');
          this.save(); Object.assign(p, next, {vx: 0, vy: 0, dashTime: 0}); s.marker = null;
          this.tell('저장한 위치로 돌아왔어요. 복사본은 원래 자리에 남아 있어요.');
          this.updateMechanisms(0);
        }
      }
    }

    updateMechanisms(dt) {
      const s = this.state, p = s.player;
      for (const button of s.level.buttons || []) {
        s.buttonStates[button.id] = [p, s.clone].filter(Boolean).some(body => weight(body) >= (button.weight || 1) && Math.abs(body.y + body.h - button.y) < 5 && body.x + body.w > button.x + 8 && body.x < button.x + button.w - 8);
      }
      for (const gate of s.level.gates || []) {
        const gs = s.gateStates[gate.id];
        const gateDistance = Math.hypot(Math.max(gate.x - p.x - p.w, p.x - gate.x - gate.w, 0), Math.max(gate.y - p.y - p.h, p.y - gate.y - gate.h, 0));
        if (gate.key && !gs.unlocked && s.inventory.includes('key') && gateDistance <= 44) {
          this.save(); gs.unlocked = true; s.inventory.splice(s.inventory.indexOf('key'), 1);
          this.tell('잠금을 해제했어요. .key를 사용해서 슬롯 한 칸이 비었어요.');
        }
        const pressed = (gate.buttons || []).every(id => s.buttonStates[id]);
        if (gate.latch && pressed) gs.latched = true;
        gs.timer = Math.max(0, gs.timer - dt);
        if (gate.pulse && pressed && !gs.triggered) gs.timer = gate.pulse;
        gs.triggered = pressed;
        const desired = gs.unlocked && (gate.pulse ? gs.timer > 0 : gate.latch ? gs.latched : pressed);
        gs.open = desired || (gs.open && overlaps(p, gate));
      }
      if (s.level.core && !s.coreOpen && s.level.core.buttons.every(id => s.buttonStates[id])) {
        s.coreOpen = true;
        this.tell('보호막이 해제됐어요! 버튼에서 내려와도 열린 상태가 유지돼요. 코어에 대시하세요.', 'success');
      }
    }

    finish() {
      if (this.state.complete) return;
      this.state.complete = true;
      this.state.player.vx = 0;
      this.tell(this.state.level.core ? '포맷을 중단했어요. 새 폴더가 복구됐어요!' : '경로 복구 완료! 다음 방에서 새 조합을 시험해 보세요.', 'success');
    }

    step(dt, input = {}) {
      dt = Math.min(Math.max(dt, 0), 0.1);
      if (this.state.complete) return;
      const count = Math.max(1, Math.ceil(dt / (1 / 120)));
      for (let n = 0; n < count; n++) this.substep(dt / count, input);
    }

    substep(dt, input) {
      const s = this.state, p = s.player;
      if (s.complete) return;
      s.elapsed += dt;
      if (s.flash && (s.flash.ttl -= dt) <= 0) s.flash = null;
      p.dashCooldown = Math.max(0, p.dashCooldown - dt);
      const wasDashing = p.dashTime > 0;
      p.dashTime = Math.max(0, p.dashTime - dt);
      const direction = (input.right ? 1 : 0) - (input.left ? 1 : 0);
      if (direction && !wasDashing) p.facing = direction;
      p.vx = wasDashing ? p.facing * 600 : direction * (p.w >= 96 ? 140 : 190);
      if (!wasDashing) p.vy = Math.min(850, p.vy + 1500 * dt);
      else p.vy = 0;
      const dx = p.vx * dt;
      p.x += dx;
      for (const solid of this.solids()) {
        if (!overlaps(p, solid)) continue;
        if (solid.breakable && wasDashing) {
          s.broken.push(solid.id); this.tell('실행 완료. 줄무늬 벽을 부쉈어요.', 'success'); continue;
        }
        if (dx > 0) p.x = solid.x - p.w;
        else if (dx < 0) p.x = solid.x + solid.w;
      }
      p.x = Math.max(0, Math.min(W - p.w, p.x));
      const oldBottom = p.y + p.h;
      const dy = p.vy * dt;
      p.y += dy;
      p.grounded = false;
      for (const solid of this.solids()) {
        if (!overlaps(p, solid)) continue;
        if (solid.breakable && wasDashing) { s.broken.push(solid.id); continue; }
        if (dy > 0) { p.y = solid.y - p.h; p.vy = 0; p.grounded = true; }
        else if (dy < 0) { p.y = solid.y + solid.h; p.vy = 0; }
      }
      const c = s.clone;
      if (c && p.vy >= 0 && oldBottom <= c.y + 1 && p.y + p.h >= c.y && p.x + p.w > c.x + EPS && p.x < c.x + c.w - EPS) {
        p.y = c.y - p.h; p.vy = 0; p.grounded = true;
      }
      if (!p.grounded && p.vy >= 0) {
        p.grounded = this.solids().some(solid => Math.abs(p.y + p.h - solid.y) < 0.15 && p.x + p.w > solid.x + EPS && p.x < solid.x + solid.w - EPS);
      }
      if (p.grounded) { p.coyote = 0.09; p.airDashUsed = false; }
      else p.coyote = Math.max(0, p.coyote - dt);
      this.updateMechanisms(dt);
      if (s.level.core && s.coreOpen && wasDashing && overlaps(p, s.level.core)) this.finish();
      if (!s.level.core && s.level.exit && overlaps(p, s.level.exit)) this.finish();
      if (p.y > H + 100) { this.load(this.index); this.tell('방 입구로 돌아왔어요. 파일과 장치는 모두 복구됐어요.'); }
    }
  }

  const api = {Engine, FILES, capacity, weight, overlaps};
  if (typeof module !== 'undefined' && module.exports) module.exports = api;
  root.NFGame = api;

  if (typeof document === 'undefined') return;
  const boot = () => {
    const $ = id => document.getElementById(id);
    const canvas = $('game-canvas');
    if (!canvas || !root.NF_LEVELS || !root.NFRender) return;
    const ctx = canvas.getContext('2d');
    const touchControls = document.querySelector('.touch-controls');
    if (touchControls) document.querySelector('.message-strip').after(touchControls);
    const game = new Engine(root.NF_LEVELS);
    root.newFolderGame = game;
    const input = {left: false, right: false};
    let hintIndex = -1, lastLevel = -1, lastSignature = '', lastComplete = false, lastTime = performance.now();
    let completed = [];
    try { completed = JSON.parse(localStorage.getItem('new-folder-completed') || '[]'); } catch (_) {}
    if (!Array.isArray(completed)) completed = [];
    const controls = {
      resize: [['Q', '기본 크기'], ['E', '큰 창']], zip: [['1', '압축 / 해제']],
      clone: [['C', '몸 복사'], ['V', '위치 교환']], dash: [['2', '대시']], pickup: [['F', '파일 줍기']],
      lnk: [['3', '위치 저장 / 복귀']]
    };
    const actionGroup = {grow: 'resize', shrink: 'resize', zip: 'zip', clone: 'clone', swap: 'clone', dash: 'dash', interact: 'pickup', lnk: 'lnk'};
    const focusGame = () => canvas.focus({preventScroll: true});
    const act = (action, value) => { game.act(action, value); renderUI(); };
    const hint = () => {
      hintIndex = Math.min(hintIndex + 1, game.state.level.hints.length - 1);
      $('hint-panel').hidden = false;
      $('hint-text').textContent = game.state.level.hints[hintIndex];
      $('next-hint-button').textContent = hintIndex >= game.state.level.hints.length - 1 ? '마지막 힌트' : '조금 더 알려줘';
      $('next-hint-button').disabled = hintIndex >= game.state.level.hints.length - 1;
    };
    $('level-select').innerHTML = root.NF_LEVELS.map((l, i) => `<option value="${i}">${String(i + 1).padStart(2, '0')} · ${l.title}</option>`).join('');
    $('level-select').addEventListener('change', e => { game.load(Number(e.target.value)); renderUI(); focusGame(); });
    $('reset-button').addEventListener('click', () => { act('reset'); focusGame(); });
    $('undo-button').addEventListener('click', () => { act('undo'); focusGame(); });
    $('hint-button').addEventListener('click', hint);
    $('next-hint-button').addEventListener('click', hint);
    $('next-button').addEventListener('click', () => { game.load((game.index + 1) % root.NF_LEVELS.length); renderUI(); focusGame(); });
    $('replay-button').addEventListener('click', () => { act('reset'); focusGame(); });
    $('inventory').addEventListener('click', e => {
      const btn = e.target.closest('[data-drop]');
      if (btn) { act('drop', btn.dataset.drop); focusGame(); }
    });
    $('nearby-list').addEventListener('click', e => {
      const btn = e.target.closest('[data-pickup]');
      if (btn) { act('interact', btn.dataset.pickup); focusGame(); }
    });
    document.querySelectorAll('[data-action]').forEach(button => button.addEventListener('click', () => { act(button.dataset.action); focusGame(); }));
    document.querySelectorAll('[data-hold]').forEach(button => {
      button.addEventListener('pointerdown', event => { event.preventDefault(); button.setPointerCapture(event.pointerId); input[button.dataset.hold] = true; });
      const release = () => { input[button.dataset.hold] = false; };
      button.addEventListener('pointerup', release); button.addEventListener('pointercancel', release); button.addEventListener('lostpointercapture', release);
    });
    canvas.addEventListener('pointerdown', focusGame);
    const keyActions = {Space: 'jump', ArrowUp: 'jump', KeyW: 'jump', KeyQ: 'shrink', KeyE: 'grow', Digit1: 'zip', Digit2: 'dash', Digit3: 'lnk', KeyC: 'clone', KeyV: 'swap', KeyF: 'interact', KeyZ: 'undo', KeyR: 'reset'};
    document.addEventListener('keydown', e => {
      if (/^(INPUT|SELECT|TEXTAREA)$/.test(e.target.tagName) || e.target.isContentEditable) return;
      if (game.state.complete && e.code === 'Tab') {
        e.preventDefault();
        (document.activeElement === $('next-button') ? $('replay-button') : $('next-button')).focus();
        return;
      }
      if (e.code === 'F1') { e.preventDefault(); if (!e.repeat) hint(); return; }
      if (e.code === 'ArrowLeft' || e.code === 'KeyA') { e.preventDefault(); input.left = true; }
      else if (e.code === 'ArrowRight' || e.code === 'KeyD') { e.preventDefault(); input.right = true; }
      else if (keyActions[e.code]) { e.preventDefault(); if (!e.repeat) act(keyActions[e.code]); }
    });
    document.addEventListener('keyup', e => {
      if (e.code === 'ArrowLeft' || e.code === 'KeyA') input.left = false;
      if (e.code === 'ArrowRight' || e.code === 'KeyD') input.right = false;
    });
    window.addEventListener('blur', () => { input.left = false; input.right = false; });
    document.addEventListener('visibilitychange', () => { input.left = false; input.right = false; lastTime = performance.now(); });

    function renderUI() {
      const s = game.state, p = s.player, level = s.level;
      if (lastLevel !== game.index) {
        lastLevel = game.index; hintIndex = -1; lastSignature = ''; lastComplete = false;
        input.left = input.right = false;
        $('hint-panel').hidden = true;
        $('next-hint-button').disabled = false;
        $('room-title').textContent = `${String(game.index + 1).padStart(2, '0')} / ${level.title}`;
        $('room-objective').textContent = level.objective;
        $('lesson').textContent = level.lesson;
        $('level-select').value = game.index;
        const pairs = [['← → / A D', '이동'], ['Space', '점프'], ...(level.controls || []).flatMap(key => controls[key] || [])];
        $('controls').innerHTML = pairs.map(([key, label]) => `<span class="control-item"><kbd>${key}</kbd><span>${label}</span></span>`).join('');
        document.querySelectorAll('[data-action]').forEach(button => {
          button.hidden = !!actionGroup[button.dataset.action] && !(level.controls || []).includes(actionGroup[button.dataset.action]);
        });
      }
      const nearby = game.nearby();
      const signature = [game.index, s.revision, s.inventory.join(','), nearby.map(i => i.id).join(','), p.w, s.clone ? `${s.clone.w}:${s.clone.x}` : '', s.marker ? 'marked' : '', s.complete, game.history.length].join('|');
      if (signature === lastSignature) return;
      lastSignature = signature;
      $('size-status').textContent = `몸 ${p.w / 24}×${p.h / 24}${p.compressed ? ' · 압축 중' : ''}`;
      $('slot-status').textContent = `파일 ${s.inventory.length} / ${capacity(p)}`;
      $('clone-status').textContent = s.clone ? `복사본 ${s.clone.w / 24}×${s.clone.h / 24} · 1개` : '복사본 없음';
      $('capacity-text').textContent = `${s.inventory.length} / ${capacity(p)}칸`;
      $('message').textContent = s.message;
      $('message').dataset.tone = s.messageTone;
      $('undo-button').disabled = game.history.length === 0;
      $('inventory').innerHTML = s.inventory.map(file => {
        const f = FILES[file];
        return `<article class="file-card"><span class="file-icon ${f.color}" aria-hidden="true">${file.toUpperCase()}</span><div class="file-copy"><strong class="file-name">${f.name}</strong><span class="file-description">${f.description}</span></div><button class="file-drop" data-drop="${file}" aria-label="${f.name} 내려놓기" ${s.complete ? 'disabled' : ''}>내려놓기</button></article>`;
      }).join('') + Array.from({length: Math.max(0, capacity(p) - s.inventory.length)}, () => '<div class="empty-slot">빈 슬롯</div>').join('');
      $('nearby-list').innerHTML = nearby.length ? nearby.map(item => `<button class="pickup-button" data-pickup="${item.id}">${FILES[item.file].name} 줍기 <kbd>F</kbd></button>`).join('') : '<p class="nearby-empty">가까운 파일이 여기에 표시돼요.</p>';
      $('completion').hidden = !s.complete;
      if (s.complete && !lastComplete) {
        input.left = input.right = false;
        if (!completed.includes(game.index)) completed.push(game.index);
        try { localStorage.setItem('new-folder-completed', JSON.stringify(completed)); } catch (_) {}
        $('completion-title').textContent = game.index === root.NF_LEVELS.length - 1 ? '새 폴더, 복구 완료.' : '길을 만들었어요.';
        $('completion-text').textContent = level.lesson;
        $('next-button').textContent = game.index === root.NF_LEVELS.length - 1 ? '첫 방으로 돌아가기' : '다음 방으로 →';
        $('next-button').focus({preventScroll: true});
      }
      lastComplete = s.complete;
    }

    function frame(now) {
      const dt = Math.min((now - lastTime) / 1000, 0.05); lastTime = now;
      game.step(document.hidden ? 0 : dt, input);
      root.NFRender.draw(ctx, game.state, now);
      renderUI();
      requestAnimationFrame(frame);
    }
    renderUI(); requestAnimationFrame(frame);
  };
  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', boot);
  else boot();
})(typeof globalThis !== 'undefined' ? globalThis : this);
