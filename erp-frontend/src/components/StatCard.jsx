import { Card, Flex, Typography } from 'antd';

export default function StatCard({ title, value, icon, gradient, hint }) {
  return (
    <Card className="stat-card" styles={{ body: { padding: 20 } }}>
      <Flex align="center" gap={16}>
        <div className="stat-icon" style={{ background: gradient }}>{icon}</div>
        <div style={{ minWidth: 0 }}>
          <Typography.Text type="secondary" style={{ fontSize: 13 }}>{title}</Typography.Text>
          <div style={{ fontSize: 24, fontWeight: 700, color: '#0f172a', lineHeight: 1.2 }}>{value}</div>
          {hint && <Typography.Text type="secondary" style={{ fontSize: 12 }}>{hint}</Typography.Text>}
        </div>
      </Flex>
    </Card>
  );
}