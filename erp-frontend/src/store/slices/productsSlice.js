import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import * as service from '../../services/productsService';
import { errorText } from '../../utils/errors';
import { addMovement } from './movementsSlice';

export const fetchProducts = createAsyncThunk('products/fetchAll', async (_, { rejectWithValue }) => {
  try { return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

export const createProduct = createAsyncThunk('products/create', async (input, { rejectWithValue }) => {
  try { await service.create(input); return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

export const updateProduct = createAsyncThunk('products/update', async ({ id, ...input }, { rejectWithValue }) => {
  try { await service.update(id, input); return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

export const deleteProduct = createAsyncThunk('products/delete', async (id, { rejectWithValue }) => {
  try { await service.remove(id); return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

const productsSlice = createSlice({
  name: 'products',
  initialState: { items: [], loading: false, error: null },
  reducers: {},
  extraReducers: (b) => {
    b.addCase(fetchProducts.pending, (s) => { s.loading = true; s.error = null; })
      .addCase(fetchProducts.fulfilled, (s, a) => { s.loading = false; s.items = a.payload; })
      .addCase(fetchProducts.rejected, (s, a) => { s.loading = false; s.error = a.payload; })
      .addCase(addMovement.fulfilled, (s, a) => { s.items = a.payload.products; });
    for (const thunk of [createProduct, updateProduct, deleteProduct]) {
      b.addCase(thunk.fulfilled, (s, a) => { s.items = a.payload; });
    }
  },
});

export default productsSlice.reducer;