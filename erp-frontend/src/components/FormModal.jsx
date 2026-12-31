import { useState } from 'react';
import { Form, Modal } from 'antd';

export default function FormModal({ title, open, onClose, onSubmit, initialValues, children, width }) {
  const [form] = Form.useForm();
  const [saving, setSaving] = useState(false);

  const finish = async (values) => {
    setSaving(true);
    const ok = await onSubmit(values);
    setSaving(false);
    if (ok) onClose();
  };

  return (
    <Modal title={title} open={open} onCancel={onClose} onOk={() => form.submit()}
      confirmLoading={saving} destroyOnHidden width={width}>
      <Form form={form} layout="vertical" preserve={false} initialValues={initialValues} onFinish={finish}
        style={{ marginTop: 16 }}>
        {children}
      </Form>
    </Modal>
  );
}