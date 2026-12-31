import { Flex, Typography } from 'antd';

export default function PageHeader({ title, subtitle, action }) {
  return (
    <Flex justify="space-between" align="center" gap={16} wrap style={{ marginBottom: 20 }}>
      <div>
        <Typography.Title level={3} className="page-title">{title}</Typography.Title>
        {subtitle && <div className="page-subtitle">{subtitle}</div>}
      </div>
      {action}
    </Flex>
  );
}