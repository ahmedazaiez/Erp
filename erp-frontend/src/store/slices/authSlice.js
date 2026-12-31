import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import * as authService from '../../services/authService';
import { session } from '../../utils/session';
import { userFromToken } from '../../utils/jwt';
import { errorText } from '../../utils/errors';

export const login = createAsyncThunk('auth/login', async ({ username, password }, { rejectWithValue }) => {
  try {
    const tokens = await authService.login(username, password);
    session.save(tokens);
    return userFromToken(tokens.accessToken);
  } catch (e) {
    return rejectWithValue(errorText(e));
  }
});

export const logout = createAsyncThunk('auth/logout', async () => {
  const refreshToken = session.getRefreshToken();
  session.clear();
  if (refreshToken) {
    try { await authService.logout(refreshToken); } catch { /* already gone */ }
  }
});

const saved = session.read();

const authSlice = createSlice({
  name: 'auth',
  initialState: {
    user: saved?.accessToken ? userFromToken(saved.accessToken) : null,
    loading: false,
    error: null,
  },
  reducers: {},
  extraReducers: (b) => {
    b.addCase(login.pending, (s) => { s.loading = true; s.error = null; })
      .addCase(login.fulfilled, (s, a) => { s.loading = false; s.user = a.payload; })
      .addCase(login.rejected, (s, a) => { s.loading = false; s.error = a.payload; })
      .addCase(logout.fulfilled, (s) => { s.user = null; s.error = null; });
  },
});

export default authSlice.reducer;