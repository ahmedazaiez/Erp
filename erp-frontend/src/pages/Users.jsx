import { useEffect, useState } from 'react';
import { Alert, Button, Card, Form, Input, Popconfirm, Select, Space, Switch, Table, Tag } from 'antd';
import { PlusOutlined } from '@ant-design/icons';
import { useDispatch, useSelector } from 'react-redux';
import { fetchUsers, createUser, updateUser, deleteUser, disableUser } from '../store/slices/usersSlice';
import PageHeader from '../components/PageHeader';
import FormModal from '../components/FormModal';
import { useRun } from '../components/useRun';
import { date } from '../utils/format';

const roleColors = { admin: 'purple', sales: 'blue', purchasing: 'cyan', stock: 'green' };
const roleOptions = ['admin', 'sales', 'purchasing', 'stock'].map((r) => ({ value: r, label: r }));

export default function Users() {
  const dispatch = useDispatch();
  const { items, loading, error } = useSelector((s) => s.users);
  const me = useSelector((s) => s.auth.user);
  const run = useRun();
  const [editing, setEditing] = useState(null); // {} = new user

  useEffect(() => { dispatch(fetchUsers()); }, [dispatch]);

  return (
    <>
      <PageHeader title="Users" subtitle="Accounts are stored in the ERP database and synced with the identity provider."
        action={<Button type="primary" icon={<PlusOutlined />} onClick={() => setEditing({ enabled: true })}>New user</Button>} />

      {error && <Alert type="error" showIcon message={error} style={{ marginBottom: 16 }} />}

      <Card>
        <Table rowKey="id" loading={loading} dataSource={items} scroll={{ x: true }}
          columns={[
            { title: 'Username', dataIndex: 'username', render: (v) => <b>{v}</b> },
            { title: 'Name', render: (_, u) => `${u.firstName ?? ''} ${u.lastName ?? ''}`.trim() || '—' },
            { title: 'Email', dataIndex: 'email', render: (v) => v ?? '—' },
            { title: 'Role', dataIndex: 'role', render: (r) => r ? <Tag color={roleColors[r]}>{r}</Tag> : '—' },
            { title: 'Created', dataIndex: 'createdAt', render: date },
            { title: 'Status', dataIndex: 'enabled',
              render: (e) => <Tag color={e ? 'green' : 'red'}>{e ? 'Active' : 'Disabled'}</Tag> },
            { title: '', align: 'right', render: (_, u) => u.id !== me?.id && (
              <Space>
                <Button type="link" onClick={() => setEditing(u)}>Edit</Button>
                {u.enabled && (
                  <Popconfirm title={`Disable ${u.username}?`} onConfirm={() => run(disableUser(u.id), 'User disabled')}>
                    <Button type="link">Disable</Button>
                  </Popconfirm>
                )}
                <Popconfirm title={`Archive ${u.username}?`}
                  description="This disables the account and hides it from active users. Its record is retained."
                  onConfirm={() => run(deleteUser(u.id), 'User archived')}>
                  <Button type="link" danger>Archive</Button>
                </Popconfirm>
              </Space>
            ) },
          ]} />
      </Card>

      <FormModal title={editing?.id ? `Edit ${editing.username}` : 'New user'} open={!!editing}
        initialValues={editing} onClose={() => setEditing(null)}
        onSubmit={(v) => editing.id
          ? run(updateUser({ id: editing.id, ...v }), 'User updated')
          : run(createUser(v), 'User created')}>
        {!editing?.id && (
          <Form.Item name="username" label="Username" rules={[{ required: true }]}>
            <Input autoComplete="off" />
          </Form.Item>
        )}
        <Form.Item name="firstName" label="First name" rules={[{ required: true }]}><Input /></Form.Item>
        <Form.Item name="lastName" label="Last name" rules={[{ required: true }]}><Input /></Form.Item>
        <Form.Item name="email" label="Email" rules={[{ required: true, type: 'email' }]}><Input /></Form.Item>
        <Form.Item name="password" label={editing?.id ? 'New password (leave empty to keep current)' : 'Password'}
          rules={editing?.id ? [{ min: 6 }] : [{ required: true, min: 6 }]}>
          <Input.Password autoComplete="new-password" />
        </Form.Item>
        <Form.Item name="role" label="Role" rules={[{ required: true }]}>
          <Select options={roleOptions} />
        </Form.Item>
        {editing?.id && (
          <Form.Item name="enabled" label="Active" valuePropName="checked">
            <Switch />
          </Form.Item>
        )}
      </FormModal>
    </>
  );
}