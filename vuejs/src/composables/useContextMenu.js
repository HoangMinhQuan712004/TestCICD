import { ref } from 'vue'

/**
 * Composable quản lý context menu (nút "···" / right-click) cho bảng danh sách.
 * Tự động clamp vị trí menu để không bị tràn ra ngoài viewport.
 *
 * @param {{ menuWidth?: number, menuHeight?: number }} opts
 *   menuWidth  : chiều rộng ước tính của menu (px). Mặc định 190.
 *   menuHeight : chiều cao ước tính của menu (px). Mặc định 170 (~4 item).
 *
 * @example
 * const { contextMenu, openContextMenu, closeContextMenu } = useContextMenu()
 *
 * // Trong template:
 * // <button @click.stop="openContextMenu(item, $event)">···</button>
 * // <div v-if="contextMenu.visible" :style="{ top: contextMenu.y+'px', left: contextMenu.x+'px' }">
 */
export function useContextMenu({ menuWidth = 190, menuHeight = 170 } = {}) {
  const contextMenu = ref({ visible: false, x: 0, y: 0, item: null })

  /**
   * Mở context menu tại vị trí click.
   * Nếu menu bị tràn phải hoặc tràn xuống, tự điều chỉnh vị trí.
   *
   * @param {object}     item  - Dữ liệu dòng tương ứng (truyền vào contextMenu.item).
   * @param {MouseEvent} event - Sự kiện click để lấy tọa độ.
   */
  const openContextMenu = (item, event) => {
    const vw = window.innerWidth
    const vh = window.innerHeight
    let x = event.clientX
    let y = event.clientY

    // Tràn phải → dịch sang trái
    if (x + menuWidth > vw) x = vw - menuWidth - 8

    // Tràn xuống → hiện lên trên điểm click
    if (y + menuHeight > vh) y = y - menuHeight

    contextMenu.value = { visible: true, x, y, item }
  }

  /** Đóng context menu. */
  const closeContextMenu = () => {
    contextMenu.value.visible = false
  }

  return { contextMenu, openContextMenu, closeContextMenu }
}
