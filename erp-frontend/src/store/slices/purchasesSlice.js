import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import * as service from '../../services/purchasesService';
import { errorText } from '../../utils/errors';
import { sleep } from '../../utils/format';

export const fetchPurchases = createAsyncThunk('purchases/fetchAll', async (_, { rejectWithValue }) => {
  try { return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

export const createPurchase = createAsyncThunk('purchases/create', async (input, { rejectWithValue }) => {
  try { await service.create(input); return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

export const updatePurchase = createAsyncThunk('purchases/update', async ({ id, ...input }, { rejectWithValue }) => {
  try { await service.update(id, input); return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

export const deletePurchase = createAsyncThunk('purchases/delete', async (id, { rejectWithValue }) => {
  try { await service.remove(id); return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

// Receive is async on the backend (outbox + RabbitMQ): 202 first, then poll until
// the status settles to Received, or back to Draft when a product was unknown.
export const receivePurchase = createAsyncThunk('purchases/receive', async (id, { rejectWithValue }) => {
  try {
    let purchase = await service.receive(id);
    for (let attempt = 0; attempt < 30 && purchase.status === 'Receiving'; attempt++) {
      await sleep(1000);
      purchase = await service.get(id);
    }
    return { purchase, items: await service.list() };
  } catch (e) { return rejectWithValue(errorText(e)); }
});

const purchasesSlice = createSlice({
  name: 'purchases',
  initialState: { items: [], loading: false, error: null },
  reducers: {},
  extraReducers: (b) => {
    b.addCase(fetchPurchases.pending, (s) => { s.loading = true; s.error = null; })
      .addCase(fetchPurchases.fulfilled, (s, a) => { s.loading = false; s.items = a.payload; })
      .addCase(fetchPurchases.rejected, (s, a) => { s.loading = false; s.error = a.payload; })
      .addCase(receivePurchase.fulfilled, (s, a) => { s.items = a.payload.items; });
    for (const thunk of [createPurchase, updatePurchase, deletePurchase]) {
      b.addCase(thunk.fulfilled, (s, a) => { s.items = a.payload; });
    }
  },
});

export default purchasesSlice.reducer;