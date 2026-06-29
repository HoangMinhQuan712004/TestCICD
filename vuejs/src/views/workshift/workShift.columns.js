/**
 * Định nghĩa cột cho BaseGrid của trang Ca làm việc.
 * Tách riêng để WorkShiftList.vue gọn và dễ tái sử dụng/customize.
 */
import { formatDate } from '@/utils/date'

/**
 * Trả về mảng column definitions, lazy khởi tạo theo i18n function.
 * @param {Function} t - hàm dịch từ useI18n
 */
export function buildWorkShiftColumns(t) {
  return [
    {
      field: 'shiftCode',
      title: t('workShift.fields.shiftCode'),
      width: 120,
      sortable: true,
      filterable: true,
      filterType: 'text',
    },
    {
      
      field: 'shiftName',
      title: t('workShift.fields.shiftName'),
      minWidth: 160,
      sortable: true,
      filterable: true,
      filterType: 'text',
    },
    {
      field: 'startTime',
      title: t('workShift.fields.startTime'),
      width: 110,
      align: 'center',
      sortable: true,
      formatter: (v) => v || '-',
    },
    {
      field: 'endTime',
      title: t('workShift.fields.endTime'),
      width: 110,
      align: 'center',
      sortable: true,
      formatter: (v) => v || '-',
    },
    {
      field: 'breakStartTime',
      title: t('workShift.fields.breakStartTime'),
      width: 190,
      align: 'left',
      sortable: true,
      formatter: (v) => v || '-',
    },
    {
      field: 'breakEndTime',
      title: t('workShift.fields.breakEndTime'),
      width: 190,
      align: 'left',
      sortable: true,
      formatter: (v) => v || '-',
    },
    {
      field: 'workingHours',
      title: t('workShift.fields.workingHours'),
      width: 240,
      align: 'right',
      sortable: true,
      filterable: true,
      filterType: 'number',
      formatter: (v) => (v != null ? v.toFixed(3) : '-'),
    },
    {
      field: 'breakHours',
      title: t('workShift.fields.breakHours'),
      width: 240,
      align: 'right',
      sortable: true,
      filterable: true,
      filterType: 'number',
      formatter: (v) => (v != null ? v.toFixed(3) : '-'),
    },
    // {
    //   field: 'description',
    //   title: t('workShift.fields.description'),
    //   minWidth: 180,
    //   sortable: true,
    //   filterable: true,
    //   filterType: 'text',
    //   formatter: (v) => v || '-',
    // },
    {
      field: 'status',
      title: t('workShift.fields.status'),
      width: 140,
      sortable: true,
      filterable: true,
      filterType: 'select',
      filterOptions: [
        // Giá trị lưu DB là boolean; filter select compare bằng String → dùng 'true'/'false'
        { value: 'true',  label: t('workShift.status.active') },
        { value: 'false', label: t('workShift.status.inactive') },
      ],
    },
    {
      field: 'createdBy',
      title: t('workShift.fields.createdBy'),
      width: 130,
      sortable: true,
      filterable: true,
      filterType: 'text',
      formatter: (v) => v || '-',
    },
    {
      field: 'createdDate',
      title: t('workShift.fields.createdDate'),
      width: 130,
      sortable: true,
      formatter: (v) => formatDate(v),
    },
    {
      field: 'modifiedBy',
      title: t('workShift.fields.modifiedBy'),
      width: 130,
      sortable: true,
      filterable: true,
      filterType: 'text',
      formatter: (v) => v || '-',
    },
    {
      field: 'modifiedDate',
      title: t('workShift.fields.modifiedDate'),
      width: 130,
      sortable: true,
      formatter: (v) => formatDate(v),
    },
    
  ]
}
