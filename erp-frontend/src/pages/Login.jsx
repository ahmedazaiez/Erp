import { Alert, Button, Form, Input, Typography } from 'antd';
import { LockOutlined, UserOutlined, ThunderboltOutlined, SafetyOutlined, SyncOutlined } from '@ant-design/icons';
import { useDispatch, useSelector } from 'react-redux';
import { Navigate } from 'react-router-dom';
import { login } from '../store/slices/authSlice';

export default function Login() {
  const dispatch = useDispatch();
  const { user, loading, error } = useSelector((s) => s.auth);

  if (user) return <Navigate to="/dashboard" replace />;

  return (
    <div className="login-shell">
      <div className="login-hero">
        <div className="brand" style={{ padding: 0 }}>
          <div className="brand-logo">◆</div> Mini ERP
        </div>
        <h1>Run your business,<br /><span>not your paperwork.</span></h1>
        <p>Stock, sales, purchases and people — one clean workspace, updated in real time.</p>
        <div className="login-points">
          <div><ThunderboltOutlined /> Async stock movements powered by an outbox + message broker</div>
          <div><SafetyOutlined /> Role-based access for admin, sales, purchasing and stock teams</div>
          <div><SyncOutlined /> Live order status: draft → processing → done</div>
        </div>
      </div>

      <div className="login-panel">
        <div className="login-card">
          <Typography.Title level={3} style={{ marginTop: 0 }}>Welcome back</Typography.Title>
          <Typography.Paragraph type="secondary">Sign in to your workspace.</Typography.Paragraph>

          {error && <Alert type="error" showIcon message={error} style={{ marginBottom: 16 }} />}

          <Form layout="vertical" size="large" onFinish={(values) => dispatch(login(values))}>
            <Form.Item name="username" rules={[{ required: true, message: 'Enter your username' }]}>
              <Input prefix={<UserOutlined />} placeholder="Username" autoFocus autoComplete="username" />
            </Form.Item>
            <Form.Item name="password" rules={[{ required: true, message: 'Enter your password' }]}>
              <Input.Password prefix={<LockOutlined />} placeholder="Password" autoComplete="current-password" />
            </Form.Item>
            <Button type="primary" htmlType="submit" block loading={loading} style={{ height: 44 }}>
              Sign in
            </Button>
          </Form>

          <Typography.Paragraph type="secondary" style={{ marginTop: 20, marginBottom: 0, fontSize: 12 }}>
            Default administrator: <Typography.Text code>boss</Typography.Text> / <Typography.Text code>boss123</Typography.Text>
          </Typography.Paragraph>
        </div>
      </div>
    </div>
  );
}