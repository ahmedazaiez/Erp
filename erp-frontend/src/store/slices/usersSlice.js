import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import * as service from '../../services/usersService';
import { errorText } from '../../utils/errors';

export const fetchUsers = createAsyncThunk('users/fetchAll', async (_, { rejectWithValue }) => {
  try { return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

export const createUser = createAsyncThunk('users/create', async (input, { rejectWithValue }) => {
  try { await service.create(input); return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

export const updateUser = createAsyncThunk('users/update', async ({ id, ...input }, { rejectWithValue }) => {
  try { await service.update(id, input); return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

export const deleteUser = createAsyncThunk('users/delete', async (id, { rejectWithValue }) => {
  try { await service.remove(id); return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

export const disableUser = createAsyncThunk('users/disable', async (id, { rejectWithValue }) => {
  try { await service.disable(id); return await service.list(); } catch (e) { return rejectWithValue(errorText(e)); }
});

const usersSlice = createSlice({
  name: 'users',
  initialState: { items: [], loading: false, error: null },
  reducers: {},
  extraReducers: (b) => {
    b.addCase(fetchUsers.pending, (s) => { s.loading = true; s.error = null; })
      .addCase(fetchUsers.fulfilled, (s, a) => { s.loading = false; s.items = a.payload; })
      .addCase(fetchUsers.rejected, (s, a) => { s.loading = false; s.error = a.payload; });
    for (const thunk of [createUser, updateUser, deleteUser, disableUser]) {
      b.addCase(thunk.fulfilled, (s, a) => { s.items = a.payload; });
    }
  },
});

export default usersSlice.reducer;