<template>
  <div class="bracket-wrap">
    <h1 class="title">🏆 Турнірна сітка</h1>
    <p class="organizer" v-if="organizer">Організатор: {{ organizer }}</p>

    <div v-if="rounds.length === 0" class="empty">Поки що немає учасників</div>

    <div v-else
         ref="canvas"
         class="canvas"
         @mousedown="startDrag"
         @mousemove="onDrag"
         @mouseup="endDrag"
         @mouseleave="endDrag"
         @wheel.prevent="onWheel">

      <div class="zoom-layer"
           :style="{ transform: `scale(${zoom}) translate(${offset.x}px, ${offset.y}px)` }">

        <!-- 🔹 Колонки -->
        <div class="columns">
          <div v-for="(round, r) in layout.rounds"
               :key="r"
               class="round"
               :style="{ left: layout.roundX(r) + 'px', width: layout.cardW + 'px' }">

            <!-- Назва раунду -->
            <div class="round-title">Раунд {{ r + 1 }}</div>

            <div v-for="(box, m) in round"
                 :key="m"
                 class="match"
                 :style="{
                    top: layout.matchY(r, m) + 50 + 'px',
                    height: layout.cardH + 'px',
                    width: layout.cardW + 'px'
                 }">
              <div class="player a"
                   :class="{ selectable: box.playerA && !box.playerA.includes('BYE') && box.playerA !== 'Очікується', selected: box.winner === box.playerA }"
                   @click="setWinner(r, m, box.playerA)">
                {{ box.playerA }}
              </div>

              <div class="vs">VS</div>

              <div class="player b"
                   :class="{ selectable: box.playerB && !box.playerB.includes('BYE') && box.playerB !== 'Очікується', selected: box.winner === box.playerB }"
                   @click="setWinner(r, m, box.playerB)">
                {{ box.playerB }}
              </div>


              <div v-if="box.winner" class="winner">🏅 {{ box.winner }}</div>
            </div>
          </div>
        </div>

        <!-- 🔹 Лінії -->
        <svg class="wires"
             :width="svgSize.width"
             :height="svgSize.height"
             preserveAspectRatio="xMinYMin meet">
          <polyline v-for="(wire, i) in wires"
                    :key="i"
                    :points="`${wire.x1},${wire.y1} ${wire.xm},${wire.y1} ${wire.xm},${wire.y2} ${wire.x2},${wire.y2}`"
                    class="wire" />
        </svg>
      </div>
    </div>

    <div class="zoom-indicator">
      🔍 Масштаб: {{ (zoom * 100).toFixed(0) }}%
    </div>

    <div v-if="tournamentWinner" class="champion">
      👑 Чемпіон: <strong>{{ tournamentWinner }}</strong>
    </div>
  </div>
</template>

<script setup>
  import { ref, computed, onMounted, nextTick, watch, onBeforeUnmount } from "vue"
  import { useRoute } from "vue-router"
  import axios from "axios"

  const canvas = ref(null)
  const isDragging = ref(false)
  const dragStart = ref({ x: 0, y: 0 })
  const offset = ref({ x: 0, y: 0 })
  const zoom = ref(1)

  const startDrag = e => {
    isDragging.value = true
    dragStart.value = { x: e.clientX, y: e.clientY }
    canvas.value.style.cursor = "grabbing"
  }
  const onDrag = e => {
    if (!isDragging.value) return
    const dx = (e.clientX - dragStart.value.x) / zoom.value
    const dy = (e.clientY - dragStart.value.y) / zoom.value
    offset.value.x += dx
    offset.value.y += dy
    dragStart.value = { x: e.clientX, y: e.clientY }
  }
  const endDrag = () => {
    isDragging.value = false
    if (canvas.value) canvas.value.style.cursor = "grab"
  }
  const onWheel = e => {
    const delta = e.deltaY > 0 ? -0.1 : 0.1
    zoom.value = Math.min(Math.max(zoom.value + delta, 0.5), 2)
  }

  /* ==== Дані з БД ==== */
  const route = useRoute()
  const tournamentId = route.params.id
  const participants = ref([])
  const organizer = ref("")
  const rounds = ref([])
  const tournamentWinner = ref(null)
  const CANVAS_PADDING = 30

  function shuffle(arr) {
    return [...arr].sort(() => Math.random() - 0.5)
  }

  function generateRounds(playersRaw) {
    let pool = shuffle(playersRaw)
    const rounds = []
    const round1 = []
    for (let i = 0; i < pool.length; i += 2) {
      const a = pool[i]
      const b = pool[i + 1] ?? "BYE (технічна)"
      round1.push({ playerA: a, playerB: b, winner: b.includes("BYE") ? a : null })
    }
    rounds.push(round1)

    while (true) {
      const prev = rounds[rounds.length - 1]
      const winners = prev.map(m => m.winner ?? "Очікується")
      if (winners.length <= 1) break

      const nextRound = []
      if (winners.length % 2 !== 0) {
        const idx = Math.floor(Math.random() * winners.length)
        const lucky = winners[idx]
        winners.splice(idx, 1)
        nextRound.push({ playerA: lucky, playerB: "BYE (технічна)", winner: lucky })
      }

      for (let i = 0; i < winners.length; i += 2) {
        const a = winners[i]
        const b = winners[i + 1]
        nextRound.push({ playerA: a, playerB: b, winner: null })
      }

      rounds.push(nextRound)
    }

    return rounds
  }

  function setWinner(r, m, player) {
    if (!player || player === "Очікується" || player.includes("BYE")) return;

    rounds.value[r][m].winner = player;

    // Якщо існує наступний раунд — переносимо переможця
    if (rounds.value[r + 1]) {
      const nextIndex = Math.floor(m / 2);
      const nextMatch = rounds.value[r + 1][nextIndex];

      if (m % 2 === 0) nextMatch.playerA = player;
      else nextMatch.playerB = player;

      nextMatch.winner = null;
    }

    // Якщо це фінал
    if (r === rounds.value.length - 1) {
      tournamentWinner.value = player;
    }

    nextTick(() => updateWires());
  }


  onMounted(async () => {
    try {
      const res = await axios.get(`https://localhost:7245/api/tournaments/${tournamentId}`)
      participants.value = res.data.participants.map(p => p.userName || p.email)
      organizer.value = res.data.organizerName || res.data.organizerEmail || "Невідомо"

      if (participants.value.length > 0) {
        rounds.value = generateRounds(participants.value)
        await nextTick()
        updateWires()
      }
    } catch (err) {
      console.error("❌ Помилка при завантаженні:", err)
    }
  })

  watch(rounds, async () => {
    await nextTick()
    updateWires()
  })

  /* ==== Розкладка ==== */
  const dynamicSize = computed(() => {
    const firstRoundMatches = rounds.value[0]?.length || 1
    const cardW = 200
    const cardH = 88
    const colGap = 160
    const vGap = Math.min(80, 380 / firstRoundMatches)
    return { cardW, cardH, colGap, vGap }
  })

  const layout = computed(() => {
    const { cardW, cardH, colGap, vGap } = dynamicSize.value
    const roundX = r => r * (cardW + colGap) + CANVAS_PADDING
    const roundPositions = []
    const step = cardH + vGap
    const firstY = rounds.value[0].map((_, i) => i * step + CANVAS_PADDING)
    roundPositions.push(firstY)

    for (let r = 1; r < rounds.value.length; r++) {
      const prev = roundPositions[r - 1]
      const cur = []
      for (let i = 0; i < rounds.value[r].length; i++) {
        const idx1 = i * 2
        const idx2 = i * 2 + 1
        const y1 = prev[idx1]
        const y2 = prev[idx2] ?? y1
        cur.push((y1 + y2) / 2)
      }
      roundPositions.push(cur)
    }

    const matchY = (r, m) => roundPositions[r][m] || 0
    return { rounds: rounds.value, roundX, matchY, ...dynamicSize.value }
  })

  /* ==== Дроти ==== */
  const wires = ref([])
  const svgSize = ref({ width: 0, height: 0 })
  async function updateWires() {
    await nextTick()
    const zoomLayer = document.querySelector(".zoom-layer")
    if (!zoomLayer) return
    const layerRect = zoomLayer.getBoundingClientRect()

    const roundsEls = document.querySelectorAll(".round")
    const groupByRound = {}
    roundsEls.forEach((roundEl, idx) => {
      const matches = Array.from(roundEl.querySelectorAll(".match"))
      groupByRound[idx] = matches.map(m => {
        const r = m.getBoundingClientRect()
        return {
          x: (r.x - layerRect.x) / zoom.value,
          y: (r.y - layerRect.y) / zoom.value,
          w: r.width / zoom.value,
          h: r.height / zoom.value
        }
      })
    })

    const lines = []
    const roundsCount = Object.keys(groupByRound).length
    for (let r = 0; r < roundsCount - 1; r++) {
      const left = groupByRound[r]
      const right = groupByRound[r + 1]
      for (let i = 0; i < left.length; i++) {
        const target = Math.floor(i / 2)
        if (!right[target]) continue
        const A = left[i]
        const B = right[target]
        const x1 = A.x + A.w
        const y1 = A.y + A.h / 2
        const x2 = B.x
        const y2 = B.y + B.h / 2
        const xm = x1 + (x2 - x1) / 2
        lines.push({ x1, y1, xm, y2, x2 })
      }
    }

    if (!lines.length) return
    const maxX = Math.max(...lines.flatMap(l => [l.x1, l.x2]))
    const maxY = Math.max(...lines.flatMap(l => [l.y1, l.y2]))
    svgSize.value = { width: maxX + CANVAS_PADDING, height: maxY + CANVAS_PADDING }
    wires.value = lines
  }

  let zoomTimeout = null
  watch(zoom, () => {
    clearTimeout(zoomTimeout)
    zoomTimeout = setTimeout(async () => {
      await nextTick()
      updateWires()
    }, 120)
  })
  window.addEventListener("resize", () => {
    clearTimeout(zoomTimeout)
    zoomTimeout = setTimeout(updateWires, 150)
  })
  onBeforeUnmount(() => {
    window.removeEventListener("resize", updateWires)
    clearTimeout(zoomTimeout)
  })
</script>

<style scoped>
  .bracket-wrap {
    width: 100%;
    height: 100vh;
    background: #f3f3f3;
    color: #0c0f12;
    padding: 28px 24px;
    overflow: hidden;
  }

  .title {
    text-align: center;
    margin-bottom: 4px;
  }

  .organizer {
    text-align: center;
    color: #666;
    font-size: 14px;
    margin-bottom: 20px;
  }

  .empty {
    text-align: center;
    margin-top: 80px;
    font-size: 18px;
    color: #777;
  }

  .canvas {
    position: relative;
    overflow: hidden;
    background: #fafafa;
    border-radius: 14px;
    box-shadow: 0 6px 24px rgba(0, 0, 0, 0.08) inset;
    width: 100%;
    height: calc(90vh - 160px);
    cursor: grab;
  }

  .zoom-layer {
    transform-origin: top left;
    transition: transform 0.1s ease-out;
    position: relative;
  }

  .round {
    display: inline-block;
    vertical-align: top;
    position: relative;
  }

  .round-title {
    background: #e0e0e0;
    color: #333;
    border-radius: 8px;
    padding: 6px 10px;
    font-weight: 700;
    text-align: center;
    text-transform: uppercase;
    margin-bottom: 16px;
  }

  .match {
    position: absolute;
    background: #1e1e1e;
    color: #bfefff;
    border-radius: 12px;
    padding: 12px 14px;
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    box-shadow: 0 6px 16px rgba(0, 0, 0, 0.35);
    transition: transform 0.18s ease, box-shadow 0.18s ease;
  }

    .match:hover {
      transform: translateY(-4px);
      box-shadow: 0 10px 24px rgba(0, 0, 0, 0.45);
    }

  .player {
    font-weight: 600;
    text-align: center;
  }

    .player.selectable {
      cursor: pointer;
      transition: 0.2s;
    }

      .player.selectable:hover {
        color: #ffe16b;
        transform: scale(1.07);
      }

    .player.selected {
      color: #ffcf33;
      text-shadow: 0 0 8px rgba(255, 201, 54, 0.7);
    }

  .vs {
    color: #9aa7b3;
    margin: 6px 0;
    font-weight: 700;
  }

  .winner {
    margin-top: 6px;
    color: #ffd84d;
    font-weight: 800;
  }

  .wires {
    position: absolute;
    top: 0;
    left: 0;
    pointer-events: none;
    z-index: 1;
  }

  .wire {
    fill: none;
    stroke: #00bcd4;
    stroke-width: 2;
    opacity: 0.9;
  }

  .zoom-indicator {
    position: absolute;
    bottom: 10px;
    right: 20px;
    background: rgba(30, 30, 30, 0.8);
    color: #fff;
    padding: 6px 12px;
    border-radius: 6px;
    font-size: 14px;
    user-select: none;
  }

  .champion {
    margin-top: 10px;
    text-align: center;
    font-size: 22px;
    font-weight: 900;
    color: #d99700;
  }

  .player:not(.selectable) {
    opacity: 0.5;
    cursor: default !important;
  }

</style>
