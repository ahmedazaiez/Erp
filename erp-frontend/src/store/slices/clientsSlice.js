import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import * as service from '../../services/clientsService';
import { errorText } from '../../utils/errors';

export const fetchClients = createAsyncThunk('clients/fetchAll', async (_, { rejectWithValue }) => {
  try { return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

export const createClient = createAsyncThunk('clients/create', async (input, { rejectWithValue }) => {
  try { await service.create(input); return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

export const updateClient = createAsyncThunk('clients/update', async ({ id, ...input }, { rejectWithValue }) => {
  try { await service.update(id, input); return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

export const deleteClient = createAsyncThunk('clients/delete', async (id, { rejectWithValue }) => {
  try { await service.remove(id); return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

const clientsSlice = createSlice({
  name: 'clients',
  initialState: { items: [], loading: false, error: null },
  reducers: {},
  extraReducers: (b) => {
    b.addCase(fetchClients.pending, (s) => { s.loading = true; s.error = null; })
      .addCase(fetchClients.fulfilled, (s, a) => { s.loading = false; s.items = a.payload; })
      .addCase(fetchClients.rejected, (s, a) => { s.loading = false; s.error = a.payload; });
    for (const thunk of [createClient, updateClient, deleteClient]) {
      b.addCase(thunk.fulfilled, (s, a) => { s.items = a.payload; });
    }
  },
});

export default clientsSlice.reducer;