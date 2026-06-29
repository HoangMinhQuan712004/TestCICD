import { computed, ref, watch } from 'vue'

export function useBaseList(options = {}) {
  const {
    source = ref([]),
    pageSize = ref(25),
    getSearchText = () => '',
    searchFields = [],
    getRowId = (row) => row?.id,
    serverSide = false,
    serverTotal = ref(0),
  } = options

  const currentPage = ref(1)
  const selectedIds = ref([])
  const searchText = computed(() => String(getSearchText() || '').toLowerCase().trim())

  const filteredItems = computed(() => {
    const keyword = searchText.value
    const rows = source.value || []
    if (!keyword || searchFields.length === 0) return rows

    return rows.filter((row) =>
      searchFields.some((field) => {
        const value = row?.[field]
        return String(value ?? '').toLowerCase().includes(keyword)
      }),
    )
  })

  const totalPages = computed(() => {
    const total = serverSide ? serverTotal.value : filteredItems.value.length
    return Math.ceil(total / pageSize.value) || 1
  })

  const paginatedItems = computed(() => {
    if (serverSide) return filteredItems.value // Dữ liệu đã được phân trang từ server
    const start = (currentPage.value - 1) * pageSize.value
    return filteredItems.value.slice(start, start + pageSize.value)
  })

  const pageRange = computed(() => {
    const total = serverSide ? serverTotal.value : filteredItems.value.length
    if (!total) return '0 - 0'
    const validPage = Math.min(currentPage.value, totalPages.value)
    const start = (validPage - 1) * pageSize.value + 1
    const end = Math.min(validPage * pageSize.value, total)
    return `${start} - ${end}`
  })

  const isAllSelected = computed(() => {
    const currentIds = paginatedItems.value.map(getRowId)
    return currentIds.length > 0 && currentIds.every((id) => selectedIds.value.includes(id))
  })

  const isIndeterminate = computed(() => {
    const currentIds = paginatedItems.value.map(getRowId)
    const checkedCount = currentIds.filter((id) => selectedIds.value.includes(id)).length
    return checkedCount > 0 && checkedCount < currentIds.length
  })

  const toggleSelectAll = (checked) => {
    const currentIds = paginatedItems.value.map(getRowId)
    if (checked) {
      currentIds.forEach((id) => {
        if (!selectedIds.value.includes(id)) selectedIds.value.push(id)
      })
      return
    }
    selectedIds.value = selectedIds.value.filter((id) => !currentIds.includes(id))
  }

  const toggleSelect = (id) => {
    const index = selectedIds.value.indexOf(id)
    if (index === -1) selectedIds.value.push(id)
    else selectedIds.value.splice(index, 1)
  }

  const unselectAll = () => {
    selectedIds.value = []
  }

  const prevPage = () => {
    if (currentPage.value > 1) currentPage.value--
  }

  const nextPage = () => {
    if (currentPage.value < totalPages.value) currentPage.value++
  }

  watch(searchText, () => {
    currentPage.value = 1
  })

  watch([filteredItems, pageSize], () => {
    if (currentPage.value > totalPages.value) {
      currentPage.value = totalPages.value
    }
    if (currentPage.value < 1) {
      currentPage.value = 1
    }
  })

  const store = computed(() => ({
    data: filteredItems.value,
    total: serverSide ? serverTotal.value : filteredItems.value.length,
  }))

  const getStore = () => store.value

  return {
    currentPage,
    selectedIds,
    filteredItems,
    paginatedItems,
    totalPages,
    pageRange,
    isAllSelected,
    isIndeterminate,
    toggleSelectAll,
    toggleSelect,
    unselectAll,
    prevPage,
    nextPage,
    getStore,
  }
}

// Backward compatibility cho code cũ theo Options API
export default {
  data() {
    return {
      store: {
        data: [],
        total: 0,
      },
    }
  },
  methods: {
    getStore() {
      return this.store
    },
  },
}