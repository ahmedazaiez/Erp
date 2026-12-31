import { useEffect } from 'react';
import { App as AntApp, Avatar, Dropdown, Flex, Layout, Menu, Tag, Typography } from 'antd';
import {
  DashboardOutlined, AppstoreOutlined, SwapOutlined, TeamOutlined,
  ShoppingCartOutlined, TruckOutlined, UserOutlined, LogoutOutlined,
} from '@ant-design/icons';
import { useDispatch, useSelector } from 'react-redux';
import { Link, Navigate, Route, Routes, useLocation, useNavigate } from 'react-router-dom';
import { logout } from './store/slices/authSlice';
import { hasRole } from './utils/jwt';
import Login from './pages/Login';
import Dashboard from './pages/Dashboard';
import Products from './pages/Products';
import Movements from './pages/Movements';
import Clients from './pages/Clients';
import Sales from './pages/Sales';
import Purchases from './pages/Purchases';
import Users from './pages/Users';

// Hiding a page is only for comfort: the API enforces the same roles.
const pages = [
  { path: '/dashboard', label: 'Dashboard', icon: <DashboardOutlined />, element: <Dashboard /> },
  { path: '/products', label: 'Products', icon: <AppstoreOutlined />, element: <Products /> },
  { path: '/movements', label: 'Movements', icon: <SwapOutlined />, element: <Movements />, roles: ['admin', 'stock'] },
  { path: '/clients', label: 'Clients', icon: <TeamOutlined />, element: <Clients />, roles: ['admin', 'sales'] },
  { path: '/sales', label: 'Sales', icon: <ShoppingCartOutlined />, element: <Sales />, roles: ['admin', 'sales'] },
  { path: '/purchases', label: 'Purchases', icon: <TruckOutlined />, element: <Purchases />, roles: ['admin', 'purchasing'] },
  { path: '/users', label: 'Users', icon: <UserOutlined />, element: <Users />, roles: ['admin'] },
];

function Shell() {
  const dispatch = useDispatch();
  const navigate = useNavigate();
  const { message } = AntApp.useApp();
  const { pathname } = useLocation();
  const user = useSelector((s) => s.auth.user);
  const allowed = pages.filter((p) => !p.roles || hasRole(user, ...p.roles));

  // The HTTP layer signals an expired session that could not be refreshed.
  useEffect(() => {
    const onExpired = () => {
      dispatch(logout());
      message.warning('Your session has expired. Please sign in again.');
      navigate('/login');
    };
    window.addEventListener('erp:session-expired', onExpired);
    return () => window.removeEventListener('erp:session-expired', onExpired);
  }, [dispatch, message, navigate]);

  if (!user) return <Navigate to="/login" replace />;

  return (
    <Layout style={{ minHeight: '100vh' }}>
      <Layout.Sider breakpoint="lg" collapsedWidth={0} width={230}
        style={{ position: 'sticky', top: 0, height: '100vh' }}>
        <div className="brand">
          <div className="brand-logo">◆</div> Mini ERP
        </div>
        <Menu theme="dark" mode="inline" selectedKeys={[pathname]}
          items={allowed.map((p) => ({
            key: p.path, icon: p.icon, label: <Link to={p.path}>{p.label}</Link>,
          }))} />
      </Layout.Sider>
      <Layout>
        <Layout.Header style={{ borderBottom: '1px solid #eef2f7', position: 'sticky', top: 0, zIndex: 10 }}>
          <Flex justify="flex-end" align="center" gap={12} style={{ height: '100%' }}>
            <Tag color="purple" style={{ textTransform: 'capitalize' }}>
              {user.roles.find((r) => ['admin', 'sales', 'purchasing', 'stock'].includes(r)) ?? 'user'}
            </Tag>
            <Dropdown menu={{
              items: [{
                key: 'logout', icon: <LogoutOutlined />, label: 'Log out',
                onClick: () => { dispatch(logout()); navigate('/login'); },
              }],
            }}>
              <Flex align="center" gap={10} style={{ cursor: 'pointer' }}>
                <Avatar style={{ background: '#4f46e5' }}>{user.username?.[0]?.toUpperCase()}</Avatar>
                <Typography.Text strong>{user.username}</Typography.Text>
              </Flex>
            </Dropdown>
          </Flex>
        </Layout.Header>
        <Layout.Content style={{ padding: 24, maxWidth: 1400, width: '100%', margin: '0 auto' }}>
          <Routes>
            {allowed.map((p) => <Route key={p.path} path={p.path} element={p.element} />)}
            <Route path="*" element={<Navigate to="/dashboard" replace />} />
          </Routes>
        </Layout.Content>
      </Layout>
    </Layout>
  );
}

export default function App() {
  return (
    <Routes>
      <Route path="/login" element={<Login />} />
      <Route path="*" element={<Shell />} />
    </Routes>
  );
}