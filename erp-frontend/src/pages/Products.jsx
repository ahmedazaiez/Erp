import { useEffect, useState } from 'react';
import { Alert, Button, Card, Form, Input, InputNumber, Popconfirm, Space, Table, Tag } from 'antd';
import { PlusOutlined, SearchOutlined } from '@ant-design/icons';
import { useDispatch, useSelector } from 'react-redux';
import { fetchProducts, createProduct, updateProduct, deleteProduct } from '../store/slices/productsSlice';
import { addMovement } from '../store/slices/movementsSlice';
import PageHeader from '../components/PageHeader';
import FormModal from '../components/FormModal';
import { useRun } from '../components/useRun';
import { hasRole } from '../utils/jwt';
import { money } from '../utils/format';

export default function Products() {
  const dispatch = useDispatch();
  const { items, loading, error } = useSelector((s) => s.products);
  const user = useSelector((s) => s.auth.user);
  const run = useRun();
  const [search, setSearch] = useState('');
  const [editing, setEditing] = useState(null); // {} = new product
  const [adjust, setAdjust] = useState(null); // { product, reference }
  const canWrite = hasRole(user, 'admin', 'stock');

  useEffect(() => { dispatch(fetchProducts()); }, [dispatch]);

  const filtered = items.filter((p) =>
    `${p.name} ${p.sku}`.toLowerCase().includes(search.toLowerCase()));

  return (
    <>
      <PageHeader title="Products" subtitle="Your catalogue. Quantities change only through stock movements."
        action={canWrite && (
          <Button type="primary" icon={<PlusOutlined />} onClick={() => setEditing({})}>New product</Button>
        )} />

      {error && <Alert type="error" showIcon message={error} style={{ marginBottom: 16 }} />}

      <Card>
        <Input allowClear prefix={<SearchOutlined />} placeholder="Search by name or SKU…"
          style={{ maxWidth: 320, marginBottom: 16 }} onChange={(e) => setSearch(e.target.value)} />
        <Table rowKey="id" loading={loading} dataSource={filtered} scroll={{ x: true }}
          columns={[
            { title: 'SKU', dataIndex: 'sku', render: (v) => <Tag>{v}</Tag> },
            { title: 'Name', dataIndex: 'name' },
            { title: 'Sale price', dataIndex: 'salePrice', align: 'right', render: money },
            { title: 'In stock', dataIndex: 'quantity', align: 'right',
              render: (q) => <Tag color={q === 0 ? 'red' : q < 5 ? 'orange' : 'green'}>{q}</Tag> },
            canWrite && {
              title: '', align: 'right',
              render: (_, product) => (
                <Space>
                  {/* One reference per dialog: retrying after a network error cannot apply it twice. */}
                  <Button type="link" onClick={() => setAdjust({ product, reference: `ADJ-${crypto.randomUUID()}` })}>Adjust</Button>
                  <Button type="link" onClick={() => setEditing(product)}>Edit</Button>
                  <Popconfirm title="Archive this product?"
                    description="Only possible with zero stock and no movement history. The product record will be retained."
                    onConfirm={() => run(deleteProduct(product.id), 'Product archived')}>
                    <Button type="link" danger>Archive</Button>
                  </Popconfirm>
                </Space>
              ),
            },
          ].filter(Boolean)} />
      </Card>

      <FormModal title={editing?.id ? 'Edit product' : 'New product'} open={!!editing}
        initialValues={editing} onClose={() => setEditing(null)}
        onSubmit={(v) => editing.id
          ? run(updateProduct({ id: editing.id, ...v }), 'Product updated')
          : run(createProduct(v), 'Product created')}>
        <Form.Item name="name" label="Name" rules={[{ required: true }]}><Input /></Form.Item>
        <Form.Item name="sku" label="SKU" rules={[{ required: true }]}><Input /></Form.Item>
        <Form.Item name="salePrice" label="Sale price" rules={[{ required: true }]}>
          <InputNumber min={0} style={{ width: '100%' }} />
        </Form.Item>
      </FormModal>

      <FormModal title={`Adjust stock: ${adjust?.product.name}`} open={!!adjust} onClose={() => setAdjust(null)}
        onSubmit={({ delta }) => run(addMovement({
          reference: adjust.reference,
          lines: [{ productId: adjust.product.id, delta }],
        }), 'Stock adjusted')}>
        <Form.Item name="delta" label="Change (negative to remove)" rules={[{ required: true }]}>
          <InputNumber precision={0} style={{ width: '100%' }} />
        </Form.Item>
      </FormModal>
    </>
  );
}