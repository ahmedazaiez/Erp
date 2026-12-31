import { useEffect, useState } from 'react';
import { Alert, Card, Input, Table, Tag } from 'antd';
import { SearchOutlined } from '@ant-design/icons';
import { useDispatch, useSelector } from 'react-redux';
import { fetchMovements } from '../store/slices/movementsSlice';
import { fetchProducts } from '../store/slices/productsSlice';
import PageHeader from '../components/PageHeader';
import { date } from '../utils/format';

export default function Movements() {
  const dispatch = useDispatch();
  const { items, loading, error } = useSelector((s) => s.movements);
  const products = useSelector((s) => s.products.items);
  const [search, setSearch] = useState('');

  useEffect(() => {
    dispatch(fetchMovements());
    dispatch(fetchProducts());
  }, [dispatch]);

  const name = (id) => products.find((p) => p.id === id)?.name ?? `#${id}`;
  const filtered = items.filter((m) =>
    `${name(m.productId)} ${m.reference}`.toLowerCase().includes(search.toLowerCase()));

  return (
    <>
      <PageHeader title="Stock movements" subtitle="Every quantity change, with its origin reference." />
      {error && <Alert type="error" showIcon message={error} style={{ marginBottom: 16 }} />}
      <Card>
        <Input allowClear prefix={<SearchOutlined />} placeholder="Search by product or reference…"
          style={{ maxWidth: 320, marginBottom: 16 }} onChange={(e) => setSearch(e.target.value)} />
        <Table rowKey="id" loading={loading} dataSource={filtered} scroll={{ x: true }}
          columns={[
            { title: 'Date', dataIndex: 'createdAt', render: date },
            { title: 'Product', dataIndex: 'productId', render: name },
            { title: 'Change', dataIndex: 'delta', align: 'right',
              render: (d) => <Tag color={d > 0 ? 'green' : 'red'}>{d > 0 ? `+${d}` : d}</Tag> },
            { title: 'Reference', dataIndex: 'reference', render: (v) => <Tag>{v}</Tag> },
          ]} />
      </Card>
    </>
  );
}