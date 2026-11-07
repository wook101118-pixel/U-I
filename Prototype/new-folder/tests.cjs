'use strict';

// Exercises the shipped rooms through the same actions and 60 Hz movement as
// the browser. Route tests never assign a player position or modify a room.
const assert = require('node:assert/strict');
global.window = global;
require('./levels.js');
const { Engine, capacity, weight } = require('./game.js');
const levels = global.NF_LEVELS;
const DT = 1 / 60;
const centre = game => game.state.player.x + game.state.player.w / 2;
const feet = game => game.state.player.y + game.state.player.h;
const frame = (game, input = {}) => game.step(DT, input);
const wait = (game, count = 1, input = {}) => {
  for (let i = 0; i < count; i++) frame(game, input);
};
const act = (game, action, value) => {
  game.act(action, value);
  frame(game);
};
const diagnostic = game => JSON.stringify({room: game.index + 1, x: centre(game), feet: feet(game), size: game.state.player.w, inventory: game.state.inventory, message: game.state.message});

function walkTo(game, target, limit = 900) {
  let stuck = 0;
  for (let i = 0; i < limit; i++) {
    if (game.state.complete || Math.abs(centre(game) - target) <= 2) return;
    const before = centre(game);
    frame(game, {left: before > target, right: before < target});
    stuck = Math.abs(centre(game) - before) < 0.01 ? stuck + 1 : 0;
    if (stuck > 45) throw Error(`Blocked while walking to ${target}: ${diagnostic(game)}`);
  }
  throw Error(`Walking timed out at ${target}: ${diagnostic(game)}`);
}

function settle(game) {
  for (let i = 0; i < 120; i++) {
    frame(game);
    if (game.state.player.grounded) return;
  }
  throw Error(`Never landed: ${diagnostic(game)}`);
}

function jumpToward(game, target) {
  assert.ok(game.state.player.grounded, `Jump needs footing: ${diagnostic(game)}`);
  game.act('jump');
  for (let i = 0; i < 120; i++) {
    const delta = target - centre(game);
    frame(game, {left: delta < -2, right: delta > 2});
    if (i > 2 && game.state.player.grounded) return;
  }
  throw Error(`Jump never landed: ${diagnostic(game)}`);
}

function dash(game, direction) {
  frame(game, direction < 0 ? {left: true} : {right: true});
  game.act('dash');
  wait(game, 15);
}

function room3Key() {
  const game = new Engine(levels, 2);
  act(game, 'zip');
  walkTo(game, 386);
  dash(game, 1);
  assert.ok(game.state.broken.includes('tunnel-fragment'));
  walkTo(game, 558);
  act(game, 'interact');
  assert.deepEqual(game.state.inventory, ['zip', 'exe', 'key']);
  walkTo(game, 766);
  return game;
}

let passed = 0;
const failures = [];
function test(name, run) {
  try {
    run();
    passed++;
    console.log(`PASS ${name}`);
  } catch (error) {
    failures.push(name);
    console.error(`FAIL ${name}\n${error.stack}`);
  }
}

test('six room definitions have valid references and three hints', () => {
  assert.equal(levels.length, 6);
  for (const level of levels) {
    const ids = new Set(level.buttons.map(button => button.id));
    for (const gate of level.gates) for (const id of gate.buttons) assert.ok(ids.has(id));
    if (level.core) for (const id of level.core.buttons) assert.ok(ids.has(id));
    assert.equal(level.hints.length, 3);
    for (const object of [...level.platforms, ...level.walls, ...level.gates]) {
      assert.ok(object.x >= 0 && object.x + object.w <= 1152);
      assert.ok(object.y >= 0 && object.y + object.h <= 528);
    }
  }
});

test('body weight and capacity communicate the size tradeoff', () => {
  for (const [w, expectedCapacity, expectedWeight] of [[24, 3, 0.5], [48, 2, 1], [96, 2, 2]]) {
    assert.equal(capacity({w}), expectedCapacity);
    assert.equal(weight({w}), expectedWeight);
  }
});

test('room 1: save the heavy button, shrink, and complete the low corridor', () => {
  const game = new Engine(levels, 0);
  assert.equal(centre(game), levels[0].start.x);
  walkTo(game, 296);
  act(game, 'grow');
  assert.ok(game.state.gateStates['saved-door'].latched);
  act(game, 'shrink');
  walkTo(game, 490);
  assert.equal(game.state.buttonStates['size-save'], false);
  assert.ok(game.state.gateStates['saved-door'].open);
  walkTo(game, 1072);
  assert.ok(game.state.complete);
});

test('room 2: a large clone holds the button while the compressed body exits', () => {
  const game = new Engine(levels, 1);
  walkTo(game, 292);
  act(game, 'grow');
  act(game, 'clone');
  act(game, 'shrink');
  act(game, 'zip');
  assert.equal(game.state.clone.w, 96);
  assert.equal(game.state.player.w, 24);
  walkTo(game, 1072);
  assert.ok(game.state.complete);
  assert.ok(game.state.buttonStates['clone-hold']);
});

test('room 3 primary route: leave zip, preserve the heavy switch, use key and dash', () => {
  const game = room3Key();
  act(game, 'drop', 'zip');
  act(game, 'grow');
  act(game, 'clone');
  walkTo(game, 1000);
  assert.ok(game.state.gateStates['key-door'].unlocked);
  assert.ok(!game.state.inventory.includes('key'));
  dash(game, 1);
  assert.ok(game.state.broken.includes('exit-fragment'));
  assert.ok(game.state.complete);
});

test('room 3 alternative: leave exe temporarily, clone, recompress and retrieve exe', () => {
  const game = room3Key();
  act(game, 'drop', 'exe');
  act(game, 'zip');
  act(game, 'grow');
  act(game, 'clone');
  act(game, 'shrink');
  act(game, 'zip');
  act(game, 'interact');
  assert.deepEqual(game.state.inventory, ['zip', 'key', 'exe']);
  assert.equal(game.state.clone.w, 96);
  assert.equal(game.state.player.w, 24);
  walkTo(game, 1030);
  assert.ok(game.state.gateStates['key-door'].unlocked);
  dash(game, 1);
  assert.ok(game.state.complete);
});

test('room 4: lnk returns before the timed gate closes and preserves the clone', () => {
  const game = new Engine(levels, 3);
  act(game, 'lnk');
  const marker = {...game.state.marker};
  walkTo(game, 616);
  act(game, 'grow');
  act(game, 'clone');
  const clone = {...game.state.clone};
  act(game, 'shrink');
  walkTo(game, 1036);
  assert.ok(game.state.gateStates['timed-return-door'].timer > 0);
  act(game, 'lnk');
  assert.deepEqual(game.state.clone, clone);
  assert.equal(centre(game), marker.x);
  assert.equal(game.state.marker, null);
  walkTo(game, 84);
  assert.ok(game.state.complete);
});

test('room 5: walk and jump over the step, place a clone, then climb all three heights', () => {
  const game = new Engine(levels, 4);
  walkTo(game, 390);
  jumpToward(game, 478);
  assert.equal(feet(game), 408);
  walkTo(game, 570);
  settle(game);
  assert.equal(feet(game), 456);
  act(game, 'grow');
  act(game, 'clone');
  act(game, 'shrink');
  walkTo(game, 548);
  jumpToward(game, 478);
  assert.equal(feet(game), 408);
  jumpToward(game, 570);
  assert.equal(feet(game), 360);
  jumpToward(game, 700);
  assert.equal(feet(game), 312);
  walkTo(game, 1072);
  assert.ok(game.state.complete);
});

test('room 6: both heavy buttons latch the shield; one dash completes the game', () => {
  const game = new Engine(levels, 5);
  walkTo(game, 336);
  act(game, 'grow');
  act(game, 'clone');
  act(game, 'shrink');
  walkTo(game, 886);
  act(game, 'grow');
  assert.ok(game.state.coreOpen);
  walkTo(game, 676);
  assert.equal(game.state.buttonStates['core-right'], false);
  assert.ok(game.state.coreOpen);
  dash(game, -1);
  assert.ok(game.state.complete);
});

test('three held files reject growth without losing files or adding undo history', () => {
  const game = room3Key();
  const before = {inventory: [...game.state.inventory], width: game.state.player.w, baseSize: game.state.player.baseSize, history: game.history.length};
  act(game, 'grow');
  assert.equal(game.state.player.w, before.width);
  assert.equal(game.state.player.baseSize, before.baseSize);
  assert.deepEqual(game.state.inventory, before.inventory);
  assert.equal(game.history.length, before.history);
  assert.equal(game.state.messageTone, 'warning');
});

test('unsafe unzip and dropping zip under a low ceiling preserve the valid state', () => {
  const game = new Engine(levels, 1);
  act(game, 'zip');
  walkTo(game, 600);
  const historyLength = game.history.length;
  act(game, 'zip');
  assert.equal(game.state.player.w, 24);
  assert.equal(game.state.player.compressed, true);
  act(game, 'drop', 'zip');
  assert.deepEqual(game.state.inventory, ['zip']);
  assert.equal(game.state.pickups.length, 0);
  assert.equal(game.state.player.w, 24);
  assert.equal(game.history.length, historyLength);
});

test('copying again replaces the prior clone while retaining the new size', () => {
  const game = new Engine(levels, 1);
  act(game, 'clone');
  const first = {...game.state.clone};
  walkTo(game, 292);
  act(game, 'grow');
  act(game, 'clone');
  assert.notDeepEqual(game.state.clone, first);
  assert.equal(game.state.clone.w, 96);
  assert.equal(game.state.clone.x + 48, centre(game));
  assert.equal(Array.isArray(game.state.clone), false);
});

test('undo restores position, inventory, clone, destroyed walls and elapsed state before a dash', () => {
  const game = new Engine(levels, 2);
  act(game, 'zip');
  walkTo(game, 386);
  act(game, 'clone');
  const before = JSON.parse(JSON.stringify(game.state));
  game.act('dash');
  wait(game, 15);
  assert.ok(game.state.broken.includes('tunnel-fragment'));
  game.act('undo');
  for (const field of ['player', 'inventory', 'pickups', 'clone', 'marker', 'broken', 'buttonStates', 'gateStates', 'coreOpen', 'complete', 'elapsed']) {
    assert.deepEqual(game.state[field], before[field], `Undo did not restore ${field}`);
  }
});

test('undo of lnk restores the marker and pre-return position with clone unchanged', () => {
  const game = new Engine(levels, 3);
  act(game, 'lnk');
  walkTo(game, 616);
  act(game, 'grow');
  act(game, 'clone');
  act(game, 'shrink');
  walkTo(game, 1036);
  const before = JSON.parse(JSON.stringify(game.state));
  game.act('lnk');
  assert.equal(game.state.marker, null);
  game.act('undo');
  for (const field of ['player', 'marker', 'clone', 'inventory', 'gateStates', 'elapsed']) assert.deepEqual(game.state[field], before[field], field);
});

console.log(`\n${passed} passed, ${failures.length} failed.`);
if (failures.length) process.exitCode = 1;
