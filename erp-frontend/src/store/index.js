import { configureStore } from '@reduxjs/toolkit';
import auth from './slices/authSlice';
import users from './slices/usersSlice';
import clients from './slices/clientsSlice';
import products from './slices/productsSlice';
import movements from './slices/movementsSlice';
import sales from './slices/salesSlice';
import purchases from './slices/purchasesSlice';

export const store = configureStore({
  reducer: { auth, users, clients, products, movements, sales, purchases },
});