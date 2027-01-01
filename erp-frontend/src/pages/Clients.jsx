import { useEffect, useState } from 'react';
import { Alert, Button, Card, Form, Input, Popconfirm, Space, Table } from 'antd';
import { PlusOutlined, SearchOutlined } from '@ant-design/icons';
import { useDispatch, useSelector } from 'react-redux';
import { fetchClients, createClient, updateClient, deleteClient } from '../store/slices/clientsSlice';
import PageHeader from '../components/PageHeader';
import FormModal from '../components/FormModal';
import { useRun } from '../components/useRun';

export default function Clients() {
  const dispatch = useDispatch();
  const { items, loading, error } = useSelector((s) => s.clients);
  const run = useRun();
  const [search, setSearch] = useState('');
  const [editing, setEditing] = useState(null); // {} = new client

  useEffect(() => { dispatch(fetchClients()); }, [dispatch]);

  const filtered = items.filter((c) =>
    `${c.name} ${c.email ?? ''} ${c.phone ?? ''}`.toLowerCase().includes(search.toLowerCase()));

  return (
    <>
      <PageHeader title="Clients" subtitle="The people and companies you sell to."
        action={<Button type="primary" icon={<PlusOutlined />} onClick={() => setEditing({})}>New client</Button>} />

      {error && <Alert type="error" showIcon message={error} style={{ marginBottom: 16 }} />}

      <Card>
        <Input allowClear prefix={<SearchOutlined />} placeholder="Search clients…"
          style={{ maxWidth: 320, marginBottom: 16 }} onChange={(e) => setSearch(e.target.value)} />
        <Table rowKey="id" loading={loading} dataSource={filtered} scroll={{ x: true }}
          columns={[
            { title: 'Name', dataIndex: 'name' },
            { title: 'Email', dataIndex: 'email' },
            { title: 'Phone', dataIndex: 'phone' },
            { title: '', align: 'right', render: (_, c) => (
              <Space>
                <Button type="link" onClick={() => setEditing(c)}>Edit</Button>
                <Popconfirm title="Archive this client?" description="The client will be hidden from active lists, but its record will be retained."
                  onConfirm={() => run(deleteClient(c.id), 'Client archived')}>
                  <Button type="link" danger>Archive</Button>
                </Popconfirm>
              </Space>
            ) },
          ]} />
      </Card>

      <FormModal title={editing?.id ? 'Edit client' : 'New client'} open={!!editing}
        initialValues={editing} onClose={() => setEditing(null)}
        onSubmit={(v) => editing.id
          ? run(updateClient({ id: editing.id, ...v }), 'Client updated')
          : run(createClient(v), 'Client created')}>
        <Form.Item name="name" label="Name" rules={[{ required: true }]}><Input /></Form.Item>
        <Form.Item name="email" label="Email" rules={[{ type: 'email' }]}><Input /></Form.Item>
        <Form.Item name="phone" label="Phone"><Input /></Form.Item>
      </FormModal>
    </>
  );
}