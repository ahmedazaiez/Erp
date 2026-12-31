// Design system: indigo primary, slate neutrals, soft rounded surfaces.
export const theme = {
  token: {
    colorPrimary: '#4f46e5',
    colorInfo: '#4f46e5',
    colorSuccess: '#16a34a',
    colorWarning: '#d97706',
    colorError: '#dc2626',
    colorBgLayout: '#f4f6fb',
    colorTextHeading: '#0f172a',
    borderRadius: 10,
    fontFamily:
      "'Inter', 'Segoe UI', system-ui, -apple-system, 'Helvetica Neue', Arial, sans-serif",
  },
  components: {
    Layout: {
      siderBg: '#0b1220',
      triggerBg: '#111a2e',
      triggerColor: '#94a3b8',
      headerBg: '#ffffff',
      headerHeight: 64,
      headerPadding: '0 24px',
    },
    Menu: {
      darkItemBg: '#0b1220',
      darkSubMenuItemBg: '#0b1220',
      darkItemSelectedBg: '#4f46e5',
      darkItemHoverBg: '#1e293b',
      darkItemColor: '#94a3b8',
      darkItemSelectedColor: '#ffffff',
      itemMarginInline: 12,
      itemBorderRadius: 8,
    },
    Table: {
      headerBg: '#f8fafc',
      headerColor: '#475569',
      rowHoverBg: '#f5f7ff',
    },
    Card: {
      borderRadiusLG: 14,
    },
    Button: {
      controlHeight: 36,
      fontWeight: 500,
    },
    Input: { controlHeight: 38 },
    Select: { controlHeight: 38 },
  },
};

export const gradients = {
  brand: 'linear-gradient(135deg, #6366f1 0%, #8b5cf6 50%, #d946ef 100%)',
  indigo: 'linear-gradient(135deg, #4f46e5, #7c3aed)',
  emerald: 'linear-gradient(135deg, #059669, #34d399)',
  amber: 'linear-gradient(135deg, #d97706, #fbbf24)',
  rose: 'linear-gradient(135deg, #e11d48, #fb7185)',
  sky: 'linear-gradient(135deg, #0284c7, #38bdf8)',
};