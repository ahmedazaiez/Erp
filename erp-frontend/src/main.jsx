import '@ant-design/v5-patch-for-react-19';
import { createRoot } from 'react-dom/client';
import { Provider } from 'react-redux';
import { BrowserRouter } from 'react-router-dom';
import { App as AntApp, ConfigProvider } from 'antd';
import { store } from './store';
import { theme } from './theme';
import App from './App';
import './styles.css';

createRoot(document.getElementById('root')).render(
  <Provider store={store}>
    <ConfigProvider theme={theme}>
      <BrowserRouter>
        <AntApp>
          <App />
        </AntApp>
      </BrowserRouter>
    </ConfigProvider>
  </Provider>,
);