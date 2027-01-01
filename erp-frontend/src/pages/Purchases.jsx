import { useEffect, useState } from 'react';
import { Alert, App, Button, Card, Form, Input, Popconfirm, Space, Table } from 'antd';
import { PlusOutlined } from '@ant-design/icons';
import { useDispatch, useSelector } from 'react-redux';
import { fetchPurchases, createPurchase, updatePurchase, deletePurchase, receivePurchase } from '../store/slices/purchasesSlice';
import { fetchProducts } from '../store/slices/productsSlice';
import { fetchMovements } from '../store/slices/movementsSlice';
import PageHeader from '../components/PageHeader';
import FormModal from '../components/FormModal';
import StatusTag from '../components/StatusTag';
import { LinesInput, LinesTable } from '../components/OrderLines';
import { useRun } from '../components/useRun';
import { useAutoRefresh } from '../hooks';
import { date, money } from '../utils/format';

export default function Purchases() {
  const dispatch = useDispatch();
  const { message, notification } = App.useApp();
  const { items, loading, error } = useSelector((s) => s.purchases);
  const products = useSelector((s) => s.products.items);
  const run = useRun();
  const [editing, setEditing] = useState(null); // {} = new purchase
  const [receiving, setReceiving] = useState(null);

  useEffect(() => {
    dispatch(fetchPurchases());
    dispatch(fetchProducts());
  }, [dispatch]);
  useAutoRefresh(items, fetchPurchases);

  const submitOrder = async (id) => {
    setReceiving(id);
    try {
      const { purchase } = await dispatch(receivePurchase(id)).unwrap();
      dispatch(fetchProducts());
      dispatch(fetchMovements());
      if (purchase.status === 'Received') message.success('Purchase received — stock updated.');
      else if (purchase.status === 'Draft') {
        notification.error({
          message: 'Purchase rejected',
          description: 'Check that every product on this purchase exists, then receive again.',
          duration: 8,
        });
      } else message.warning('Still processing. The status will update on this page.');
    } catch (e) {
      message.error(typeof e === 'string' ? e : 'Request failed.');
    } finally {
      setReceiving(null);
    }
  };

  return (
    <>
      <PageHeader title="Purchases" subtitle="Draft an order, then receive it — stock goes up automatically."
        action={<Button type="primary" icon={<PlusOutlined />} onClick={() => setEditing({ lines: [{}] })}>New purchase</Button>} />

      {error && <Alert type="error" showIcon message={error} style={{ marginBottom: 16 }} />}

      <Card>
        <Table rowKey="id" loading={loading} dataSource={items} scroll={{ x: true }}
          expandable={{ expandedRowRender: (p) => <LinesTable lines={p.lines} products={products} priceKey="unitCost" /> }}
          columns={[
            { title: 'Date', dataIndex: 'createdAt', render: date },
            { title: 'Supplier', dataIndex: 'supplier' },
            { title: 'Total', dataIndex: 'total', align: 'right', render: money },
            { title: 'Status', dataIndex: 'status', render: (s) => <StatusTag status={s} /> },
            { title: '', align: 'right', render: (_, p) => p.status === 'Draft' && (
              <Space>
                <Button type="link" onClick={() => setEditing(p)}>Edit</Button>
                <Popconfirm title="Mark the goods as received and add them to stock?"
                  onConfirm={() => submitOrder(p.id)}>
                  <Button type="link" loading={receiving === p.id}>Receive</Button>
                </Popconfirm>
                <Popconfirm title="Archive this draft purchase?"
                  onConfirm={() => run(deletePurchase(p.id), 'Draft purchase archived')}>
                  <Button type="link" danger>Archive</Button>
                </Popconfirm>
              </Space>
            ) },
          ]} />
      </Card>

      <FormModal title={editing?.id ? 'Edit draft purchase' : 'New purchase'} open={!!editing} width={640}
        initialValues={editing} onClose={() => setEditing(null)}
        onSubmit={(v) => editing.id
          ? run(updatePurchase({ id: editing.id, ...v }), 'Draft updated')
          : run(createPurchase(v), 'Draft purchase created')}>
        <Form.Item name="supplier" label="Supplier" rules={[{ required: true }]}><Input /></Form.Item>
        <LinesInput products={products} withCost />
      </FormModal>
    </>
  );
}