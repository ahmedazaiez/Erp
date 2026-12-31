import { Button, Form, InputNumber, Select, Space, Table } from 'antd';
import { money } from '../utils/format';

/** Editable product lines, shared by the sale and purchase forms. */
export function LinesInput({ products, withCost }) {
  return (
    <Form.List name="lines" rules={[{ validator: async (_, v) => {
      if (!v?.length) throw new Error('Add at least one line.');
    } }]}>
      {(fields, { add, remove }, { errors }) => (
        <>
          {fields.map(({ key, name }) => (
            <Space key={key} align="baseline" wrap>
              <Form.Item name={[name, 'productId']} rules={[{ required: true, message: 'Product' }]}>
                <Select showSearch optionFilterProp="label" placeholder="Product" style={{ width: 200 }}
                  options={products.map((p) => ({ value: p.id, label: `${p.name} (${p.quantity} in stock)` }))} />
              </Form.Item>
              <Form.Item name={[name, 'quantity']} rules={[{ required: true, message: 'Quantity' }]}>
                <InputNumber min={1} precision={0} placeholder="Qty" />
              </Form.Item>
              {withCost && (
                <Form.Item name={[name, 'unitCost']} rules={[{ required: true, message: 'Cost' }]}>
                  <InputNumber min={0} placeholder="Unit cost" />
                </Form.Item>
              )}
              <Button type="text" danger onClick={() => remove(name)}>Remove</Button>
            </Space>
          ))}
          <Form.ErrorList errors={errors} />
          <Button block type="dashed" onClick={() => add()}>Add line</Button>
        </>
      )}
    </Form.List>
  );
}

export function LinesTable({ lines, products, priceKey }) {
  return (
    <Table size="small" rowKey="id" pagination={false} dataSource={lines} columns={[
      { title: 'Product', dataIndex: 'productId',
        render: (id) => products.find((p) => p.id === id)?.name ?? `#${id}` },
      { title: 'Qty', dataIndex: 'quantity', align: 'right' },
      { title: 'Unit', dataIndex: priceKey, align: 'right', render: money },
    ]} />
  );
}