<template>
  <div ref="wrapRef" class="bt-wrap" @mouseenter="scheduleShow" @mouseleave="scheduleHide">
    <slot />
    <Teleport to="body">
      <Transition name="bt">
        <div
          v-if="visible && content"
          class="bt-box"
          :class="`bt-${place}`"
          :style="boxStyle"
        >
          <span class="bt-text">{{ content }}</span>
          <span class="bt-arrow"></span>
        </div>
      </Transition>
    </Teleport>
  </div>
</template>

<script setup>
import { ref } from 'vue'

const props = defineProps({
  content:      { type: String,  default: '' },
  placement:    { type: String,  default: 'auto' }, // top | bottom | right | auto
  maxWidth:     { type: Number,  default: 320 },
  delay:        { type: Number,  default: 120 },
  onlyOverflow: { type: Boolean, default: false },
})

const wrapRef  = ref(null)
const visible  = ref(false)
const place    = ref('top')
const boxStyle = ref({})

let showTimer = null
let hideTimer = null

const applyPos = () => {
  const el = wrapRef.value
  if (!el) return

  const rect = el.getBoundingClientRect()
  const vw   = window.innerWidth
  const vh   = window.innerHeight
  const GAP  = 8
  const W    = Math.min(props.maxWidth, vw - 24)
  const cx   = rect.left + rect.width / 2

  let p = props.placement
  if (p === 'auto') p = rect.top > 80 ? 'top' : 'bottom'
  place.value = p

  if (p === 'right') {
    boxStyle.value = {
      position:  'fixed',
      left:      `${rect.right + GAP}px`,
      top:       `${rect.top + rect.height / 2}px`,
      transform: 'translateY(-50%)',
      maxWidth:  `${W}px`,
      zIndex:    99999,
    }
    return
  }

  boxStyle.value = {
    position:  'fixed',
    left:      `${cx}px`,
    transform: 'translateX(-50%)',
    maxWidth:  `${W}px`,
    zIndex:    99999,
    ...(p === 'top'
      ? { bottom: `${vh - rect.top + GAP}px` }
      : { top:    `${rect.bottom + GAP}px`   }),
  }
}

const scheduleShow = () => {
  clearTimeout(hideTimer)
  if (!props.content) return

  if (props.onlyOverflow) {
    const child = wrapRef.value?.firstElementChild
    if (!child || child.scrollWidth <= child.clientWidth) return
  }

  clearTimeout(showTimer)
  showTimer = setTimeout(() => {
    applyPos()
    visible.value = true
  }, props.delay)
}

const scheduleHide = () => {
  clearTimeout(showTimer)
  hideTimer = setTimeout(() => { visible.value = false }, 80)
}
</script>

<style scoped>
.bt-wrap {
  display: inline-block;
  max-width: 100%;
  vertical-align: middle;
}

/* ── Box ── */
.bt-box {
  position: fixed;
  padding: 7px 11px;
  background: #1c2333;
  color: #e8edf5;
  font-size: 12px;
  font-family: inherit;
  font-weight: 400;
  line-height: 1.55;
  letter-spacing: 0.01em;
  border-radius: 7px;
  box-shadow:
    0 0 0 1px rgba(255, 255, 255, 0.06),
    0 4px 12px rgba(0, 0, 0, 0.22),
    0 10px 28px rgba(0, 0, 0, 0.18);
  pointer-events: none;
  white-space: nowrap;
}

.bt-text {
  display: block;
}

/* ── Arrow ── */
.bt-arrow {
  position: absolute;
  width: 0;
  height: 0;
  left: 50%;
  transform: translateX(-50%);
}

.bt-top .bt-arrow {
  bottom: -6px;
  border-left:  6px solid transparent;
  border-right: 6px solid transparent;
  border-top:   6px solid #1c2333;
}

.bt-bottom .bt-arrow {
  top: -6px;
  border-left:  6px solid transparent;
  border-right: 6px solid transparent;
  border-bottom: 6px solid #1c2333;
}

.bt-right .bt-arrow {
  left:   -6px;
  top:    50%;
  transform: translateY(-50%);
  border-top:    6px solid transparent;
  border-bottom: 6px solid transparent;
  border-right:  6px solid #1c2333;
}

/* ── Transitions ── */
.bt-enter-active {
  transition: opacity 0.16s ease, transform 0.16s ease;
}
.bt-leave-active {
  transition: opacity 0.08s ease;
}

.bt-top.bt-enter-from    { opacity: 0; transform: translateX(-50%) translateY(5px); }
.bt-bottom.bt-enter-from { opacity: 0; transform: translateX(-50%) translateY(-5px); }
.bt-right.bt-enter-from  { opacity: 0; }
.bt-leave-to             { opacity: 0; }
</style>
