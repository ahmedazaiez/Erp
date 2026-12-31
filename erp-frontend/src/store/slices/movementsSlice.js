import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import * as service from '../../services/productsService';
import { errorText } from '../../utils/errors';

export const fetchMovements = createAsyncThunk('movements/fetchAll', async (_, { rejectWithValue }) => {
  try { return await service.listMovements(); } catch (e) { return rejectWithValue(errorText(e)); }
});

// A movement changes quantities too, so return both lists for the products slice.
export const addMovement = createAsyncThunk('movements/add', async (input, { rejectWithValue }) => {
  try {
    await service.addMovement(input);
    return { movements: await service.listMovements(), products: await service.list() };
  } catch (e) { return rejectWithValue(errorText(e)); }
});

const movementsSlice = createSlice({
  name: 'movements',
  initialState: { items: [], loading: false, error: null },
  reducers: {},
  extraReducers: (b) => {
    b.addCase(fetchMovements.pending, (s) => { s.loading = true; s.error = null; })
      .addCase(fetchMovements.fulfilled, (s, a) => { s.loading = false; s.items = a.payload; })
      .addCase(fetchMovements.rejected, (s, a) => { s.loading = false; s.error = a.payload; })
      .addCase(addMovement.fulfilled, (s, a) => { s.items = a.payload.movements; });
  },
});

export default movementsSlice.reducer;