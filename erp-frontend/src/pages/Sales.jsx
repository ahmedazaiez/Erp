import { useEffect, useState } from 'react';
import { Alert, App, Button, Card, Form, Popconfirm, Select, Space, Table } from 'antd';
import { PlusOutlined } from '@ant-design/icons';
import { useDispatch, useSelector } from 'react-redux';
import { fetchSales, createSale, updateSale, deleteSale, confirmSale } from '../store/slices/salesSlice';
import { fetchProducts } from '../store/slices/productsSlice';
import { fetchMovements } from '../store/slices/movementsSlice';
import { fetchClients } from '../store/slices/clientsSlice';
import PageHeader from '../components/PageHeader';
import FormModal from '../components/FormModal';
import StatusTag from '../components/StatusTag';
import { LinesInput, LinesTable } from '../components/OrderLines';
import { useRun } from '../components/useRun';
import { useAutoRefresh } from '../hooks';
import { date, money } from '../utils/format';

export default function Sales() {
  const dispatch = useDispatch();
  const { message, notification } = App.useApp();
  const { items, loading, error } = useSelector((s) => s.sales);
  const products = useSelector((s) => s.products.items);
  const clients = useSelector((s) => s.clients.items);
  const run = useRun();
  const [editing, setEditing] = useState(null); // {} = new sale
  const [confirming, setConfirming] = useState(null);

  useEffect(() => {
    dispatch(fetchSales());
    dispatch(fetchProducts());
    dispatch(fetchClients());
  }, [dispatch]);
  useAutoRefresh(items, fetchSales);

  const submitOrder = async (id) => {
    setConfirming(id);
    try {
      const { sale } = await dispatch(confirmSale(id)).unwrap();
      dispatch(fetchProducts());
      dispatch(fetchMovements());
      if (sale.status === 'Confirmed') message.success('Sale confirmed — stock updated.');
      else if (sale.status === 'Draft') {
        notification.error({
          message: 'Sale rejected',
          description: 'Check that there is enough stock for every line, then confirm again.',
          duration: 8,
        });
      } else message.warning('Still processing. The status will update on this page.');
    } catch (e) {
      message.error(typeof e === 'string' ? e : 'Request failed.');
    } finally {
      setConfirming(null);
    }
  };

  const clientName = (id) => clients.find((c) => c.id === id)?.name ?? `#${id}`;

  return (
    <>
      <PageHeader title="Sales" subtitle="Draft an order, then confirm it — stock goes down automatically."
        action={<Button type="primary" icon={<PlusOutlined />} onClick={() => setEditing({ lines: [{}] })}>New sale</Button>} />

      {error && <Alert type="error" showIcon message={error} style={{ marginBottom: 16 }} />}

      <Card>
        <Table rowKey="id" loading={loading} dataSource={items} scroll={{ x: true }}
          expandable={{ expandedRowRender: (s) => <LinesTable lines={s.lines} products={products} priceKey="unitPrice" /> }}
          columns={[
            { title: 'Date', dataIndex: 'createdAt', render: date },
            { title: 'Client', dataIndex: 'clientId', render: clientName },
            { title: 'Total', dataIndex: 'total', align: 'right', render: money },
            { title: 'Status', dataIndex: 'status', render: (s) => <StatusTag status={s} /> },
            { title: '', align: 'right', render: (_, s) => s.status === 'Draft' && (
              <Space>
                <Button type="link" onClick={() => setEditing(s)}>Edit</Button>
                <Popconfirm title="Confirm the sale and remove the goods from stock?"
                  onConfirm={() => submitOrder(s.id)}>
                  <Button type="link" loading={confirming === s.id}>Confirm</Button>
                </Popconfirm>
                <Popconfirm title="Archive this draft sale?"
                  onConfirm={() => run(deleteSale(s.id), 'Draft sale archived')}>
                  <Button type="link" danger>Archive</Button>
                </Popconfirm>
              </Space>
            ) },
          ]} />
      </Card>

      <FormModal title={editing?.id ? 'Edit draft sale' : 'New sale'} open={!!editing} width={640}
        initialValues={editing} onClose={() => setEditing(null)}
        onSubmit={(v) => editing.id
          ? run(updateSale({ id: editing.id, ...v }), 'Draft updated')
          : run(createSale(v), 'Draft sale created')}>
        <Form.Item name="clientId" label="Client" rules={[{ required: true }]}>
          <Select showSearch optionFilterProp="label"
            options={clients.map((c) => ({ value: c.id, label: c.name }))} />
        </Form.Item>
        <LinesInput products={products} />
      </FormModal>
    </>
  );
}