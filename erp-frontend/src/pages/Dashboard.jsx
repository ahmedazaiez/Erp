import { useEffect } from 'react';
import { Card, Col, Empty, Row, Table, Tag, Typography } from 'antd';
import {
  AppstoreOutlined, TeamOutlined, ShoppingCartOutlined, TruckOutlined,
  WarningOutlined, InboxOutlined,
} from '@ant-design/icons';
import { useDispatch, useSelector } from 'react-redux';
import { Link } from 'react-router-dom';
import { fetchProducts } from '../store/slices/productsSlice';
import { fetchClients } from '../store/slices/clientsSlice';
import { fetchSales } from '../store/slices/salesSlice';
import { fetchPurchases } from '../store/slices/purchasesSlice';
import PageHeader from '../components/PageHeader';
import StatCard from '../components/StatCard';
import StatusTag from '../components/StatusTag';
import { gradients } from '../theme';
import { date, money } from '../utils/format';

export default function Dashboard() {
  const dispatch = useDispatch();
  const user = useSelector((s) => s.auth.user);
  const products = useSelector((s) => s.products.items);
  const clients = useSelector((s) => s.clients.items);
  const sales = useSelector((s) => s.sales.items);
  const purchases = useSelector((s) => s.purchases.items);

  useEffect(() => {
    dispatch(fetchProducts());
    dispatch(fetchClients());
    dispatch(fetchSales());
    dispatch(fetchPurchases());
  }, [dispatch]);

  const stockUnits = products.reduce((sum, p) => sum + p.quantity, 0);
  const stockValue = products.reduce((sum, p) => sum + p.quantity * p.salePrice, 0);
  const revenue = sales.filter((s) => s.status === 'Confirmed').reduce((sum, s) => sum + s.total, 0);
  const pending = [...sales, ...purchases].filter((o) => ['Confirming', 'Receiving'].includes(o.status)).length;
  const lowStock = [...products].filter((p) => p.quantity < 5).sort((a, b) => a.quantity - b.quantity).slice(0, 6);
  const recentSales = sales.slice(0, 5);
  const recentPurchases = purchases.slice(0, 5);
  const clientName = (id) => clients.find((c) => c.id === id)?.name ?? `#${id}`;

  return (
    <>
      <PageHeader
        title={`Hello, ${user?.name ?? user?.username} 👋`}
        subtitle="Here is what is happening in your business today." />

      <Row gutter={[16, 16]}>
        <Col xs={12} lg={6}><StatCard title="Products" value={products.length} icon={<AppstoreOutlined />} gradient={gradients.indigo} /></Col>
        <Col xs={12} lg={6}><StatCard title="Units in stock" value={stockUnits} hint={`worth ${money(stockValue)}`} icon={<InboxOutlined />} gradient={gradients.sky} /></Col>
        <Col xs={12} lg={6}><StatCard title="Clients" value={clients.length} icon={<TeamOutlined />} gradient={gradients.emerald} /></Col>
        <Col xs={12} lg={6}><StatCard title="Confirmed revenue" value={money(revenue)} icon={<ShoppingCartOutlined />} gradient={gradients.amber} /></Col>
      </Row>

      <Row gutter={[16, 16]} style={{ marginTop: 16 }}>
        <Col xs={24} lg={8}>
          <Card title={<span><WarningOutlined style={{ color: '#d97706' }} /> Low stock</span>}
            extra={<Link to="/products">View all</Link>}>
            {lowStock.length === 0 ? <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} description="Everything is well stocked" /> : (
              <Table size="small" rowKey="id" pagination={false} dataSource={lowStock}
                columns={[
                  { title: 'Product', dataIndex: 'name' },
                  { title: 'SKU', dataIndex: 'sku' },
                  { title: 'Qty', dataIndex: 'quantity', align: 'right',
                    render: (q) => <Tag color={q === 0 ? 'red' : 'orange'}>{q}</Tag> },
                ]} />
            )}
          </Card>
        </Col>
        <Col xs={24} lg={8}>
          <Card title={<span><ShoppingCartOutlined style={{ color: '#4f46e5' }} /> Recent sales</span>}
            extra={<Link to="/sales">View all</Link>}>
            {recentSales.length === 0 ? <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} description="No sales yet" /> : (
              <Table size="small" rowKey="id" pagination={false} dataSource={recentSales}
                columns={[
                  { title: 'Client', dataIndex: 'clientId', render: clientName },
                  { title: 'Total', dataIndex: 'total', align: 'right', render: money },
                  { title: 'Status', dataIndex: 'status', render: (s) => <StatusTag status={s} /> },
                ]} />
            )}
          </Card>
        </Col>
        <Col xs={24} lg={8}>
          <Card title={<span><TruckOutlined style={{ color: '#059669' }} /> Recent purchases</span>}
            extra={<Link to="/purchases">View all</Link>}>
            {recentPurchases.length === 0 ? <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} description="No purchases yet" /> : (
              <Table size="small" rowKey="id" pagination={false} dataSource={recentPurchases}
                columns={[
                  { title: 'Supplier', dataIndex: 'supplier' },
                  { title: 'Total', dataIndex: 'total', align: 'right', render: money },
                  { title: 'Status', dataIndex: 'status', render: (s) => <StatusTag status={s} /> },
                ]} />
            )}
          </Card>
        </Col>
      </Row>

      {pending > 0 && (
        <Typography.Paragraph type="secondary" style={{ marginTop: 16 }}>
          {pending} order(s) still processing — statuses update automatically.
        </Typography.Paragraph>
      )}
    </>
  );
}