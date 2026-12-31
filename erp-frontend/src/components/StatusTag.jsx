import { SyncOutlined } from '@ant-design/icons';
import { Tag } from 'antd';

const colors = {
  Draft: 'default',
  Confirming: 'processing',
  Receiving: 'processing',
  Confirmed: 'green',
  Received: 'green',
};

export default function StatusTag({ status }) {
  return (
    <Tag color={colors[status]} icon={colors[status] === 'processing' && <SyncOutlined spin />}>
      {status}
    </Tag>
  );
}