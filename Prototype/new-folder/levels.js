/* Room geometry is measured in pixels. All object x/y values are top-left,
   except start.x (the player's horizontal centre) and start.feet.
   The full floor is included in every room's platforms array. */
window.NF_LEVELS = [
  {
    id: 1,
    title: '몸이 되는 창',
    subtitle: '01 · 크기를 바꾸면 길도 달라진다',
    objective: '큰 몸으로 저장 버튼을 누른 뒤, 작은 통로를 지나 출구로 가세요.',
    lesson: 'E로 크게, Q로 기본 크기. 한 번 저장한 문은 버튼을 떠나도 열려 있어요.',
    start: { x: 88, feet: 456 },
    inventory: [],
    platforms: [
      { x: 0, y: 456, w: 1152, h: 72 },
      { x: 516, y: 248, w: 260, h: 160 }
    ],
    walls: [],
    buttons: [
      { id: 'size-save', x: 260, y: 456, w: 72, weight: 2 }
    ],
    gates: [
      { id: 'saved-door', x: 430, y: 248, w: 24, h: 208, buttons: ['size-save'], key: false, latch: true, pulse: 0 }
    ],
    pickups: [],
    exit: { x: 1048, y: 384, w: 48, h: 72 },
    labels: [
      { x: 224, y: 308, text: '큰 몸 · E' },
      { x: 249, y: 330, text: '한 번 누르면 저장' },
      { x: 536, y: 224, text: '기본 크기 · Q / 높이 48' },
      { x: 970, y: 354, text: '출구로 이동' }
    ],
    hints: [
      '버튼의 무게 표시와 문으로 이어지는 연결선을 살펴보세요.',
      '큰 몸은 버튼을 누를 수 있지만, 낮은 통로에는 들어가지 못해요. 이 문은 한 번 열면 그대로 유지돼요.',
      '버튼 위에서 E를 눌러 문을 연 뒤 Q로 기본 크기가 되세요. 열린 문과 낮은 통로를 지나 오른쪽 출구로 가면 돼요.'
    ],
    controls: ['move', 'jump', 'resize']
  },
  {
    id: 2,
    title: '남겨 둔 나',
    subtitle: '02 · 복사본은 만들어진 크기를 기억한다',
    objective: '큰 복사본으로 버튼을 지키고, 본체는 압축해서 통로를 지나세요.',
    lesson: 'C로 복사하면 그 크기가 남아요. .zip은 선택한 몸 크기를 절반으로 압축해요.',
    start: { x: 88, feet: 456 },
    inventory: ['zip'],
    platforms: [
      { x: 0, y: 456, w: 1152, h: 72 },
      { x: 440, y: 246, w: 320, h: 178 }
    ],
    walls: [],
    buttons: [
      { id: 'clone-hold', x: 256, y: 456, w: 72, weight: 2 }
    ],
    gates: [
      { id: 'held-door', x: 810, y: 250, w: 24, h: 206, buttons: ['clone-hold'], key: false, latch: false, pulse: 0 }
    ],
    pickups: [],
    exit: { x: 1048, y: 384, w: 48, h: 72 },
    labels: [
      { x: 218, y: 304, text: '큰 복사본을 남겨요' },
      { x: 244, y: 326, text: '계속 눌러야 열림' },
      { x: 465, y: 222, text: '높이 32 · 압축한 기본 몸 24' },
      { x: 856, y: 330, text: '복사본은 원래 자리에' }
    ],
    hints: [
      '버튼을 떠나면 문이 닫혀요. 본체 대신 남겨 둘 수 있는 것이 있어요.',
      'E로 커진 뒤 C로 복사본을 만드세요. 본체의 크기를 바꿔도 복사본은 큰 상태로 남아요.',
      '버튼 위에서 E → C를 누르세요. Q로 기본 크기로 돌아온 뒤 1로 압축하면 높이 24가 돼요. 그 상태로 터널과 열린 문을 통과하세요.'
    ],
    controls: ['move', 'jump', 'resize', 'clone', 'zip']
  },
  {
    id: 3,
    title: '한 칸의 여유',
    subtitle: '03 · 무엇을 내려놓고, 언제 다시 가져올까',
    objective: '열쇠를 가져온 뒤 크기와 파일 자리를 조절해서 두 문과 마지막 벽을 통과하세요.',
    lesson: '높이 24일 때는 파일 3개, 그보다 크면 2개. 내려놓은 파일은 F로 다시 주울 수 있어요.',
    start: { x: 88, feet: 456 },
    inventory: ['zip', 'exe'],
    platforms: [
      { x: 0, y: 456, w: 1152, h: 72 },
      { x: 200, y: 246, w: 450, h: 178 }
    ],
    walls: [
      { id: 'tunnel-fragment', x: 414, y: 424, w: 22, h: 32, breakable: true },
      { id: 'exit-fragment', x: 1050, y: 300, w: 20, h: 156, breakable: true }
    ],
    buttons: [
      { id: 'capacity-hold', x: 730, y: 456, w: 72, weight: 2 }
    ],
    gates: [
      { id: 'capacity-door', x: 850, y: 250, w: 24, h: 206, buttons: ['capacity-hold'], key: false, latch: false, pulse: 0 },
      { id: 'key-door', x: 980, y: 250, w: 24, h: 206, buttons: [], key: true, latch: true, pulse: 0 }
    ],
    pickups: [
      { id: 'room-key', file: 'key', x: 558, y: 440 }
    ],
    exit: { x: 1092, y: 384, w: 48, h: 72 },
    labels: [
      { x: 208, y: 222, text: '1 압축 → 2 대시 → F 열쇠' },
      { x: 676, y: 288, text: '파일을 내려놓아도 괜찮아요' },
      { x: 702, y: 310, text: '큰 복사본으로 버튼 유지' },
      { x: 938, y: 218, text: '열쇠 문 → 대시 벽' }
    ],
    hints: [
      '열쇠를 주우면 파일은 3개가 돼요. 터널을 나온 뒤에는 큰 몸과 대시가 각각 어디에 필요한지 살펴보세요.',
      '오른쪽 파일 목록에서 하나를 내려놓으면 커질 수 있어요. 큰 복사본을 버튼에 남기면 본체의 크기는 다시 바꿔도 돼요.',
      '한 방법은 터널 밖에서 .zip을 내려놓고 E → C로 큰 복사본을 버튼에 남기는 거예요. 열쇠 문을 지나 2로 마지막 벽을 부수세요. .exe를 잠시 내려놓고, 복사 후 재압축해서 다시 줍는 방법도 가능해요.'
    ],
    controls: ['move', 'jump', 'resize', 'clone', 'zip', 'dash', 'pickup', 'drop']
  },
  {
    id: 4,
    title: '돌아올 자리',
    subtitle: '04 · 복사본을 움직이지 않고 되돌아오기',
    objective: '복사본으로 무거운 버튼을 지키고, 시간 버튼을 누른 뒤 표식으로 돌아오세요.',
    lesson: '3을 한 번 누르면 귀환 표식, 다시 누르면 그 자리로 이동해요. 복사본은 그대로 남아요.',
    start: { x: 350, feet: 456 },
    inventory: ['lnk'],
    platforms: [
      { x: 0, y: 456, w: 1152, h: 72 }
    ],
    walls: [],
    buttons: [
      { id: 'return-hold', x: 580, y: 456, w: 72, weight: 2 },
      { id: 'return-timer', x: 1000, y: 456, w: 72, weight: 1 }
    ],
    gates: [
      { id: 'timed-return-door', x: 180, y: 250, w: 24, h: 206, buttons: ['return-timer'], key: false, latch: false, pulse: 3 },
      { id: 'held-return-door', x: 260, y: 250, w: 24, h: 206, buttons: ['return-hold'], key: false, latch: false, pulse: 0 }
    ],
    pickups: [],
    exit: { x: 60, y: 384, w: 48, h: 72 },
    labels: [
      { x: 44, y: 354, text: '이번 출구는 왼쪽' },
      { x: 304, y: 326, text: '여기에 귀환 표식 · 3' },
      { x: 548, y: 304, text: '큰 복사본으로 유지' },
      { x: 978, y: 326, text: '3초 문 열기' }
    ],
    hints: [
      '왼쪽 출구까지는 두 문을 지나야 해요. 하나는 계속 눌러야 하고, 다른 하나는 잠깐만 열려요.',
      '시작 지점에 .lnk 표식을 만들고, 가운데 무거운 버튼에는 큰 복사본을 남겨 보세요.',
      '시작 지점에서 3을 누르세요. 가운데 버튼 위에서 E → C, 이어서 Q를 누르세요. 오른쪽 시간 버튼을 밟은 뒤 3으로 돌아와 왼쪽 출구로 달리면 돼요.'
    ],
    controls: ['move', 'jump', 'resize', 'clone', 'lnk']
  },
  {
    id: 5,
    title: '나를 딛고',
    subtitle: '05 · 복사본의 윗면도 발판이다',
    objective: '낮은 계단과 큰 복사본을 이어서 높은 출구에 도착하세요.',
    lesson: '복사본 위에는 올라설 수 있어요. 낮은 곳에서 높은 곳으로, 한 단씩 길을 만드세요.',
    start: { x: 88, feet: 456 },
    inventory: [],
    platforms: [
      { x: 0, y: 456, w: 1152, h: 72 },
      { x: 420, y: 408, w: 96, h: 48 },
      { x: 676, y: 312, w: 476, h: 144 }
    ],
    walls: [],
    buttons: [],
    gates: [],
    pickups: [],
    exit: { x: 1048, y: 240, w: 48, h: 72 },
    labels: [
      { x: 360, y: 350, text: '먼저 낮은 계단' },
      { x: 524, y: 286, text: '이 아래 바닥에 큰 복사본' },
      { x: 724, y: 274, text: '계단 → 복사본 → 출구' }
    ],
    hints: [
      '오른쪽 출구는 한 번의 점프로 닿지 않아요. 중간 높이의 발판을 직접 만들 수 있어요.',
      '낮은 계단의 오른쪽 바닥에 큰 복사본을 남기세요. 계단과 출구 사이를 이어 주는 높이가 돼요.',
      '낮은 계단 바로 오른쪽 바닥에서 E → C → Q를 누르세요. 왼쪽 낮은 계단에 올라간 뒤 큰 복사본의 윗면으로 점프하고, 다시 오른쪽 출구 발판으로 점프하세요.'
    ],
    controls: ['move', 'jump', 'resize', 'clone']
  },
  {
    id: 6,
    title: '포맷 중단',
    subtitle: '06 · 함께 열고, 한 번에 끝내기',
    objective: '두 무거운 버튼을 동시에 눌러 보호막을 저장 해제한 뒤, 코어에 대시하세요.',
    lesson: '한 번 열린 보호막은 다시 닫히지 않아요. 버튼에서 내려와도 천천히 코어에 접근할 수 있어요.',
    start: { x: 88, feet: 456 },
    inventory: ['zip', 'exe'],
    platforms: [
      { x: 0, y: 456, w: 1152, h: 72 }
    ],
    walls: [],
    buttons: [
      { id: 'core-left', x: 300, y: 456, w: 72, weight: 2 },
      { id: 'core-right', x: 850, y: 456, w: 72, weight: 2 }
    ],
    gates: [],
    pickups: [],
    exit: { x: 1088, y: 384, w: 48, h: 72 },
    core: { x: 558, y: 360, w: 72, h: 96, buttons: ['core-left', 'core-right'] },
    labels: [
      { x: 256, y: 302, text: '한쪽은 큰 복사본' },
      { x: 788, y: 302, text: '다른 쪽은 큰 본체' },
      { x: 450, y: 224, text: '코어는 통과 가능 · 보호막은 공격만 차단' },
      { x: 466, y: 260, text: '동시 입력 → 보호막 해제 유지' },
      { x: 496, y: 284, text: '열린 코어에 대시 한 번' }
    ],
    hints: [
      '코어 양쪽의 버튼을 동시에 눌러야 해요. 두 버튼 모두 큰 몸이 필요해요.',
      '한쪽 버튼에 큰 복사본을 남기고 본체로 반대쪽 버튼을 누르세요. 보호막이 열리면 버튼을 떠나도 괜찮아요.',
      '왼쪽 버튼에서 E → C, 오른쪽 버튼으로 이동해 큰 몸으로 밟으세요. 보호막 해제를 확인한 뒤 코어 쪽으로 다가가 바라보고 2를 누르세요. 한 번 맞히면 복구가 끝나요.'
    ],
    controls: ['move', 'jump', 'resize', 'clone', 'zip', 'dash']
  }
];
