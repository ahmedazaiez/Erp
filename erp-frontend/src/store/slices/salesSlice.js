import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import * as service from '../../services/salesService';
import { errorText } from '../../utils/errors';
import { sleep } from '../../utils/format';

export const fetchSales = createAsyncThunk('sales/fetchAll', async (_, { rejectWithValue }) => {
  try { return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

export const createSale = createAsyncThunk('sales/create', async (input, { rejectWithValue }) => {
  try { await service.create(input); return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

export const updateSale = createAsyncThunk('sales/update', async ({ id, ...input }, { rejectWithValue }) => {
  try { await service.update(id, input); return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

export const deleteSale = createAsyncThunk('sales/delete', async (id, { rejectWithValue }) => {
  try { await service.remove(id); return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

// Confirm is async on the backend (outbox + RabbitMQ): 202 first, then poll until
// the status settles to Confirmed, or back to Draft when stock was insufficient.
export const confirmSale = createAsyncThunk('sales/confirm', async (id, { rejectWithValue }) => {
  try {
    let sale = await service.confirm(id);
    for (let attempt = 0; attempt < 30 && sale.status === 'Confirming'; attempt++) {
      await sleep(1000);
      sale = await service.get(id);
    }
    return { sale, items: await service.list() };
  } catch (e) { return rejectWithValue(errorText(e)); }
});

const salesSlice = createSlice({
  name: 'sales',
  initialState: { items: [], loading: false, error: null },
  reducers: {},
  extraReducers: (b) => {
    b.addCase(fetchSales.pending, (s) => { s.loading = true; s.error = null; })
      .addCase(fetchSales.fulfilled, (s, a) => { s.loading = false; s.items = a.payload; })
      .addCase(fetchSales.rejected, (s, a) => { s.loading = false; s.error = a.payload; })
      .addCase(confirmSale.fulfilled, (s, a) => { s.items = a.payload.items; });
    for (const thunk of [createSale, updateSale, deleteSale]) {
      b.addCase(thunk.fulfilled, (s, a) => { s.items = a.payload; });
    }
  },
});

export default salesSlice.reducer;