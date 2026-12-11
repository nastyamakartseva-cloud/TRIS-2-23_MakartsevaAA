import { ref } from 'vue'

export const items = ref([
  {
    id: 1,
    number: 'П-001',
    title: 'Печать рекламных буклетов',
    productTypeId: 1,
    status: 'New'
  },
  {
    id: 2,
    number: 'П-002',
    title: 'Изготовление визиток',
    productTypeId: 2,
    status: 'InProgress'
  }
])
